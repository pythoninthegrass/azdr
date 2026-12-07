---
id: TASK-012
title: >-
  Derive the NTSC vblank period from the real vertical rate instead of a round
  60 Hz
status: Done
assignee:
  - claude
created_date: '2026-10-15 07:17'
updated_date: '2026-10-15 13:55'
labels: []
dependencies:
  - TASK-014
priority: high
ordinal: 15000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
psx-runtime's NTSC frame period is hardcoded to exactly 60.000 Hz. runtime/include/psx_video_timing.h:27 defines PSX_VBLANK_CYCLES_NTSC as 564480u with the comment "33.8688 MHz / 60 Hz", and 33,868,800 / 60 = 564,480 exactly. The same constant and assumption are restated at runtime/src/interrupts.c:197 and runtime/src/cdrom.c:401, and 564480 is also used directly in runtime/src/sio.c:531.

Real NTSC PlayStation hardware does not run at 60.000 Hz. Its vertical rate is approximately 59.826 Hz, which is about 566,100 CPU cycles per frame. Measured from psx-beetle's own vblank events in the TASK-006 session-4 run, Beetle uses 566,121/566,122 cycles per frame, matching 59.826 Hz.

Measured impact (Azure Dreams, SCPH1001, native PSX_BIOS_HLE=0, both ports traced from boot, aligned at each side's first SIO0 event, common span ~4578 native frames): native logged 7188 vblank events with a gap of exactly 564,480 (mean 564,480.0); Beetle logged 5505 with a gap of 566,121/566,122. The difference is 1,641 cycles per frame, and 1,641 * 4,565 frames = 7,491,165 against a measured vblank drift of 7,484,337 -- so this single constant accounts for the entire long-window vblank divergence against the oracle. Native runs 0.29% fast every frame and the error accumulates without bound.

Note for whoever picks this up: TASK-006's notes before session 4 repeatedly state that Beetle's frame is 565,031 cycles and that the per-frame difference is "about 550". Both figures are wrong; they were never measured. Use the measured 566,121/566,122, or better, derive the constant from the video standard rather than copying Beetle.

Faithfulness direction: native is the LESS faithful side here, as it is on CD seek latency (TASK-011). The two are independent defects in different subsystems. Per psxrecomp/CLAUDE.md Rule 2, ground the correct value in psx-spx (NTSC scanline count and dot/video clock) rather than asserting it or copying mednafen's constant; per Rule -1, expect and accept that this shifts timing for every title.

Anything deriving a period or rate from the frame constant needs checking too, not just the vblank period itself: timers, the SIO stale-present hold in sio.c, and the CDROM IRQ-per-frame reasoning in cdrom.c all reference it.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 PSX_VBLANK_CYCLES_NTSC (and the PAL equivalent) is derived from the video standard's real vertical rate rather than a round 60 Hz / 50 Hz divisor, with the derivation and its psx-spx grounding recorded in the header or docs
- [x] #2 Every other site that hardcodes or restates the frame-period constant is updated to use the single definition: runtime/src/interrupts.c, runtime/src/cdrom.c, and the literal 564480 in runtime/src/sio.c
- [x] #3 The scanline-period derivation in psx_video_timing.h (documented as NTSC 564480 / 263) is recomputed from the new frame period and its truncation behaviour re-checked
- [x] #4 A unit test written before the change asserts the NTSC frame period matches the derived real vertical rate within a stated tolerance, fails against the current 564480 constant, and passes after
- [x] #5 Re-running the TASK-006 long-window aligned comparison against psx-beetle (anchored at each side's first SIO0 event) shows the vblank drift reduced from its measured 7,484,337 cycles over ~4565 frames to within a stated residual, with before/after numbers recorded
- [x] #6 psxrecomp docs/internal/ACCURACY_BURNDOWN.md records the frame-period item under the cycle axis with its before/after measurements
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Verified against code: PSX_VBLANK_CYCLES_NTSC=564480u (psx_video_timing.h:27); restated in cdrom.c:402 (own VBLANK_CYCLES_NTSC define, used at 572/579), literal 564480ull in sio.c:531, comments in interrupts.c:197 and interrupts.h:87. Timers read g_psx_hblank_cycles.
Grounding: psx-spx GPU Timings (fetched): NTSC non-interlaced 59.826 Hz, PAL non-interlaced 49.761 Hz, nominal video clocks 53.693175/53.203425 MHz, 263/314 lines; its '3413 cycles per line' is rounded (53.693175 MHz/(3413*263) = 59.817 Hz, not 59.826; 59.826 Hz implies 3412.5). Beetle gpu.cpp header comment independently gives ~16714.85 us per frame = 566,121 cycles.
1. Header: define the vertical rates in millihertz (59826 / 49761) and derive the cycle periods as round(33868800000 / mHz); NTSC 566,122, PAL 680,596 (PAL not verified against an oracle).
2. Test first: runtime/tests/test_video_timing_rate.c asserts the NTSC/PAL periods match the derived rate within 2 cycles, plus hblank derivation; confirm it fails against 564480.
3. Replace the other sites (cdrom.c define, sio.c literal) with the single definition; fix comments (interrupts.c, interrupts.h).
4. Re-run the long-window aligned comparison (native PSX_BIOS_HLE=0 vs stock Beetle, anchored at first SIO0, --span 2584331764) via tools/devtrace_anchor.py; before vblank max drift +7,484,337 (TASK-006 session 4).
5. ACCURACY_BURNDOWN cycle axis entry.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-10-15: derivation. psx-spx GPU Timings (fetched): NTSC non-interlaced 59.826 Hz and PAL 49.761 Hz, video clocks 53.693175 / 53.203425 MHz, 263 / 314 lines. Its '3413 cycles per line' is rounded: 53.693175 MHz / (3413 x 263) = 59.817 Hz, not 59.826; 59.826 Hz implies 3412.5. NTSC period = 33,868,800 / 59.826 = 566,121.75 -> 566,122 (rate known to 3 decimals, so about +-5 cycles). Beetle gpu.cpp header comment independently says ~16714.85 us per frame (= 566,121 cycles) and its vblank gaps measure 566,121/566,122. PAL = 680,629, NOT checked against an oracle (the TASK-006 runs are NTSC).

Sites changed: psx_video_timing.h (derived constants + comment), cdrom.c (own VBLANK_CYCLES_NTSC removed, uses PSX_VBLANK_CYCLES_NTSC), sio.c (literal 564480ull replaced), comments in interrupts.c / interrupts.h. Timers read g_psx_hblank_cycles, now 2152 NTSC / 2167 PAL (remainders 146 / 191 per frame, under one cycle per line). Existing psx_video_timing_test pinned the old literals and a 16-cycle step; updated to the new periods and 1-cycle steps. Unit test video_timing_rate_test written first: failed 4 of 4 checks against 564480/677376, passes after. NOT touched: overlay_toolchain/include/psx_video_timing.h and interrupts.h are tracked copies that were already out of sync with runtime/include in 45 of 156 headers; they still hold the old constants and need the project's release sync.

Measurement (native PSX_BIOS_HLE=0 vs stock Beetle, anchored at each side's first SIO0, --span 2584331764): vblank 4578 vs 4565 events, max drift +7,484,337 (growing 1,641/frame) BEFORE; 4564 vs 4565 events, max |drift| 21,029 AFTER (+266 at frame 0, -15,951 at the last frame, bounded). timer2 max drift 75,670 -> 48,494. Native gaps: 566,122 in 2980 of 4563, the rest 565,163-569,030 (cause not examined). Beetle gaps 566,121 x3098, 566,122 x1465, mean 566,119.4 including one 557,512. The remaining gap in the mean is fractional (we use 566,122 whole; Beetle ~566,121.3), about 0.7 cycle per frame.

Other long-window rows moved because CD timing (TASK-011) landed first: dma first-over-2M drift #233 +2,030,634 max +22,571,345; sio0 #11346 +2,260,775 max +125,667,776 (before TASK-011: dma +72,434,931, sio0 +132,796,968). Those belong to TASK-011's residual, not this task.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
The NTSC and PAL frame periods now come from the real non-interlaced vertical rates in psx-spx GPU Timings (59.826 Hz and 49.761 Hz): 566,122 and 680,629 cycles instead of the round 60/50 Hz 564,480 and 677,376. They are defined once in psx_video_timing.h; cdrom.c and sio.c use that definition and the HBlank clock is recomputed (2152 NTSC, 2167 PAL, under one cycle per line truncation loss). A unit test written first (failed 4/4 against the old constants) and the updated psx_video_timing_test pass. Against stock Beetle over 2,584,331,764 post-anchor cycles the vblank max drift fell from +7,484,337 (growing 1,641 per frame) to -21,029 and bounded. PAL is not oracle-verified; the tracked overlay_toolchain header copies were not synced.
<!-- SECTION:FINAL_SUMMARY:END -->
