---
id: TASK-046.03
title: Make tower, item, shop and species text English-only
status: To Do
assignee: []
created_date: '2026-12-09T18:41:02Z'
updated_date: '2026-12-09T18:41:19Z'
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
- [ ] #1 No T(en, pt) call or Portuguese branch remains in the listed files.
- [ ] #2 A script or test confirms the English text of every changed call is unchanged.
- [ ] #3 Item and monster name sorting gives the same order for English names as before, covered by a test.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
