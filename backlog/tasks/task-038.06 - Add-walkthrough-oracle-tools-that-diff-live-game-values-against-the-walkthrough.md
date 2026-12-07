---
id: TASK-038.06
title: >-
  Add walkthrough oracle tools that diff live game values against the
  walkthrough
status: To Do
assignee: []
created_date: '2026-12-07T22:36:00Z'
updated_date: '2026-12-07T22:37:00Z'
labels:
  - tooling
  - harness
  - mcp
  - oracle
dependencies:
  - TASK-038.03
  - TASK-038.04
references:
  - docs/walkthrough.md
  - docs/Monsters-Familiars.md
  - docs/Reference-Sources.md
  - docs/references/ImportedGuides.manifest.json
parent_task_id: TASK-038
priority: medium
type: task
ordinal: 55600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Use docs/walkthrough.md (BSauls v3.0) as a provisional text oracle until save states exist. Parse its fenced item tables and Monster Book stat blocks, per-floor monster lists, trap rules, fusion results and town building costs into queryable data (a parser with tests, output under a gitignored cache). Expose MCP tools `oracle_item`, `oracle_monster`, `oracle_floor` for lookups and `check_item`, `check_monster`, `check_floor` that read the live values through the harness and report a diff. Every result is labeled provisional: community values rank below the native values in docs/Monsters-Familiars.md and the decomp, and the walkthrough has known errors (its section 7 lists game bugs). A mismatch means check the decomp (TASK-036), not a bug.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A tested parser turns the walkthrough's item tables and Monster Book blocks into structured data and reports any block it cannot parse
- [ ] #2 oracle_item, oracle_monster and oracle_floor return the walkthrough values with the source heading and line
- [ ] #3 check_item, check_monster and check_floor read live values through the harness and return a field-by-field diff
- [ ] #4 Every result is labeled provisional and states when a native value in docs/Monsters-Familiars.md disagrees with the walkthrough
- [ ] #5 Parser and diff logic have offline unit tests in tools/tests/
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
