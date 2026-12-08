---
id: TASK-040.04
title: Reconcile upstream monster palette and shader changes
status: To Do
assignee: []
created_date: '2026-12-08T19:48:47Z'
labels:
  - upstream-review
dependencies: []
references:
  - https://github.com/pythoninthegrass/azdr/issues/9
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/commit/d180f0f92e86dc3b3cfabb4bed3837766960a02b
documentation:
  - docs/Monsters-Familiars.md
  - docs/HD-Art.md
parent_task_id: TASK-040
priority: medium
type: enhancement
ordinal: 63600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Upstream centralized part of monster palette handling and added a shared shader include. Determine whether its palette behavior fixes a rendering gap in AZDR before porting it, including interactions with Flame fire, fusion glow, and sprite depth.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Document which upstream palette and shader changes are already covered, needed, or specific to upstream.
- [ ] #2 Applicable visual fixes are present and Classic and Reimagined monster variants retain the expected enemy and elemental colors, Flame rendering, fusion glow, and depth behavior in WebGL.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
- [ ] #6 Leave the shared GitHub issue open. Once all subtasks are Done, only TASK-040's final commit message ends with `Closes #9`.
<!-- DOD:END -->
