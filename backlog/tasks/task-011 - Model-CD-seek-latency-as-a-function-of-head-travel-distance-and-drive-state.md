---
id: TASK-011
title: Model CD seek latency as a function of head travel distance and drive state
status: To Do
assignee: []
created_date: '2026-10-15 07:01'
updated_date: '2026-10-15 07:33'
labels: []
dependencies:
  - TASK-014
priority: high
ordinal: 13000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
psx-runtime's CDROM seek latency is distance-independent, which makes disc access substantially faster than real hardware and than the Beetle oracle. runtime/src/cdrom.c seek_complete_delay_cycles() is a binary switch: 0x800 cycles when |current_lba - setloc_lba| <= 16, otherwise a flat 4 single-speed sector periods (1,806,336 cycles, 53 ms), citing PCSX and Rockman X5. The same flat treatment applies to the implicit seek that ReadN/ReadS perform against a dirty Setloc target, which native charges at 2 double-speed sector periods (451,584 cycles) regardless of distance or whether the drive was paused.

Real drives take time proportional to how far the head travels, plus a restart penalty when resuming from a paused state. Beetle (mednafen/psx/cdc.cpp PS_CDC::CalcSeekTime) models both: travel = |initial - target| * 33868800 / (72*60*75) with a 20,000-cycle floor; plus 33,868,800 * 300/1000 (300 ms) when the stroke is >= 2250 sectors; plus 1,237,952 (2x mode) when resuming from DS_PAUSED; plus a small random term. Beetle's Command_SeekL and ReadBase both route through it.

Measured impact, from TASK-006's AC#3 investigation (Azure Dreams, SCPH1001, native PSX_BIOS_HLE=0, both ports traced from boot, window = each side's first SIO0 event to its first channel-2 DMA): the guest reaches its first GPU DMA 51,139,382 cycles later on Beetle than on native. A difflib alignment of the two CDROM IRQ sequences over that window scores 0.987 similarity, and 96.7% of the offset sits inside identically-shaped event blocks -- so this is pure latency, not a structural divergence. Applying mednafen's formula to the 8 ReadN and 1 SeekL commands native issues in that window accounts for 45,274,487 of the 51,139,382 cycles (88.5%); the single worst case is a SeekL across 87,255 sectors (LBA 413 -> 87,535) where native charges 1,806,336 cycles and Beetle charges 19,507,488.

Faithfulness direction: on this axis native is the LESS faithful side. This is distinct from the existing KNOWN cdrom divergence in tools/devtrace_diff.py (SCPH-1001 controller version 94/09/19/C0 vs Beetle's hardcoded 97/01/10/C2), where native is the more faithful side. Do NOT add seek latency to KNOWN_DIVERGENCES -- that list is for places our runtime is more correct, and its own comment says never to silence a real divergence.

Neither model is authoritative on constants. Ground the new model against psx-spx and the in-tree Beetle source per psxrecomp/CLAUDE.md Rule 2 (three sources of truth) before picking numbers, rather than copying mednafen's magic values wholesale. Expect this to change CD timing for every title; per psxrecomp/CLAUDE.md Rule -1 that is acceptable -- the faithfulness fix wins and other titles are regenerated.

Evidence and full derivation are in TASK-006's implementation notes under the 2026-10-15 (session 4) entry.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Seek latency in runtime/src/cdrom.c is a function of |current_lba - target_lba| rather than a binary near/far constant, and the chosen model and its constants are justified in the code or docs against psx-spx and the in-tree Beetle source (not asserted, and not copied from mednafen without justification)
- [ ] #2 The drive's paused/stopped state contributes a restart penalty to seek latency, and the implicit seek performed by ReadN/ReadS against a dirty Setloc target is charged the same seek cost as an explicit SeekL/SeekP to the same target
- [ ] #3 A unit test written before the change covers at least a near seek, a long-stroke seek, and a resume-from-paused seek, fails against the current flat-constant model, and passes after
- [ ] #4 Re-running the TASK-006 aligned comparison (Azure Dreams, SCPH1001, native PSX_BIOS_HLE=0, anchored at each side's first SIO0 event, measured to the first channel-2 DMA) shows the 51.1M-cycle offset against psx-beetle reduced by at least the 45.3M attributed to seek modelling, with the residual recorded
- [ ] #5 psxrecomp docs/internal/ACCURACY_BURNDOWN.md Axis 5 (CDROM) records the seek-latency item with its before/after measurements
- [ ] #6 A regression check confirms the previously cited PCSX/Rockman X5 near-seek behaviour (a same-position or <=16-sector seek completing quickly) is still satisfied by the new model
<!-- AC:END -->
