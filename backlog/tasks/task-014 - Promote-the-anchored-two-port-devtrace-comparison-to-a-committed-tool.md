---
id: TASK-014
title: Promote the anchored two-port devtrace comparison to a committed tool
status: To Do
assignee: []
created_date: '2026-10-15 07:25'
updated_date: '2026-10-15 07:33'
labels: []
dependencies: []
priority: high
ordinal: 11000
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
- [ ] #1 A committed tool in psxrecomp/tools/ pulls the device-event ring from both ports, anchors each side independently at an event selected by source and ordinal, and reports per IRQ source the event counts, the first ordinal exceeding a drift threshold, and the maximum drift
- [ ] #2 The tool detects and reports when the requested anchor is no longer present in the rolling ring, rather than silently anchoring on a later event and returning a wrong result
- [ ] #3 A sequence-alignment mode distinguishes extra events on one side from identically-shaped events with different timing, and reports the cycle cost attributable to each
- [ ] #4 KNOWN_DIVERGENCES labelling from devtrace_diff.py is preserved, and shared logic is reused rather than duplicated
- [ ] #5 Unit tests over recorded fixture event streams cover the anchoring, the aged-out-anchor case, and the alignment mode; they fail against a deliberately broken anchor and pass against the correct one
- [ ] #6 Running the tool reproduces the TASK-006 session 4 figures on a fresh Azure Dreams SCPH1001 run (native PSX_BIOS_HLE=0), anchored at each side's first SIO0 event, and those figures are recorded in the tool's documentation as its worked example
- [ ] #7 psxrecomp docs/TCP_COMMANDS.md or the tool's own docs record the rolling-ring size and the one-pull rule, so the next session does not rediscover the wrap trap
<!-- AC:END -->
