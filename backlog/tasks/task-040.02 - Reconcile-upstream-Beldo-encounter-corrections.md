---
id: TASK-040.02
title: Reconcile upstream Beldo encounter corrections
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
  - TASK-011.03
documentation:
  - docs/Story-Events.md
  - docs/development.md#release-workflow
parent_task_id: TASK-040
priority: high
type: bug
ordinal: 61600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Upstream changed the Beldo encounter and homecoming, added a Kewne approach scene, and introduced a planted-sword sprite. AZDR has its own existing encounter logic, so determine which behavior is missing before adapting the fixes. TASK-011.03 tracks verification of the earlier inherited confrontation.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Identify the upstream fight, arena, and homecoming behavior changes and record which ones AZDR needs or already covers.
- [ ] #2 Verify Kewne's approach and dialogue, the planted sword where appropriate, and the affected Beldo transitions without regressing the existing branch outcomes.
- [ ] #3 Capture the affected scenes in WebGL in the applicable art modes and route any new sprite through the release asset bundle.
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
