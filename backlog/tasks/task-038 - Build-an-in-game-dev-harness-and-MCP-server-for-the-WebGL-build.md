---
id: TASK-038
title: Build an in-game dev harness and MCP server for the WebGL build
status: To Do
assignee: []
created_date: '2026-12-07T22:35:00Z'
labels:
  - tooling
  - harness
dependencies: []
references:
  - ~/git/megabonk_mods/src/MegabonkLevels.Mod/dev_harness.cs
  - ~/git/megabonk_mods/src/megabonk_harness/mcp_server.py
  - docs/walkthrough.md
  - docs/development.md
priority: high
type: feature
ordinal: 49600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Give agents a typed command channel into the running WebGL build, so tower, familiar and town work can be iterated and verified without hand-driving the game. Modeled on ~/git/megabonk_mods: a transport-independent C# `DevHarness.Run(command)` (reference: src/MegabonkLevels.Mod/dev_harness.cs, harness_command.cs, harness_result.cs, harness_runner.cs) and a Python MCP server wrapping it (src/megabonk_harness/mcp_server.py).

Decisions (owner, 2026-12-07):
- Transport: a WebGL in-page bridge. C# exposes `window.azdrHarness(json) -> json` through a jslib; the MCP server evaluates it in headless Chrome through `chrome-devtools-axi eval`. WebGL has no filesystem, so megabonk's file queue does not apply. Editor Play mode stays off limits on the owner machine because it writes PlayerPrefs.
- Gating: compiled only under an `AZDR_HARNESS` scripting define set by a separate Web-Dev build profile, so the release build contains none of it.
- Scope: core commands (state, teleport, invulnerable, coordinates overlay, log tail and wait, console passthrough, screenshot, freeze and resume) plus tower tools (set floor, set HP and MP, give item, spawn and kill monsters, set seed).
- Oracle: pair the harness with docs/walkthrough.md as a provisional text oracle until save states exist. Community values are provisional, so a mismatch means check the decomp, not a bug (decomp checkout is TASK-036).

Subtasks carry the slices. Build order: command layer, bridge and Web-Dev profile, MCP server, core commands, tower tools, oracle, docs.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 All subtasks are Done
- [ ] #2 An agent can start a Web-Dev build, run harness commands and read results through the MCP server without touching the owner's PlayerPrefs
- [ ] #3 The release build contains no harness code
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
