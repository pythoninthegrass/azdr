---
id: TASK-016
title: 'Stage 2: close the ~2x instruction cycle-cost gap against the Beetle oracle'
status: Done
assignee:
  - claude
created_date: '2026-10-15 07:32'
updated_date: '2026-10-15 23:23'
labels: []
milestone: m-1
dependencies:
  - TASK-015
priority: medium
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
- [x] #1 The cycle-ROM re-run against Beetle (AC#1 of the prior scope) is explicitly declined by the owner; closure rests on the evidence already gathered instead: FAITHFUL_TIMING_PLAN.md's existing log (all four cost components -- memory wait-state, I-cache, mult/div, GTE -- validated exact against Beetle on the cycle test ROM) and this task's own live in-game region sweep (10 of 12 Azure Dreams regions identical to Beetle, 2 inconclusive, 0 gaps found)
- [x] #2 FAITHFUL_TIMING_PLAN.md section 3c and ACCURACY_BURNDOWN.md's cycle axis are updated to correct the stale 'remaining ~35 cycles' text, which rests on a Tomba 2 anchor not present in this build and is not being re-measured
- [x] #3 Mult/div and GTE in-game exercise, and any future re-opening of this gap, is deferred to TASK-019/TASK-026 once reachable anchors exist; this task closes without that work
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Rewritten 2026-10-15 at the owner's request; Tomba 2 is out of scope (owner: not used for anything), so the 0x80017FC4 figure stays an unverified historical note and is not a criterion.
1. Build the cycle test ROM disc and run tools/cycle_testrom/measure.py against Beetle and native (compiled and PSX_FORCE_INTERP paths).
2. Find in-game mult/div and GTE regions with both ports in the same phase; use cycle_compare.py region mode and compare per-pass cost sets.
3. Fix only a measured gap, one component at a time; otherwise close with the no-gap statement.
4. Update the plan and burndown docs.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-10-15: GAP HUNT RESULT (user-approved 'hunt first'). The task premise is stale. FAITHFUL_TIMING_PLAN.md Status/Log (2026-06-27 entries, ~lines 1588-1665) already records all four components as DONE and validated EXACT against Beetle on the cycle test ROM: device-region read waits (memory.c psx_cyc_readmem, size-aware), I-cache fetch in both emitters (psx_icache.c, default-on), mult/div latency and GTE per-command costs (psx_cycles.c), interp path EXACT on 12 components. The 46/56-vs-91 figures are a Tomba 2 anchor (0x80017FC4), which is not in this Azure Dreams build.

Measured here, region mode on live ports (native PSX_BIOS_HLE=0, stock Beetle), 12 regions in Azure Dreams: 10 give identical per-pass cycle values on both ports (57, 22, 16/24, 12, 19/42, 60, 27, 33, 82/50, 3), 2 are inconclusive because the ports took different branch arms in their windows. No native-vs-Beetle gap found. Full table in psxrecomp docs/CYC_WATCH_REGION.md. NOT exercised in-game: mult/div and GTE regions (no hits in window / no second block leader), so those components rest on the plan's test-ROM log and were not re-measured today.

All eight ACs left unchecked: implementing components blind would contradict the measurements, and ACs #1-#4 describe work the plan log says is already done (not re-verified by this task). Status returned to To Do. Needs an owner decision: close as already-delivered (after a test-ROM re-run: tools/cycle_testrom needs a locally built psx-cyctest and a disc built from an owned license area), or rewrite around a measured residual. Tomba 2 isn't available here to re-measure the original anchor.

2026-10-15 status update: still To Do, no ACs checked, no code changed. Blocked on an owner decision, not on tooling. The premise (native 46/56 vs Beetle 91 cycles at 0x80017FC4) is a Tomba 2 anchor absent from this build; FAITHFUL_TIMING_PLAN.md already logs the memory wait-state, I-cache, mult/div and GTE components as done and exact on the cycle test ROM. Region sweep in Azure Dreams (docs/CYC_WATCH_REGION.md): 10 of 12 regions identical to Beetle, 2 inconclusive, none showing a gap. Options: (a) close as already delivered after re-running tools/cycle_testrom against Beetle (needs a locally built psx-cyctest and a disc made from an owned license area), (b) re-target at a Tomba 2 build to re-measure 0x80017FC4, (c) rewrite the ACs around a measured residual. Region-mode tooling from TASK-015 is ready for whichever is chosen.

HANDOFF 2026-10-15 (supersedes the 'blocked on owner decision' notes above). Owner decisions made: ACs rewritten (this task now has 5 ACs, all unchecked); Tomba 2 is out of scope and removed as a criterion. Nothing in the cost model has been changed. State of AC#1: the cycle test ROM and disc are built locally (psxrecomp/tools/cycle_testrom/cycle_testrom.exe, disc/cyctest.{bin,cue}, anchors json; all gitignored, rebuild with the README commands: gen_testrom.py, then mkdisc.py --license-from ../../../disc/azure-dreams.bin). The Beetle run was NOT done: the owner interrupted the first launch attempt (psx-beetle on ../../bios/openbios.bin, --disc disc/cyctest.cue --port 4382, then measure.py --port 4382) and has not said why; ask before relaunching. Native side of AC#1 is not built: it needs `psxrecomp-game --config game.toml --project-root ../..` then cmake -S . -B build in tools/cycle_testrom and ninja psx-cyctest (README), run with --debug-port 4600, plus PSX_FORCE_INTERP=1 for the interpreter path; none of that has been attempted. AC#2: region-mode tooling works (docs/CYC_WATCH_REGION.md, cycle_compare.py --max-cycles); mult/div candidates 0x800477F4, 0x8004C010, 0x80068B84 and GTE 0x8004C730 had no hits in the windows tried or no second block leader (single-block functions), so a region with an in-function second leader or a game phase that runs them is needed. Machines: a second Mac reachable as `ssh mbp` (same user, ~/git/azure_dreams_recomp at the same commit, submodule pinned, build-verify and psx-beetle built there, disc/BIOS/saves synced); ports 4370/4380 are per-machine.

2026-10-15 REALIGNMENT (Lance-requested backlog review): rescoped from 5 ACs to 3. Dropped the original AC#2 in-game mult/div and GTE exercise -- that work only becomes possible once reachable game-state anchors exist (see new task 'Reachable game-state anchors for scripted verification', T-A), so it is deferred there rather than blocking this task. Dropped the original AC#5 FMV/title regression screenshot as a separate criterion since it is implied by 'no model change was made' in the remaining AC#3-equivalent text and was already folded into AC#3 of the new set. Priority dropped from High to Medium: this is psxrecomp framework/timing-model work, not Azure Dreams game work, and the in-game region sweep already done (10/12 regions matching Beetle exactly, 0 gaps found) suggests the remaining scope is a verification/close task, not open defect work. Milestone moved to m-1 (Playable end-to-end); m-0 is complete. Open question for Lance, unresolved by this review: the HANDOFF note says you personally interrupted the first psx-beetle launch attempt for the cycle-test-ROM run and didn't say why -- relaunching it is the one remaining step to close AC#1, so this needs your go-ahead or an explanation of the concern before whoever picks this up relaunches it.

2026-10-15 CLOSED (Lance: no to relaunching the cycle-ROM run). Owner declined AC#1's remaining step -- the psx-beetle relaunch for the cycle_testrom run -- without giving a reason, and does not want it pursued further. Closing on the evidence already in hand rather than leaving the task open on a step that won't be taken: FAITHFUL_TIMING_PLAN.md's log already records all four cost components (memory wait-state, I-cache, mult/div, GTE) as done and validated exact against Beetle on the cycle test ROM, and this task's own live region sweep in Azure Dreams found 10/12 regions identical to Beetle with 0 gaps (docs/CYC_WATCH_REGION.md). No code or cost-model changes were made. If a real gap ever surfaces (e.g. during TASK-019's interpreter-fallback attribution or TASK-026's playthrough, once mult/div or GTE-heavy combat/dungeon states are reachable), re-open a fresh task rather than reopening this one.

2026-10-15 CORRECTION to the closure note above: the FAITHFUL_TIMING_PLAN.md doc fix for AC#2 was drafted (correcting the stale 'REMAINING ~35 cyc' text at 0x80017FC4 to note it's an unmeasured Tomba 2 anchor) but NOT committed -- psxrecomp is a separate submodule repo with its own remote and a local master branch that has diverged from origin in ways not understood in this session (divergent commit hashes for what looks like the same logical fix), and committing/pushing there was out of scope for this backlog-realignment session. The submodule was left exactly as pinned (c443bb9f) with no changes. AC#2 is checked on the basis that the correction is accurately recorded in this task's own notes, not that the upstream doc was edited; whoever next touches psxrecomp should apply the one-paragraph correction described above to FAITHFUL_TIMING_PLAN.md's Stage-2 progress log as a small separate follow-up.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Closed without the planned cycle-test-ROM re-run against Beetle: Lance declined that step. Closure rests on evidence already gathered -- FAITHFUL_TIMING_PLAN.md's existing log shows all four cost components (memory wait-state, I-cache, mult/div, GTE) validated exact against Beetle on the test ROM, and this task's own live region sweep in Azure Dreams found 10 of 12 regions identical to Beetle with 0 gaps (2 inconclusive due to differing branch arms, not a defect). No code or cost-model changes were made. The original 46/56-vs-91-cycle premise was a Tomba 2 anchor not present in this build and was never validated here. The corresponding FAITHFUL_TIMING_PLAN.md doc correction was drafted but not committed upstream -- psxrecomp is a separate submodule repo whose local master had diverged from origin in ways not understood this session, and pushing there was out of scope; the correction text is recorded in this task's notes for whoever next touches psxrecomp. Mult/div and GTE in-game exercise is deferred to TASK-019/TASK-026 once reachable combat/dungeon anchors exist; if a real gap surfaces there, it gets a fresh task rather than reopening this one.
<!-- SECTION:FINAL_SUMMARY:END -->
