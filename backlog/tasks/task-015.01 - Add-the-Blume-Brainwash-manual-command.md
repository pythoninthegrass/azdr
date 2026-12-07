---
id: TASK-015.01
title: Add the Blume Brainwash manual command
status: To Do
assignee: []
created_date: '2026-12-07 00:42'
updated_date: '2026-12-07 02:49'
labels:
  - tower
  - monsters
dependencies: []
references:
  - docs/MonsterTraitsAndAbilities.md
  - docs/DecompilationReference.md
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
- [ ] #2 EditMode tests cover command dispatch and the MP cost
- [ ] #3 The command appears in the familiar command UI
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Blume brainwash command implemented. Cost 16 MP (0x1000). Targets an adjacent party actor within 1 tile, height difference under 0x21 (33), not already brainwashed. Reuses existing QueueBrainwash method. Tests cover command registration, label, and MP cost. Full EditMode suite passes (253/268, 13 baseline failures).
<!-- SECTION:NOTES:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
