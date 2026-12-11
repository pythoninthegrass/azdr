---
id: TASK-045
title: Compare survivor fade in fusion against retail and a pre-2ba66855 build
status: Done
assignee:
  - Claude
created_date: '2026-12-09T05:49:50Z'
updated_date: '2026-12-09T06:42:46Z'
labels:
  - upstream-review
dependencies: []
references:
  - docs/validation/TASK-043/capture-notes.md
  - Assets/AzureDreams/Scripts/TowerGameController.FusionPresentation.cs
priority: low
ordinal: 70600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-043 captured the fusion presentation in Classic and Reimagined, upright and under Reversal. During the state 9 fade the Troll (blue) fades to black while the surviving Kewne (red) stays fully lit, even though TintFusionSprites tints the red sprites as well. Not confirmed as a regression or a retail difference. Build from before commit 2ba66855 and compare the survivor fade; check retail behavior if evidence exists. Evidence: docs/validation/TASK-043.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 The pre-2ba66855 and current code paths for the survivor fade are compared by code read, with no build (AC narrowed by the owner on 2026-12-09 from a pre-2ba66855 export capture).
- [x] #2 The result states whether the survivor fade is a regression, a retail difference or expected, with evidence saved under docs/validation, and any fix is agreed with the owner before work.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Code read (done, no build needed): 2ba66855 changed only the slope line in ActorSpriteDepth.shader (URP and Built-in blocks), which touches depth and cannot affect color. KewneSpriteView.LateUpdate (line 168, unchanged since the a13e40ee baseline import) assigns _renderer.color = Color.white every frame unless paralyzed or exhausted, so it overwrites the state 9 TintFusionSprites on the Kewne after each coroutine tick. The Troll (MonsterTurnSpriteView) does not do this in the same path and fades. Hypothesis: not a regression; a pre-existing defect of the fusion port. The code comment on state 9 says retail halves each channel for both familiars, but there is no retail capture in the repo or docs.
2. Empirical confirmation (AC1): re-create temporary uncommitted harness verbs dbg_fusion and dbg_scale, build current main and a detached worktree at 2ba66855^ (task build:dev), capture at the same state 9 tick in Classic with Kewne red and Troll blue, open via azdr-harness, no Editor Play mode. Record sprite-sheet state for both builds.
3. Save frames and notes under docs/validation/TASK-045, record the verdict in the task and docs/Monsters-Familiars.md.
4. If it is a defect, record it and ask the owner before choosing a fix. Any code fix needs a failing test first.
5. Remove harness verbs, confirm git status clean, finalize per the finalization guide.

2026-12-09: Owner narrowed AC1 to the code read. Steps 2 and the build-related parts of 5 were dropped: no harness verbs, builds or captures. Evidence is in docs/validation/TASK-045/notes.md.

2026-12-09 follow-up, owner approved the fix: add KewneSpriteView.HoldRendererColor (internal bool). While true, LateUpdate skips the _renderer.color write. PresentFamiliarFusion sets it on the red and blue views before state 1 and clears it in the finally block. TDD: add a failing EditMode test first (view keeps an externally set color across LateUpdate when held; resets to white when not held), confirm it fails against a no-op property stub, then implement. Run task test and compare failing names to the 13-item baseline in docs/validation/TASK-040.02/editmode-full-final.xml. The pure-code fix needs no shader or asset change, so no before/after capture is planned; a WebGL confirmation would need the harness verbs and is not part of this plan unless the owner asks. Known gap: the PresentFamiliarFusion call site is a coroutine and gets no unit test.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Verdict: not a regression from 2ba66855 (shader depth slope only). Defect in the port, present since the a13e40ee baseline import: KewneSpriteView.LateUpdate writes _renderer.color every frame and overwrites the state 9 tint. No retail evidence exists. Not confirmed in a running build. No fix made; the proposed fix (skip the color write while a fusion plays, failing test first) awaits owner agreement.

DoD #1 and #3 left unchecked: no code changed and no build or visual check was run, because AC1 was narrowed to a code read.

Fix applied (owner approved 2026-12-09): KewneSpriteView.HoldRendererColor skips the per-frame color write; PresentFamiliarFusion holds it on both views for the whole fusion (HoldFusionColor). Red: docs/validation/TASK-045/editmode-045-red-before-fix.xml, only LateUpdate_KeepsRendererColorWhileHeld failed against the no-op stub. Green: editmode-045.xml, 475 tests, 13 failures with the same names as docs/validation/TASK-040.02/editmode-full-final.xml, no new failures. Not verified: compiler warnings (Editor.log from the CLI run held no compile output) and the fade in a running build; the coroutine call site has no unit test.

2026-12-09: Owner waived the WebGL confirmation run; EditMode evidence accepted. DoD #3 stays unchecked because no visual check was run. DoD #1 stays unchecked because compiler warnings were not confirmed.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Traced the Kewne survivor staying lit in the state 9 fade to KewneSpriteView.LateUpdate, which reset the renderer color to white every frame and overwrote TintFusionSprites. Commit 2ba66855 changed only the depth slope, and the color line dates from the a13e40ee baseline import, so it is not a regression from that commit. No retail evidence exists in the repo, so no retail claim is made. AC1 was narrowed by the owner to a code read. With owner approval, fixed it: KewneSpriteView.HoldRendererColor skips the per-frame color write and PresentFamiliarFusion holds it on both views for the whole fusion. TDD: three EditMode tests in KewneRendererColorTests; the held test failed against a no-op property before the fix. Full EditMode run: 475 tests, 13 failures with the same names as the TASK-040.02 baseline, no new failures. Evidence in docs/validation/TASK-045. Not verified: compiler warnings (no compile output was available), the fade in a running WebGL build (no capture was taken), and the PresentFamiliarFusion call site, which is a coroutine without a unit test. DoD #1 and #3 stay unchecked for those reasons.
<!-- SECTION:FINAL_SUMMARY:END -->
