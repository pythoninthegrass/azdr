---
id: TASK-038.01
title: Add the DevHarness C# command layer behind the AZDR_HARNESS define
status: Done
assignee:
  - claude
created_date: '2026-12-07T22:35:00Z'
updated_date: '2026-12-10T06:54:26Z'
labels:
  - tooling
  - harness
dependencies: []
references:
  - ~/git/megabonk_mods/src/MegabonkLevels.Mod/dev_harness.cs
  - ~/git/megabonk_mods/src/MegabonkLevels.Mod/harness_command.cs
  - ~/git/megabonk_mods/src/MegabonkLevels.Mod/harness_result.cs
  - ~/git/megabonk_mods/src/MegabonkLevels.Mod/harness_runner.cs
modified_files:
  - Assets/AzureDreams/Harness/AzureDreams.Harness.asmdef
  - Assets/AzureDreams/Harness/DevHarness.cs
  - Assets/AzureDreams/Harness/HarnessCommand.cs
  - Assets/AzureDreams/Harness/HarnessResult.cs
  - Assets/AzureDreams/Harness/HarnessRunner.cs
  - Assets/Tests/Harness/AzureDreams.Harness.Tests.asmdef
  - Assets/Tests/Harness/DevHarnessTests.cs
  - Assets/Tests/Editor/HarnessGatingTests.cs
  - docs/validation/TASK-038.01/harness-define-set.xml
  - docs/validation/TASK-038.01/editmode-no-define.xml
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
- [x] #1 DevHarness.Run parses a JSON command, dispatches to a registered handler on the main thread and returns a JSON result with ok and error fields
- [x] #2 A handler that throws, an unknown command and malformed JSON each return ok false with a readable error and never throw to the caller
- [x] #3 ping and state are registered; state reports the scene and harness version
- [x] #4 All harness code is inside #if AZDR_HARNESS and a build without the define compiles and contains no harness types
- [x] #5 EditMode tests cover parsing, dispatch, error results and the define gating
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #4 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Decisions (owner, 2026-12-07): harness lives in its own assemblies; JSON via Newtonsoft (already resolved in the package cache as a transitive dependency of the lock file).
2. New asmdef `AzureDreams.Harness` under Assets/AzureDreams/Harness/ with defineConstraints [AZDR_HARNESS], references AzureDreams.Runtime and precompiled Newtonsoft.Json.dll; every .cs file also wrapped in `#if AZDR_HARNESS` (AC #4). Runtime asmdef is not touched.
3. New EditMode test asmdef beside the existing ones, constrained to AZDR_HARNESS and referencing the harness assembly, so the default baseline run does not compile or run it.
4. TDD, tests first: parse errors (malformed JSON, non-object, missing/empty command), unknown command, result shape (command, ok, result|error), handler exception caught and reported, handler registered and dispatched, ping and state shape, define gating (reflection: harness types exist only when the define is set).
5. Implement HarnessCommand (TryParse -> name + JObject args), HarnessResult (Success/Failure/ToJson), HarnessRunner (try/catch around handler), DevHarness (handler registry, Register, Run(string json) -> string and Run(HarnessCommand) -> HarnessResult; ping and state; main-thread note since WebGL is single-threaded and the jslib bridge in TASK-038.02 calls Run synchronously).
6. Verify: run the harness tests with the define set for the Editor, then the default EditMode run and confirm exactly the 13-item baseline, and a compile check without the define showing no harness types and no new warnings.
7. Commit with conventional commits, no attribution trailer; .meta files committed with their assets.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-10: removed the task-specific copy of DoD #3 (WebGL visual check). The Final Summary already recorded it as not applicable to this slice, which has no visual surface; the WebGL evidence lives in TASK-038.02 (docs/validation/TASK-038.02/dev-build-boot.png and dev-build-bridge-eval.txt) and TASK-038.03.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Added the AzureDreams.Harness assembly (defineConstraints AZDR_HARNESS, every file also wrapped in #if AZDR_HARNESS) with HarnessCommand (JSON parse), HarnessResult ({command, ok, result|error}), HarnessRunner (try/catch around handlers) and DevHarness (handler registry, Run(string) -> string and Run(HarnessCommand) -> HarnessResult, ping, state with scene, build info and harness version). JSON uses Newtonsoft referenced only from the harness assemblies; the Runtime asmdef is untouched.

Tests: 22 in AzureDreams.Harness.Tests (parse errors, unknown command, throwing handler, dispatch, result shape, ping, state) plus HarnessGatingTests in the default EditMode assembly, which asserts no harness type is loaded when the define is absent. With the define set for Standalone and WebGL in ProjectSettings (temporary, reverted, not committed): 23 of 23 pass. Without the define: full EditMode run has exactly 13 failures (baseline), the gating test passes, zero compile warnings. Evidence in docs/validation/TASK-038.01/.

Notes for follow-ups: Unity 6 scriptingDefineSymbols keys in ProjectSettings.asset are platform names (Standalone, WebGL), not group ids; the Web-Dev profile in TASK-038.02 should set the define through its profile, and running the harness tests needs the define on the Editor's active target. I did not capture a failing run with the define active before implementing (the first red attempt was blocked by the define not applying), so the red step was only a missing-assembly state. DoD #3 (WebGL visual check) is not applicable to this slice and is left unchecked.
<!-- SECTION:FINAL_SUMMARY:END -->
