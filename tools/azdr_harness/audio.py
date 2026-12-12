"""Parse the `[audio]` console lines the Web-Dev build writes (contract: docs/development.md, "Audio verification")."""

import re

AUDIO_LINE = re.compile(
    r"\[audio\] kind=(?P<kind>\S+) event=(?P<event>\S+)(?P<rest>.*)$"
)
REASON = " reason="
NUMERIC_FIELDS = ("gain", "len", "peak")


def parse_audio_line(line: str) -> dict | None:
    match = AUDIO_LINE.search(line)
    if not match:
        return None
    rest, _, reason = match["rest"].partition(REASON)
    fields = dict(token.split("=", 1) for token in rest.split() if "=" in token)
    event = {
        "kind": match["kind"],
        "event": match["event"],
        "cue": fields.get("cue"),
        "clip": fields.get("clip"),
        "reason": reason or None,
        "line": line,
    }
    for name in NUMERIC_FIELDS:
        event[name] = float(fields[name]) if name in fields else None
    return event


def select_audio_events(
    lines: list[str],
    kind: str | None = None,
    cue: str | None = None,
    event: str | None = None,
    since_marker: int = 0,
) -> list[dict]:
    parsed = (parse_audio_line(line) for line in lines[since_marker:])
    return [
        item
        for item in parsed
        if item
        and (kind is None or item["kind"] == kind)
        and (cue is None or item["cue"] == cue)
        and (event is None or item["event"] == event)
    ]
