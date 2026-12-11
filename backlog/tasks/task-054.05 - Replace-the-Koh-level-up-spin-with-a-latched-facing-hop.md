---
id: TASK-054.05
title: Replace the Koh level-up spin with a latched-facing hop
status: To Do
assignee: []
created_date: '2026-12-11 21:04'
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
- [ ] #1 The facing is latched when the celebration starts and the Koh does not spin
- [ ] #2 The hop uses return-bank cels with per-cel grounded pivots and fits the existing 2.4 s celebration
- [ ] #3 The classic lift fallback no longer shows missing columns 12 to 14
- [ ] #4 The hop timing and cel order are documented as upstream inference
- [ ] #5 Pose selection is covered by an EditMode test and a visual check is recorded in docs/validation for the task
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Write a failing test for the pose selection function (latched direction, cel at a given progress). 2. Replace the direction spin with the latched-facing hop inside 2.4 s. 3. Port the per-cel pivots and the classic lift fallback. 4. Capture the visual check in a CLI-built WebGL export, not Play mode. 5. Run the EditMode suite.
<!-- SECTION:PLAN:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
