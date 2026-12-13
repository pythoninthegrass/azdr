---
id: TASK-054.13
title: Fix the roulette rim walkability in the casino
status: Done
assignee:
  - pythoninthegrass
created_date: '2026-12-11T21:04:00Z'
updated_date: '2026-12-13T01:42:48Z'
labels:
  - upstream-review
  - town
dependencies: []
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
  - docs/validation/TASK-054.13/README.md
modified_files:
  - Assets/AzureDreams/Scripts/TowerGameController.RetailTown.cs
  - Assets/Tests/Editor/CasinoRampTests.cs
  - docs/validation/TASK-054.13/README.md
  - docs/validation/TASK-054.13/console.txt
  - docs/validation/TASK-054.13/editmode.txt
  - docs/validation/TASK-054.13/before-blocked-rim.png
  - docs/validation/TASK-054.13/after-wheel.png
  - docs/validation/TASK-054.13/solid-neighbor.png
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
- [x] #1 The roulette rim cells are walkable where retail allows it
- [x] #2 The blocked walk is reproduced or ruled out with a recorded observation
- [x] #3 A test covers the rim cells in the casino height grid
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Record the baseline Web-Dev ramp-to-wheel route in Interior_06_casino_2. 2. In the existing casino EditMode fixture, drive MoveInTown across cell (13, 11) using the extracted height grid and active wheel support, and assert nearby off-wheel ground and floor-level approach still block. Run red before changing production. 3. Add only the upstream wheel-support exception in RetailTownGroundOpen. 4. Run the full EditMode suite, compare compiler warnings, build dev-054.13, repeat the route and solid-cell control in the isolated harness, and save evidence.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Baseline dev-054.12: enter Interior_06_casino_2, teleport to (13.4, 9.5), hold Down twice for 45 frames each; Koh stalls at (13.4, 4.55, 10.9975958), cell (13, 11). The room grid has -128 at that cell; leaving the ramp removes its ground exception even though the destination has wheel support. TownWallTop skips interiors. Upstream only adds a RouletteWalkSurface allowance to the ground gate; the wheel height and obstacle checks already exist locally.

Filtered EditMode red run executed one test and failed at the intended crossing assertion: expected z > 11.3000002, got 10.972003. The production change adds only the upstream wheel-support gate before the height-grid rejection.

Fresh dev-054.13 crossed the ramp lip, reached z=13.2695932 on the wheel after the first hold, then reached z=18.7960129 on the far floor. Off-wheel points and the floor-level climb remained blocked. Editor Play mode was never used. Implementation and evidence committed locally in fa20a275.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Use the existing roulette wheel support in the casino ground gate. Reproduced the pre-fix halt at cell (13, 11); the height-grid regression failed at the same lip before the patch and passed afterward. Full EditMode: 679 passed, 0 failed, 2 expected inconclusive, no new compiler warnings. Fresh Web-Dev 054.13 verified the crossing, the nearby solid cell, and the floor-level wheel obstacle in isolated headless Chrome. Screenshots, console excerpts, and test results are in docs/validation/TASK-054.13/.
<!-- SECTION:FINAL_SUMMARY:END -->
