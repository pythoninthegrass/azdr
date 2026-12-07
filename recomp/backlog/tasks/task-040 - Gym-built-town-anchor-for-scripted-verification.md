---
id: TASK-040
title: Gym-built town anchor for scripted verification
status: To Do
assignee: []
created_date: '2026-10-19 22:42'
labels: []
milestone: m-1
dependencies:
  - TASK-018
documentation:
  - ../docs/walkthrough.md
  - >-
    backlog/tasks/task-018 -
    Reachable-game-state-anchors-for-scripted-verification.md
  - docs/development.md
priority: low
type: task
ordinal: 44000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Split off from TASK-018 (it was that task's fifth anchor). Several later verification efforts need a savestate of a town where the Gym has been built, because the Gym-related overlay candidate (town.sn-gym-tasklet-candidate) cannot be exercised on a fresh save. In the game the Gym is a 30000g structure that Barry the Blacksmith suggests late in the story, so reaching it naturally is the most remote of all the anchors and the least blocking, which is why it is decoupled from the street/tower/boss anchors.

Provide a reproducible, committed way to reach a named debug-server savestate anchor for a Gym-built town, launched from the street anchor that TASK-018 produces, and verified by a screenshot. Forcing the gold amount through the debug server's RAM write is acceptable provided it is documented as staged state. Follow the conventions and tooling TASK-018 established in scripts/anchors.py and scripts/debug_tcp.py (frame-exact input, settle guard after every savestate load, verify the resulting state and not only the location).
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A committed step in the TASK-018 anchor script reaches the Gym-built town from the street anchor and saves a debug-server savestate for it
- [ ] #2 The anchor is verified by a screenshot showing the Gym built in the town, and by reading the game state that records it, not by location alone
- [ ] #3 Required story, party and gold state is documented, including which parts are staged (for example forced gold) versus naturally played, and where Barry's Gym offer is triggered
- [ ] #4 The anchor's savestate load is followed by the settle-guard pattern before any further input is sent
- [ ] #5 Running the step twice from the street anchor reaches the same state both times, or any non-determinism found is documented with its cause
- [ ] #6 docs/development.md records how consumers reach and use this anchor
<!-- AC:END -->
