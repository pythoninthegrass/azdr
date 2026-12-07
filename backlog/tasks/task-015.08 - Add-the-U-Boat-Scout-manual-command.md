---
id: TASK-015.08
title: Add the U-Boat Scout manual command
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
ordinal: 38600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Native: variant 0 'Scout' / 'Scouts and draw the map'; variant 1 'Float and sink' (already ported as Dive and Surface). Cost 16 MP (0x1000, monster/u_boat/update_actor_timed_effect_action.c); moves cost 1/16 MP. The Scout map effect is not yet traced.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The Scout map effect is traced and recorded in docs/MonsterTraitsAndAbilities.md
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
