---
id: TASK-038.02
title: Expose the harness to the page and add the Web-Dev build profile
status: Done
assignee:
  - claude
created_date: '2026-12-07T22:36:00Z'
updated_date: '2026-12-07T23:17:00Z'
labels:
  - tooling
  - harness
  - webgl
dependencies:
  - TASK-038.01
references:
  - Assets/Settings/Build Profiles/Web.asset
  - taskfile.yml
  - docs/development.md
modified_files:
  - Assets/AzureDreams/Harness/HarnessBridge.cs
  - Assets/Plugins/WebGL/AzureHarness.jslib
  - Assets/Plugins/WebGL/AzureHarness.jslib.meta
  - Assets/Settings/Build Profiles/Web-Dev.asset
  - Assets/Settings/Build Profiles/Web-Dev.asset.meta
  - Assets/Tests/Harness/HarnessBridgeTests.cs
  - Assets/Tests/Editor/HarnessBuildProfileTests.cs
  - Assets/Tests/Editor/HarnessGatingTests.cs
  - taskfile.yml
  - docs/development.md
  - docs/validation/TASK-038.02/
parent_task_id: TASK-038
priority: high
type: task
ordinal: 51600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Bridge and build target. A jslib plus a C# receiver expose `window.azdrHarness(commandJson) -> resultJson` (and a ready flag) so `chrome-devtools-axi eval` can call it. Add a Web-Dev build profile beside Assets/Settings/Build Profiles/Web.asset that sets the `AZDR_HARNESS` scripting define, and a `task build:dev` entry that builds it into Build/WebGL-dev-<TAG>. The release Web profile must not define it. Results that arrive asynchronously (a command that needs several frames) need a poll or callback story; start with synchronous commands and document the limit.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 In a Web-Dev build, evaluating window.azdrHarness('{"command":"ping"}') in the page returns a JSON ok result
- [x] #2 A ready flag tells a driver when the bridge is installed so it does not call too early
- [x] #3 task build:dev produces Build/WebGL-dev-<TAG> and the release Web profile builds without the AZDR_HARNESS define or the bridge
- [x] #4 The limit for commands that need more than one frame is documented
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Bridge pattern (no return pointers): JS `window.azdrHarness(json)` calls a C# static `[MonoPInvokeCallback]` receiver through a function pointer registered at install; C# runs DevHarness.Run and hands the result back through a second jslib call that stores it in a JS variable, which azdrHarness then returns. Synchronous only; `window.azdrHarnessReady` is set true after install.
2. New `Assets/Plugins/WebGL/AzureHarness.jslib` with PluginImporter defineConstraints [AZDR_HARNESS] in its .meta, so the release build does not ship it. C# side `HarnessBridge` in the harness assembly: a testable `Receive(string) -> string` (never throws) plus the WebGL-only installer (`[RuntimeInitializeOnLoadMethod]`, `#if UNITY_WEBGL && !UNITY_EDITOR`).
3. New `Assets/Settings/Build Profiles/Web-Dev.asset` copied from Web.asset: new name and meta guid, `m_HasScriptingDefines: 1`, `m_ScriptingDefines: [AZDR_HARNESS]`. Web.asset stays untouched.
4. `task build:dev` in taskfile.yml: same as `build` with the Web-Dev profile into `Build/WebGL-dev-<TAG>` and Logs/webgl-dev-<TAG>.log.
5. Tests first: HarnessBridge.Receive (ok, malformed, never throws) under the define; a default-assembly test that Web.asset has no AZDR_HARNESS and Web-Dev.asset defines it, and that the jslib meta carries the define constraint.
6. Document the one-frame limit (synchronous commands only; multi-frame work returns a started/pending result that a later command polls) in docs/development.md next to the browser-driving section.
7. Verify with a real CLI build of Web-Dev served on a throwaway port and driven with chrome-devtools-axi eval: ready flag, ping result, and that a release `task build` export has neither the define nor window.azdrHarness. Evidence under docs/validation/TASK-038.02. Never Play mode.
8. Run the default EditMode suite for the 13-failure baseline; commit with conventional commits, no attribution trailer.
<!-- SECTION:PLAN:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Added HarnessBridge (testable Receive plus a WebGL-only installer) and Assets/Plugins/WebGL/AzureHarness.jslib, whose PluginImporter define constraint AZDR_HARNESS keeps it out of release builds. The page gets window.azdrHarness(json) -> json and window.azdrHarnessReady. The bridge passes the command as a malloc'd UTF-8 pointer to a MonoPInvokeCallback receiver, and C# returns the result through AzureHarnessSetResult, so no pointers are returned across the boundary. Added Assets/Settings/Build Profiles/Web-Dev.asset (copy of Web.asset with m_ScriptingDefines [AZDR_HARNESS]) and `task build:dev`. Documented the synchronous one-call limit in docs/development.md.

Verification: a CLI build via `task build:dev TAG=harness-check` served on throwaway port 8765 and driven with chrome-devtools-axi (isolated session on port 9333, stopped afterward): azdrHarnessReady is true, ping returns ok, state reports scene ReimaginedDemo, harness version 1 and platform WebGLPlayer, malformed JSON and an unknown command return ok:false. The boot screenshot shows the intro movie rendering. A release `task build` export contains no azdrHarness, AzureHarnessInstall or harness assembly strings, while the dev export contains all of them. EditMode: 28 of 28 harness tests pass with a temporary define (reverted); the default run has exactly the 13-failure baseline and the release build log has no warnings. Evidence in docs/validation/TASK-038.02/.

For TASK-038.03: chrome-devtools-axi eval JSON-encodes the string result, so the returned text is a quoted JSON string wrapping the harness JSON and needs unwrapping twice. Also fixed the UAC0005 warning that HarnessGatingTests (TASK-038.01) introduced; the earlier recompile checks had not surfaced it, only the build log did.
<!-- SECTION:FINAL_SUMMARY:END -->
