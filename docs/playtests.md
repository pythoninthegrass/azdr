# Playtests

Findings from observed playtests, where a person plays the windowed native build and an agent watches through the debug server. These supplement the TASK-018 sections in [`development.md`](development.md) and the task record in `backlog/tasks/`. Everything here was measured on the Mac mini on 2026-10-19 unless noted, and each claim is marked verified or unverified.

## Method

1. Launch windowed with `task run` (debug server on `:4370`, log in `native_debug.log`). The `psxdebug` MCP connects to `localhost:4370` of the machine the agent runs on, so run the agent on the same machine as the game.
2. Clear and arm function traces before the player starts: `fntrace_arm` with `target=0x00000000` clears, then arm `0x80041094` (go to room), `0x8003BAF8` (door descriptor), `0x80040AA0` (stage room) and `0x80040CBC` (CD room loader). Read them with `fntrace_dump`, using `seq_lo` to fetch only new entries. Each row carries the caller `ra` and `a0`-`a3`.
3. At each beat the player names, save a savestate slot and read the staging region `0x80082E60` (32 bytes), the room-loaded flag `0x8008333C` and the hero position mirror `0x80083218`.
4. For full RAM, call `dump_ram` (`addr=0x80000000`, `len=2097152`) from a Python client, not the MCP. The response carries the whole 2 MB as inline hex.

## Beat log

| Beat | Slot | Real room | Notes |
| --- | --- | --- | --- |
| Name entry | 3 | n/a | Before any room load |
| First walkable room after the angel scene | 4 | `0x17` | Staging bank `0x01` |
| After the door to Wreath and Jorda | 5 | `0x17` | No new trace entries for this door |
| Back inside the house after the scripted exit | 6 | `0x17` | Hero at (0x04E0, 0x036C) |
| Street in front of the house | 7 | `0x16` | Hero at (0x0E00, 0x0E20) |
| Street reached by warp (see below) | 8 | `0x16` | Matches slot 7 in the staging region, position and loaded flag |
| Tower 1F after the Kewne collar | 9 | `0x11` | Dialogue "Now the adventure begins." |
| Tower 1F elevator prompt | 10 | `0x11` | In-game saves exist only at elevators |

These are exploration captures. They are not the final TASK-018 anchors, and slot 7 is reserved for TASK-040 in `scripts/anchors.py`. The slot files live in `saves/scph1001/` and are gitignored.

## Room changes go through shell rooms (verified)

A door descriptor stages a shell room, the loader runs for it, and a resident helper at `0x800B946C` then redirects to the real room.

| Shell | Real room | Redirect `ra` | Seen at |
| --- | --- | --- | --- |
| `0x0B` | `0x16` (street) | `0x800B945C` | House exit descriptor `0x80018A84` |
| `0x0C` | `0x17` (house) | `0x800B9498` | Street-to-house descriptor `0x8001BEA4`, and five times in the opening cutscene |
| `0x05` | `0x11` (tower floor) | none, `FUN_80040AA0` called from `ra 0x80016580` | Tower descriptor `0x800D4404` |

The mapping is per shell, not an offset: `0x0B` and `0x0C` map up by `0x0B`, but `0x05` maps up by `0x0C`. The CD room table at `0x8006CE80` (stride 12) is the place to read the full mapping. Dungeon floors use bank `0x02`, and their staged coordinates at `0x80082E70` look like tile coordinates (`0x1F`, `0x3E`), not world units.

The same descriptor behaves differently by caller. `0x80018A84` staged destination `(0x180, 0x320)` when called from the scripted exit (`ra 0x80039E04`) and `(0xE00, 0xE20)` when called naturally (`ra 0x800A0BD0`).

## Warping to a room (partly verified)

- A bare `warp_to_room(0x0B, ...)` from the house stalls on NOW LOADING. The loader runs and `0x8008333C` changes, but the hero is never placed and the position mirror stays at the house position.
- Copying `0x8006ADE0`-`0x8006AE20` (64 bytes) from a street-state dump into RAM before staging the same warp completes the load. The result was room `0x16`, hero at (0x0E00, 0x0E20), `0x8008333C` = `0x80162004`, and a staging region byte-identical to the natural street. Verified twice.
- Unverified: which descriptor fields matter, whether this reproduces from a cold boot, and whether story and party state match the natural path.
- `wait_savestate_applied` in `scripts/anchors.py` checks only `last_ok`, which stays 1 across consecutive loads. Compare the `generation` field from `savestate_status` before and after the load instead.

## Persistent state (partly verified)

Whole-RAM and EXE-data diffs between slots from different scenes are not usable. Over a million bytes differ, and counters such as `0x800737A8` change at every step. `rtrace_arm` is not an alternative, because it traces MMIO reads only and cannot see RAM reads.

What worked was parsing `saves/card1.mcd` and matching the payload against a RAM dump taken right after an in-game save:

- The save is three blocks (directory entries 1-3 with states `0x51`, `0x52`, `0x53`, name `BASLUS-0061400`) and the payload is mostly zeros, about 900 non-zero bytes.
- `0x80010000`-`0x80016000` is the card-image staging buffer, at the same offsets as the payload.
- While in the tower module, the hero record is near `0x800834B8` (hero name as full-width Shift-JIS) and the party-member record is at `0x800E3E58`, with KEWNE at `0x800E3E78`. In town those addresses hold unrelated overlay data, so fixed-address diffs across scenes cannot find these fields.
- `0x80081468` is a 4-byte play-time counter. The byte at `0x8008146C` went from 1 to 2 as the floor went from 1F to 2F, which suggests the current floor. That is a single sample and unverified.
- Town-side story flags are not located.

## Title screen to a loaded save (verified)

From the attract loop, `press` takes an active-low integer, so CROSS is `49151` (`0xBFFF`) with `frames=6`.

1. CROSS skips the attract loop, then wait about 5 seconds for the menu. Continue is the highlighted entry.
2. CROSS opens the card slot picker with Slot 1 preselected, and CROSS confirms it.
3. The save list shows the entry (here: E11z, money 0, time 0:48:25, "Continue quest from 2F"), and CROSS loads it.
4. After the loading screens the game lands on tower 2F. The room-loaded flag reads `0x800EA000`, and the staging region reads bank `0x02`, last room `0x11`, shell `0x05`.

The save is made at an elevator, so Continue restores a 2F start. The same 2F layout, hero position and party record came back across repeated cold boots, so the layout is stored in the save, not regenerated. `scripts/anchors.py goto tower2f` automates this recipe with frame-pinned input; see [`development.md`](development.md#task-018-tower-2f-anchor). A Continue rewrites the card, so a second Continue from the same file lands in the opening house instead of 2F.

## Debug-server gotchas

- `read_ram` over the MCP takes `length`, while the raw TCP command takes `len`. `write_ram` writes a single byte per call, so multi-byte staging spans several calls.
- `press` takes a plain integer, while `set_input` takes a hex string.
- Do not sweep room ids blindly. An earlier sweep crashed the native process with no crash log.
- `savestate_status` reports `generation`, `pending`, `last_ok` and `last_slot`. Savestate slots run 0-11.

## Anchor status and next playtest

Run on the Mac mini on 2026-10-19. `scripts/anchors.py` has two committed anchors, each reproducible from a cold headless boot (`uv run --script scripts/anchors.py goto <anchor>`), and each verified by reloading its savestate in a fresh process and comparing the state words:

| Anchor | Slot | How it is reached | State |
| --- | --- | --- | --- |
| `street` | 3 | New Game with the default name, frame-pinned CROSS presses through the opening, then `warp_to_street()` | Staged. Room `0x16`, hero (`0x0E00`, `0x0E20`). Story flag parity with a natural street is not compared |
| `tower2f` | 4 | Frame-pinned Continue from `scripts/fixtures/card1_tower2f.mcd` | Natural game load. Room `0x11`, bank `0x02`, LV 1, HP 8/16 |
| `towermid`, `boss1` | 5, 6 | Not built | Need a card save from a playtest, see below |

Both anchors boot on `saves/anchors/card` (`--memcard-dir`), so their savestates live in `saves/anchors/card/scph1001/` and never touch the exploration slots in `saves/scph1001/`. Details and measured frame timelines are in [`development.md`](development.md#task-018-tower-2f-anchor), [`development.md`](development.md#task-018-street-warp) and [`development.md`](development.md#task-018-street-anchor).

### Capturing a new tower anchor

In-game saves only exist at elevators, so a card save can only anchor an elevator floor. Floors are stored in the save, not regenerated, so the same card gives the same floor layout on every boot.

1. Run Claude on the Mac mini, because the `psxdebug` MCP connects to `localhost:4370` of the machine it runs on.
2. Start the windowed game from the tower card with `PSX_MEMCARD1=scripts/fixtures/card1_tower2f.mcd task run`. The task copies the fixture to `saves/run/card1.mcd`, so the playtest never writes to the fixture. From the title, press CROSS to skip the intro cutscene, then CROSS on Continue, on the slot picker and on the save entry, waiting for each screen to draw (see Title screen to a loaded save above).
3. Play to the target floor and save at that floor's elevator.
4. Before relaunching or continuing from the card, copy `saves/run/card1.mcd` to `scripts/fixtures/card1_<name>.mcd`. A Continue rewrites the card (bytes at `0x2200`, `0x2204` and `0x2208`), and a Continue from a used card lands in the opening house, not the tower. Another `task run` with `PSX_MEMCARD1` also overwrites `saves/run/card1.mcd`.
5. Read the state words once the floor is up and note them for the docs: the staging region `0x80082E60` (32 bytes), `0x8008333C`, the position mirror `0x80083218`, the hero record near `0x800834B8`, the Kewne record at `0x800E3E78`, and the single byte at `0x8008146C`, which went from 1 to 2 as the floor went from 1F to 2F (one sample so far; confirm on another floor).
6. Add the anchor: generalise `goto_tower2f` in `scripts/anchors.py` to take a card fixture, a room id and an anchor name (tests first, in `scripts/test_anchors.py`), append the anchor to `ANCHORS`, and re-verify with two cold boots and a slot reload.

The first boss is probably not at an elevator. If it cannot be card-saved, options are a card at the nearest elevator plus a frame-pinned walk (headless frames are exact, and the floor is fixed by the save, so a pinned route should replay), or a savestate taken after the encounter starts, documented as a savestate-only anchor.

### Open questions

- Warped-street flag parity: compare the story and party state of the warped street with a natural street, using the card-payload approach in the Persistent state section above.
- Why the three descriptor words (`0x8006ADF0`, `0x8006ADFC`, `0x8006AE00`) need those exact values, in particular door-table index 1.
- Exploration savestate slot 4 (`saves/scph1001`) never applies (`savestate_status` stays `pending`).
- Name entry: the ABC grid's cursor model is unresolved (after a typed letter the ring appears to snap left and the name field lags). The anchors keep the default name "Koh".
- `scripts/debug_tcp.py` fails `ruff format --check`.

### Operational notes

- Headless runs at about 350 frames per second, so waits in scripts are counted in frames, not seconds. `screenshot_file` errors with "display disabled" during fades and loads; that is the GPU display-off bit, not a failure.
- The headless game exits when `anchors.py` exits. Savestates stay on disk; relaunch on `saves/anchors/card` and load the slot with `load_savestate()`, which waits for the generation counter.
- `task run` reads `PSX_MEMCARD1`, `PSX_TURBO_KEY` (SDL key name; backtick works, a bare `~` cannot because turbo hold needs a scancode) and `PSX_FAST_FORWARD_SPEED` from the shell or `.env`; see `.env.example`.
