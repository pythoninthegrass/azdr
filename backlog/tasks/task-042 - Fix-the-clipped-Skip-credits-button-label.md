---
id: TASK-042
title: Fix the clipped Skip credits button label
status: In Progress
assignee: []
created_date: '2026-12-08T21:58:17Z'
updated_date: '2026-12-09T17:28:33Z'
labels:
  - ui
  - webgl
dependencies: []
references:
  - Assets/AzureDreams/Scripts/TowerGameController.BeldoCredits.cs
  - Validation/TASK-040.03/20261208T155520-040_03-credits-start.png
  - TASK-040.03
modified_files:
  - Assets/AzureDreams/Scripts/TowerGameController.BeldoCredits.cs
  - Assets/Tests/Editor/BeldoCreditsSkipRectTests.cs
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
- [x] #1 The English and Portuguese labels render in full at the narrow portrait viewport and at a 16:9 desktop viewport.
- [x] #2 The button still skips the credits on click, and hold Cancel still works.
- [x] #3 Evidence is saved under Validation for the task.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Root cause (code read, to be confirmed by capture): CrispFittedStyle (CrispText.cs:176) only shrinks a label that already fit its virtual rect (fitWidth uses source.CalcSize at the virtual size). "Skip credits" in the wide OpenDyslexic button font is wider than the fixed 128 px rect at the virtual size, so no shrink happens and the centered label is clipped on both sides ("kip credit"). "Pular créditos" is longer and should clip too. Widening the label beyond the rect is a call-site layout problem, not a CrispButton bug.
2. Fix at the single call site (BeldoCredits.cs:102), leaving CrispButton unchanged (about 45 other callers share it; none change): measure the label with GUI.skin.button.CalcSize and size the rect to max(128, measured width + padding), anchored to the right edge (x = width - 16 - buttonWidth), mirroring the existing Prologue.cs:989 confirm-button pattern. Extract the rect computation into a small internal static helper so it is testable.
3. TDD (EditMode): write a stub helper first (returns the old fixed rect), write a failing test that the computed rect is at least as wide as the measured label for both languages and stays inside the screen at 16:9 and narrow portrait, confirm it fails on the assertion and not on compilation, then implement. Tests reach internals by reflection (no InternalsVisibleTo). If GUI.skin/CalcSize is unavailable in EditMode, say so and fall back to captures as the evidence for AC1.
4. WebGL evidence: no committed harness command reaches the credits, so reuse the TASK-040.03 approach: a throwaway, uncommitted harness command that starts PlayBeldoCredits, in a CLI-built dev export (task build:dev TAG=042-before, then 042-after). Capture before and after frames in English and Portuguese at the narrow portrait viewport and at 16:9, then click the button (skip) and hold Cancel (Q, 600-frame key command) to verify AC2. Revert the throwaway command before committing. Open question: the harness has no viewport control; how the portrait size arises must be established from open_build, and I will ask if it cannot be set.
5. Run task test TAG=042 (Editor closed), compare failing names to Validation/TASK-040.02/editmode-full-final.xml by script, state how compiler warnings were checked. Save evidence under Validation/TASK-042/, finalize per the finalization guide, commit with conventional commits, no attribution, no push.

Adjustments during work (routine, within scope): (a) the viewport question resolved itself: the harness page opens at 1200x2029 (the narrow portrait) and `npx chrome-devtools-axi resize 1920 1080` with CHROME_DEVTOOLS_AXI_SESSION=azdr-harness and CHROME_DEVTOOLS_AXI_PORT=9335 gives 16:9; (b) the helper is pure (width, height, measured label size) because GUI.skin and CalcSize need an OnGUI context and the editor skin is not the game's font; the call site measures with GUI.skin.button.CalcSize; (c) the before capture shows the clipping also happens at 1920x1080, not only in portrait.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-09 TDD: stub BeldoCreditsSkipRect returned the old 128x28 rect; Logs/editmode-042-red.xml showed 3 of 9 new tests failing on the width assertion (Expected >= 166 / 206, was 128), 6 passing, no compile error. After the implementation Logs/editmode-042-green.xml: 9 of 9 pass. The tests cover the rect math only (minimum 128, grows with the label plus 16 padding, right-anchored at a 16 px margin, clamped to the screen); they do not measure real font widths, so the WebGL captures are the evidence for AC1.

2026-12-09 WebGL: dev exports Build/WebGL-dev-042-before and -042-after, each built with an uncommitted throwaway harness command credits042 (started PlayBeldoCredits from town and selected the language; deleted before commit). Before: 'kip credit' and 'lar crédit' at 1200x2029 and also at 1920x1080. After: 'Skip credits' and 'Pular créditos' in full at both sizes. Click: in a fresh page at 1200x2029 (pt-BR) a synthesized mouse move, down and up at the button center ended the credits screen. Hold Cancel: key Q for 300 frames ended the credits on the after build (and on the before build). Frames in Validation/TASK-042.

2026-12-09 Side observation, not part of this task: after credits end (click or hold Q, on both before and after builds) the screen shows a half stone wall and half dark frame instead of the town, unlike the TASK-040.03 credits-skipped frame. It is identical on the pre-fix build, so it is independent of this change. It is probably an artifact of starting PlayBeldoCredits outside the Beldo homecoming flow (which sets _homecomingScene to Closing with nothing to resume), but I did not confirm that; the real Reunion-to-credits path was not driven. No task was created.

2026-12-09 Checks: task test TAG=042-full: 484 tests, 13 failed; failing names identical to Validation/TASK-040.02/editmode-full-final.xml by script (no new, none missing). Compiler warnings: Logs/editmode-042-full run left no 'warning CS' lines in Logs/Editor.log, but the CLI run is not known to log compile output, so that is weak evidence. The WebGL build logs (Logs/webgl-dev-042-*.log) compile the runtime assembly with the change and show 4 CS0618 warnings, all from the throwaway file, none from committed code. The EditMode test file itself was only compiled in the Editor run.
<!-- SECTION:NOTES:END -->
