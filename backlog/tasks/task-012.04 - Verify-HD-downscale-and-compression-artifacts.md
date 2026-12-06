---
id: TASK-012.04
title: Verify HD downscale and compression artifacts
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-06 00:46'
labels:
  - verification
  - hd-art
dependencies: []
references:
  - HANDOFF.md
  - docs/InteriorSurfacesHD.md
  - docs/MonsterHDCoverageAudit.md
parent_task_id: TASK-012
priority: medium
ordinal: 12400
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Part of the upstream [needs test] inheritance (HANDOFF.md entries 2026-11-26 through 2026-12-04): upstream wrote the code but nobody verified it before the fork. Rules: no gameplay in Editor Play on the owner machine; visual checks run against a CLI-built WebGL export on a throwaway port (docs/development.md, 'Driving the WebGL build in a browser') or an owner confirmation session; EditMode failures must be exactly the 13-item baseline; evidence saved under Validation/. Scope: the ~7 HANDOFF [needs test] entries covering HD downscale and compression: interiors/atlas 75 percent, DXT1 opaqueness, portrait blobs, the WebGL DXT5 override and Read/Write off.
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
- [ ] #6 Covered HANDOFF.md [needs test] entries move to Done recently with a date
<!-- DOD:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A per-interior and per-monster visual pass covers the interiors and atlas 75 percent downscale, the DXT1 opaqueness, the portrait blobs, the WebGL DXT5 override and the Read/Write off changes
- [ ] #2 No missing textures and no visible blocking remain
<!-- AC:END -->
