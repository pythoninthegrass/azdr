---
id: TASK-011.01
title: Verify species abilities and monster specials
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-06 00:46'
labels:
  - verification
  - tower
  - monsters
dependencies: []
references:
  - HANDOFF.md
  - docs/TrapRoomProbabilities.md
  - docs/MonsterTraitsAndAbilities.md
parent_task_id: TASK-011
priority: medium
ordinal: 11100
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Part of the upstream [needs test] inheritance (HANDOFF.md entries 2026-11-26 through 2026-12-04): upstream wrote the code but nobody verified it before the fork. Rules: no gameplay in Editor Play on the owner machine; visual checks run against a CLI-built WebGL export on a throwaway port (docs/development.md, 'Driving the WebGL build in a browser') or an owner confirmation session; EditMode failures must be exactly the 13-item baseline; evidence saved under Validation/. Scope: the ~14 HANDOFF [needs test] entries covering species actions, the Golem/Tyrant/Killer/Stealth specials, passive traits, hidden spells, Dark Wave cost, Picket theft and flee, trap sounds, Go Up/Down motion, egg warming, terraform, spawn alignment and Viper.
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
- [ ] #1 Every species action and monster special in the covered HANDOFF.md entries is observed in the wild and as a familiar
- [ ] #2 Each trap cue is heard per the retail selector table (docs/TrapRoomProbabilities.md)
- [ ] #3 Dark Wave cost, Picket theft and flee, Go Up/Down motion, egg warming, terraform, spawn alignment and Viper behave as their entries claim
- [ ] #4 Discrepancies are recorded with capture evidence; values that stay uncertain are cross-referenced to TASK-006
<!-- AC:END -->
