---
id: TASK-053
title: Beldo renders as a teal gourd mesh instead of the retail sprite in WebGL
status: Done
assignee:
  - '@pythoninthegrass'
created_date: '2026-12-11T04:09:32Z'
updated_date: '2026-12-13T00:09:00Z'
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
- [x] #1 Root cause of the gourd mesh is identified and recorded
- [x] #2 Beldo shows the retail combat-bank sprite on floor 31 and in the floor 40 duel in Classic and Redesigned in a CLI-built WebGL export
- [x] #3 Screenshots saved under docs/validation for the fix
- [x] #4 Unity console shows no SphereCollider AddComponent error in the WebGL export, or the remaining source is explained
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
1. Add EditMode regression cases for the Beldo prefab lookup and retail combat-bank sprite in Classic and Redesigned, and verify that the lookup falls back to Mossling before the fix. 2. Put Beldo's existing prefab and .meta under the retail Beldo Resources subtree so the existing WebGL tower pack includes it. Resolve it directly in MonsterPrefab, and initialize the retail Human form for the floor 31 vision; keep floor 40's existing arena initialization and story transitions. 3. Run the full EditMode suite, build a Web-Dev export, and capture floor 31 and the floor 40 duel in both modes. Compare SphereCollider messages across boot and floor changes to distinguish their source. 4. Save evidence under docs/validation/TASK-053, update the task, and commit.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Both EditMode regression cases reproduced the Mossling fallback before the fix. They passed after routing species 56 directly to Beldo's prefab. The old Web-Dev export reproduced the mesh on both floors. Two isolated sessions against the fixed Web-Dev export confirmed the retail sprites in both art modes; the build log, steps, console findings, and captures are summarized in docs/validation/TASK-053/README.md.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Beldo fell back to the Mossling mesh because the egg familiar prefab registry was absent. Species 56 now loads its own prefab directly, and the floor 31 vision selects the retail Human form. The Web-Dev export shows the retail sprite on floor 31 and during the floor 40 duel in Classic and Redesigned. Screenshots and console evidence are in docs/validation/TASK-053/ (fix 8972fe0d, evidence 1dd8a8e6). EditMode: 676 passed, zero failed, and two expected Inconclusive; Web-Dev build succeeded without C# compiler warnings. The three SphereCollider errors come from the spherical demo item markers on floor 1 and did not recur on either Beldo floor.
<!-- SECTION:FINAL_SUMMARY:END -->
