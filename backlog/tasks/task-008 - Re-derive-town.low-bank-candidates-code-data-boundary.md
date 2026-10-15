---
id: TASK-008
title: Re-derive town.low-bank-candidate's code/data boundary
status: To Do
assignee: []
created_date: '2026-10-14 20:25'
updated_date: '2026-10-15 07:33'
labels: []
milestone: m-0
dependencies:
  - TASK-005
priority: low
ordinal: 18000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
task-005 declared town.low-bank-candidate (TOWN.BIN sectors 1367-1385, file 0x2AB800-0x2B5000, load address 0x80016000) in azure_dreams/aot/overlays.json's deferred_regions, not images[], because it could not be natively compiled. Seeding static discovery from its r2-identified entry 0x80016748 (AD-003.15.03's jal-sweep-corroborated candidate) walks into 28 unsupported-instruction decodes starting at 0x8001DE04 through 0x8001F260+. This means either the real code/data boundary inside this candidate's declared extent is narrower than the full 0x9800-byte region, or the static discovery walk crosses into an adjacent, differently-based region it should not reach. Re-investigate using the same radare2 + jal-sweep cross-check method used for the original candidate (see ~/git/azure-dreams-remake/tools/r2/overlays.json's town.low-bank-candidate entry and its annotation script under tools/r2/overlays/) to establish where code actually ends and data begins, then update that r2 overlays.json entry and move the region from deferred_regions into images[] in azure_dreams/aot/overlays.json with a corrected extent (or excluded_ranges) and re-run tools/aot_overlay_pipeline.py static to confirm it compiles clean.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The real code/data boundary (or correct base address) for town.low-bank-candidate is established with cited evidence, not guessed
- [ ] #2 azure_dreams/aot/overlays.json's deferred_regions entry for town.low-bank-candidate is replaced with a working images[] entry, and tools/aot_overlay_pipeline.py static runs clean including it
<!-- AC:END -->
