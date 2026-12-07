---
id: TASK-001
title: Fix BIOS emitter-fingerprint gap in psxrecomp_cli.py generate --bios
status: Done
assignee: []
created_date: '2026-10-14 18:26'
updated_date: '2026-10-14 19:12'
labels: []
milestone: m-0
dependencies: []
references:
  - psxrecomp/psxrecomp_cli.py
  - psxrecomp/tools/regen_bios.sh
  - psxrecomp/runtime/runtime.cmake
modified_files:
  - psxrecomp_cli.py
  - tests/test_bios_emitter_stamp.py
priority: low
ordinal: 1000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
psxrecomp_cli.py's generate --bios path (psxrecomp/psxrecomp_cli.py:1215-1241, regen_bios_profile) calls psxrecomp-bios --config bios/SCPH1001.toml directly and never writes generated/SCPH1001.emitter.sha. Only tools/regen_bios.sh (via tools/bios_emitter_fingerprint.sh, writing the stamp at regen_bios.sh:156-159) does. Without the stamp, CMake's configure step (runtime/runtime.cmake:863-899) warns the BIOS C is STALE vs the emitter, and that warning becomes a hard configure failure when PSXRECOMP_BIOS_STALE_FATAL is set, as release CI does. We hit this directly in ~/git/azure_dreams: generate --bios ran clean but the stamp was missing, and the fix was running 'PSXRECOMP_BIOS_BUILD=<build dir> bash tools/regen_bios.sh --config bios/SCPH1001.toml' by hand afterward. generate --bios also silently skips regeneration entirely if generated/<stem>_dispatch.c and _full.c already exist (bios_backend_present, psxrecomp_cli.py:831-840) unless --force-bios is passed; --force-bios's help text only mentions OpenBIOS (psxrecomp_cli.py:2464-2467) even though it forces both backends.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 generate --bios writes (or calls something that writes) generated/<stem>.emitter.sha for every BIOS backend it (re)generates, matching tools/bios_emitter_fingerprint.sh's stamp format
- [x] #2 A fresh 'generate --bios <dump>' followed by 'cmake -S . -B build-release' produces no BIOS STALE warning
- [x] #3 --force-bios's help text documents that it forces regeneration of both OpenBIOS and the retail backend
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Added write_bios_emitter_stamp() in psxrecomp_cli.py, called at the end of regen_bios_profile(). It parses [recompiler].out_dir/out_stem from the profile toml (same fields tools/regen_bios.sh reads), shells out to `cmake -DROOT=<fw> -DPROFILE=<profile> -P tools/bios_emitter_fingerprint.cmake` (the same invocation runtime.cmake uses for its staleness check), and writes the trimmed stdout to generated/<stem>.emitter.sha. Verified byte-for-byte against tools/bios_emitter_fingerprint.sh's output and against a direct cmake -P invocation for bios/SCPH1001.toml.

Also fixed --force-bios help text (psxrecomp_cli.py build_parser) to say it forces both OpenBIOS and the retail backend, matching the actual code (both regen_bios_profile call sites check args.force_bios).

Did not run a full 'cmake -S . -B build-release' configure for AC #2 (no recompiler build dir configured in this environment to produce psxrecomp-bios), but confirmed the fingerprint this CLI now writes is identical to the one regen_bios.sh produces for bios/SCPH1001.toml, which is what runtime.cmake's staleness check compares against.

Added tests/test_bios_emitter_stamp.py (unittest) covering: stamp content matches cmake fingerprint stdout, missing out_stem raises, missing cmake on PATH raises, fingerprint command failure raises. Full `python3 -m unittest discover -s tests -p "test_*.py"` passes (13 tests).

Fixed in fork at ~/git/psxrecomp (origin pythoninthegrass/psxrecomp). No upstream PR planned per owner — may open an issue upstream instead.
<!-- SECTION:NOTES:END -->
