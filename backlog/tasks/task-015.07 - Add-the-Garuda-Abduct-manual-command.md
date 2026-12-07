---
id: TASK-015.07
title: Add the Garuda Abduct manual command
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
ordinal: 37600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Native: 'Abduct' / 'Warps with a life-form in front'. Wild: 1/16 on a linked party actor within 1 tile, height difference under 0x21, not abduct-proof (0x20000). The remake keeps Abduct hostile-only. Only 1 MP (0x100) spends were found (update_garuda_paired_move.c), so the cost is unresolved.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The native cost and the target rule of the familiar-side Abduct are traced and recorded in docs/MonsterTraitsAndAbilities.md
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
