---
id: TASK-038.01
title: Add the DevHarness C# command layer behind the AZDR_HARNESS define
status: To Do
assignee: []
created_date: '2026-12-07T22:35:00Z'
labels:
  - tooling
  - harness
dependencies: []
references:
  - ~/git/megabonk_mods/src/MegabonkLevels.Mod/dev_harness.cs
  - ~/git/megabonk_mods/src/MegabonkLevels.Mod/harness_command.cs
  - ~/git/megabonk_mods/src/MegabonkLevels.Mod/harness_result.cs
  - ~/git/megabonk_mods/src/MegabonkLevels.Mod/harness_runner.cs
parent_task_id: TASK-038
priority: high
type: task
ordinal: 50600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Transport-independent core. `DevHarness.Run(HarnessCommand) -> HarnessResult` executes on the main thread, with command parsing and a registry of handlers, JSON in and JSON out, and `{ok, error}` results. It mirrors megabonk's dev_harness.cs, harness_command.cs, harness_result.cs and harness_runner.cs but has no file queue. Everything compiles only under `AZDR_HARNESS`. Ships with `ping` and `state` (scene, build info, harness version) so later slices have something to call. Write the EditMode tests first (parse errors, unknown command, result shape, handler exceptions caught and reported).
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 DevHarness.Run parses a JSON command, dispatches to a registered handler on the main thread and returns a JSON result with ok and error fields
- [ ] #2 A handler that throws, an unknown command and malformed JSON each return ok false with a readable error and never throw to the caller
- [ ] #3 ping and state are registered; state reports the scene and harness version
- [ ] #4 All harness code is inside #if AZDR_HARNESS and a build without the define compiles and contains no harness types
- [ ] #5 EditMode tests cover parsing, dispatch, error results and the define gating
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
