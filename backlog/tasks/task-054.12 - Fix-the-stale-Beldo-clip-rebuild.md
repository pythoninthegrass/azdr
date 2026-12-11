---
id: TASK-054.12
title: Fix the stale Beldo clip rebuild
status: To Do
assignee: []
created_date: '2026-12-11 21:04'
labels:
  - upstream-review
  - tower
  - story
dependencies:
  - TASK-053
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
parent_task_id: TASK-054
priority: low
ordinal: 100600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
MonsterTurnSpriteView.Beldo.cs:61 returns early with 'if (_beldoSprites != null) return true;', so a rebuild after an art change keeps stale _beldoClips (line 46) and can leave a null reference. Upstream's RebuildRetailBeldo fixes this (upstream range, MonsterTurnSpriteView.Beldo.cs). It may be related to TASK-053 (Beldo renders as a gourd mesh in WebGL), so read that task first and confirm whether the two share a cause before coding.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Changing the art mode rebuilds Beldo's sprites and clips without a stale reference
- [ ] #2 The relation to TASK-053 is recorded
- [ ] #3 An EditMode test covers a rebuild after the sprites were already built
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Read TASK-053 and the Beldo sprite build. 2. Write a failing test for a rebuild with sprites already set. 3. Port RebuildRetailBeldo. 4. Run the EditMode suite.
<!-- SECTION:PLAN:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
