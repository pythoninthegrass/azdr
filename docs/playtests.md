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
