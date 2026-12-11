---
id: TASK-012.01
title: Verify the resident sprite batch
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-06 00:46'
labels:
  - verification
  - town
  - art
dependencies: []
references:
  - HANDOFF.md
  - docs/Town-Locations.md
  - docs/Town-Locations.md
parent_task_id: TASK-012
priority: medium
ordinal: 12100
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Part of the upstream [needs test] inheritance (HANDOFF.md entries 2026-11-26 through 2026-12-04): upstream wrote the code but nobody verified it before the fork. Rules: no gameplay in Editor Play on the owner machine; visual checks run against a CLI-built WebGL export on a throwaway port (docs/development.md, 'Driving the WebGL build in a browser') or an owner confirmation session; EditMode failures must be exactly the 13-item baseline; evidence saved under docs/validation/. Scope: the ~45 HANDOFF [needs test] entries covering resident sprite fixes (head stabilization, volume, shadow, idle, size) across Patty, Vivian, Cherrl, Mia, the elders, the children, the women, the hunters, Aura Bike, Gosh, Barry, Fur, Wreath, Weedy, Shiela, Silver, Roost and the pool variants.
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
- [ ] #1 One town walk pass and one pool pass cover Patty, Vivian, Cherrl, Mia, the elders, the children, the women, the hunters, Aura Bike, Gosh, Barry, Fur, Wreath, Weedy, Shiela, Silver, Roost and the pool variants
- [ ] #2 No head morphing, no marching idles and no floating sprites remain
- [ ] #3 Screenshots per group are saved under docs/validation
<!-- AC:END -->
