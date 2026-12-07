---
id: TASK-039
title: Share Ghidra MCP dotenv configuration across OpenCode and Claude
status: Done
assignee:
  - Assistant
created_date: '2026-10-19 21:40'
updated_date: '2026-10-19 21:41'
labels: []
dependencies: []
references:
  - opencode.jsonc
  - .mcp.json.example
  - scripts/ghidra_install_dir.py
modified_files:
  - .env.example
  - .mcp.json.example
  - opencode.jsonc
  - scripts/ghidra_mcp_env.py
  - scripts/test_ghidra_mcp_env.py
  - taskfiles/re.yml
  - docs/mcp.md
ordinal: 42000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Provide a local .env and tracked .env.example for Ghidra MCP settings used by OpenCode and Claude, without relying on either client's automatic dotenv loading. Preserve platform defaults and existing launch arguments.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Both MCP configurations load shared Ghidra settings from repository .env with environment overrides and platform defaults.
- [x] #2 A tracked .env.example and ignored local .env are provided without exposing secrets.
- [x] #3 Document setup and validate configuration schema and dotenv behavior.
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Add a PEP 723 launcher that reads shared Ghidra settings using the existing python-decouple resolver and execs the unchanged server command.
2. Route OpenCode and Claude template/local configs through it; remove client-side Ghidra environment values that would override .env.
3. Create a documented .env.example and ignored .env with this host's resolved installation path.
4. Test dotenv defaults/precedence and launch argument forwarding without starting Ghidra, validate JSON Schema, and update docs/mcp.md.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Created ignored local .env with the Linux installation path and ignored .mcp.json matching the updated Claude template. Shared launcher uses existing python-decouple settings resolver, avoiding assumptions about V2 background-service dotenv loading. Environment > .env > defaults; no secrets recorded.

Validation: 5 launcher tests, 8 label tests, and 4 overlay tests pass. Real subprocess smoke test forwards a harmless Python command successfully. Full published OpenCode JSON Schema validation passes; local Claude config equals template and both client launch commands match. git check-ignore confirms .env/.mcp.json are ignored; git diff --check passes. Did not start Ghidra or acquire its project lock.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Added shared Ghidra dotenv configuration for OpenCode and Claude. Both client configs now invoke a small PEP 723 launcher which reuses platform defaults and honors process-environment overrides. Provided tracked .env.example and ignored, populated local .env/.mcp.json. Documented setup, precedence, prerequisite preparation and exclusive project locking; added launcher coverage to re:test. All 17 helper tests, subprocess smoke test, published JSON Schema validation and config consistency checks pass. Ghidra runtime connection was intentionally not started.
<!-- SECTION:FINAL_SUMMARY:END -->
