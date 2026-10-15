---
id: TASK-016
title: 'Stage 2: close the ~2x instruction cycle-cost gap against the Beetle oracle'
status: To Do
assignee:
  - claude
created_date: '2026-10-15 07:32'
updated_date: '2026-10-15 14:55'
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

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
User decision (2026-10-15): hunt for a gap first, because the task's premise (native 56 vs Beetle 91 at 0x80017FC4) is a Tomba 2 measurement and the Azure Dreams regions measured so far (func_80045310 27/35 vs 27/35, func_8006388C 22 vs 22) are at parity.
1. Region sweep: for a set of hot Azure Dreams functions (from pc_probe on native) arm region mode (A=entry, B=next block leader or join) on both ports via cycle_compare.py; compare the per-pass cost multisets, not hit indices.
2. Prefer regions with loads/stores (wait-states), mult/div, GTE, to exercise each TASK-016 component; disassemble each with the `disasm` command.
3. Record every region's native and Beetle costs in docs/CYC_WATCH_REGION.md, including parity ones.
4. If a gap is found: size it, attribute it by component against Beetle cpu.cpp / psx-spx, then implement components one at a time with before/after deltas (task ACs 1-5). If no gap exists on any measured region: record that, leave component ACs unchecked, and report instead of implementing blind.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-10-15: GAP HUNT RESULT (user-approved 'hunt first'). The task premise is stale. FAITHFUL_TIMING_PLAN.md Status/Log (2026-06-27 entries, ~lines 1588-1665) already records all four components as DONE and validated EXACT against Beetle on the cycle test ROM: device-region read waits (memory.c psx_cyc_readmem, size-aware), I-cache fetch in both emitters (psx_icache.c, default-on), mult/div latency and GTE per-command costs (psx_cycles.c), interp path EXACT on 12 components. The 46/56-vs-91 figures are a Tomba 2 anchor (0x80017FC4), which is not in this Azure Dreams build.

Measured here, region mode on live ports (native PSX_BIOS_HLE=0, stock Beetle), 12 regions in Azure Dreams: 10 give identical per-pass cycle values on both ports (57, 22, 16/24, 12, 19/42, 60, 27, 33, 82/50, 3), 2 are inconclusive because the ports took different branch arms in their windows. No native-vs-Beetle gap found. Full table in psxrecomp docs/CYC_WATCH_REGION.md. NOT exercised in-game: mult/div and GTE regions (no hits in window / no second block leader), so those components rest on the plan's test-ROM log and were not re-measured today.

All eight ACs left unchecked: implementing components blind would contradict the measurements, and ACs #1-#4 describe work the plan log says is already done (not re-verified by this task). Status returned to To Do. Needs an owner decision: close as already-delivered (after a test-ROM re-run: tools/cycle_testrom needs a locally built psx-cyctest and a disc built from an owned license area), or rewrite around a measured residual. Tomba 2 isn't available here to re-measure the original anchor.

2026-10-15 status update: still To Do, no ACs checked, no code changed. Blocked on an owner decision, not on tooling. The premise (native 46/56 vs Beetle 91 cycles at 0x80017FC4) is a Tomba 2 anchor absent from this build; FAITHFUL_TIMING_PLAN.md already logs the memory wait-state, I-cache, mult/div and GTE components as done and exact on the cycle test ROM. Region sweep in Azure Dreams (docs/CYC_WATCH_REGION.md): 10 of 12 regions identical to Beetle, 2 inconclusive, none showing a gap. Options: (a) close as already delivered after re-running tools/cycle_testrom against Beetle (needs a locally built psx-cyctest and a disc made from an owned license area), (b) re-target at a Tomba 2 build to re-measure 0x80017FC4, (c) rewrite the ACs around a measured residual. Region-mode tooling from TASK-015 is ready for whichever is chosen.
<!-- SECTION:NOTES:END -->
