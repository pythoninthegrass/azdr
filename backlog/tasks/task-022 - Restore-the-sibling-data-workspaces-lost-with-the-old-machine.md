---
id: TASK-022
title: Restore the sibling data workspaces lost with the old machine
status: To Do
assignee: []
created_date: '2026-12-06 20:40'
updated_date: '2026-12-11 20:34'
labels:
  - tooling
  - data-restore
dependencies: []
references:
  - docs/development.md
  - docs/Decomp-and-Rendering.md
priority: high
ordinal: 30000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Tracker for the three-tier recovery of the data folders this repo's tools expect as siblings under ~/git/. Background: docs/development.md maps the old machine's `Projetos Pessoais/Azure/` workspace; this clone lives at ~/git/azure-dreams-reimagined and only azure-dreams-decomp was ever placed next to it. Missing: the disc-derived containers (~/git/SLUS_006.14, TOWN/, DUNGEON/, MAIN/), extracted_assets/ (verified_decode library scripts + decoded data, reimagined_pipeline intermediates, rom_monster_sprites) and community/ raw sources. Decision 2026-12-06 (Lance): Tier 2 is a reconstruction - the upstream decomp maintainer neither committed nor uploaded the extracted assets, nothing on this machine has them (mdfind/find empty; the verified_decode scripts were never in this repo's git history), so they get rebuilt from the committed docs and the decomp C. The disc image is verified on hand: ~/Downloads/azure_dreams/Azure Dreams (USA).bin matches the decomp lock (SHA-1 fab68454be5e4e48f7a43ac797cc8c47325c6a20, 298576992 bytes, MODE2/2352 single data track). Warning: the recomp repo's disc/SLUS_006.14 is NOT a retail extraction (SHA-1 8642d965... vs the locked e6bfbb95...) - never copy it. Tracked as sibling tasks: TASK-023 (Tier 1: disc containers), TASK-024 and TASK-025 (Tier 2: verified_decode library, then its sprite data and reports), TASK-026 (Tier 3: rom_monster_sprites), TASK-027 (Tier 3: reimagined_pipeline intermediates), TASK-028 (Tier 3: community raw sources). The parent closes when all of those are Done and the workspace folder map in docs/development.md notes this machine's layout.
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
- [ ] #1 TASK-023 through TASK-028 are all Done
- [ ] #2 A read-only extraction tool from tools/ runs end to end against the restored data
- [ ] #3 The workspace folder map in docs/development.md notes this machine's layout
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-11. The missing docs/validation scratch and evidence folders (HdMove/Originals and about 200 others) come from the upstream maintainer's workspace and were never committed; they are not restorable and are not part of this task. Noted in docs/development.md.
<!-- SECTION:NOTES:END -->
