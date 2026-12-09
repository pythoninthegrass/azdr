---
id: TASK-048
title: Make the harness state command report the current interior
status: To Do
assignee: []
created_date: '2026-12-09T22:43:58Z'
labels:
  - harness
dependencies: []
references:
  - Assets/AzureDreams/Scripts/HarnessGame.cs
  - Assets/AzureDreams/Scripts/TowerGameController.Harness.cs
  - Assets/AzureDreams/Harness/TowerCommands.cs
  - Assets/Tests/Harness/FakeHarnessGame.cs
  - docs/development.md
priority: low
type: enhancement
ordinal: 80600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The harness state command reports area, floor, position and cell but not which interior scene is loaded, so a command sequence that calls enter_interior has to watch for a changed position instead. Add the loaded interior id (empty or null outside an interior) to HarnessGameState and the state reply, update FakeHarnessGame and the tests, and change the enter_interior reply's pollState text to say state reports the interior. Found while doing TASK-047.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 state reports the loaded interior id, and null or empty when no interior is loaded.
- [ ] #2 EditMode tests cover the new field, FakeHarnessGame is updated, and the enter_interior reply and docs/development.md describe polling state for the interior.
- [ ] #3 In a Web-Dev export, state shows Interior_14_monster_shop after enter_interior monster_shop and no interior after leaving it.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
