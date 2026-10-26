#!/usr/bin/env -S uv run --script

# /// script
# requires-python = ">=3.13,<3.14"
# dependencies = [
#     "python-decouple>=3.8",
#     "sh>=2.2.2",
# ]
# [tool.uv]
# exclude-newer = "2026-10-15T00:00:00Z"
# ///

# pyright: reportMissingImports=false

"""
Usage:
    anchors.py <launch|goto|verify|run-all|doorway-probe> [args...]

Args:
    launch                  Cold-boot the native runtime (headless, software
                             renderer) and wait for the debug server to answer.
    goto <anchor>            Drive from the nearest prior anchor (or boot) to
                             <anchor> and save a debug-server savestate for it.
                             Anchors: street, tower2f, towermid, boss1; street and
                             tower2f are implemented. street cold-boots New Game
                             with the default name, plays the opening cutscenes
                             with frame-pinned CROSS presses, then warps (slot 3).
                             tower2f cold-boots on a fresh copy of
                             scripts/fixtures/card1_tower2f.mcd in saves/anchors/card
                             (--memcard-dir), frame-pins the title -> Continue
                             route, and saves slot 4 plus saves/anchors/tower2f.png.
    verify <anchor>          Load <anchor>'s savestate, run the settle guard,
                             and write a Rule-5 screenshot to confirm it.
    run-all                  Cold boot through all four anchors in order.
    doorway-probe            Diagnostic only (TASK-018 AC#4): reload the
                             house savestate and wtrace the house/street
                             transition to find the structural signal the
                             blind-walking approach in TASK-010 missed.

Note:
    TASK-018 PEP 723 script: drives psxrecomp's native debug server from a
    cold boot to a fixed set of named savestate anchors (see ANCHORS below),
    instead of TASK-010's seven sessions of ad hoc hand-steered navigation.

    Config (python-decouple, .env or environment):
        DEBUG_PORT      default 4370
        PSX_BIOS        default disc/SCPH1001.BIN
        PSX_DISC        default disc/azure-dreams.cue
        PSX_BINARY      default build-verify/Azure_Dreams

    Settle-guard pattern (reusable for any anchor consumer, TASK-018 AC#5):
    after a savestate load (async: applied at the next block boundary) or a
    scene transition, re-read a small RAM range (the hero position table,
    SETTLE_ADDR/SETTLE_LEN below) repeatedly until two consecutive reads
    agree, before sending any further input. See settle_guard() below.

    Hero position: 0x80083218, s16 X at bytes 4-5, s16 Z at bytes 6-7 of an
    8-byte read (TASK-010 SESSION 3). Relocates across scene transitions, so
    it is only used as a settle signal, not a cross-scene coordinate.
"""

import shutil
import sys
import time
from decouple import config
from pathlib import Path
from sh import ErrorReturnCode

sys.path.insert(0, str(Path(__file__).parent))
from debug_tcp import DebugClient  # noqa: E402

DEBUG_PORT = config("DEBUG_PORT", default=4370, cast=int)
PSX_BIOS = config("PSX_BIOS", default="disc/SCPH1001.BIN")
PSX_DISC = config("PSX_DISC", default="disc/azure-dreams.cue")
PSX_BINARY = config("PSX_BINARY", default="build-verify/Azure_Dreams")

REPO_ROOT = Path(__file__).resolve().parent.parent
SAVES_DIR = REPO_ROOT / "saves" / "scph1001"
SHOTS_DIR = REPO_ROOT / "saves" / "anchors"
CARD_DIR = SHOTS_DIR / "card"
TOWER2F_CARD = REPO_ROOT / "scripts" / "fixtures" / "card1_tower2f.mcd"

SETTLE_ADDR = 0x80083218
SETTLE_LEN = 8

# Room-loaded gate (TASK-018 AC#4 structural signal); see docs/development.md#task-018-room-loaded-signal.
ROOM_LOADED_ADDR = 0x8008333C
ROOM_LOADED_LEN = 4

# Door-trigger-fired signal, fires before ROOM_LOADED_ADDR; see docs/development.md#task-018-room-loaded-signal.
DOOR_PENDING_ROOM_ADDR = 0x80082E68
DOOR_PENDING_FLAG_ADDR = 0x80082E6E

# Destination coords (s16 X, Z, height) staged by FUN_80041094; the word after them is a shared flags word, see docs/development.md#task-018-room-loaded-signal
WARP_COORDS_ADDR = 0x80082E70

# Buttons are active-low bitmasks (press/set_input): 0xFFFF idle, clear the
# bit to press. Standard PS1 digital-pad bit layout, confirmed against
# TASK-010 SESSION 1/7 (0xffbf=DOWN, 0xffef=UP both reproduced live).
BTN_SELECT = 0xFFFF ^ (1 << 0)
BTN_START = 0xFFFF ^ (1 << 3)
BTN_UP = 0xFFFF ^ (1 << 4)
BTN_RIGHT = 0xFFFF ^ (1 << 5)
BTN_DOWN = 0xFFFF ^ (1 << 6)
BTN_LEFT = 0xFFFF ^ (1 << 7)
BTN_TRIANGLE = 0xFFFF ^ (1 << 12)
BTN_CIRCLE = 0xFFFF ^ (1 << 13)
BTN_CROSS = 0xFFFF ^ (1 << 14)
BTN_SQUARE = 0xFFFF ^ (1 << 15)

# Anchor order; each step is driven from the previous anchor's savestate
# (or from a cold boot for the first). Slot numbers are debug-server savestate slots (valid range 0..11).
# Anchor boots use the isolated CARD_DIR, so these slots never collide with the exploration slots in saves/scph1001.
ANCHORS = ["street", "tower2f", "towermid", "boss1"]
ANCHOR_SLOTS = {name: 3 + i for i, name in enumerate(ANCHORS)}
GYMTOWN_RESERVED_SLOT = 7  # TASK-040

# Words FUN_8003baf8 sets from a door descriptor, all three needed for the street warp (bisected live, see
# docs/development.md#task-018-street-warp): callback pointer, door-table entry pointer, descriptor X/Z offsets.
STREET_DOOR_DESCRIPTOR = {0x8006ADF0: 0x800812F8, 0x8006ADFC: 0x800D2670, 0x8006AE00: 0x03200180}
STREET_SHELL_ROOM = 0x0B
STREET_ROOM = 0x16
STREET_X = 0xE00
STREET_Z = 0xE20

# Real room id byte of the staging region (0x80082E6A is the bank); 0x11 is a tower floor.
ROOM_ID_ADDR = 0x80082E6B
TOWER_FLOOR_ROOM = 0x11
OPENING_HOUSE_ROOM = 0x17


def prepare_card_dir(fixture: Path, dest: Path) -> None:
    """Reset `dest` to hold `fixture` as card1.mcd so every boot starts from the same card."""
    dest.mkdir(parents=True, exist_ok=True)
    shutil.copyfile(fixture, dest / "card1.mcd")


def stop_debug_port_holder() -> None:
    """Kill any process already listening on DEBUG_PORT so a cold boot owns the port."""
    from sh import lsof, kill   # noqa

    try:
        pids = lsof("-ti", f"tcp:{DEBUG_PORT}", "-sTCP:LISTEN").split()
    except ErrorReturnCode:
        return
    for pid in pids:
        kill(pid)
    time.sleep(1.0)


def launch_process(memcard_dir: Path | None = None):
    """Cold-boot the native runtime headless and wait for the debug server."""
    from sh import Command

    binary = Command(str(REPO_ROOT / PSX_BINARY))
    memcard_args = ("--memcard-dir", str(memcard_dir)) if memcard_dir else ()
    proc = binary(
        *memcard_args,
        "--headless",
        "--renderer",
        "software",
        "--bios",
        PSX_BIOS,
        "--disc",
        PSX_DISC,
        "--debug-port",
        str(DEBUG_PORT),
        _bg=True,
        _env={"PSX_BIOS_HLE": "0"},
        _cwd=str(REPO_ROOT),
    )
    client = DebugClient(port=DEBUG_PORT)
    for _ in range(100):
        try:
            client.connect().ping()
            return proc, client
        except (ConnectionRefusedError, OSError):
            client.close()
            time.sleep(0.5)
    raise RuntimeError("debug server did not come up within 50s")


def settle_guard(
    client: DebugClient, addr: int = SETTLE_ADDR, length: int = SETTLE_LEN, max_attempts: int = 200, poll_s: float = 0.05
) -> bytes:
    """Re-read `addr` until two consecutive reads agree; return the settled value.

    Needed after a savestate load (applied asynchronously at the next block
    boundary, per debug_server.c's handle_savestate comment) or a scene
    transition, before sending any further input (TASK-017 AC#2 finding).
    """
    prev = client.read_ram(addr, length)
    for _ in range(max_attempts):
        time.sleep(poll_s)
        cur = client.read_ram(addr, length)
        if cur == prev:
            return cur
        prev = cur
    raise RuntimeError(f"settle guard did not converge after {max_attempts} reads")


def wait_for_room_load(client: DebugClient, timeout_s: float = 5.0, poll_s: float = 0.05) -> None:
    """Block until ROOM_LOADED_ADDR clears then goes nonzero again (TASK-018 AC#4)."""
    deadline = time.time() + timeout_s
    saw_clear = False
    while time.time() < deadline:
        val = int.from_bytes(client.read_ram(ROOM_LOADED_ADDR, ROOM_LOADED_LEN), "little")
        if val == 0:
            saw_clear = True
        elif saw_clear:
            return
        time.sleep(poll_s)
    raise RuntimeError(f"room-loaded flag did not cycle within {timeout_s}s")


def wait_for_door_pending(client: DebugClient, timeout_s: float = 5.0, poll_s: float = 0.02) -> int | None:
    """Poll DOOR_PENDING_FLAG_ADDR; return the staged destination room id once it fires, else None.
    Fires the instant a door's trigger volume is touched, see docs/development.md#task-018-room-loaded-signal."""
    deadline = time.time() + timeout_s
    while time.time() < deadline:
        if int.from_bytes(client.read_ram(DOOR_PENDING_FLAG_ADDR, 1), "little"):
            return int.from_bytes(client.read_ram(DOOR_PENDING_ROOM_ADDR, 2), "little")
        time.sleep(poll_s)
    return None


def wait_for_input_route(client: DebugClient, timeout_s: float = 10.0, poll_s: float = 0.02) -> None:
    """Block until a started input_route finishes (TASK-018 AC#6: press() used
    wall-clock frame durations, which raced the room-load boundary nondeterministically;
    input_route_* is frame-exact, see docs/development.md#task-018-room-loaded-signal."""
    deadline = time.time() + timeout_s
    while time.time() < deadline:
        if not client.input_route_status().get("active"):
            return
        time.sleep(poll_s)
    raise RuntimeError(f"input route did not finish within {timeout_s}s")


def step_through_house_doorway(client: DebugClient) -> None:
    """Drive the house doorway crossing (TASK-018 AC#4/AC#6) from slot 0's spawn,
    frame-exact via input_route_* pinned to a post-load frame.

    SESSION 3's open bug (diagonal BTN_RIGHT & BTN_UP masks don't reliably
    produce diagonal movement -- confirmed live, one run moves only X, another
    only Z) is why the old diagonal-hold route never crossed deterministically.
    Replaced with discrete cardinal steps: DOWN, LEFT x3, UP walks around the
    plant-pot obstruction to the doorway's approach corridor; RIGHT caps
    against a wall at local (825, 607); UP from that exact wall position
    reliably fires the transition (reproduced from a fresh slot-0 load twice
    in SESSION 4, cardinal-only, no diagonal masks). See
    docs/development.md#task-018-room-loaded-signal for the room topology
    this reaches (it is NOT the exterior street -- it enters the opening
    flashback sequence; further navigation from there is still open).
    """
    frame = client.ping()["frame"]
    route = (
        (BTN_DOWN, 20),
        (BTN_LEFT, 20),
        (BTN_LEFT, 20),
        (BTN_LEFT, 20),
        (BTN_UP, 20),
        (BTN_RIGHT, 10),
        (BTN_RIGHT, 10),
        (BTN_UP, 6),
    )
    client.input_route_clear()
    for mask, frames in route:
        client.input_route_append(mask, frames)
    client.input_route_start(at_frame=frame + 30)
    wait_for_input_route(client)
    settle_guard(client)


def warp_to_room(client: DebugClient, room: int, x: int, z: int, height: int = 0) -> None:
    """Stage a room load without walking: coords, then room, then the pending flag last."""
    coords = b"".join((v & 0xFFFF).to_bytes(2, "little") for v in (x, z, height))
    client.write_ram(WARP_COORDS_ADDR, coords)
    client.write_ram(DOOR_PENDING_ROOM_ADDR, (room & 0xFFFF).to_bytes(2, "little"))
    client.write_ram(DOOR_PENDING_FLAG_ADDR, b"\x01\x00")
    wait_for_room_load(client)
    settle_guard(client)


def load_savestate(client: DebugClient, slot: int, timeout_s: float = 5.0) -> int:
    """Load `slot` and block until savestate_status's generation advances; return the new generation.

    last_ok stays 1 across consecutive loads, so only the generation counter proves this load applied."""
    before = client.savestate_status()["generation"]
    client.savestate_load(slot)
    deadline = time.time() + timeout_s
    while True:
        status = client.savestate_status()
        if status["generation"] > before and not status.get("pending"):
            return status["generation"]
        if time.time() >= deadline:
            raise RuntimeError(f"savestate slot {slot} did not apply within {timeout_s}s: {status}")
        time.sleep(0.05)


# Boot-relative frame of the first CROSS: late enough to land on the intro cutscene (the Konami logo ends near 1600), which it skips.
TITLE_SKIP_FRAME = 2000
# Idle frames between CROSS presses on the title-to-Continue path; the first covers the skip to a fully drawn menu (measured near 600).
CONTINUE_MENU_IDLE_FRAMES = 650
# Continue to a ready slot picker (black screen until about +130, picker by +175), then slot confirm to a drawn save list (card read "Please wait" ends near +120).
CONTINUE_PICKER_IDLE_FRAMES = 220
CONTINUE_LIST_IDLE_FRAMES = 200
CROSS_HOLD_FRAMES = 6


def continue_from_card_route() -> list[tuple[int, int]]:
    """input_route steps for title -> Continue -> Slot 1 -> first save entry (see docs/playtests.md)."""
    idle = 0xFFFF
    return [
        (BTN_CROSS, CROSS_HOLD_FRAMES),
        (idle, CONTINUE_MENU_IDLE_FRAMES),
        (BTN_CROSS, CROSS_HOLD_FRAMES),
        (idle, CONTINUE_PICKER_IDLE_FRAMES),
        (BTN_CROSS, CROSS_HOLD_FRAMES),
        (idle, CONTINUE_LIST_IDLE_FRAMES),
        (BTN_CROSS, CROSS_HOLD_FRAMES),
    ]


# Frames from the first CROSS until the hero is controllable in the opening house, measured from screenshots; the dialogue and
# cutscenes in between advance only on CROSS, and extra CROSS presses in the free room do nothing visible.
NEW_GAME_CONTROL_FRAMES = 13100
NEW_GAME_CONTROL_MARGIN = 1500
NEW_GAME_LOAD_IDLE_FRAMES = 640
ANGEL_DIALOGUE_PRESSES = 9
DIALOGUE_PRESS_PERIOD_FRAMES = 90


def new_game_route() -> list[tuple[int, int]]:
    """input_route steps for title -> New Game -> default name "Koh" (END) -> opening cutscenes -> free control."""
    idle = 0xFFFF
    dialogue_press = [(BTN_CROSS, CROSS_HOLD_FRAMES), (idle, DIALOGUE_PRESS_PERIOD_FRAMES - CROSS_HOLD_FRAMES)]
    route = [
        (BTN_CROSS, CROSS_HOLD_FRAMES),
        (idle, CONTINUE_MENU_IDLE_FRAMES),
        (BTN_DOWN, CROSS_HOLD_FRAMES),
        (idle, 30),
        (BTN_CROSS, CROSS_HOLD_FRAMES),
        (idle, NEW_GAME_LOAD_IDLE_FRAMES),
    ]
    route += dialogue_press * ANGEL_DIALOGUE_PRESSES
    route.append((idle, 200))
    route += [(BTN_DOWN, CROSS_HOLD_FRAMES), (idle, 14)] * 4
    route += [(BTN_CROSS, CROSS_HOLD_FRAMES), (idle, 90)]
    used = sum(frames for _, frames in route)
    remaining = NEW_GAME_CONTROL_FRAMES + NEW_GAME_CONTROL_MARGIN - used
    route += dialogue_press * -(-remaining // DIALOGUE_PRESS_PERIOD_FRAMES)
    return route


def route_end_frame(route: list[tuple[int, int]]) -> int:
    """Boot-relative frame at which a route started at TITLE_SKIP_FRAME finishes."""
    return TITLE_SKIP_FRAME + sum(frames for _, frames in route)


def wait_for_room(client: DebugClient, room: int, timeout_s: float = 120.0, poll_s: float = 0.05) -> None:
    """Block until the staging room byte is `room` and the room-loaded flag is nonzero."""
    deadline = time.time() + timeout_s
    while True:
        loaded = int.from_bytes(client.read_ram(ROOM_LOADED_ADDR, ROOM_LOADED_LEN), "little")
        if client.read_ram(ROOM_ID_ADDR, 1)[0] == room and loaded:
            return
        if time.time() >= deadline:
            raise RuntimeError(f"room 0x{room:02X} did not finish loading within {timeout_s}s")
        time.sleep(poll_s)


def wait_for_hero_placed(client: DebugClient, timeout_s: float = 30.0, poll_s: float = 0.05) -> None:
    """Block until the hero position mirror is nonzero.

    The room byte and room-loaded flag go ready before the hero is placed, and settle_guard
    passes trivially on a stable all-zero mirror, so a savestate taken then restores a half-loaded room."""
    deadline = time.time() + timeout_s
    while True:
        if any(client.read_ram(SETTLE_ADDR, SETTLE_LEN)):
            return
        if time.time() >= deadline:
            raise RuntimeError(f"hero was not placed within {timeout_s}s")
        time.sleep(poll_s)


def wait_for_hero_at(client: DebugClient, x: int, z: int, timeout_s: float = 30.0, poll_s: float = 0.05) -> None:
    """Block until the hero position mirror (s16 X, Z at bytes 4-7) equals the given coords.

    A warp that skips descriptor state still cycles the room-loaded flag but leaves the hero at the old position."""
    want = (x & 0xFFFF).to_bytes(2, "little") + (z & 0xFFFF).to_bytes(2, "little")
    deadline = time.time() + timeout_s
    while True:
        if client.read_ram(SETTLE_ADDR, SETTLE_LEN)[4:8] == want:
            return
        if time.time() >= deadline:
            raise RuntimeError(f"hero did not reach ({x:#x}, {z:#x}) within {timeout_s}s")
        time.sleep(poll_s)


def warp_to_street(client: DebugClient, timeout_s: float = 30.0) -> None:
    """Warp to the street (shell 0x0B, real room 0x16) from a state whose room module is running.

    Stages the three descriptor words FUN_8003baf8 would have set, then the shell-room warp."""
    for addr, value in STREET_DOOR_DESCRIPTOR.items():
        client.write_ram(addr, value.to_bytes(4, "little"))
    warp_to_room(client, STREET_SHELL_ROOM, STREET_X, STREET_Z)
    wait_for_room(client, STREET_ROOM, timeout_s=timeout_s)
    wait_for_hero_at(client, STREET_X, STREET_Z, timeout_s=timeout_s)


def goto_street(client: DebugClient, shot_dir: Path = SHOTS_DIR, timeout_s: float = 120.0) -> None:
    """Cold-boot title -> New Game (default name) -> opening cutscenes -> warp to the street; save the anchor slot and a screenshot."""
    if client.ping()["frame"] >= TITLE_SKIP_FRAME:
        raise RuntimeError(f"boot is already past the pinned title-skip frame {TITLE_SKIP_FRAME}")
    route = new_game_route()
    client.input_route_clear()
    for mask, frames in route:
        client.input_route_append(mask, frames)
    client.input_route_start(at_frame=TITLE_SKIP_FRAME)
    end_frame = route_end_frame(route)
    deadline = time.time() + timeout_s
    while client.ping()["frame"] < end_frame:
        if time.time() >= deadline:
            raise RuntimeError(f"route did not reach frame {end_frame} within {timeout_s}s")
        time.sleep(0.2)
    wait_for_room(client, OPENING_HOUSE_ROOM, timeout_s=timeout_s)
    wait_for_hero_placed(client, timeout_s=timeout_s)
    settle_guard(client)
    warp_to_street(client)
    settle_guard(client)
    slot = ANCHOR_SLOTS["street"]
    client.savestate_save(slot)
    shot_path = shot_dir / "street.png"
    client.screenshot_file(str(shot_path))
    print(f"street: slot {slot}, screenshot {shot_path}")


def goto_tower2f(client: DebugClient, shot_dir: Path = SHOTS_DIR) -> None:
    """Cold-boot title -> Continue -> tower 2F from the card in CARD_DIR; save the anchor slot and a screenshot."""
    if client.ping()["frame"] >= TITLE_SKIP_FRAME:
        raise RuntimeError(f"boot is already past the pinned title-skip frame {TITLE_SKIP_FRAME}")
    client.input_route_clear()
    for mask, frames in continue_from_card_route():
        client.input_route_append(mask, frames)
    client.input_route_start(at_frame=TITLE_SKIP_FRAME)
    wait_for_room(client, TOWER_FLOOR_ROOM)
    wait_for_hero_placed(client)
    settle_guard(client)
    slot = ANCHOR_SLOTS["tower2f"]
    client.savestate_save(slot)
    shot_path = shot_dir / "tower2f.png"
    client.screenshot_file(str(shot_path))
    print(f"tower2f: slot {slot}, screenshot {shot_path}")


def verify_anchor(client: DebugClient, name: str) -> None:
    slot = ANCHOR_SLOTS[name]
    load_savestate(client, slot)
    settle_guard(client)
    SHOTS_DIR.mkdir(parents=True, exist_ok=True)
    shot_path = SHOTS_DIR / f"{name}.png"
    client.screenshot_file(str(shot_path))
    print(f"verified {name}: slot {slot}, screenshot {shot_path}")


def doorway_probe(client: DebugClient) -> None:
    """TASK-018 AC#4 diagnostic: identify the structural signal at the
    house/street doorway TASK-010/017 found stuck at Z=876 (slot 0, house,
    frame 769708). Not a committed anchor step -- this is a one-shot
    investigation run manually, its findings get encoded into goto('street').
    """
    load_savestate(client, 0)
    settle_guard(client)
    before = client.read_ram(SETTLE_ADDR, SETTLE_LEN)
    print(f"before: {before.hex()}")

    client.wtrace_clear()
    client.wtrace_range(0x80080000, 0x80090000)
    client.press(BTN_DOWN, frames=15)
    time.sleep(0.3)
    after = client.read_ram(SETTLE_ADDR, SETTLE_LEN)
    print(f"after first burst: {after.hex()}")

    dump = client.wtrace_dump(addr_lo=0x80080000, addr_hi=0x80090000, count=4096)
    print(f"wtrace entries: {len(dump.get('entries', []))}")
    for e in dump.get("entries", [])[-50:]:
        print(e)


def main() -> None:
    if len(sys.argv) < 2:
        print(__doc__)
        return
    match sys.argv[1]:
        case "launch":
            proc, client = launch_process()
            print(f"launched, pid={proc.pid}, debug port {DEBUG_PORT}")
        case "doorway-probe":
            client = DebugClient(port=DEBUG_PORT).connect()
            doorway_probe(client)
        case "verify":
            if len(sys.argv) < 3:
                print("usage: anchors.py verify <anchor>")
                return
            client = DebugClient(port=DEBUG_PORT).connect()
            verify_anchor(client, sys.argv[2])
        case "goto":
            if len(sys.argv) < 3 or sys.argv[2] not in ("street", "tower2f"):
                print("usage: anchors.py goto <street|tower2f> (other anchors are not implemented yet)")
                return
            stop_debug_port_holder()
            prepare_card_dir(TOWER2F_CARD, CARD_DIR)
            SHOTS_DIR.mkdir(parents=True, exist_ok=True)
            _proc, client = launch_process(memcard_dir=CARD_DIR)
            goto = {"street": goto_street, "tower2f": goto_tower2f}[sys.argv[2]]
            goto(client)
        case "run-all":
            print("run-all: not yet implemented (TASK-018 phase 7)")
        case _:
            print(__doc__)


if __name__ == "__main__":
    try:
        main()
    except ErrorReturnCode as e:
        print(f"subprocess failed: {e}", file=sys.stderr)
        sys.exit(1)
