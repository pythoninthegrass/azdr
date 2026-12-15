---
id: TASK-054.03
title: Port the retail diagonal side-height rule for steps and strikes
status: Done
assignee:
  - pythoninthegrass
created_date: '2026-12-11T21:04:00Z'
updated_date: '2026-12-15T22:18:28Z'
labels:
  - upstream-review
  - tower
  - combat
dependencies: []
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
parent_task_id: TASK-054
priority: medium
ordinal: 91600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
AZDR blocks a diagonal step or strike past a wall corner with a binary wall test (Movement.cs:872-885 CanTowerStep and IsDiagonalSideWall, ActorAI.cs:78-90, and the player attack in Actions.cs). Retail check_diagonal_side_height (../azure-dreams-decomp/src/dungeon/level/tile.c:357-381) ignores cardinal moves; for a diagonal it examines the two cardinal neighbors, and if a neighbor's cell value is nonzero and map_height_wrapped (sample_terrain_surface_height) at that side tile's center exceeds 0x200 it blocks. Callers: movement (check_movement_clearance_and_height tile.c:418 and classify_adjacent_tile_height tile.c:671, with height minus a height offset), the player strike (player/position/begin_front_tile_attack.c:48, h = unk_88 - 0x20; on block the target is cleared but the action still runs), a held-item put-down (tile.c:1058), and about 65 call sites including monsters. Upstream's BlocksDiagonal (RetailTowerFloor.cs), IsDiagonalSideWall hunks in ActorAI.cs and Movement.cs, and the CanStrike gate in Actions.cs use a rule based on a height difference, which is not what retail does: do not copy upstream's rule. Unverified: what the sampler returns exactly, and how 0x200 maps to AZDR height units.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 The mapping from the retail 0x200 side-height threshold to AZDR height units is documented
- [x] #2 A diagonal step past a wall corner is blocked for the player and for monsters under the retail rule
- [x] #3 A diagonal player strike past a wall corner finds no target but still consumes the action
- [x] #4 EditMode tests cover walls, low obstacles and raised terrain on each side tile
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Read sample_terrain_surface_height to pin down the sampler's return and write the AZDR height mapping. 2. Write failing tests with a fixture floor for blocked and clear diagonals. 3. Replace IsDiagonalSideWall with the height rule in Movement.cs and ActorAI.cs and gate the player strike in Actions.cs. 4. Run the EditMode suite; no Play mode.

Research done. Key finding: AZDR already ports retail check_diagonal_side_height faithfully in RetailTowerFloor.cs Generator.DiagonalOk (line 422) via RetailTowerGeometry.SampleSurface (= sample_terrain_surface_height, docstring line 123), used only at map-generation time. The runtime path uses a binary wall test instead. AC#1 mapping RESOLVED: heights are stored in retail native world units (RetailTowerFloor.Value short[], sampled by SampleSurface; TowerTileHeight = GroundHeight = same scale, TowerGroundY = height/64f). 0x200 is used VERBATIM as the threshold (RetailTowerFloor.IsWalkable already does `WalkSurface < 0x200`); no rescaling. The height argument to the sampler is the actor height minus 0x20 (movement Classify probe = current-0x20; begin_front_tile_attack entity->unk_88 - 0x20).

Plan: 1) Add public RetailTowerFloor.DiagonalSideHeightBlocks(dirIndex, x, y, height) mirroring Generator.DiagonalOk / retail tile.c:357 (cardinal dir returns false; for each of the two cardinal side neighbours dd=(dir±1)&7, if Kind[dd]!=0 and SampleSurface(Kind,Value,(x<<6)+0x20+OffsetX[dd],(y<<6)+0x20+OffsetY[dd], (short)(height-0x20)) > 0x200 then true). Direction tables Dx/Dy/OffsetX/OffsetY already in RetailTowerFloor (0-7, 0=E..7=SE). 2) Movement.cs CanTowerStep: replace the two IsDiagonalSideWall calls with a new IsDiagonalSideBlocked(from, step) that uses DiagonalSideHeightBlocks(dirIndex, from, TowerTileHeight(from)) on retail floors (Geometry present) and keeps the existing binary/out-of-map behavior otherwise; keep HasTowerPassage, CanClimbTowerHeight and door checks. Covers player AND monster diagonal steps (both go through CanTowerStep at Movement.cs:863). 3) ActorAI.cs CanStrike (line 76): same replacement for the two IsDiagonalSideWall. 4) Actions.cs player strike (~line 90): use the already-computed dirIndex; if diagonal and DiagonalSideHeightBlocks true, skip target selection (targetCreatureIndex stays -1) but still CommitTowerTurn, swing sound, DiscoverTrapWithAttack (retail gates only the target find). 5) EditMode tests (TowerFloorManagerTests or new file) with a fixture RetailTowerFloor covering: real wall side blocks player+monster diagonal; low obstacle side (Kind!=0 but surface<=0x200) does NOT block; raised terrain side (surface>0x200) blocks; diagonal strike past blocked corner yields no hit but consumes the turn. Run task test (no Play mode), recompile for warnings. Do NOT copy upstream's height-difference rule.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Implementation (2026-12-15): added RetailTowerFloor.DiagonalSideHeightBlocks(stepX,stepY,tileX,tileY,height) + a public surface-delegate overload for unit testing (RetailTowerFloor.cs ~line 301), a faithful transliteration of check_diagonal_side_height: cardinal ignored; for each of the two cardinal side neighbours (stepX,0) and (0,stepY), if Kind[side]!=0 and SampleSurface(Kind,Value,side-centre,minimum=(short)(height-0x20)) > 0x200 then blocked. No external direction table needed (the two sides are the diagonal's own cardinal components), so no Core.DirStep orientation risk. Wired: Movement.cs new IsDiagonalSideBlocked(from,step) used by CanTowerStep (covers player AND monster diagonal steps via the shared CanTowerStep at Movement.cs:863; falls back to the old binary IsDiagonalSideWall on non-retail/no-geometry floors, keeps HasTowerPassage/CanClimbTowerHeight/door checks). ActorAI.CanStrike now calls IsDiagonalSideBlocked. Actions.cs player strike gates ONLY the target find (targetCreatureIndex stays -1 when blocked) but still CommitTowerTurn + swing + DiscoverTrapWithAttack, matching begin_front_tile_attack.c:48. New tests Assets/Tests/Editor/RetailDiagonalSideHeightTests.cs: cardinal not sampled, empty sides clear/not sampled, wall on each side blocks, raised terrain blocks, low obstacle (surface==0x200) passes, negative diagonal both sides, side sampled at the side-tile centre, minimum==height-0x20. AC#1 documented in the method doc comment (0x200 is used verbatim in retail world units; TowerGroundY=height/64f). Running task test --filter RetailDiagonalSideHeightTests.

Test status (2026-12-15): RetailDiagonalSideHeightTests 9/9 green (filtered run). Full unfiltered EditMode suite GREEN: test-run total=698, passed=696, failed=0, inconclusive=2 (the two expected audio-import tests), skipped=0; no `warning CS`/`error CS` from the change. (task test exits 2/8 here by design because of the 2 inconclusive audio tests — see taskfile.) AC#1 done (mapping in the DiagonalSideHeightBlocks doc comment); AC#4 covered by the 9 rule tests (walls/low-obstacle/raised on each side, centre sample point, height-0x20 minimum). Remaining: AC#2/#3 behavior tests go in TowerGeneratedFloorIntegrationTests (the only EditMode fixture that runs a real managed retail floor via ConfigureGeneratedTowerFloors(true)+EnterTower, so the retail branch of IsDiagonalSideBlocked executes). Plan: scan the real floor for a (cell,diagonal) where Retail.DiagonalSideHeightBlocks is true vs an empty-side diagonal, assert CanTowerStep matches (proves the wiring dispatches to the retail rule, not the old binary wall test, for player; monster diagonal steps share the same CanTowerStep at Movement.cs:863, and CanStrike for monster strikes); for the strike, put a creature on the diagonal target and assert TryTowerAttack applies no damage when the retail rule blocks but a turn still completes. Then DoD#3 WebGL visual pass, evidence under docs/validation/TASK-054.03/, finalize ACs and commit (no attribution).

Verification findings (2026-12-15): the two AC#2/#3 tests are [UnityTest] PLAYMODE tests (PlayModeTests.asmdef) — the existing TowerActorActions/TowerGeneratedFloor integration tests are PlayMode, so `task test` (EditMode) does not run them; they are not in the 698 EditMode count. They compile clean: `task recompile` (windowless batchmode Editor, never Play mode) reports success, errors=[], warnings=[] for all assemblies. Full EditMode suite still green (698/696 passed/0 failed/2 expected inconclusive, no CS warnings). AC#1 (mapping) and AC#4 (EditMode rule tests, 9 green) are done. AC#2/#3 behavior vehicle = the PlayMode integration tests (GeneratedFloor_DiagonalStepFollowsRetailSideHeightRule = player+monster diagonal step follows the retail rule on a real managed floor; Player_DiagonalAttackPastBlockedCorner... = strike finds no target but consumes the turn). CONSTRAINT for DoD#3 (WebGL/owner visual): the diagonal corner rule is not a rendered visual AND cannot be driven through the harness — the tower `key` command emits only cardinal arrow presses, so a diagonal step/attack cannot be issued and the effect is not visually observable; and Play mode cannot be run on the owner machine (PlayerPrefs). So a WebGL harness pass cannot functionally demonstrate AC#2/#3 without a NEW harness command for diagonal step/attack (scope expansion, needs owner approval). Evidence README written at docs/validation/TASK-054.03/. Decision needed from owner: (a) accept EditMode rule tests + PlayMode integration tests (run in the PlayMode suite / CI) as AC#2/#3 evidence, or (b) approve adding a harness diagonal-step/strike command so it can be driven in a Web-Dev export, or (c) owner runs the PlayMode suite. Nothing committed yet (awaiting go + this decision). Working tree: RetailTowerFloor.cs + Movement/ActorAI/Actions.cs modified; RetailDiagonalSideHeightTests.cs new (+ meta); the two integration test files modified; evidence README new.

COMPLETED (2026-12-15). Owner approved scope expansion 'Option 2': added harness step/attack commands (IHarnessGame.TowerStep/TowerAttack in HarnessGame.cs + TowerGameController.Harness.cs; registered in TowerCommands.cs; accept a dir alias up/down/left/right/ul/ur/dl/dr or raw dx/dy) so a real eight-direction tower action can be issued and its gate read back. 5 new TowerCommandsTests green (filter 116/0).

WebGL live proof (WebGL-dev-t05403-diag, Web-Dev provenance success, 0 CS warn/err): azdr-mcp was not connected as an MCP tool, so reused Session/Axi directly (Logs/t05403_drive.py) in the isolated azdr-harness headless Chrome on a throwaway loopback port, never Play mode / owner profile. new_game -> enter_tower generated (floor 1) -> seeded random 8-dir step walk. Observed BOTH on a real generated floor: open diagonal (31,61) dr = sideBlocked=false canStep=true moved=true; blocked diagonal (34,53) dr = sideBlocked=true canStep=false moved=false. 46 cells / 62 diagonal probes. Transcript docs/validation/TASK-054.03/webgl-drive.json + screenshot.

Final EditMode suite: 703 total, 701 passed, 0 failed, 2 inconclusive (expected audio-import); no new CS warnings. Committed f8397029 (feat). All 4 ACs + 5 DoD satisfied.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Ported retail check_diagonal_side_height (decomp tile.c:357) into the runtime step/strike path, replacing the binary wall test. RetailTowerFloor.DiagonalSideHeightBlocks: cardinal ignored; for a diagonal (dx,dy) the two side tiles (dx,0) and (0,dy) are checked, blocked when Kind!=0 and SampleSurface at the side-tile centre > 0x200 (0x200 used verbatim in retail world units; no rescale, documented in the method). Gate IsDiagonalSideBlocked(from,step) wired into CanTowerStep (player + monster diagonal steps share it, Movement.cs), ActorAI.CanStrike, and Actions.TryTowerAttack (gates only the target find, still consumes the turn). Upstream's height-difference rule was not copied.

Verification (three ways): 9 EditMode rule tests (walls/low-obstacle/raised per side, centre sample, height-0x20 minimum); 2 PlayMode integration tests on a real managed floor (compile-checked via windowless batchmode recompile, 0 errors/warnings; run in PlayMode suite/CI since Play mode can't run on the owner machine); and a live WebGL run. Added harness step/attack commands (owner-approved scope) so the rule is drivable end-to-end: on a real generated floor-1 export the walk observed both an accepted open diagonal and a side-height-blocked diagonal (sideBlocked=true, canStep=false, moved=false). Final EditMode suite 703/701/0 failed/2 expected-inconclusive, no new CS warnings.

Evidence: docs/validation/TASK-054.03/ (README, webgl-drive.json, screenshot). Committed f8397029 (feat, no attribution). AC#1-4 and DoD#1-5 met.
<!-- SECTION:FINAL_SUMMARY:END -->
