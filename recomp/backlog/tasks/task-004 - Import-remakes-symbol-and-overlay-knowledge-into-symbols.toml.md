---
id: TASK-004
title: Import remake's symbol and overlay knowledge into symbols.toml
status: Done
assignee:
  - pythoninthegrass
created_date: '2026-10-14 18:27'
updated_date: '2026-10-14 20:02'
labels: []
milestone: m-0
dependencies: []
references:
  - ../azure-dreams-remake/tools/splat/symbol_addrs.txt
  - ../azure-dreams-remake/tools/r2/overlays.json
  - psxrecomp/docs/SYMBOLS.md
  - psxrecomp/tools/new_project_layout/sync_symbols.py
modified_files:
  - symbols.toml
  - psx_symbols.h
priority: low
ordinal: 4000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
~/git/azure-dreams-remake has months of radare2/splat analysis that psxrecomp's seed scan (823 JAL-target addresses, no names) doesn't carry. Port the named functions from tools/splat/symbol_addrs.txt (about 16 entries, e.g. psx_startup=0x80033930, game_main_loop=0x8003C9F8, plus the CD-queue functions) and the 34 symbols in tools/r2/overlays.json (CD functions and PsyQ candidates like LoadImage=0x800672d8, rand=0x80069ef8) into ~/git/azure_dreams/symbols.toml as [[func]] entries (pc, name, emit, status, note per psxrecomp/docs/SYMBOLS.md:9-17). Then run 'python3 tools/new_project_layout/sync_symbols.py' from the azure_dreams root to regenerate psx_symbols.h. Note this only produces PSX_FN_* header macros for human/debugger readability right now -- codegen does not consume symbols.toml names yet (SYMBOLS.md:29-34) -- so this task is purely a readability/debugging aid, not a functional change, and has no dependency on the boot-stall fix.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 symbols.toml contains [[func]] entries for every named address in symbol_addrs.txt and overlays.json, with status set to the confidence level recorded in the source file (confirmed/partial/candidate)
- [x] #2 tools/new_project_layout/sync_symbols.py --check reports no drift after regenerating psx_symbols.h
- [x] #3 Addresses that collide between the two source files are reconciled (same name, or a note explaining the discrepancy), not silently overwritten
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Source data confirmed:
   - symbol_addrs.txt: 19 named entries (splat comments use confidence tags: confirmed-local, inferred-local, identified-local-sdk, confirmed-runtime-capture).
   - overlays.json top-level "symbols" array: 34 entries (confidence tags: confirmed-local, inferred-local, identified-local-sdk, external-candidate, candidate). This is the array the task references, not the per-overlay entry_points/high_value_paths (those are overlay-structure metadata, out of scope).
2. Map source confidence tags to the toml status vocabulary requested in AC#1 (confirmed/partial/candidate):
   - confirmed-local, identified-local-sdk, confirmed-runtime-capture -> confirmed
   - inferred-local -> partial
   - external-candidate, candidate -> candidate
   (Existing entries using the SYMBOLS.md guessed/hot vocabulary are left alone; new entries use the task-specified vocabulary since the toml schema's status field is a free string, not an enum, per tools/sync_symbols.py.)
3. Reconcile collisions (AC#3):
   - 0x80041284 execute_cd_read_descriptor: symbol_addrs.txt says confirmed-local, overlays.json says inferred-local. Keep status=confirmed (richer local evidence), note records the overlays.json conflict.
   - 0x80069ef8: symbol_addrs.txt names it rand_bios_stub (confirmed-runtime-capture), overlays.json names the same address PsyQ_rand_external_candidate (external-candidate). Keep name rand_bios_stub/status=confirmed, note records the overlays.json alias.
   - 0x80033930: existing symbols.toml already has this address as "BootEntry"/status=guessed. symbol_addrs.txt calls it psx_startup/confirmed-local. Rename to psx_startup (richer name), status=confirmed, note preserves "AKA BootEntry". Verified func_80033930 alias isn't referenced by name elsewhere in generated code (only via raw address), so the rename is safe.
   - All other matching addresses between the two files share the same name/confidence already -- no note needed beyond normal status mapping.
4. Append all ~52 new [[func]] entries (19 + 34 - 5 duplicates reconciled into single entries - 1 existing-entry merge) to symbols.toml, keeping pc ascending order for readability, emit=false for all (per SYMBOLS.md, emit stays false until AOT-safe; none of this is runtime-verified enough to flip).
5. Run `python3 tools/sync_symbols.py` from azure_dreams root, then `python3 tools/sync_symbols.py --check` to confirm no drift (AC#2).
6. Verify name identifiers all match the script's C-identifier regex (they do on inspection) and no duplicate pc values remain in the file.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Verified via `python3 -c "import tomllib; ..."`: 48 func entries, 0 duplicate pcs, 0 duplicate names.

Ran sync_symbols.py --check from both tools/sync_symbols.py and psxrecomp/tools/new_project_layout/sync_symbols.py (identical scripts) -- both report no drift.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Ported all named addresses from azure-dreams-remake's symbol_addrs.txt (19 entries) and overlays.json's top-level `symbols` array (34 entries) into symbols.toml as [[func]] entries, reconciling 5 addresses the two sources both named (3 clean duplicates, 2 real conflicts) plus one address (0x80033930) that collided with the project's own pre-existing BootEntry seed entry.

- Mapped source confidence tags to a confirmed/partial/candidate status vocabulary (confirmed-local|identified-local-sdk|confirmed-runtime-capture -> confirmed, inferred-local -> partial, external-candidate|candidate -> candidate) per AC#1. The toml status field is a free string (not an enum) so this coexists with the pre-existing guessed/hot vocabulary from SYMBOLS.md.
- Reconciled collisions per AC#3: 0x80041284 (execute_cd_read_descriptor, confirmed vs overlays.json's inferred -- kept confirmed, noted the conflict), 0x80069ef8 (symbol_addrs.txt's rand_bios_stub vs overlays.json's PsyQ_rand_external_candidate at the same address -- kept rand_bios_stub, noted the alias), and 0x80033930 (renamed the existing guessed-status BootEntry to psx_startup/confirmed per symbol_addrs.txt, keeping "AKA BootEntry" in the note; confirmed no generated code references PSX_FN_BootEntry by name, only the raw func_80033930 alias, so the rename is safe).
- Entries that are data (jump tables, pointer arrays, byte flags) rather than functions are still filed as [[func]] since that's the toml's only entry shape and this is header-macro-only (no codegen impact); their notes flag them as data, not functions.
- symbols.toml now has 48 [[func]] entries (0 duplicate pcs, 0 duplicate names, verified with a tomllib parse). Ran `python3 tools/sync_symbols.py` to regenerate psx_symbols.h, then `--check` via both tools/sync_symbols.py and psxrecomp/tools/new_project_layout/sync_symbols.py (identical files) -- both report no drift.
- No functional/codegen change: psxrecomp doesn't consume symbols.toml names yet, this is purely a readability/debugging aid (PSX_FN_* header macros).
<!-- SECTION:FINAL_SUMMARY:END -->
