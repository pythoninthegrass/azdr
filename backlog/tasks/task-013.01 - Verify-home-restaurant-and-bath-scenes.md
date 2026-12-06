---
id: TASK-013.01
title: 'Verify home, restaurant and bath scenes'
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-06 00:46'
labels:
  - verification
  - interiors
dependencies: []
references:
  - HANDOFF.md
  - docs/HomeBathCorrection.md
  - docs/RestaurantBillScenes.md
  - docs/RestaurantDishesHD.md
parent_task_id: TASK-013
priority: medium
ordinal: 13100
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Part of the upstream [needs test] inheritance (HANDOFF.md entries 2026-11-26 through 2026-12-04): upstream wrote the code but nobody verified it before the fork. Rules: no gameplay in Editor Play on the owner machine; visual checks run against a CLI-built WebGL export on a throwaway port (docs/development.md, 'Driving the WebGL build in a browser') or an owner confirmation session; EditMode failures must be exactly the 13-item baseline; evidence saved under Validation/. Scope: the ~12 HANDOFF [needs test] entries covering home goods, the restaurant bills and dish scenes, the bath levels with proximity trigger and steam, and bowling zoom/ball/bet (the known TickBowlingBall null reference is tracked separately).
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
- [ ] #1 The covered bath levels play in both art modes with the proximity trigger and the steam
- [ ] #2 Home goods and the restaurant bill and dish scenes play to completion
- [ ] #3 Bowling zoom, ball and bet behave; the known TickBowlingBall null reference is tracked separately
<!-- AC:END -->
