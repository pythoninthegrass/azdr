---
id: TASK-015.06
title: Add the Naplass Sleep manual command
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
ordinal: 36600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Native: 'Sleep' / 'Forces sleep to recover HP'. Wild: 1/32, action 9, no target check. The remake treats Naplass narcolepsy as involuntary only. No special MP spend was found in monster/naplass, so the cost and effect are unresolved: trace the action-9 callback from DUNGEON.BIN first.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The native cost and the HP-recovery behavior of Naplass Sleep are traced and recorded in docs/MonsterTraitsAndAbilities.md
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
