---
id: TASK-015.01
title: Add the Blume Brainwash manual command
status: Done
assignee: []
created_date: '2026-12-07T00:42:00Z'
updated_date: '2026-12-10T18:43:07Z'
labels:
  - tower
  - monsters
dependencies: []
references:
  - docs/Monsters-Familiars.md
  - docs/Decomp-and-Rendering.md
parent_task_id: TASK-15
priority: medium
ordinal: 31600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Native: menu variant 0 'Brainwash' / 'Confuse the enemy' (sic). Cost 16 MP (0x1000, monster/blume/spawn_directional_particles_and_reset_actor.c). Wild rule for reference: 1/4, a linked party actor within 1 tile, height difference under 0x21, not already brainwashed. The wild brainwash already exists in the remake; the manual command does not.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Blume's command costs 16 MP and targets an adjacent actor within the native height limit that is not already brainwashed
- [x] #2 EditMode tests cover command dispatch and the MP cost
- [x] #3 The command appears in the familiar command UI
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Blume brainwash command implemented. Cost 16 MP (0x1000). Targets an adjacent party actor within 1 tile, height difference under 0x21 (33), not already brainwashed. Reuses existing QueueBrainwash method. Tests cover command registration, label, and MP cost. Full EditMode suite passes (253/268, 13 baseline failures).

Review fix: the first version picked the first adjacent actor, which could be Koh or an ally. Native try_toggle_brainwash_status skips player-side targets, so the command now targets enemies only (BrainwashNeverTargetsKohOrAnAllyNextToTheFamiliar). Native brainwash toggles an existing brainwash off and rolls on the attacker's luck; the remake skips already-brainwashed targets and rolls on the target's luck in QueueBrainwash. Both are left as is here; the luck mismatch is a separate task.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Live pass on a CLI-built Web-Dev export (task build:dev TAG=t015) through azdr-mcp, no Editor Play mode. A new harness command, familiar, put a level 3 Blume in the red collar. The collar Command list shows Brainwash (AC3). Two uses on an adjacent Kewne each cost 16 MP (80 to 64 to 48, AC1) and both rolled "Kewne resisted." Not observed live: a successful roll, the already-brainwashed refusal and the enemies-only filter; the unit tests cover them. Evidence and notes are in docs/validation/TASK-015.01/ (live-run.md, screenshots, plist hashes unchanged). Release build: no warning CS and no harness markers.
<!-- SECTION:FINAL_SUMMARY:END -->
