---
id: TASK-045
title: Compare survivor fade in fusion against retail and a pre-2ba66855 build
status: To Do
assignee: []
created_date: '2026-12-09T05:49:50Z'
labels:
  - upstream-review
dependencies: []
references:
  - Validation/TASK-043/capture-notes.md
  - Assets/AzureDreams/Scripts/TowerGameController.FusionPresentation.cs
priority: low
ordinal: 70600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-043 captured the fusion presentation in Classic and Reimagined, upright and under Reversal. During the state 9 fade the Troll (blue) fades to black while the surviving Kewne (red) stays fully lit, even though TintFusionSprites tints the red sprites as well. Not confirmed as a regression or a retail difference. Build from before commit 2ba66855 and compare the survivor fade; check retail behavior if evidence exists. Evidence: Validation/TASK-043.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A pre-2ba66855 export and the current export are captured at the same fade tick and compared.
- [ ] #2 The result states whether the survivor fade is a regression, a retail difference or expected, with evidence saved under Validation, and any fix is agreed with the owner before work.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
