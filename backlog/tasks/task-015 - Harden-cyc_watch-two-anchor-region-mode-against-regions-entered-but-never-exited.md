---
id: TASK-015
title: >-
  Harden cyc_watch's two-anchor region mode against regions entered but never
  exited
status: Done
assignee:
  - claude
created_date: '2026-10-15 07:32'
updated_date: '2026-10-15 08:17'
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
- [x] #1 A region entered at anchor A and left without reaching anchor B is detected and reported as an abandoned pass, rather than staying open and pairing A with a later unrelated B hit; the same behaviour on psx-runtime and psx-beetle, with the wire format kept identical between them
- [x] #2 cyc_watch_dump and tools/cycle_compare.py surface abandoned passes distinctly from completed ones, so a region that rarely or never completes cannot be mistaken for a clean measurement
- [x] #3 A test over recorded fixture traces covers a clean A->B pass, a region left via a tail call (the func_80017FC4 case), and a re-entry of A before B is reached; it fails against the current implementation and passes after
- [x] #4 A worked example is recorded in the plan or the tool's docs: one fully disassembled leaf function with no control flow crossing out of the region, with its native and Beetle per-pass deltas, usable as the TASK-016 validation target
- [x] #5 FAITHFUL_TIMING_PLAN.md section 3c's 'TOOLING NEXT' item is corrected to record that region mode already shipped, so the next reader does not re-file this work, and section 4's stale port numbers are fixed
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Verified against code: region mode exists (debug_server.c cyc_watch_observe, beetle_libretro.cpp cyc_watch_pc_cb); the same state machine is duplicated on both backends and untestable in place.
1. Extract the region state machine into runtime/include/cyc_watch_region.h (static inline, C/C++), used by native and Beetle so behaviour cannot diverge (Rule -1: one shared function).
2. Abandonment rules (observable at dispatch points only): (a) A re-entered before B -> abandoned_reentry, new pass starts; (b) optional declared bound max_cycles: any observed block once cycle-start > max_cycles abandons the open pass (abandoned_overrun) and the late B hit is NOT recorded. Without max_cycles, a never-exited region that never re-enters A is undetectable from dispatch observations; recorded as unknown, surfaced as in_region=1 in the dump.
3. Wire: cyc_watch accepts optional max_cycles; dump adds in_region, abandoned, abandoned_reentry, abandoned_overrun on both backends; entries unchanged.
4. cycle_compare.py prints abandoned counts per backend distinctly and warns when abandoned>0 or region open.
5. TDD: runtime/tests/test_cyc_watch_region.c (clean pass, tail-call/overrun, A re-entry) registered in recompiler/CMakeLists.txt; first run fails (header missing), then pass; plus python test for cycle_compare formatting.
6. Worked example: pick a leaf function, disassemble, measure native vs Beetle per-pass deltas on live ports, record in docs.
7. Correct FAITHFUL_TIMING_PLAN.md 3c TOOLING NEXT and section 4 port numbers (grep first).
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Design: the observer only sees dispatch points, so 'left without reaching B' is detectable only as (a) A re-entered before B, or (b) pass older than a declared max_cycles bound at a later observation (tail-call case). With max_cycles=0 a region left via tail call that never re-enters A is undetectable and shows only as in_region=1; recorded as unknown in docs/CYC_WATCH_REGION.md. Env arming (PSX_CYC_WATCH) has no bound option, so env-armed regions get re-entry detection only.

Implementation: runtime/include/cyc_watch_region.h shared by debug_server.c and beetle_libretro.cpp (removes the duplicated state machine). Wire: cyc_watch accepts max_cycles; dump adds in_region/abandoned/abandoned_reentry/abandoned_overrun on both ports. cycle_compare.py warns per port, flags a port that lacks the fields, gains --max-cycles, and its native default port is corrected 4500 -> 4370. Tests: runtime/tests/test_cyc_watch_region.c (clean, re-entry, tail-call/overrun, bound edge, recorded func_8006388C deltas incl. the 1556 outlier) and tools/tests/test_cycle_compare.py, both registered in recompiler/CMakeLists.txt (the test-registration guard in runtime/check_test_registration.cmake refused to configure until they were; this also registered TASK-014's test_devtrace_anchor.py). ctest -R cyc_watch_region|devtrace_anchor|cycle_compare passes 3/3. Mutation check: disabling the bound makes the tail-call assertion abort.

Live measurement (native PSX_BIOS_HLE=0 :4370, stock Beetle :4380, region armed from power-on): func_8006388C 0x8006388C->0x800638A0: 16 completed passes each, 22 cycles both ports except native pass 4 = 1556 and Beetle pass 15 = 15 (causes not determined); abandoned by re-entry native 32,956 / Beetle 43,924. func_80045310 0x80045310->0x80045334 (leaf, disassembled in docs/CYC_WATCH_REGION.md): per-arm cost 27 and 35 cycles on BOTH ports, i.e. parity today. Overrun path exercised live on native only (473 overruns with max_cycles=2000 in one run); Beetle shares the header and its dump fields were verified, but its overrun counter was not triggered live.

MEASUREMENT RELEVANT TO TASK-016: the only regions measured in Azure Dreams are already at native==Beetle parity (22/22 and 27/35 vs 27/35). The ~2x gap in TASK-016 was measured at Tomba 2's 0x80017FC4 and was not re-measured here; no Azure Dreams region showing a gap has been found yet. Raise at TASK-016 start.

Also found: native cyc_watch_dump emits multi-line output (send_line per entry), so a naive one-line JSON reader fails; cycle_compare.py's reader handles it. Not changed.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Region mode now classifies each A..B pass through one shared state machine (runtime/include/cyc_watch_region.h) used by psx-runtime and psx-beetle. A pass is abandoned and counted, not recorded, when A re-enters before B or when it outlives the declared max_cycles bound (tail-call case). cyc_watch accepts max_cycles; cyc_watch_dump on both ports reports in_region, abandoned, abandoned_reentry, abandoned_overrun; cycle_compare.py warns per port and gained --max-cycles (native default port corrected to 4370). Unit test (clean, re-entry, tail-call, bound edge, recorded func_8006388C deltas) and a cycle_compare test are registered in CMake and pass under ctest. docs/CYC_WATCH_REGION.md holds the worked example (leaf func_80045310, disassembled; per-arm cost 27/35 cycles on both ports) and the stated unknown for env-armed regions without a bound. FAITHFUL_TIMING_PLAN.md section 3c and section 4 corrected. Open: Beetle's overrun counter not triggered live; measured Azure Dreams regions already match Beetle, so the TASK-016 gap is not yet reproduced here.
<!-- SECTION:FINAL_SUMMARY:END -->
