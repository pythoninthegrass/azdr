---
id: TASK-054.02
title: Port the retail Crack and Upheaval 5x5 terrain patch
status: To Do
assignee: []
created_date: '2026-12-11 21:04'
labels:
  - upstream-review
  - tower
dependencies: []
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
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
- [ ] #1 A Crack or Upheaval trap changes a 5x5 patch with an independent 1 to 3 step roll per tile (steps of TerrainBlockHeight)
- [ ] #2 A second terrain trap triggered while a patch is active has no effect
- [ ] #3 The Crack and Upheaval sign mapping is confirmed against the decomp or recorded as an inference
- [ ] #4 The hold duration is either derived from the decomp or kept as a documented deviation, not copied from upstream's 16 turns
- [ ] #5 EditMode tests cover the patch size, the roll range, the lockout and the restore
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Write failing tests for the 5x5 cell set, the per-tile roll bounds and the lockout. 2. Trace trap.c:1528-1700 to settle the sign mapping and what the hold counts. 3. Replace TrapCross and the fixed delta in ChangeTrapTerrain. 4. Keep walls and the elevator fixed and document that as an adaptation. 5. Run the EditMode suite; no Play mode.
<!-- SECTION:PLAN:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
