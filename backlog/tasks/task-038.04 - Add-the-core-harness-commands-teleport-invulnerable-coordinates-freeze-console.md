---
id: TASK-038.04
title: >-
  Add the core harness commands: teleport, invulnerable, coordinates, freeze,
  console
status: To Do
assignee: []
created_date: '2026-12-07T22:36:00Z'
labels:
  - tooling
  - harness
  - tower
dependencies:
  - TASK-038.01
references:
  - Assets/AzureDreams/Scripts/TowerGameController.cs
  - Assets/AzureDreams/Scripts/TowerGameController.Movement.cs
  - ~/git/megabonk_mods/src/MegabonkLevels.Mod/player_invulnerability.cs
  - ~/git/megabonk_mods/src/MegabonkLevels.Mod/teleport_target.cs
parent_task_id: TASK-038
priority: high
type: task
ordinal: 53600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The commands named in the request, ported to azdr's town and tower. `teleport` (tower grid cell, and town world position); `invulnerable` and `vulnerable` for the player; `coordinates` toggles an on-screen overlay of floor, grid cell and world position; `freeze` and `resume`; `console` runs a raw command line through a small registry so new verbs do not need new bridge plumbing; `state` is extended with position, floor, HP, MP and mode. Handlers act through the game's own paths (TowerGameController partials), not by poking fields where a game method exists. Tests first.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 teleport moves the player to a tower grid cell or a town world position and rejects an out-of-bounds or non-walkable target with an error
- [ ] #2 invulnerable and vulnerable toggle damage immunity for the player and state reports which is active
- [ ] #3 coordinates shows and hides an overlay with floor, cell and world position without changing pause or camera
- [ ] #4 freeze and resume pause and unpause gameplay; console runs a registered verb and returns its lines
- [ ] #5 state reports position, floor, HP, MP and mode; EditMode tests cover each handler
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
