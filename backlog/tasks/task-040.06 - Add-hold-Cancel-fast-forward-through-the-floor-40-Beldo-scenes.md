---
id: TASK-040.06
title: Add hold-Cancel fast-forward through the floor-40 Beldo scenes
status: Done
assignee: []
created_date: '2026-12-08T21:24:53Z'
updated_date: '2026-12-10T10:48:02Z'
labels:
  - upstream-review
dependencies: []
references:
  - https://github.com/pythoninthegrass/azdr/issues/9
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/commit/d180f0f92e86dc3b3cfabb4bed3837766960a02b
  - TASK-040.02
documentation:
  - docs/Story-Events.md
  - docs/development.md
parent_task_id: TASK-040
priority: low
ordinal: 66600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Upstream commit d180f0f9 (tecbravin/azure-dreams-reimagined, GitHub issue #9) lets the player hold Cancel to fast-forward the long floor-40 Beldo confrontation scenes on replays, with an on-screen skip prompt. TASK-040.02 ported the encounter corrections but left this out on purpose: it is a new feature, not a correction, and the owner wanted it tracked separately. AZDR already has a dialogue skip helper and a Kewne skip hold-time constant that the upstream change builds on.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Holding Cancel for the configured hold time fast-forwards the floor-40 Beldo introduction, fusion, flashback and ending scenes and a skip prompt shows while the hold is in progress
- [x] #2 Skipping leaves the same end state as watching the scenes: the Forgive and Never branch outcomes, the absorbed-Kewne lock and the arena state are unchanged
- [x] #3 A short Cancel press or no input plays the scenes normally and the choice prompt is never skipped
- [x] #4 EditMode tests cover the skip state logic and the EditMode failures stay at the 13-item main baseline
- [x] #5 The behavior is captured in a CLI-built WebGL export in Classic and Redesigned art, using the harness key command with a long frames value for the hold, with evidence saved under docs/validation
- [x] #6 docs/Story-Events.md no longer says the skip is not ported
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
Status 2026-12-10 (repo 2bd3b97c): researched, awaiting owner approval of the skip design before any code.

Checked against the code
- AC5 is stale: use `command("key", {"key": "Q", "ms": 2500})` (TASK-051), not a frames value; the game needs 2 s of unscaled time and the reply returns at once, so wait the hold out.
- No shared hold helper exists. The pattern is copied three times (Tutorial.cs HandleKewneMeeting, Prologue.cs HandlePrologueInput, BeldoCredits.cs HandleBeldoCreditsSkip). What is shared is the constant KewneSkipHoldSeconds (2 s) and DrawDialogueSkipPrompt(width, progress). Beldo will reuse both.
- BeldoWait is `private static` (Beldo.cs:215) and uses WaitForSecondsRealtime; it must become an instance method to read skip state.
- Waits to fast-forward: every BeldoWait in BeldoScript.cs (Vision, Introduction, Rescue, Victory), BeldoArena.cs (fusion 43, break-seal facings and 26/5/5/61 waits, BeldoSeparate 4), BeldoKewneApproach.cs (phases 0-4 waits, BeldoKewneFly, absorbed loop), KewneReturn.cs (15); BeldoButton (page waits for voice end and press); BeldoShowPicture/BeldoRemovePicture (lift animation); PlayBeldoVoice; time-based loops BeldoApproach and BeldoSwordStrike (BeldoScript/Beldo.cs).
- Upstream d180f0f9 skippable scenes: Introduction, Rescue, Victory. Vision (floor 31) and Reunion are excluded. AC1 names intro, fusion, flashback and ending, so same scope.

Design options
A (recommended, upstream's approach): fast-forward. A `_beldoSkipping` flag makes BeldoWait return at once, BeldoButton auto-advance every page except the choice, picture changes instant, voices not started, time-based loops end on the next frame. Every script step still runs, so every side effect (seal charge/release/take sword, Kewne absorption and AbsorbPartyKewne, BeldoEndStaging, PlayAreaMusic, flags, CompleteBeldoVictory, RemoveDepartedKewne via _beldoKewneLeaves) executes through the same code as watching. Risk to AC2: low; only steps that live inside a time loop need care (absorption effect at frame 3, LandBeldoRescueStrike which already has a `!landed` catch-up, BeldoKewneAbsorbed cleanup after the loop).
B: jump to end state with explicit state application (cancel coroutine, then set sword/egg/seal/camera/music/Kewne lock/flags by hand). Duplicates the scene logic and every new step needs a mirror; AC2 risk high (seal view, planted sword, camera focus, absorbed lock, branch choice, hidden familiar renderers).
Choice: A.

AC3 design
- The choice is BeldoButton with _beldoChoosing; skipping is cleared when the choice starts (as upstream) so the page waits for the player. After the choice a new 2 s hold is needed for the tail (needs-release guard).
- Differs from upstream: upstream sets needs-release only after a skip. AZDR guard follows Prologue/Credits: a Cancel already held when the scene starts must be released first.
- Short press: nothing changes; the hold timer resets on release.

Testability
- New small pure struct (BeldoSkipHold or similar, one file) holding held seconds and needs-release, with Update(pressed, canSkip, dt) -> bool triggered. EditMode tests in Assets/Tests/Editor cover: below 2 s does nothing, 2 s triggers once, release resets, held-on-entry needs release, canSkip false (choice, non-skippable scene) never triggers. Used only by Beldo; Tutorial/Prologue/Credits are not touched.
- Wait/page/picture behavior depends on the scene and is proven live, not in EditMode.

Build and evidence
- TDD: failing EditMode test first. Build `task build:dev TAG=...` in the background, check Logs for `warning CS`, drive it through azdr-mcp (headless, no AUTO_CONNECT/USER_DATA_DIR). Evidence under docs/validation/TASK-040.06/ for Classic and Redesigned.
- Reachability to confirm before relying on it: new_game, enter_tower generated:false, floor 40 should reach the Introduction (Beldo within 8 cells). Rescue needs Koh at 0 HP with Kewne in the party and `hp` only accepts 1..max, so it may need Beldo to land the hit; Victory may be reachable with `kill`. If a scene cannot be reached headless I will say so and ask before narrowing AC1/AC5.
- End: `task build` release (no `warning CS`, no harness markers per docs/validation/TASK-051/release-static-scan.txt), `task test` Editor closed vs the 13 baseline names in docs/validation/TASK-040.02/editmode-full-final.xml, docs/Story-Events.md line 168 and the Video and cutscene input section, leave Web-Dev active.

Open decision for the owner: approve design A, scope (Introduction, Rescue, Victory) and the held-on-entry guard.

Final (2026-12-10): shipped design A as planned. Additions: sound effects and the seal blink are muted while skipping (owner request); the absorption effect fires once when the absorbed loop is skipped; hold timing is the BeldoSkipHold struct. Evidence in docs/validation/TASK-040.06/.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-10: owner approved design A (fast-forward), scope Introduction/Rescue/Victory, and the held-on-entry guard. Red: BeldoSkipHoldTests failed to compile (type missing). Green: 8/8 pass (Logs/editmode-beldoskip-green.xml). Implemented BeldoSkipHold.cs plus _beldoSkipping in Beldo.cs (BeldoWait now instance, BeldoButton, picture lift, voice, BeldoApproach, BeldoSwordStrike, prompt), BeldoKewneApproach.cs (fly and absorbed loops; absorption effect now fires once even when skipped) and BeldoScript.cs (BeldoEndScene resets the flag). Known cosmetic: PlayRetailSound cues in the scripts still fire in one burst while skipping; not gated. Dev build tag beldoskip started.

2026-12-10: owner asked for silence during skip. PlayRetailSound, PlayBeldoSealBlink return early while _beldoSkipping, and starting a skip stops the seal audio (voice was already gated). First dev build was killed and restarted so the export includes this.

2026-12-10: live run on Build/WebGL-dev-beldoskip in Redesigned and Classic (docs/validation/TASK-040.06/live-run.md). Verified: prompt shows, short press does not skip, 2.5 s hold fast-forwards Introduction and Victory, held-on-entry Cancel does not skip, Rescue skip stops at the choice and the choice survives a held Q, tail needs a fresh hold. Not verified: Forgive branch, watched-vs-skipped end-state comparison, Kewne removal after Never. docs/Story-Events.md updated. Release build and full EditMode run still to do.

2026-12-10: release build (Build/WebGL-20261210-032113): no warning CS, no harness markers, positive control on the dev build (docs/validation/TASK-040.06/release-static-scan.txt). Full EditMode run: 557 total, 13 failed, same names as docs/validation/TASK-040.02/editmode-full-final.xml (compared by name, none new, none fixed); the 8 BeldoSkipHold tests pass (docs/validation/TASK-040.06/editmode-full-final.xml). AC5 used key with ms instead of a frames value, as TASK-051 allows. AC2 left unchecked: the Forgive branch, a watched-vs-skipped end-state comparison and Kewne leaving after Never were not observed; waiting on the owner.

2026-12-10: owner accepted AC2 on the design argument (every script step still runs through the same code; only waits, pages, pictures, voices, sound effects and time loops are shortened). Not observed live: Forgive branch, a watched-vs-skipped end-state comparison, Kewne leaving after Never.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Holding Cancel (Q) for 2 s during the floor 40 Introduction, Rescue or Victory scene now fast-forwards it, with the shared skip prompt filling while the hold progresses. Design is upstream's fast-forward: a `_beldoSkipping` flag makes BeldoWait return at once, pages advance without a press or the voice, picture changes are instant, voices and sound effects are muted, and the time loops (approach, sword strike, Kewne flight and absorption) end on the next frame. Every script step still runs, so seal, absorbed-Kewne lock, music, flags, rewards and the Forgive and Never outcomes use the same code as watching. The choice always waits and clears the skip; the ending after it needs a new hold. A Cancel held when a scene opens must be released first (differs from upstream, which only guards after a skip). Timing lives in the new BeldoSkipHold struct with 8 EditMode tests. docs/Story-Events.md describes the behavior. Verification: full EditMode run has the same 13 failures as the baseline (by name); dev and release builds have no `warning CS`; the release export has no harness markers; live runs in Classic and Redesigned (key with ms) showed the prompt, no skip on a short press, no skip when held on entry, skip of Introduction and Victory, Rescue stopping at the choice, the choice surviving a held Q and the tail needing a fresh hold. Risks: AC2 was accepted on the design argument; the Forgive branch, a watched-vs-skipped comparison and Kewne leaving after Never were not observed live, and the sound muting cannot be heard headless. Evidence: docs/validation/TASK-040.06/.
<!-- SECTION:FINAL_SUMMARY:END -->
