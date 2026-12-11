---
id: TASK-012.02
title: Verify the HD monster batch
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-06 00:46'
labels:
  - verification
  - tower
  - hd-art
dependencies: []
references:
  - HANDOFF.md
  - docs/Monsters-Familiars.md
  - docs/Monsters-Familiars.md
parent_task_id: TASK-012
priority: medium
ordinal: 12200
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Part of the upstream [needs test] inheritance (HANDOFF.md entries 2026-11-26 through 2026-12-04): upstream wrote the code but nobody verified it before the fork. Rules: no gameplay in Editor Play on the owner machine; visual checks run against a CLI-built WebGL export on a throwaway port (docs/development.md, 'Driving the WebGL build in a browser') or an owner confirmation session; EditMode failures must be exactly the 13-item baseline; evidence saved under docs/validation/. Scope: the ~8 HANDOFF [needs test] entries covering HD monster grounding, calm idles, pivots, blur/mipMapBias and the depth-volume shader (ActorSpriteDepth _HdVolume).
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
- [ ] #1 Idle, walk and attack are observed in both art modes for the covered monsters and nothing floats
- [ ] #2 Blur stays within the tolerance recorded in the entries
- [ ] #3 The mipMapBias and depth-volume shader changes show no regression
<!-- AC:END -->
