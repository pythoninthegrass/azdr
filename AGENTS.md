# AGENTS.md

This file provides guidance to AI agents when working with code in this repository.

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
