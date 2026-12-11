---
id: TASK-030
title: Run the Arachne HD spot check against the regenerated rom_monster_sprites
status: To Do
assignee: []
created_date: '2026-12-07 01:36'
labels:
  - tooling
  - extraction
dependencies:
  - TASK-022
  - TASK-026
references:
  - tools/check_arachne_hd.py
  - docs/Monsters-Familiars.md
priority: low
ordinal: 40600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Split from TASK-026 acceptance criterion 2. tools/check_arachne_hd.py spot-checks the regenerated rom_monster_sprites data (now under .tools/extracted_assets/rom_monster_sprites) but also reads ArtExperiments/ArachneHD/FullSheet-v1/source-map.json and docs/validation/ArachneHD/gpu-result.json, which are not on this machine. It stays blocked until TASK-022 restores or rebuilds those inputs.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 tools/check_arachne_hd.py runs to completion against the regenerated data and its result is recorded
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
