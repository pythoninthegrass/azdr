---
id: TASK-035
title: Connect a Ghidra MCP server to the persistent project
status: Done
assignee: []
created_date: '2026-10-16 04:53'
updated_date: '2026-10-16 05:45'
labels: []
dependencies:
  - TASK-033
references:
  - 'https://github.com/LaurieWired/GhidraMCP#mcp-clients'
ordinal: 38000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-033 set up a persistent, gitignored Ghidra project (`ghidra/projects/AzureDreams.gpr`) that can already be opened in the Ghidra GUI. This task wires a Ghidra MCP server to that same project so an agent session can query it directly (disassembly, decompilation, xrefs, labels) instead of going through the one-shot `task re:disasm`/`task re:decompile` headless commands, which was the gap that stalled TASK-018's AC#4 static-analysis attempt.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 A Ghidra MCP server is configured and documented for this repo, pointed at ghidra/projects/AzureDreams.gpr
- [x] #2 An agent can query function disassembly, decompiled C, and cross-references through the MCP tools without running a headless task command
- [x] #3 docs/development.md documents how to start/connect it and any lock interaction with the headless tasks or the GUI
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
GhidraMCP (LaurieWired/GhidraMCP) is the server wired up, headless mode (`--headless`/`--project`), pinned to tag `2.0` — see Final Summary for the completed setup.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Wired a `ghidra` MCP server (headless `ghidra-mcp` from LaurieWired/GhidraMCP, pinned to tag `2.0`) into `.mcp.json`, pointed at the persistent `ghidra/projects/AzureDreams.gpr` project from TASK-033 via `--project`/`--project-name`.

- `taskfiles/re.yml`: added `_build-ghidra-mcp` (builds `GhidraMCP.jar` via `gradlew buildExtension`, gitignored under `ghidra/mcp-extension/`) and `re:mcp` (runs the same server in the foreground for ad hoc testing). Replaced the OS-conditional `GHIDRA_HEADLESS` branch with `GHIDRA_INSTALL_DIR`, resolved by the new `scripts/ghidra_install_dir.py` (python-decouple: `.env`/environment overrides an OS-based default), so Taskfile, scripts, and `.mcp.json`'s `env.GHIDRA_INSTALL_DIR` share one source of truth.
- `.mcp.json`'s `ghidra` entry runs headless over stdio (Claude Code manages the process lifecycle, no port to configure — headless mode starts its own GhidraMCP HTTP backend on an OS-assigned loopback port internally, so there's nothing to collide with the GUI-mode default of 8080 either).
- Verified end to end: an MCP client (stdio, matching `.mcp.json` exactly) listed all 28 tools and called `decompile_function_by_address` for `0x800339ac`, returning the already-labeled `psx_startup` — proof it's reading the real analyzed project (labels + overlays), not a fresh temp re-analysis.
- Documented in `docs/development.md#ghidra`, including the one real gotcha found by testing: the MCP server holds an exclusive project lock for as long as it's connected (`task re:disasm` fails with `LockException` while it's running), unlike the GUI/`-readOnly` headless case — disconnect it before `re:import`/`re:relabel`/`re:disasm`/`re:decompile` or opening the GUI.

Follow-up refinement: trimmed `.mcp.json`'s args by using `ghidra-mcp`'s own env-var fallbacks instead of CLI flags — `GHIDRA_MCP_EXTENSION_JAR` (read in `src/ghidra_mcp/headless.py`) replaces `--extension-jar`, and `GHIDRA_INSTALL_DIR` (consulted by `pyghidra` itself) replaces `--ghidra-install-dir`. `GHIDRA_INSTALL_DIR` is now set as `${GHIDRA_INSTALL_DIR:-/opt/homebrew/opt/ghidra/libexec}` in `.mcp.json`'s `env`, which Claude Code expands at launch from the live shell environment (confirmed via Context7/code.claude.com docs) — so a Linux dev just exports `GHIDRA_INSTALL_DIR` before starting Claude Code instead of editing the file. Re-verified end to end with the trimmed config: 28 tools listed, `decompile_function_by_address` on 0x800339ac still returns `psx_startup`.
<!-- SECTION:FINAL_SUMMARY:END -->
