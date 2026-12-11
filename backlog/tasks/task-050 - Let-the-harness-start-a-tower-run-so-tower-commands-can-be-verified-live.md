---
id: TASK-050
title: Let the harness start a tower run so tower commands can be verified live
status: Done
assignee: []
created_date: '2026-12-10T06:54:17Z'
updated_date: '2026-12-10T07:36:52Z'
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
- [x] #1 A harness command or documented driver step takes a headless Web-Dev build from town into a tower run without Editor Play mode
- [x] #2 Starting the run never writes the owner's PlayerPrefs saves
- [x] #3 At least the teleport, set floor, spawn and kill commands are exercised against the live export with evidence saved under docs/validation
- [x] #4 docs/development.md no longer says the harness cannot start a tower run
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
Findings (2026-12-10, read from code, not trusted from the task text):
1. The harness already starts a tower run. `enter_tower {generated?}` was added in TASK-040.02 (commit bd545d4c): TowerCommands.cs registers it, IHarnessGame.EnterTowerRun / TowerGameController.Harness.cs implement it through the private EnterTower() (guards: Town area, title closed, prologue off, no entry in progress), and it returns `{requested, pollState}` finished by polling `state` for area Tower. `new_game` -> `enter_tower` has been used live in TASK-040.02, TASK-043 and TASK-044. EditMode tests exist (TowerCommandsTests.cs lines ~321-337).
2. docs/development.md still says (line ~3839) "The harness cannot start a tower run ... refuse ... while the area is Town", which contradicts its own catalog row for `enter_tower`. That sentence is stale and is AC4.
3. AC2 (owner PlayerPrefs): EnterTower() calls TownSaveVariables.Save() (WreathFruitAvailable and WeedyFruitGivenKey) and new_game calls SaveSystem.Clear() and TownSaveVariables.Clear(). Those write PlayerPrefs, but in a WebGL export they land in the isolated headless Chrome profile's storage, not the owner's Editor PlayerPrefs. To be confirmed from session.py/axi.py (isolated axi session, port 9335, no USER_DATA_DIR/AUTO_CONNECT) and with a before/after check of the owner's defaults domain.
4. What is genuinely missing: the teleport (cell), floor, spawn and kill commands have no live-export evidence of their own (TASK-040.02/043/044 used teleport and spawn incidentally). hp, mp, give, take, seed are also unexercised live.

Mechanism comparison:
(a) New start_run command: not needed, enter_tower is it. Calls the game's own EnterTower via IHarnessGame, async, polled. Writes TownSaveVariables to the session's PlayerPrefs. Keeps the Town refusal on tower commands intact. No C# change.
(b) Drive the town UI with trusted CDP input to the tower gate: no C# change but long, fragile and slower than (a), and it passes the Kewne gate meeting dialogue. Same PlayerPrefs writes. Not recommended.
(c) Extend new_game/town_progress: would mix two async steps and widen two commands. Not recommended.
Recommendation: keep (a) as is, no new code.

Steps:
1. Confirm owner agrees the task reduces to live verification plus a docs fix (scope change from the task text: no C# change, no TDD cycle because no new behavior).
2. Build a Web-Dev export in the background: `task build:dev TAG=050`; check Logs/webgl-dev-050.log for `warning CS` lines.
3. Record owner's PlayerPrefs state before the session (defaults domain checksum for the Editor's company/product key), open_build in the isolated headless session, run new_game, enter_tower, then exercise teleport (cell), floor, hp, mp, give, take, spawn, kill, seed with state polls between steps; save command transcripts and screenshots under docs/validation/TASK-050/. Also run one negative check: a tower command from Town returns the Town refusal.
4. close_build, confirm session teardown, re-check the owner's PlayerPrefs are unchanged.
5. Fix the stale sentence in docs/development.md and state where PlayerPrefs live for open_build. Lint changed lines with markdownlint -c .markdownlint.jsonc (no -f).
6. Because no C# changes, skip the release build and `task build` check; run `task test` once only if anything under Assets changes. Finish per the finalization guide, commit with a conventional commit and no attribution trailer.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-10: Owner approved the reduced scope (no C# change; enter_tower from TASK-040.02 is the mechanism). Built `task build:dev TAG=050` (TAG goes after the task name per taskfile.dev; dry run resolved to Build/WebGL-dev-050). 0 warning CS. Live run and PlayerPrefs check recorded in docs/validation/TASK-050/live-run.md. The first owner-plist baseline overlapped the CLI build and the plist changed during it; it is documented and not used as evidence. The clean before/after session check is byte-identical.

Not observed live: effect of seed (applies to the next floor built), bag contents after give/take (only command replies checked), enemy count after kill beyond its reply. DoD #1 (EditMode run at the 13-item baseline) was not run because no file under Assets changed; the export built with 0 warning CS.

2026-12-10: task test run after the live pass: 544 tests, 13 failures, identical by name to docs/validation/TASK-040.02/editmode-full-final.xml; 0 warning CS in the run log. Saved as docs/validation/TASK-050/editmode-full.xml. This supersedes the earlier note that DoD #1 was not run.

2026-12-10 addendum (docs/validation/TASK-050/live-run.md): seed and kill re-checked live. Same seed (173) twice gave the same arrival cell [4,10] and room; seed 999 gave [7,12] and a different room; unseeded floor 12 arrived at [40,37]. A second kill all was refused with no enemies on this floor. Still not observed: bag contents after give and take. The owner plist flipped state at the CLI build (01:13:13) and at the task test run (01:23:03), both Unity batch runs and both before the browser sessions it was checked against; the sessions themselves did not change it (inference from timing).
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
The harness could already start a tower run: `enter_tower` (TASK-040.02) calls the game's own EnterTower through IHarnessGame and finishes by polling `state`, so no C# changed. This task closed the gap the task text assumed: it ran the tower commands against a live CLI-built Web-Dev export (`task build:dev TAG=050`, isolated headless session, no Editor Play mode) and removed the stale "cannot start a tower run" sentence from docs/development.md, which now also says where PlayerPrefs live.

Verified live: a tower command from town is refused; `new_game` then `enter_tower` reaches floor 1; `teleport` (cell 6,6), `floor` (1 to 12), `spawn` (Kewne L5, screenshot), `kill all` (9 killed), `hp`, `mp`, `give`, `take` and `seed` returned the expected values, and `state` agreed for teleport, floor, hp and mp. The owner PlayerPrefs plist was byte-identical before and after a clean `new_game` plus `enter_tower` session; those commands do write PlayerPrefs, but into the isolated Chrome profile's page storage. `task test`: 544 tests, the same 13 failures as the baseline, 0 warning CS.

Not verified: the effect of `seed` (applies to the next floor built), bag contents after `give` and `take`, and the enemy count after `kill` beyond its reply and a screenshot. A first owner-plist baseline overlapped the Unity build and the plist changed during it; the build is the likely cause but unproven, so it is not used as evidence (details in docs/validation/TASK-050/live-run.md). Evidence is under docs/validation/TASK-050/.

Addendum: a follow-up live session confirmed `seed` (same seed 173 twice gave the same arrival cell [4,10] and room; seed 999 gave [7,12] and a different room) and `kill` (a second `kill all` was refused with no enemies on this floor). Remaining unverified: bag contents after `give` and `take`, which `state` cannot report. The owner plist also changed at the CLI build and at the `task test` run, both Unity batch runs and both outside the browser sessions; that cause is inferred from timing.
<!-- SECTION:FINAL_SUMMARY:END -->
