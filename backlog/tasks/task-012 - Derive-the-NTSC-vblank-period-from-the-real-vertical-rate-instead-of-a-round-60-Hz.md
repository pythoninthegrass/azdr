---
id: TASK-012
title: >-
  Derive the NTSC vblank period from the real vertical rate instead of a round
  60 Hz
status: To Do
assignee: []
created_date: '2026-10-15 07:17'
updated_date: '2026-10-15 07:26'
labels: []
dependencies:
  - TASK-014
priority: high
ordinal: 12000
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
- [ ] #1 PSX_VBLANK_CYCLES_NTSC (and the PAL equivalent) is derived from the video standard's real vertical rate rather than a round 60 Hz / 50 Hz divisor, with the derivation and its psx-spx grounding recorded in the header or docs
- [ ] #2 Every other site that hardcodes or restates the frame-period constant is updated to use the single definition: runtime/src/interrupts.c, runtime/src/cdrom.c, and the literal 564480 in runtime/src/sio.c
- [ ] #3 The scanline-period derivation in psx_video_timing.h (documented as NTSC 564480 / 263) is recomputed from the new frame period and its truncation behaviour re-checked
- [ ] #4 A unit test written before the change asserts the NTSC frame period matches the derived real vertical rate within a stated tolerance, fails against the current 564480 constant, and passes after
- [ ] #5 Re-running the TASK-006 long-window aligned comparison against psx-beetle (anchored at each side's first SIO0 event) shows the vblank drift reduced from its measured 7,484,337 cycles over ~4565 frames to within a stated residual, with before/after numbers recorded
- [ ] #6 psxrecomp docs/internal/ACCURACY_BURNDOWN.md records the frame-period item under the cycle axis with its before/after measurements
<!-- AC:END -->
