---
id: TASK-038.08
title: Extend the walkthrough oracle to traps, fusion traits and town building costs
status: Done
assignee: []
created_date: '2026-12-08T17:46:46Z'
updated_date: '2026-12-08T18:21:39Z'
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
- [x] #1 The parser turns the 3.C trap list, the 5.C fusion trait chart and the 2.B building cost blocks into records with source heading and line, handles table rows that follow a fence that holds only the header, and reports any entry it cannot parse
- [x] #2 oracle_trap, oracle_fusion_trait and oracle_building return the walkthrough values with the source heading and line
- [x] #3 Read-only harness commands expose the game's trap effects, species fusion traits and building costs, with EditMode tests first including the rejection paths
- [x] #4 check_trap, check_fusion_trait and check_building read the live values through the harness and return a field-by-field diff
- [x] #5 Every result is labeled provisional and states when a native value in docs/Monsters-Familiars.md disagrees with the walkthrough
- [x] #6 Parser and diff logic have offline unit tests in tools/tests/ and the two 4.E item rows currently skipped outside their fence are parsed or reported
- [x] #7 The operator guide in docs/development.md lists the new tools and commands
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Parser rule (TDD, tools/tests): a table row is any unfenced non-blank, non-heading line that follows a fence holding only a header, until a blank-line-then-prose break; a fence with no header of its own (4.E second fence) inherits the previous table's header. Replaces the per-section view; 4.E Blue Collar and Guru's Pot parse, and wrapped-name rows that cannot be read (Octopus Dumplings, Seraphim Sword, single-space Level columns) are reported under unparsed with line and reason.
2. Parse 3.C traps (name, description with wrapped lines joined), 5.C Fusion Trait Chart (slash-separated species split into one record each, trait, wrapped description), 2.B building blocks (heading name, cost, suggested by, purpose). All records carry source heading and line.
3. Live side (EditMode tests first, FakeHarnessGame extended): IHarnessGame.TrapInfo/TrapList, FusionTraitInfo, BuildingInfo/BuildingList; commands trap_info, trap_list, fusion_trait_info, building_info, building_list in QueryCommands.cs; implemented in TowerGameController.Harness.cs from TowerTrapEffect and TrapDisplayName, UnitProfile talentIds and the talent catalog, and the BuildingProjects table. All work in town.
4. oracle.py: oracle_trap, oracle_fusion_trait, oracle_building and check_* with explicit alias tables (Ashrua to Ashra, Pickett to Picket, walkthrough trait text to native talent names, walkthrough building names to game ids), native disagreements from the unit catalog and the notes in docs/Monsters-Familiars.md, trap set difference (Monster Den walkthrough-only, Go Down live-only). server.py tools for all six.
5. Docs: operator guide command catalog and oracle section, TASK-038.06 notes. Evidence under docs/validation/TASK-038.08: tests XML, unparsed list, live command output from a dev build in isolated headless Chrome.
<!-- SECTION:PLAN:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Extended the walkthrough oracle to traps (3.C), the fusion trait chart (5.C) and town building costs (2.B).

Parsing: one rule (`_scan_tables` in tools/azdr_harness/oracle.py) reads the rows that follow a header-only fence up to the first blank line, heading or fence, and lets a later headerless fence continue the previous table of its section. It parses 18 traps, 22 chart rows (slash names split per species) and 16 building blocks, and the two hidden 4.E rows (Blue Collar, Guru's Pot) plus Meat, which used to be taken for a header. Reported under `unparsed` instead of guessed: Octopus Dumplings, Healing Herb, Ultimate Egg and Seraphim Sword (wrapped or overrunning names in a Found From table) and Swimming Pool, Octopus Ball Stand and T-shirt Stand (no cost fence). The walkthrough lists 18 traps, not the ~19 in the task text; the game also has 18, but Monster Den is walkthrough-only and Go Down is game-only.

Live side: read-only commands trap_list, trap_info, fusion_trait_info, building_list, building_info (QueryCommands.cs, IHarnessGame, TowerGameController.Harness.cs), working in town. Two small refactors in game code: TrapNames exposes English trap names and SpeciesOnlyTraits is hoisted out of Fusion.ComputeFusionResult.

MCP tools: oracle_trap, oracle_fusion_trait, oracle_building, check_trap, check_fusion_trait, check_building. Explicit alias tables map walkthrough names and trait text (TRAIT_ALIASES, BUILDING_IDS, Ashrua and Pickett) and an unmapped entry is reported, not guessed. Every result is provisional; fusion results attach the docs/Monsters-Familiars.md notes that qualify the chart (Viper, Noise, Kewne, Stealth); trap and building results state that the doc has no values for them.

Findings: all 22 chart rows agree by name with the live game; Amusement Center is the one building mismatch (walkthrough 30000g, game 3000g); the trap description cannot be compared.

Verification: 122 offline Python tests pass; EditMode run with AZDR_HARNESS: 443 tests, failures exactly the 13-item baseline (compared against docs/validation/TASK-038.02/editmode-no-define.xml); red run first showed the 11 new command tests failing with unknown harness command; no `warning CS` in the dev build log. Live: the new commands were called against Build/WebGL-dev-038-08 in the harness's isolated headless Chrome (all five commands, five rejection paths, all 22 chart species) and the real check_* functions were run over those live values. Not verified live: the MCP tool wrappers themselves (the azdr-harness server could not be restarted from this session, so the new tools were not registered; they are covered by server tests with a fake session). Note for operators: the active build profile was Web, not Web-Dev, so `task test` did not compile the harness tests until `task build:dev` re-activated Web-Dev; the operator guide's statement that the default run includes them depends on the last profile built. Evidence is in docs/validation/TASK-038.08.
<!-- SECTION:FINAL_SUMMARY:END -->
