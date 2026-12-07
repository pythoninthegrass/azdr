---
id: TASK-038.03
title: >-
  Build the Python MCP server that drives the harness through
  chrome-devtools-axi
status: To Do
assignee: []
created_date: '2026-12-07T22:36:00Z'
labels:
  - tooling
  - harness
  - mcp
dependencies:
  - TASK-038.02
references:
  - ~/git/megabonk_mods/src/megabonk_harness/mcp_server.py
  - ~/git/megabonk_mods/src/megabonk_harness/run.py
  - docs/development.md
  - tools/bump_submodule.py
parent_task_id: TASK-038
priority: high
type: task
ordinal: 52600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The agent-facing side. A Python MCP server (same uvx shape as megabonk's megabonk-mcp, under tools/) with typed tools that wrap the bridge: open and boot a Web-Dev build on a throwaway port using the served-export rules in docs/development.md (Content-Encoding br, COOP and COEP, range requests), call commands through `chrome-devtools-axi eval`, and return screenshots inline. Console capture comes from the page-level arrays the debug.html approach already records, which gives `log_tail` and `log_wait` (regex, since-launch). Never reload a booted page. Add a `.mcp.json` entry and keep the helpers offline-testable with unit tests in tools/tests/.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 An MCP client can open a Web-Dev build, wait for the bridge, call ping and state and get typed results
- [ ] #2 screenshot returns the PNG inline and saves it under a gitignored evidence directory
- [ ] #3 log_tail and log_wait read the captured console with since-launch filtering and regex validation
- [ ] #4 The server refuses to run against a build whose bridge is absent and never reloads a booted page
- [ ] #5 Helper logic has offline unit tests in tools/tests/ and the server is registered in .mcp.json
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
