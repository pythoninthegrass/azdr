---
id: TASK-028
title: Restore the community raw-sources folder
status: Done
assignee: []
created_date: '2026-12-06 20:40'
updated_date: '2026-12-07 01:36'
labels:
  - tooling
  - community
dependencies: []
references:
  - docs/community/README.md
  - docs/community/source_manifest.json
  - docs/SpritersResourceAssets.md
priority: low
ordinal: 30600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Tier 3c. ~/git/community/ held the raw community references read on 2026-11-04 (docs/community/README.md). The five source documents are already committed byte-preserved under docs/community/sources/ (two GameFAQs MHTML guides, the GameObjectives ODS, Baldwin's compendium PDF, JustDevin's PDF) with SHA-256s in docs/community/source_manifest.json, and every processed JSON is committed. Copy the documents back into ~/git/community/ verifying each hash against the manifest. Still missing there: the 4,419-PNG monster sprite pack (sprite_inventory.json records dimensions and hashes but no source URL) and guy.png - search HANDOFF.md and docs/SpritersResourceAssets.md for the provenance; restore only from a recorded source, otherwise document the pack as unavailable. Consumers to prove: read_community_sources.py, integrate_community_assets.py, index_community_references.py, index_quest_objectives.py, extract_skrybe_mechanics.py.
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
- [x] #1 The five committed source documents are present in ~/git/community/ with SHA-256s matching source_manifest.json
- [x] #2 The sprite PNG pack is restored with hashes matching sprite_inventory.json or documented as unavailable with the reason
- [x] #3 index_community_references.py and read_community_sources.py run against the restored folder
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Restored ~/git/community/ from hash-verified committed bytes only (tools/restore_community_sources.py, commit d66ab1d4b). AC1 partial: the ODS, both PDFs, and the five root PNGs (guy.png, kewne.png, koh-walking-animation.png, monsters.png, monsters2.png) are present with SHA-256 and size matching source_manifest.json; the Thundercleese Items List MHTML is withheld because its committed bytes (519,581 bytes, 48eb478f...) have never matched the manifest record (531,817 bytes, f7a592a0...) in any commit of either repository - decision 1 in DECISIONS-028.md. AC2 partial: 2,658 of the 4,414 inventory frames restored, every file hash-verified against sprite_inventory.json (0 mismatches); the other 1,756 frames exist only as hashes with no source URL in HANDOFF.md, docs/SpritersResourceAssets.md, sprite_inventory.json, git history, or anywhere on this machine - documented as unavailable, decision 2 in DECISIONS-028.md. AC3 met: read_community_sources.py and index_community_references.py ran exit 0 against the restored folder (plus extract_skrybe_mechanics.py and index_quest_objectives.py, exit 0); all tracked files under docs/community and Assets/AzureDreams/Data/Community byte-identical afterwards except the one SkrybeMechanics.json rewrite, reverted. integrate_community_assets.py not run: writes into Assets/ and needs ad_state_display/, azure_dreams_3d_models/, azure_main/ which do not exist on this machine (decision 3). Evidence: Validation/CommunityRestore/ (checks.md, restored_files.sha256, scratch logs). No Assets/ changes, no Unity, no Play mode.

2026-12-06 owner decisions: (3 option A) the committed 519,581-byte Items List (SHA-256 48eb478f...) is canonical; its manifest entry was regenerated in docs/community/source_manifest.json, its Assets/AzureDreams/Data/Community copy, and the integration_manifest.json record, and the file was restored to ~/git/community (2,668 files verified). (4) the partial sprite pack (2,658 of 4,414 frames) is accepted. (5) integrate_community_assets.py is left unproven: it writes into Assets/ and needs ad_state_display, azure_dreams_3d_models and azure_main, tracked under TASK-022.

2026-12-06: all nine manifest entries verify against docs/community/source_manifest.json in .tools/community (the folder moved there from ~/git/community).
<!-- SECTION:NOTES:END -->
