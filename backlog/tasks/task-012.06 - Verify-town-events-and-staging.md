---
id: TASK-012.06
title: Verify town events and staging
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-06 00:46'
labels:
  - verification
  - town
  - events
dependencies: []
references:
  - HANDOFF.md
  - docs/Story-Events.md
  - docs/Story-Events.md
  - docs/Story-Events.md
parent_task_id: TASK-012
priority: high
ordinal: 12600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Part of the upstream [needs test] inheritance (HANDOFF.md entries 2026-11-26 through 2026-12-04): upstream wrote the code but nobody verified it before the fork. Rules: no gameplay in Editor Play on the owner machine; visual checks run against a CLI-built WebGL export on a throwaway port (docs/development.md, 'Driving the WebGL build in a browser') or an owner confirmation session; EditMode failures must be exactly the 13-item baseline; evidence saved under docs/validation/. Scope: the ~18 HANDOFF [needs test] entries covering town events and staging: fountain donation/completion, the Shin stall and control lock, cat/tree birds, the floor-2 event and U-Boat chase, the gym, attendants, Pen, doors, Nyuels, the item pool and the pots.
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
- [ ] #6 Covered HANDOFF.md [needs test] entries move to Done recently with a date
<!-- DOD:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Each covered event runs start to finish: fountain donation and completion, the Shin stall and control lock, cat and tree birds, the floor-2 event and U-Boat chase, the gym, the attendants, Pen, the doors, Nyuels, the item pool and the pots
- [ ] #2 No stuck town flow remains
- [ ] #3 The Shin control-lock class of bug is explicitly regression-checked
<!-- AC:END -->
