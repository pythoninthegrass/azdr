---
id: TASK-038.05
title: >-
  Add the tower harness tools: set floor, HP and MP, give item, spawn and kill
  monsters, set seed
status: Done
assignee:
  - claude
created_date: '2026-12-07T22:36:00Z'
updated_date: '2026-12-08T03:23:01Z'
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
- [x] #1 floor changes to a valid floor through the game's own floor-change path and reports the new floor
- [x] #2 hp and mp set current values within limits and report before and after
- [x] #3 give and take change inventory by item name; an unknown item or an out-of-range amount is rejected and nothing changes
- [x] #4 spawn adds a named species near a cell and kill removes the nearest or all enemies through the normal damage path
- [x] #5 seed sets the floor-generation seed and the same seed reproduces the same floor layout
- [x] #6 EditMode tests cover each command including the rejection paths
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Findings: floor change is `_towerRun.JumpToFloor(n)`, `_floor = _towerRun.Floor`, `BuildTowerFloor()`, `_towerRun.CompleteFloorTransition()` (same as CompleteTrapDescent and CompleteElevatorAscent). Floor layout draws from `_towerRun.Rng.Next()` (Floor.cs:86), so `seed` sets `_towerRun.Rng.Seed` (settable, as Checkpoints.cs:254 does) and takes effect on the next floor build. Spawn is `SpawnManagedCreature(cell, species, levelOverride, allowSpawnSleep:false)` with `TryFindDebugMonsterCell` for a nearby free cell; species names come from `GetEggCatalog().species`. Kill mirrors TryTowerAttack: `CommitTowerTurn` (a wait turn) then `QueueCreatureDamage(_playerActor, index, health)` so ResolveTowerTurnEffects fires the normal defeat handling. Items are dungeon items (`kind`,`id`) added to `_runInventory` via AddDungeonItem with the 20-slot cap; names come from `InventoryText` entries.
2. Seam: extend `IHarnessGame` (gated) with SetFloor, SetHp, SetMp, GiveItem, TakeItem, SpawnMonster, KillEnemies, SetSeed, each returning null or a readable refusal (plus result data via out values where needed), implemented in TowerGameController.Harness.cs. A pure `HarnessRules` holds range checks and name matching (case-insensitive exact, then unique prefix; ambiguous or unknown refused) so they are unit-testable.
3. Harness assembly: `TowerCommands` registers floor, hp, mp, give, take, spawn, kill, seed from DevHarness; each validates args, refuses unknown names and out-of-range values with a clear error, and changes nothing on refusal. Console verbs for each reuse the same handlers.
4. Command shapes: `floor {n}`, `hp {value}`, `mp {value}`, `give {item, amount?}`, `take {item, amount?}`, `spawn {species, level?, cell?}`, `kill {all?:bool}` (nearest by default), `seed {value}`. Results report before and after.
5. Tests first with a fake IHarnessGame, covering every command and each rejection path, plus HarnessRules.
6. Verify: harness tests with the temporary define, default EditMode run against the 13-failure baseline, `task build:dev` export through the MCP server for what is reachable headless; tower-only effects (floor, spawn, kill, seed reproducibility) need a tower run, so they are covered by tests and stated as such. Never Play mode.
7. Commit with conventional commits and no attribution trailer, per the user's CLAUDE.md.
<!-- SECTION:PLAN:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Added floor, hp, mp, give, take, spawn, kill and seed behind AZDR_HARNESS. Commands validate arguments; the controller (TowerGameController.Harness.cs) refuses unknown or ambiguous names, out-of-range values and anything outside a live tower run, changing nothing on refusal. Floor reuses the trap-descent sequence, kill commits a wait turn and queues lethal hits on the damage ledger, give/take use the debug picker catalogs, seed sets the run RNG that feeds the next floor build. Verification: EditMode run 403 cases with the same 13 baseline failures and all 117 harness tests passing; Web-Dev export built with no compiler warnings; live MCP check confirmed the town refusals and argument validation with state unchanged. Success paths of floor, hp, mp, give, take, spawn, kill and seed need a tower run that headless driving cannot start, so they are covered by unit tests only. AC5 reproducibility is covered by a unit test of the RNG-to-floor chain (Generate_FromReseededRunRng_ReproducesTheFloor), not an end-to-end run. The CLI's active profile already defines AZDR_HARNESS, so the default run includes the harness tests. Evidence is in Validation/TASK-038.05.
<!-- SECTION:FINAL_SUMMARY:END -->
