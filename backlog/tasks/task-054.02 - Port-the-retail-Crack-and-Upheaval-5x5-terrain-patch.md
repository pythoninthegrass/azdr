---
id: TASK-054.02
title: Port the retail Crack and Upheaval 5x5 terrain patch
status: Done
assignee:
  - pythoninthegrass
created_date: '2026-12-11T21:04:00Z'
updated_date: '2026-12-13T21:06:58Z'
labels:
  - upstream-review
  - tower
dependencies: []
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
  - docs/validation/TASK-054.02/README.md
parent_task_id: TASK-054
priority: medium
ordinal: 90600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
AZDR's Crack and Upheaval traps change a five-tile cross by one fixed step for 20 turns (Traps.cs:119 TerrainTrapTurns, TrapCross, 362-363, ChangeTrapTerrain at 495-512, TerrainBlockHeight 32 at TowerFloorManager.cs:23). Retail create_dual_grid_trap_effect (../azure-dreams-decomp/src/dungeon/effect/trap.c:1735-1802, animation in update_long_lived_trap_effect trap.c:1528-1700) changes a 5x5 patch starting at (cx-2, cy-2), where each tile independently rolls random_dungeon_range_16(1,3) and shifts it by 5, so 1 to 3 times 0x20 per tile; the reverse variant negates the offset. Both callers (trap.c:1810 and 1822) return without creating anything while dungeon_floor_flags & 0xC0000000 is set, so a second patch cannot start while one is active; a new patch sets 0x80080000 (normal) or 0x40080000 (reverse). Animation order: 0x20 callback ticks raising, snap, hold, 0x20 ticks restoring, snap; ground items and actors move with the height; sound 0x818 every 8 ticks. Do not port upstream's '16 turns': the hold field (unk_6C = 0x10) only decrements on callback ticks gated by a status flag, so its unit is not determined. Also unread: which of Crack and Upheaval is the reverse variant. Upstream: Traps.cs ChangeTrapTerrain, TerrainTrapTurns 16, radius 2, _terrainTrapUntil and a reset line in FloorMesh.cs, commit d54da88f; upstream keeps walls and the elevator fixed as an adaptation.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 A Crack or Upheaval trap changes a 5x5 patch with an independent 1 to 3 step roll per tile (steps of TerrainBlockHeight)
- [x] #2 A second terrain trap triggered while a patch is active has no effect
- [x] #3 The Crack and Upheaval sign mapping is confirmed against the decomp or recorded as an inference
- [x] #4 The hold duration is either derived from the decomp or kept as a documented deviation, not copied from upstream's 16 turns
- [x] #5 EditMode tests cover the patch size, the roll range, the lockout and the restore
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Trace retail dispatch, height sign and gated hold against the decomp and extracted NTSC-U container; compare upstream.
2. Run terrain EditMode tests against the current code for footprint, per-cell RNG, shared lockout, restoration, view movement and floor reset.
3. Expand the existing managed-floor terrain path, using the stored originals as the shared lock; preserve the current 20-turn schedule unless retail timing can be derived.
4. Validate baseline and fixed exports via isolated headless harness and run the full EditMode suite. Save evidence, finalize and commit locally.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Retail NTSC-U DUNGEON.BIN dispatch slots 15/16 resolve to 0x800CE6F0 / 0x800CE69C, confirming Crack lowers and Upheaval raises. The 0x10 delay counts callbacks gated by activity flag 0x10; the player turn counter uses a separate condition. Preserve the existing 20-turn AZDR hold. Trace is in docs/validation/TASK-054.02/README.md.

TDD: on unchanged production code, TerrainTrapTests gave five expected failures and two passes. The full post-change EditMode run gave 689 total, 687 passed, 0 failed and the two expected audio-import inconclusives; all seven terrain tests passed. No C# warnings in profile activation or the test runner. The WebGL baseline and fixed export checks are in progress.

Baseline and fresh TAG=054.02 headless Web-Dev runs passed their expected-behavior comparisons on floor 4, seed 173. Baseline: five cells per trap and a second patch started during Crack. Fixed: 25 cells per trap, all three step sizes, no second patch during Crack, all 50 sampled heights restored, and a new Upheaval worked after the hold and after a floor change. Both builds had zero C# warnings and identical preexisting duplicate assembly hint warnings.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Ported to AZDR in 297c18ce. Crack lowers and Upheaval raises a centered 5×5 patch by an independent 1–3 TerrainBlockHeight steps per eligible cell. The shared lockout lasts until restoration; the floor rebuild clears it. Walls and the elevator remain fixed, and the existing 20-turn hold is retained because the retail delay counts gated callbacks rather than a verified number of completed turns.

Five targeted tests failed as expected before the fix. The full EditMode suite passed 687 tests, with zero failures and two expected audio-import inconclusives. The isolated baseline and fixed WebGL captures confirm activation, lockout and restoration at the same coordinates; EditMode also verifies that ground items move with the terrain. Reproduction, decomp findings, captures, console excerpts and XML results are under docs/validation/TASK-054.02/.
<!-- SECTION:FINAL_SUMMARY:END -->
