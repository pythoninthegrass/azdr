---
id: TASK-012.03
title: Verify the streamed HD art pipeline
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-06 00:46'
labels:
  - verification
  - webgl
  - hd-art
dependencies:
  - TASK-010
references:
  - HANDOFF.md
  - docs/development.md
parent_task_id: TASK-012
priority: high
ordinal: 12300
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Part of the upstream [needs test] inheritance (HANDOFF.md entries 2026-11-26 through 2026-12-04): upstream wrote the code but nobody verified it before the fork. Rules: no gameplay in Editor Play on the owner machine; visual checks run against a CLI-built WebGL export on a throwaway port (docs/development.md, 'Driving the WebGL build in a browser') or an owner confirmation session; EditMode failures must be exactly the 13-item baseline; evidence saved under docs/validation/. Scope: the ~5 HANDOFF [needs test] entries covering the WebGL first-load streamed HD art pipeline (gzip DXT5 mip chains in StreamingAssets/HdArt), the Residents/Minigames/AuraBike/Restaurant/InteriorProps migration, prefetches and the skip-icon pulse. Blocked on TASK-010: the packager decision changes which blobs ship.
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
- [ ] #6 Covered HANDOFF.md [needs test] entries move to Done recently with a date
<!-- DOD:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 WebGL first load swaps Classic to HD for the Monsters HD atlases, Town/InteriorObjects, BuildingExteriors, Residents, Minigames, AuraBike, Restaurant and InteriorProps with no missing-art flash
- [ ] #2 Prefetches and the skip-icon pulse behave per the entries
- [ ] #3 An Editor run with ad_stream_async=1 behaves the same as the export
<!-- AC:END -->
