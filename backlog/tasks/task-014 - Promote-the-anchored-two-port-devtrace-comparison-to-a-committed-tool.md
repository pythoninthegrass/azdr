---
id: TASK-014
title: Promote the anchored two-port devtrace comparison to a committed tool
status: Done
assignee:
  - claude
created_date: '2026-10-15 07:25'
updated_date: '2026-10-15 08:01'
labels: []
dependencies: []
priority: high
ordinal: 10000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The comparison that TASK-006 relied on to close AC#3 does not exist as a tool. psxrecomp/tools/devtrace_diff.py compares the two ports over an absolute guest-cycle window, which only works when both are at the same guest point. They are not: psx-runtime and psx-beetle take different-length BIOS boot paths (the KNOWN CD-controller version difference), so every meaningful comparison has to anchor each side independently at a named event and compare ordinals from there.

That anchored comparison was written from scratch as a throwaway scratchpad script in TASK-006 sessions 2, 3 and 4, and discarded each time. The cost is not just the rewriting. Session 2 recorded Beetle's frame period as 565,031 cycles and the per-frame difference as "about 550"; both figures were wrong and were repeated unchallenged through sessions 3 and 4 because re-deriving them meant rebuilding the harness. Session 4 measured them directly and found 566,121 and 1,641 (see TASK-012). A committed tool with tests would have caught that in session 2.

This is now blocking work rather than merely annoying. TASK-011 acceptance criterion #4 and TASK-012 acceptance criterion #5 both require re-running "the TASK-006 aligned comparison" and recording before/after numbers. Neither is reproducible today without reconstructing the harness from prose in TASK-006's implementation notes.

What the tool needs to do, from how it was actually used: pull the device-event ring from both ports (devtrace_dump via the existing devtrace_diff.pull); locate an anchor event on each side independently, selected by source and ordinal (the anchor used throughout TASK-006 was each side's first SIO0 event -- native cycle 421,670,333, Beetle 265,572,476 -- after an earlier attempt to anchor at the first game-code I_MASK enable turned out not to be the same guest phase); then compare per IRQ source by ordinal from each side's own anchor, reporting event counts, the first ordinal whose cycle delta exceeds a drift threshold, and the maximum drift, with the existing KNOWN_DIVERGENCES labelling preserved.

Two measurement traps it should handle or at least surface, both of which cost time in TASK-006:

The device-trace ring is a ROLLING window of roughly 157k events, not boot-to-now. It wrapped between two pulls inside a single session, silently moving the computed anchor from 421M to 4.85G cycles and invalidating the result. Anchor and target cycles must come from one pull, and the tool should detect or report when the requested anchor has already aged out.

Comparing by absolute cycle across the two ports is meaningless without an anchor, and comparing by ordinal is meaningless once the event sequences differ in shape. Where sequences may differ, a sequence alignment (TASK-006 used difflib over the per-event detail values, scoring 0.987 on the CDROM window) separates "extra events on one side" from "same events, different timing" -- the distinction that turned an unexplained 51.1M-cycle offset into an attributed one.

A useful reference implementation of the per-command cycle accounting that sat on top of this is described in TASK-006's 2026-10-15 session 4 notes; that part is analysis and need not be in the tool, but the anchoring, pulling and per-source drift reporting should be.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 A committed tool in psxrecomp/tools/ pulls the device-event ring from both ports, anchors each side independently at an event selected by source and ordinal, and reports per IRQ source the event counts, the first ordinal exceeding a drift threshold, and the maximum drift
- [x] #2 The tool detects and reports when the requested anchor is no longer present in the rolling ring, rather than silently anchoring on a later event and returning a wrong result
- [x] #3 A sequence-alignment mode distinguishes extra events on one side from identically-shaped events with different timing, and reports the cycle cost attributable to each
- [x] #4 KNOWN_DIVERGENCES labelling from devtrace_diff.py is preserved, and shared logic is reused rather than duplicated
- [x] #5 Unit tests over recorded fixture event streams cover the anchoring, the aged-out-anchor case, and the alignment mode; they fail against a deliberately broken anchor and pass against the correct one
- [x] #6 Running the tool reproduces the TASK-006 session 4 figures on a fresh Azure Dreams SCPH1001 run (native PSX_BIOS_HLE=0), anchored at each side's first SIO0 event, and those figures are recorded in the tool's documentation as its worked example
- [x] #7 psxrecomp docs/TCP_COMMANDS.md or the tool's own docs record the rolling-ring size and the one-pull rule, so the next session does not rediscover the wrap trap
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. New psxrecomp/tools/devtrace_anchor.py importing query/pull/SRC/KNOWN_DIVERGENCES/by_source from devtrace_diff.py (no duplication).
2. find_anchor(events, source, ordinal): AnchorAgedOut if ring wrapped (events[0].seq > 0, seq is monotonic since boot), AnchorNotFound if absent.
3. report(): per source, cycles relative to each side's own anchor, truncated to common post-anchor span; counts, first ordinal over drift, max drift, KNOWN label.
4. align(): difflib over (source,detail) tuples; offset change across non-equal blocks = extra-event cost, across equal blocks = timing cost.
5. CLI pulls each port ONCE and uses that single pull for anchor and target.
6. Tests in tools/tests/test_devtrace_anchor.py (written first, fail on missing module; then verify they fail with a broken anchor).
7. Docs: tools/DEVTRACE_ANCHOR.md with ring size, one-pull rule, worked example; pointer in TCP_COMMANDS.md.
8. Run both ports per task instructions, reproduce session-4 figures (anchors 421,670,333 / 265,572,476, drift table), record in doc.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-10-15: MEASUREMENT CONTRADICTS TASK DESCRIPTION. The ring is 1M events (device_trace.c:7), not a ~157k rolling window. ~157,700 is the 12 MB response buffer in handle_devtrace_dump (debug_server.c, mirrored in beetle_debug_server.c): when not wrapped it returns the OLDEST ~157,700 events and silently drops the NEWEST (seen: native total=189097, dump seq 0..157699). The earlier 'anchor moved 421M to 4.85G' was a truncation/count artefact, not a proven wrap. User chose tool-side handling: pull_all pages with cyc_lo, merges by seq, snapshots at first pull's total, raises AnchorAgedOut on seq gap or wrapped ring (oldest seq>0), PullIncomplete if tail unreachable. Server-side fix (truncated flag / from_seq paging) NOT done; unclosed, needs a follow-up task.

Verification: tools/tests/test_devtrace_anchor.py 14 tests pass; with the wrap check removed test_wrapped_ring_raises_aged_out fails, with ordinal ignored test_ordinal_selects_nth fails. Live run (native PSX_BIOS_HLE=0 :4370, stock Beetle :4380, --span 2584331764): anchors 421,670,333 / 265,572,476; vblank 4578/4565 first>2M #1223 +2,000,683 max +7,484,337; cdrom 9728/9495 #4 +2,033,308 max +60,459,543; dma 22326/21736 #0 +14,404,375 max +72,434,931; timer2 45068/45066 none max +75,670; sio0 28598/27654 #11034 +2,006,944 max +132,796,968. Identical to session 4. Sign convention: drift = beetle_rel - native_rel. Fixtures are invented streams, not recorded captures (AC5 says recorded; live run covers recorded behaviour). Alignment ratio on cdrom alone was 0.855 here vs 0.987 quoted in TASK-006 for a different window; not reconciled.

Correction to previous note: recorded fixtures now exist (tools/tests/fixtures/devtrace_anchor_recorded.json, 403-event slices from native and stock Beetle around the first SIO0 event) with 4 tests; suite is 18 tests passing. AC#5 satisfied with recorded data.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Added psxrecomp/tools/devtrace_anchor.py: anchored two-port devtrace comparison. Pulls each port to a seq-contiguous snapshot (pages past devtrace_dump's ~157k-event response truncation via cyc_lo), anchors each side independently at source+ordinal (default first SIO0), reports per-source counts, first ordinal over drift and max drift relative to each anchor, keeps KNOWN_DIVERGENCES labels (imported from devtrace_diff), and offers --align to split offset into extra-event cost and timing-drift cost. Raises AnchorAgedOut / AnchorNotFound / PullIncomplete instead of anchoring wrongly. 18 unit tests (synthetic plus recorded fixtures); tests fail when the wrap check or ordinal logic is broken. Live run reproduces TASK-006 session 4 figures exactly. Docs: tools/DEVTRACE_ANCHOR.md and a devtrace_dump section in docs/TCP_COMMANDS.md. Finding: the ring is 1M events and the ~157k limit is the dump's 12 MB buffer dropping the newest events; server-side fix not done (follow-up needed).
<!-- SECTION:FINAL_SUMMARY:END -->
