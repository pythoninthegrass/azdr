---
id: TASK-054.03
title: Port the retail diagonal side-height rule for steps and strikes
status: To Do
assignee: []
created_date: '2026-12-11 21:04'
labels:
  - upstream-review
  - tower
  - combat
dependencies: []
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
parent_task_id: TASK-054
priority: medium
ordinal: 91600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
AZDR blocks a diagonal step or strike past a wall corner with a binary wall test (Movement.cs:872-885 CanTowerStep and IsDiagonalSideWall, ActorAI.cs:78-90, and the player attack in Actions.cs). Retail check_diagonal_side_height (../azure-dreams-decomp/src/dungeon/level/tile.c:357-381) ignores cardinal moves; for a diagonal it examines the two cardinal neighbors, and if a neighbor's cell value is nonzero and map_height_wrapped (sample_terrain_surface_height) at that side tile's center exceeds 0x200 it blocks. Callers: movement (check_movement_clearance_and_height tile.c:418 and classify_adjacent_tile_height tile.c:671, with height minus a height offset), the player strike (player/position/begin_front_tile_attack.c:48, h = unk_88 - 0x20; on block the target is cleared but the action still runs), a held-item put-down (tile.c:1058), and about 65 call sites including monsters. Upstream's BlocksDiagonal (RetailTowerFloor.cs), IsDiagonalSideWall hunks in ActorAI.cs and Movement.cs, and the CanStrike gate in Actions.cs use a rule based on a height difference, which is not what retail does: do not copy upstream's rule. Unverified: what the sampler returns exactly, and how 0x200 maps to AZDR height units.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The mapping from the retail 0x200 side-height threshold to AZDR height units is documented
- [ ] #2 A diagonal step past a wall corner is blocked for the player and for monsters under the retail rule
- [ ] #3 A diagonal player strike past a wall corner finds no target but still consumes the action
- [ ] #4 EditMode tests cover walls, low obstacles and raised terrain on each side tile
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Read sample_terrain_surface_height to pin down the sampler's return and write the AZDR height mapping. 2. Write failing tests with a fixture floor for blocked and clear diagonals. 3. Replace IsDiagonalSideWall with the height rule in Movement.cs and ActorAI.cs and gate the player strike in Actions.cs. 4. Run the EditMode suite; no Play mode.
<!-- SECTION:PLAN:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
