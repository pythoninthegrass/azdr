---
id: TASK-027
title: Re-create the reimagined_pipeline intermediates the tools need
status: To Do
assignee: []
created_date: '2026-12-06 20:40'
updated_date: '2026-12-06 23:05'
labels:
  - tooling
dependencies:
  - TASK-023
  - TASK-024
references:
  - docs/SpritersResourceAssets.md
  - docs/development.md
priority: low
ordinal: 30500
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Tier 3b. extracted_assets/reimagined_pipeline/ held the intermediates of the tools/ scripts (the old Extracted/) and is only ever consumed via tools. Inventory which paths tools/*.py read from it (e.g. TownCharacterPackages for extract_retail_town_residents.py, TownGeometry for build_home_bath_rooms.py), then re-run each path's producer tool now that the disc containers and the verified_decode library are restored. docs/SpritersResourceAssets.md records raw-data references into these trees.
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->



## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 An inventory lists every reimagined_pipeline path the tools read and its producer tool
- [x] #2 Each path with an active consumer is regenerated or documented as superseded
- [x] #3 One producer tool runs end to end
<!-- AC:END -->



## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
TASK-027 implementation (2026-12-06).

Producer/consumer inventory (AC-1). tools/*.py paths that read extracted_assets/reimagined_pipeline, with each path's producer: TownGeometry <- tools/extract_town_geometry.py (types 0..40); TownSpriteBanks <- tools/extract_town_sprite_banks.py (town_koh, town_koh_alternate, town_kewne, town_resource_3b); TownCharacterPackages <- tools/extract_town_character_packages.py (resource_01..08 plus pool_swimsuits written by extract_retail_town_residents.py); TownResidents/Retail and TownResidents/Vivian <- tools/extract_retail_town_residents.py and tools/extract_vivian_town_sprites.py; PrologueChildren <- tools/extract_prologue_children.py plus PrologueChildren/BabyCry-source.json from tools/extract_prologue_baby_cry.py; PSXPrev and ModelCatalog <- tools/build_model_catalog.py (Windows PSXPrev.exe plus workspace ISOs, absent); CapturedGLB <- tools/import_3dm_captures.py (needs AzureDreams_3D_models .3dm captures and extracted_assets/azure_dreams_3d_models, absent). Direct readers of these trees: extract_koh_swimming.py, extract_koh_bath.py, extract_koh_swimsuit.py, extract_aura_bike_rider.py, extract_minigame_objects.py (TownGeometry types 29/30/31), build_restaurant_pig_sign.py (type 0 list 30), build_home_bath_rooms.py (types 37/35/33), tile_lot.py (type 0), export_town_geometry_meshes.py (types 0..40). build_unarmed_troll.py reads extracted_assets/verified_decode/sprites/resource_022 and is blocked on TASK-025, not on this task.

Regeneration (AC-2/AC-3). Ran from the authenticated raw disc (/Users/lance/Downloads/azure_dreams/Azure Dreams (USA).bin; TOWN.BIN SHA-256 907725012d8d9e1deab18c28b62f4d304057e86a6415df605b9ffb87cfb2fe18 and SLUS_006.14 ae19d8d4bdd2db9a933b1e44d70dd61be670781e441d7cb37da85250a7aed31f checks inside the tools passed): extract_town_geometry.py types 0..40 into TownGeometry (82 files; type 0: 208,084 bytes SHA-256 93d9a57b7004b9d9220607e61531d126421408f4db1a15b7c602f9f2c579cd68, 934 lists, 2,314 vertices, 785 normal capacity, matching docs/TownTerrainRecovery.md and the checked-in Resources blob byte for byte); extract_town_sprite_banks.py (1,357 files; 242 groups/522 frames Koh, 75/280 alternate, 10/40 Kewne, 37/100 resource 0x3B); extract_town_character_packages.py (129 files, resource_01..08); extract_retail_town_residents.py (TownResidents/Retail, 158 files incl. the pool_swimsuits package decode); extract_vivian_town_sprites.py (39 frames, 20 sequences, 2 CLUTs); extract_prologue_children.py (YoungNico 13 frames/12 clips, YoungKoh 8/12); extract_prologue_baby_cry.py (BabyCry-source.json, 2.806 s mono cue 0x700 bank 13); extract_koh_swimsuit.py (85 frames), extract_koh_swimming.py (35 frames), extract_koh_bath.py (poses 240/241), extract_aura_bike_rider.py (8 groups, 16 frames); extract_town_vram.py (39 commands, 110,336 words, SHA-256 04ebca6686c997429d65e7b783c6bea274fe25c151178ab864493f7096263b44 matching the checked-in blob); build_home_bath_rooms.py end to end (3 rooms; bath_room_*.json reproduced byte for byte; bath_atlas_*.bytes pixel-identical to the checked-in PNGs, only PNG encoder bytes differ; the Assets edits were reverted after verification). Full SHA-256 listing of the 1,837 regenerated files: Validation/ReimaginedPipelineRestore/regeneration-log.txt.

Blocked or superseded (documented, not run): build_model_catalog.py (PSXPrev is a Windows binary; the workspace ISOs azure_dreams_extracted.iso and azure_dreams_re_extracted.iso are absent); import_3dm_captures.py (the .3dm captures under AzureDreams_3D_models and extracted_assets/azure_dreams_3d_models are absent, and HANDOFF.md records the catalog.obj inputs were moved to Old Files on 2026-12-03); export_town_geometry_meshes.py, extract_minigame_objects.py, build_restaurant_pig_sign.py and tile_lot.py depend on extracted_assets/azure_dreams_3d_models/*/vram.bin scene captures that are absent (they read vram.bin, not verified_decode, so they are not TASK-025 blockers). No 027 producer reads extracted_assets/verified_decode data, so none is blocked on TASK-025. The TownGeometry/Assets blob, town_vram_variant_0, koh-swimming, koh-bath, Rider and koh-swimsuit outputs all reproduce the checked-in or main-checkout assets byte for byte.
<!-- SECTION:NOTES:END -->
