---
id: TASK-015.04
title: Add the Picket Steal and Throw up manual commands
status: To Do
assignee: []
created_date: '2026-12-07 00:42'
labels:
  - tower
  - monsters
dependencies: []
references:
  - docs/MonsterTraitsAndAbilities.md
  - docs/DecompilationReference.md
parent_task_id: TASK-15
priority: medium
ordinal: 34600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Native: variant 0 'Steal something' / 'Steal an item from enemy'; variant 1 'Throw up' / 'Throw up the stolen item'. Cost 2 MP (0x200, monster/picket/update_picket_dash_and_retreat.c and show_picket_held_item.c). Wild rule: 1/2 while empty-handed and facing Koh. The remake has Picket theft from Koh in the wild but no manual command.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Steal and Throw up each cost 2 MP and follow the native holding-item rules (Throw up only while carrying a stolen item)
- [ ] #2 EditMode tests cover command dispatch and the MP cost
- [ ] #3 The command appears in the familiar command UI
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
