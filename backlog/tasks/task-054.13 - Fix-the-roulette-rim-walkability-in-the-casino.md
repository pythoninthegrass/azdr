---
id: TASK-054.13
title: Fix the roulette rim walkability in the casino
status: To Do
assignee: []
created_date: '2026-12-11 21:04'
labels:
  - upstream-review
  - town
dependencies: []
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
parent_task_id: TASK-054
priority: low
ordinal: 101600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Upstream's TowerGameController.RetailTown.cs adds RouletteWalkSurface because the casino height grid marks the cells under the roulette rim solid, so walking over the rim fails. AZDR's town wall surfaces are built around RetailTown.cs:409 (_townWallIndex) with no such handling. Port only the walkability change; skip upstream's wall-index reload, which only helps after a script reload during Play. Reproduce the blocked walk first.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The roulette rim cells are walkable where retail allows it
- [ ] #2 The blocked walk is reproduced or ruled out with a recorded observation
- [ ] #3 A test covers the rim cells in the casino height grid
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Reproduce the blocked walk. 2. Write a failing walkability test for the rim cells. 3. Port RouletteWalkSurface. 4. Run the EditMode suite.
<!-- SECTION:PLAN:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
