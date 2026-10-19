#!/usr/bin/env -S uv run --script

# /// script
# requires-python = ">=3.13,<3.14"
# dependencies = [
#     "python-decouple>=3.8",
#     "sh>=2.2.2",
#     "pytest>=8.3.0",
# ]
# [tool.uv]
# exclude-newer = "2026-10-15T00:00:00Z"
# ///

# pyright: reportMissingImports=false

"""Tests scripts/anchors.py's warp staging against a recording fake client."""

import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))

import anchors
import pytest


class RecordingClient:
    """Records write_ram calls in order; reads report a cycled room-load flag."""

    def __init__(self):
        self.writes: list[tuple[int, bytes]] = []
        self._reads = 0

    def write_ram(self, addr: int, data: bytes) -> None:
        self.writes.append((addr, data))

    def read_ram(self, addr: int, length: int) -> bytes:
        if addr == anchors.ROOM_LOADED_ADDR:
            self._reads += 1
            return (0 if self._reads == 1 else 1).to_bytes(length, "little")
        return b"\x00" * length


@pytest.fixture(autouse=True)
def no_sleep(monkeypatch):
    monkeypatch.setattr(anchors.time, "sleep", lambda _s: None)


def test_warp_writes_flag_last():
    client = RecordingClient()
    anchors.warp_to_room(client, room=0x0C, x=800, z=608)
    assert client.writes[-1][0] == anchors.DOOR_PENDING_FLAG_ADDR


def test_warp_stages_coords_as_little_endian_s16_x_z_height():
    client = RecordingClient()
    anchors.warp_to_room(client, room=0x0C, x=800, z=-2, height=5)
    coords = dict(client.writes)[anchors.WARP_COORDS_ADDR]
    assert coords == (800).to_bytes(2, "little") + (0xFFFE).to_bytes(2, "little") + (5).to_bytes(2, "little")


def test_warp_leaves_shared_flags_word_alone():
    client = RecordingClient()
    anchors.warp_to_room(client, room=0x0C, x=800, z=608)
    flags_addr = anchors.WARP_COORDS_ADDR + 6
    assert all(not (a <= flags_addr < a + len(d)) for a, d in client.writes)


def test_warp_stages_room_before_flag():
    client = RecordingClient()
    anchors.warp_to_room(client, room=0x0C, x=800, z=608)
    addrs = [a for a, _ in client.writes]
    assert addrs.index(anchors.DOOR_PENDING_ROOM_ADDR) < addrs.index(anchors.DOOR_PENDING_FLAG_ADDR)
    assert dict(client.writes)[anchors.DOOR_PENDING_ROOM_ADDR] == (0x0C).to_bytes(2, "little")


if __name__ == "__main__":
    sys.exit(pytest.main([__file__, "-v"]))
