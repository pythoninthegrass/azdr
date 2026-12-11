---
id: TASK-017
title: Implement return magic staging and the floor-40 return block
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-06 00:46'
labels:
  - tower
  - magic
dependencies:
  - TASK-011.03
references:
  - HANDOFF.md
priority: medium
ordinal: 17000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
HANDOFF.md records return magic still needing ordinary item-use staging, and the floor-40 'unusual power' return block around the Beldo confrontation. The Beldo verification subtask (TASK-011.03) establishes what is actually broken on floor 40; implement both paths once that is known.
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Return magic works as ordinary item use in the staging scenes per the HANDOFF entry
- [ ] #2 The floor-40 unusual-power return path works once the Beldo verification identifies what is broken
- [ ] #3 An EditMode test or a recorded observation covers both paths
<!-- AC:END -->
