---
id: TASK-015
title: Add a two-anchor region mode to cyc_watch on both backends
status: To Do
assignee: []
created_date: '2026-10-15 07:32'
updated_date: '2026-10-15 07:33'
labels: []
dependencies: []
priority: high
ordinal: 10000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Stage 2 of the faithful timing plan (psxrecomp/docs/internal/FAITHFUL_TIMING_PLAN.md section 3c) is blocked on this, by the plan's own sequencing: "TOOLING NEXT (before more cost components) ... Only then resume adding components."

Stage 2 validates the CPU cycle-cost model by DELTA comparison rather than absolute cycles, because absolute comparison through boot is meaningless (native runs far off Beetle from load-model differences; TASK-011 quantifies one large, concrete contributor to that offset). The comparator today anchors on a single PC and measures the cycles between consecutive hits of that anchor. That window is too coarse to attribute cost to a component.

The plan records exactly how it broke down. At anchor 0x80017FC4 the per-iteration delta was native 46 vs Beetle 91; after the first cost component landed it moved to 56 vs 91, leaving ~35 cycles unexplained. Disassembling func_80017FC4 showed only loads/stores/ALU/branches and a countdown loop -- no mult/div/GTE/MMIO -- so the gap is not those components for that function. The reason is that func_80017FC4 exits via a tail call to 0x8001EFFC rather than returning, so the entry-to-next-entry window spans multiple functions and covers code nobody has disassembled. Single-anchor delta cannot attribute per-component cost.

What is needed: capture the guest cycle at a region START anchor A and an END anchor B, and report delta(B-A) per pass, on BOTH backends. That makes it possible to validate a cost component against a known, fully disassembled single code path -- a leaf function from entry to its terminator, with no calls or loops crossing out of the region -- instead of an opaque multi-function window.

Constraints from the plan's own caveats section: the region must be identical code on both backends (a tight loop body or a pure-compute function), and must not cross turbo-load, overlay or dirty-RAM boundaries. Relocated BIOS-shell functions (phys 0x30000-0x5AFFF) dispatch at a different native phys, so anchors should be on game text, BIOS ROM, or the relocated phys.

Related but distinct: TASK-014 promotes an anchored two-port comparison for the DEVICE-EVENT ring (which IRQ fired at which cycle). This task is the CPU-cost axis (how many cycles a code region costs). Different rings, different anchors, same underlying need for anchored delta comparison. Whoever builds one should read the other; share plumbing where it is genuinely shared rather than forcing a merge.

Existing pieces to build on: cyc_watch on both backends and psxrecomp/tools/cycle_compare.py, described in FAITHFUL_TIMING_PLAN.md section 4 as "the validation backbone". Note that section's port numbers predate the current two-process setup; take ports from the live configuration, not from the doc.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 cyc_watch accepts a region defined by a START anchor and an END anchor and reports the guest-cycle delta (B-A) per pass, on psx-runtime and on psx-beetle, emitting the identical row schema from both so one tool reads either port
- [ ] #2 The region mode reports passes where the region was entered but not exited (a tail call or branch leaving the region) rather than silently pairing an entry with a later unrelated exit
- [ ] #3 psxrecomp/tools/cycle_compare.py consumes the region mode and reports native vs Beetle per-pass deltas for the same region across both ports
- [ ] #4 A test over recorded fixture traces covers a clean entry/exit pass, a region left via a tail call, and nested or repeated entries; it fails against single-anchor behaviour and passes with the region mode
- [ ] #5 A worked example is recorded in the plan or the tool's docs: one fully disassembled leaf function with no control flow crossing out of the region, with its native and Beetle per-pass deltas, usable as the Stage 2 validation target
- [ ] #6 FAITHFUL_TIMING_PLAN.md section 3c's 'TOOLING NEXT' item is updated to record that the gate is cleared, with the stale port numbers in section 4 corrected
<!-- AC:END -->
