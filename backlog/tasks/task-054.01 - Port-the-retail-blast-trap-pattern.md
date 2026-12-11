---
id: TASK-054.01
title: Port the retail blast trap pattern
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
ordinal: 89600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
AZDR's ExplodeTrap (TowerGameController.Traps.cs:446-471) hits a five-tile cross for a flat 10 through DamageFromTrap, using the victim's level and skipping walls. Retail create_five_part_target_effect (../azure-dreams-decomp/src/dungeon/effect/trap.c:592-642, per-tick callback advance_trap_effect_and_process_collisions at trap.c:367-399, sound 0x817) hits the center at power 12 and then sends four cardinal arms of 8 tiles each at power 6 (element 9), one tile per tick starting one tile out, with no wall stop. The level used for every hit is dungeon_actor_ring_anchor->level, the player's level (level/setup.c:276). Each affected tile also clears its floor object (subtype 7 through take_map_item_slot, anything else zeroed) and zeroes any ground item. Upstream matches this pattern: TowerGameController.Traps.cs (ExplodeTrap, BombTrapCells, DamageFromBomb, DestroyBombedObjects) and TowerGameController.TrapEffects.cs (PresentBlastTrap) in the upstream range, commit d54da88f. Unverified: whether the power argument of apply_attack_power_and_element_effects is base power or final damage, and the meaning of element 9. The helpers SpellOrImpactDamage (ItemEffects.cs:1013), RecordTowerHazard (Movement.cs:1373), RemoveTrapAt (TowerItemTrapManager.cs:470) and PresentBlastTrap (TrapEffects.cs:69) exist.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The blast affects the center plus four cardinal arms of 8 tiles (33 cells) and does not stop at walls
- [ ] #2 Center damage uses power 12 and each arm tile power 6, with the player's level for every hit
- [ ] #3 Floor objects (traps through RemoveTrapAt) and ground items on each affected tile are cleared
- [ ] #4 The unverified power semantics are resolved against the decomp or recorded as a documented deviation
- [ ] #5 EditMode tests cover the cell set, the per-tile power and level, and the clearing
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Write a failing EditMode test for the blast cell set (center plus 4 arms of 8) and the per-tile power and level. 2. Read apply_attack_power_and_element_effects to resolve how power maps to damage. 3. Replace the cross in ExplodeTrap with the five-part pattern and clear objects and items per tile. 4. Update PresentBlastTrap to animate the arms. 5. Run the EditMode suite; no Play mode.
<!-- SECTION:PLAN:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
