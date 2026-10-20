---
id: TASK-041
title: >-
  Add a fingerprinted task build to taskfile.yml for the debug-tools runtime
  build
status: To Do
assignee: []
created_date: '2026-10-20 05:01'
labels: []
milestone: m-1
dependencies: []
references:
  - >-
    backlog/tasks/task-006 -
    Verify-and-close-boots-to-title-screen-under-both-BIOS-backends.md
  - >-
    backlog/tasks/task-018 -
    Reachable-game-state-anchors-for-scripted-verification.md
  - >-
    backlog/tasks/task-031 -
    Trim-stale-recomp-ui-vestige-from-README-and-CMakeLists.txt.md
  - 'https://github.com/go-task/task/issues/1046'
documentation:
  - taskfile.yml
  - docs/development.md
  - README.md
  - 'https://taskfile.dev/docs/guide'
priority: medium
ordinal: 45000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
`task run` launches `build-verify/Azure_Dreams` and passes `--debug-port 4370`, but nothing in `taskfile.yml` or `taskfiles/` creates `build-verify`. It exists only because someone ran cmake by hand with options that are recorded nowhere except backlog task notes. The README quick start configures `build-release` with no options, which leaves `PSX_DEBUG_TOOLS` OFF; that build has no TCP debug server, so `--debug-port` does nothing and the psxdebug MCP tools (ping, screenshot, press, read_ram) cannot connect. Observed 2026-10-19 during TASK-030 verification: a default Release configure produced a binary with no listener on :4370; reconfiguring with `-DPSX_DEBUG_TOOLS=ON -DPSX_REWIND=OFF` brought the debug server up.

Goal: a `build` task in `taskfile.yml` that configures and builds the `psx-runtime` target into `build-verify` with the debug server compiled in, and skips itself when nothing it depends on has changed. The user asked that up-to-date detection use Taskfile fingerprinting (`sources` + `generates`, with the default checksum method, so `task build --status` reports whether a rebuild is needed). Reference: https://taskfile.dev/docs/guide (Fingerprinting).

Context a fresh implementer needs:
- Required cmake options: `-DPSX_DEBUG_TOOLS=ON` (debug server) and `-DPSX_REWIND=OFF`. TASK-006 and TASK-031 record REWIND=OFF as needed because the optional retcomm-rbengine submodule is absent, but a default PSX_REWIND=ON configure and build also succeeded on 2026-10-19, so confirm whether the option is still required before documenting the reason.
- TASK-018 notes that build-verify's compile flags may not actually define PSX_DEBUG_TOOLS even though the CMake cache shows ON, which affects P1 pad routing (see docs/development.md, PSX_DEV_INPUT). Do not change that behavior here; just do not document it incorrectly.
- Build inputs include CMakeLists.txt, game.toml, game_options.toml, VERSION, generated/ (committed recompiled C), and the psxrecomp submodule (runtime and cmake). Decide the exact `sources` list by checking what the configure and build actually read.
- Project rule: never use `{{.HOME}}` or any template var that expands to an absolute path in `vars` or `dir` (go-task/task#1046, SmartJoin strips the leading slash and creates a `home/` clone at the repo root). Use `$HOME` or relative paths.
- Out of scope: changing `task run`, the README Quick start release build, or the runtime/submodule.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 From a checkout with no build-verify directory, `task build` configures and builds psx-runtime into build-verify, and launching the resulting binary with `--debug-port 4370` makes the psxdebug `ping` tool answer
- [ ] #2 Running `task build` a second time with no input changes is skipped as up to date, and `task build --status` exits 0
- [ ] #3 Editing a tracked build input (for example a file under generated/ or CMakeLists.txt) makes the next `task build` rebuild, and `task build --status` exits non-zero beforehand
- [ ] #4 The declared sources cover every input that changes the binary, including the psxrecomp submodule runtime and cmake files, and the generates entry names the built executable so deleting it forces a rebuild
- [ ] #5 No `{{.HOME}}` or other absolute-path template var appears in any vars or dir field, and no `home/` directory appears at the repo root after running the task
- [ ] #6 `task --list` shows `build` with a description that states it enables the debug server for `task run` and the psxdebug tools
- [ ] #7 README.md or docs/development.md documents `task build`, why PSX_DEBUG_TOOLS is ON and what PSX_REWIND=OFF is for (verified, not copied from older task notes), and that `task run` needs the build-verify binary this task produces
<!-- AC:END -->
