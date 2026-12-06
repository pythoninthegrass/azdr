---
id: TASK-024
title: Rebuild the verified_decode library scripts
status: To Do
assignee: []
created_date: '2026-12-06 20:40'
updated_date: '2026-12-06 20:40'
labels:
  - tooling
  - reverse-engineering
dependencies:
  - TASK-023
references:
  - docs/PsxRenderIntegration.md
  - docs/DecompilationReference.md
priority: high
ordinal: 30200
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Tier 2a. extracted_assets/verified_decode is lost with the old machine and is being reconstructed, not restored: the upstream maintainer neither committed nor uploaded it (decision 2026-12-06) and it never existed in this repo's git history. It hosted the library scripts tools/ imports: verify_container_reports.py, loaded as module vlz/verified_lz via importlib by extract_town_vram.py, extract_tower_retail.py, extract_brazier_flame.py, extract_town_geometry.py, build_home_bath_rooms.py and extract_beldo_boss.py; and extract_verified_sprites.py, providing color, parse_metadata and detile_4bpp to extract_koh_locomotion.py, extract_koh_return_pose.py, extract_town_sprite_banks.py, extract_retail_town_residents.py and others. Rebuild both to the exact import surface: inventory every consumer under tools/ with rg and make each imported name resolve with a compatible signature. Format ground truth is the decomp C (navigation in docs/DecompilationReference.md) plus its tools/decoded/lz.py for LZ decompression; the containers from the disc-extraction subtask supply real bytes to verify against. The old folder's README (offsets, CLUTs, loaders, corrections) is lost too; docs/PsxRenderIntegration.md preserves the surviving notes (11 KCET/TSDB/KDT2 audio containers, the type-0x29 geometry resource decoded from DUNGEON offset 0x7E4000, and the rule that the PsxRender bridge imports only the sprites listed in the manifest).
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Every tools/ script that imports from verified_decode resolves its imports with compatible signatures
- [ ] #2 At least one consumer tool exercises the rebuilt library against real container bytes without errors
- [ ] #3 Reconstruction notes (offsets, CLUTs, loaders, corrections recovered so far) land in docs/ in place of the lost verified_decode/README.md
<!-- AC:END -->
