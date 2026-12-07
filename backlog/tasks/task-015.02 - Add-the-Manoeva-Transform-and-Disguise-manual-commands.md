---
id: TASK-015.02
title: Add the Manoeva Transform and Disguise manual commands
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
ordinal: 32600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Native: variant 0 'Transform' / 'Transforms into object in front'; variant 1 'Disguise as ally' / 'Duplicates adjacent familiar' (docs/MonsterTraitsAndAbilities.md). The remake only has Revert Form. No special MP spend was found in monster/manoeva, so the cost is unresolved: dump Manoeva's action-9 and action-10 callbacks from DUNGEON.BIN and read the spend before implementing.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The native MP cost and target rules for both Manoeva commands are traced from the action-9 and action-10 callbacks and recorded in docs/MonsterTraitsAndAbilities.md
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
