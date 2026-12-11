---
id: TASK-038
title: Build an in-game dev harness and MCP server for the WebGL build
status: Done
assignee:
  - claude
created_date: '2026-12-07T22:35:00Z'
updated_date: '2026-12-10T06:54:28Z'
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
- [x] #1 All subtasks are Done
- [x] #2 An agent can start a Web-Dev build, run harness commands and read results through the MCP server without touching the owner's PlayerPrefs
- [x] #3 The release build contains no harness code
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Reopened 2026-12-08 for TASK-038.08 (oracle coverage of traps, fusion traits and town building costs). Everything else in the Final Summary still stands; AC #1 is unchecked until 038.08 is Done.

2026-12-10: all eight subtasks (038.01 to 038.08) are Done, so AC #1 is checked and the task is closed again. Known limits are filed as TASK-050 (start a tower run from the harness), TASK-051 (hold gestures) and TASK-052 (oracle unparsed entries); the synchronous bridge limit is by design and documented in docs/development.md.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
All seven subtasks are Done: the C# command layer, the page bridge and Web-Dev profile, the Python MCP server, the core and tower commands, the walkthrough oracle with live item, monster and floor queries, and the operator guide in docs/development.md. An agent can build the Web-Dev profile, open it through the azdr-harness MCP server in an isolated headless Chrome, run commands and read results without Editor Play mode or the owner's browser profile. Release verification (2026-12-08, task build TAG=release-038, Web.asset, no compiler warnings): none of seven harness markers appear in the release export's decompressed data, framework, loader or wasm files, while the Web-Dev export has them as a control; booted headed in an isolated session it exposes no window.azdrHarness, reaches the title screen with Continue greyed out (fresh profile), and the session was torn down cleanly. Evidence: docs/validation/TASK-038/. The default EditMode run keeps exactly the 13-item baseline failures. Open limits: tower-only commands (floor, hp, mp, give, take, spawn, kill, seed, teleport cell) are covered by EditMode tests and refusal checks only, because a headless run cannot start a tower run; the oracle does not yet parse traps, fusion results or town building costs.

Update 2026-12-10: TASK-038.08 extended the oracle to traps, fusion traits and town building costs, so all eight subtasks are Done. Remaining limits are tracked in TASK-050, TASK-051 and TASK-052.
<!-- SECTION:FINAL_SUMMARY:END -->
