---
id: TASK-006
title: 'Verify and close: boots to title screen under both BIOS backends'
status: In Progress
assignee:
  - '@Claude'
created_date: '2026-10-14 18:27'
updated_date: '2026-10-15 00:45'
labels: []
milestone: m-0
dependencies:
  - TASK-002
  - TASK-003
references:
  - psxrecomp/CLAUDE.md
  - psxrecomp/docs/BIOS_SELECTION.md
priority: high
ordinal: 6000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Closing task for the Static Recompilation Bring-Up milestone. Once task-002's boot-display stall is fixed, confirm end-to-end that psx-runtime reaches the Konami/publisher logo and the Azure Dreams title screen -- not just that GP1 writes resume, per psxrecomp/CLAUDE.md Rule 5 (no partial milestones: 'the pixels appear on screen, or the phase is not done'). Verify under both linked BIOS backends (OpenBIOS default, and the retail SCPH1001 backend via game.toml [runtime] openbios = false or an explicit --bios flag), each captured with the TCP debug server's screenshot command, not a visual guess. Cross-check the reached state against psx-beetle (task-003) at the same point using tools/parity_diff.py / tools/devtrace_diff.py to confirm the recompiled runtime and the oracle agree up to that point, not merely that both show something on screen.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 A debug-server screenshot taken under OpenBIOS shows the Konami logo or the Azure Dreams title screen (saved under this task's notes or backlog/docs for the record)
- [x] #2 The same screenshot is captured under the SCPH1001 retail backend
- [ ] #3 tools/parity_diff.py (or devtrace_diff.py) against psx-beetle shows no unexplained divergence up to the title screen
- [ ] #4 Milestone 'Static Recompilation Bring-Up' acceptance criteria are all checked and the milestone is marked complete
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Advance the unavailable pinned psxrecomp submodule to the user-approved available local revision aaf9db01 and configure host-compatible debug-tool builds.
2. Launch independent OpenBIOS psx-runtime and psx-beetle processes, capture a TCP-debug screenshot at the Konami logo or Azure Dreams title screen, and compare traces through that point.
3. Launch psx-runtime with the linked SCPH1001 retail backend and capture the equivalent TCP-debug screenshot.
4. Preserve the evidence in Backlog documentation, verify acceptance criteria, and update the Static Recompilation Bring-Up milestone status.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-10-14: Began TASK-006. Prerequisites TASK-002 and TASK-003 are marked Done. Awaiting approval of the execution plan before interacting with runtime processes or modifying files.

2026-10-14: Verification is blocked before runtime launch. The checked-in psxrecomp gitlink is 108d135ed1960d25a54c22849913b9ee0bb7abd5, but the configured local remote /Users/lance/git/psxrecomp does not contain that object; `git fsck` found no recoverable copy. The existing build-release/Azure_Dreams also cannot run on this host: it was built for macOS 27 and requires /opt/homebrew/opt/openssl@4/lib/libcrypto.4.dylib, which is absent. Consequently neither the required native process nor the Beetle oracle can be launched/captured from this worktree. A rebuild requires explicitly advancing the submodule to an available revision (current local HEAD aaf9db01) or restoring the missing pinned revision, then configuring compatible build artifacts.

2026-10-14: User approved advancing the unavailable psxrecomp gitlink to available local revision aaf9db01 and rebuilding host-compatible artifacts. The execution plan was revised accordingly before recovery work.

2026-10-14: Fresh OpenBIOS verification recovered successfully: configured build-verify with PSX_DEBUG_TOOLS=ON and PSX_REWIND=OFF (the latter is required because the optional rbengine submodule is absent), then built psx-runtime. TCP `bios_info` reports OPENBIOS, bundled=1, SHA-256 fabe498f..., loaded image match=1. Screenshot evidence: build-verify/openbios-title-final.png (SHA-256 6225eb1e...), showing the Azure Dreams title screen.

Oracle recovery blocker: built the required patched Beetle static library successfully at /Users/lance/dev/beetle-psx (upstream 5759277b plus all seven documented hook patches). Configuring psxrecomp/runtime/build-beetle then fails in the test-registration guard because recompiler/tests/test_bios_emitter_stamp.py is unregistered in the approved aaf9db01 source. TASK-003 says this exact one-line CMake registration was fixed, but that fix is not present in the current available framework revision. Need approval before modifying framework CMake to restore the documented registration.

2026-10-14: User approved the CMake registration. Added add_test(bios_emitter_stamp) for psxrecomp/tests/test_bios_emitter_stamp.py in psxrecomp/recompiler/CMakeLists.txt (uncommitted in the submodule working tree). The test passes when run directly (4 tests OK). build-beetle then configured and psx-beetle built.

OpenBIOS run: psx-runtime (build-verify/Azure_Dreams, headless, software renderer) shows the Azure Dreams title screen via TCP screenshot. psx-beetle (OpenBIOS + disc/azure-dreams.cue, port 4380) was in the intro cinematic at the same wall-clock time, so the two are not at the same guest point.

AC#3 NOT met. parity_diff (16384-row ring, tails only, totals 5.9M vs 3.6M) reports a match but the window is not aligned to a common point, so it is not evidence. devtrace_diff with both rings armed from boot reports divergence at ordinal #0 for vblank (cycle delta +11.3M), dma (+4.6M), timer2 (-195M) and sio0 (-196M); cdrom is suppressed as a KNOWN divergence. Not yet explained. Likely cause is the sources starting at different guest points or event counts differing by run length, but this is unverified. Next: freeze both at an identical guest-cycle or frame trigger before diffing, then analyse the first real divergence.

AC#2 (SCPH1001 screenshot) not started.

2026-10-14: Boot-aligned devtrace_diff (both processes launched with PSX_DEVTRACE=1, OpenBIOS, disc/azure-dreams.cue, window cycle 0..60M). AC#3 still NOT met. Findings:

1. Tool discrepancy, not a guest divergence: native logs every psx_irq_raise() call, not only rising edges as device_trace.h documents. VBlank is raised twice per frame at the same cycle (interrupts.c fire_vblank_edge, then gpu_vblank_tick via gpu.c), so native shows 212 vblank events against Beetle's 108 for the same frame range. The second raise leaves I_STAT unchanged. Fixing it requires a change in psxrecomp/runtime/src/interrupts.c (not yet approved).
2. Beetle logs 3 vblank events at cycle 0/frame 1 (boot artifact) and uses a ~565031-cycle frame (59.94 Hz) against native's 564480 (60 Hz), so cycle deltas grow by ~550 cycles per frame.
3. Unexplained: native issues a DMA IRQ every ~1.6M cycles from cycle 8.19M (151 events through 60M) and 247 CD IRQs; Beetle has 2 DMA events (first at 11.86M, then 18.07M) and 18 CD IRQs over the same window. The first CD IRQ is at 5.02M native vs 5.64M Beetle. The CD-controller version difference (KNOWN, suppressed) explains some CD timing differences but not the absence of the periodic DMA stream on Beetle. Either Beetle's disc read is slower or stalled, or the two are in different boot phases under OpenBIOS. Unverified.

Next proposals: (a) fix the double-raise logging in native; (b) compare under SCPH1001 on both sides, since Beetle is only validated against the retail BIOS and OpenBIOS may behave differently there.

2026-10-14: Double-raise logging fixed in psxrecomp (device_trace_note_raise logs only I_STAT rising edges; psx_irq_raise calls it; test tests/test_device_trace_edge.c registered as device_trace_edge_test, failed to build before the change, passes after). Uncommitted in the submodule.

SCPH1001 retail backend: the dump was at disc/SCPH1001.BIN (SHA-1 10155d8d6e6e832d6ea66db9bc098321fb5e8ebf; an earlier note in this session wrongly said it was absent, the search had skipped gitignored files). Copied to psxrecomp/bios/SCPH1001.BIN (gitignored), regenerated with tools/regen_bios.sh using a fresh recompiler build (emitted=1309, interpreted=1, skipped=1: 0xBFC02324 top-level opcode 0x11 not implemented), reconfigured and rebuilt build-verify; both backends are linked. TCP bios_info reports image_id SCPH-1001, crc32 37157331, bundled=0.

AC#2 met: with --bios disc/SCPH1001.BIN, the TCP screenshot after skipping the opening cinematic with one Start press shows the Azure Dreams title screen: build-verify/scph1001-title.png (SHA-256 e0f16198ef74a5ea5c1b3233541c560a70deecdf8f9e53219fb869acb16983e4). Under SCPH1001 the game plays its opening cinematic for several minutes before the title; it was captured mid-cinematic first. The Konami logo was not captured.

AC#3 still open. SCPH1001 devtrace_diff (both from boot, window 0..100M cycles) after the edge fix: native shows only 39 vblank events (frame 0, 26, then from frame 140) because I_STAT bit 0 stays pending and unacknowledged for frames 1-139; Beetle shows an edge every frame from frame 2. Native also shows 349 timer2 and 2514 sio0 events from cycle 80M where Beetle shows none, and 202 DMA and 227 CD events against Beetle's 2 and 18 (CD version difference is KNOWN). Beetle appears to be at a different point in the game (intro cinematic, different scene to native at the same wall-clock time). Hypothesis, unverified: Beetle's BIOS acknowledges I_STAT bit 0 each frame while native's does not until frame ~140. Next step is an I_STAT/I_MASK (0x1F801070/74) write trace on both ports to find who acks vblank.

2026-10-14: Added a 'Searching gitignored files' section to AGENTS.md: use rg --no-ignore (fd -I) because BIOS dumps, generated sources and build output are gitignored and a default search reports them as missing (this caused the false 'SCPH1001 dump absent' note above). Committed locally: submodule psxrecomp gets the bios_emitter_stamp test registration and the device-trace rising-edge fix with its test; the parent repo gets the AGENTS.md change, the psxrecomp gitlink bump and this task file. Task remains In Progress: AC#1 and AC#2 are checked, AC#3 (no unexplained divergence against psx-beetle) and AC#4 are open, next step is the I_STAT/I_MASK write trace on both ports.
<!-- SECTION:NOTES:END -->
