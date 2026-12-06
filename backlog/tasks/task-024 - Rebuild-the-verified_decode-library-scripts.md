---
id: TASK-024
title: Rebuild the verified_decode library scripts
status: Done
assignee:
  - '@Assistant'
created_date: '2026-12-06 20:40'
updated_date: '2026-12-06 22:52'
labels:
  - tooling
  - reverse-engineering
dependencies:
  - TASK-023
references:
  - docs/PsxRenderIntegration.md
  - docs/DecompilationReference.md
documentation:
  - docs/VerifiedDecodeReconstruction.md
  - Validation/VerifiedDecode/checks.md
modified_files:
  - tools/verified_decode/verify_container_reports.py
  - tools/verified_decode/extract_verified_sprites.py
  - tools/tests/test_verified_decode.py
  - tools/build_home_bath_rooms.py
  - tools/extract_beldo_boss.py
  - tools/extract_brazier_flame.py
  - tools/extract_koh_locomotion.py
  - tools/extract_koh_return_pose.py
  - tools/extract_tower_retail.py
  - tools/extract_town_geometry.py
  - tools/extract_town_sprite_banks.py
  - tools/extract_town_vram.py
  - docs/VerifiedDecodeReconstruction.md
  - Validation/VerifiedDecode/checks.md
priority: high
ordinal: 30200
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Tier 2a. extracted_assets/verified_decode is lost with the old machine and is being reconstructed, not restored: the upstream maintainer neither committed nor uploaded it (decision 2026-12-06) and it never existed in this repo's git history. It hosted the library scripts tools/ imports: verify_container_reports.py, loaded as module vlz/verified_lz via importlib by extract_town_vram.py, extract_tower_retail.py, extract_brazier_flame.py, extract_town_geometry.py, build_home_bath_rooms.py and extract_beldo_boss.py; and extract_verified_sprites.py, providing color, parse_metadata and detile_4bpp to extract_koh_locomotion.py, extract_koh_return_pose.py, extract_town_sprite_banks.py, extract_retail_town_residents.py and others. Rebuild both to the exact import surface: inventory every consumer under tools/ with rg and make each imported name resolve with a compatible signature. Format ground truth is the decomp C (navigation in docs/DecompilationReference.md) plus its tools/decoded/lz.py for LZ decompression; the containers from the disc-extraction subtask supply real bytes to verify against. The old folder's README (offsets, CLUTs, loaders, corrections) is lost too; docs/PsxRenderIntegration.md preserves the surviving notes (11 KCET/TSDB/KDT2 audio containers, the type-0x29 geometry resource decoded from DUNGEON offset 0x7E4000, and the rule that the PsxRender bridge imports only the sprites listed in the manifest).
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Every tools/ script that imports from verified_decode resolves its imports with compatible signatures
- [x] #2 At least one consumer tool exercises the rebuilt library against real container bytes without errors
- [x] #3 Reconstruction notes (offsets, CLUTs, loaders, corrections recovered so far) land in docs/ in place of the lost verified_decode/README.md
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Approved by Lance.

1. Inventory direct imports and transitive callers with `rg` under `tools/`. Verify the API and metadata schema against those callers, surviving fixtures, the decomp C loaders, and `tools/decoded/lz.py` in the sibling decomp checkout.
2. Add focused regression tests and confirm they fail for the missing modules. Rebuild `verify_container_reports.py` and `extract_verified_sprites.py` under the tracked `tools/verified_decode/` directory. Reuse the decomp LZ implementation through a compatibility adapter; reconstruct sprite metadata, CLUT previews, and 4bpp detiling from source evidence. Update consumers to use the tracked modules and preserve supported input paths and output formats.
3. Run the regression suite and verify the direct and transitive imports. Exercise normal consumers against the verified `.tools/disc/` inputs with outputs isolated from Unity assets. Check decoded sizes, offsets, and sprite results against independent evidence wherever available; keep disc-derived bytes out of Git.
4. Record recovered offsets, CLUTs, loaders, corrections, and remaining unknowns in `docs/VerifiedDecodeReconstruction.md`, with validation evidence under `Validation/VerifiedDecode/`. Verify the Unity EditMode baseline and CLI-built WebGL smoke check without entering Editor Play mode, then commit and close the task.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
TASK-023 is Done. The five verified containers are present under `.tools/disc/`, and the decomp checkout contains `tools/decoded/lz.py`. Initial search found six direct LZ consumers, three direct sprite-helper consumers, and downstream callers using the imported names transitively. Implementation is pending plan approval.

Rebuilt both modules under `tools/verified_decode/` and verified all nine direct consumers and transitive callers. All 51 surviving sprite metadata fixtures matched exactly; corresponding 4bpp atlases matched the independent monster extractor. Real disc runs recovered town geometry, town VRAM, all four town sprite banks, and the DUNGEON type-0x29 payload. Four checked-in RGBA outputs matched exactly: brazier, Koh hit, Koh swimsuit, and Beldo symbol. Unity EditMode matched the exact 13-name failure baseline; WebGL verification is in progress.

The completed CLI WebGL build played the intro in isolated Chrome on loopback port 18766, with no console errors. Both compressed payloads returned HTTP 200 and both intro videos returned HTTP 206. Stopped the browser and server. Implementation and validation committed as `a6a337058`.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Reconstructed both verified_decode libraries in `tools/verified_decode/` and moved all nine direct consumers to tracked imports. Container decompression delegates to the sibling decomp decoder; sprite metadata, CLUT previews, and 4bpp detiling were verified against surviving fixtures and the authenticated retail disc. The Town VRAM and geometry payloads, three tower geometry payloads, 51 metadata fixtures, and four sprite previews matched existing outputs. The type-0x29 stream at DUNGEON offset 0x7E4000 decoded to 46,951 bytes.

All six Python tests passed. Unity EditMode matched the exact 13-failure baseline without compiler warnings, and the CLI WebGL build rendered the intro in isolated Chrome with no console errors. Reconstruction notes: `docs/VerifiedDecodeReconstruction.md`. Evidence: `Validation/VerifiedDecode/checks.md`. Commit: `a6a337058`.
<!-- SECTION:FINAL_SUMMARY:END -->
