---
id: TASK-048
title: Make the harness state command report the current interior
status: Done
assignee: []
created_date: '2026-12-09T22:43:58Z'
updated_date: '2026-12-10T03:56:41Z'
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
- [x] #1 state reports the loaded interior id, and null or empty when no interior is loaded.
- [x] #2 EditMode tests cover the new field, FakeHarnessGame is updated, and the enter_interior reply and docs/development.md describe polling state for the interior.
- [x] #3 In a Web-Dev export, state shows Interior_14_monster_shop after enter_interior monster_shop and no interior after leaving it.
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
1. Add `Interior` (string) to HarnessGameState (HarnessGame.cs). Semantics: the id of the interior scene the controller has adopted (`_interior.interiorId`), empty when none. While LoadInterior is in flight `_interior` still holds the old room (or null), so state reports the old value until AdoptInterior runs; callers poll until it equals the requested id. No loading flag and no pending id (scope kept to the task).
2. TDD: add the field and failing tests first (CoreCommandsTests: state reports `game.interior` as the id, and as JSON null when empty), plus FakeHarnessGame `InteriorId` field feeding Snapshot(). Run `task test` to confirm the new tests fail on the assertion, not on compilation. Then fill Snapshot() in TowerGameController.Harness.cs, emit `interior` in CoreCommands.GameState (null when empty), and add `interior=` to the console Summary line in HarnessConsole.cs (with a console test if one exists for it).
3. Change the enter_interior pollState text in TowerCommands.cs to say the room has loaded once state reports game.interior equal to the returned interior; update the enter_interior catalog row note and the "Reaching shop and menu screens" paragraph in docs/development.md (and the state row if it lists fields).
4. Find a way out of an interior for AC3 (exit marker / enter_interior of another room) and record what was used.
5. Run `task test` with the Editor closed, compare failing test names to the 13-item baseline docs/validation/TASK-040.02/editmode-full-final.xml; check compiler warnings from Logs/webgl-dev-<tag>.log.
6. One `task build:dev` WebGL build, then open_build, new_game, state, enter_interior monster_shop, state, leave, state; save replies and a screenshot under docs/validation/TASK-048/.
7. All code stays inside #if AZDR_HARNESS (HarnessBuildProfileTests covers the release profile); no release build unless code lands outside guarded files.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Semantics: game.interior is the adopted interior id (_interior.interiorId), null when none; during a load in flight it keeps the old value (null from the town) until AdoptInterior runs. No loading flag or pending id was added.

Way out used for AC3: key Down for 60 frames from the arrival cell (16,15) walks onto the monster shop exit marker (cell 16,17, radius 1.2), which runs LeaveInterior; state then reported interior null at position (64, 0.55, 46.94).

Test environment: the active build profile had been left as the release Web profile (AZDR_HARNESS undefined), so the first filtered runs executed 0 tests (332 in the suite instead of 472+). Activated Web-Dev with `unity run . -- -activeBuildProfile "Assets/Settings/Build Profiles/Web-Dev.asset"` (local editor state only, no tracked file changed); the later task build:dev uses the same profile.

Red run (filter AzureDreams.Harness.Tests.CoreCommandsTests): 4 new tests failed on assertions (interior null / missing key / console line without interior=), 31 passed. Full run Logs/editmode-048-full.xml (copied to docs/validation/TASK-048/editmode-full.xml): 544 tests, 529 passed, 13 failed; failing names equal the 13 in docs/validation/TASK-040.02/editmode-full-final.xml (compared with a script, no new failures). HarnessBuildProfileTests all pass.

Compiler warnings: Logs/webgl-dev-048.log has no `warning CS` and no `error CS` lines (the CLI test run does not log compile output, so the build log was used).

Release profile: every changed code file begins with #if AZDR_HARNESS and ends with #endif (HarnessGame.cs, TowerGameController.Harness.cs, CoreCommands.cs, HarnessConsole.cs, TowerCommands.cs; the test files are in the harness test assembly). Nothing outside guarded files changed, so no release build was made.

Markdownlint (-c .markdownlint.jsonc) reports nothing on the two changed docs/development.md lines (3848, 3891).
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
The harness state command now reports game.interior: the id of the adopted interior scene (for example Interior_14_monster_shop), or null outside an interior. HarnessGameState gained an Interior string, filled in TowerGameController.Harness.cs from _interior.interiorId; CoreCommands emits it as null when empty and the console state line prints interior=<id|none>. While a load is in flight state keeps the previous value (null from the town) until the room is adopted, and the enter_interior pollState text and docs/development.md (state row and the shop-and-menu section) now say to poll state until game.interior equals the returned interior. Verification: 4 new EditMode tests plus a pollState test (red first, on assertions); full EditMode run has exactly the 13 baseline failures (544 tests, no new failures); the dev build log has no compiler warnings or errors; in Web-Dev export dev-048, state showed interior null after new_game, Interior_14_monster_shop after enter_interior monster_shop, and null after walking Down onto the exit marker (docs/validation/TASK-048/state-replies.json and after-exit-town.png). Risk: the in-flight window reports the old value by design, so callers must compare against the id, not just check for non-null when leaving one room for another.
<!-- SECTION:FINAL_SUMMARY:END -->
