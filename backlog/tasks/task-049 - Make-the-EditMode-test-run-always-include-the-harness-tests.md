---
id: TASK-049
title: Make the EditMode test run always include the harness tests
status: To Do
assignee: []
created_date: '2026-12-10T04:32:07Z'
labels:
  - harness
  - tooling
dependencies: []
references:
  - Taskfile.yml
  - docs/development.md
  - Validation/TASK-040.02/editmode-full-final.xml
  - >-
    backlog/tasks/task-048 -
    Make-the-harness-state-command-report-the-current-interior.md
priority: medium
type: bug
ordinal: 81600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The harness EditMode tests are compiled only when the AZDR_HARNESS scripting define is active, and `task test` uses whichever build profile is active in the local Editor state. After a release build (Web profile, no AZDR_HARNESS) that profile stays active, so `task test` silently runs about 332 tests instead of 544 or more, the 140 or so harness tests are missing, and the run exits green or with only baseline failures. Found during TASK-048: filtered runs executed 0 tests with exit code 0 and no warning, and the cause was only visible by comparing the suite count with the baseline (Validation/TASK-040.02/editmode-full-final.xml has 472). The Taskfile `test` summary and docs/development.md (Harness section, around the lines saying the default run includes the harness tests because the active profile defines AZDR_HARNESS) currently assume the profile is already right. The workaround used in TASK-048 was activating the Web-Dev profile with `unity run . -- -activeBuildProfile "Assets/Settings/Build Profiles/Web-Dev.asset"`, which changes only local, untracked Editor state.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 After a release `task build` has left the Web profile active, `task test` still runs the harness tests (the results XML contains the AzureDreams.Harness.Tests fixtures).
- [ ] #2 When the harness tests cannot be included, `task test` fails with a clear message instead of reporting a smaller suite as a normal run.
- [ ] #3 A run that executes zero tests fails instead of exiting 0.
- [ ] #4 The Taskfile `test` summary and docs/development.md describe the real behavior, including how the profile is chosen.
- [ ] #5 The mechanism does not leave tracked files modified and does not drive Editor Play mode.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
