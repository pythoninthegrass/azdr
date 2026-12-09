---
id: TASK-047
title: Add harness commands to open an interior and drive shop and menu screens
status: To Do
assignee: []
created_date: '2026-12-09T20:21:46Z'
labels:
  - harness
dependencies: []
references:
  - Assets/AzureDreams/Scripts/TowerGameController.Interiors.cs
  - Assets/AzureDreams/Harness/TowerCommands.cs
  - Assets/Tests/Harness/FakeHarnessGame.cs
  - docs/development.md
priority: low
type: enhancement
ordinal: 79600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The dev harness cannot reach any interior or shop menu. teleport moves within the current scene by cell, LoadInterior(id) in TowerGameController.Interiors.cs is a private coroutine, and the F2 interior list needs a mouse click that no harness command provides. TASK-046.01 therefore could not visually check the monster shop, general store, Weedy book, home goods, restaurant, gift dialogue or inventory item text in a WebGL export (only the F2 interior labels were captured).

Proposed shape, to confirm while planning: an enter_interior {id} command (new IHarnessGame member, FakeHarnessGame stub, implementation beside LoadInterior in TowerGameController.Harness.cs, command registration and tests), then teleport to the counter cell plus the existing key command to open each shop page. Check whether the inventory screen, the restaurant and the heroine gift dialogue can be reached the same way, or need further commands such as give for held items.

Context: TASK-038 built the harness (AZDR_HARNESS define, Web-Dev profile, MCP server). Never ship the commands in the release profile.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 enter_interior {id} loads the named interior scene in a Web-Dev export and refuses an unknown id with a clear error.
- [ ] #2 Through the MCP, a documented sequence of commands opens the monster shop, general store, Weedy book and Koh home goods screens and a screenshot is saved for each.
- [ ] #3 The inventory item text, the restaurant dish description and a heroine gift response can be reached through the MCP, or the task records which one cannot and why.
- [ ] #4 EditMode tests cover the new command, the FakeHarnessGame stub is updated, and the release Web profile contains no harness code.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
