---
id: TASK-038.02
title: Expose the harness to the page and add the Web-Dev build profile
status: To Do
assignee: []
created_date: '2026-12-07T22:36:00Z'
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
- [ ] #1 In a Web-Dev build, evaluating window.azdrHarness('{"command":"ping"}') in the page returns a JSON ok result
- [ ] #2 A ready flag tells a driver when the bridge is installed so it does not call too early
- [ ] #3 task build:dev produces Build/WebGL-dev-<TAG> and the release Web profile builds without the AZDR_HARNESS define or the bridge
- [ ] #4 The limit for commands that need more than one frame is documented
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
