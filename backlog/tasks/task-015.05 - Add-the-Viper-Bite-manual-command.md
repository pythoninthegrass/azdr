---
id: TASK-015.05
title: Add the Viper Bite manual command
status: To Do
assignee: []
created_date: '2026-12-07 00:42'
labels:
  - tower
  - monsters
dependencies: []
references:
  - docs/MonsterTraitsAndAbilities.md
  - docs/DecompilationReference.md
parent_task_id: TASK-15
priority: medium
ordinal: 35600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Native: 'Bite' / 'Decreases HP with poison.' (the hint does not match the code: the Viper hit lowers ATK by 1 through roll_actor_stack_split, blocked by trait 0x4000). Plain attack cost 1 MP (monster/viper/update_staged_movement_and_restore_actor.c). The wild egg grab and the ATK-lowering hit already exist in the remake.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Bite uses the native Viper attack path, costs 1 MP and applies the attack-lowering hit with its 0x4000 protection rule
- [ ] #2 EditMode tests cover command dispatch and the MP cost
- [ ] #3 The command appears in the familiar command UI
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
