---
id: TASK-059
title: Add a harness command to leave the tower and return to town
status: To Do
assignee: []
created_date: '2026-12-12 05:13'
labels:
  - harness
dependencies: []
references:
  - docs/development.md
  - Assets/AzureDreams/Harness/TowerCommands.cs
  - Assets/AzureDreams/Scripts/HarnessGame.cs
  - docs/validation/TASK-014.01/README.md
priority: low
ordinal: 106600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Found in the TASK-014.01 listening pass (2026-12-12): once a harness session has run `enter_tower`, nothing returns it to the town. `enter_tower` and `enter_interior` are town-only, `new_game` is refused unless the title screen is up, and the `teleport` command only moves within the current area. To hear the Town music again after a tower run, the session had to be closed and reopened (about a minute, plus a fresh `new_game`). Add a harness command (for example `leave_tower`) that returns to the town the way the game does, through the same path as the Wind Crystal or an elevator exit, so the area music, town state and PlayerPrefs behave as in play. It stays behind AZDR_HARNESS, takes the same test-first path as the other commands (FakeHarnessGame, TowerCommandsTests, HarnessGatingTests), and gets a row in the command catalog in docs/development.md.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A harness command returns a session from the tower to the town, refused with a clear message when the area is not Tower or a turn is resolving
- [ ] #2 After the command, state reports area Town and the Town music request and start appear in audio_log
- [ ] #3 The command exists only under AZDR_HARNESS, with tests written first and a row in the docs/development.md command catalog
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
