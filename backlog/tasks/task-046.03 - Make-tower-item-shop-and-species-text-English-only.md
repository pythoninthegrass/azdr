---
id: TASK-046.03
title: Make tower, item, shop and species text English-only
status: Done
assignee: []
created_date: '2026-12-09T18:41:02Z'
updated_date: '2026-12-10T20:33:19Z'
labels:
  - i18n
  - cleanup
dependencies:
  - TASK-046.01
parent_task_id: TASK-046
priority: low
type: chore
ordinal: 74600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Replace T(en, pt) calls and Portuguese branches with English strings in the tower, inventory, item, shop and species code. Known on 2026-12-09: TowerGameController.Inventory.cs (45 T calls), SpeciesActions.cs (32), SpeciesAbilities.cs (22), ItemCommands.cs (25, plus the pt-BR culture comparer near line 85), Experience.cs, MonsterShop.cs, GeneralStore.cs, Restaurant.cs, Pool.cs, PoolResidents.cs, Interiors.cs, InventoryText.cs consumers and SecondTowerItems.cs. Runs after the data subtask so the pt members are already gone. The culture comparer should become an ordinal or invariant English comparison; keep sort order for English names unchanged.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 No T(en, pt) call or Portuguese branch remains in the listed files.
- [x] #2 A script or test confirms the English text of every changed call is unchanged.
- [x] #3 Item and monster name sorting gives the same order for English names as before, covered by a test.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-10 done in worktree azdr.TASK-046, run directly (not by an agent). Tests first: Assets/Tests/Editor/InventoryNameOrderTests.cs failed to compile before InventoryNameOrder existed (Logs/t03-red.log, CS0103), then passed. Both tests compare the new order with the previous CultureInfo en IgnoreCase order, one over every inventory_text English name plus Medicinal Herb and one over mixed case and punctuation.

Change: 203 T(en, pt) and GameLanguage.Text calls flattened in Inventory, SpeciesActions, SpeciesAbilities, ItemCommands, Experience, MonsterShop, GeneralStore, Pool, PoolResidents and Interiors (Restaurant, InventoryText and SecondTowerItems already had none after TASK-046.01); the Portuguese column dropped from the GeneralStock and PoolResidents tables; InflictByLuck lost its Portuguese parameter (5 call sites); the pt-BR culture comparer in ItemCommands became InventoryNameOrder.Compare (invariant culture, IgnoreCase), and the PoolResidents doc comment no longer mentions a Portuguese translation. Scripts and the file list are under docs/validation/TASK-046.03/scripts (reuse of the TASK-046.02 tree-sitter rewriter).

Verification: Editor compile 0 errors and 0 warning CS (Logs/t03-c1.log). Full EditMode run docs/validation/TASK-046.03/editmode-t04603.xml: 559 tests, 13 failures equal to the TASK-040.02 baseline (editmode-compare.txt), the 2 new tests pass. English identity: literal multiset before and after, 257 removed and 0 added, all removed literals read and Portuguese (verify-english-literals.txt). rg for T(, GameLanguage, pt tokens, Portuguese and Portuguese letters in the 13 listed files is clean.

Not done: DoD3 visual check, left to TASK-046.07.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Flattened the T(en, pt) calls in the tower, inventory, item, shop and species code and moved the item sort to InventoryNameOrder (details in the implementation notes). Live check on a CLI-built Web-Dev export of main through azdr-mcp, no Editor Play mode: the monster shop greeting and services list, the general store buy list, and the tower inventory and familiar command menu all render in English (docs/validation/TASK-046.03/live-run.md and screenshots). The full sweep stays with TASK-046.07.
<!-- SECTION:FINAL_SUMMARY:END -->
