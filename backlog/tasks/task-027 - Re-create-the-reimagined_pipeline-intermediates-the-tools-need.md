---
id: TASK-027
title: Re-create the reimagined_pipeline intermediates the tools need
status: To Do
assignee: []
created_date: '2026-12-06 20:40'
updated_date: '2026-12-06 20:40'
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
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 An inventory lists every reimagined_pipeline path the tools read and its producer tool
- [ ] #2 Each path with an active consumer is regenerated or documented as superseded
- [ ] #3 One producer tool runs end to end
<!-- AC:END -->
