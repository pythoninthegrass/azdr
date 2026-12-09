---
id: TASK-044
title: Find the cause of the hard-edged rectangle on a harness-spawned Flame
status: To Do
assignee: []
created_date: '2026-12-08T23:59:51Z'
labels:
  - upstream-review
dependencies: []
references:
  - >-
    backlog/tasks/task-040.05 -
    Reconcile-upstream-monster-grounding-and-sprite-data.md
  - >-
    backlog/tasks/task-040.04 -
    Reconcile-upstream-monster-palette-and-shader-changes.md
  - Validation/TASK-040.05/final2-classic-flame.png
  - Validation/TASK-040.05/final2-reimagined-flame.png
  - Assets/AzureDreams/Scripts/MonsterTurnSpriteView.FlameFire.cs
priority: medium
type: bug
ordinal: 69600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
A Flame (species 6) spawned with the harness on floor 1 draws a hard-edged mottled rectangle in Classic and Reimagined, with no HD fire. Found in TASK-040.04 (flat red and black version, on main without the depth change) and narrowed in TASK-040.05: with upstream's re-exported streamed sheets (StreamingAssets/Monsters/Community/monster_06_*.png) the flat color becomes full color but the rectangle remains (Validation/TASK-040.05/final2-classic-flame.png, final2-reimagined-flame.png). So the flat color belongs to the sprite-data batch; the rectangle does not. Suspects not yet checked: the Flame prefab binding to FlameActions.png versus the streamed Community sheets, the FlameFireHD quad (MonsterTurnSpriteView.FlameFire.cs, Resources/Shaders/FlameFireHD.shader) drawing its body texture without the sprite alpha, and the Community action load path for species 6. Out of scope: Flame fire extinguish, the GPU palette path and fusion glow (TASK-043).
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Identify why a spawned Flame draws a hard-edged rectangle in Classic and Reimagined, with evidence from a CLI-built WebGL export.
- [ ] #2 Record whether the cause is a code, shader or asset defect and fix it with a failing test or a before/after capture, or record a decision not to fix.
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
