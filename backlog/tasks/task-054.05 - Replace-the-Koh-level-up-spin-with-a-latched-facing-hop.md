---
id: TASK-054.05
title: Replace the Koh level-up spin with a latched-facing hop
status: Done
assignee:
  - pythoninthegrass
created_date: '2026-12-11T21:04:00Z'
updated_date: '2026-12-16T03:58:24Z'
labels:
  - upstream-review
  - tower
  - visual
dependencies: []
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
  - docs/validation/TASK-054.05/README.md
parent_task_id: TASK-054
priority: medium
ordinal: 93600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
AZDR's Koh level-up celebration spins through the directions (KohSpriteView.cs:462-465 LevelUpDirections, 1005-1014, 1110-1115; PresentLevelUp at 465; fixed 11/64 pivot in KohSpriteView.ReturnPose.cs:30; LevelUpCelebrationDuration 2.4 s in Experience.cs:38). Retail ../azure-dreams-decomp/src/dungeon/player/begin_selected_target_level_up.c:20-43 starts action 9: it reads the facing once and indexes return_magic_frames[((viewAngle + target->facing + 0x100) >> 9) & 7] (a direction, not a cel), plays sound 0x201, sets action_timer 0x78 and calls raise_entity_level. So the facing is latched and there is no spin. Not confirmed: the hop itself (return-bank cel 4 then cel 5, a 16-frame jump), which comes from upstream's reading of an action-9 per-tick handler that was not found in the C, and upstream's own comment calls the order 'owner-described'; the frame rate behind 0x78 is also unknown (upstream assumes 4 s). Owner decision on 2026-12-11: keep AZDR's 2.4 s duration, so the hop must fit it. Upstream hunks: KohSpriteView.cs (level-up hop, classic lift column fallback for missing columns 12-14, HasBootContact, handsFree), .ReturnPose.cs (per-cel pivot, PresentReturnPoseCel) and .ActionsHD.cs (return bank grounding). Mark the frame order as an inference.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 The facing is latched when the celebration starts and the Koh does not spin
- [x] #2 The hop uses return-bank cels with per-cel grounded pivots and fits the existing 2.4 s celebration
- [x] #3 The classic lift fallback no longer shows missing columns 12 to 14
- [x] #4 The hop timing and cel order are documented as upstream inference
- [x] #5 Pose selection is covered by an EditMode test and a visual check is recorded in docs/validation for the task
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
1. Add EditMode regression coverage through the existing sprite presentation path for the latched octant, return-bank cels and grounded hop, and Classic held-walk fallback; confirm it fails before changing production code.
2. Latch the camera-relative octant at celebration start. Run the upstream-inferred 30 Hz pose sequence (standing cel 5 for two frames, cel 4 during one 16-frame hop, then standing cel 5) using elapsed time within the existing 2.4 s window. Preserve the popup and wind-crystal ascent sequence.
3. Measure the native return atlas support pivots and pass the normalized pivots to its HD bank. Use columns 8–10 when Classic lacks held-walk columns 12–14; keep the HD columns when installed.
4. Run the full EditMode suite, compile and CLI-build Web-Dev, and capture the hop and popup in the isolated headless harness. Record sources and evidence in docs/validation/TASK-054.05.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
The retail C confirms the one-time directional lookup; upstream’s final owner-described presentation is cel 5 for two frames, cel 4 for a 16-frame parabolic hop, then cel 5. Kept AZDR’s 2.4 s controller window and existing wind-crystal cel sequence. Upstream’s HasBootContact hook has no counterpart in this fork.

Filtered EditMode: five expected failures before the fix (wrong bank in both styles; null sprites for three Classic stride slots), then five passes. The return pivots were measured from the bundled extracted PNG and baked into the existing sprite view to avoid GPU readback at action start.

Full EditMode: 712 total, 710 passed, 0 failed, 2 expected audio-import inconclusives. Recompile reported 0 errors and warnings. Web-Dev built with no C# warnings and the same four Firefox/WebGPU notices as TASK-054.04.

The isolated Classic and Reimagined browser runs captured the right-facing airborne and landed poses and return to idle on the same tile. Both reported popupShown: true; Classic captured the label. No browser console errors. Screenshots and transcript are under docs/validation/TASK-054.05/.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Koh keeps his starting camera-relative direction through one grounded return-bank hop during the existing 2.4-second celebration. Classic held walking uses available native cels for slots 12–14. The pose order and 30 Hz timing remain upstream inference, documented alongside the retail directional lookup. Full EditMode passed with zero failures (two expected audio-import inconclusives), and both art styles were verified in isolated WebGL with the level-up popup preserved.
<!-- SECTION:FINAL_SUMMARY:END -->
