---
id: TASK-054.10
title: Reconcile the resident HD scale JSONs and the Vivian sheet through the bundle
status: To Do
assignee: []
created_date: '2026-12-11 21:04'
labels:
  - upstream-review
  - town
  - assets
dependencies: []
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
parent_task_id: TASK-054
priority: medium
ordinal: 98600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Upstream changed pixelsPerUnitScale in the town resident JSON for far, selfy_equipped and yoda (4.5 to 5.0 or 3.0 to 3.333) and for vivian (4.5 to 3.8858), and replaced StreamingAssets/HdArt/Town/Residents/Retail/vivian.dxt5z with a sheet whose head was shrunk to 0.865 (upstream commit d54da88f). The scale is read at RetailTownResidentSpriteView.cs:106. The JSON and dxt5z payloads are meta-only locally and ship through the release bundle (see TASK-040.05, wedy.dxt5z). The scales and the Vivian sheet must change together. Also add upstream's !this guard in RetailTownResidentSpriteView.Reimagined.cs, which AZDR lacks at line 31. Compare Vivian's proportions against her retail dimensions before accepting the new sheet.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The four resident JSON files and vivian.dxt5z are installed together through the release bundle with the lock updated
- [ ] #2 Vivian's retail proportions are compared with the new sheet and the result is recorded
- [ ] #3 The destroyed-view guard is added to RetailTownResidentSpriteView.Reimagined.cs
- [ ] #4 Evidence is saved under docs/validation for the task
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Fetch the upstream payloads from the upstream commit. 2. Compare Vivian's head and body dimensions with the retail sprite. 3. Install the JSON and sheet and run task bundle:pack. 4. Add the guard with a small test. 5. Check the town residents in a CLI-built WebGL export, not Play mode.
<!-- SECTION:PLAN:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
