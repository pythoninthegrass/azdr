# AGENTS.md

This file provides guidance to AI agents when working with code in this repository.

## Community walkthrough reference

[`../docs/walkthrough.md`](../docs/walkthrough.md) is a reformatted GameFAQs FAQ (item effects, per-floor monsters, fusing, town builds, quest items). It is community knowledge, not verified disc fact. Don't `Read` it whole (about 128 KB): `rg -n '^#{2,5} ' ../docs/walkthrough.md` for headings, or grep a name, then `Read` with `offset`/`limit`. Details: [`docs/development.md#community-walkthrough`](docs/development.md#community-walkthrough).

## TCP debug servers (native and Beetle)

Live introspection goes through the native (`4370`) and Beetle (`4380`) JSON TCP servers, not RetroArch. Prefer the `psxdebug` MCP server (`scripts/debug_mcp.py`, `.mcp.json.example`) over shelling out to `psxrecomp/tools/debug_client.py`/`scripts/debug_tcp.py`, which remain a fallback. Ports are per-run, so take them from the task notes. Don't `Read` `psxrecomp/docs/TCP_COMMANDS.md` whole; `rg` it. If a server can't answer a question, add a command instead of using `printf`. Wire protocol, command groups, client usage, divergence hunts, output-encoding rationale (compact tabular JSON, not TOON), and the `opencode.jsonc` MCP config schema (which differs from `.mcp.json` — a mismatched entry is silently dropped): [`docs/mcp.md`](docs/mcp.md).

## Ghidra

`task re:import` builds a persistent, gitignored Ghidra project at `ghidra/projects/AzureDreams.gpr` from `disc/SLUS_006.14` plus `symbols.toml`/`seeds/ghidra_funcs.txt`, importing the boot EXE and a RAM-sized memory map so static analysis can reach resident code `psxrecomp/tools/overlay_xref.py` can't (it only indexes captured overlay bodies). `task re:disasm -- <va>` and `task re:decompile -- <va>` query it; the project can also be opened in the Ghidra GUI, or queried in-session through the `ghidra` MCP server (registered in `opencode.jsonc`, schema differs from `.mcp.json` — see [`docs/mcp.md`](docs/mcp.md)). The MCP server holds an **exclusive** project lock while connected, so `task re:import`/`re:relabel`/`re:disasm`/`re:decompile` fail with `LockException` while it is running — disconnect it first. Details: [`docs/development.md#ghidra`](docs/development.md#ghidra).

For stale OpenCode Ghidra failures, [reconnect the shared-service MCP connection](docs/mcp.md#recovering-a-failed-ghidra-connection-in-opencode); a new chat may not retry it.

## Playtest findings

[`docs/playtests.md`](docs/playtests.md) records what observed playtests (a person plays windowed while an agent watches through the debug server) found: the shell-room redirect behind every room change, the room-warp descriptor requirement, where persistent state lives, and the title-to-Continue recipe. Read it before scripting a route to a game state or staging a room warp.

## Timing reference

[`docs/timing.md`](docs/timing.md) holds the Azure Dreams timing numbers that were measured on this build (frame period, CPU cycle sweep against Beetle, CD seek model, boot frame timeline, interpreter fallback), each with its source and a list of what is not yet measured. Read it before touching timing code or scripting frame-counted input, and add new measurements there; do not quote the Tomba 2 figures in `psxrecomp/docs/internal/FAITHFUL_TIMING_PLAN.md` as Azure Dreams facts.

## Code comments

Keep code comments to one-liners. Investigation findings, root causes, and other long-form context go in the owning Backlog task's notes or a `docs/*.md` file, with a short pointer comment in the code (e.g. `# see docs/development.md#some-anchor`), not a multiline comment block.

## Context7

Always use Context7 MCP for library/API documentation, code generation, and setup or configuration steps, without being explicitly asked.

### Libraries

- amoffat/sh
- decompollaborate/rabbitizer
- godotengine/godot-docs
- j178/prek
- mrlesk/backlog.md
- retroportingtoolkit/psxrecomp
- retroportingtoolkit/retro-launcher
- websites/libretro
- websites/psx-spx_consoledev_net
- websites/taskfile_dev

<!-- BACKLOG.MD MCP GUIDELINES START -->
<!-- backlog.md-instructions-version: 1.48.0 -->

## Toolchain resolution over ssh

`command -v` in a non-login ssh shell reports `task`, `rg`, `uv`, `ruff` and `git-lfs` as missing on a machine that has them all, because that shell's `PATH` is only `/usr/bin:/bin:/usr/sbin:/sbin` and mise lives in `~/.local/bin` with its shims elsewhere — probe with `mise exec -- <tool> --version` before concluding a tool is absent. Details, including the stale-shim and `git config --global` probe traps and the openrsync `--rsync-path` corollary: [`docs/development.md#toolchain-resolution-in-a-non-login-shell`](docs/development.md#toolchain-resolution-in-a-non-login-shell).

## Searching gitignored files

Pass `--no-ignore` to `rg` (and `-I` to `fd`) when searching this repo. BIOS dumps (`disc/SCPH1001.BIN`, `psxrecomp/bios/*.BIN`), generated sources, and build output are gitignored, so a default search silently skips them and reports them as missing.

<CRITICAL_INSTRUCTION>

## BACKLOG WORKFLOW INSTRUCTIONS

This project uses Backlog.md MCP for all task and project management activities.

**CRITICAL GUIDANCE**

- If your client supports MCP resources, read `backlog://workflow/overview` to understand when and how to use Backlog for this project.
- If your client only supports tools or the above request fails, call `backlog.get_backlog_instructions()` to load the tool-oriented overview. Use the `instruction` selector when you need `task-creation`, `task-execution`, or `task-finalization`.

- **First time working here?** Read the overview resource IMMEDIATELY to learn the workflow
- **Already familiar?** You should have the overview cached ("## Backlog.md Overview (MCP)")
- **When to read it**: BEFORE creating tasks, or when you're unsure whether to track work

These guides cover:

- Decision framework for when to create tasks
- Search-first workflow to avoid duplicates
- Links to detailed guides for task creation, execution, and finalization
- MCP tools reference

You MUST read the overview resource to understand the complete workflow. The information is NOT summarized here.

</CRITICAL_INSTRUCTION>

<!-- BACKLOG.MD MCP GUIDELINES END -->
