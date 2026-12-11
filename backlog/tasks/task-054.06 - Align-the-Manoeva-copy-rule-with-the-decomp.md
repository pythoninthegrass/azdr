---
id: TASK-054.06
title: Align the Manoeva copy rule with the decomp
status: To Do
assignee: []
created_date: '2026-12-11 21:04'
labels:
  - upstream-review
  - tower
  - monsters
dependencies: []
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
parent_task_id: TASK-054
priority: medium
ordinal: 94600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Retail check_forward_target (../azure-dreams-decomp/src/dungeon/actor/select_creature_action_and_target.c:1131-1180) is reached only when choose_best_eligible_entry found no target (so !_speciesHasEngageTarget is right). It examines the facing tile only, with no roll and no sight check: mode 0 copies a monster there whose species is 1..45 and not Manoeva, otherwise checks the item on the tile; mode 1 uses items only; mode 2 never copies. The mode is set at spawn for hostile Manoeva (monster/manoeva/spawn_manoeva.c:70-80) from the spawn-table level byte (spawn_floor_monster_from_table.c:92): below 10 gives mode 2, 10 to 19 mode 1, 20 and up mode 0. It is skipped when flags14 & 0x20000000 (meaning unknown). Upstream's ManoevaDisguiseTier (Level < 10 ? 0 : Level < 20 ? 1 : 2, defined in upstream SpeciesActions.cs) maps onto the modes, but it should use the spawn level stored at spawn, not the live Level. Upstream's 1/16 roll for allied Manoeva in FamiliarOrders.cs:535 has no support in the C and is an inference. AZDR changes: SpeciesActions.cs:107-108 (drop the sight check and the 1/16 roll and use !hasEngageTarget, with _speciesHasEngageTarget set in Floor.cs before TryEnemySpeciesAction), :146 (replace ManoevaCanDisguise with the tier), :152-175 (scan the facing tile only, not all of BellSteps, and read the item on that tile), and FamiliarOrders.cs:535.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A hostile Manoeva copies only from the facing tile, and only when it has no engage target
- [ ] #2 The copy mode follows the spawn-time level tiers (below 10 none, 10 to 19 items, 20 and up monsters and items)
- [ ] #3 The allied Manoeva behavior is either left as is or marked as an inference
- [ ] #4 EditMode tests cover each mode and the facing-tile restriction
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Write failing tests for the three modes and the facing-tile rule. 2. Store the spawn level at spawn and add the tier. 3. Replace the BellSteps scan and the roll in SpeciesActions.cs; update FamiliarOrders.cs:535. 4. Run the EditMode suite; no Play mode.
<!-- SECTION:PLAN:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
