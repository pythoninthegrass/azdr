---
id: TASK-020
title: Investigate the bowling NullReferenceException in TickBowlingBall
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-06 00:46'
labels:
  - minigames
  - bug
dependencies: []
references:
  - HANDOFF.md
priority: low
ordinal: 20000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
A reported NullReferenceException in TickBowlingBall. Investigate separately and never drive a full bowling match in Play mode on the owner machine (PlayerPrefs rule); reproduce through code inspection, an EditMode harness or an owner confirmation session.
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
- [ ] #1 The root cause is identified with a reproduction that never drives a full match in Play mode on the owner machine
- [ ] #2 A fix lands with an EditMode regression test or the blocker is documented
<!-- AC:END -->
