---
id: TASK-059
title: Add a harness command to leave the tower and return to town
status: In Progress
assignee:
  - pythoninthegrass
created_date: '2026-12-12 05:13'
updated_date: '2026-12-12 06:32'
labels:
  - harness
dependencies: []
references:
  - docs/development.md
  - Assets/AzureDreams/Harness/TowerCommands.cs
  - Assets/AzureDreams/Scripts/HarnessGame.cs
  - docs/validation/TASK-014.01/README.md
documentation:
  - docs/validation/TASK-059/README.md
priority: low
ordinal: 106600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Found in the TASK-014.01 listening pass (2026-12-12): once a harness session has run `enter_tower`, nothing returns it to the town. `enter_tower` and `enter_interior` are town-only, `new_game` is refused unless the title screen is up, and the `teleport` command only moves within the current area. To hear the Town music again after a tower run, the session had to be closed and reopened (about a minute, plus a fresh `new_game`). Add a harness command (for example `leave_tower`) that returns to the town the way the game does, through the same path as the Wind Crystal or an elevator exit, so the area music, town state and PlayerPrefs behave as in play. It stays behind AZDR_HARNESS, takes the same test-first path as the other commands (FakeHarnessGame, TowerCommandsTests, HarnessGatingTests), and gets a row in the command catalog in docs/development.md.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 A harness command returns a session from the tower to the town, refused with a clear message when the area is not Tower or a turn is resolving
- [x] #2 After the command, `state` reports area Town. `audio_log` shows the Town music request on return and a Town music start either during the return or after exiting Koh’s home through normal gameplay.
- [x] #3 The command exists only under AZDR_HARNESS, with tests written first and a row in the docs/development.md command catalog
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Approved by Lance before tests, implementation, or builds.

1. Write failing EditMode tests first, following FakeHarnessGame, TowerCommandsTests, and HarnessGatingTests. Cover command registration/dispatch, one request with requested=true and pollState pointing to game.area == Town, refusal propagation, the actual controller's guards, and presence/absence of the controller method with/without AZDR_HARNESS. Use EditMode guard tests that do not run the success path or write saves. Run and record the expected red tests before implementing.
2. Add a no-argument leave_tower command via TowerCommands' existing Start helper, IHarnessGame, and a new AZDR_HARNESS-only TowerGameController partial with its .meta. Call ReturnToTown(true) directly for a quick survived return; this preserves normal run finalization, town events, save writes and the home wake-up, while skipping the Wind Crystal animation/fade and consuming no item. No survived option. Use the existing generic tower guard; give specific refusals for return magic already running, quake/elevator ascent, Beldo fast-forward or an active Beldo scene, pending Beldo homecoming (leave the scripted return in charge), and a floor arrival/transition still running. Floor 40 itself is allowed when idle. Keep the MCP use through command("leave_tower"); no Python server changes needed.
3. Document the command and polling behavior in docs/development.md. Area Town can precede completion of the home load and wake-up; callers should wait for home to load and finish the wake-up before attempting onward gameplay. Static finding: EnterTown requests Town, then AdoptInterior requests KohHouseTheme.mp3 for Koh's home, so Town can be superseded before it starts. Measure both after a fresh audio marker; if needed, leave Koh's home normally and confirm a Town request/start outdoors. Proposed AC 2 wording, subject to separate owner permission: “After the command, state reports area Town. audio_log shows the Town music request on return and a Town music start either during the return or after exiting Koh’s home through normal gameplay.” Keep the recorded criteria as written until approved. Do not change game music timing.
4. Run the full EditMode and Python suites and inspect XML counts and compiler warnings. Run a tagged task build:dev in the background, with Unity Hub open and no overlapping Unity run. Verify through the isolated azdr-mcp Chrome session: Town refusal, ordinary return, floor 2, idle floor 40, and re-entry in the same session after the normal home sequence. Capture state/replies and music events against per-return markers; record any transient guard paths that cannot be exercised live. Close the build. Save evidence and a README under docs/validation/TASK-059/; ask Lance for ear/visual confirmation or leave those observations open.
5. Update Backlog notes, check only criteria and Definition of Done items supported by evidence, make atomic conventional commits as pythoninthegrass, and leave the task In Progress until Lance approves Done.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Lance approved proceeding with the recorded implementation plan. AC 2 wording remains unchanged pending the live audio result; task remains In Progress until authorized to mark Done.

Red EditMode run Logs/editmode-task-059-red.xml: all 12 LeaveTower cases failed for the expected missing command or missing controller entry point. Implemented the command after that result. Python: uv run pytest tools/tests passed all 216 tests.

Full EditMode Logs/editmode-task-059.xml: 674 total, 672 passed, zero failed, two expected Inconclusive, and all 12 LeaveTower cases passed. tools/check_test_results.py passed. Implementation and tests committed as 8cd43e62; Web-Dev build task-059 is running.

Web-Dev build task-059 completed with no C# warnings; linker warnings match audio-014b. Isolated headless Chrome verified returns to Koh's home from floors 1, 2, and 40, Town/arrival refusals, and repeat tower entry in one session. Floor 1 confirmed that the home cue can supersede Town before it starts; Town requested and started on normal outdoor exit. Applied the proposed AC 2 wording after reproducing that case, per Lance's go-ahead. Floor 2 logged Town request/start on return; floor 40 logged the Town start but the corresponding request was absent from captured console history. Build closed. Human listening and visual confirmation remain open.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Add the AZDR_HARNESS-only leave_tower command to end a survived run through ReturnToTown(true) and return a state polling hint. Cover command registration, guard refusals, and harness gating with tests written before implementation. Document the command in the catalog.

Web-Dev task-059 confirmed same-session tower returns from floors 1, 2, and 40, Town and tower-arrival refusals, and tower re-entry. Floor 1 logged a Town request on return and the Town start after normal home exit; floor 2 logged both during the return; floor 40 logged a Town start with no corresponding request captured. Evidence: docs/validation/TASK-059/README.md. EditMode: 672 passed, zero failed, two expected inconclusive; Python: 216 passed. No new compiler warnings. Human listening and visual confirmation remain open. Keep the task In Progress pending owner approval to mark Done.
<!-- SECTION:FINAL_SUMMARY:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
