---
id: TASK-046.01
title: Remove Portuguese fields from the JSON data and the name-pair types
status: To Do
assignee: []
created_date: '2026-12-09T18:40:55Z'
labels:
  - i18n
  - cleanup
dependencies: []
parent_task_id: TASK-046
priority: low
type: chore
ordinal: 72600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Drop the Portuguese values from the data the game loads, and the code that reads them. Files known on 2026-12-09: Resources/Town/Retail/unit_progression.json, monster_shop.json, inventory_text.json, Resources/Town/WeedyBook/pages.json, Resources/Town/GeneralStore/catalog.json, Resources/Town/Interiors/catalog.json, Resources/Town/Home/Goods/koh_goods.json; loaders and readers in InventoryText.cs, SecondTowerItems.cs (name.pt), TowerGameController.Inventory.cs, Experience.cs, MonsterShop.cs, GeneralStore.cs, Interiors.cs, HomeResidents.cs, DebugItems.cs (entry.ptBr). Check first whether the precompiled AzureDreams.Core.dll or any other loader reads the same JSON, so a field is not removed from under a reader. English values must stay byte-identical.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The listed JSON files and any other data file found by rg contain no Portuguese value or pt/ptBr key.
- [ ] #2 No loader or reader references a pt/ptBr member, and the English strings the game shows from this data are unchanged (compared before and after by test or script).
- [ ] #3 EditMode tests cover loading each changed data file.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
