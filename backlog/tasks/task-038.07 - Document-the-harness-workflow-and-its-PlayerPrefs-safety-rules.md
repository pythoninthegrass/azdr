---
id: TASK-038.07
title: Document the harness workflow and its PlayerPrefs safety rules
status: Done
assignee:
  - claude
created_date: '2026-12-07T22:36:00Z'
updated_date: '2026-12-08T04:24:08Z'
labels:
  - tooling
  - harness
  - docs
dependencies:
  - TASK-038.03
references:
  - docs/development.md
  - AGENTS.md
  - docs/Runtime-and-UI.md
parent_task_id: TASK-038
priority: medium
type: docs
ordinal: 56600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Write the operator guide: how to build the Web-Dev profile, start the MCP server, run commands, read logs and screenshots, and tear the session down. State the safety rules explicitly: never Editor Play mode on the owner machine; headless Chrome runs in an isolated profile so the game's PlayerPrefs saves never touch the owner's; the AZDR_HARNESS define keeps the harness out of release. Add the section to docs/development.md (and a pointer in AGENTS.md), list the command catalog with examples, and record how the oracle tools are used and why their results are provisional.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 docs/development.md has a harness section covering build, start, commands, logs, screenshots and teardown
- [x] #2 The PlayerPrefs, Play-mode and AZDR_HARNESS safety rules are stated in that section and in AGENTS.md
- [x] #3 The command catalog lists each command with its arguments and an example
- [x] #4 The oracle tools and their provisional status are described
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Added the "Dev harness operator guide" section to docs/development.md: safety rules (no Editor Play mode, isolated throwaway headless Chrome profile for PlayerPrefs, AZDR_HARNESS only in the Web-Dev profile, CDP-only input, never reload a booted page), the build/serve/open/drive/observe/teardown workflow, a 17-row command catalog with arguments, results and examples, and the walkthrough oracle with why its results are provisional. AGENTS.md gets a pointer row and a safety rule. Verified the guide against a live Web-Dev export through the MCP server: the dev-<tag> form of open_build resolves, the town-reachable catalog examples return what the guide says, tower-only commands refuse with the documented error, and screenshots save under Logs/harness/screenshots (docs/validation/TASK-038.07). New text lints clean with markdownlint; AGENTS.md has the same 6 pre-existing errors before and after. Docs only: no source changed since the TASK-038.06 EditMode run (same 13 baseline failures, no new warnings). Not verified here: tower-only commands succeeding (a headless run cannot start a tower run) and a release build lacking the harness (guarded by HarnessBuildProfileTests, not re-checked).
<!-- SECTION:FINAL_SUMMARY:END -->
