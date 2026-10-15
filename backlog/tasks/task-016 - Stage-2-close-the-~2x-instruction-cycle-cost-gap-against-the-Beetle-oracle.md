---
id: TASK-016
title: 'Stage 2: close the ~2x instruction cycle-cost gap against the Beetle oracle'
status: To Do
assignee: []
created_date: '2026-10-15 07:32'
updated_date: '2026-10-15 07:33'
labels: []
dependencies:
  - TASK-015
priority: high
ordinal: 12000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The largest known accuracy deficit in psx-runtime, and the declared north star of psxrecomp/docs/internal/FAITHFUL_TIMING_PLAN.md, has had no backlog entry. This task exists so the board stops under-representing it; the plan remains the detailed design of record and should be read before starting.

The CPU cycle model charges roughly 1 cycle per instruction. Real R3000A timing, as modelled by the Beetle oracle, is about 2x that. Measured by delta comparison at anchor 0x80017FC4: native charged 46 cycles per iteration against Beetle's 91. One cost component has landed since (psx_instr_base_cycles +2 per CPU load, LWC2 +1, commit 2ef47bd), moving native to 56 against Beetle's 91 and closing roughly 10 of 45 cycles with no FMV regression. Roughly 35 cycles per iteration remain unattributed at that anchor.

Scale, for comparison with the other open accuracy work: this is a ~38% error on essentially every instruction the guest executes. TASK-011 (CD seek latency) and TASK-012 (NTSC frame period, 0.29% per frame) are real defects but are far smaller in blast radius. This one is the reason "we are NOT hardware-cycle-accurate yet".

Validation method, which is the part most easily got wrong: compare DELTAS over identical code regions on both backends, never absolute cycles. Absolute comparison through boot is meaningless because native is far off Beetle from turbo-load and overlay load-model differences. TASK-011 identifies and quantifies one concrete, large contributor to that offset, but fixing it will not make absolute comparison valid.

This work is gated on TASK-015. Single-anchor deltas have already been shown to be too coarse: func_80017FC4 exits via a tail call, so its entry-to-next-entry window spans multiple undisassembled functions and cannot attribute cost to a component. Components must be validated against a fully disassembled region with no control flow crossing out of it, which is what TASK-015's two-anchor region mode provides.

The components to transcribe from the in-tree Beetle source and psx-spx, per the plan's section 3c, in its stated order of leverage:

1. Memory access wait-states, the biggest lever. Real loads and stores cost more than 1 cycle and the cost depends on region (RAM, BIOS ROM, scratchpad, MMIO). Beetle reference: cpu.cpp ReadMemory lts delta plus LDAbsorb for load delay. Needs charging in both the interpreter's exec_one memory ops and the recompiler-emitted cpu->read/write, driven by a region table.
2. Instruction fetch and I-cache timing. Beetle ReadInstruction charges +1 on hit and a fill on miss; for the recompiler this folds into a per-block fetch-cost constant.
3. Mult/div latency. Beetle MULT_Tab / muldiv_ts_done: multiply roughly 6-13 cycles, divide roughly 36, with a stall on HI/LO read.
4. GTE/COP2 per-command cost. Beetle gte.cpp GTE_Instruction table (RTPS 15, NCDS 19, NCDT 44, and so on).

All of these land in the single-source psx_instr_base_cycles for opcode costs plus an address-dependent memory-path wait-state charger. Both backends consume the same model and the seam for that already exists. Per psxrecomp/CLAUDE.md Rule -1 this is the faithful-core fix and is expected to change timing for every title; other titles are regenerated rather than protected.

Each component is its own transcribe, regenerate, build, delta-compare cycle, so each is a reasonable candidate for a subtask when someone picks this up. The plan already contains that breakdown, so it is not lost if this stays a single task. Do them one at a time and re-measure between each; do not batch them, because an unvalidated component hides the next one's error.

A known approximation already accepted: no scratchpad-free, region, or load-delay ABSORB handling yet. Absorb would LOWER native's charge, so it is not part of the remaining 35-cycle gap, but it is a refinement still owed.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Memory access wait-states are charged by address region in both the interpreter memory path and the recompiler-emitted read/write, sourced from the in-tree Beetle cpu.cpp ReadMemory timing and psx-spx rather than asserted, with the per-component delta re-measured and recorded before moving on
- [ ] #2 Instruction fetch / I-cache cost is modelled, as a per-block fetch constant for the recompiler, with its delta measured and recorded
- [ ] #3 Mult/div latency including the stall on HI/LO read is encoded in psx_instr_base_cycles, with its delta measured and recorded
- [ ] #4 GTE/COP2 per-command costs are encoded from the Beetle GTE_Instruction table, with its delta measured and recorded
- [ ] #5 Every component is validated on a fully disassembled region with no control flow crossing out of it, using the TASK-015 two-anchor region mode, and each component's before/after native-vs-Beetle delta is recorded rather than only the final figure
- [ ] #6 The native per-iteration delta at the plan's reference anchor 0x80017FC4 reaches parity with Beetle's 91 cycles, or the residual is stated with the component it is attributed to
- [ ] #7 A regression check confirms FMV still streams and no previously passing title regresses into a visible stall, since every title's timing shifts
- [ ] #8 FAITHFUL_TIMING_PLAN.md section 3c's Stage-2 progress log and docs/internal/ACCURACY_BURNDOWN.md's cycle axis are updated per component, not only at the end
<!-- AC:END -->
