---
id: TASK-028
title: Restore the community raw-sources folder
status: To Do
assignee: []
created_date: '2026-12-06 20:40'
updated_date: '2026-12-06 20:40'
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
- [ ] #1 The five committed source documents are present in ~/git/community/ with SHA-256s matching source_manifest.json
- [ ] #2 The sprite PNG pack is restored with hashes matching sprite_inventory.json or documented as unavailable with the reason
- [ ] #3 index_community_references.py and read_community_sources.py run against the restored folder
<!-- AC:END -->
