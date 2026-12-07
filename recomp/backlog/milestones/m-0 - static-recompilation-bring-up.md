---
id: m-0
title: "Static Recompilation Bring-Up"
status: Complete
completed: 2026-10-15
---

## Description

Milestone: Static Recompilation Bring-Up

Get the statically recompiled runtime from nothing to a game that boots and runs
under both BIOS backends, with an independent oracle to check it against.

## Completion

Marked complete 2026-10-15 on TASK-006, the closing task.

This milestone had no acceptance criteria of its own; what it delivered is the
set of tasks below. Closed on the Rule 5 standard from psxrecomp/CLAUDE.md --
the pixels appear on screen, verified by debug-server screenshot rather than by
visual guess -- plus an oracle comparison with no unexplained divergence.

- TASK-002 Diagnose the boot-display stall (GP1 display never enabled) -- Done
- TASK-003 Build the psx-beetle (Beetle PSX / mednafen-psx) oracle on macOS -- Done
- TASK-004 Import remake's symbol and overlay knowledge into symbols.toml -- Done
- TASK-005 Build an AOT overlay-sharding profile for MAIN/TOWN/DUNGEON/OVMOVIE -- Done
- TASK-006 Verify and close: boots to title screen under both BIOS backends -- Done

Evidence: build-verify/openbios-title-final.png (OpenBIOS title screen),
build-verify/scph1001-title.png (SCPH1001 retail title screen), and the
guest-cycle-matched boot-window captures in backlog/docs/task-006/.

### Known accuracy defects found while closing, deliberately not blocking

Closing TASK-006 required attributing every divergence against the psx-beetle
oracle. Two turned out to be faithfulness defects in psx-runtime itself rather
than acceptable differences. Both are tracked and neither is a bring-up
blocker -- the runtime boots and runs correctly; these are cycle-accuracy
refinements.

- TASK-011 CD seek latency is independent of head travel distance and of drive
  pause state. Accounts for 88.5% of a 51.1M-cycle offset in when the guest
  reaches its first GPU DMA.
- TASK-012 The NTSC vblank period is hardcoded to a round 60.000 Hz instead of
  the real ~59.826 Hz, making the runtime 1,641 cycles fast every frame. Sole
  cause of the long-window vblank drift against the oracle.

Neither was added to the KNOWN_DIVERGENCES list in psxrecomp/tools/devtrace_diff.py:
that list is for places our runtime is MORE faithful than Beetle, and its own
comment forbids silencing a real divergence.
