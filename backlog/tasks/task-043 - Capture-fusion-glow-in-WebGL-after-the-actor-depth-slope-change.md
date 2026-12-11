---
id: TASK-043
title: Capture fusion glow in WebGL after the actor depth slope change
status: Done
assignee:
  - claude
created_date: '2026-12-08T22:45:03Z'
updated_date: '2026-12-09T05:50:21Z'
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
- [x] #1 A fusion is staged in a CLI-built WebGL export on a throwaway port and the glow, halo and merged monster are captured in Classic and Reimagined.
- [x] #2 The captures show the glow layer and monster depth behaving correctly, or any defect is recorded with evidence and a decision on fixing it.
- [x] #3 Evidence is saved under docs/validation for the task and the result is noted in docs/Monsters-Familiars.md.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Research (done): PresentFamiliarFusion(FusionPreview) needs _familiar (red view), _blueCollarAlly.View/Actor (blue, spawned by SpawnBlueCollarFamiliar(BagFamiliar, cell, animate)), _player, and a preview from BuildFusionPreview(red, redName, blue, blueName). BuildFusionPreview returns null only for equal actors, dead actors, frogs, or two Leva-protected actors; any two living non-frog familiars work. CanFuseTowerPair additionally needs HasBlueCollar and Tower area, but a temporary verb can call the coroutine directly, bypassing the menu. Reversal: _trapReversalUntil = _completedTowerTurns + 21 (Traps.cs:359) is settable from a temporary verb, so the Reversal variant is reachable.

Plan:
1. Build ONE temporary WebGL export (TAG=043) with uncommitted verbs: (a) dbg_fusion: ensure a red familiar (Kewne via ActivateBagFamiliar if none), spawn a second familiar as blue via SpawnBlueCollarFamiliar, build the preview and StartCoroutine(PresentFamiliarFusion); optional args for blue species and a reversal flag; (b) dbg_renderers: dump renderers near a world position (name, layer, shader, queue, sortingOrder, position, bounds) to settle which object draws each layer. Add any new IHarnessGame member to FakeHarnessGame.cs so the build compiles.
2. Record which sprite sheet state the build used (upstream re-exported payloads in the working tree vs localbak originals).
3. open_build dev-043; new_game, enter_tower, invulnerable, teleport {cell:[6,6]}; for Classic and Reimagined run dbg_fusion and take screenshots at: glow rising and halo (states 5-6), familiars on the glow layer (7), spiral/dissolve (8-9), merged survivor with burst (9-10). Repeat with Reversal active.
4. Judge glow layer and monster depth from captures plus the renderer dump. If a defect shows, record evidence and ask the owner before choosing a fix (code needs a failing test first; shader or asset needs before/after capture).
5. Save keepers to docs/validation/TASK-043/, add a note to docs/Monsters-Familiars.md (replace the 'not captured' statements at lines 201 and 206), revert temporary harness files with git checkout, commit with conventional commits, no attribution trailer, no Closes #9.
6. Finalize per the task-finalization guide; check ACs only with objective evidence. Code changes (none expected) would require EditMode failures to equal the 13-item baseline in docs/validation/TASK-040.02/editmode-full-final.xml.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-08: Captured Classic and Reimagined fusion, upright and under Reversal, on dev-043 and dev-043b (temporary verbs, deleted, never committed). Evidence and limits in docs/validation/TASK-043/capture-notes.md; result noted in docs/Monsters-Familiars.md. No glow-layer or depth defect seen. Open question for the owner: the surviving Kewne stays fully lit during the fade while the Troll fades to black; not compared against retail or a pre-change build. No code changed, so the EditMode baseline run was not performed.

2026-12-09: EditMode run (task test TAG=043): 472 total, 457 passed, 13 failed; failing test names identical to docs/validation/TASK-040.02/editmode-full-final.xml. Results in docs/validation/TASK-043/editmode-043.xml. Follow-up for the survivor fade: TASK-045.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Staged the familiar fusion in CLI-built WebGL exports (temporary harness verbs, deleted) and captured the glow, halo, trails, burst and merged Kewne in Classic and Reimagined, upright and under Reversal. No glow-layer or depth defect seen after the actor depth slope change. Evidence and limits: docs/validation/TASK-043/capture-notes.md; result noted in docs/Monsters-Familiars.md. Limits: survivor always a Kewne; no retail or pre-change comparison. The surviving Kewne does not visibly fade while the Troll does; tracked in TASK-045. No code changed; EditMode run matches the 13-failure baseline.
<!-- SECTION:FINAL_SUMMARY:END -->
