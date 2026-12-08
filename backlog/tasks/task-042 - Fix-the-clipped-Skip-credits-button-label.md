---
id: TASK-042
title: Fix the clipped Skip credits button label
status: To Do
assignee: []
created_date: '2026-12-08T21:58:17Z'
labels:
  - ui
  - webgl
dependencies: []
references:
  - Assets/AzureDreams/Scripts/TowerGameController.BeldoCredits.cs
  - Validation/TASK-040.03/20261208T155520-040_03-credits-start.png
  - TASK-040.03
priority: low
type: bug
ordinal: 67600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Found during TASK-040.03 WebGL verification: in a narrow portrait headless viewport (about 1200x2030 screenshot, tall and narrow) the credits button reads "kip credit" because the label overflows its fixed 128x28 rect in TowerGameController.BeldoCredits.cs (DrawBeldoCredits, CrispButton at width - 144, height - 40). The Portuguese label "Pular créditos" is longer and may clip as well. Standalone follow-up: not a subtask, so TASK-040 is not blocked. Screenshots: Validation/TASK-040.03/20261208T155520-040_03-credits-start.png.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The English and Portuguese labels render in full at the narrow portrait viewport and at a 16:9 desktop viewport.
- [ ] #2 The button still skips the credits on click, and hold Cancel still works.
- [ ] #3 Evidence is saved under Validation for the task.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
