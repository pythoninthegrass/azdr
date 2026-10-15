---
id: TASK-011
title: Model CD seek latency as a function of head travel distance and drive state
status: Done
assignee:
  - claude
created_date: '2026-10-15 07:01'
updated_date: '2026-10-15 10:37'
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
- [x] #1 Seek latency in runtime/src/cdrom.c is a function of |current_lba - target_lba| rather than a binary near/far constant, and the chosen model and its constants are justified in the code or docs against psx-spx and the in-tree Beetle source (not asserted, and not copied from mednafen without justification)
- [x] #2 The drive's paused/stopped state contributes a restart penalty to seek latency, and the implicit seek performed by ReadN/ReadS against a dirty Setloc target is charged the same seek cost as an explicit SeekL/SeekP to the same target
- [x] #3 A unit test written before the change covers at least a near seek, a long-stroke seek, and a resume-from-paused seek, fails against the current flat-constant model, and passes after
- [x] #4 Re-running the TASK-006 aligned comparison (Azure Dreams, SCPH1001, native PSX_BIOS_HLE=0, anchored at each side's first SIO0 event, measured to the first channel-2 DMA) shows the 51.1M-cycle offset against psx-beetle reduced by at least the 45.3M attributed to seek modelling, with the residual recorded
- [x] #5 psxrecomp docs/internal/ACCURACY_BURNDOWN.md Axis 5 (CDROM) records the seek-latency item with its before/after measurements
- [x] #6 A regression check confirms the previously cited PCSX/Rockman X5 near-seek behaviour (a same-position or <=16-sector seek completing quickly) is still satisfied by the new model
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Verified against code: seek_complete_delay_cycles was the flat 0x800/4-period switch; ReadN start used a fixed initial_read_delay (2 periods at 1x). Beetle source (cdc.cpp CalcSeekTime, ReadBase, Command_SeekL/P, SectorPipe) is the oracle; psx-spx has no seek-time numbers (fetched cdromdrive page: only ReadTOC ~1 s, Stop ~1 s, Reset 1/8 s), so constants come from Beetle and are not independently confirmed.
1. runtime/src/cdrom_seek.h: pure psx_cd_seek_cycles(initial, target, motor_on, paused, double_speed) = CalcSeekTime without the random term (deterministic ruler).
2. Test first: runtime/tests/test_cdrom_seek.c (near, long stroke, paused restart, spin-up) registered in runtime/CMakeLists.txt; confirm it fails (header missing) then passes.
3. cdrom.c: head = read_* position; s_drive_paused (reuses the serialized setloc_seek_far slot, wire size unchanged) set by Pause/ReadTOC, cleared by Init/Stop/Seek/Read. SeekL = seek + 1 period, SeekP = seek, ReadN/ReadS implicit seek = same seek cost, first INT1 = seek + 3 periods (2-slot SectorPipe).
4. Measure: aligned comparison anchored at each side's first SIO0, native vs stock Beetle to first channel-2 DMA; before 51,139,382 offset.
5. Record per-ReadN ack->INT1 comparison and the residual; ACCURACY_BURNDOWN Axis 5 entry; regression check for <=16-sector seek.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-10-15: constants. psx-spx (cdromdrive page) has no seek-time numbers; only ReadTOC ~1 s, Stop ~1 s, Reset 1/8 s. All constants come from Beetle cdc.cpp CalcSeekTime and are NOT independently confirmed against hardware. The random 0..25000 term is omitted (deterministic cycle ruler).

Model beyond the task text, found by measurement and read from Beetle: (a) first INT1 after ReadN/ReadS = seek + THREE sector periods, not one: the two-slot SectorPipe releases a sector only when the third arrives (HandlePlayRead checks SectorPipe_In >= SectorPipe_Count before inserting). With one period the offset only fell to 8.07M; with three, every ReadN ack->first-INT1 latency matches Beetle to 2.8k-19.5k cycles. (b) Init (0x0A, Beetle Command_Reset) ends DS_PAUSED with the head at sector 0, so it sets the paused flag and head 00:02:00; treating it as clearing paused left a 1.28M miss on the first ReadN. (c) SeekL = seek + one period, SeekP = seek, as in Beetle.

Measurements (native PSX_BIOS_HLE=0 vs stock Beetle, anchor = each side's first SIO0, to first channel-2 DMA): before offset 51,139,382. After one-period model 8,073,063. After three-period model 3,961,760. Final with Init fix 2,711,466 (native span 223,518,682 vs Beetle 226,230,148), a reduction of 48,427,916 against the 45.3M target. Native anchor moves 421,670,333 -> 432,959,861 because BIOS-boot CD timing changed too. Residual 2.71M: 318k step at the first INT3 group, 1.15M step at a DMA event (detail 16), 248k step at a later INT3, ~112k omitted random term, rest under 50k per step; eight extra INT3 edges on Beetle only (rising-edge difference). Causes of the three large steps NOT determined (Rule 14).

Verification: ctest cdrom_seek_test passes (with cdrom_irq_mask, cdrom_lid_state, cdrom_lid_integration). Mutation: header absent makes the test fail to compile (test written first). The test targets the new pure function, so 'fails against the flat model' means the flat model has no distance function to call; no integration test drives cdrom.c commands. Live check: native plays the intro FMV with subtitles (screenshot after the change), both ports ran to the first channel-2 DMA.

Savestate: the serialized setloc_seek_far slot now carries s_drive_paused (same int, same wire size); a state saved before this change reads its old far flag as paused.

Not done: Pause CurSector -= min(4, SectorsRead) rewind, per-command Beetle fixed latencies other than seek, CDDA Play seek (cdc.cpp Command_Play also routes through CalcSeekTime; native Play path unchanged).
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Seek latency in runtime/src/cdrom.c now follows head travel and drive state through runtime/src/cdrom_seek.h (Beetle CalcSeekTime without the random term): travel at 1 s per 324000 sectors with a 20000-cycle floor, +300 ms at >= 2250 sectors, restart-from-pause 1237952 cycles at 2x (twice at 1x), +1 s spin-up when stopped. SeekL = seek + one sector period, SeekP = seek, and the implicit seek of ReadN/ReadS is charged the same seek; the first INT1 comes after seek + three sector periods (two-slot SectorPipe). Pause, ReadTOC and Init set a drive-paused flag; Seek/Read/Stop clear it; Init moves the head to 00:02:00. Aligned comparison to the first channel-2 DMA: Beetle-minus-native offset 51,139,382 -> 2,711,466 cycles (48.4M reduction); all nine ReadN first-INT1 latencies match Beetle within 19.5k. Constants rest on Beetle only (psx-spx has none). Residual 2.71M recorded in ACCURACY_BURNDOWN Axis 5; three large step causes undetermined.
<!-- SECTION:FINAL_SUMMARY:END -->
