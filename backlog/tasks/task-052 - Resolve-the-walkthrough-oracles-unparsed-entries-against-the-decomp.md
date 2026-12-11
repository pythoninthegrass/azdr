---
id: TASK-052
title: Resolve the walkthrough oracle's unparsed entries against the decomp
status: To Do
assignee: []
created_date: '2026-12-10T06:54:23Z'
labels:
  - tooling
  - harness
dependencies: []
references:
  - docs/development.md
  - docs/walkthrough.md
  - tools/azdr_harness/oracle.py
priority: low
type: task
ordinal: 84600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The walkthrough oracle lists what it cannot read under `unparsed` with a reason. Today that is five Monster Book entries with no stats because they cannot be obtained as familiars (Takopoo, Mushroom, Maliling, Soil Claw, Lazy Frog) plus the 4.E rows whose wrapped or overrunning names cannot be split reliably; the full list is in the TASK-038.08 section of docs/development.md. Community walkthrough values are provisional, so use the azure-dreams-decomp checkout (now at ~/git/azure-dreams-decomp) to decide for each entry whether the data exists in the decomp, then either supply the values with a decomp citation or record why they stay unparsed. Never guess a value.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Each of the five Monster Book entries without stats is either resolved with a decomp citation or documented as not present in the decomp
- [ ] #2 The 4.E rows with wrapped or overrunning names are either split with a rule backed by the decomp or kept unparsed with a recorded reason
- [ ] #3 The oracle's unparsed list and the docs/development.md text match the result
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
