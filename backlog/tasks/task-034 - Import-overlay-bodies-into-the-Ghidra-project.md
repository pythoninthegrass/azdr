---
id: TASK-034
title: Import overlay bodies into the Ghidra project
status: To Do
assignee: []
created_date: '2026-10-16 04:53'
labels: []
dependencies:
  - TASK-033
ordinal: 37000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-033 imported only the boot EXE plus a RAM-sized memory map into the persistent Ghidra project at `ghidra/projects/AzureDreams.gpr`. It does not import the captured overlay bodies recorded in `overlay_captures.json` (per-capture `load_addr`, `size`, base64 bytes; schema "psxrecomp overlay capture v3"), so static analysis currently can't see code that only exists in a swapped-in overlay.

This task adds the overlay bodies as additional Ghidra memory blocks (likely Ghidra's overlay-block feature, since multiple overlays can share the same load address at different times) and extends `scripts/ghidra_labels.py`/`ghidra/scripts/ApplyLabels.java` to label functions inside them, so `task re:disasm`/`task re:decompile` work for overlay code the same way they already work for resident code.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Overlay bodies from overlay_captures.json are loaded into the persistent Ghidra project as distinct, addressable blocks
- [ ] #2 A function known to live only in a captured overlay body can be disassembled and decompiled through the existing task re:disasm/task re:decompile commands
- [ ] #3 The approach handles multiple overlays sharing the same load address without one clobbering another's analysis
- [ ] #4 docs/development.md documents how overlay import works and its limits
<!-- AC:END -->
