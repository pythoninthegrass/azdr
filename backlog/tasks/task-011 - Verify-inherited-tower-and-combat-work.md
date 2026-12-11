---
id: TASK-011
title: Verify inherited tower and combat work
status: To Do
assignee: []
created_date: '2026-12-06 00:45'
updated_date: '2026-12-06 00:46'
labels:
  - verification
  - tower
dependencies: []
priority: high
ordinal: 11000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Container for the tower and combat portion of the upstream [needs test] queue inherited at the fork: HANDOFF.md entries from 2026-11-26 through 2026-12-04 whose code was written upstream but never verified in Editor/Play. Subtasks cover species abilities and monster specials, monster AI and familiar orders, the Beldo confrontation, the racetrack, return magic and elevator crystals, and Koh visuals and equipment. The parent closes when every subtask is Done and the covered HANDOFF.md entries have moved to 'Done recently' with dates.
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 All subtasks are Done
- [ ] #2 Covered HANDOFF.md [needs test] entries for tower and combat have moved to Done recently with dates
- [ ] #3 No covered entry remains [needs test] without a blocking note
<!-- AC:END -->
