---
id: TASK-011.05
title: Verify return magic and elevator crystals
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-06 00:46'
labels:
  - verification
  - tower
dependencies: []
references:
  - HANDOFF.md
  - docs/Monsters-Familiars.md
parent_task_id: TASK-011
priority: medium
ordinal: 11500
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Part of the upstream [needs test] inheritance (HANDOFF.md entries 2026-11-26 through 2026-12-04): upstream wrote the code but nobody verified it before the fork. Rules: no gameplay in Editor Play on the owner machine; visual checks run against a CLI-built WebGL export on a throwaway port (docs/development.md, 'Driving the WebGL build in a browser') or an owner confirmation session; EditMode failures must be exactly the 13-item baseline; evidence saved under docs/validation/. Scope: the ~4 HANDOFF [needs test] entries covering return magic rides with 0/1/2 familiars, genus-colored elevator crystals with orbit and half-size familiar and shadow restoration, and pentagram/shaft/ascent timing.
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
- [ ] #1 Elevator rides complete with 0, 1 and 2 familiars
- [ ] #2 Genus-colored crystals, the orbit, the half-size familiar and the shadow restored on the next floor are observed
- [ ] #3 Pentagram, shaft and ascent timing match the entries
<!-- AC:END -->
