---
id: TASK-009
title: Re-derive town.sn-manager-candidate's entry point
status: To Do
assignee: []
created_date: '2026-10-14 20:25'
updated_date: '2026-10-15 07:33'
labels: []
milestone: m-0
dependencies:
  - TASK-005
priority: low
ordinal: 19000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
task-005 declared town.sn-manager-candidate (TOWN.BIN sectors 4064-4066, file 0x7F0000-0x7F1800, KUSEG-mirror load address 0x8070200C, alias of physical 0x10200C) in azure_dreams/aot/overlays.json's deferred_regions, not images[], because it could not be natively compiled. Its only r2-identified entry (0x80702930, AD-003.15.05's sn_command_dispatch_register_candidate, described as loading a command byte and indexing a handler table at 0x80702BA8) was rejected by psxrecomp-game's static discovery as data -- 0 function definitions, 0 exact identities emitted -- and audit_aot_cache.py then hard-fails the whole profile when an image produces zero native coverage ('No guarded native entries for input image'). Re-investigate using the same radare2 + jal-sweep cross-check method used for the original candidate (see ~/git/azure-dreams-remake/tools/r2/overlays.json's town.sn-manager-candidate entry) to find the actual function entry (0x80702930 may be a jump-table/vtable-pointer read rather than a function start), update that r2 overlays.json entry, then move the region from deferred_regions into images[] in azure_dreams/aot/overlays.json with a corrected entry and re-run tools/aot_overlay_pipeline.py static to confirm it compiles clean.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 town.sn-manager-candidate's actual function entry point is established with cited evidence (not the rejected-as-data 0x80702930), or a documented finding that this region needs no native entry
- [ ] #2 azure_dreams/aot/overlays.json's deferred_regions entry for town.sn-manager-candidate is replaced with a working images[] entry, and tools/aot_overlay_pipeline.py static runs clean including it
<!-- AC:END -->
