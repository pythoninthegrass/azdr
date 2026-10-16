---
id: TASK-031
title: Trim stale recomp-ui vestige from README and CMakeLists.txt
status: To Do
assignee: []
created_date: '2026-10-16 03:21'
updated_date: '2026-10-16 03:21'
labels: []
milestone: m-1
dependencies:
  - TASK-020
  - TASK-028
documentation:
  - docs/psxrecomp-coupling.md
priority: low
type: chore
ordinal: 34000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-020's psxrecomp coupling inventory (docs/psxrecomp-coupling.md, Removal Order 4) found the `recomp-ui` dependency is not load-bearing: there is no `recomp-ui` submodule in `.gitmodules`, `PSX_RECOMP_UI` is forced OFF in CMakeLists.txt, and the runtime builds without it. The coupling that remains is vestigial: README prose and a Retro-Launcher screenshot alt-text advertising recomp-ui, and (if TASK-028 hasn't already removed framework_pins.txt first) a stale `recomp-ui=<missing>` pin line.

This task depends on TASK-028 landing first if framework_pins.txt still exists when this is picked up -- otherwise the recomp-ui pin line cleanup described there is redundant with this task.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 README.md's "built on ... recomp-ui" claim and the Retro-Launcher recomp-ui screenshot alt-text are corrected to match reality (no recomp-ui dependency in this repo)
- [ ] #2 Any remaining stale recomp-ui=<missing> line in framework_pins.txt is removed if that file still exists at this point
- [ ] #3 The commented-out netplay/PSX_RECOMP_UI blocks in CMakeLists.txt are removed (optional cleanup, since PSX_RECOMP_UI is already forced OFF and inert)
- [ ] #4 A clean cmake configure and build succeeds with behavior unchanged (PSX_RECOMP_UI was already OFF)
- [ ] #5 A boot-to-title-screen screenshot is taken as a safety net since CMakeLists.txt is touched
<!-- AC:END -->
