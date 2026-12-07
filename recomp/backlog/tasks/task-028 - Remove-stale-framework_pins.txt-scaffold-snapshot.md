---
id: TASK-028
title: Remove stale framework_pins.txt scaffold snapshot
status: Done
assignee: []
created_date: '2026-10-16 03:21'
labels: []
milestone: m-1
dependencies:
  - TASK-020
documentation:
  - docs/psxrecomp-coupling.md
priority: low
type: chore
ordinal: 31000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-020's psxrecomp coupling inventory (docs/psxrecomp-coupling.md, Removal Order 1) classified `framework_pins.txt` as scaffold-removable-now. It is an "optional scaffold snapshot" per the README; release CI already logs the real gitlink SHAs via `record_pins.sh` and builds whatever the gitlinks resolve to. The file is also already stale: it pins `psxrecomp=54abcb70` while the actual gitlink is `c443bb9f`, and lists a `recomp-ui=<missing>` and a `retcomm-rbengine` this repo does not use. A snapshot that disagrees with the authoritative gitlinks is worse than none.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 framework_pins.txt is deleted from the repo root
- [x] #2 README.md's "Framework pins" paragraph no longer references framework_pins.txt as a thing to consult
- [x] #3 A clean cmake configure and build succeeds (the build never reads this file, so no screenshot verification is needed)

<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Deleted `framework_pins.txt` and trimmed the "Framework pins" paragraph in README.md to drop the reference to the removed snapshot. Build verification re-run by hand (see commit), since the first run was agent-attested only.
<!-- SECTION:NOTES:END -->
