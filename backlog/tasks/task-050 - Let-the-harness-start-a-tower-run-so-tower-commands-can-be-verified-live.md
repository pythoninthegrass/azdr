---
id: TASK-050
title: Let the harness start a tower run so tower commands can be verified live
status: To Do
assignee: []
created_date: '2026-12-10T06:54:17Z'
labels:
  - tooling
  - harness
dependencies: []
references:
  - docs/development.md
  - Assets/AzureDreams/Scripts/HarnessGame.cs
  - >-
    backlog/tasks/task-038 -
    Build-an-in-game-dev-harness-and-MCP-server-for-the-WebGL-build.md
priority: medium
type: feature
ordinal: 82600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The harness cannot start a tower run: a headless Web-Dev run starts in town, and the tower commands (teleport, set floor, set HP and MP, give item, spawn and kill monsters, set seed, and the others in the Tower harness commands section of docs/development.md) refuse with a clear error while the area is Town. They are verified only by EditMode tests, never against a live WebGL build. Find a way to enter the tower from the harness without Editor Play mode and without writing the owner's PlayerPrefs saves, then exercise the tower commands against a CLI-built Web-Dev export. Decide the mechanism (a harness command that starts a run through the game's own start-run path, or driving the town UI with trusted CDP input) in the plan and confirm it with the owner.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A harness command or documented driver step takes a headless Web-Dev build from town into a tower run without Editor Play mode
- [ ] #2 Starting the run never writes the owner's PlayerPrefs saves
- [ ] #3 At least the teleport, set floor, spawn and kill commands are exercised against the live export with evidence saved under Validation
- [ ] #4 docs/development.md no longer says the harness cannot start a tower run
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
