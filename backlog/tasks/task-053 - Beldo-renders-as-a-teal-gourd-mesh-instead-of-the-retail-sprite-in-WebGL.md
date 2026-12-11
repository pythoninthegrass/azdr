---
id: TASK-053
title: Beldo renders as a teal gourd mesh instead of the retail sprite in WebGL
status: To Do
assignee: []
created_date: '2026-12-11T04:09:32Z'
labels:
  - bug
  - tower
  - story
dependencies: []
priority: high
type: bug
ordinal: 85600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Found during TASK-011.03. In the CLI-built WebGL dev export, Beldo's in-world actor is a large teal swirling gourd-shaped 3D mesh on floor 31 (apparition) and floor 40 (duel and Rescue), in both Classic and Redesigned art. The design (docs/Story-Events.md, MonsterTurnSpriteView.Beldo.cs) calls for the retail combat-bank sprite (Human, KewneArm, Sword forms). A retail Beldo sprite is visible briefly behind the dialog in the first Introduction pages, then the gourd replaces it. It predates the 011.03 build: also visible in docs/validation/TASK-040.02/webgl-redesigned/20261208T151001-B-near-seal.png and docs/validation/TASK-040.06/classic-03-rescue-prompt.png. The WebGL console logs "Can't add component because class 'SphereCollider' doesn't exist!" three times and one 404; the cause link is unproven. Blocks observing the duel sprites (TASK-011.03 AC3). Evidence: docs/validation/TASK-011.03/checklist.md and the f31-*, f40-*-duel-*, f40-*-rescue-start screenshots.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Root cause of the gourd mesh is identified and recorded
- [ ] #2 Beldo shows the retail combat-bank sprite on floor 31 and in the floor 40 duel in Classic and Redesigned in a CLI-built WebGL export
- [ ] #3 Screenshots saved under docs/validation for the fix
- [ ] #4 Unity console shows no SphereCollider AddComponent error in the WebGL export, or the remaining source is explained
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
