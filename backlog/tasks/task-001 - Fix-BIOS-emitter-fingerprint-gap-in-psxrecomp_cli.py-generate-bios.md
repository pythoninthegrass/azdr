---
id: TASK-001
title: Fix BIOS emitter-fingerprint gap in psxrecomp_cli.py generate --bios
status: To Do
assignee: []
created_date: '2026-10-14 18:26'
labels: []
milestone: m-0
dependencies: []
references:
  - psxrecomp/psxrecomp_cli.py
  - psxrecomp/tools/regen_bios.sh
  - psxrecomp/runtime/runtime.cmake
priority: low
ordinal: 1000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
psxrecomp_cli.py's generate --bios path (psxrecomp/psxrecomp_cli.py:1215-1241, regen_bios_profile) calls psxrecomp-bios --config bios/SCPH1001.toml directly and never writes generated/SCPH1001.emitter.sha. Only tools/regen_bios.sh (via tools/bios_emitter_fingerprint.sh, writing the stamp at regen_bios.sh:156-159) does. Without the stamp, CMake's configure step (runtime/runtime.cmake:863-899) warns the BIOS C is STALE vs the emitter, and that warning becomes a hard configure failure when PSXRECOMP_BIOS_STALE_FATAL is set, as release CI does. We hit this directly in ~/git/azure_dreams: generate --bios ran clean but the stamp was missing, and the fix was running 'PSXRECOMP_BIOS_BUILD=<build dir> bash tools/regen_bios.sh --config bios/SCPH1001.toml' by hand afterward. generate --bios also silently skips regeneration entirely if generated/<stem>_dispatch.c and _full.c already exist (bios_backend_present, psxrecomp_cli.py:831-840) unless --force-bios is passed; --force-bios's help text only mentions OpenBIOS (psxrecomp_cli.py:2464-2467) even though it forces both backends.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 generate --bios writes (or calls something that writes) generated/<stem>.emitter.sha for every BIOS backend it (re)generates, matching tools/bios_emitter_fingerprint.sh's stamp format
- [ ] #2 A fresh 'generate --bios <dump>' followed by 'cmake -S . -B build-release' produces no BIOS STALE warning
- [ ] #3 --force-bios's help text documents that it forces regeneration of both OpenBIOS and the retail backend
<!-- AC:END -->
