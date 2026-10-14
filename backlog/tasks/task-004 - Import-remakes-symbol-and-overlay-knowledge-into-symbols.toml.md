---
id: TASK-004
title: Import remake's symbol and overlay knowledge into symbols.toml
status: To Do
assignee: []
created_date: '2026-10-14 18:27'
labels: []
milestone: m-0
dependencies: []
references:
  - ../azure-dreams-remake/tools/splat/symbol_addrs.txt
  - ../azure-dreams-remake/tools/r2/overlays.json
  - psxrecomp/docs/SYMBOLS.md
  - psxrecomp/tools/new_project_layout/sync_symbols.py
priority: low
ordinal: 4000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
~/git/azure-dreams-remake has months of radare2/splat analysis that psxrecomp's seed scan (823 JAL-target addresses, no names) doesn't carry. Port the named functions from tools/splat/symbol_addrs.txt (about 16 entries, e.g. psx_startup=0x80033930, game_main_loop=0x8003C9F8, plus the CD-queue functions) and the 34 symbols in tools/r2/overlays.json (CD functions and PsyQ candidates like LoadImage=0x800672d8, rand=0x80069ef8) into ~/git/azure_dreams/symbols.toml as [[func]] entries (pc, name, emit, status, note per psxrecomp/docs/SYMBOLS.md:9-17). Then run 'python3 tools/new_project_layout/sync_symbols.py' from the azure_dreams root to regenerate psx_symbols.h. Note this only produces PSX_FN_* header macros for human/debugger readability right now -- codegen does not consume symbols.toml names yet (SYMBOLS.md:29-34) -- so this task is purely a readability/debugging aid, not a functional change, and has no dependency on the boot-stall fix.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 symbols.toml contains [[func]] entries for every named address in symbol_addrs.txt and overlays.json, with status set to the confidence level recorded in the source file (confirmed/partial/candidate)
- [ ] #2 tools/new_project_layout/sync_symbols.py --check reports no drift after regenerating psx_symbols.h
- [ ] #3 Addresses that collide between the two source files are reconciled (same name, or a note explaining the discrepancy), not silently overwritten
<!-- AC:END -->
