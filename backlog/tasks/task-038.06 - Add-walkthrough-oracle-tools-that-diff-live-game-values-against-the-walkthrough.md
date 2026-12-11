---
id: TASK-038.06
title: >-
  Add walkthrough oracle tools that diff live game values against the
  walkthrough
status: Done
assignee:
  - claude
created_date: '2026-12-07T22:36:00Z'
updated_date: '2026-12-08T03:51:25Z'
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
- [x] #1 A tested parser turns the walkthrough's item tables and Monster Book blocks into structured data and reports any block it cannot parse
- [x] #2 oracle_item, oracle_monster and oracle_floor return the walkthrough values with the source heading and line
- [x] #3 check_item, check_monster and check_floor read live values through the harness and return a field-by-field diff
- [x] #4 Every result is labeled provisional and states when a native value in docs/Monsters-Familiars.md disagrees with the walkthrough
- [x] #5 Parser and diff logic have offline unit tests in tools/tests/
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
1. Findings: docs/walkthrough.md has 8 fenced item tables under 4.A to 4.C (Name, Usage or Power, Sell Price, with `*` rare and `+` footnote marks and indented continuation lines), 50 `#### N. Name` Monster Book blocks in 5.D to 5.G (Starting Stats HP/MP/ATK/DEF, Magic Spell, Habitat, Fusion Traits, Command(s)/Ability; some say `(see KID)`), and per-floor `#### Floor(s) A - B` entries in 3.D naming the most dangerous monsters. The game's own data is reachable live: `TryGetLevelStats` (level-1 hp/mp/atk/def/luck from unit_progression.json), `item_resale` native bytes plus `InventoryText.gear` for items, and `TowerEncounterTable` floor species. Note the monster catalog was itself built from community sources, so a live match is not independent proof.
2. Parser: `tools/azdr_harness/oracle.py` parses the three structures into records carrying section heading and 1-based line, reports every fenced table row or monster block it cannot parse, writes the result to the gitignored `Logs/oracle/walkthrough.json`, and exposes lookup (case-insensitive exact then unique prefix). Native cross-check for monsters compares walkthrough starting stats with level 1 in `Assets/AzureDreams/Resources/Town/Retail/unit_progression.json` (the native catalog docs/Monsters-Familiars.md cites). Every result carries `provisional: true` plus a standing note that a mismatch means check the decomp (TASK-036). Traps, fusion results and town building costs are out of scope here (AC1 names items and Monster Book blocks); recorded as a follow-up.
3. Live reads: new read-only harness commands `item_info {item}` (kind, id, resolved name, gear power, native resale value), `monster_info {species, level?}` (hp, mp, atk, def, luck) and `floor_info {floor}` (species list) through `IHarnessGame`, usable in town too, with fake-game EditMode tests first and the usual refusals for unknown names.
4. MCP tools in tools/azdr_harness/server.py: `oracle_item`, `oracle_monster`, `oracle_floor` (offline) and `check_item`, `check_monster`, `check_floor` (live through the session, field-by-field diff with match, mismatch and not-comparable fields). The diff logic is a pure function.
5. Tests first: tools/tests/test_azdr_harness_oracle.py (parser on fixture text and on the real walkthrough: no unparsed blocks beyond a stated allowlist, source lines correct, lookup, native comparison, diff) and harness EditMode tests for the three commands.
6. Verify: pytest offline, EditMode default run against the 13-failure baseline with no new warnings, `task build:dev` export driven through the MCP server for monster_info, item_info and floor_info live values plus a check_* diff; evidence under docs/validation/TASK-038.06. Never Play mode.
7. Commit with conventional commits and no attribution trailer, per the user's CLAUDE.md.
<!-- SECTION:PLAN:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Added a walkthrough oracle. tools/azdr_harness/oracle.py parses docs/walkthrough.md into 152 items, 45 Monster Book entries and 16 floor entries, each with its source heading and line, caches them under the gitignored Logs/oracle, and reports 7 unreadable blocks with line and reason (2 wrapped 4.E rows, 5 monsters with no stats). MCP tools oracle_item, oracle_monster, oracle_floor (offline) and check_item, check_monster, check_floor (live) are on the azdr-harness server; every result is labeled provisional and points to the decomp (TASK-036). New read-only harness commands item_info, monster_info and floor_info supply the live values and work in town. oracle_monster also compares against the native unit catalog and currently reports four disagreements (Naplass, Arachne, Block, Golem); that catalog's level-1 stats were seeded from community sources, so agreement is not independent proof. Verification: 80 offline pytest tests; 137 harness EditMode tests; default EditMode run has exactly the 13-item baseline failures; Web-Dev build has no compiler warnings. Live check against the export through the MCP server returned real values (Kewne, Golem, Gold Sword, floor 3) and refusals. The check_* tools themselves were not called through MCP because the server running in that session predated them; their logic was exercised by feeding the live values into the same oracle.check_* functions (docs/validation/TASK-038.06/live-check-diffs.txt). Not done: traps, fusion results and town building costs are not parsed (AC1 names items and Monster Book blocks); table rows outside a fence in the walkthrough are not read. Two bugs found against the real file were fixed with tests (hyphenated floor names, Balloon/Baloon alias).
<!-- SECTION:FINAL_SUMMARY:END -->
