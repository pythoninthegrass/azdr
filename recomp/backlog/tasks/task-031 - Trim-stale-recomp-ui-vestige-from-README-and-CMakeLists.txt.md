---
id: TASK-031
title: Trim stale recomp-ui vestige from README and CMakeLists.txt
status: Done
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
- [x] #1 README.md's "built on ... recomp-ui" claim and the Retro-Launcher recomp-ui screenshot alt-text are corrected to match reality (no recomp-ui dependency in this repo)
- [x] #2 Any remaining stale recomp-ui=<missing> line in framework_pins.txt is removed if that file still exists at this point
- [x] #3 The commented-out netplay/PSX_RECOMP_UI blocks in CMakeLists.txt are removed (optional cleanup, since PSX_RECOMP_UI is already forced OFF and inert)
- [x] #4 A clean cmake configure and build succeeds with behavior unchanged (PSX_RECOMP_UI was already OFF)
- [x] #5 A boot-to-title-screen screenshot is taken as a safety net since CMakeLists.txt is touched
<!-- AC:END -->

## Implementation Notes
<!-- SECTION:NOTES:BEGIN -->
framework_pins.txt no longer exists (removed in a2e707d, TASK-028 already landed), so AC#2 is satisfied vacuously.
README: dropped the "and recomp-ui" link from the built-on line and trimmed the Retro-Launcher screenshot alt-text from "...next to a title's recomp-ui launcher" to "...next to a title's launcher"; left the "optional `recomp-ui`" note in the Framework pins paragraph since recomp-net is genuinely nested and recomp-ui remains a real optional submodule concept.
CMakeLists.txt: removed the commented-out netplay block (PSX_NETPLAY) and the commented ENABLE_NETPLAY_IF_PRESENT/NETPLAY_LOBBY_URL/ENABLE_SETUP_WIZARD lines in psxrecomp_add_game_runtime; kept the live PSX_RECOMP_UI OFF flag since it is load-bearing for forcing the framework default.
Verified with a clean cmake configure + build of psx-runtime in build-verify (added -DPSX_REWIND=OFF; the rewind default needs retcomm-rbengine, unrelated to this change) and a headless boot-to-title screenshot at .tools/title.png (320x224, ~89% nonzero pixels, bright logo region in the top third) — runtime stopped and build-verify is gitignored.
<!-- SECTION:NOTES:END -->
