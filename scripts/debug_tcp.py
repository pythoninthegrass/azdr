"""Minimal JSON-over-newline client for psxrecomp's native TCP debug server.

Owned here per TASK-018 AC#3 instead of importing psxrecomp/tools/debug_client.py,
so anchors.py has no dependency on that tool's CLI/REPL surface.

Protocol (psxrecomp/docs/TCP_COMMANDS.md): one JSON object per line in,
one JSON object back on the same connection. A persistent socket is kept
across calls; every request still gets a monotonic `id`.
"""

from __future__ import annotations

import json
import socket
from dataclasses import dataclass
from typing import Any


class DebugServerError(RuntimeError):
    def __init__(self, cmd: str, error: str):
        super().__init__(f"{cmd}: {error}")
        self.cmd = cmd
        self.error = error


class ConnectionDropped(RuntimeError):
    """Server closed the socket mid-response.

    Observed around `savestate op=load`: the load itself sometimes acks
    fine, but the very next request on that connection (or occasionally the
    load's own ack) gets a zero-byte recv instead of a response -- the
    request still applies server-side (confirmed via savestate_status on a
    fresh connection), only the client-visible response is lost. Reproduced
    directly against the native debug server 2026-10-16 (TASK-018 Phase 1).
    DebugClient.call() retries once on a fresh connection rather than
    silently eating this.
    """


@dataclass
class DebugClient:
    host: str = "127.0.0.1"
    port: int = 4370
    timeout: float = 10.0
    _sock: socket.socket | None = None
    _next_id: int = 1

    def connect(self) -> "DebugClient":
        s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        s.settimeout(self.timeout)
        s.connect((self.host, self.port))
        self._sock = s
        return self

    def close(self) -> None:
        if self._sock is not None:
            self._sock.close()
            self._sock = None

    def __enter__(self) -> "DebugClient":
        return self.connect()

    def __exit__(self, *exc) -> None:
        self.close()

    def call(self, cmd: str, _retry: bool = True, **params: Any) -> dict:
        """Send one command, return its response dict (raises on ok:false).

        Retries once on a fresh connection if the server drops the socket
        with no bytes (see ConnectionDropped) -- known to happen around
        `savestate op=load`.
        """
        if self._sock is None:
            self.connect()
        req = {"id": self._next_id, "cmd": cmd, **params}
        self._next_id += 1
        line = (json.dumps(req) + "\n").encode()
        assert self._sock is not None
        try:
            self._sock.sendall(line)
            resp = self._read_one_json()
        except (ConnectionDropped, ConnectionError, OSError):
            self.close()
            if not _retry:
                raise
            self.connect()
            return self.call(cmd, _retry=False, **params)
        if not resp.get("ok", False):
            raise DebugServerError(cmd, resp.get("error", "unknown error"))
        return resp

    def _read_one_json(self) -> dict:
        """Read exactly one JSON object, brace-counted and string-aware.

        Needed because a single response (e.g. read_ram over a large range)
        can be megabytes and span many recv() calls; a naive readline/split
        would also break on literal newline-free JSON with embedded quotes.
        """
        assert self._sock is not None
        buf = bytearray()
        pos = 0
        depth = 0
        in_str = False
        esc = False
        started = False
        while True:
            chunk = self._sock.recv(1 << 20)
            if not chunk:
                if not buf:
                    raise ConnectionDropped("server closed connection with no response")
                break
            buf.extend(chunk)
            n = len(buf)
            while pos < n:
                if in_str:
                    if esc:
                        esc = False
                        pos += 1
                        continue
                    q = buf.find(b'"', pos)
                    bs = buf.find(b"\\", pos)
                    if q == -1 and bs == -1:
                        pos = n
                        break
                    if bs != -1 and (q == -1 or bs < q):
                        esc = True
                        pos = bs + 1
                        continue
                    in_str = False
                    pos = q + 1
                    continue
                c = buf[pos]
                if c == 0x22:
                    in_str = True
                elif c == 0x7B:
                    depth += 1
                    started = True
                elif c == 0x7D:
                    depth -= 1
                    if started and depth == 0:
                        return json.loads(buf[: pos + 1].decode())
                pos += 1
        return json.loads(buf.decode().strip())

    # -- typed convenience wrappers for the commands anchors.py needs --

    def ping(self) -> dict:
        return self.call("ping")

    def read_ram(self, addr: int, length: int) -> bytes:
        resp = self.call("read_ram", addr=f"0x{addr:08X}", len=length)
        return bytes.fromhex(resp["hex"])

    def write_ram_byte(self, addr: int, val: int) -> None:
        self.call("write_ram", addr=f"0x{addr:08X}", val=val)

    def write_ram(self, addr: int, data: bytes) -> None:
        """Write a run of bytes one byte at a time (write_ram is single-byte)."""
        for i, b in enumerate(data):
            self.call("write_ram", addr=f"0x{addr + i:08X}", val=b)

    def press(self, buttons: int, frames: int = 6, port: int = 1) -> dict:
        return self.call("press", buttons=buttons, frames=frames, port=port)

    def set_input(self, buttons: int, frames: int | None = None, **axes: int) -> dict:
        kwargs: dict[str, Any] = dict(axes)
        if frames is not None:
            kwargs["frames"] = frames
        return self.call("set_input", buttons=f"0x{buttons:04X}", **kwargs)

    def clear_input(self, port: int | None = None) -> dict:
        kwargs = {} if port is None else {"port": port}
        return self.call("clear_input", **kwargs)

    def input_route_clear(self) -> dict:
        return self.call("input_route_clear")

    def input_route_append(self, buttons: int, frames: int) -> dict:
        return self.call("input_route_append", buttons=buttons, frames=frames)

    def input_route_start(self, at_frame: int | None = None) -> dict:
        kwargs = {} if at_frame is None else {"at_frame": at_frame}
        return self.call("input_route_start", **kwargs)

    def input_route_status(self) -> dict:
        return self.call("input_route_status")

    def input_route_stop(self) -> dict:
        return self.call("input_route_stop")

    def savestate_save(self, slot: int) -> dict:
        return self.call("savestate", op="save", slot=slot)

    def savestate_load(self, slot: int) -> dict:
        return self.call("savestate", op="load", slot=slot)

    def savestate_status(self) -> dict:
        return self.call("savestate_status")

    def screenshot_file(self, path: str) -> dict:
        return self.call("screenshot_file", path=path)

    def wtrace_range(self, lo: int, hi: int) -> dict:
        return self.call("wtrace_range", lo=f"0x{lo:08X}", hi=f"0x{hi:08X}")

    def wtrace_dump(
        self,
        addr_lo: int | None = None,
        addr_hi: int | None = None,
        pc_lo: int | None = None,
        pc_hi: int | None = None,
        frame_lo: int | None = None,
        frame_hi: int | None = None,
        count: int | None = None,
        newest: int | None = None,
    ) -> dict:
        kwargs: dict[str, Any] = {}
        if addr_lo is not None:
            kwargs["addr_lo"] = f"0x{addr_lo:08X}"
        if addr_hi is not None:
            kwargs["addr_hi"] = f"0x{addr_hi:08X}"
        if pc_lo is not None:
            kwargs["pc_lo"] = f"0x{pc_lo:08X}"
        if pc_hi is not None:
            kwargs["pc_hi"] = f"0x{pc_hi:08X}"
        if frame_lo is not None:
            kwargs["frame_lo"] = frame_lo
        if frame_hi is not None:
            kwargs["frame_hi"] = frame_hi
        if count is not None:
            kwargs["count"] = count
        if newest is not None:
            kwargs["newest"] = newest
        return self.call("wtrace_dump", **kwargs)

    def wtrace_clear(self) -> dict:
        return self.call("wtrace_clear")

    def overlay_loader_status(self) -> dict:
        return self.call("overlay_loader_status")

    def overlay_static_entries(self, addr_lo: int, addr_hi: int) -> dict:
        return self.call(
            "overlay_static_entries", addr_lo=f"0x{addr_lo:08X}", addr_hi=f"0x{addr_hi:08X}"
        )
