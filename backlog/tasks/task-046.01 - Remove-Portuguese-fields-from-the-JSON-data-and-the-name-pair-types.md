---
id: TASK-046.01
title: Remove Portuguese fields from the JSON data and the name-pair types
status: Done
assignee: []
created_date: '2026-12-09T18:40:55Z'
updated_date: '2026-12-10T09:06:45Z'
labels:
  - i18n
  - cleanup
dependencies:
  - TASK-047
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
- [x] #2 No loader or reader references a pt/ptBr member, and the English strings the game shows from this data are unchanged (compared before and after by test or script).
- [x] #3 EditMode tests cover loading each changed data file.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Research (2026-12-09, no code touched yet)
- rg of Assets finds pt data in 9 JSON files, not 7: the 7 listed (unit_progression talents.ptBr; monster_shop buyPtBr/greetingPtBr/customerPtBr/sellPromptPtBr/thanksPtBr/hunters.ptBr; inventory_text ptBr/descriptionPtBr; WeedyBook/pages namePtBr/descriptionPtBr; GeneralStore/catalog descriptionPtBr; Interiors/catalog labelPtBr; Home/Goods/koh_goods items.pt) plus Retail/restaurant_meals.json and Retail/heroine-gifts.json ("portuguese" arrays). Also sourceLanguage/translationLanguage ("pt-BR") metadata in inventory_text, monster_shop, pages; no C# reads those two keys. restaurant_meals "source" prose mentions Portuguese.
- AzureDreams.Core.dll (Assets/Plugins): strings show no ptBr/pt-BR/Portuguese and no reference to these JSON files, so it does not read them.
- Readers of pt members: InventoryText.cs:14, TowerGameController.Inventory.cs:925,960, DebugItems.cs:59, Experience.cs:19,156, MonsterShop.cs:28,33,103,108,151,159,176,400-407, HomeResidents.cs:12,565,653, Interiors.cs:21,54, GeneralStore.cs:231,269, HomeGoods.cs:32,298, SecondTowerItems.cs (Names tuple table (en, pt)[] plus line 145). OUTSIDE the listed readers: Restaurant.cs:178 (text.portuguese) and HeroineGifts.cs:86 (response.portuguese[index]) and TownHeroineGiftTests.cs:21 (asserts portuguese length). MonsterShop.cs:108 also has a hard-coded Portuguese string.

Plan
1. Baseline: script in scratchpad dumps every English field of each changed JSON (and the English-string results of each reader) to docs/validation/TASK-046.01/baseline-*.json before any edit.
2. Tests first (EditMode, Resources.Load, readers via reflection): one test per changed data file loading it and asserting English fields are present and equal to the baseline, and that the file has no pt/ptBr/portuguese key. Run to confirm they fail for the right reason (the no-pt-key assertions fail, loading assertions pass).
3. Readers: drop the pt members from the Serializable classes and the call sites that read them; where a call site passes the pt into T()/StoryTalk/StoryAsk (which stay until .02-.05) pass the English value or null so it compiles, and list each touched site in the notes.
4. JSON: jq deterministic key deletion, formatting and key order preserved, diff checked as only the removed keys.
5. Run task test and compare failing names to the 13-item baseline; read warning lines from the webgl-dev log; build task build:dev and check the screens fed by the data through the harness; save evidence under docs/validation/TASK-046.01/.

Open scope questions for the owner before step 3 (see task comments): restaurant_meals.json and heroine-gifts.json readers; SecondTowerItems Names tuple table shape; the hard-coded Portuguese at MonsterShop.cs:108; metadata keys.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-09 owner approved the four scope answers (extra files, SecondTowerItems tuple table to string[], MonsterShop.cs hard-coded Portuguese, metadata keys).

Findings during the work:
- All Assets/AzureDreams/Resources/**/*.json is gitignored (.gitignore:353), so the 9 edited JSON files are local-only and cannot be committed; a fresh checkout gets whatever data it carries. The English baseline copies were kept outside the repo (scratchpad) for that reason; docs/validation/ holds only hashes, scripts, XML and logs.
- tools/extract_heroine_gifts.py and tools/extract_koh_home_goods.py still write the portuguese/pt keys, so regenerating those two files would bring the keys back. Not touched (outside the approved scope).

Code touched (pt member removal, English value kept):
- InventoryText.cs (Entry), Experience.cs (TalentText, DescribeTalents), MonsterShop.cs (HunterDialogue, MonsterShopData, greeting, customer intro incl. the hard-coded Portuguese literal, hunter lines, buy/sell/thanks), HomeResidents.cs (MonsterBookPage, entry name, description), Interiors.cs (InteriorEntry label), GeneralStore.cs (description), HomeGoods.cs (KohGoods), Restaurant.cs (RestaurantDishText), TownHeroineGifts.cs (Response), SecondTowerItems.cs (Names is now Dictionary<byte,string[]>; 69 slots incl. nulls verified identical in order).
- Call sites outside the readers touched only to compile: Inventory.cs:925,960 and DebugItems.cs:59 (T(a, a.pt) became a), HeroineGifts.cs:86 and Restaurant.cs StoryTalk and MonsterShop.cs StoryAsk/StoryTalk (second string passed as null; StoryTalk/StoryAsk still own the pair signature for TASK-046.02). TownHeroineGiftTests.cs: dropped the portuguese.Length assertion.

Verification:
- New Assets/Tests/Editor/EnglishOnlyDataTests.cs (28 tests: per file no pt keys or Portuguese text, English-content SHA-256 pinned from the pre-change files via docs/validation/TASK-046.01/english_hash.py, load through the real reader type and collection counts, reader types have no pt members). Red run before the change: 9 hash tests passed, 19 failed on the pt assertions (editmode-red.xml). Green after: all 28 pass.
- Full EditMode run Logs/editmode-t04601-green.xml (512 tests): failing names equal the 13-item baseline docs/validation/TASK-040.02/editmode-full-final.xml (script compare: no new failures, none fixed).
- Compiler warnings: task build:dev TAG=t04601 log Logs/webgl-dev-t04601.log has zero 'warning CS' lines and zero 'error CS' (the 35 other 'warning' lines are runtime Evict-before-extend messages). The CLI test run does not log compile output, so the build log is the check.
- WebGL visual check: partial. In dev-t04601 the F2 interior list (Interiors catalog labels) shows English (interior-menu-after.png). Monster shop, general store, inventory text, Weedy book, home goods, restaurant and gift dialogue were NOT reached: no harness command opens an interior or a menu, and a throwaway command costs a 7-minute build each.

Committed as ef35e0e1 (no attribution trailer, nothing pushed). Task left In Progress: AC1 (not provable in git, see findings) and DoD3 (visual check partial) are open pending owner answers.

Owner approved updating the extractors. tools/extract_heroine_gifts.py and tools/extract_koh_home_goods.py no longer emit Portuguese (py_compile only, not run: they need the disc image). tools/heroine_gifts_pt.json (tracked, Portuguese gift translations) is now unreferenced except in docs/Story-Events.md; left in place pending an owner decision to delete it.

Owner decisions 2026-12-09: removed the tools/heroine_gifts_pt.json mention from docs/Story-Events.md (the file itself is still in the repo, undeleted); filed TASK-047 (harness commands to open an interior and drive shop and menu screens) and made it a dependency of this task. DoD3 stays open until TASK-047 is done and the monster shop, general store, Weedy book, home goods, restaurant, gift dialogue and inventory text screens are checked in a WebGL export.

2026-12-10 owner closed the task. AC1 accepted as local-only data (the Resources JSON is gitignored, so git cannot prove it) and DoD3 accepted without a further WebGL pass over the remaining screens. tools/heroine_gifts_pt.json deleted; the remaining Portuguese sentences in docs/Story-Events.md removed. Owner chose a single worktree for the rest of TASK-046 (.02 to .07, serial).
<!-- SECTION:NOTES:END -->
