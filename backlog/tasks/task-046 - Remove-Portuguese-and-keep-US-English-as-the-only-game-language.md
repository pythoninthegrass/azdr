---
id: TASK-046
title: Remove Portuguese and keep US English as the only game language
status: Done
assignee: []
created_date: '2026-12-09T18:40:44Z'
updated_date: '2026-12-11T02:56:43Z'
labels:
  - i18n
  - cleanup
dependencies: []
priority: low
type: chore
ordinal: 71600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Owner direction 2026-12-09 (from TASK-042): strip every language other than US English from the game. Portuguese (pt-BR) is the only other language today. Footprint measured on 2026-12-09: 1201 T("en", "pt") calls in 99 files under Assets/AzureDreams/Scripts; 25 files with English/Portuguese pair types or .Portuguese fields (TownStories, Shiela, EventFloor and others); ptBr/pt fields in 6 JSON resources (Resources/Town: Retail/unit_progression, Retail/monster_shop, Retail/inventory_text, WeedyBook/pages, GeneralStore/catalog, Interiors/catalog) and Home/Goods/koh_goods.json; GameLanguage.cs (the ad_language PlayerPrefs key, Select, Portuguese, Text); the Settings Language row and the Settings.cs:257 toggle; HudTextCache Portuguese change flags; pt-BR culture comparers in DebugItems.cs and ItemCommands.cs; SecondTowerItems and InventoryText name pairs; docs that describe the language switch (development.md, Story-Events.md and others). The Skip credits button is already English-only (TASK-042). Plan: remove the data and pair types first, then the T() call sites in reviewable batches, then the GameLanguage class and the Settings row last, then tests, docs and a WebGL pass. Subtasks carry the sequencing through dependencies. Out of scope: vendored or third-party text (docs/community/sources, Packages), retail reference data in other languages that is not shown to the player, and identifiers renamed only for style. Risks: a stored ad_language value of pt-BR must simply be ignored after the change; the precompiled AzureDreams.Core.dll cannot be edited here, so check whether it carries Portuguese strings before promising a clean sweep; a bad mechanical rewrite of T() calls can change English text, so each batch needs a diff review and an English-text regression check.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 All subtasks are Done.
- [x] #2 No Portuguese string, pt/ptBr field, Portuguese flag or pt-BR culture reference remains in Assets/AzureDreams, Assets/Tests or the docs, except vendored text and any item the owner explicitly keeps, listed in the final summary.
- [x] #3 The game shows no language setting and every player-visible string is US English, verified in a CLI-built WebGL export across the title, settings, town, tower, shops and minigames.
- [x] #4 A saved ad_language value of pt-BR does not break startup or change any text.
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
2026-12-10 closeout. DoD #1 is checked against the corrected bar used in TASK-046.07 (zero failed EditMode tests, two expected Inconclusive audio tests, no new warnings; last run 597 total, 0 failed), not the stale 13-failure wording. AC #3 and #4 evidence: docs/validation/TASK-046.07/live-run.md (WebGL export with ad_language=pt-BR seeded before the first frame; title, Settings, town conversation, shop, tower HUD, Gym minigame and credits all English; no startup error).
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
US English is now the only game language. The T() helper, GameLanguage, the Settings Language row, the Portuguese JSON fields and the name-pair types are gone (subtasks 046.01 to 046.05), tests and docs were updated (046.06), and 046.07 verified it live in a WebGL export with a stored ad_language=pt-BR seeded before the first frame: every screen checked shows English only and startup is unaffected. AzureDreams.Core.dll holds no Portuguese. Portuguese code comments, two dead Portuguese string literals, and the Portuguese tool docs and messages (tools/adsnd/README.md, downscale scripts) were translated or removed. Remaining Portuguese references are the owner-approved leftovers: the EnglishOnly* guard tests and the dated docs/development.md log lines that describe the removal, English comments that quote the removed Voltar and Continuar labels, and pt-BR fixtures in the harness prefs tests (they exercise the seed mechanism). Evidence is in docs/validation/TASK-046.* with TASK-046.07's live-run.md as the index.
<!-- SECTION:FINAL_SUMMARY:END -->
