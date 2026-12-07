---
id: TASK-036
title: Evaluate PsyQ SDK signature matching for naming library functions
status: Done
assignee: []
created_date: '2026-10-16 04:53'
updated_date: '2026-10-16 06:06'
labels: []
dependencies:
  - TASK-033
type: spike
ordinal: 39000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
`symbols.toml` already has several PsyQ SDK function names found by hand (e.g. PsyQ_CdIntToPos, PsyQ_LoadImage, several `_external_candidate`-suffixed guesses). Ghidra has function-signature matching (FID/FunctionID databases, or third-party PSX-specific signature sets like `ghidra_psx_ldr`) that can potentially confirm or extend these automatically against the Ghidra project TASK-033 set up.

This task is a spike: evaluate whether a usable PsyQ/PSX signature set exists, whether it can run against this project's import (BinaryLoader, MIPS:LE:32:default, no overlays yet), and how much it actually resolves versus the manually-identified set already in symbols.toml. Record findings and a recommendation; don't commit to wiring it in without confirming it's worth the setup cost.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 A usable PsyQ/PSX Ghidra signature source (FID database, ghidra_psx_ldr, or equivalent) is identified, or the search concludes none exists for this SDK version/toolchain
- [x] #2 The signature set (if found) is run against the TASK-033 project and the match results (count, confidence, overlap with symbols.toml's existing PsyQ entries) are recorded
- [x] #3 A recommendation is given: adopt it as a regular step in task re:import, adopt it as a manual one-off, or skip it, with the reasoning
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
**Signature source found (AC#1).** `lab313ru/ghidra_psx_ldr` (GitHub, 339 stars, actively maintained) is a Ghidra loader extension for PSX executables that ships its own PsyQ signature set (`lab313ru/psx_psyq_signatures`, JSON wildcard-byte patterns keyed to relocation sites — conceptually the same masked-byte-matching idea as the sibling azure-dreams-remake project's hand-built `tools/psyq_signature_scan.py`, but pre-built and far broader in version coverage). Not a native Ghidra FID (`.fidb`) database — stock Ghidra 12.1.4 ships zero PSX/MIPS FID databases, only MSVC x86/x64 ones (`Features/FunctionID/data/vs201*.fidbf`), confirming no off-the-shelf FID path exists for this SDK.

Prebuilt release `ghidra_12.1.4_PUBLIC_20261004_ghidra_psx_ldr.zip` matches our installed Ghidra version exactly. Its bundled signature set covers PsyQ 2.6, 3.0, 3.3, 3.4, 3.5, 3.6.1 (3610/3611), 3.7, 4.0, 4.1, 4.2, 4.3, 4.4, 4.5, 4.6, 4.7 — notably including the 4.0-4.4 versions that AD-010.05 in azure-dreams-remake spent a bounded search unable to locate as downloadable SDK archives. The loader auto-detects PsyQ version from a byte signature in the binary's own startup code rather than requiring the user to specify it.

Important architectural caveat: it installs as its own `PsxLoader` ("PSX Executables Loader") using a custom Sleigh language id `PSX:LE:32:default`, distinct from the plain `MIPS:LE:32:default` the TASK-033 project uses via `BinaryLoader`. It is not a signature pass you run against an existing MIPS-language project; it's a parallel import path (the README documents a "Set Language → PSX, reanalyze" migration for existing projects, but that wasn't attempted here).

**Run and results (AC#2).** Installed the extension locally (`/opt/homebrew/Cellar/ghidra/12.1.4/libexec/Ghidra/Extensions/ghidra_psx_ldr/`) and ran `analyzeHeadless` against `disc/SLUS_006.14` in a disposable scratch project (not the committed `AzureDreams.gpr`), letting Ghidra auto-select the loader via the binary's `PS-X EXE` magic. Auto-analysis ran its own "PsyQ Signatures" analyzer (64s) alongside the standard analyzers. Loader auto-detected **PsyQ 4.0.0** — consistent with (and more precise than) AD-009.04/AD-010's own bracketing of this game's SDK to "~Q1 1997, pre-4.5-as-archived."

Result: 1208 functions total after analysis; 733 got a non-default (non-`FUN_`/`LAB_`/`SUB_`) name. Of those, 333 are noise for this purpose — 180 are generic `*_OBJ_<offset>` placeholders (matched-but-unidentified data inside a recognized module) and 153 sit in a synthetic `0x2000xxxx` GTE-macro pseudo-segment the loader injects for coprocessor instructions, not real code addresses. Net: **~400 functions in real code space given plausible, specific SDK/BIOS names** (e.g. `CdControlF`, `DumpDrawEnv`, `SetVertex0`, `SquareRoot12`, `RotNclip4`, `StCdInterrupt2`, plus the standard BIOS A0/B0/C0 kernel table entries like `open`/`read`/`write`/`FlushCache`).

**Overlap with symbols.toml (AC#2).** All 16 existing PsyQ-attributed entries in `symbols.toml` (the 3 `identified-local-sdk` confirmed ones, 12 `external_candidate` guesses, and `rand_bios_stub`) were independently matched by this tool at the same addresses — 16/16 (100%) agreement, zero contradictions. Notably it resolved 4 of the previously-uncertain `_external_candidate` guesses to exact, different PsyQ API names: `PsyQ_GTE_load_three_points_external_candidate` -> `RotTransPers4`, `PsyQ_prim_byte7_toggle_bit1_external_candidate` -> `SetSemiTrans`, `PsyQ_prim_set_byte3_9_byte7_5C_external_candidate` -> `SetLineG4`, `PsyQ_prim_set_byte3_2_external_candidate` -> `SetDrawMode`.

For comparison, azure-dreams-remake's AD-009.04 hand-built masked-relocation scanner (same game, different toolchain: r2/splat, not Ghidra) found only 23 matches across its whole census using a narrower PsyQ 4.6/4.7-only catalog with strict dedup/ambiguity filtering. ghidra_psx_ldr's much larger multi-version signature set and auto version-detection found roughly an order of magnitude more, at least within the SLUS boot executable alone (overlays not yet tested).

**Recommendation (AC#3): adopt, but as a one-off/periodic signature-discovery pass in a disposable scratch project, not as a change to the live `AzureDreams.gpr` project or a standard `re:import` step.** Rationale:
- The custom `PSX:LE:32:default` language + `PsxLoader` is a different import path than TASK-033/034/035 are built on (`MIPS:LE:32:default` + `BinaryLoader` + manual overlay import via `ImportOverlays.java`). Migrating the live project risks disrupting the overlay-import and labeling work already done there; the README's in-place migration path ("Set Language -> PSX, reanalyze") was not validated here and is a bigger, riskier undertaking than this spike's budget covers.
- The signature hits are static evidence only, same confidence tier as the existing `identified-local-sdk`/`external-candidate` entries in `symbols.toml` -- they should be transcribed in by name+address+evidence citation (mirroring how AD-009.04 recorded its scanner's hits), not auto-promoted to `confirmed`.
- Given the ~400-function yield (vs. 16 found by hand so far) and zero cost (free, prebuilt for our exact Ghidra version, runs in ~1-2 minutes headless), it is clearly worth doing again whenever overlay coverage grows significantly -- but as a periodic manual pass (download zip, install extension, run `analyzeHeadless` against the boot EXE and later overlays, diff the resulting name list against `symbols.toml`, hand-merge new high-confidence matches), not wired into the day-to-day `task re:import` pipeline.
- Follow-up spike worth opening separately if this pans out further: run the same pass against the overlay bodies TASK-034 imported, and spot-check a sample of the ~400 matches by decompiling a few non-trivial ones (only the 16 already-known ones were cross-validated here).

Extension left installed locally under the Homebrew Ghidra Extensions dir (inert unless explicitly invoked); nothing was changed in the committed `AzureDreams.gpr` project.
<!-- SECTION:NOTES:END -->
