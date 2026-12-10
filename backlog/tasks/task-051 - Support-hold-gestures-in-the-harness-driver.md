---
id: TASK-051
title: Support hold gestures in the harness driver
status: To Do
assignee: []
created_date: '2026-12-10T06:54:20Z'
labels:
  - tooling
  - harness
dependencies: []
references:
  - docs/development.md
  - >-
    backlog/tasks/task-040.06 -
    Add-hold-Cancel-fast-forward-through-the-floor-40-Beldo-scenes.md
priority: low
type: feature
ordinal: 83600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The harness drives the page only through trusted CDP events, so a hold gesture cannot be expressed. The prologue's hold-Q skip is the known case, and TASK-040.06 (hold-Cancel fast-forward through the floor-40 Beldo scenes) adds another. Today docs/development.md tells the agent to ask the owner. Work out whether a hold can be sent as a keydown, a wait and a keyup through the existing driving tool, or whether a harness command should set the held-input state through the game's own input path. Keep the rule that no OS-level input and no synthetic KeyboardEvent on the canvas is used unless the owner approves it.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A hold of a chosen duration can be sent through the MCP server to a Web-Dev build
- [ ] #2 The prologue hold-Q skip is exercised against a live export with evidence saved under Validation
- [ ] #3 docs/development.md describes the supported hold mechanism and drops the ask-the-owner instruction
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
