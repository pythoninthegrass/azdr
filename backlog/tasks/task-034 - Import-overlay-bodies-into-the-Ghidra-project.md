---
id: TASK-034
title: Import overlay bodies into the Ghidra project
status: Done
assignee:
  - pythoninthegrass
created_date: '2026-10-16 04:53'
updated_date: '2026-10-16 05:14'
labels: []
dependencies:
  - TASK-033
modified_files:
  - scripts/ghidra_overlays.py
  - scripts/test_ghidra_overlays.py
  - ghidra/scripts/ImportOverlays.java
  - ghidra/scripts/DumpListing.java
  - ghidra/scripts/ExportDecompiled.java
  - taskfiles/re.yml
  - docs/development.md
ordinal: 37000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-033 imported only the boot EXE plus a RAM-sized memory map into the persistent Ghidra project at `ghidra/projects/AzureDreams.gpr`. It does not import the captured overlay bodies recorded in `overlay_captures.json` (per-capture `load_addr`, `size`, base64 bytes; schema "psxrecomp overlay capture v3"), so static analysis currently can't see code that only exists in a swapped-in overlay.

This task adds the overlay bodies as additional Ghidra memory blocks (likely Ghidra's overlay-block feature, since multiple overlays can share the same load address at different times) and extends `scripts/ghidra_labels.py`/`ghidra/scripts/ApplyLabels.java` to label functions inside them, so `task re:disasm`/`task re:decompile` work for overlay code the same way they already work for resident code.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Overlay bodies from overlay_captures.json are loaded into the persistent Ghidra project as distinct, addressable blocks
- [x] #2 A function known to live only in a captured overlay body can be disassembled and decompiled through the existing task re:disasm/task re:decompile commands
- [x] #3 The approach handles multiple overlays sharing the same load address without one clobbering another's analysis
- [x] #4 docs/development.md documents how overlay import works and its limits
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Findings (research pass, no code written yet):

- `taskfiles/re.yml` `import` task: headless Ghidra `-import` with `BinaryLoader`, then `-preScript SetupPsxMemory.java` (RAM filler blocks + $gp recovery) and `-preScript ApplyLabels.java labels.csv`. `labels` task builds `analysis/ghidra/labels.csv` via `scripts/ghidra_labels.py` from `symbols.toml` + `seeds/ghidra_funcs.txt`.
- `ghidra/scripts/ApplyLabels.java` reads a flat `va,name,kind` CSV, does `toAddr(long)` (always the default/resident address space), labels + disassembles + creates functions.
- `overlay_captures.json` (repo root, gitignored, schema "psxrecomp overlay capture v3") is a flat JSON list. Each entry: `schema`, `load_addr` (hex string), `size`, `guard_bytes`, `bytes_b64`, `executed_pcs`, `dispatch_entry_pcs`, `dispatch_entry_segments`, `function_entry_pcs`, `seeds`. Currently only 4 captures exist locally, all at distinct `load_addr` values (0x80002000, 0x8006A000, 0x80088000, 0x80176000) - no actual collision in today's data, but the schema and `psxrecomp/tools/overlay_xref.py` (sibling-project tool, Tomba 2 docs) confirm same-`load_addr`-different-body collisions are a real, expected case at scale (e.g. `0x8010E2FC` had two different overlay bodies at one VA in Tomba 2's set). `overlay_xref.py`'s own `ramimage` command flattens conflicting overlays into one composite image and explicitly warns the result is "a composite fiction in the conflicting regions" - not suitable for Ghidra function-level analysis, only used there as a `word`/`dis`-verified lead.
- Ghidra's overlay memory blocks (`Memory.createInitializedBlock(name, addr, ..., overlay=true)` family) create a **separate address space per overlay block** (e.g. `ovl_<name>::<offset>`), not a second block at the same address in the default space. This is the correct mechanism for AC#3: every overlay body gets its own address space, so same-`load_addr` overlays never clobber each other, but it means addresses inside an overlay are not bare hex VAs any more - they need the Ghidra overlay-qualified form (`spacename::offset`, resolvable via `AddressFactory.getAddress(String)`) to disambiguate from resident code and from other overlays at the same VA.
- `docs/development.md`'s Ghidra section already has a stub line: "Only the boot EXE and the RAM map are imported; overlay bodies are not (see `overlay_captures.json` / TASK-020 inventory for a future pass)." - this is the line AC#4 replaces.

Plan:
1. `scripts/ghidra_overlays.py` (uv PEP 723 script, mirrors `ghidra_labels.py`): read `overlay_captures.json`, decode `bytes_b64` per capture, write one raw `.bin` per capture to `analysis/ghidra/overlays/<load_addr>_<index>.bin`, and emit a manifest (CSV: `load_addr,size,bin_path,block_name,seed_pcs...` or similar) with a unique `block_name` per capture (derived from load_addr + index, not just load_addr, so same-load_addr captures still get distinct overlay spaces). Add a unit test (synthetic captures JSON including two entries with the same `load_addr`) proving unique block names are generated and no collision.
2. `ghidra/scripts/ImportOverlays.java` (new `-preScript`, runs after `SetupPsxMemory.java`): for each manifest row, create an overlay block (`createInitializedBlock(blockName, toAddr(loadAddr), inputStream, size, monitor, true)`), then seed functions at each of that capture's `seeds`/`dispatch_entry_pcs` inside that overlay's own address space (reuse `ApplyLabels.java`'s disassemble+createFunction logic, addressed via the overlay's `AddressSpace`, not `toAddr`).
3. Wire into `taskfiles/re.yml`: new `overlays` task (parallel to `labels`), add as a dependency of `import`, add the `-preScript ImportOverlays.java <manifest>` line.
4. Extend `re:disasm`/`re:decompile` CLI address parsing (`DumpListing.java`/`ExportDecompiled.java`) to accept Ghidra's overlay-qualified address syntax (`spacename::offset`) alongside bare hex VAs, via `AddressFactory.getAddress(String)` instead of always `toAddr(Long.parseLong(...))`, so AC#2 can target overlay code explicitly.
5. Update `docs/development.md` Ghidra section: document that overlay bodies import as one Ghidra overlay address space per capture (not per load_addr), why (same-load_addr collisions are real at scale, confirmed by `overlay_xref.py`'s Tomba 2 findings), how to address overlay code from `re:disasm`/`re:decompile` (overlay-qualified syntax), and the limit that this is captured-execution coverage only (whatever the runtime happened to load during recorded sessions), not exhaustive - same caveat class as `overlay_xref.py`'s own docs.
6. Verify AC#2 end-to-end against a real captured overlay function (pick a `function_entry_pcs`/`dispatch_entry_pcs` entry from the actual local `overlay_captures.json`).

Open design question flagged for the user before implementing: block/space naming scheme and the overlay-qualified CLI address syntax are my proposal, not dictated by the task - confirming before writing code since this is the AC#3 architecture decision.

Implemented as planned, with two refinements found during verification: (1) ExportDecompiled.java's output filenames/index.tsv now prefix the overlay space name and use the full address string, since two overlay functions (or an overlay function and a resident one) can share the same raw offset and would otherwise collide on disk; (2) verified AC#3 with a synthetic two-capture collision fixture (same load_addr 0x8010E000, different bodies) run directly against the live Ghidra project via ImportOverlays.java as a postScript, confirming both load into distinct address spaces (`ovl_8010e000_0`, `ovl_8010e000_1`) without clobbering, then rebuilt the project clean to remove the synthetic test data.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Verified end-to-end against the real local Ghidra project: `task re:import` (clean rebuild) loaded 4 overlay blocks and seeded 97 functions with 0 failures alongside the existing 826 resident functions/48 labels.

AC#2 evidence: `task re:disasm -- ovl_80002000_0::800027b4` printed a full instruction listing; `task re:decompile -- ovl_80002000_0::800027b4` produced valid C (the kernel exception-dispatch handler) — both through the existing CLI tasks, unmodified in spirit, just extended to parse the overlay-qualified address form.

AC#3 evidence: synthetic two-capture fixture with identical load_addr 0x8010E000 but different bodies, loaded via ImportOverlays.java directly, produced two distinct functions (FUN_ovl_8010e000_0__8010e000, FUN_ovl_8010e000_1__8010e000) at the same raw VA in separate overlay address spaces -- confirmed no clobbering.

Regression check: resident disasm (`task re:disasm -- 80033930`) still works as a bare hex VA; `task re:decompile` (no args, full export) completed 1356 functions with 0 failures, including overlay functions with correctly prefixed, non-colliding filenames.

`task re:test` (ghidra_labels + new ghidra_overlays unit tests) and `ruff format --check` both pass.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Overlay bodies captured in `overlay_captures.json` are now imported into the persistent Ghidra project alongside resident code.

**What changed**
- `scripts/ghidra_overlays.py` (new, uv PEP 723 script, tested by `scripts/test_ghidra_overlays.py`): decodes `overlay_captures.json` into one raw `.bin` per capture plus a `manifest.csv` (`block_name,load_addr,size,bin_path,seeds`). Block names are `ovl_<load_addr>_<capture_index>`, so captures sharing a `load_addr` still get distinct names. Missing `overlay_captures.json` yields an empty manifest rather than failing.
- `ghidra/scripts/ImportOverlays.java` (new pre-script): turns each manifest row into its own Ghidra overlay memory block — a separate address space, not a second block at the same address — then seeds a function at each of that capture's `seeds` addresses (same disassemble-then-createFunction approach as `ApplyLabels.java`).
- `taskfiles/re.yml`: new `overlays` task feeding `import`; `import` now runs `ImportOverlays.java` as a third pre-script; `test` runs the new overlay unit tests too.
- `ghidra/scripts/DumpListing.java` / `ExportDecompiled.java`: address parsing now accepts the overlay-qualified form `<block_name>::<hex va>` alongside bare hex VAs. `ExportDecompiled.java` also prefixes output filenames/`index.tsv` entries with the overlay block name to avoid collisions between overlay functions (or an overlay function and resident code) sharing a raw offset.
- `docs/development.md`: new "Overlay import" subsection covering the mechanism, the per-capture (not per-`load_addr`) address-space design and why, the CLI addressing syntax, and the capture-coverage limit.

**Design decision (user-approved before implementation):** one Ghidra overlay address space per capture, not per `load_addr`, because `psxrecomp/tools/overlay_xref.py`'s own capture history shows different overlay bodies can land at the same `load_addr` across runs; a shared space would let a later import silently overwrite an earlier one's bytes and analysis.

**Verification (real local Ghidra project + a synthetic fixture, not just code review):**
- Clean `task re:import` rebuild: 4 overlay blocks loaded, 97 functions seeded, 0 failures, alongside the existing 826 resident functions/48 labels.
- AC#2: `task re:disasm -- ovl_80002000_0::800027b4` and `task re:decompile -- ovl_80002000_0::800027b4` both worked against a real captured overlay function (the kernel exception-dispatch handler) through the unmodified CLI task interface.
- AC#3: a synthetic two-capture fixture with an identical `load_addr` (0x8010E000) but different bodies, loaded directly via `ImportOverlays.java`, produced two distinct functions in two distinct overlay spaces at the same raw VA — no clobbering. Synthetic data was removed and the project rebuilt clean afterward.
- Regression: resident `task re:disasm -- 80033930` still resolves as a bare hex VA; a full `task re:decompile` (no args) exported 1356 functions with 0 failures and correctly prefixed, non-colliding overlay filenames.
- `task re:test` and `ruff format --check` both pass.

**Follow-ups not in scope:** nothing outstanding for this task; a future session re-running `re:import` after new capture sessions will pick up additional/different overlay bodies automatically.
<!-- SECTION:FINAL_SUMMARY:END -->
