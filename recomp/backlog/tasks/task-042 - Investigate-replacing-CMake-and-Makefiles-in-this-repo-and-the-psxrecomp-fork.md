---
id: TASK-042
title: Investigate replacing CMake and Makefiles in this repo and the psxrecomp fork
status: To Do
assignee: []
created_date: '2026-10-20 05:03'
labels: []
milestone: m-1
dependencies:
  - TASK-041
references:
  - backlog/tasks/task-020 - psxrecomp-coupling-inventory-and-removal-order.md
  - >-
    backlog/tasks/task-041 -
    Add-a-fingerprinted-task-build-to-taskfile.yml-for-the-debug-tools-runtime-build.md
  - >-
    backlog/tasks/task-003 -
    Build-the-psx-beetle-Beetle-PSX-mednafen-psx-oracle-on-macOS.md
  - 'https://github.com/pythoninthegrass/psxrecomp'
documentation:
  - docs/psxrecomp-coupling.md
  - CMakeLists.txt
  - taskfile.yml
  - psxrecomp/docs/beetle-macos.md
priority: low
ordinal: 46000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Lance wants to move away from Makefiles and CMake where possible, and intends to streamline his psxrecomp fork considerably, including its task runners. This task produces the investigation and recommendation that a later implementation task would act on; it does not replace any build system itself.

Why an investigation first: TASK-020 (docs/psxrecomp-coupling.md) classified the psxrecomp recompiler and runtime, and `psxrecomp_add_game_runtime`, as core until a 1.0.0 release. This repo's own `CMakeLists.txt` is a thin wrapper that includes psxrecomp's CMake to build the runtime, so removing CMake here means replacing build logic that lives in the fork. The fork is the submodule `psxrecomp` (origin git@github.com:pythoninthegrass/psxrecomp.git); any change there lands in the fork and is picked up here by bumping the submodule pin.

Inventory snapshot (2026-10-20, re-verify): this repo owns one build file, `CMakeLists.txt`. Under `psxrecomp/` there are about 62 CMakeLists.txt/.cmake files and 2 Makefile/.mk files. Most are vendored third-party code (recompiler/lib/ELFIO, fmt, toml11, rabbitizer/tables/Makefile, fmt Android.mk) that this project does not own and should not rewrite. The files that are the fork's own are psxrecomp/cmake/*.cmake, psxrecomp/recompiler/CMakeLists.txt, the runtime CMake, and lib/recomp-net and lib/retcomm-rbengine. Also in scope for the inventory: Makefiles or cmake invocations used by tooling and docs (for example the psx-beetle build described in psxrecomp/docs/beetle-macos.md and TASK-003).

Related work: TASK-041 adds a fingerprinted `task build` that wraps the current cmake invocation, so contributors stop typing cmake by hand; this task builds on that entry point and should keep `task build` as the stable interface whatever sits behind it. Taskfile (taskfile.dev) is the project's task runner; the project-wide rule against `{{.HOME}}` in vars/dir (go-task/task#1046) applies to anything added.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 An inventory lists every Makefile, CMakeLists.txt, .cmake and .mk file in this repo and in the psxrecomp fork, split into project-owned versus vendored third-party, with the vendored ones explicitly marked out of scope
- [ ] #2 For each project-owned build file, the inventory states what it does (targets, options, generated-source linking, packaging, cross-compile toolchains) and what depends on it (task runner entries, docs, CI, other tools)
- [ ] #3 At least two replacement approaches for the runtime build are compared on what they would take to keep working: the macOS and Linux native builds, cross-compile toolchains (mingw-w64, osxcross), the psx-beetle oracle build, and `task build` fingerprinting
- [ ] #4 A written recommendation names which build files to remove first, which to keep until the psxrecomp 1.0.0 line, and which fork task-runner entries could be consolidated, with the reasoning and risks for each
- [ ] #5 The findings are saved as a repo doc (docs/*.md) that is linked from this task, and follow-up implementation tasks are created for each recommended step, each with its own verification (clean build plus a boot-to-title screenshot)
- [ ] #6 No build system, CMakeLists.txt, Makefile or submodule pin is changed by this task
<!-- AC:END -->
