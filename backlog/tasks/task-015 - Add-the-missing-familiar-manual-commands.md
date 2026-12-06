---
id: TASK-015
title: Add the missing familiar manual commands
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-06 00:46'
labels:
  - tower
  - monsters
dependencies:
  - TASK-002
  - TASK-006
references:
  - docs/MonsterTraitsAndAbilities.md
  - docs/DecompilationReference.md
priority: medium
ordinal: 15000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The traits/abilities audit (TASK-002) lists manual commands the retail game has but the remake lacks: Golem, Tyrant, Killer, Stealth, Pulunpa and Blume. Trace the native dispatch, costs and targets in the decomp first (TASK-002 output, with TASK-006 confirming the uncertain values), then implement each command with its native cost and targeting rules.
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Golem, Tyrant, Killer, Stealth, Pulunpa and Blume gain their native manual commands with costs and targets per the TASK-002 trace
- [ ] #2 EditMode tests cover command dispatch and costs
- [ ] #3 The commands appear in the familiar command UI
<!-- AC:END -->
