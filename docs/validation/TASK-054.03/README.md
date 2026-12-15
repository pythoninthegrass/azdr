# TASK-054.03 evidence

Port of the retail `check_diagonal_side_height` rule (decomp `src/dungeon/level/tile.c:357`) into the
runtime movement, monster-strike and player-strike paths. AZDR already transliterated this rule in the
map generator (`RetailTowerFloor` `Generator.DiagonalOk`); the runtime path used a binary wall test
instead. Heights are stored in retail world units and the `0x200` threshold is applied verbatim
(`TowerGroundY = height / 64f`), so no rescaling is needed (AC #1).

## What runs where

The diagonal corner rule is a movement/strike logic rule, not a rendered visual: a blocked diagonal
step and an accepted one are not visually distinguishable. It is verified three ways — a direct
EditMode unit test of the rule function, a PlayMode integration test on a real generated floor, and
a live WebGL run driven through the harness `step`/`attack` commands (added for this task, which
issue a genuine eight-direction tower action instead of the cardinal `key` presses, so a diagonal
step or diagonal front-tile strike can actually be requested and its decision read back).

The PlayMode suite is not run on the owner machine (Play mode writes the owner's `PlayerPrefs`), so
its two behaviour tests are compile-checked here and run in the PlayMode suite / CI; the WebGL run
stands in as the end-to-end behaviour proof.

### EditMode (run locally, `task test`)

- `Assets/Tests/Editor/RetailDiagonalSideHeightTests.cs` — 9 tests, green. Directly exercise the rule
  function via a surface-query seam (no floor geometry load):
  - cardinal move never blocked and never samples;
  - diagonal with empty sides clear and never samples;
  - wall on first side blocks; wall on second side blocks (covers each side tile);
  - raised terrain on either side blocks;
  - low obstacle at exactly `0x200` does not block (strict `>` threshold);
  - negative diagonal checks both cardinal sides;
  - side surface sampled at the side tile centre (`(tile+side)<<6 + 0x20`);
  - sampler minimum equals `height - 0x20` (the retail probe).

Full unfiltered EditMode suite with the change: **703 total, 701 passed, 0 failed, 2 inconclusive**
(the two expected audio-import tests), no new `warning CS`/`error CS`. (`task test` exits 2/8 by design
from those two inconclusive tests.)

- `Assets/Tests/Harness/TowerCommandsTests.cs` — 5 new tests for the `step`/`attack` command layer
  (green; `TowerCommandsTests` filter = 116/0): direction ints reach the game and the reply echoes
  `diagonal/sideBlocked/canStep/moved`; the `dir` alias maps to the right vector; a missing direction
  is refused without touching the game; a game refusal becomes `ok:false`; a blocked diagonal attack
  reports `sideBlocked=true, targetFound=false, consumed=true`.

### PlayMode integration (compile-checked here via `task recompile`; run in the PlayMode suite / CI)

- `Assets/Tests/TowerGeneratedFloorIntegrationTests.GeneratedFloor_DiagonalStepFollowsRetailSideHeightRule`
  (AC #2): on a real managed retail floor (`ConfigureGeneratedTowerFloors(true)` + `EnterTower`), for every
  passable + climbable diagonal, asserts `CanTowerStep` rejects the diagonal whenever the retail rule
  says blocked, and that some open diagonal is still allowed (not over-blocking). Player and monsters
  share `CanTowerStep` (`TowerGameController.Movement.cs:863`), so this covers both.
- `Assets/Tests/TowerActorActionsIntegrationTests.Player_DiagonalAttackPastBlockedCornerFindsNoTargetButConsumesTheTurn`
  (AC #3): a diagonal attack past a blocked corner finds no target (creature HP unchanged) but still
  consumes the turn (`TryTowerAttack` returns true, `_kohAttacking` set); control with the corner open
  strikes the creature. Uses the `_walls` fallback of the same `IsDiagonalSideBlocked` gate to force the
  corner deterministically; the retail surface branch of that gate is the one the EditMode tests cover.

### WebGL live run (isolated headless `azdr-harness` Chrome, no Editor Play mode)

Build `Build/WebGL-dev-t05403-diag` (`task build:dev TAG=t05403-diag`, Web-Dev provenance `success`,
no `warning CS`/`error CS` in `Logs/webgl-dev-t05403-diag.log`). `azdr-mcp` was not connected as an
MCP tool in this session, so the run reused the harness `Session`/`Axi` orchestration directly
(`Logs/t05403_drive.py`, the same serve + headless Chrome the MCP tools drive, throwaway loopback
port, isolated session `azdr-harness`). Recipe: `new_game` → `enter_tower {"generated": true}` (floor
1, `hp 16/16`) → a seeded random eight-direction `step` walk; each `step` reply carries the gate.

- **Rule accepted an open diagonal**: from cell `(31,61)`, `dir=dr` → `sideBlocked=false, canStep=true,
  moved=true` (Koh made the hop).
- **Rule blocked a diagonal**: from cell `(34,53)`, `dir=dr` → `sideBlocked=true, canStep=false,
  moved=false` (Koh stayed put — a cardinal side tile's surface is raised past the `0x200` threshold).
- Entry snapshot (flat spawn): all four diagonals `sideBlocked=false`, `consumed=true` — a diagonal
  strike consumes the turn even with no target behind it.
- Coverage: 46 distinct cells, 62 diagonal probes on floor 1 before both a blocked and an allowed
  diagonal were observed (`both_observed: true`).

Full transcript: `webgl-drive.json`. Tower view at the end: `20261215T161408-t05403-diag-tower.png`.
This proves the shipped build applies the rule end-to-end and the command plumbing is correct; the
precise "both cardinal side tiles walkable yet the diagonal is blocked" case is pinned by the EditMode
and PlayMode tests above (the WebGL walk observes the rule discriminating, without pinning one cell).

## Code

- `RetailTowerFloor.DiagonalSideHeightBlocks(stepX, stepY, tileX, tileY, height)` (+ a public
  surface-delegate overload for testing).
- `TowerGameController.Movement.cs`: `IsDiagonalSideBlocked(from, step)` used by `CanTowerStep`; retail
  branch on managed floors, binary fallback otherwise; `HasTowerPassage` / `CanClimbTowerHeight` / door
  checks retained.
- `TowerGameController.ActorAI.cs`: `CanStrike` uses `IsDiagonalSideBlocked`.
- `TowerGameController.Actions.cs`: `TryTowerAttack` gates only the target find past a blocked diagonal.
- Harness `step`/`attack`: `IHarnessGame.TowerStep`/`TowerAttack` + `HarnessStepResult`/
  `HarnessAttackResult` (`HarnessGame.cs`), implemented in `TowerGameController.Harness.cs`, registered
  in `TowerCommands.cs` (accept `dir` alias or raw `dx`/`dy`).

Upstream's height-difference rule was deliberately not copied.
