---
id: TASK-038.07
title: Document the harness workflow and its PlayerPrefs safety rules
status: To Do
assignee: []
created_date: '2026-12-07T22:36:00Z'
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
- [ ] #1 docs/development.md has a harness section covering build, start, commands, logs, screenshots and teardown
- [ ] #2 The PlayerPrefs, Play-mode and AZDR_HARNESS safety rules are stated in that section and in AGENTS.md
- [ ] #3 The command catalog lists each command with its arguments and an example
- [ ] #4 The oracle tools and their provisional status are described
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
