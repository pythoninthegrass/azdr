---
id: TASK-012
title: Verify inherited town work
status: To Do
assignee: []
created_date: '2026-12-06 00:45'
updated_date: '2026-12-06 00:46'
labels:
  - verification
  - town
dependencies: []
priority: high
ordinal: 12000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Container for the town portion of the upstream [needs test] queue inherited at the fork (HANDOFF.md entries from 2026-11-26 through 2026-12-04). Subtasks cover the resident sprite batch, the HD monster batch, the streamed HD art pipeline, HD downscale and compression artifacts, town colliders and geometry, and town events and staging. The parent closes when every subtask is Done and the covered HANDOFF.md entries have moved to 'Done recently' with dates.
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
- [ ] #2 Covered HANDOFF.md [needs test] entries for the town have moved to Done recently with dates
- [ ] #3 No covered entry remains [needs test] without a blocking note
<!-- AC:END -->
