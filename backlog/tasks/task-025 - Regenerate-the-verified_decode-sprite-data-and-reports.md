---
id: TASK-025
title: Regenerate the verified_decode sprite data and reports
status: In Progress
assignee: []
created_date: '2026-12-06 20:40'
updated_date: '2026-12-06 23:49'
labels:
  - tooling
  - reverse-engineering
dependencies:
  - TASK-023
  - TASK-024
references:
  - docs/PsxRenderIntegration.md
  - docs/SpritersResourceAssets.md
priority: medium
ordinal: 30300
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Tier 2b. After the library rebuild, regenerate the data the consumers read under extracted_assets/verified_decode: the sprites/resource_NNN/ trees (metadata.json, atlas_indices.png, clut_rgb555_le.bin, parts) listed in sprites/manifest.json - the PsxRender bridge imports only manifest-listed resources and never the quarantine; report_verification/floor_tileset_type29_decoded.bin (46,951 bytes per docs/SpritersResourceAssets.md; type-0x29 geometry decoded from DUNGEON offset 0x7E4000, reproducible verification in report_verification/parent_verified_report.json); and the kcet_report.md / geometry_report.md classifications.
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
- [x] #1 The resource_022 inputs build_unarmed_troll.py reads exist (metadata.json, atlas_indices.png, clut_rgb555_le.bin)
- [x] #2 report_verification/floor_tileset_type29_decoded.bin is 46,951 bytes decoded from DUNGEON offset 0x7E4000
- [x] #3 sprites/manifest.json lists the regenerated resources and the PsxRender bridge import list resolves
- [x] #4 kcet_report.md and geometry_report.md are regenerated or marked historical with what is known
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Regenerated the data with tools/regenerate_verified_decode.py (new, tracked). It reads the authenticated .tools/disc containers (DUNGEON SHA-256 3b94aaa7..., SLUS_006.14 SHA-256 ae19d8d4...) and writes ~/git/extracted_assets/verified_decode/: 51 sprites/resource_NNN trees (metadata.json, atlas_indices.png, clut_rgb555_le.bin), sprites/manifest.json (51 entries with per-file SHA-256, quarantine 047/048/051-054 excluded by design), report_verification/floor_tileset_type29_decoded.bin (bare 46,951-byte payload per owner decision 2026-12-06; equals checked-in Resources/Tower/Retail/geometry_29.bytes after its 28-byte ADG1 header; payload SHA-256 53c0f169...; decoded from DUNGEON 0x7E4000, LBA 16350, 12,031 bytes consumed, chained and direct decodes agree), report_verification/parent_verified_report.json, kcet_report.md (marked historical; the original 20-record audit was lost and not repeated) and geometry_report.md (regenerated with verified numbers).

Verification: all 51 metadata fixtures match the checked-in DungeonCreatures fixtures field for field and re-parse from the disc; all 51 atlas indices match the checked-in Sprites/Indexed PNGs byte for byte; all 51 CLUTs match the independent extract_monster_sprites.decode_bank output and all 816 palettes.json palettes. Species 49/56 use the documented bank exceptions (image pages 0x1775000 / 0x92B800). build_unarmed_troll.py ran against the regenerated resource_022 inputs and its output was reverted; no Assets/ change remains. Python tests (6) and ruff pass. Unity checks not run: no C# touched, data-only task; the TASK-024 EditMode/WebGL proof remains current.

Decision recorded in DECISIONS-025.md (not committed): the task description lists a parts/ tree, but no surviving evidence attests to one; the generator writes the three consumer-required files only, and the part-chain data is embedded in metadata.json. Recommendation: accept the three-file layout.

2026-12-06 owner decisions: floor decode written as the bare 46,951-byte payload (matches docs/SpritersResourceAssets.md); no parts/ tree, the three-file sprite layout stands.
<!-- SECTION:NOTES:END -->
