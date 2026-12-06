---
id: TASK-011.06
title: Verify Koh visuals and equipment
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-06 00:46'
labels:
  - verification
  - tower
  - art
dependencies: []
references:
  - HANDOFF.md
  - docs/KohRedesignedLocomotion.md
  - docs/FamiliarEquipment.md
parent_task_id: TASK-011
priority: medium
ordinal: 11600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Part of the upstream [needs test] inheritance (HANDOFF.md entries 2026-11-26 through 2026-12-04): upstream wrote the code but nobody verified it before the fork. Rules: no gameplay in Editor Play on the owner machine; visual checks run against a CLI-built WebGL export on a throwaway port (docs/development.md, 'Driving the WebGL build in a browser') or an owner confirmation session; EditMode failures must be exactly the 13-item baseline; evidence saved under Validation/. Scope: the ~12 HANDOFF [needs test] entries covering Koh run hide and hop, hand materials, equipment sets, the three shields, camera smoothing, walk jitter and stutter, held-object walk, Kewne return and bag light.
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
- [ ] #6 Covered HANDOFF.md [needs test] entries move to Done recently with a date
<!-- DOD:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Run hide and hop, hand materials, the equipment sets, the three shields, camera smoothing, walk jitter and stutter, held-object walk, Kewne return and bag light are checked in both art modes
- [ ] #2 Gear hides while running
- [ ] #3 Set bonuses are visible in the stats screen
<!-- AC:END -->
