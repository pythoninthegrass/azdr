---
id: TASK-037
title: MCP server wrapping psxrecomp TCP debug servers
status: Done
assignee: []
created_date: '2026-10-16 16:17'
updated_date: '2026-10-16 16:47'
labels: []
dependencies: []
references:
  - psxrecomp/docs/TCP_COMMANDS.md
  - scripts/debug_tcp.py
  - psxrecomp/tools/debug_client.py
modified_files:
  - scripts/debug_mcp.py
  - scripts/test_debug_mcp.py
  - .mcp.json.example
  - docs/development.md
  - AGENTS.md
priority: medium
type: task
ordinal: 40000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Live introspection of the native (port 4370) and Beetle (port 4380) debug servers currently goes through ad-hoc Bash invocations of scripts/debug_tcp.py or psxrecomp/tools/debug_client.py — one process per command, a fresh socket each time (losing the documented ConnectionDropped retry behavior), and hand-formatted hex params. This is slow and repetitive during live/static dual investigation sessions (the Ghidra side already has an MCP server; the live side doesn't).

Add a dedicated MCP server that wraps the existing psxrecomp TCP debug protocol (psxrecomp/docs/TCP_COMMANDS.md, 371 commands total) as MCP tools, so an agent can call them directly instead of shelling out per command. It must reuse scripts/debug_tcp.py's DebugClient rather than reimplementing the JSON-over-newline protocol, keep a persistent connection per target across calls, accept addresses as int or hex string, and cover the common command families (read/write RAM, input/press, input routing, savestate, wtrace, screenshot, overlay status) as typed tools plus a generic pass-through for the remaining index-only commands. Target server ports are per-run and must be configurable per session, not hardcoded.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 New MCP server script wraps scripts/debug_tcp.py's DebugClient (no protocol reimplementation) and is runnable as a uv PEP 723 script per the project's scripts/ convention
- [x] #2 Server supports both native (default port 4370) and Beetle (default port 4380) targets, with host/port overridable per session since ports are per-run
- [x] #3 Connection is lazy and persists across tool calls for a given target; the documented ConnectionDropped retry-once behavior is preserved
- [x] #4 Typed tools exist for: ping, read_ram, write_ram, press/set_input/clear_input, input routing (clear+append+start), savestate save/load/status, wtrace_range/dump/clear, screenshot (returned as image content), overlay_loader_status/overlay_static_entries
- [x] #5 A generic pass-through tool exists for sending any other command by name with arbitrary params, covering commands not given a typed tool
- [x] #6 A discovery tool lists available commands (name, which server(s) register it, whether TCP_COMMANDS.md has prose for it), sourced from the generated command index in psxrecomp/docs/TCP_COMMANDS.md
- [x] #7 Address parameters accept either an int or a 0x-prefixed hex string
- [x] #8 Automated tests cover the server's tool behavior against a fake in-process TCP server (connection lifecycle, param formatting, error propagation, reconnect-after-drop), following the pattern of existing scripts/test_ghidra_*.py tests
- [x] #9 docs/development.md#tcp-debug-servers-native-and-beetle and the CLAUDE.md TCP section note that the MCP server is the preferred path and the raw debug_client.py/debug_tcp.py route remains a fallback
- [x] #10 .mcp.json.example gains an entry for the new server
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Reuse scripts/debug_tcp.py's DebugClient (owns the JSON-over-newline protocol + ConnectionDropped retry) instead of reimplementing it or importing psxrecomp/tools/debug_client.py.
2. Write scripts/debug_mcp.py as a PEP 723 script (mcp>=2.3.0,<3, python-decouple) exposing an MCPServer("psxrecomp-debug") with:
   - get_client(target) returning a cached, lazily-connected DebugClient per ("native"|"beetle") target; host/port read from DEBUG_MCP_{NATIVE,BEETLE}_{HOST,PORT} env vars (decouple), since ports are per-run.
   - parse_addr() accepting int or hex string for every address param.
   - Typed tools: ping, read_ram, write_ram, press, set_input, clear_input, input_route_clear/append/start, savestate_save/load/status, wtrace_range/dump/clear, screenshot (writes to a temp PNG via screenshot_file, reads it back as an Image, deletes the temp file), overlay_loader_status, overlay_static_entries.
   - call(cmd, params, target) generic pass-through for every other command.
   - list_commands(name) discovery tool parsing TCP_COMMANDS.md's generated "Complete command index" table (regex over the backtick/checkmark rows) for name + native/beetle/documented coverage.
3. TDD: scripts/test_debug_mcp.py spins a real in-process fake TCP server per test (threaded socket, JSON-over-newline) to cover connection laziness/persistence, param formatting (hex addrs, optional-field omission), error propagation (DebugServerError), and reconnect-after-drop (ConnectionDropped simulated by closing the socket mid-request once).
4. Wire it up: .mcp.json.example gets a psxrecomp-debug entry; docs/development.md and AGENTS.md (CLAUDE.md symlink target) note the MCP server as the preferred path, with the raw debug_client.py/debug_tcp.py route as fallback.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-10-16 follow-up (surfaced by TASK-018 session 4 live usage): two gaps fixed. (1) Every tool raised unhandled exceptions straight through, which surfaced to MCP callers as a bare contentless "Error executing tool X" -- no way to distinguish a dead backing process from the known debug_tcp.py ConnectionDropped hiccup from a bad param. `_tool()` now wraps every registered tool so it returns `{"ok": false, "error", "error_type"}` instead of raising; tests updated (test_error_returns_structured_error_dict_instead_of_raising, test_unknown_target_returns_structured_error_dict) in place of the old raise-based assertion. (2) Added a `launch` tool (native only) that cold-boots build-verify/Azure_Dreams and waits for its debug server, redirecting stdout/stderr to <repo>/native_debug.log -- TASK-018 session 4 hit an unexplained native-process death mid-session with nothing captured and had to relaunch via raw Bash/nohup. New tests mock sh.Command (FakeCommand/FakeProc) to cover the happy path and the timeout path without spawning the real binary. scripts/debug_mcp.py's script block now declares `sh` as a dependency (shared with scripts/anchors.py); docs/development.md's MCP-server section updated to mention `launch` and the error-dict contract.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Added `scripts/debug_mcp.py`, a PEP 723 MCP server wrapping psxrecomp's native (4370) and Beetle (4380) TCP debug servers for agent use, replacing ad-hoc `psxrecomp/tools/debug_client.py`/`scripts/debug_tcp.py` shell-outs for live introspection sessions.

**Implementation**
- Reuses `scripts/debug_tcp.py`'s `DebugClient` directly (no protocol reimplementation); `get_client(target)` lazily creates and caches one persistent `DebugClient` per `target` ("native"/"beetle"), so `DebugClient.call()`'s documented `ConnectionDropped` retry-once behavior and server-side state (savestates, input routes) carry across tool calls.
- Endpoints configurable per session via `DEBUG_MCP_{NATIVE,BEETLE}_{HOST,PORT}` env vars (python-decouple), since ports are per-run — set in `.mcp.json`'s `env` block.
- `parse_addr()` accepts an int or hex string (0x-prefixed or bare) for every address param.
- Typed tools: `ping`, `read_ram`, `write_ram`, `press`, `set_input`, `clear_input`, `input_route_clear/append/start`, `savestate_save/load/status`, `wtrace_range/dump/clear`, `screenshot` (writes to a temp PNG via `screenshot_file`, reads it back as an MCP `Image`, deletes the temp file), `overlay_loader_status`, `overlay_static_entries`.
- `call(cmd, params, target)` generic pass-through for any other command.
- `list_commands(name)` discovery tool: regex-parses the "Complete command index (generated)" table in `psxrecomp/docs/TCP_COMMANDS.md` for name + native/beetle/documented coverage (verified against the live doc: 372 rows parsed, matches spot checks for `ping`, `overlay_static_entries`, `screenshot`).

**Tests** — `scripts/test_debug_mcp.py` (30 tests, all passing): a real in-process fake TCP server (threaded socket, JSON-over-newline, per-cmd canned responses) drives every typed tool plus `call`/`list_commands`, covering connection laziness/persistence, target isolation, hex param formatting, optional-field omission, `DebugServerError` propagation, and reconnect-after-drop (socket closed mid-request once, retried transparently).

**Wiring** — `.mcp.json.example` gained a `psxrecomp-debug` entry; `docs/development.md`'s TCP section gained an "MCP server (preferred)" subsection (client section relabeled "fallback"); `AGENTS.md` (the `CLAUDE.md` symlink target) TCP paragraph now points at the MCP server first.

Verified: `uv run scripts/test_debug_mcp.py` → 30 passed; `uv run scripts/debug_mcp.py` starts cleanly over stdio; `ruff format --check` / `ruff check` clean on both new files.
<!-- SECTION:FINAL_SUMMARY:END -->
