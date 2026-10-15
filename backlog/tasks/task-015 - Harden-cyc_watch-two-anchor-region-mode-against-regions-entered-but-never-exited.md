---
id: TASK-015
title: >-
  Harden cyc_watch's two-anchor region mode against regions entered but never
  exited
status: To Do
assignee: []
created_date: '2026-10-15 07:32'
updated_date: '2026-10-15 07:37'
labels: []
dependencies: []
priority: high
ordinal: 11000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
CORRECTION (2026-10-15): this task was originally filed as "add a two-anchor region mode to cyc_watch", on the strength of FAITHFUL_TIMING_PLAN.md section 3c's "TOOLING NEXT (before more cost components) ... Only then resume adding components". That item is STALE. The region mode was built and the plan was never updated. Verify before planning around any other "next step" in that document.

What already exists:
- runtime/src/debug_server.c:2215-2270. When s_cyc_watch_end_phys != 0, each recorded entry is the delta-cycles of one A->B pass. Includes a dedupe for the dispatch+prologue double-fire (a block reached via the dispatcher is observed both by debug_server_trace_dispatch and by the function's own debug_server_log_call_entry, same phys and same cycle; keying on (phys,cycle) drops only the spurious double).
- runtime/src/beetle_debug_server.c:1472-1500 via beetle_cyc_watch_arm(anchor_raw, end_raw, n), documented as "Same spec/wire-format as the native cyc_watch".
- tools/cycle_compare.py, which documents PSX_CYC_WATCH=<pc>-<end> for REGION mode.

So acceptance criteria #1 and #3 of the original filing were already satisfied. What remains is one real defect plus the surrounding hygiene.

THE REMAINING DEFECT. Once s_cyc_watch_in_region is set to 1 at anchor A, nothing clears it except hitting end anchor B. There is no abandonment and no detection. When control leaves the region without reaching B, the open region silently pairs A with whatever later B hit occurs, producing a delta that spans unrelated code and is reported as if it were one clean pass.

This is not hypothetical: it is the exact failure the plan describes. func_80017FC4 exits via a tail call to 0x8001EFFC rather than returning, so a region anchored on it never sees its B in the expected pass. The plan's own diagnosis -- that the single-anchor window "SPANS MULTIPLE FUNCTIONS" and "covers code we haven't disassembled" -- reappears in region mode as a silently wrong delta rather than as an obviously coarse one, which is worse. A wrong number that looks clean will be trusted when attributing per-component cycle costs in TASK-016.

Constraints from the plan's caveats, still applicable: the region must be identical code on both backends (a tight loop body or a pure-compute function) and must not cross turbo-load, overlay or dirty-RAM boundaries. Relocated BIOS-shell functions (phys 0x30000-0x5AFFF) dispatch at a different native phys, so anchor on game text, BIOS ROM, or the relocated phys. Both anchors must be dispatch points, since the observer only fires at function entries, compiled dispatch, and dirty blocks.

Relationship to TASK-014, since the two look similar and are not: cyc_watch is arm-then-measure, default-off, anchored on a block-leader PC chosen in advance, and measures how many cycles a code region costs. The device-event ring is always-on from boot and query-based (device_trace.h: "A probe QUERIES the ring for a cycle window; it never arms-then-times"), anchored on an event found in the recorded stream, and measures the scheduled cycle a hardware event fired. You cannot arm "the first SIO0 IRQ" prospectively. The empirical proof that neither subsumes the other: region mode has been in the tree throughout, and TASK-006 sessions 2, 3 and 4 each still had to write a throwaway anchored-devtrace script.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A region entered at anchor A and left without reaching anchor B is detected and reported as an abandoned pass, rather than staying open and pairing A with a later unrelated B hit; the same behaviour on psx-runtime and psx-beetle, with the wire format kept identical between them
- [ ] #2 cyc_watch_dump and tools/cycle_compare.py surface abandoned passes distinctly from completed ones, so a region that rarely or never completes cannot be mistaken for a clean measurement
- [ ] #3 A test over recorded fixture traces covers a clean A->B pass, a region left via a tail call (the func_80017FC4 case), and a re-entry of A before B is reached; it fails against the current implementation and passes after
- [ ] #4 A worked example is recorded in the plan or the tool's docs: one fully disassembled leaf function with no control flow crossing out of the region, with its native and Beetle per-pass deltas, usable as the TASK-016 validation target
- [ ] #5 FAITHFUL_TIMING_PLAN.md section 3c's 'TOOLING NEXT' item is corrected to record that region mode already shipped, so the next reader does not re-file this work, and section 4's stale port numbers are fixed
<!-- AC:END -->
