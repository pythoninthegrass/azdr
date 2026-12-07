#!/usr/bin/env -S uv run --script

# /// script
# requires-python = ">=3.13,<3.14"
# dependencies = [
#     "mcp>=2.3.0,<3",
#     "python-decouple>=3.8",
#     "sh>=2.2.2",
# ]
# [tool.uv]
# exclude-newer = "2026-10-15T00:00:00Z"
# ///

# pyright: reportMissingImports=false

"""MCP server wrapping psxrecomp's native/Beetle TCP debug servers (TASK-037).

Usage:
    debug_mcp.py            Run the server over stdio (what .mcp.json launches).

Note:
    Reuses scripts/debug_tcp.py's DebugClient for the JSON-over-newline wire
    protocol rather than reimplementing it; see psxrecomp/docs/TCP_COMMANDS.md.

    Config (python-decouple, .env or environment -- ports are per-run, see
    docs/mcp.md):
        DEBUG_MCP_NATIVE_HOST   default 127.0.0.1
        DEBUG_MCP_NATIVE_PORT   default 4370
        DEBUG_MCP_BEETLE_HOST   default 127.0.0.1
        DEBUG_MCP_BEETLE_PORT   default 4380

    Each tool takes `target` ("native" or "beetle"); connections are opened
    lazily on first use and kept open across calls, one per target.

    Every tool catches its own exceptions and returns {"ok": False, "error",
    "error_type"} instead of raising, so a failure (dead process, dropped
    connection, bad params) is visible to the caller instead of surfacing as
    a contentless tool-call failure (TASK-018 session 4).

    Every tool returns compact JSON text (see encode_result), not a dict --
    the MCP SDK pretty-prints and duplicates dict/list returns into
    structuredContent, which is wasted tokens on ring-buffer dumps. A list
    of uniform dicts (wtrace_dump entries, list_commands rows) is rewritten
    as {"cols": [...], "rows": [[...]]} so field names appear once instead
    of once per entry.
"""

from __future__ import annotations

import functools
import json
import os
import re
import sh
import sys
import tempfile
import time
from decouple import config
from mcp.server import MCPServer
from mcp.server.mcpserver import Image
from pathlib import Path
from typing import Any, Literal

sys.path.insert(0, str(Path(__file__).parent))
from debug_tcp import DebugClient  # noqa: E402

REPO_ROOT = Path(__file__).resolve().parent.parent
TCP_COMMANDS_MD = REPO_ROOT / "psxrecomp" / "docs" / "TCP_COMMANDS.md"

Target = Literal["native", "beetle"]

NATIVE_HOST = config("DEBUG_MCP_NATIVE_HOST", default="127.0.0.1")
NATIVE_PORT = config("DEBUG_MCP_NATIVE_PORT", default=4370, cast=int)
BEETLE_HOST = config("DEBUG_MCP_BEETLE_HOST", default="127.0.0.1")
BEETLE_PORT = config("DEBUG_MCP_BEETLE_PORT", default=4380, cast=int)

# Shared with scripts/anchors.py's config (same .env), so one BIOS/disc/binary
# setup serves both tools.
PSX_BIOS = config("PSX_BIOS", default="disc/SCPH1001.BIN")
PSX_DISC = config("PSX_DISC", default="disc/azure-dreams.cue")
PSX_BINARY = config("PSX_BINARY", default="build-verify/Azure_Dreams")

_clients: dict[tuple[str, int], DebugClient] = {}


def _default_endpoint(target: Target) -> tuple[str, int]:
    if target == "native":
        return NATIVE_HOST, NATIVE_PORT
    if target == "beetle":
        return BEETLE_HOST, BEETLE_PORT
    raise ValueError(f"unknown target {target!r}; expected 'native' or 'beetle'")


def get_client(target: Target = "native") -> DebugClient:
    """Return the persistent DebugClient for `target`, creating it if needed.

    Lazy: DebugClient itself doesn't open a socket until its first `call()`.
    Reused across tool invocations so ConnectionDropped's retry-once behavior
    (scripts/debug_tcp.py) and server-side state (savestate slots, input
    routes) stay consistent between calls.
    """
    host, port = _default_endpoint(target)
    key = (host, port)
    client = _clients.get(key)
    if client is None:
        client = DebugClient(host=host, port=port)
        _clients[key] = client
    return client


def tabularize(obj: Any) -> Any:
    """Rewrite a list of dicts sharing identical keys into {"cols": [...], "rows": [[...]]}.

    Field names are stated once instead of per entry, which is most of what
    compact JSON needs to match TOON's token efficiency on ring-buffer dumps
    (wtrace_dump, list_commands). Recurses into dict values; anything else
    (non-uniform lists, scalars, empty lists) passes through unchanged.
    """
    if isinstance(obj, dict):
        return {k: tabularize(v) for k, v in obj.items()}
    if isinstance(obj, list) and obj and all(isinstance(x, dict) for x in obj):
        cols = list(obj[0].keys())
        if all(list(x.keys()) == cols for x in obj):
            return {"cols": cols, "rows": [[x[c] for c in cols] for x in obj]}
    return obj


def encode_result(obj: Any) -> str:
    """Serialize a tool result as compact, tabularized JSON text."""
    return json.dumps(tabularize(obj), separators=(",", ":"))


def parse_addr(value: int | str) -> int:
    """Accept a PS1 address as an int or a hex string (0x-prefixed or bare)."""
    if isinstance(value, int):
        return value
    return int(value, 16)


_INDEX_ROW_RE = re.compile(r"^\|\s*`([^`]+)`\s*\|\s*(✓?)\s*\|\s*(✓?)\s*\|\s*(✓?)\s*\|\s*$", re.MULTILINE)


def parse_command_index(text: str) -> list[dict[str, Any]]:
    """Parse the "Complete command index (generated)" table in TCP_COMMANDS.md.

    Returns one dict per command: name, native/beetle/documented booleans.
    """
    marker = "## Complete command index (generated)"
    start = text.find(marker)
    body = text[start:] if start != -1 else text
    return [
        {
            "name": name,
            "native": native == "✓",
            "beetle": beetle == "✓",
            "documented": documented == "✓",
        }
        for name, native, beetle, documented in _INDEX_ROW_RE.findall(body)
    ]


mcp = MCPServer("psxdebug")


def _tool(fn):
    """Register `fn` as an MCP tool, catching exceptions into a structured
    error dict instead of letting them surface as a contentless tool-call
    failure. Encodes dict/list results as compact, tabularized JSON text
    (see encode_result) so the MCP SDK doesn't pretty-print or duplicate
    them into structuredContent; Image results pass through untouched.
    Returns the wrapped function (so tests exercise the same error
    handling and encoding real calls get).
    """

    @functools.wraps(fn)
    def wrapped(*args, **kwargs):
        try:
            result = fn(*args, **kwargs)
        except Exception as e:
            result = {"ok": False, "error": str(e), "error_type": type(e).__name__}
        if isinstance(result, Image):
            return result
        return encode_result(result)

    mcp.tool()(wrapped)
    return wrapped


@_tool
def ping(target: Target = "native") -> str:
    """Heartbeat: current frame number and guest cycle count."""
    return get_client(target).ping()


@_tool
def read_ram(addr: int | str, length: int, target: Target = "native") -> str:
    """Read bytes from PS1 address space; returns {addr, length, hex}."""
    data = get_client(target).read_ram(parse_addr(addr), length)
    return {"addr": parse_addr(addr), "length": length, "hex": data.hex()}


@_tool
def write_ram(addr: int | str, val: int, target: Target = "native") -> str:
    """Write one byte to PS1 address space."""
    get_client(target).write_ram_byte(parse_addr(addr), val)
    return {"ok": True, "addr": parse_addr(addr), "val": val}


@_tool
def press(buttons: int, frames: int = 6, port: int = 1, target: Target = "native") -> str:
    """Press pad buttons for `frames` frames then auto-release (controller `port`, not the TCP port)."""
    return get_client(target).press(buttons, frames=frames, port=port)


@_tool
def set_input(
    buttons: int,
    frames: int | None = None,
    lx: int | None = None,
    ly: int | None = None,
    rx: int | None = None,
    ry: int | None = None,
    target: Target = "native",
) -> str:
    """Override pad1 buttons/axes; holds until clear_input (or frames expire on Beetle)."""
    axes = {k: v for k, v in (("lx", lx), ("ly", ly), ("rx", rx), ("ry", ry)) if v is not None}
    return get_client(target).set_input(buttons, frames=frames, **axes)


@_tool
def clear_input(port: int | None = None, target: Target = "native") -> str:
    """Remove input/axis overrides (controller `port` 1 or 2; default both)."""
    return get_client(target).clear_input(port=port)


@_tool
def input_route_clear(target: Target = "native") -> str:
    """Clear the queued input route."""
    return get_client(target).input_route_clear()


@_tool
def input_route_append(buttons: int, frames: int, target: Target = "native") -> str:
    """Append one (buttons, frames) step to the queued input route."""
    return get_client(target).input_route_append(buttons, frames)


@_tool
def input_route_start(at_frame: int | None = None, target: Target = "native") -> str:
    """Start the queued input route (optionally pinned to a specific guest frame)."""
    return get_client(target).input_route_start(at_frame=at_frame)


@_tool
def savestate_save(slot: int, target: Target = "native") -> str:
    """Save to savestate `slot`."""
    return get_client(target).savestate_save(slot)


@_tool
def savestate_load(slot: int, target: Target = "native") -> str:
    """Load savestate `slot` (applied asynchronously at the next block boundary)."""
    return get_client(target).savestate_load(slot)


@_tool
def savestate_status(target: Target = "native") -> str:
    """Query whether the last savestate op has applied."""
    return get_client(target).savestate_status()


@_tool
def wtrace_range(lo: int | str, hi: int | str, target: Target = "native") -> str:
    """Set the RAM-write trace range."""
    return get_client(target).wtrace_range(parse_addr(lo), parse_addr(hi))


@_tool
def wtrace_dump(
    addr_lo: int | str | None = None,
    addr_hi: int | str | None = None,
    pc_lo: int | str | None = None,
    pc_hi: int | str | None = None,
    frame_lo: int | None = None,
    frame_hi: int | None = None,
    count: int | None = None,
    newest: int | None = None,
    fields: list[str] | None = None,
    target: Target = "native",
) -> str:
    """Dump RAM-write trace entries; always pass addr_lo/addr_hi when hunting a specific buffer.

    `fields` projects each entry down to the given field names (in that
    order) client-side -- most calls only need a few of the 26 columns
    (see psxrecomp/runtime/src/debug_server.c:handle_wtrace_dump).
    """
    resp = get_client(target).wtrace_dump(
        addr_lo=None if addr_lo is None else parse_addr(addr_lo),
        addr_hi=None if addr_hi is None else parse_addr(addr_hi),
        pc_lo=None if pc_lo is None else parse_addr(pc_lo),
        pc_hi=None if pc_hi is None else parse_addr(pc_hi),
        frame_lo=frame_lo,
        frame_hi=frame_hi,
        count=count,
        newest=newest,
    )
    if fields and "entries" in resp:
        resp["entries"] = [{f: entry[f] for f in fields} for entry in resp["entries"]]
    return resp


@_tool
def wtrace_clear(target: Target = "native") -> str:
    """Reset the RAM-write trace ring."""
    return get_client(target).wtrace_clear()


@_tool
def overlay_loader_status(target: Target = "native") -> str:
    """Native-only: current overlay loader state."""
    return get_client(target).overlay_loader_status()


@_tool
def overlay_static_entries(addr_lo: int | str, addr_hi: int | str, target: Target = "native") -> str:
    """Native-only: which static overlay images ran in [addr_lo, addr_hi)."""
    return get_client(target).overlay_static_entries(parse_addr(addr_lo), parse_addr(addr_hi))


@_tool
def screenshot(target: Target = "native"):
    """Capture the current display as a PNG, returned as image content."""
    client = get_client(target)
    fd, path = tempfile.mkstemp(suffix=".png")
    os.close(fd)
    try:
        client.screenshot_file(path)
        data = Path(path).read_bytes()
    finally:
        Path(path).unlink(missing_ok=True)
    return Image(data=data, format="png")


@_tool
def launch(target: Target = "native", timeout_s: float = 50.0, poll_s: float = 0.5) -> str:
    """Cold-boot the backing process for `target` and wait for its debug server to answer.

    native only -- beetle runs under RetroArch/libretro and has no launch
    recipe here. Redirects the process's stdout/stderr to
    <repo>/<target>_debug.log (overwritten each launch) so a crash leaves a
    paper trail instead of vanishing silently (TASK-018 session 4 hit an
    unexplained native-process death with nothing captured).
    """
    if target != "native":
        raise NotImplementedError(f"launch is not implemented for target={target!r} (beetle runs under RetroArch)")

    host, port = _default_endpoint(target)
    log_path = REPO_ROOT / f"{target}_debug.log"
    binary = sh.Command(str(REPO_ROOT / PSX_BINARY))
    proc = binary(
        "--headless",
        "--renderer",
        "software",
        "--bios",
        PSX_BIOS,
        "--disc",
        PSX_DISC,
        "--debug-port",
        str(port),
        _bg=True,
        _out=str(log_path),
        _err=str(log_path),
        _env={"PSX_BIOS_HLE": "0"},
        _cwd=str(REPO_ROOT),
    )
    client = get_client(target)
    client.close()
    deadline = time.time() + timeout_s
    while time.time() < deadline:
        try:
            resp = client.ping()
            return {"ok": True, "pid": proc.pid, "host": host, "port": port, "log": str(log_path), **resp}
        except (ConnectionRefusedError, OSError):
            client.close()
            time.sleep(poll_s)
    raise RuntimeError(f"debug server for {target!r} did not come up within {timeout_s}s (see {log_path})")


@_tool
def call(cmd: str, params: dict[str, Any] | None = None, target: Target = "native") -> str:
    """Generic pass-through: send any other command by name with arbitrary params."""
    return get_client(target).call(cmd, **(params or {}))


@_tool
def list_commands(name: str | None = None) -> str:
    """List commands from TCP_COMMANDS.md's generated index: name, native/beetle coverage, prose."""
    rows = parse_command_index(TCP_COMMANDS_MD.read_text())
    if name:
        needle = name.lower()
        rows = [row for row in rows if needle in row["name"].lower()]
    return rows


def main() -> None:
    mcp.run()


if __name__ == "__main__":
    main()
