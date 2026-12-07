---
id: TASK-039.01
title: Provide setup-only Ghidra MCP prerequisite task
status: Done
assignee:
  - Assistant
created_date: '2026-10-19 21:45'
updated_date: '2026-10-19 21:50'
labels: []
dependencies: []
references:
  - AGENTS.md
modified_files:
  - taskfiles/re.yml
  - docs/mcp.md
parent_task_id: TASK-039
ordinal: 43000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Ghidra MCP exits because its extension JAR is missing. Provide a setup-only task for preparing the project and extension without launching a stdio server, then verify the prerequisites on this host.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 A public setup task prepares Ghidra MCP prerequisites without starting the MCP server.
- [x] #2 Setup instructions use the setup-only command and missing prerequisites are verified or blockers reported.
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Add public re:mcp:setup grouping the existing import and extension-build tasks; make re:mcp depend on it.
2. Replace docs' start-and-stop preparation instructions with the setup-only command.
3. Run setup on this host, inspect prerequisite checks, and report any build/import blockers without launching the MCP server.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
task re:mcp:setup completed successfully on this host: installed JDK/Ghidra were reused, GhidraMCP extension compiled via Gradle, and AzureDreams project imported with 48 labels and 826 seeded functions. Missing extension JAR is now present.

Verified the exact OpenCode launcher command via a real JSON-RPC initialize handshake: ghidra-mcp returned serverInfo successfully. Closed stdin and waited for the test process to exit, releasing the project. git diff --check passes. User's jsonschema 17.2.1 pin in .tool-versions was preserved without modification.

Follow-up recovery: OpenCode's shared service retained the pre-build missing-JAR failure across new chat sessions. An explicit project-scoped POST to /api/experimental/mcp/ghidra/connect with location[directory] reconnected it; omission of location initially returned McpServerNotFoundError. opencode mcp list then reported connected, and the live get_program_info tool verified SLUS_006.14 with 1209 functions. Documented this recovery under docs/mcp.md#recovering-a-failed-ghidra-connection-in-opencode and added a short AGENTS.md backlink at the user's request.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Added task re:mcp:setup to prepare the project and MCP extension without launching a persistent server; re:mcp now depends on it. Updated setup documentation. Ran setup successfully and verified the exact OpenCode command responds to an MCP initialize request. Test process was stopped so OpenCode can reconnect. Preserved the user's .tool-versions change.
<!-- SECTION:FINAL_SUMMARY:END -->
