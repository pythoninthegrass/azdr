---
id: TASK-014.04
title: Verify the web build config and PWA
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-06 00:46'
labels:
  - verification
  - webgl
  - build
dependencies:
  - TASK-010
references:
  - HANDOFF.md
  - docs/Runtime-and-UI.md
  - docs/development.md
parent_task_id: TASK-014
priority: high
ordinal: 14400
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Part of the upstream [needs test] inheritance (HANDOFF.md entries 2026-11-26 through 2026-12-04): upstream wrote the code but nobody verified it before the fork. Rules: no gameplay in Editor Play on the owner machine; visual checks run against a CLI-built WebGL export on a throwaway port (docs/development.md, 'Driving the WebGL build in a browser') or an owner confirmation session; EditMode failures must be exactly the 13-item baseline; evidence saved under docs/validation/. Scope: the ~4 HANDOFF [needs test] entries covering WebOptimizer stripping High, the JsonUtility and link.xml risks, ServiceWorker cache versioning and the quality profile, plus the full-export re-verification of the TASK-008 fix. Blocked on TASK-010: the packager decision changes what ships.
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
- [ ] #1 One full web build completes with no missing serialized fields across the WebOptimizer strip-High, JsonUtility and link.xml risks
- [ ] #2 The ServiceWorker cache version is bumped per deploy and the quality profile applies
- [ ] #3 The TASK-008 fix is re-verified on the full export: no RuntimeError unreachable on the first streamed HD art request and the decoder worker ships and handles gzip blobs
<!-- AC:END -->
