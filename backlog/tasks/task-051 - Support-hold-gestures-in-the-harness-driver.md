---
id: TASK-051
title: Support hold gestures in the harness driver
status: Done
assignee: []
created_date: '2026-12-10T06:54:20Z'
updated_date: '2026-12-10T08:31:32Z'
labels:
  - tooling
  - harness
dependencies: []
references:
  - docs/development.md
  - >-
    backlog/tasks/task-040.06 -
    Add-hold-Cancel-fast-forward-through-the-floor-40-Beldo-scenes.md
priority: low
type: feature
ordinal: 83600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The harness drives the page only through trusted CDP events, so a hold gesture cannot be expressed. The prologue's hold-Q skip is the known case, and TASK-040.06 (hold-Cancel fast-forward through the floor-40 Beldo scenes) adds another. Today docs/development.md tells the agent to ask the owner. Work out whether a hold can be sent as a keydown, a wait and a keyup through the existing driving tool, or whether a harness command should set the held-input state through the game's own input path. Keep the rule that no OS-level input and no synthetic KeyboardEvent on the canvas is used unless the owner approves it.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 A hold of a chosen duration can be sent through the MCP server to a Web-Dev build
- [x] #2 The prologue hold-Q skip is exercised against a live export with evidence saved under docs/validation
- [x] #3 docs/development.md describes the supported hold mechanism and drops the ask-the-owner instruction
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
Research (2026-12-10, repo a86d2204). The task premise is stale, as with TASK-050.
- The `key` harness command (TowerCommands.cs Key, HarnessKeys.cs HarnessKeyDriver) already holds one key on the Input System keyboard (QueueStateEvent) for 1..600 frames, then queues an empty KeyboardState. It reaches the game through Keyboard.current, the same path as a real key; the game's hold-Cancel code reads _cancel.IsPressed(). A second key is refused while one is held. The reply is immediate (key, frames) and the release happens later in a per-frame Runner; the hold is page-local state, so a closed page drops it and there is nothing to release on teardown.
- The hold-Q skip has run live: TASK-040.03 (2026-12-08) held Q for 200 frames to skip the prologue and credits, screenshots in docs/validation/TASK-040.03. It was not recorded as TASK-051 evidence.
- docs/development.md lines ~3772 and ~3870 describe `key` correctly; line ~3826 still says a hold cannot be expressed and to ask the owner. The task description says the same.
- The prologue skip needs the title screen, the New Game selection and the prologue phases (HandlePrologueInput: Cancel held, accumulates Time.unscaledDeltaTime to KewneSkipHoldSeconds = 2 s, requires Application.isFocused). new_game bypasses the prologue, so the prologue is reached by sending Enter through the driving tool's trusted CDP key presses from the title, as TASK-040.03 did.
- Frames vs wall time: the game measures the hold in unscaled seconds, `key` counts frames, so a headless run below about 100 fps needs more frames than 120 for 2 s. A millisecond duration would be exact for AC1; frames suffice if a margin such as 200 is used.
- Storage: key events write nothing. The prologue path writes TownSaveVariables (hero name, wreath flag) and PersistTownProgress into the page's PlayerPrefs, which in the isolated headless Chrome profile lives in that profile's IndexedDB, not the owner's plist.

Proposed plan (pending owner decision on mechanism):
1. Owner decides whether `key` (Input System state inside the page, not a DOM event) is within the trusted-CDP rule.
2. If yes and frames suffice: no code. Build a Web-Dev export, open it headless, drive title -> New Game -> prologue, send `key` Q with frames 200 through command(), screenshot before and after, save under docs/validation/TASK-051/, with the measured frame rate. Compare the owner plist around the browser session only.
3. Fix docs/development.md ~3826 (and the stale 3772 wording) to name `key` as the supported hold and state that the hold is frame-counted, so choose frames for the wall time wanted.
4. If the owner wants a millisecond argument: TDD in HarnessKeysTests/TowerCommandsTests with FakeHarnessGame, `ms` accumulated from Time.unscaledDeltaTime in Tick, then release-profile build and scan, `task test`.
5. Finalize per the task-finalization guide.

Owner decision 2026-12-10: add an `ms` argument to `key`. Design: `key` takes `frames` (1..600) or `ms` (1..30000), not both; HarnessKeyDriver.Tick takes the unscaled delta seconds and releases when the ms budget runs out; the Runner passes Time.unscaledDeltaTime, matching how the game measures its hold-Cancel skip. TDD in Assets/Tests/Harness/HarnessKeysTests.cs first. Then Web-Dev build (task build:dev), live prologue hold-Q with ms 2500 through the MCP server, evidence under docs/validation/TASK-051/, docs fix, release build scan, task test.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-10: Task premise was stale: `key` already held a key for frames and TASK-040.03 had already run hold-Q live. Owner chose to add `ms`. Red step was a compile error (Tick had no delta argument); green was HarnessKeysTests 20 of 20. Live run on Build/WebGL-dev-051 (headless, isolated session): 1000 ms Q hold does not skip; three 2500 ms Q holds skip the prologue stage by stage to town; a 600 ms Down hold moves Koh z 57.04 to 60.96. Evidence in docs/validation/TASK-051/ (live-run.md, 7 screenshots, release-static-scan.txt, editmode-full-final.xml). Owner plist sha1 unchanged around the browser session. Release build WebGL-20261210-021529: no warning CS lines, zero harness markers (positive control on the dev build). Full task test: 549 tests, 13 failures identical to the TASK-040.02 baseline set. Active build profile at finish: Web-Dev (task test activates it). Not verified: a hold shorter than the frame time, and `ms` against a lower-frame-rate headless run.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Added an `ms` argument (1 to 30000) to the harness `key` command so a hold of a chosen duration can be sent through the MCP server `command("key", {"key": "Q", "ms": 2500})`. The duration counts Time.unscaledDeltaTime, the clock the game's 2 s hold-to-skip uses, so it does not depend on the headless frame rate; `frames` still works and giving both is refused. The hold stays inside the page through the Input System keyboard (no OS input, no DOM event), is page-local so closing the page drops it, and writes no storage itself. docs/development.md now names `key` with `ms` as the supported hold and no longer says to ask the owner. Verified: 5 new EditMode tests (written first), live headless run on a CLI-built Web-Dev export (1000 ms hold does not skip, three 2500 ms holds finish the prologue, a 600 ms Down hold moves Koh), release export has no harness markers and no warning CS, full test run is 549 tests with exactly the 13 baseline failures. Evidence under docs/validation/TASK-051/. Not exercised: slower headless frame rates, and the Beldo hold-Cancel scenes (TASK-040.06).
<!-- SECTION:FINAL_SUMMARY:END -->
