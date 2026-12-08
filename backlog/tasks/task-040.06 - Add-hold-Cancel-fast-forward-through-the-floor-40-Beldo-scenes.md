---
id: TASK-040.06
title: Add hold-Cancel fast-forward through the floor-40 Beldo scenes
status: To Do
assignee: []
created_date: '2026-12-08T21:24:53Z'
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
- [ ] #1 Holding Cancel for the configured hold time fast-forwards the floor-40 Beldo introduction, fusion, flashback and ending scenes and a skip prompt shows while the hold is in progress
- [ ] #2 Skipping leaves the same end state as watching the scenes: the Forgive and Never branch outcomes, the absorbed-Kewne lock and the arena state are unchanged
- [ ] #3 A short Cancel press or no input plays the scenes normally and the choice prompt is never skipped
- [ ] #4 EditMode tests cover the skip state logic and the EditMode failures stay at the 13-item main baseline
- [ ] #5 The behavior is captured in a CLI-built WebGL export in Classic and Redesigned art, using the harness key command with a long frames value for the hold, with evidence saved under Validation
- [ ] #6 docs/Story-Events.md no longer says the skip is not ported
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
