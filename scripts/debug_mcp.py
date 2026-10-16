#!/usr/bin/env -S uv run --script

# /// script
# requires-python = ">=3.13,<3.14"
# dependencies = [
#     "mcp>=2.3.0,<3",
#     "python-decouple>=3.8",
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
    docs/development.md#tcp-debug-servers-native-and-beetle):
        DEBUG_MCP_NATIVE_HOST   default 127.0.0.1
        DEBUG_MCP_NATIVE_PORT   default 4370
        DEBUG_MCP_BEETLE_HOST   default 127.0.0.1
        DEBUG_MCP_BEETLE_PORT   default 4380

    Each tool takes `target` ("native" or "beetle"); connections are opened
    lazily on first use and kept open across calls, one per target.
"""

from __future__ import annotations

import os
import re
import sys
import tempfile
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
    """Register `fn` as an MCP tool and return the plain function (so tests can call it directly)."""
    mcp.tool()(fn)
    return fn


@_tool
def ping(target: Target = "native") -> dict:
    """Heartbeat: current frame number and guest cycle count."""
    return get_client(target).ping()


@_tool
def read_ram(addr: int | str, length: int, target: Target = "native") -> dict:
    """Read bytes from PS1 address space; returns {addr, length, hex}."""
    data = get_client(target).read_ram(parse_addr(addr), length)
    return {"addr": parse_addr(addr), "length": length, "hex": data.hex()}


@_tool
def write_ram(addr: int | str, val: int, target: Target = "native") -> dict:
    """Write one byte to PS1 address space."""
    get_client(target).write_ram_byte(parse_addr(addr), val)
    return {"ok": True, "addr": parse_addr(addr), "val": val}


@_tool
def press(buttons: int, frames: int = 6, port: int = 1, target: Target = "native") -> dict:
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
) -> dict:
    """Override pad1 buttons/axes; holds until clear_input (or frames expire on Beetle)."""
    axes = {k: v for k, v in (("lx", lx), ("ly", ly), ("rx", rx), ("ry", ry)) if v is not None}
    return get_client(target).set_input(buttons, frames=frames, **axes)


@_tool
def clear_input(port: int | None = None, target: Target = "native") -> dict:
    """Remove input/axis overrides (controller `port` 1 or 2; default both)."""
    return get_client(target).clear_input(port=port)


@_tool
def input_route_clear(target: Target = "native") -> dict:
    """Clear the queued input route."""
    return get_client(target).input_route_clear()


@_tool
def input_route_append(buttons: int, frames: int, target: Target = "native") -> dict:
    """Append one (buttons, frames) step to the queued input route."""
    return get_client(target).input_route_append(buttons, frames)


@_tool
def input_route_start(at_frame: int | None = None, target: Target = "native") -> dict:
    """Start the queued input route (optionally pinned to a specific guest frame)."""
    return get_client(target).input_route_start(at_frame=at_frame)


@_tool
def savestate_save(slot: int, target: Target = "native") -> dict:
    """Save to savestate `slot`."""
    return get_client(target).savestate_save(slot)


@_tool
def savestate_load(slot: int, target: Target = "native") -> dict:
    """Load savestate `slot` (applied asynchronously at the next block boundary)."""
    return get_client(target).savestate_load(slot)


@_tool
def savestate_status(target: Target = "native") -> dict:
    """Query whether the last savestate op has applied."""
    return get_client(target).savestate_status()


@_tool
def wtrace_range(lo: int | str, hi: int | str, target: Target = "native") -> dict:
    """Set the RAM-write trace range."""
    return get_client(target).wtrace_range(parse_addr(lo), parse_addr(hi))


@_tool
def wtrace_dump(
    addr_lo: int | str | None = None,
    addr_hi: int | str | None = None,
    count: int | None = None,
    newest: int | None = None,
    target: Target = "native",
) -> dict:
    """Dump RAM-write trace entries; always pass addr_lo/addr_hi when hunting a specific buffer."""
    return get_client(target).wtrace_dump(
        addr_lo=None if addr_lo is None else parse_addr(addr_lo),
        addr_hi=None if addr_hi is None else parse_addr(addr_hi),
        count=count,
        newest=newest,
    )


@_tool
def wtrace_clear(target: Target = "native") -> dict:
    """Reset the RAM-write trace ring."""
    return get_client(target).wtrace_clear()


@_tool
def overlay_loader_status(target: Target = "native") -> dict:
    """Native-only: current overlay loader state."""
    return get_client(target).overlay_loader_status()


@_tool
def overlay_static_entries(addr_lo: int | str, addr_hi: int | str, target: Target = "native") -> dict:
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
def call(cmd: str, params: dict[str, Any] | None = None, target: Target = "native") -> dict:
    """Generic pass-through: send any other command by name with arbitrary params."""
    return get_client(target).call(cmd, **(params or {}))


@_tool
def list_commands(name: str | None = None) -> list[dict[str, Any]]:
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
