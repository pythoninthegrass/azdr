---
id: TASK-027
title: >-
  Framework follow-ups surfaced by prior tasks: devtrace truncation, residual
  CD-seek gap, images[4] cross-check
status: To Do
assignee: []
created_date: '2026-10-15 23:15'
labels: []
milestone: m-1
dependencies: []
priority: low
type: chore
ordinal: 30000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Three small, previously-identified follow-ups were flagged in completed tasks but never filed as their own trackable work. Bundling them here so they are not lost, since each is small enough that a dedicated task per item would be overhead, but leaving them only in closed tasks' notes risks them being forgotten.

1. TASK-014 (devtrace_anchor.py): the debug server's event ring is 1M events, but devtrace_dump's response is limited to roughly 157k events by a 12 MB buffer, silently dropping the newest events past that limit. devtrace_anchor.py works around this by paging, but the server-side truncation itself was never fixed.
2. TASK-011 (CD seek latency): after modeling seek latency from head travel and drive state, a residual 2.71M-cycle gap remains against Beetle at the first channel-2 DMA anchor (tracked in ACCURACY_BURNDOWN.md Axis 5), with three large step causes undetermined.
3. TASK-017 AC#4 (jr-ra/jal opcode-density classifier): aot/overlays.json's images[4] entry (DUNGEON sectors 1350-1395, dungeon.low-bank-candidate's shared-swap counterpart) is explicitly flagged as the single weakest-evidence entry in the file -- a single addiu-sp-prologue scan with no jal-sweep cross-check. A jr-ra return-density check (per azure-dreams-remake's ad-002.03 classifier, ~0% in known data vs ~2% in confirmed code) would be a cheap independent second opinion on it before it is ever runtime-exercised.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 devtrace_dump's server-side truncation (the ~157k-event response limit from its 12 MB buffer) is fixed or paginated at the protocol level so devtrace_anchor.py's client-side workaround is no longer needed, or the task states why fixing it server-side is not worthwhile and closes that item
- [ ] #2 The residual 2.71M-cycle CD-seek gap from TASK-011 is either narrowed with a named additional cost component, or the three undetermined large-step causes are at least individually identified (even if not fixed), updating ACCURACY_BURNDOWN.md Axis 5
- [ ] #3 A jr-ra return-density check is run against aot/overlays.json's images[4] region and the result (corroborates, contradicts, or is inconclusive) is recorded in aot/overlays.json's evidence text for that entry
- [ ] #4 Each of the three items above is reported independently; this task does not require all three to reach a fix, only that each is investigated and its outcome recorded
<!-- AC:END -->
