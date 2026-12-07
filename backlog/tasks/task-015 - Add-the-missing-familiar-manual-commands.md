---
id: TASK-015
title: Add the missing familiar manual commands
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-07 00:42'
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
TASK-002 traced the native manual commands (docs/MonsterTraitsAndAbilities.md, 'Native manual commands, costs and targets'). The remake already has Golem, Tyrant, Killer and Stealth commands; Pulunpa has none in retail. The missing commands are Blume Brainwash, Manoeva Transform and Disguise/Duplicate, Barong Change item, Picket Steal and Throw up, Viper Bite, Naplass Sleep, Garuda Abduct and the U-Boat Scout command, tracked as subtasks 15.01 to 15.08. Volcano's manual command has a label and aiming but no case in TryFamiliarSpeciesAbility; verify it as part of this parent.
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
- [ ] #1 EditMode tests cover command dispatch and costs
- [ ] #2 The commands appear in the familiar command UI
- [ ] #3 Each subtask is Done and its command appears in the familiar command UI with the native cost and target rules
- [ ] #4 Volcano's manual Create a rock command is verified or fixed (no case exists in TryFamiliarSpeciesAbility)
<!-- AC:END -->
