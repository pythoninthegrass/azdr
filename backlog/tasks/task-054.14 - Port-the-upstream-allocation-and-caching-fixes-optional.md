---
id: TASK-054.14
title: Port the upstream allocation and caching fixes (optional)
status: To Do
assignee: []
created_date: '2026-12-11 21:04'
labels:
  - upstream-review
  - performance
dependencies: []
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
parent_task_id: TASK-054
priority: low
ordinal: 102600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Optional, low priority. Upstream cached several per-frame computations without changing behavior: ActorAI.cs _turnIntentIndex and a cached EnemyStepOpen (AZDR's PlannedCell at ActorAI.cs:211 scans the creature list, called from line 228), Movement.cs cached hop state, party flags and blue view, Camera.cs blind-view renderer cache keyed on _player and hierarchyCount (AZDR calls GetComponentsInChildren at Camera.cs:195 on each update), and HomeRoof.cs CachedHomeRank (AZDR reads CurrentHomeRank directly at HomeRoof.cs:10). Each hunk is independent. The memory and preload parts of upstream's optimization batch were declined by the owner and are not part of this task.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Each ported cache keeps behavior identical, covered by the existing EditMode tests staying green
- [ ] #2 The blind-view cache resets when blindness ends or the player changes
- [ ] #3 The measured allocation or time saved is recorded for at least one hunk, or the task is closed as not worth it
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Pick the hunk with the clearest cost (PlannedCell). 2. Add a behavior test that pins the current result. 3. Port the cache. 4. Repeat per hunk only if worthwhile. 5. Run the EditMode suite.
<!-- SECTION:PLAN:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
