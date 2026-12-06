---
id: TASK-011.03
title: Verify the Beldo confrontation on floors 31 and 40
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-06 00:46'
labels:
  - verification
  - tower
  - story
dependencies: []
references:
  - HANDOFF.md
  - docs/BeldoHomecoming.md
  - docs/BeldoPortraits.md
parent_task_id: TASK-011
priority: high
ordinal: 11300
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Part of the upstream [needs test] inheritance (HANDOFF.md entries 2026-11-26 through 2026-12-04): upstream wrote the code but nobody verified it before the fork. Rules: no gameplay in Editor Play on the owner machine; visual checks run against a CLI-built WebGL export on a throwaway port (docs/development.md, 'Driving the WebGL build in a browser') or an owner confirmation session; EditMode failures must be exactly the 13-item baseline; evidence saved under Validation/. Scope: the ~3 HANDOFF [needs test] entries covering the Beldo confrontation on floor 31 and floor 40, including retail combat sprites in both art modes (fusion with Kewne, sword summon, arm plus sword for the duel, idle laugh, rescue).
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
- [ ] #1 Both Beldo scenes play end to end in a CLI-built WebGL export
- [ ] #2 The 14 plus 3 original lines, the 18 sepia pictures, the 6 voices and SFX 601/602/605 are each observed
- [ ] #3 Seal-circle alignment, egg height, blink 0x818 and the duel sprites in both art modes are checked
- [ ] #4 The Forgive and Never paths both complete
<!-- AC:END -->
