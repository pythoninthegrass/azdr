---
id: TASK-043
title: Capture fusion glow in WebGL after the actor depth slope change
status: To Do
assignee: []
created_date: '2026-12-08T22:45:03Z'
labels:
  - upstream-review
dependencies: []
references:
  - >-
    backlog/tasks/task-040.04 -
    Reconcile-upstream-monster-palette-and-shader-changes.md
  - Assets/AzureDreams/Scripts/TowerGameController.FusionPresentation.cs
  - Assets/AzureDreams/Resources/Shaders/FusionGlow.shader
documentation:
  - docs/Monsters-Familiars.md
priority: low
type: task
ordinal: 68600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-040.04 changed the actor depth slope in ActorSpriteDepth.shader (commit 2ba66855) and could not capture the familiar fusion presentation: the harness cannot stage the red and blue collar allies that PresentFamiliarFusion needs. FusionGlow.shader and the CPU recolor path are unchanged, so risk is low, but no capture exists. Stage a fusion in a CLI-built WebGL export (temporary harness code kept uncommitted unless the owner wants a permanent command) and confirm the fusion glow, the monster glow layer and depth look right in Classic and Reimagined, with and without the Reversal trap if reachable.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A fusion is staged in a CLI-built WebGL export on a throwaway port and the glow, halo and merged monster are captured in Classic and Reimagined.
- [ ] #2 The captures show the glow layer and monster depth behaving correctly, or any defect is recorded with evidence and a decision on fixing it.
- [ ] #3 Evidence is saved under Validation for the task and the result is noted in docs/Monsters-Familiars.md.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
