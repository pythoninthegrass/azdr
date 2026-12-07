---
id: TASK-038.05
title: >-
  Add the tower harness tools: set floor, HP and MP, give item, spawn and kill
  monsters, set seed
status: To Do
assignee: []
created_date: '2026-12-07T22:36:00Z'
labels:
  - tooling
  - harness
  - tower
dependencies:
  - TASK-038.04
references:
  - Assets/AzureDreams/Scripts/TowerFloorManager.cs
  - Assets/AzureDreams/Scripts/TowerEncounterTable.cs
  - Assets/AzureDreams/Scripts/TowerGameController.Inventory.cs
  - docs/Tower.md
  - docs/Monsters-Familiars.md
parent_task_id: TASK-038
priority: medium
type: task
ordinal: 54600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Tower-specific commands aimed at the familiar and tower backlog (TASK-011, TASK-015 and subtasks, TASK-029). `floor` jumps to a floor through the game's floor-change path; `hp` and `mp` set current values (with limits); `give` and `take` an item by name through the inventory code; `spawn` a monster species at or near a cell and `kill` the nearest or all enemies through the normal damage path so death events fire; `seed` sets the floor-generation seed for reproducible floors. Each refuses unknown names and out-of-range values with a clear error and changes nothing.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 floor changes to a valid floor through the game's own floor-change path and reports the new floor
- [ ] #2 hp and mp set current values within limits and report before and after
- [ ] #3 give and take change inventory by item name; an unknown item or an out-of-range amount is rejected and nothing changes
- [ ] #4 spawn adds a named species near a cell and kill removes the nearest or all enemies through the normal damage path
- [ ] #5 seed sets the floor-generation seed and the same seed reproduces the same floor layout
- [ ] #6 EditMode tests cover each command including the rejection paths
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
