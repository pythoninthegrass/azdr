---
id: TASK-038.03
title: >-
  Build the Python MCP server that drives the harness through
  chrome-devtools-axi
status: Done
assignee:
  - claude
created_date: '2026-12-07T22:36:00Z'
updated_date: '2026-12-07T23:37:00Z'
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
modified_files:
  - .mcp.json
  - tools/azdr_harness/
  - tools/azdr_harness_mcp.py
  - tools/tests/test_azdr_harness_axi.py
  - tools/tests/test_azdr_harness_serve.py
  - tools/tests/test_azdr_harness_session.py
  - tools/tests/test_azdr_harness_server.py
  - docs/development.md
  - docs/validation/TASK-038.03/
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
- [x] #1 An MCP client can open a Web-Dev build, wait for the bridge, call ping and state and get typed results
- [x] #2 screenshot returns the PNG inline and saves it under a gitignored evidence directory
- [x] #3 log_tail and log_wait read the captured console with since-launch filtering and regex validation
- [x] #4 The server refuses to run against a build whose bridge is absent and never reloads a booted page
- [x] #5 Helper logic has offline unit tests in tools/tests/ and the server is registered in .mcp.json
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
1. Layout: package `tools/azdr_harness/` (axi.py, serve.py, session.py, server.py) plus a PEP 723 launcher `tools/azdr_harness_mcp.py` (deps: mcp>=2.3,<3) registered in a new `.mcp.json` as `uv run --script tools/azdr_harness_mcp.py`. No pyproject or uv.lock change; server tests use importorskip("mcp").
2. Observed chrome-devtools-axi formats (probed against the 038.02 dev build): `eval` prints `result: "<JSON-string-literal>"`, so returning `JSON.parse(window.azdrHarness(...))` needs two json.loads; a page exception prints `error: "..."` plus `code:`; `console` prints `msgid=N [type] text` lines with `Showing a-b of N (Page p of P)` paging via `--limit/--page`.
3. Console deviation from the task text: use axi's own `console` listing instead of a debug.html page-level array. The listing already holds every message since page open with no template change; the server tracks how many messages it has seen and a launch index so `since_launch` filters to the current page session.
4. Tools: open_build(build_dir), close_build, ping, state, command(name, args) generic for later slices, screenshot (PNG inline plus saved under gitignored Logs/harness/screenshots), log_tail(pattern, since_launch, max_lines), log_wait(pattern, timeout, since_launch).
5. Guards: refuse a build whose unity-build.provenance.json profile is not Web-Dev (static check), and refuse after boot if window.azdrHarnessReady never becomes true (runtime check); open_build on an already open session errors instead of reloading; nothing ever calls axi reload or re-navigates a booted page.
6. Static server: serve.py applies Content-Encoding br for .br, COOP/COEP, and 206 range requests, on a free ephemeral port bound to 127.0.0.1.
7. Tests first under tools/tests/ (offline, fake runner): parse_eval, parse_console, regex validation, log filtering with since_launch, provenance check, range/br/COOP headers against a real local server on a tmp dir, session guards (no reload, double open refused, bridge-absent refused), server tool registration.
8. Verify end to end: drive the MCP server over stdio against Build/WebGL-dev-harness-check (ping, state, screenshot, log_wait) and against a build lacking the bridge (release export from 038.02 if still present). Evidence under docs/validation/TASK-038.03. Never Play mode.
9. Commit with conventional commits, no attribution trailer.
<!-- SECTION:PLAN:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Added the azdr-harness MCP server: package tools/azdr_harness/ (axi.py wraps chrome-devtools-axi in an isolated session, serve.py serves an export with br encoding, COOP/COEP and 206 range support on a free loopback port, session.py holds the guards, server.py defines the tools) plus the PEP 723 launcher tools/azdr_harness_mcp.py, registered in a new .mcp.json. Tools: open_build, close_build, ping, state, command(name, args), screenshot, log_tail, log_wait. open_build refuses an export not built with the Web-Dev profile (via unity-build.provenance.json), refuses when window.azdrHarnessReady never becomes true, and refuses a second open until close_build; there is no reload or navigate helper anywhere. Screenshots return inline and save under gitignored Logs/harness/screenshots/. No pyproject or uv.lock change.

Deviation from the task text: console capture uses axi's own `console` listing instead of a debug.html page-level array; it already holds every message since page open with no template change, and since_launch filters to the current page session.

Verification: 32 offline tests in tools/tests/ pass (axi parsing, console paging, serve headers and ranges, session guards with a fake axi, tool registration). End to end over stdio MCP against Build/WebGL-dev-harness-check: a release export is refused, ping before open errors, open_build then ping returns pong, state returns scene ReimaginedDemo and harness version 1, an unknown command and a bad regex are tool errors, a second open is refused, log_wait and log_tail return console lines, screenshot returns an inline PNG, close_build tears down. Transcript and screenshot in docs/validation/TASK-038.03/. The runtime bridge-absent path (page boots but the flag never appears) is covered by a unit test only; the end-to-end refusal used the static provenance check. DoD #1: no C# or Unity files changed in this task, so the EditMode run was not repeated; the baseline from TASK-038.02 stands. Gameplay was driven only in a CLI-built export, never Play mode.

Notes for follow-ups: the ruff config that applies here enforces PLW1510 and import sorting; code is ruff-formatted. TASK-038.04 commands can be called through the generic command tool before they get dedicated wrappers.
<!-- SECTION:FINAL_SUMMARY:END -->
