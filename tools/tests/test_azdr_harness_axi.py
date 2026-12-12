import sys
from pathlib import Path

import pytest

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from azdr_harness.axi import (
    Axi,
    AxiError,
    console_truncated,
    parse_console,
    parse_eval,
)

CONSOLE_PAGE = """console:
## Console messages
Showing 1-3 of 5 (Page 1 of 2).
Next page: 1
msgid=1 [log] [UnityMemory] Configuration Parameters
 (1 args)
msgid=2 [log]     "memorysetup=16"
 (1 args)
msgid=3 [warn] Trying to get metadata (1 args)
help[2]:
  Run `chrome-devtools-axi console-get <id>` to see a specific message
"""

CONSOLE_LAST = """console:
## Console messages
Showing 4-5 of 5 (Page 2 of 2).
Previous page: 0
msgid=4 [error] boom (1 args)
msgid=5 [log] done
help[1]:
  nothing
"""


def test_parse_eval_unwraps_the_json_string_literal_once_more():
    stdout = 'result: "{\\"command\\":\\"ping\\",\\"ok\\":true}"\nhelp[1]:\n  next\n'

    assert parse_eval(stdout) == {"command": "ping", "ok": True}


def test_parse_eval_returns_plain_booleans():
    assert parse_eval('result: "true"\nhelp[1]:\n  x\n') is True


def test_parse_eval_raises_on_a_page_exception():
    with pytest.raises(AxiError, match="boom"):
        parse_eval('error: "Error: boom"\ncode: UNKNOWN\n')


def test_parse_eval_raises_when_there_is_no_result_line():
    with pytest.raises(AxiError, match="no result"):
        parse_eval("something else\n")


def test_parse_console_reads_messages_and_the_next_page():
    messages, next_page = parse_console(CONSOLE_PAGE)

    assert [m.id for m in messages] == [1, 2, 3]
    assert (
        messages[0].kind == "log"
        and messages[0].text == "[UnityMemory] Configuration Parameters"
    )
    assert messages[2].kind == "warn" and messages[2].text == "Trying to get metadata"
    assert next_page == 1


def test_parse_console_last_page_has_no_next_page():
    messages, next_page = parse_console(CONSOLE_LAST)

    assert [m.text for m in messages] == ["boom", "done"]
    assert next_page is None


def test_parse_console_empty_listing():
    assert parse_console(
        "console:\n## Console messages\n<no console messages found>\n"
    ) == ([], None)


def test_axi_has_no_reload_or_navigate_helper():
    assert not hasattr(Axi, "reload")
    assert not hasattr(Axi, "navigate")


def test_axi_passes_its_session_and_port_in_the_environment():
    calls = []

    def runner(args, env, timeout):
        calls.append((args, env))
        return 'result: "true"\n'

    axi = Axi(session="s1", port=9555, runner=runner)
    axi.eval("1")

    args, env = calls[0]
    assert args == ["eval", "1"]
    assert env["CHROME_DEVTOOLS_AXI_SESSION"] == "s1"
    assert env["CHROME_DEVTOOLS_AXI_PORT"] == "9555"


def run_with_config(values):
    calls = []

    def runner(args, env, timeout):
        calls.append(env)
        return 'result: "true"\n'

    def config(key, default=""):
        return values.get(key, default)

    Axi(runner=runner, config=config).eval("1")
    return calls[0]


def test_axi_passes_the_headed_setting_from_the_config():
    env = run_with_config({"CHROME_DEVTOOLS_AXI_HEADED": "1"})
    assert env["CHROME_DEVTOOLS_AXI_HEADED"] == "1"


def test_axi_leaves_headed_unset_when_the_config_has_none(monkeypatch):
    monkeypatch.delenv("CHROME_DEVTOOLS_AXI_HEADED", raising=False)
    assert "CHROME_DEVTOOLS_AXI_HEADED" not in run_with_config({})


TRUNCATED_PAGE = """console:
## Console messages
Showing 1-100 of 120 (Page 1 of 2).
Next page: 1
msgid=1 [log] first
 (1 args)
msgid=2 [log] second
 (1 args)
    ... (truncated, 5584 chars total)
help[1]:
  nothing
"""


def test_parse_console_keeps_the_truncation_notice_out_of_the_last_message():
    messages, _ = parse_console(TRUNCATED_PAGE)

    assert [m.text for m in messages] == ["first", "second"]


def test_console_truncated_detects_the_cli_cutting_a_page_short():
    assert console_truncated(TRUNCATED_PAGE)
    assert not console_truncated(CONSOLE_LAST)


def fake_console_cli(texts, cap=300):
    """Stand-in for `chrome-devtools-axi console`: pages of --limit messages, output cut at `cap` characters."""

    def runner(args, env, timeout):
        assert args[0] == "console"
        limit = int(args[args.index("--limit") + 1])
        page = int(args[args.index("--page") + 1])
        start = page * limit
        lines = []
        for index in range(start, min(start + limit, len(texts))):
            lines += [f"msgid={index + 1} [log] {texts[index]}", " (1 args)"]
        body = "\n".join(lines)
        if len(body) > cap:
            body = (
                body[:cap].rsplit("\n", 1)[0]
                + "\n    ... (truncated, 9999 chars total)"
            )
        more = start + limit < len(texts)
        nxt = f"Next page: {page + 1}\n" if more else ""
        return f"console:\n## Console messages\n{nxt}{body}\nhelp[1]:\n  nothing\n"

    return runner


def test_console_after_returns_every_message_despite_the_cli_cutting_pages():
    texts = [f"line {i} " + "x" * 30 for i in range(1, 121)]
    axi = Axi(runner=fake_console_cli(texts))

    messages = axi.console_after(0)

    assert [m.id for m in messages] == list(range(1, 121))
    assert all("truncated" not in m.text for m in messages)


def test_console_after_skips_messages_already_read():
    texts = [f"m{i}" for i in range(1, 41)]
    axi = Axi(runner=fake_console_cli(texts, cap=10_000))

    assert [m.id for m in axi.console_after(37)] == [38, 39, 40]
    assert axi.console_after(40) == []


def test_console_after_survives_one_message_longer_than_the_cap():
    texts = ["short", "y" * 500, "tail"]
    axi = Axi(runner=fake_console_cli(texts, cap=200))

    messages = axi.console_after(0)

    assert [m.id for m in messages] == [1, 2, 3]
