---
id: TASK-040
title: 'Reconcile the upstream changes from GitHub issue #9'
status: To Do
assignee: []
created_date: '2026-12-08T19:48:21Z'
labels:
  - upstream-review
dependencies: []
references:
  - https://github.com/pythoninthegrass/azdr/issues/9
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/commit/d180f0f92e86dc3b3cfabb4bed3837766960a02b
type: task
ordinal: 59600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Track disposition of the changes proposed in the first upstream reconciliation issue for commit d180f0f9. AZDR is a hard fork and the presence or absence of an upstream filename alone does not establish whether the corresponding behavior is already covered. Keep the shared GitHub issue open until all proposed work and review items are resolved.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Every reconciliation subtask is Done.
- [ ] #2 Each proposed upstream change has a recorded disposition: ported, already covered, or not applicable, with supporting evidence.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
- [ ] #6 After all subtasks are Done, the final commit message ends with `Closes #9`.
<!-- DOD:END -->
