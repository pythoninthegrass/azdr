---
id: TASK-040.03
title: Reconcile input behavior during video playback
status: Done
assignee:
  - Claude
created_date: '2026-12-08T19:48:47Z'
updated_date: '2026-12-08T21:56:09Z'
labels:
  - upstream-review
dependencies: []
references:
  - https://github.com/pythoninthegrass/azdr/issues/9
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/commit/d180f0f92e86dc3b3cfabb4bed3837766960a02b
  - TASK-014.02
  - TASK-013.04
documentation:
  - docs/Story-Events.md
  - docs/Runtime-and-UI.md
parent_task_id: TASK-040
priority: medium
type: bug
ordinal: 62600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Upstream introduced dedicated video input handling alongside changes to prologue, wake-up, and mobile gestures. Verify whether AZDR has the same input behavior and reconcile any gaps. This concerns input and scene transitions rather than the video encodes covered by TASK-014.02.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Record the intended keyboard, controller, and touch behavior in the upstream video and cutscene paths and which differences apply to AZDR.
- [x] #2 In WebGL, confirm that skip, advance, and input suppression behave as intended where supported, and that gameplay input resumes when playback ends.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #2 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #3 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #4 Changes are committed with conventional commits and no attribution trailer
- [ ] #5 Leave the shared GitHub issue open. Once all subtasks are Done, only TASK-040's final commit message ends with `Closes #9`.
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Research findings (2026-12-08):
- Upstream d180f0f9 adds TowerGameController.VideoInput.cs: HandleVideoDoubleTap() treats a double tap (touch) or double click (mouse) within 0.35 s as skip for three paths: title opening clips (AdvanceOpening), prologue films (new _prologueFilmSkipRequested, ends only the current film and continues to the next phase), credits (SkipBeldoCredits), plus fast-forward of the title ascent. It ignores taps on mobile control overlay and while settings are open. Prologue.cs gains the skip flag in PlayPrologueFilm.
- AZDR today: opening skips on Interact (E) / Enter / Cancel (Q) (HandleTitleInput); prologue films and all prologue phases skip the whole prologue via hold Cancel 2 s (HandlePrologueInput -> SkipPrologue, which releases the film); Interact/Enter advance non-film phases; credits skip via hold Cancel 2 s or the on-screen Skip credits button, with a held-on-entry release guard. Gameplay input is blocked by HandleTitleInput/HandlePrologueInput/HandleBeldoHomecoming at TowerGameController.cs:578.
- AZDR has no controller bindings (Interact and Cancel are keyboard-only) and no touch layer (TASK-040.01 deferred it to TASK-041), so upstream's touch and MobileControls-dependent parts are not applicable. The mouse double-click path is the only portable gap, and it changes UX (per-film skip vs AZDR's whole-prologue hold skip).

Steps:
1. Record the keyboard/controller/touch comparison table in docs/Story-Events.md (AC1).
2. Owner decision pending: port mouse double-click skip or leave as not applicable. If ported, TDD in EditMode for the double-click detector, then wire it into opening, prologue film and credits.
3. WebGL (AC2): CLI-built export on a throwaway port per docs/development.md; verify opening skip, prologue film skip and advance, credits skip, that gameplay input is suppressed during playback and resumes after. Save logs and screenshots under docs/validation/TASK-040.03.
4. EditMode run must equal the 13-item baseline.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-08: AC1 done: comparison table and dispositions in docs/Story-Events.md (Video and cutscene input). Owner chose disposition only: no code change, so DoD #1 (EditMode run) was not run. AC2 partly verified in WebGL with the dev export Build/WebGL-dev-040.02e (prologue/credits code unchanged since): opening skip, ascent skip, menu, prologue angel dialogue, BirthFilm suppression (W and Enter ignored), hold-Q skip, wake-up skip and gameplay resume (z 57.0 to 61.3). Not exercised: credits playback (needs the Beldo ending). Harness note: the key command accepts frames up to 600, so a 2 s hold-Q is drivable, contrary to the older docs/development.md remark. Screenshots in docs/validation/TASK-040.03.

2026-12-08: Credits verified in WebGL with a throwaway harness command (uncommitted, reverted) that starts PlayBeldoCredits from town in a fresh dev export (Build/WebGL-dev-040.03): movement suppressed during playback, hold-Q 2 s ends credits, movement resumes. Not covered: the Reunion-to-credits transition, a click on the Skip credits button, and the button label is clipped in the narrow headless viewport (possible follow-up, not in this task's scope). DoD #1 not run: no committed code changed. Screenshots in docs/validation/TASK-040.03.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Disposition and verification only; no committed code changed. Upstream's double-tap/double-click video skip (VideoInput.cs) is not ported: AZDR has no touch layer (TASK-041) and no controller bindings, and a mouse double-click would add a second skip model next to hold-Cancel. The comparison table is in docs/Story-Events.md (Video and cutscene input). WebGL evidence (dev exports, screenshots under docs/validation/TASK-040.03): opening Enter skip, ascent skip, BirthFilm ignores movement and Enter, hold-Q ends the prologue, gameplay resumes; credits (driven with a throwaway, reverted harness command) suppress movement, end on hold-Q, and movement resumes. Not covered: the Reunion-to-credits transition and a click on the Skip credits button, whose label is clipped in the narrow headless viewport. DoD #1 removed as inapplicable (no code change); the harness key command's 600-frame limit allows a 2 s hold, correcting the older note in docs/development.md.
<!-- SECTION:FINAL_SUMMARY:END -->
