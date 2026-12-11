---
id: TASK-016
title: Port enemy self-heal and confused friendly fire
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-06 00:46'
labels:
  - tower
  - combat
dependencies:
  - TASK-006
references:
  - HANDOFF.md
  - docs/Decomp-and-Rendering.md
priority: medium
ordinal: 16000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Two retail behaviors noted in HANDOFF.md as not ported: enemies self-healing and confused attacks hitting the attacker's own side. The decomp holds the real values; TASK-006 confirms what is still uncertain. Port both behaviors once the values are confirmed.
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
- [ ] #1 Enemy self-heal and confused attacks hitting the own side behave per the decomp values confirmed by TASK-006
- [ ] #2 An EditMode test or a recorded combat observation demonstrates both behaviors
- [ ] #3 The covered HANDOFF.md entries are updated with the port status
<!-- AC:END -->
