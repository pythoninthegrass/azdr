---
id: TASK-002
title: Diagnose the boot-display stall (GP1 display never enabled)
status: To Do
assignee: []
created_date: '2026-10-14 18:26'
labels: []
milestone: m-0
dependencies: []
references:
  - generated/SLUS_006.14_dispatch.c
  - psxrecomp/docs/TCP_COMMANDS.md
  - psxrecomp/tools/stall_report.py
  - psxrecomp/CLAUDE.md
priority: high
ordinal: 2000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
psx-runtime boots Azure Dreams (SLUS-00614) on OpenBIOS (bios_backend=LLE recompiled BIOS, bios_boot=HLE shell skip, kernel calls stay LLE) and keeps running indefinitely — the frame counter climbs normally via VBlank (observed 2736 -> 3411 -> 4011 over ~20s of wall time) and the TCP debug server stays responsive the whole time — but GP1's display-enable bit is never set. gpu_state's disabled field stays 1 and gp0_writes is frozen at exactly 682 across more than a thousand frames; gpustat toggled between 0xD6800000 and 0x56800000 between two samples without gp0_writes moving, meaning no new primitives or display-control writes are landing. get_registers shows cop0_epc alternating between 0x8005FE58 and 0x800620DC across samples (two distinct execution points, not a hard freeze), cop0_sr=0x40000401/0x40000404 (interrupts enabled, kernel mode), i_mask=0x0000004D. No FATAL/stub/abort/unsupported-opcode lines appear in the runtime's stdout log. This is a genuine bring-up bug, not a scaffolding issue -- the scaffold, generate and build steps all completed cleanly (5076 functions recompiled from SLUS_006.14, both BIOS backends linked, binary boots and the debug server answers ping/get_registers/gpu_state/pad_status immediately). Investigate using the TCP debug server (must build with -DPSX_DEBUG_TOOLS=ON; Release defaults it OFF per runtime.cmake:78-90): gp1_dump (always-on ring of GP1 display-control writes -- check whether display-enable was ever written and what wrote the GP1 state last), wtrace_boot_* (needs PSX_WTRACE_BOOT_RANGES set before boot to capture writes from instruction zero), fntrace_arm/fntrace_dump on both backends to see what function is actually looping, cdrom_trace_dump/cdrom_trace_clear to check whether the boot sequence is blocked on a CD-ROM response, irq_state/dma_state/mmio_dump, and tools/stall_report.py --port 4370 run --secs N to quantify interpreter-fallback time vs native execution. Cross-check against SCPH1001 (not just OpenBIOS) and, once available, against the psx-beetle oracle (see the sibling task for building it) using tools/parity_diff.py and tools/devtrace_diff.py to find the first point the recompiled runtime diverges from real BIOS/game behavior.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 gp1_dump (or equivalent trace) identifies the last GP1 write the guest actually made, or confirms none happened post-boot
- [ ] #2 fntrace identifies the function/address the CPU is spending its time in once gp0_writes stops advancing
- [ ] #3 Root cause is documented: either a missing/incorrect MMIO handler, a missing interrupt delivery, an overlay/CD-ROM read that never completes, or a genuine recompiler semantic bug -- not asserted without a cited trace
- [ ] #4 Fix applied at the faithful-core level (recompiler or hardware-simulation fix), never a game.toml patch or per-title hack, per psxrecomp/CLAUDE.md Rule -1
- [ ] #5 psx-runtime reaches a point where gp0_writes/gp1_dump show new display-control activity (display enabled) under OpenBIOS
<!-- AC:END -->
