---
id: TASK-054.15
title: Port the Frog and Noise pivot JSON and the Koh hit art through the bundle
status: To Do
assignee: []
created_date: '2026-12-11 21:04'
labels:
  - upstream-review
  - monsters
  - assets
dependencies: []
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
parent_task_id: TASK-054
priority: medium
ordinal: 103600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Owner decision 8 (2026-12-11): approved. Upstream re-grounded the Frog and Noise HD monsters (Resources/Reimagined/Monsters/HD/Frog.json and Noise.json; Frog uses a --snap that lowers pivots under floating art, for example 0.0046 to 0.257) and replaced Resources/Reimagined/Tower/KohActionsHD/hit.png (254 KB to 429 KB). AZDR tracks only the .meta files for these; the payloads ship through the release bundle. Owner decision 9 defers the Noise flute cast, so take only the pivot changes from Noise.json and leave the new magic action out, and do not take the install_noise_hd.py flute line. Upstream's grounding method (Tools/ground_monster_hd_pivots.py --snap, measuring empty rows under alpha >= 128) differs from AZDR's tools/ground_hd_monsters.py (median idle gap), so the values cannot be compared directly; verify visually. This continues TASK-040.05 and relates to TASK-012.02.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Frog.json and Noise.json pivot changes and the new hit.png are installed through the bundle with the lock updated
- [ ] #2 The Noise magic (flute) action is not present in the installed Noise.json
- [ ] #3 Frog and Noise no longer float or sink in a visual comparison in a CLI-built WebGL export
- [ ] #4 Evidence is saved under docs/validation for the task
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Fetch the upstream JSON and hit.png from the upstream commit and diff the Noise.json by hand, separating pivots from the magic action. 2. Install the files and run task bundle:pack. 3. Compare grounding visually in a CLI-built WebGL export. 4. Record the evidence.
<!-- SECTION:PLAN:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
