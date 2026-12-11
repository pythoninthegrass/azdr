---
id: TASK-054.11
title: Fix homecoming guest placement against low furniture
status: To Do
assignee: []
created_date: '2026-12-11 21:04'
labels:
  - upstream-review
  - town
  - story
dependencies: []
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
parent_task_id: TASK-054
priority: low
ordinal: 99600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
At the end-game homecoming AZDR places guests with TownPositionOpen only (TowerGameController.BeldoHomecoming.cs:198). The navigation map ignores table legs and low pieces, so guests can stand inside tables; upstream saw this with NPCs inside the table. AZDR has _interior.FurnitureTop (TownInteriorScene.cs:170), _homeFurnishings and HomeSolidGoodsTypes but lacks upstream's LowObstacleTop and HomecomingFurnitureNear (upstream TownInteriorScene.Obstacles.cs, new, plus BeldoHomecoming.cs hunks). The bug is probable but not reproduced in AZDR; reproduce it first.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The table-legs problem is reproduced in a CLI-built WebGL export or ruled out with a recorded observation
- [ ] #2 If reproduced, guests are not placed inside furniture after the fix
- [ ] #3 The fix is covered by a placement test against a fixture interior
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Reproduce the placement in a CLI-built WebGL export and record it. 2. If it reproduces, write a failing placement test. 3. Add the low-obstacle test and the nearby-furniture check. 4. Run the EditMode suite.
<!-- SECTION:PLAN:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
