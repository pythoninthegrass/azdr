---
id: TASK-019
title: Attribute interpreter fallback during normal play
status: To Do
assignee: []
created_date: '2026-10-15 23:13'
labels: []
milestone: m-1
dependencies:
  - TASK-018
documentation:
  - >-
    backlog/tasks/task-010 -
    Verify-AOT-static-overlay-coverage-reaches-town-dungeon-in-game.md
  - >-
    backlog/tasks/task-007 -
    Investigate-OVMOVIE.BIN-head-layout-for-AOT-sharding.md
priority: high
type: task
ordinal: 22000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-010's session notes recorded a finding that was never investigated: during ordinary town play (frame 272599), overall dispatch_interp_fallback (218.5M) dwarfs static_hits (61.7M), and static_address_misses is 545M -- all outside the four named AOT image ranges that TASK-010 checks one at a time. For a static recompilation, how much of ordinary play still falls back to the interpreter, and why, is a more fundamental faithfulness/performance question than confirming four specific regions have hits.

A second known gap feeding this: TASK-007 found that OVMOVIE.BIN's head (0x80176800, 0x0-0x19AC, PsyQ libpress MDEC code) runs 425M interpreted instructions during the intro FMV and was never added to the AOT static profile (aot/overlays.json has no OVMOVIE entry; task-005's description named OVMOVIE but task-005 split it out, and no task since has picked it up for AOT coverage).

Using the anchors from the reachable-state-anchors task (T-A), break down the interpreter-fallback and address-miss counters by PC range at each anchor phase (street, tower floor 1, mid-tower, boss, Gym-built town, and the intro FMV). For each distinct PC range with meaningful fallback volume, classify it as: (a) already covered by an existing aot/overlays.json image but not hitting static dispatch for a reason worth finding, (b) a missing overlay image that should be added to the AOT profile, or (c) genuinely self-modifying or data-driven code that cannot be statically covered. Feed confirmed gaps back into aot/overlays.json, including the OVMOVIE head.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 At each of T-A's anchor phases, dispatch_interp_fallback and static_address_misses are broken down by PC range using the native debug server's existing counters (overlay_loader_status, dirty_ram_stats per_pc, overlay_static_entries), and the top contiguous ranges accounting for the bulk of fallback volume are identified
- [ ] #2 Each identified range is classified as (a) existing-image-but-not-hitting, (b) missing-overlay-candidate, or (c) self-modifying/data-driven, with the evidence for the classification stated
- [ ] #3 The OVMOVIE head (0x80176800, TASK-007's 0x0-0x19AC code region) is added to aot/overlays.json as a new image and the static pipeline (aot_overlay_pipeline.py) runs clean with it included
- [ ] #4 Every other confirmed missing-overlay-candidate from this task is either added to aot/overlays.json with a passing static pipeline run, or recorded as deferred with a named blocker if adding it is not safe within this task's scope
- [ ] #5 A committed PEP 723 script under ./scripts/ (not a scratchpad script) performs the per-anchor counter breakdown and can be re-run against a future build to re-check fallback volume
- [ ] #6 FAITHFUL_TIMING_PLAN.md or an equivalent tracked doc is updated with the overall interpreted-vs-static share found at each anchor, so this is measurable progress over time rather than a one-off report
<!-- AC:END -->
