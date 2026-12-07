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


class GotoClient:
    """Fake boot: the tower room and loaded flag appear after `ready_after` ROOM reads."""

    def __init__(self, frame: int = 170, ready_after: int = 3, placed_after: int = 0):
        self.frame = frame
        self.ready_after = ready_after
        self.placed_after = placed_after
        self._room_reads = 0
        self._pos_reads = 0
        self.calls: list[tuple] = []

    def ping(self) -> dict:
        return {"frame": self.frame}

    def input_route_clear(self) -> None:
        self.calls.append(("route_clear",))

    def input_route_append(self, buttons: int, frames: int) -> None:
        self.calls.append(("route_append", buttons, frames))

    def input_route_start(self, at_frame: int | None = None) -> None:
        self.calls.append(("route_start", at_frame))

    def read_ram(self, addr: int, length: int) -> bytes:
        if addr == anchors.ROOM_ID_ADDR:
            self._room_reads += 1
            return bytes([0x11 if self._room_reads > self.ready_after else 0])
        if addr == anchors.ROOM_LOADED_ADDR:
            return (0x800EA000 if self._room_reads > self.ready_after else 0).to_bytes(length, "little")
        if addr == anchors.SETTLE_ADDR:
            self._pos_reads += 1
            placed = self._pos_reads > self.placed_after
            return (b"\x00\x00\x00\x00\x20\x06\xe0\x08" if placed else b"\x00" * 8)[:length]
        return b"\x00" * length

    def savestate_save(self, slot: int) -> dict:
        self.calls.append(("save", slot))
        return {}

    def screenshot_file(self, path: str) -> dict:
        self.calls.append(("shot", path))
        return {}


def test_wait_for_room_returns_once_room_and_loaded_flag_agree():
    client = GotoClient(ready_after=3)
    anchors.wait_for_room(client, 0x11)
    assert client._room_reads > 3


def test_wait_for_room_times_out_when_room_never_loads():
    client = GotoClient(ready_after=10**9)
    with pytest.raises(RuntimeError):
        anchors.wait_for_room(client, 0x11, timeout_s=0.0)


def test_goto_tower2f_pins_route_start_to_title_skip_frame():
    client = GotoClient()
    anchors.goto_tower2f(client, shot_dir=Path("/nonexistent"))
    assert ("route_start", anchors.TITLE_SKIP_FRAME) in client.calls


def test_goto_tower2f_refuses_when_boot_is_already_past_the_pinned_frame():
    client = GotoClient(frame=anchors.TITLE_SKIP_FRAME + 1)
    with pytest.raises(RuntimeError):
        anchors.goto_tower2f(client, shot_dir=Path("/nonexistent"))


def test_wait_for_hero_placed_ignores_an_all_zero_position():
    client = GotoClient(placed_after=4)
    anchors.wait_for_hero_placed(client)
    assert client._pos_reads > 4


def test_wait_for_hero_placed_times_out_when_position_stays_zero():
    client = GotoClient(placed_after=10**9)
    with pytest.raises(RuntimeError):
        anchors.wait_for_hero_placed(client, timeout_s=0.0)


def test_goto_tower2f_waits_for_hero_placement_before_saving():
    client = GotoClient(placed_after=6)
    anchors.goto_tower2f(client, shot_dir=Path("/nonexistent"))
    assert client._pos_reads > 6
    assert ("save", anchors.ANCHOR_SLOTS["tower2f"]) in client.calls


def test_goto_tower2f_saves_anchor_slot_then_screenshots():
    client = GotoClient()
    anchors.goto_tower2f(client, shot_dir=Path("/nonexistent"))
    names = [c[0] for c in client.calls]
    assert names.index("save") < names.index("shot")
    assert ("save", anchors.ANCHOR_SLOTS["tower2f"]) in client.calls


def test_anchors_drop_gymtown_and_reserve_its_slot():
    assert "gymtown" not in anchors.ANCHORS
    assert anchors.GYMTOWN_RESERVED_SLOT not in anchors.ANCHOR_SLOTS.values()


class StreetClient(RecordingClient):
    """RecordingClient that also reports the real room byte and a placed hero."""

    def __init__(self, room: int = 0x16, pos: bytes = b"\x00\x00\x00\x00\x00\x0e\x20\x0e"):
        super().__init__()
        self.room = room
        self.pos = pos

    def read_ram(self, addr: int, length: int) -> bytes:
        if addr == anchors.ROOM_ID_ADDR:
            return bytes([self.room])
        if addr == anchors.SETTLE_ADDR:
            return self.pos[:length]
        return super().read_ram(addr, length)


def test_street_descriptor_words_are_written_little_endian_at_their_addresses():
    client = StreetClient()
    anchors.warp_to_street(client)
    written = dict(client.writes)
    for addr, value in anchors.STREET_DOOR_DESCRIPTOR.items():
        assert written[addr] == value.to_bytes(4, "little")


def test_street_descriptor_is_staged_before_the_pending_flag():
    client = StreetClient()
    anchors.warp_to_street(client)
    addrs = [a for a, _ in client.writes]
    for addr in anchors.STREET_DOOR_DESCRIPTOR:
        assert addrs.index(addr) < addrs.index(anchors.DOOR_PENDING_FLAG_ADDR)
    assert addrs[-1] == anchors.DOOR_PENDING_FLAG_ADDR


def test_warp_to_street_stages_shell_room_and_street_coords():
    client = StreetClient()
    anchors.warp_to_street(client)
    written = dict(client.writes)
    assert written[anchors.DOOR_PENDING_ROOM_ADDR] == (0x0B).to_bytes(2, "little")
    assert written[anchors.WARP_COORDS_ADDR][:4] == (0xE00).to_bytes(2, "little") + (0xE20).to_bytes(2, "little")


def test_warp_to_street_fails_when_the_hero_stays_at_the_old_position():
    house_pos = b"\x00\x00\x00\x00\xe0\x04\x6c\x03"
    client = StreetClient(pos=house_pos)
    with pytest.raises(RuntimeError):
        anchors.warp_to_street(client, timeout_s=0.0)


def test_warp_to_street_fails_when_the_real_street_room_never_loads():
    client = StreetClient(room=0x17)
    with pytest.raises(RuntimeError):
        anchors.warp_to_street(client, timeout_s=0.0)


def test_new_game_route_uses_only_cross_down_and_idle():
    route = anchors.new_game_route()
    assert {mask for mask, _ in route} <= {anchors.BTN_CROSS, anchors.BTN_DOWN, 0xFFFF}


def test_new_game_route_holds_every_press_at_least_six_frames():
    route = anchors.new_game_route()
    assert all(frames >= 6 for mask, frames in route if mask != 0xFFFF)


def test_new_game_route_selects_new_game_then_end_with_five_downs():
    route = anchors.new_game_route()
    assert sum(1 for mask, _ in route if mask == anchors.BTN_DOWN) == 5


def test_new_game_route_outlasts_the_measured_wait_for_player_control():
    route = anchors.new_game_route()
    assert sum(frames for _, frames in route) >= anchors.NEW_GAME_CONTROL_FRAMES


def test_route_end_frame_adds_the_pinned_start_to_the_route_length():
    route = [(anchors.BTN_CROSS, 6), (0xFFFF, 10)]
    assert anchors.route_end_frame(route) == anchors.TITLE_SKIP_FRAME + 16


class StreetGotoClient(RecordingClient):
    """Fake boot for goto_street: frames jump forward on every ping; the room flips to the street once the warp flag is written."""

    HOUSE_POS = b"\x00\x00\x00\x00\x80\x02\x00\x03"
    STREET_POS = b"\x00\x00\x00\x00\x00\x0e\x20\x0e"

    def __init__(self, frame: int = 170, house_room: int = 0x17):
        super().__init__()
        self.frame = frame
        self.house_room = house_room
        self.calls: list[tuple] = []
        self._warped_loaded_reads = 0

    def _warped(self) -> bool:
        return any(a == anchors.DOOR_PENDING_FLAG_ADDR for a, _ in self.writes)

    def ping(self) -> dict:
        frame = self.frame
        self.frame += 5000
        return {"frame": frame}

    def input_route_clear(self) -> None:
        self.calls.append(("route_clear",))

    def input_route_append(self, buttons: int, frames: int) -> None:
        self.calls.append(("route_append", buttons, frames))

    def input_route_start(self, at_frame: int | None = None) -> None:
        self.calls.append(("route_start", at_frame))

    def read_ram(self, addr: int, length: int) -> bytes:
        if addr == anchors.ROOM_LOADED_ADDR:
            if not self._warped():
                return (1).to_bytes(length, "little")
            self._warped_loaded_reads += 1
            return (0 if self._warped_loaded_reads == 1 else 1).to_bytes(length, "little")
        if addr == anchors.ROOM_ID_ADDR:
            return bytes([0x16 if self._warped() else self.house_room])
        if addr == anchors.SETTLE_ADDR:
            return (self.STREET_POS if self._warped() else self.HOUSE_POS)[:length]
        return super().read_ram(addr, length)

    def savestate_save(self, slot: int) -> dict:
        self.calls.append(("save", slot, self._warped()))
        return {}

    def screenshot_file(self, path: str) -> dict:
        self.calls.append(("shot", path))
        return {}


def test_goto_street_pins_route_start_to_title_skip_frame():
    client = StreetGotoClient()
    anchors.goto_street(client, shot_dir=Path("/nonexistent"))
    assert ("route_start", anchors.TITLE_SKIP_FRAME) in client.calls


def test_goto_street_refuses_when_boot_is_already_past_the_pinned_frame():
    client = StreetGotoClient(frame=anchors.TITLE_SKIP_FRAME)
    with pytest.raises(RuntimeError):
        anchors.goto_street(client, shot_dir=Path("/nonexistent"))


def test_goto_street_does_not_warp_unless_the_opening_house_loaded():
    client = StreetGotoClient(house_room=0x01)
    with pytest.raises(RuntimeError):
        anchors.goto_street(client, shot_dir=Path("/nonexistent"), timeout_s=0.0)
    assert client.writes == []


def test_goto_street_saves_the_street_slot_after_the_warp_then_screenshots():
    client = StreetGotoClient()
    anchors.goto_street(client, shot_dir=Path("/nonexistent"))
    names = [c[0] for c in client.calls]
    assert ("save", anchors.ANCHOR_SLOTS["street"], True) in client.calls
    assert names.index("save") < names.index("shot")


if __name__ == "__main__":
    sys.exit(pytest.main([__file__, "-v"]))
