---
id: TASK-026
title: End-to-end playthrough and long-run stability soak
status: To Do
assignee: []
created_date: '2026-10-15 23:15'
labels: []
milestone: m-1
dependencies:
  - TASK-018
documentation:
  - ../docs/walkthrough.md
priority: medium
type: task
ordinal: 29000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
No task has attempted a full playthrough of Azure Dreams on this runtime. All verification to date covers isolated states (boot, title, individual overlay regions, short gameplay windows of minutes). A faithful, playable release needs the critical path -- per ../docs/walkthrough.md -- to be completable: town progression, dungeon floors, familiar fusing/combat, boss encounters, through to the ending, without a crash, a soft-lock, or a state corruption that the earlier per-feature tasks wouldn't catch.

This also covers the late-game AOT overlay regions this backlog has flagged as never runtime-exercised: town.facility-candidate and the Gym/sn-manager-adjacent modules, which TASK-017's survey found azure-dreams-remake also never confirmed live on their project. Use this playthrough to finally exercise them, once the walkthrough's critical path reaches the states that load them.

Separately, run a long-duration soak (hours, not minutes) at a stable game state (e.g. idle in town, or repeated dungeon floor transitions) to catch crashes, memory leaks, and frame-pacing drift that short verification sessions would not surface.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The game is played from a cold New Game through to the ending (or as far as the critical path in ../docs/walkthrough.md goes) without an unrecoverable crash or soft-lock, with checkpoints recorded along the way
- [ ] #2 Each late-game AOT overlay region still marked not-runtime-confirmed in aot/overlays.json (town.facility-candidate equivalent, Gym/sn-manager-adjacent modules) is exercised during this playthrough and overlay_static_entries/overlay_loader_status evidence is recorded for it, upgrading or contradicting its confidence label as warranted
- [ ] #3 A multi-hour soak run at a stable game state completes without a crash, and memory usage and frame timing are sampled over the run and show no unbounded growth or drift
- [ ] #4 Any crash, soft-lock, or stability defect found is filed as its own task with the reproduction steps and state at the time of failure, rather than worked around in this task
<!-- AC:END -->
