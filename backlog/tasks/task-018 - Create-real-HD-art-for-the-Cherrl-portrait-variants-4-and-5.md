---
id: TASK-018
title: Create real HD art for the Cherrl portrait variants 4 and 5
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-06 00:46'
labels:
  - town
  - art
dependencies: []
references:
  - HANDOFF.md
  - docs/Story-Events.md
priority: low
ordinal: 18000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Cherrl portrait variants 4 and 5 currently borrow variant 3; they need dedicated HD art. Follow the Reimagined path convention (same relative path under Reimagined/, loaded with AssetMode.Load, never Resources.Load at runtime).
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Variants 4 and 5 use dedicated HD art instead of borrowing variant 3
- [ ] #2 The art follows the Reimagined path convention and loads through AssetMode.Load
- [ ] #3 The portraits render in the town portrait pipeline
<!-- AC:END -->
