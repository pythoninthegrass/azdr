import json
import sys
from pathlib import Path

import pytest

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from azdr_harness.axi import Message
from azdr_harness.session import (
    HarnessError,
    Session,
    check_bridge_build,
    compile_pattern,
    filter_lines,
)


class FakeHttpd:
    def __init__(self):
        self.stopped = False

    def shutdown(self):
        self.stopped = True

    def server_close(self):
        pass


class FakeAxi:
    def __init__(self, ready=True, harness_reply=None):
        self.ready = ready
        self.harness_reply = harness_reply or {
            "command": "ping",
            "ok": True,
            "result": {"pong": True},
        }
        self.calls = []
        self.messages = []

    def open(self, url):
        self.calls.append(("open", url))

    def eval(self, js):
        self.calls.append(("eval", js))
        if "azdrHarnessReady" in js:
            return self.ready
        return self.harness_reply

    def screenshot(self, path):
        self.calls.append(("screenshot", str(path)))
        Path(path).write_bytes(b"\x89PNG-fake")

    def console(self, limit, page):
        self.calls.append(("console", limit, page))
        chunk = self.messages[page * limit : (page + 1) * limit]
        more = (page + 1) * limit < len(self.messages)
        return chunk, (page + 1 if more else None)

    def console_after(self, last_id):
        self.calls.append(("console_after", last_id))
        return [message for message in self.messages if message.id > last_id]

    def stop(self):
        self.calls.append(("stop",))


def write_build(root, profile="Assets/Settings/Build Profiles/Web-Dev.asset"):
    root.mkdir(parents=True, exist_ok=True)
    (root / "unity-build.provenance.json").write_text(
        json.dumps({"build": {"profile": profile}})
    )
    return root


def make_session(tmp_path, axi=None, ready_timeout=0.5):
    clock = {"t": 0.0}
    sleeps = []

    def sleep(seconds):
        sleeps.append(seconds)
        clock["t"] += seconds

    session = Session(
        axi or FakeAxi(),
        evidence_dir=tmp_path / "evidence",
        start_server=lambda root: (FakeHttpd(), 8123),
        ready_timeout=ready_timeout,
        sleep=sleep,
        clock=lambda: clock["t"],
    )
    return session


def test_check_bridge_build_accepts_the_web_dev_profile(tmp_path):
    check_bridge_build(write_build(tmp_path / "b"))


@pytest.mark.parametrize("profile", ["Assets/Settings/Build Profiles/Web.asset", ""])
def test_check_bridge_build_refuses_a_release_profile(tmp_path, profile):
    with pytest.raises(HarnessError, match="Web-Dev"):
        check_bridge_build(write_build(tmp_path / "b", profile))


def test_check_bridge_build_refuses_a_missing_provenance_file(tmp_path):
    (tmp_path / "b").mkdir()

    with pytest.raises(HarnessError, match="provenance"):
        check_bridge_build(tmp_path / "b")


def test_compile_pattern_rejects_a_bad_regex_with_a_readable_error():
    with pytest.raises(HarnessError, match="invalid pattern"):
        compile_pattern("log_tail", "(unclosed")


def test_filter_lines_honors_since_launch_and_pattern():
    lines = ["old a", "old b", "new a", "new b"]

    assert filter_lines(lines, 2, True, None) == ["new a", "new b"]
    assert filter_lines(lines, 2, False, None) == lines
    assert filter_lines(lines, 2, False, compile_pattern("t", r"^old")) == [
        "old a",
        "old b",
    ]


def test_open_build_serves_opens_and_waits_for_the_bridge(tmp_path):
    axi = FakeAxi()
    session = make_session(tmp_path, axi)

    url = session.open_build(write_build(tmp_path / "b"))

    assert url == "http://127.0.0.1:8123/index.html"
    assert ("open", url) in axi.calls
    assert any("azdrHarnessReady" in c[1] for c in axi.calls if c[0] == "eval")


def test_open_build_with_prefs_appends_one_pref_param_each_to_the_page_url(tmp_path):
    axi = FakeAxi()
    session = make_session(tmp_path, axi)

    url = session.open_build(
        write_build(tmp_path / "b"),
        prefs={"ad_language": "pt-BR", "ad_other": "a b"},
    )

    assert (
        url
        == "http://127.0.0.1:8123/index.html?pref=ad_language%3Dpt-BR&pref=ad_other%3Da+b"
    )
    assert ("open", url) in axi.calls


def test_open_build_without_prefs_keeps_the_plain_url(tmp_path):
    session = make_session(tmp_path, FakeAxi())

    assert session.open_build(write_build(tmp_path / "b")) == (
        "http://127.0.0.1:8123/index.html"
    )


def test_open_build_twice_is_refused_and_never_reopens_the_page(tmp_path):
    axi = FakeAxi()
    session = make_session(tmp_path, axi)
    session.open_build(write_build(tmp_path / "b"))

    with pytest.raises(HarnessError, match="close_build"):
        session.open_build(write_build(tmp_path / "b2"))

    assert [c for c in axi.calls if c[0] == "open"] == [
        ("open", "http://127.0.0.1:8123/index.html")
    ]


def test_open_build_refuses_a_release_build_before_opening_anything(tmp_path):
    axi = FakeAxi()
    session = make_session(tmp_path, axi)

    with pytest.raises(HarnessError, match="Web-Dev"):
        session.open_build(
            write_build(tmp_path / "b", "Assets/Settings/Build Profiles/Web.asset")
        )

    assert axi.calls == []


def test_open_build_closes_and_raises_when_the_bridge_never_becomes_ready(tmp_path):
    axi = FakeAxi(ready=False)
    session = make_session(tmp_path, axi, ready_timeout=1.0)

    with pytest.raises(HarnessError, match="azdrHarnessReady"):
        session.open_build(write_build(tmp_path / "b"))

    assert ("stop",) in axi.calls
    with pytest.raises(HarnessError, match="open_build"):
        session.call("ping")


def test_call_sends_the_command_json_and_returns_the_result(tmp_path):
    axi = FakeAxi()
    session = make_session(tmp_path, axi)
    session.open_build(write_build(tmp_path / "b"))

    result = session.call("ping", {"x": 1})

    assert result == {"pong": True}
    js = [c[1] for c in axi.calls if c[0] == "eval" and "azdrHarness(" in c[1]][-1]
    assert js.startswith("JSON.parse(window.azdrHarness(")
    sent = json.loads(json.loads(js[len("JSON.parse(window.azdrHarness(") : -2]))
    assert sent == {"x": 1, "command": "ping"}


def test_call_turns_an_ok_false_reply_into_a_harness_error(tmp_path):
    axi = FakeAxi(
        harness_reply={
            "command": "nope",
            "ok": False,
            "error": "unknown harness command: nope",
        }
    )
    session = make_session(tmp_path, axi)
    session.open_build(write_build(tmp_path / "b"))

    with pytest.raises(HarnessError, match="unknown harness command"):
        session.call("nope")


def test_call_before_open_is_refused(tmp_path):
    with pytest.raises(HarnessError, match="open_build"):
        make_session(tmp_path).call("ping")


def test_screenshot_saves_under_the_evidence_dir_and_returns_bytes(tmp_path):
    session = make_session(tmp_path)
    session.open_build(write_build(tmp_path / "b"))

    data, path = session.screenshot("boot")

    assert data == b"\x89PNG-fake"
    assert path.parent == tmp_path / "evidence"
    assert path.name.endswith("-boot.png")
    assert path.read_bytes() == data


def test_log_tail_only_sees_messages_since_this_launch(tmp_path):
    axi = FakeAxi()
    axi.messages = [Message(1, "log", "before")]
    session = make_session(tmp_path, axi)
    session.lines = ["from an earlier page"]
    session.open_build(write_build(tmp_path / "b"))
    axi.messages += [Message(2, "log", "boot ok"), Message(3, "error", "bad thing")]

    assert session.log_tail(since_launch=True, max_lines=10)[-2:] == [
        "[log] boot ok",
        "[error] bad thing",
    ]
    assert "from an earlier page" in session.log_tail(since_launch=False, max_lines=50)
    assert session.log_tail(pattern="bad", since_launch=True, max_lines=10) == [
        "[error] bad thing"
    ]
    assert session.log_tail(since_launch=True, max_lines=1) == ["[error] bad thing"]


def test_log_refresh_reads_each_message_once_across_pages(tmp_path):
    axi = FakeAxi()
    session = make_session(tmp_path, axi)
    session.open_build(write_build(tmp_path / "b"))
    axi.messages = [Message(i, "log", f"m{i}") for i in range(1, 251)]

    first = session.log_tail(since_launch=True, max_lines=1000)
    axi.messages.append(Message(251, "log", "m251"))
    second = session.log_tail(since_launch=True, max_lines=1000)

    assert len(first) == 250 and len(second) == 251
    assert second.count("[log] m1") == 1


def test_log_wait_returns_the_first_match_and_times_out_otherwise(tmp_path):
    axi = FakeAxi()
    session = make_session(tmp_path, axi)
    session.open_build(write_build(tmp_path / "b"))
    axi.messages = [Message(1, "log", "KillFloor: armed")]

    assert (
        session.log_wait("armed$", timeout=1.0, since_launch=True)
        == "[log] KillFloor: armed"
    )
    with pytest.raises(HarnessError, match="timeout"):
        session.log_wait("never", timeout=0.4, since_launch=True)


def test_close_build_stops_the_browser_and_the_server(tmp_path):
    axi = FakeAxi()
    session = make_session(tmp_path, axi)
    session.open_build(write_build(tmp_path / "b"))
    httpd = session.httpd

    session.close_build()

    assert ("stop",) in axi.calls and httpd.stopped
    session.open_build(write_build(tmp_path / "b"))
