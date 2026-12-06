---
id: TASK-025
title: Regenerate the verified_decode sprite data and reports
status: To Do
assignee: []
created_date: '2026-12-06 20:40'
updated_date: '2026-12-06 20:40'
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
- [ ] #1 The resource_022 inputs build_unarmed_troll.py reads exist (metadata.json, atlas_indices.png, clut_rgb555_le.bin)
- [ ] #2 report_verification/floor_tileset_type29_decoded.bin is 46,951 bytes decoded from DUNGEON offset 0x7E4000
- [ ] #3 sprites/manifest.json lists the regenerated resources and the PsxRender bridge import list resolves
- [ ] #4 kcet_report.md and geometry_report.md are regenerated or marked historical with what is known
<!-- AC:END -->
