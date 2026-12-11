---
id: TASK-011.02
title: Verify monster AI and familiar orders
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-06 00:46'
labels:
  - verification
  - tower
  - ai
dependencies: []
references:
  - HANDOFF.md
parent_task_id: TASK-011
priority: medium
ordinal: 11200
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Part of the upstream [needs test] inheritance (HANDOFF.md entries 2026-11-26 through 2026-12-04): upstream wrote the code but nobody verified it before the fork. Rules: no gameplay in Editor Play on the owner machine; visual checks run against a CLI-built WebGL export on a throwaway port (docs/development.md, 'Driving the WebGL build in a browser') or an owner confirmation session; EditMode failures must be exactly the 13-item baseline; evidence saved under docs/validation/. Scope: the ~4 HANDOFF [needs test] entries covering ActorAI, familiar crystals, elevator spawn and floor-2 art prewarm.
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
- [ ] #1 Diagonal movement and strikes past corners behave as the ActorAI entries claim
- [ ] #2 Every familiar order is exercised in the tower and the contact and lost rules hold
- [ ] #3 Elevator spawn and floor-2 art prewarm entries are verified
- [ ] #4 FamiliarTurnSequenceTests and TowerMovementIntegrationTests pass
<!-- AC:END -->
