---
id: TASK-035
title: Connect a Ghidra MCP server to the persistent project
status: To Do
assignee: []
created_date: '2026-10-16 04:53'
labels: []
dependencies:
  - TASK-033
ordinal: 38000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-033 set up a persistent, gitignored Ghidra project (`ghidra/projects/AzureDreams.gpr`) that can already be opened in the Ghidra GUI. This task wires a Ghidra MCP server to that same project so an agent session can query it directly (disassembly, decompilation, xrefs, labels) instead of going through the one-shot `task re:disasm`/`task re:decompile` headless commands, which was the gap that stalled TASK-018's AC#4 static-analysis attempt.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A Ghidra MCP server is configured and documented for this repo, pointed at ghidra/projects/AzureDreams.gpr
- [ ] #2 An agent can query function disassembly, decompiled C, and cross-references through the MCP tools without running a headless task command
- [ ] #3 docs/development.md documents how to start/connect it and any lock interaction with the headless tasks or the GUI
<!-- AC:END -->
