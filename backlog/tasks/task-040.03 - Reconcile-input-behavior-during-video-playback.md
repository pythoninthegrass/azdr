---
id: TASK-040.03
title: Reconcile input behavior during video playback
status: To Do
assignee: []
created_date: '2026-12-08T19:48:47Z'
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
- [ ] #1 Record the intended keyboard, controller, and touch behavior in the upstream video and cutscene paths and which differences apply to AZDR.
- [ ] #2 In WebGL, confirm that skip, advance, and input suppression behave as intended where supported, and that gameplay input resumes when playback ends.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
- [ ] #6 Leave the shared GitHub issue open. Once all subtasks are Done, only TASK-040's final commit message ends with `Closes #9`.
<!-- DOD:END -->
