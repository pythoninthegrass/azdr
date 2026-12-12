import sys
from pathlib import Path

import pytest

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from azdr_harness.audio import parse_audio_line, select_audio_events
from azdr_harness.axi import Message
from azdr_harness.session import HarnessError

from test_azdr_harness_session import FakeAxi, make_session, write_build


def test_parse_reads_every_field_of_a_start_line():
    event = parse_audio_line(
        "[log] [audio] kind=sfx event=start cue=601 clip=Sfx/Retail/601 gain=0.65 len=0.400 peak=0.800"
    )

    assert event == {
        "kind": "sfx",
        "event": "start",
        "cue": "601",
        "clip": "Sfx/Retail/601",
        "gain": 0.65,
        "len": 0.4,
        "peak": 0.8,
        "reason": None,
        "line": "[log] [audio] kind=sfx event=start cue=601 clip=Sfx/Retail/601 gain=0.65 len=0.400 peak=0.800",
    }


def test_parse_keeps_the_spaces_of_a_reason():
    event = parse_audio_line(
        "[log] [audio] kind=music event=skip cue=Tower1 reason=load-failed HTTP/1.1 404 Not Found"
    )

    assert event["reason"] == "load-failed HTTP/1.1 404 Not Found"
    assert event["cue"] == "Tower1" and event["clip"] is None


@pytest.mark.parametrize(
    "line",
    [
        "[log] boot ok",
        "[log] [audio] not a contract line",
        "[error] [harness] [audio] kind=sfx",
    ],
)
def test_parse_ignores_lines_outside_the_contract(line):
    assert parse_audio_line(line) is None


LINES = [
    "[log] boot",
    "[log] [audio] kind=sfx event=request cue=601",
    "[log] [audio] kind=sfx event=skip cue=601 reason=sfx-volume-0",
    "[log] [audio] kind=music event=start cue=Town clip=Media/Music/Town.ogg",
    "[log] [audio] kind=sfx event=start cue=817 clip=Sfx/Retail/Trap817 peak=0.5",
]


def test_select_filters_by_kind_cue_event_and_marker():
    assert [e["cue"] for e in select_audio_events(LINES, kind="sfx")] == [
        "601",
        "601",
        "817",
    ]
    assert len(select_audio_events(LINES, cue="601", event="skip")) == 1
    assert [e["event"] for e in select_audio_events(LINES, since_marker=4)] == ["start"]
    assert select_audio_events(LINES, kind="voice") == []


def test_audio_log_returns_events_and_a_marker_for_the_next_call(tmp_path):
    axi = FakeAxi()
    session = make_session(tmp_path, axi)
    session.open_build(write_build(tmp_path / "b"))
    axi.messages = [Message(1, "log", "[audio] kind=sfx event=request cue=601")]

    first = session.audio_log(cue="601")
    axi.messages.append(
        Message(2, "log", "[audio] kind=sfx event=start cue=601 clip=Sfx/Retail/601")
    )
    later = session.audio_log(cue="601", since_marker=first["marker"])

    assert [e["event"] for e in first["events"]] == ["request"]
    assert [e["event"] for e in later["events"]] == ["start"]
    assert later["marker"] == first["marker"] + 1


def test_audio_log_caps_the_events_it_returns_at_the_latest(tmp_path):
    axi = FakeAxi()
    session = make_session(tmp_path, axi)
    session.open_build(write_build(tmp_path / "b"))
    axi.messages = [
        Message(i, "log", f"[audio] kind=sfx event=request cue=c{i}")
        for i in range(1, 11)
    ]

    result = session.audio_log(max_events=3)

    assert [e["cue"] for e in result["events"]] == ["c8", "c9", "c10"]


def test_audio_wait_returns_the_first_match_after_the_marker(tmp_path):
    axi = FakeAxi()
    session = make_session(tmp_path, axi)
    session.open_build(write_build(tmp_path / "b"))
    axi.messages = [Message(1, "log", "[audio] kind=sfx event=start cue=601")]
    marker = session.audio_log()["marker"]
    axi.messages.append(Message(2, "log", "[audio] kind=sfx event=start cue=817"))

    event = session.audio_wait(event="start", since_marker=marker, timeout=1.0)

    assert event["cue"] == "817"


def test_audio_wait_times_out_and_names_what_it_waited_for(tmp_path):
    axi = FakeAxi()
    session = make_session(tmp_path, axi)
    session.open_build(write_build(tmp_path / "b"))

    with pytest.raises(HarnessError, match="audio_wait: timeout.*cue='601'"):
        session.audio_wait(cue="601", event="start", timeout=0.4)
