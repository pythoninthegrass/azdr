---
id: TASK-054.08
title: Use the retail spell damage formula for the Glacier ice boulder
status: To Do
assignee: []
created_date: '2026-12-11 21:04'
labels:
  - upstream-review
  - tower
  - monsters
  - combat
dependencies: []
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
parent_task_id: TASK-054
priority: medium
ordinal: 96600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
AZDR's Glacier boulder damage (SpeciesAbilities.cs:663-681) is (7 + level) * 2 - defense with no element; its comment says the affinity is not ported. Retail pushes the first actor in the boulder's path and, when the pushed actor is blocked, calls apply_attack_power_and_element_effects(victim, 7, owner->level, 10, owner->facing, owner|0xA0000000, 2) (../azure-dreams-decomp/src/dungeon/glacier/update_pushing_effect.c:288; upstream's cited glacier/update_moving_item_effect.c does not exist). The formula (effect/screen/change.c:740-830): power = (7 + level) * 2; defense is current defense plus the shield bonus, halved for Frog, minimum 1; element mask 10 is Water (Fire 1, Water 2, Wind 4) plus bit 8, which skips the item-record trigger; affinity is +1 against a Fire target and -1 against a Wind target; a positive affinity doubles the power, a negative one becomes power + ((-power + 3) >> 2); damage = (defense - power) / 2, forced to -1 if not negative. AZDR's push-then-hit flow already matches. Upstream's hunk calls Combat.ResolveSpellDamage with caster.Level as an unexplained last argument; Combat lives in a DLL, so check the signature before copying.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The boulder damage uses the retail spell formula with the Water element and the Fire and Wind affinities
- [ ] #2 Damage is forced to -1 when the formula result is not negative
- [ ] #3 The Combat.ResolveSpellDamage signature and the extra level argument are understood before use
- [ ] #4 EditMode tests cover a neutral, a Fire and a Wind target
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Write failing tests for the three target types with known level and defense. 2. Inspect the Combat API for the spell damage entry point. 3. Replace the formula at SpeciesAbilities.cs:663-681. 4. Run the EditMode suite; no Play mode.
<!-- SECTION:PLAN:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
