---
id: TASK-018
title: Reachable game-state anchors for scripted verification
status: To Do
assignee: []
created_date: '2026-10-15 23:13'
updated_date: '2026-10-15 23:13'
labels: []
milestone: m-1
dependencies:
  - TASK-017
documentation:
  - docs/walkthrough.md
  - >-
    backlog/tasks/task-010 -
    Verify-AOT-static-overlay-coverage-reaches-town-dungeon-in-game.md
  - >-
    backlog/tasks/task-017 -
    Survey-azure-dreams-remakes-recapture-navigation-findings-for-adoption-here.md
priority: high
type: task
ordinal: 21000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-010 spent seven sessions hand-steering the hero through town with the debug server's press/set_input commands and position-table probing, and never reached the Monster Tower or a dungeon floor. That blind-walking approach does not scale: every later verification task (overlay coverage, memory-card save/load, audio, interpreter-fallback attribution, cycle accuracy in combat) needs the ability to reliably reach a named game state from a cold boot, not a fresh multi-hour navigation effort each time.

Build a committed, scripted tool that drives the native debug server from boot to a fixed set of named savestate anchors, using the walkthrough's critical-path beats (docs/walkthrough.md) instead of undirected exploration. Known findings to build on, all from TASK-010's and TASK-017's notes: the title-screen input recipe (DOWN then CROSS = New Game; START opens a card-manager trap; CROSS confirms, CIRCLE cancels; press masks are active-low, frames>=6); the hero position field at 0x80083218 (s16 X/Z, relocates at scene transitions); a house/street doorway stall that TASK-017 showed is a scene-transition boundary condition, not an input-plumbing bug (ruled out clear_input as a fix) and needs a real resolution here (e.g. a room/map-ID read or wtrace on scene-transition writes, instead of blind retries); and TASK-017's recommended settle guard (re-read a small RAM range until two consecutive reads agree before stepping after a savestate load).

Required anchors, each as a debug-server savestate plus the committed script step that reaches it from the previous anchor (or from boot for the first): street (post-intro, outside the house), Monster Tower floor 1 immediately after recruiting Kewne, a mid-tower floor, the first boss encounter, and a Gym-built town (the Gym is a 30000g structure suggested later by Barry the Blacksmith -- needed because town.sn-gym-tasklet-candidate cannot be exercised on a fresh save). Each anchor must be reproducible from a cold boot by re-running the script, not just left as a live-process savestate slot.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A committed PEP 723 script under ./scripts/ drives the native debug server from a cold boot to each of the five named anchors (street, tower floor 1 post-Kewne, a mid-tower floor, the first boss, Gym-built town), saving a debug-server savestate at each and verified by a Rule-5 screenshot at each anchor
- [ ] #2 The script follows this repo's PEP 723 script convention: uv run --script shebang, a requires-python and bounded-dependency script block with an exclude-newer cutoff, python-decouple for config (ports, BIOS/disc paths), sh for subprocesses, and a Usage/Args/Note docstring with match-based subcommand dispatch, matching ~/git/hello_pep_723/hello's shape
- [ ] #3 The script talks to the debug server through a small TCP client owned in ./scripts/, not through psxrecomp/tools/debug_client.py
- [ ] #4 The house/street doorway stall (TASK-017 session 7) is root-caused and resolved (not merely avoided) using a structural signal such as a room/map-ID variable or wtrace on scene-transition writes, and the fix is documented
- [ ] #5 Each anchor's savestate load is followed by the settle-guard pattern (re-read a small RAM range until two consecutive reads agree) before any further input is sent, and this is documented as the reusable pattern for anchor consumers
- [ ] #6 Running the script twice from a cold boot reaches the same five anchors both times (determinism check), or any non-determinism found is documented with its cause
<!-- AC:END -->
