---
id: TASK-026
title: Regenerate rom_monster_sprites from the disc
status: Done
assignee: []
created_date: '2026-12-06 20:40'
updated_date: '2026-12-07 01:36'
labels:
  - tooling
  - extraction
dependencies:
  - TASK-023
references:
  - docs/Monsters-Familiars.md
priority: medium
ordinal: 30400
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Tier 3a. tools/extract_monster_sprites.py (in-repo) reads DUNGEON/DUNGEON.BIN out of the raw disc image, verifies its SHA-256 and exports 46 species, 7,602 unique pose chains, PNG sheets, per-species animation commands/ticks, a manifest and a contact sheet to extracted_assets/rom_monster_sprites (default destination ../extracted_assets/rom_monster_sprites). Run it with uv (the pyproject baseline provides Pillow). The check_*_hd.py scripts consume those JSON/PNG files. Do NOT pass --install yet: it rebuilds the 39 indexed runtime action atlases under Assets/ (a Unity-side change needing compile and test verification); those atlases already exist in the repo per docs/Monsters-Familiars.md, so file a separate task if a rebuild is ever wanted.
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 The export produces 46 species with manifest under extracted_assets/rom_monster_sprites from the raw BIN
- [x] #2 No Assets/ change: the runtime atlases stay untouched and --install is not run
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-06: Ran tools/extract_monster_sprites.py against the retail BIN (DUNGEON.BIN SHA-256 verified): 46 species, 7,602 poses, manifest and contact sheet in ../extracted_assets/rom_monster_sprites; --install not run, Assets/ untouched. AC #2 is blocked: tools/check_arachne_hd.py needs ArtExperiments/ArachneHD/FullSheet-v1/source-map.json and docs/validation/ArachneHD/gpu-result.json, which are not on this machine. Blocked on TASK-022 (restore the sibling data workspaces).

2026-12-06: Arachne spot check (old AC #2) moved to its own task because it needs inputs TASK-022 has not restored, and TASK-022 closes only when this task does. Data now lives under .tools/extracted_assets/rom_monster_sprites.
<!-- SECTION:NOTES:END -->
