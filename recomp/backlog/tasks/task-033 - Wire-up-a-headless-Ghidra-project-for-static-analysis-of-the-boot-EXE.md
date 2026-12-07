---
id: TASK-033
title: Wire up a headless Ghidra project for static analysis of the boot EXE
status: Done
assignee: []
created_date: '2026-10-16 04:52'
updated_date: '2026-10-16 04:53'
labels: []
dependencies: []
ordinal: 36000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Static analysis of resident main-program code has been a dead end: `psxrecomp/tools/overlay_xref.py` only indexes captured overlay bodies, so a question about always-resident code (the common case, e.g. TASK-018's stalled AC#4 investigation into the house/street movement wall) can't be answered statically at all in this repo. `~/git/dope_wars` already has a working headless-Ghidra setup (`tools/re/ghidra/*.java` driven by `taskfiles/re.yml`) for its Delphi/x86 target; this ports the same approach to our PS1 MIPS target (`disc/SLUS_006.14`) so the game's resident code is queryable the same way.

Scope is deliberately narrow: import the boot EXE plus a RAM-sized memory map (so references outside the EXE's own text range still resolve) into a single persistent, gitignored Ghidra project that both headless tasks and the GUI (or a future Ghidra MCP server) can use. Importing the captured overlay bodies as additional overlay blocks is explicitly out of scope here — track it separately.

Labels/functions seed from this repo's own `symbols.toml` and `seeds/ghidra_funcs.txt` (not from `psxrecomp-analyze --emit-ghidra`, which isn't built and emits a Jython script rather than the Python used elsewhere here).
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 A `task re:import` (or equivalent) command creates a persistent, gitignored Ghidra project from `disc/SLUS_006.14`, with the boot EXE's declared load address/size/entry point and a RAM-sized memory map covering addresses outside the EXE's own text range
- [x] #2 Labels and functions in the imported project come from `symbols.toml` and `seeds/ghidra_funcs.txt`, re-derivable by a committed script rather than hand-maintained
- [x] #3 A query command can print the disassembly of a function given its address, and another can print its decompiled C, both working for an address in resident (non-overlay) code
- [x] #4 Global data accessed through gp-relative addressing decompiles to resolved addresses, not raw gp+offset expressions
- [x] #5 The Ghidra project can also be opened in the Ghidra GUI without re-importing
- [x] #6 Running a headless query while the GUI holds the project open fails with a clear, non-corrupting error rather than silent data loss
- [x] #7 No project files, generated analysis output, or local tool caches are committed to git
- [x] #8 docs/development.md and AGENTS.md document how to use the new tooling
<!-- AC:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Ported dope_wars' headless-Ghidra pattern to this repo's PS1/MIPS target, scoped to the boot EXE + a RAM-sized memory map (overlays deferred).

Added:
- `taskfile.yml` (root, lowercase) + `taskfiles/re.yml`: `re:labels`, `re:import`, `re:relabel`, `re:disasm`, `re:decompile`, `re:test`, plus `_install-java`/`_install-ghidra` deps. Java pinned in `.tool-versions` (`java temurin-21.0.12+101.0.LTS`), Ghidra via Homebrew (macOS) or a checksum-pinned upstream zip (Linux), matching dope_wars' `taskfiles/re.yml` conventions.
- `ghidra/scripts/{SetupPsxMemory,ApplyLabels,DumpListing,ExportDecompiled}.java`: import `disc/SLUS_006.14` via Ghidra's generic `BinaryLoader` (no built-in PS-X EXE loader) at `MIPS:LE:32:default`, fill in uninitialized RAM blocks for the rest of the 2 MB window plus the scratchpad, and recover `$gp` (the EXE header's `gp0` is 0 in this image) by scanning from the entry point for the one-time `lui $gp,hi`/`addiu|ori $gp,$gp,lo` pair — found at `0x800339AC`, `$gp = 0x80080994`. Labels apply from a `va,name,kind` CSV (`func` vs `data`), replacing dope_wars' Delphi-specific `_VMT` handling; `DumpListing`/`ExportDecompiled` resolve by containing function so a mid-function address (e.g. TASK-018's `0x8004D6C8`) works.
- `scripts/ghidra_labels.py` (+ `scripts/test_ghidra_labels.py`, 8 tests, TDD'd first): reads the EXE header and builds the labels CSV from `symbols.toml` + `seeds/ghidra_funcs.txt`, classifying `func` vs `data` by an entry's `kind=` or whether its address falls inside the EXE's text range.
- `symbols.toml`: added `kind = "data"` to `hero_run_state_pointer` (the one in-image pointer entry that would otherwise default to `func`); confirmed both `tools/sync_symbols.py` and the psxrecomp recompiler/analyzer TOML readers ignore the unknown key safely.
- `docs/development.md` + `AGENTS.md`: new Ghidra section covering the tasks, the `$gp` recovery, and the GUI/headless project-lock caveat.

Verified end to end (Ghidra 12.1.4 + Temurin 21 installed and run in this session, not just planned): `task re:import` → "SetupPsxMemory: ... gp=0x80080994" / "ApplyLabels: applied 48 labels, created 826 functions, 0 failures"; `task re:disasm -- 80033930,8004d6c8` resolves `psx_startup` and TASK-018's return-address function; `task re:decompile -- 8003c9f8` (`game_main_loop`) shows gp-relative globals resolved to real addresses (`DAT_80082e6f`, `DAT_8001021c`, `DAT_80080a84`), not `gp+offset`. Fixed one bug found live: the `decompile` task's cat-by-queried-VA logic assumed the exported filename matched the queried address, which breaks for a mid-function address (export names by the function's own entry point) — changed to cat whatever the run exported.

Not done here, left as follow-ups: overlay import, Ghidra MCP wiring, PsyQ signature matching.

Verified AC#6 directly (not just documented): two concurrent `-readOnly` headless runs (what `re:disasm`/`re:decompile` use) don't contend at all; two concurrent write-mode opens (simulating the GUI holding the project) produce a clean `ghidra.framework.store.LockException: Unable to lock project!` with a non-zero exit, which `re:import`/`re:relabel` would hit if the GUI has the project open. Corrected docs/development.md to state this precisely instead of the originally-planned blanket claim.
<!-- SECTION:FINAL_SUMMARY:END -->
