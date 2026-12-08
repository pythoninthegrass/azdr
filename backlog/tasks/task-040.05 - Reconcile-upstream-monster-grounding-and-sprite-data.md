---
id: TASK-040.05
title: Reconcile upstream monster grounding and sprite data
status: To Do
assignee: []
created_date: '2026-12-08T19:48:47Z'
updated_date: '2026-12-08T22:45:16Z'
labels:
  - upstream-review
dependencies: []
references:
  - https://github.com/pythoninthegrass/azdr/issues/9
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/commit/d180f0f92e86dc3b3cfabb4bed3837766960a02b
  - TASK-012.02
  - TASK-014.03
documentation:
  - docs/Monsters-Familiars.md
  - docs/development.md#release-workflow
parent_task_id: TASK-040
priority: medium
type: bug
ordinal: 64600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The upstream batch changed monster prefabs and their atlas bindings, corrected Weedy's head and floor clipping, and updated RetailActions and Community sprites, importer metadata, and HD definitions for Dragon, Maximum, Noise, and Tyrant. Verify behavior and asset compatibility against AZDR rather than treating matching filenames as evidence. TASK-012.02 covers verification of the previous inherited HD batch.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Determine whether the changed atlas references are required and verify that affected monsters still load the correct sprites in both art modes.
- [ ] #2 Verify Weedy's proportions and monster ground contact during idle, movement, and attacks; fix observed gaps attributable to this upstream batch.
- [ ] #3 Record the disposition of the changed HD definitions and RetailActions and Community sprite imports, and verify any new asset payloads restore through the release bundle.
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

## Comments

<!-- COMMENTS:BEGIN -->
author: Claude
created: 2026-12-08T22:45:16Z

---

From TASK-040.04: a Flame spawned with the harness (floor 1) renders as a flat red and black silhouette with a hard rectangular edge and no HD fire, in Classic and Reimagined, on a build from main without the 040.04 depth change as well. Cause not investigated. Screenshots: Validation/TASK-040.04/*base-classic-flame.png, *base-reimagined-flame.png, *final-reimagined-flame-locate.png. Upstream's Flame prefab _atlas change (d180f0f9) is sprite data in your scope.

---
<!-- COMMENTS:END -->
