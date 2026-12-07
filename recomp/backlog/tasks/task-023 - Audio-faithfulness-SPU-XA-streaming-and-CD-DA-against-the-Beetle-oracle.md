---
id: TASK-023
title: 'Audio faithfulness: SPU, XA streaming and CD-DA against the Beetle oracle'
status: To Do
assignee: []
created_date: '2026-10-15 23:15'
labels: []
milestone: m-1
dependencies:
  - TASK-018
priority: medium
type: task
ordinal: 26000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
No task in this backlog's history has covered audio. All verification so far (m-0's bring-up, TASK-011/012's timing fixes, TASK-016's cycle work) checked CPU/GPU/CD-ROM timing and visuals against the psx-beetle oracle; SPU, XA audio streaming, and CD-DA music have no equivalent check. A faithful, playable release needs music and sound effects in town, in the dungeon, and during FMV to match the oracle in event structure, not just \"something plays\".

Compare SPU register writes, XA sector decode events, and CD-DA playback commands between psx-runtime and psx-beetle at the reachable-state anchors (T-A) and during the intro FMV, using the same devtrace/parity tooling pattern established for CPU/GPU/CD-ROM in TASK-006 and TASK-014 (devtrace_anchor.py, parity_diff.py). Supplement with an actual listening pass, since event-count parity does not catch every audible defect (pitch, pan, volume curve bugs).
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 SPU register write events and XA sector decode events are compared between psx-runtime and psx-beetle at each of T-A's anchors and during the intro FMV, using the existing devtrace/parity comparison pattern (TASK-006, TASK-014)
- [ ] #2 Any unexplained divergence in audio event structure is attributed to a named cause or filed as a new task; expected/known divergences are recorded the same way TASK-006 recorded them
- [ ] #3 A listening pass confirms music and key sound effects are audible and not obviously corrupted (wrong pitch, dropped channels, silence where audio is expected) at each anchor, with findings recorded even if purely subjective
- [ ] #4 Findings are written into a tracked doc (an audio section in ACCURACY_BURNDOWN.md or equivalent) rather than left only in task notes
<!-- AC:END -->
