---
id: TASK-038.08
title: Extend the walkthrough oracle to traps, fusion traits and town building costs
status: To Do
assignee: []
created_date: '2026-12-08T17:46:46Z'
labels:
  - tooling
  - harness
  - mcp
  - oracle
dependencies:
  - TASK-038.06
references:
  - docs/walkthrough.md
  - docs/Monsters-Familiars.md
  - tools/azdr_harness/oracle.py
  - Assets/AzureDreams/Scripts/TowerItemTrapManager.cs
  - Assets/AzureDreams/Harness/QueryCommands.cs
parent_task_id: TASK-038
priority: medium
type: enhancement
ordinal: 57600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-038.06 parses only the item tables, Monster Book blocks and per-floor lists. This follow-up covers the rest of what its description listed: trap rules (walkthrough 3.C, about 19 traps), the fusion trait chart and fusion rules (5.C), and town building costs (2.B, one fenced Cost / Suggested by / Purpose block per building). Same contract as the existing oracle: records carry source heading and line, every result is labeled provisional (community values rank below native values and the decomp; a mismatch means check TASK-036), unreadable blocks are reported and never guessed. Known parsing wrinkle to handle first: in 3.C and in the 5.C Fusion Trait Chart only the header sits inside the code fence and the rows follow it unfenced (the same shape that hides two 4.E item rows today), so the parser needs a rule for table rows outside a fence rather than a per-section hack. Live side: read-only harness commands in the style of item_info (a trap list from TowerTrapEffect, which has 18 effects against the walkthrough's 19 names including Monster Den; the species trait table from the unit catalog; building costs from the town data) so check_* tools can diff them. Native values in docs/Monsters-Familiars.md (for example the trait notes) are stated where they disagree with the walkthrough.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The parser turns the 3.C trap list, the 5.C fusion trait chart and the 2.B building cost blocks into records with source heading and line, handles table rows that follow a fence that holds only the header, and reports any entry it cannot parse
- [ ] #2 oracle_trap, oracle_fusion_trait and oracle_building return the walkthrough values with the source heading and line
- [ ] #3 Read-only harness commands expose the game's trap effects, species fusion traits and building costs, with EditMode tests first including the rejection paths
- [ ] #4 check_trap, check_fusion_trait and check_building read the live values through the harness and return a field-by-field diff
- [ ] #5 Every result is labeled provisional and states when a native value in docs/Monsters-Familiars.md disagrees with the walkthrough
- [ ] #6 Parser and diff logic have offline unit tests in tools/tests/ and the two 4.E item rows currently skipped outside their fence are parsed or reported
- [ ] #7 The operator guide in docs/development.md lists the new tools and commands
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
