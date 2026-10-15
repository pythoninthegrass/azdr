---
id: TASK-010
title: Verify AOT static overlay coverage reaches town/dungeon in-game
status: To Do
assignee:
  - claude
created_date: '2026-10-14 20:25'
updated_date: '2026-10-15 15:58'
labels: []
milestone: m-0
dependencies:
  - TASK-005
priority: medium
ordinal: 16000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
task-005 built azure_dreams/aot/overlays.json and confirmed via the live TCP debug server (overlay_loader_status, overlay_static_entries) that native static dispatch replaces the interpreter for the main.shared-bank/town.core shared address range once boot reaches the memory-card/no-save-detected screen (static_hits went from 0 to 5291 with zero misses). However, dungeon.core, dungeon.low-bank, town.low-window, and town.sn-gym-tasklet-candidate were never runtime-exercised in that pass because the game hasn't progressed past the memory-card screen into an actual new-game/town/dungeon session -- getting past that screen requires real menu navigation (Load/Copy/Delete submenu interaction) that was out of scope for task-005. Once a save-game/new-game flow can be driven through the debug server (or manually), re-check overlay_loader_status/overlay_static_entries while the game is actually in town and in a dungeon to confirm static_hits for those regions' address ranges, and update azure_dreams/aot/overlays.json's confidence annotations if the runtime data upgrades or contradicts any region's "static-candidate" / "static-corroborated" status.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 overlay_loader_status/overlay_static_entries confirm static_hits (not interpreter fallback) for dungeon.core, dungeon.low-bank, town.low-window, and town.sn-gym-tasklet-candidate's address ranges while the game is actually running in town and in a dungeon
- [ ] #2 aot/overlays.json's confidence fields are updated if runtime evidence upgrades or contradicts any region's current confirmed/candidate label
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Drive native (PSX_BIOS_HLE=0 headless software, port 4370) from the title through New Game with set_input/press, checking each step with screenshots (Rule 5).
2. At each phase read overlay_loader_status, overlay_static_entries per AOT image range and dirty_ram_stats per_pc (interpreted PCs) for the same range; compare static hits against interpreted dispatches.
3. Reach town gameplay and a dungeon; record per-image evidence; update aot/overlays.json confidence only where the evidence upgrades or contradicts a label (it is hashed into the static audit, so edits invalidate generated/AOT_STATIC_AUDIT.json).
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-10-15 SESSION 1 (partial, ACs left unchecked). Navigation recipe that works headless through the debug server (press, buttons = active-low mask, frames>=6): CROSS confirms and CIRCLE cancels (NTSC-U). Title: Continue / New Game / Options; START opens the memory-card manager (Load/Copy/Delete), which is a trap; to start a game press DOWN then CROSS on the title, wait through 'NOW LOADING' and the logo, then CROSS through the Angel dialogue (default name 'Koh', TRIANGLE jumps to END), and spam CROSS (~100 s) through the story scenes until the player stands in the house, then the town street outside it.

Town gameplay (new game, house and street, frame 272599): town.core range 0x80088760+0x47000: 61,007,652 static hits over 2,576 of 23,041 entries, interpreted: 1 PC (235 dispatches). main.shared-bank: 17,972,960 static hits, 0 interpreted. The dungeon-only addresses (0x800CFB60-0x800E5F60, beyond town.core's end) stayed at 1,023,651 hits through all of town play, as expected. town.low-window (0x80081F60+0x3000, entries 0x80081F64/0x80082B50): 0 hits in the house, the pentagram room, NPC dialogue and the first street, over ~15 minutes of play and a 2-minute random walk: its trigger was NOT found.

Dungeon scene (the dungeon scene that appeared after pressing DOWN/CROSS at the title, with '3 EXP' popups; not player-driven and not reproduced on the second launch): dungeon.core 0x80088760+0x5D800: 6,258,115 static hits / 1,323 entries; dungeon-only addresses 969,283 hits / 124 entries; interpreted in the whole range: 1 PC, 606 instructions. dungeon.low-bank (0x80016000+0x17000): 131,026 static hits on 351 of 1,486 entries BUT 216 interpreted PCs (5,906,765 instructions, occ_crc 0x00000000 = nothing compiled spans them), growing to 299 PCs / 387,426 interpreted dispatches against 165,458 static hits after town play. The slot is shared with town.low-bank-candidate (see the overlays.json evidence text), so the interpreted share cannot be attributed to the dungeon variant from these counters. Not upgraded.

NOT exercised: town.sn-gym-tasklet-candidate (0 hits in both the 0x80526400 range, which as a physical range lies beyond the 2 MB of RAM, and its KUSEG alias 0x80126400); the real dungeon via the tower from town (walking there blind was not completed). Therefore AC#1 is not met (no player-driven dungeon, no town.low-window or sn-gym hit) and AC#2 is not actionable: no label was changed, and aot/overlays.json was deliberately left untouched because it is hashed into generated/AOT_STATIC_AUDIT.json (profile_sha256; full_static_coverage_proven is false there).

Open measurement facts for whoever resumes: overall dispatch_interp_fallback grows far faster than static_hits (218.5M vs 61.7M at frame 272599; 76M vs 6.4M early) and static_address_misses is 545M; that is outside the per-image ranges above and was not investigated. Remaining work: drive the player to the tower entrance and into floor 1 (or find a save with a dungeon in progress), find what loads town.low-window, and read the per-range static vs interpreted counters in each state.

2026-10-15 SESSION 2 (still not complete). Repeated the new-game recipe and ran two more 100 s random-walk sessions in the house (frame ~95k). Result: town.low-window 0 hits, sn-gym 0 hits (checked both 0x80526400 and 0x80126400 ranges), dungeon-only addresses 0 hits (fresh process), town.core 21.5M static hits with 0 interpreted PCs. The walk bot ended in room changes ('NOW LOADING') and an item/safe menu, i.e. it does not leave the house reliably; blind input cannot reach the tower. Needs a map-aware route (or a savestate taken at the tower entrance) to finish AC#1. After TASK-008 the 0x80016000 range now has the town.low-bank variants registered (2,383 entries); in this run it showed 653 static hits on 84 entries and 71 interpreted PCs (978 dispatches), not yet attributed to a specific image.

HANDOFF 2026-10-15. Still To Do, no code changes pending, ACs unchecked. Tooling to resume: scratchpad scripts are NOT in the repo; the working recipe is in SESSION 1 notes above (title: DOWN then CROSS = New Game; never press START, it opens the card manager; CROSS confirms, CIRCLE cancels; press buttons are active-low masks with frames>=6). Per-range counters: overlay_static_entries (physical range, segment bits ignored) and dirty_ram_stats per_pc lo/hi; sn-gym runs at its KUSEG alias 0x80126400 in RAM, not 0x80526400. Blocker for AC#1: the player must reach the tower entrance (dungeon) and whatever loads town.low-window; blind random walking only reaches room changes and the item/safe menu. Fastest unblock: a savestate (debug-server `savestate` command) taken at the tower entrance, or hand-play to it once and save, then run the counters from there. Side effects to know: TASK-008/009 changed aot/overlays.json (now 8 images, expected_records 8) and regenerated generated/overlays_static*.c, so counters in the 0x80016000-0x8002D000 and 0x80702000 ranges now include the town.low-bank and town.sn-manager variants; the town house scene had a different TOWN.BIN image (file 0x3E5800, sectors 1995+) resident at 0x80016000 that is not in the AOT profile. A second Mac is reachable as `ssh mbp` with disc, BIOS, saves and builds in place.
<!-- SECTION:NOTES:END -->
