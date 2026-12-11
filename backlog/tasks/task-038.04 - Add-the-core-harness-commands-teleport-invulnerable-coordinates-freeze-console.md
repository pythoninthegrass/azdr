---
id: TASK-038.04
title: >-
  Add the core harness commands: teleport, invulnerable, coordinates, freeze,
  console
status: Done
assignee:
  - claude
created_date: '2026-12-07T22:36:00Z'
updated_date: '2026-12-08T03:10:45Z'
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
- [x] #1 teleport moves the player to a tower grid cell or a town world position and rejects an out-of-bounds or non-walkable target with an error
- [x] #2 invulnerable and vulnerable toggle damage immunity for the player and state reports which is active
- [x] #3 coordinates shows and hides an overlay with floor, cell and world position without changing pause or camera
- [x] #4 freeze and resume pause and unpause gameplay; console runs a registered verb and returns its lines
- [x] #5 state reports position, floor, HP, MP and mode; EditMode tests cover each handler
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Findings: TowerGameController is `public sealed partial` with private state (`_area` Town/Tower, `_floor`, `_health`/KohMaxHealth, `_playerActor.CurrentMp/MaxMp`, `_playerCell`, `_player.transform`), an existing test invulnerability flag `_testInvulnerable` (numpad7, honored in damage paths), the game's own tower warp path (`_playerCell`, `SetActorCell`, view position `CellPosition`, `UpdateCameraFollow(snap: true)`, as in WarpTrapActor), `TownPositionOpen` for town collision, and no pause concept at all.
2. Seam: handlers must not poke private fields from the Harness assembly, so Runtime gets `IHarnessGame` plus a `HarnessGameState` snapshot (file Assets/AzureDreams/Scripts/HarnessGame.cs, whole file under `#if AZDR_HARNESS`) and a new partial `TowerGameController.Harness.cs` (also gated) that implements it through the game's own paths: invulnerable sets `_testInvulnerable`; teleport reuses the warp sequence in the tower and sets the player transform and `_playerCell` in town after `TownPositionOpen`; coordinates is an OnGUI overlay; freeze sets a flag. Two gated one-line hooks in existing files: an early return in `Update` while frozen and the overlay draw call in `OnGUI`. A pure `HarnessTeleportRules` validates tower cells (in bounds 1..size-2, not blocked) so it is unit-testable.
3. Harness assembly: `HarnessGameLocator` (Provider defaults to FindFirstObjectByType<TowerGameController>, replaceable in tests), `CoreCommands` registering teleport, invulnerable, vulnerable, coordinates, freeze, resume, console from DevHarness's static constructor, and `HarnessConsole` (verb registry with `help` and `state`, public Register for later slices). `state` gains a `game` object: area, floor, hp, mp, position, cell, invulnerable, frozen, coordinates (null when no controller).
4. Command shapes: `teleport {cell:[x,y]}` (tower only) or `{position:[x,z]}` (town only), exactly one; `invulnerable`/`vulnerable`/`freeze`/`resume` take no args; `coordinates {on?:bool}` (omitted toggles); `console {line:"verb args"}` returns {lines:[...]}.
5. Tests first in Assets/Tests/Harness (a fake IHarnessGame): argument validation, game rejection becomes ok:false, each flag reflected in state, console help/unknown/registered/throwing verb, teleport rules. Test asmdef gains a reference to AzureDreams.Runtime.
6. Verify: harness tests with the temporary define, default EditMode run for the 13-failure baseline, `task build:dev` export driven through the MCP server: state in the reachable scene, invulnerable/freeze/coordinates round trips, overlay screenshot, town teleport if reachable. Tower teleport needs a run inside the tower, which headless driving cannot start; that part is covered by tests only and stated as such. Never Play mode.
7. Commit with conventional commits, no attribution trailer; add the new MCP wrappers only if trivial (generic `command` already works).
<!-- SECTION:PLAN:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Added the core harness commands behind AZDR_HARNESS: teleport, invulnerable, vulnerable, coordinates, freeze, resume, console, and a game block in state. Handlers go through IHarnessGame, implemented by the gated TowerGameController.Harness.cs partial. Harness EditMode tests: 59 of 59 pass with the define (31 new). The default EditMode run fails exactly the same 13 baseline tests as before, with no new compiler warnings. A live check of the Web-Dev export through the MCP server covered state, invulnerable, freeze, coordinates (with screenshot), console and the error paths. Tower teleport success cannot be reached headless, so it is covered by unit tests only. Evidence is in docs/validation/TASK-038.04.
<!-- SECTION:FINAL_SUMMARY:END -->
