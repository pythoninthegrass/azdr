---
id: TASK-002
title: Diagnose the boot-display stall (GP1 display never enabled)
status: Done
assignee:
  - Claude
created_date: '2026-10-14 18:26'
updated_date: '2026-10-14 19:30'
labels: []
milestone: m-0
dependencies: []
references:
  - generated/SLUS_006.14_dispatch.c
  - psxrecomp/docs/TCP_COMMANDS.md
  - psxrecomp/tools/stall_report.py
  - psxrecomp/CLAUDE.md
modified_files:
  - psxrecomp/runtime/src/cdrom.c
priority: high
ordinal: 2000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
psx-runtime boots Azure Dreams (SLUS-00614) on OpenBIOS (bios_backend=LLE recompiled BIOS, bios_boot=HLE shell skip, kernel calls stay LLE) and keeps running indefinitely — the frame counter climbs normally via VBlank (observed 2736 -> 3411 -> 4011 over ~20s of wall time) and the TCP debug server stays responsive the whole time — but GP1's display-enable bit is never set. gpu_state's disabled field stays 1 and gp0_writes is frozen at exactly 682 across more than a thousand frames; gpustat toggled between 0xD6800000 and 0x56800000 between two samples without gp0_writes moving, meaning no new primitives or display-control writes are landing. get_registers shows cop0_epc alternating between 0x8005FE58 and 0x800620DC across samples (two distinct execution points, not a hard freeze), cop0_sr=0x40000401/0x40000404 (interrupts enabled, kernel mode), i_mask=0x0000004D. No FATAL/stub/abort/unsupported-opcode lines appear in the runtime's stdout log. This is a genuine bring-up bug, not a scaffolding issue -- the scaffold, generate and build steps all completed cleanly (5076 functions recompiled from SLUS_006.14, both BIOS backends linked, binary boots and the debug server answers ping/get_registers/gpu_state/pad_status immediately). Investigate using the TCP debug server (must build with -DPSX_DEBUG_TOOLS=ON; Release defaults it OFF per runtime.cmake:78-90): gp1_dump (always-on ring of GP1 display-control writes -- check whether display-enable was ever written and what wrote the GP1 state last), wtrace_boot_* (needs PSX_WTRACE_BOOT_RANGES set before boot to capture writes from instruction zero), fntrace_arm/fntrace_dump on both backends to see what function is actually looping, cdrom_trace_dump/cdrom_trace_clear to check whether the boot sequence is blocked on a CD-ROM response, irq_state/dma_state/mmio_dump, and tools/stall_report.py --port 4370 run --secs N to quantify interpreter-fallback time vs native execution. Cross-check against SCPH1001 (not just OpenBIOS) and, once available, against the psx-beetle oracle (see the sibling task for building it) using tools/parity_diff.py and tools/devtrace_diff.py to find the first point the recompiled runtime diverges from real BIOS/game behavior.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 gp1_dump (or equivalent trace) identifies the last GP1 write the guest actually made, or confirms none happened post-boot
- [x] #2 fntrace identifies the function/address the CPU is spending its time in once gp0_writes stops advancing
- [x] #3 Root cause is documented: either a missing/incorrect MMIO handler, a missing interrupt delivery, an overlay/CD-ROM read that never completes, or a genuine recompiler semantic bug -- not asserted without a cited trace
- [x] #4 Fix applied at the faithful-core level (recompiler or hardware-simulation fix), never a game.toml patch or per-title hack, per psxrecomp/CLAUDE.md Rule -1
- [x] #5 psx-runtime reaches a point where gp0_writes/gp1_dump show new display-control activity (display enabled) under OpenBIOS
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Connect to the already-running psx-runtime (build-release/Azure_Dreams, PSX_DEBUG_TOOLS=ON, port 4370) via tools/debug_client.py rather than rebuilding.
2. gp1_dump: confirm the exact GP1 write history (AC#1).
3. cdrom_trace_dump + repeated sampling: find what the CPU is actually doing while gp0_writes is frozen (AC#2), corroborate with fntrace_arm on the suspected hot function.
4. Trace the hot loop back to its root cause in runtime/src/cdrom.c (AC#3), citing git blame for provenance.
5. Confirm with the user before editing shared hardware-sim code (runtime/src/cdrom.c) since the current behavior was deliberately added for another title (GT1) and Rule -1 says the faithful fix wins even if it regresses that title -- this is exactly the kind of cross-title tradeoff that warrants a heads-up, not just a silent revert.
6. Apply the faithful-core fix, rebuild, re-run, and confirm GP1 display-enable / gp0_writes advance past frame 427 (AC#5).
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Live investigation against the already-built build-release/Azure_Dreams (PSX_DEBUG_TOOLS=ON) running on port 4370 -- no rebuild needed to reproduce.

AC#1 (gp1_dump): total=20 GP1 writes ever, last at frame 427: seq15 GP1(03h)=0x03000001 (display DISABLE, bit0=1) immediately followed by seq16-19 (0x10000003/04/05 GPU-info reads, 0x04000002 DMA-dir). No GP1(03h) enable write after that. gpu_state confirms disabled=1, gp0_writes frozen at 682 indefinitely (checked at frame ~7851 and again at ~23760+).

AC#2 (hot loop): cdrom_trace_dump shows CDROM command stream still running at >50k iterations/sec at frame 18500+ (total count climbing from ~12.1M to ~16.2M in 3 wall-seconds), pending_cmd pinned at 0x15 (SeekL), stat pinned at 0x22 (CDSTAT_MOTOR|CDSTAT_READ), sector_pos/sector_avail never changing. fntrace_arm on func_80062050 (the SeekL-issuing routine) captured 3056 calls in ~1s, ALL from the same ra=0x80061F70 with identical a0-a3/sp, and ALL still tagged frame 23760 -- i.e. thousands of synchronous re-issues of SeekL within a single video frame, never advancing to ReadN. This is the CPU activity masking the 'not a hard freeze' cop0_epc alternation noted in the task description.

AC#3 (root cause): runtime/src/cdrom.c process_pending(), case 0x15/0x16 (SeekL/SeekP complete), line ~2590: `stat_reg |= CDSTAT_READ; /* PSX-CD-003: GT1 waits for READ after seek */`. This unconditionally leaves the CDSTAT_READ bit set after every seek completes, forever (nothing ever clears it absent an actual ReadN/ReadS/Stop/Pause). Standard PSX CD driver idiom (and what Azure Dreams' wrapper around func_80062050/func_80061958 is doing) is to poll-wait after SeekL until stat has NEITHER CdlStatSeek NOR CdlStatRead set, then issue the real read command. Because CDSTAT_READ never clears, that wait condition never becomes true, so the driver's retry/timeout path just re-issues SeekL indefinitely -- exactly the observed loop. Introduced by commit 2795b5a0 'runtime: set READ status after seek complete (PSX-CD-003)' (cherry-picked twice from elsewhere in the ecosystem), with no cited oracle/psx-spx/hardware justification in the commit message or anywhere else in the tree (grepped, only the one call site exists). This is a per-title (GT1) behavioral patch living in shared hardware-sim code (runtime/src/cdrom.c), which CLAUDE.md Rule -1 identifies as exactly the forbidden pattern when it conflicts with another title's correct behavior.

Not yet done: applying the fix (removing/correcting the PSX-CD-003 line) and rebuilding/re-verifying AC#5, pending a go-ahead since it reverts a deliberate GT1-motivated change in code shared across titles.

User confirmed the approach (remove the GT1 hack, faithful-core fix) over the alternatives (investigate GT1 first / document only). Applied the one-line fix, rebuilt `Azure_Dreams` in build-release via `ninja Azure_Dreams` (only cdrom.c.o recompiled + relink), relaunched, and reverified live:
- gpu_state: disabled=0 (was 1), gp0_writes climbing (4.6M -> 16.7M over 15s, was frozen at 682)
- gp1_dump: total=9098 GP1 writes (was 20, last at frame 427) with no re-disable
- screenshot command confirms actual rendered frame: intro narration screen with text and art ('They come seeking the golden hoards hidden in the tower.') -- pixels on screen per CLAUDE.md Rule #5, not just register state.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Root cause: `runtime/src/cdrom.c`'s SeekL/SeekP completion handler (`process_pending()`, case 0x15/0x16) unconditionally forced `CDSTAT_READ` on after every seek, via a one-line patch added in commit 2795b5a0 ('PSX-CD-003: GT1 waits for READ after seek', cherry-picked twice from elsewhere in the ecosystem, uncited anywhere). Because nothing else in the CD state machine ever clears that bit absent an actual ReadN/ReadS/Stop/Pause, it stayed set forever after the first seek. Azure Dreams' CD driver wrapper (around func_80062050/func_80061958) polls after issuing CdlSeekL until status has neither CdlStatSeek nor CdlStatRead set before proceeding to the real read -- the standard PSX idiom -- so that wait condition never became true, and the driver spun re-issuing SeekL indefinitely (measured: 3056 identical re-issues/sec from the same caller, same args, same video frame). This masked itself as GP1 display-enable never happening, since the game never got past its CD-seek-wait to reach the point where it draws and enables display.

Diagnosis method: live TCP debug server against the existing build-release/Azure_Dreams build (PSX_DEBUG_TOOLS=ON already set), no rebuild needed to reproduce. `gp1_dump` showed the last GP1 write was an explicit display-disable at frame 427 with nothing after. `cdrom_trace_dump` sampled 3 seconds apart showed the CDROM command stream still running at >50k iterations/sec with `pending_cmd` pinned at 0x15 and `stat` pinned at 0x22, sector position never advancing. `fntrace_arm` on the SeekL-issuing function corroborated with a cited call-site trace (same ra, same args, same frame, thousands of synchronous calls).

Fix (runtime/src/cdrom.c, faithful-core / shared hardware-sim code, not a game.toml or per-title patch): SeekL/SeekP completion now clears both CDSTAT_SEEK and CDSTAT_READ, matching standard PSX CD status idiom, instead of forcing READ on. This is a cross-title behavior change -- user confirmed proceeding with the faithful fix per CLAUDE.md Rule -1 even though it reverts a GT1-motivated patch; GT1 is expected to be regenerated/re-addressed separately if it regresses.

Verification: rebuilt via `ninja Azure_Dreams`, relaunched, and confirmed via gpu_state (disabled: 1->0, gp0_writes frozen->climbing), gp1_dump (20->9098+ writes, no re-disable), and a `screenshot` capture showing the actual rendered intro narration frame.

Follow-up (not in scope here, flagging for user): GT1's own task/build should be checked for regression from this revert once its tooling is available.
<!-- SECTION:FINAL_SUMMARY:END -->
