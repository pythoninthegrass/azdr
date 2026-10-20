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


class SavestateClient:
    """Fake whose savestate_status generation advances `lag` polls after a load."""

    def __init__(self, lag: int = 2):
        self.generation = 5
        self.lag = lag
        self.loads: list[int] = []
        self._polls_since_load: int | None = None

    def savestate_load(self, slot: int) -> dict:
        self.loads.append(slot)
        self._polls_since_load = 0
        return {}

    def savestate_status(self) -> dict:
        if self._polls_since_load is not None:
            self._polls_since_load += 1
            if self._polls_since_load > self.lag:
                self.generation += 1
                self._polls_since_load = None
        return {"generation": self.generation, "pending": False, "last_ok": 1, "last_slot": 0}


def test_load_savestate_waits_for_generation_to_advance():
    client = SavestateClient(lag=3)
    gen = anchors.load_savestate(client, 6)
    assert client.loads == [6]
    assert gen == 6


def test_load_savestate_times_out_when_generation_never_advances():
    client = SavestateClient(lag=10**9)
    with pytest.raises(RuntimeError):
        anchors.load_savestate(client, 6, timeout_s=0.0)


def test_continue_route_uses_only_cross_and_idle():
    route = anchors.continue_from_card_route()
    assert {mask for mask, _ in route} <= {anchors.BTN_CROSS, 0xFFFF}


def test_continue_route_holds_every_cross_at_least_six_frames():
    route = anchors.continue_from_card_route()
    assert all(frames >= 6 for mask, frames in route if mask == anchors.BTN_CROSS)


def test_continue_route_presses_cross_four_times():
    route = anchors.continue_from_card_route()
    assert sum(1 for mask, _ in route if mask == anchors.BTN_CROSS) == 4


def test_prepare_card_dir_copies_fixture_as_card1(tmp_path):
    fixture = tmp_path / "fixture.mcd"
    fixture.write_bytes(b"card-bytes")
    dest = tmp_path / "run"
    anchors.prepare_card_dir(fixture, dest)
    assert (dest / "card1.mcd").read_bytes() == b"card-bytes"


def test_prepare_card_dir_resets_a_previously_modified_card(tmp_path):
    fixture = tmp_path / "fixture.mcd"
    fixture.write_bytes(b"original")
    dest = tmp_path / "run"
    dest.mkdir()
    (dest / "card1.mcd").write_bytes(b"modified-by-a-game-save")
    anchors.prepare_card_dir(fixture, dest)
    assert (dest / "card1.mcd").read_bytes() == b"original"


def test_prepare_card_dir_leaves_fixture_untouched(tmp_path):
    fixture = tmp_path / "fixture.mcd"
    fixture.write_bytes(b"original")
    anchors.prepare_card_dir(fixture, tmp_path / "run")
    assert fixture.read_bytes() == b"original"


if __name__ == "__main__":
    sys.exit(pytest.main([__file__, "-v"]))
