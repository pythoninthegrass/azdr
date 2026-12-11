---
id: TASK-042
title: Fix the clipped Skip credits button label
status: Done
assignee: []
created_date: '2026-12-08T21:58:17Z'
updated_date: '2026-12-09T18:40:17Z'
labels:
  - ui
  - webgl
dependencies: []
references:
  - Assets/AzureDreams/Scripts/TowerGameController.BeldoCredits.cs
  - docs/validation/TASK-040.03/20261208T155520-040_03-credits-start.png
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
Found during TASK-040.03 WebGL verification: in a narrow portrait headless viewport (about 1200x2030 screenshot, tall and narrow) the credits button reads "kip credit" because the label overflows its fixed 128x28 rect in TowerGameController.BeldoCredits.cs (DrawBeldoCredits, CrispButton at width - 144, height - 40). Standalone follow-up: not a subtask, so TASK-040 is not blocked. Screenshots: docs/validation/TASK-040.03/20261208T155520-040_03-credits-start.png.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 The "Skip credits" label renders in full at the narrow portrait viewport and at a 16:9 desktop viewport.
- [x] #2 The button still skips the credits on click, and hold Cancel still works.
- [x] #3 Evidence is saved under docs/validation for the task.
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
1. Root cause: CrispFittedStyle (CrispText.cs:176) only shrinks a label that already fit its virtual rect (fitWidth uses source.CalcSize at the virtual size). "Skip credits" in the wide OpenDyslexic button font is wider than the fixed 128 px rect at the virtual size, so no shrink happens and the centered label is clipped on both sides ("kip credit"). This is a call-site layout problem, not a CrispButton bug.
2. Fix at the single call site (BeldoCredits.cs), leaving CrispButton unchanged (about 45 other callers share it): measure the label with GUI.skin.button.CalcSize and size the rect to max(128, measured width + padding), anchored to the right edge (x = width - 16 - buttonWidth), mirroring the Prologue.cs:989 confirm-button pattern. The rect computation is an internal static helper (BeldoCreditsSkipRect) so it is testable.
3. TDD (EditMode): stub helper first (old fixed rect), failing test that the rect is at least as wide as the measured label and stays on screen, confirm it fails on the assertion and not on compilation, then implement. Tests reach internals by reflection. The helper is pure (width, height, measured label size) because GUI.skin and CalcSize need an OnGUI context.
4. WebGL evidence: a throwaway, uncommitted harness command that starts PlayBeldoCredits, in CLI-built dev exports (task build:dev). The harness page opens at 1200x2029 (narrow portrait); `npx chrome-devtools-axi resize 1920 1080` (CHROME_DEVTOOLS_AXI_SESSION=azdr-harness, CHROME_DEVTOOLS_AXI_PORT=9335) gives 16:9. Capture before and after frames at both sizes, then click the button and hold Cancel (key Q, 300 frames) to verify AC2. Delete the throwaway command before committing.
5. Owner direction 2026-12-09: the credits button label is English-only (US English); whole-game removal of other languages is tracked in a separate follow-up task.
6. Run task test, compare failing names to docs/validation/TASK-040.02/editmode-full-final.xml by script. Save evidence under docs/validation/TASK-042/, finalize, commit with conventional commits, no attribution, no push.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-09 TDD: stub BeldoCreditsSkipRect returned the old 128x28 rect; 3 of 9 new tests failed on the width assertion (Expected >= 166 / 206, was 128), 6 passed, no compile error. After the implementation 9 of 9 pass. The tests cover the rect math only (minimum 128, grows with the label plus 16 padding, right-anchored at a 16 px margin, clamped to the screen); they do not measure real font widths, so the WebGL captures are the evidence for AC1.

2026-12-09 WebGL: dev exports Build/WebGL-dev-042-before, -042-after and -042-english, each built with an uncommitted throwaway harness command credits042 (starts PlayBeldoCredits from town; deleted before commit). Before: "kip credit" at 1200x2029 and also at 1920x1080. After (and on the final English-only build): "Skip credits" in full at both sizes. Click: on the final build at 1200x2029 a synthesized mouse move, down and up at the button center ended the credits screen. Hold Cancel: key Q for 300 frames ended the credits at 1920x1080 on the final build (and at 1200x2029 on the before and after builds). Frames in docs/validation/TASK-042; the older before/after frames came from builds that still had a second-language label, which the owner then removed from this task.

2026-12-09 Side observation, not part of this task: after credits end (click or hold Q, on the before, after and final builds) the screen shows a half stone wall and half dark frame instead of the town, unlike the TASK-040.03 credits-skipped frame. It is identical on the pre-fix build, so it is independent of this change. It is probably an artifact of starting PlayBeldoCredits outside the Beldo homecoming flow, but I did not confirm that; the real Reunion-to-credits path was not driven.

2026-12-09 Checks: task test (TAG=042-full2): 484 tests, 13 failed; failing names identical to docs/validation/TASK-040.02/editmode-full-final.xml by script. Compiler warnings: the EditMode CLI run left no 'warning CS' lines in Logs/Editor.log, which is weak evidence because the CLI is not known to log compile output. The WebGL build logs compile the runtime assembly with the change and show 4 CS0618 warnings, all from the throwaway file, none from committed code. Owner accepted this evidence for DoD #1.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
The Skip credits button no longer clips its label. CrispFittedStyle only shrinks labels that already fit their rect at the virtual size, and "Skip credits" in the wide button font never fit the fixed 128 px rect. BeldoCreditsSkipRect (BeldoCredits.cs) now widens the rect to the measured label width plus 16 px of padding, keeps the 128 px minimum, anchors to the right margin and clamps to the screen; CrispButton is unchanged. The label is a plain US English string (owner direction), and whole-game removal of other languages is a separate follow-up. Verification: 9 new EditMode tests (red on the width assertion with a stub, then green); full EditMode run has 13 failures with names identical to the 040.02 baseline; WebGL dev builds show "kip credit" before and "Skip credits" in full after at 1200x2029 and 1920x1080, a synthesized click ends the credits, and hold Q for 300 frames ends them; frames and the EditMode XML are in docs/validation/TASK-042. Caveats: the tests cover rect math only; compiler-warning evidence is weak for the test file (owner accepted); credits were started with an uncommitted throwaway harness command, not the real Reunion-to-credits path; the post-credits half-stone-wall frame also appears on the pre-fix build and was not investigated.
<!-- SECTION:FINAL_SUMMARY:END -->
