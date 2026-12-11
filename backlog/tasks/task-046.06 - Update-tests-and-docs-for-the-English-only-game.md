---
id: TASK-046.06
title: Update tests and docs for the English-only game
status: Done
assignee: []
created_date: '2026-12-09T18:41:15Z'
updated_date: '2026-12-10T23:02:46Z'
labels:
  - i18n
  - cleanup
dependencies:
  - TASK-046.05
parent_task_id: TASK-046
priority: low
type: docs
ordinal: 77600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Remove Portuguese from tests, harness tooling and docs. Known on 2026-12-09: Assets/Tests/Editor/TownHeroineGiftTests.cs; any harness tool or oracle that selects or asserts a language (check tools/azdr_harness and Assets/AzureDreams/Harness); docs/development.md (8 mentions), docs/Story-Events.md (6), docs/Town-Minigames.md, docs/Town-Locations.md, docs/Runtime-and-UI.md, docs/reverse-engineering.md. Do not edit vendored text (docs/community/sources). Use the markdownlint config .markdownlint.jsonc without -f; the MD060 error on docs/Monsters-Familiars.md line 154 is pre-existing.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 No test, harness tool or doc mentions Portuguese, pt-BR, ptBr or a language switch, except vendored text and listed owner-approved leftovers.
- [x] #2 The EditMode run has zero failed tests and no new Inconclusive test beyond the two known AssetImportValidationTests audio tests.
- [x] #3 markdownlint with .markdownlint.jsonc reports no new errors on the changed docs.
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
1. Build the rg inventory (docs/validation/TASK-046.06/inventory-before.txt) over docs, tools, Assets/Tests, Assets/AzureDreams/Harness and root docs, excluding vendored text and recomp, and classify each hit as change, keep or ask.
2. Tests and harness: the sweep found no Portuguese in TownHeroineGiftTests, tools/azdr_harness, tools/azdr_mcp.py, Assets/AzureDreams/Harness or Assets/Tests/Harness. The only test hits are the 046.05 and 046.01 guard tests, which stay. No test edit is planned.
3. Docs and comments: fix docs/Town-Minigames.md (2 lines), docs/Town-Locations.md:237, docs/Runtime-and-UI.md:35, the tools/extend_dialogue_font.py docstring, and the two code comments (TowerGameController.InternalResolution.cs:80, TowerGameController.ArcadeResidents.cs:9).
4. docs/development.md is a chronological log with many Portuguese quotes: ask the owner which treatment to use before editing it; fix only entries that state a now-false current fact.
5. Verify: task recompile (0 errors, no warning CS), task test (zero failed), markdownlint -c .markdownlint.jsonc before/after on changed docs, rg inventory after.
6. Save evidence and live-run.md under docs/validation/TASK-046.06/. DoD #3 stays unchecked: no rendering change. Update the stale "13 baseline" wording in the notes.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Stale wording: the task text, AC #2 and DoD #1 said "exactly the 13 baseline failures". The main suite has no failed tests; the real bar is zero failed and no new Inconclusive (the two AssetImportValidationTests audio tests are known). AC #2 is reworded to that bar. DoD #1 is a default item whose text cannot be edited here, so it is checked against the same bar: 0 failed, 0 `warning CS`.

Findings: TownHeroineGiftTests.cs, docs/Story-Events.md, docs/reverse-engineering.md, tools/azdr_harness, tools/azdr_mcp.py, Assets/AzureDreams/Harness and Assets/Tests/Harness had no Portuguese or language selection left, so nothing changed there. The guard tests EnglishOnlyDataTests and EnglishOnlySettingsTests were not touched.

Changed: Town-Locations.md:237, Town-Minigames.md:32 and 85, Runtime-and-UI.md:35, development.md:136 (reply rule now US English), the tools/extend_dialogue_font.py docstring ("accented Latin glyphs"; script otherwise unchanged), and comments in TowerGameController.ArcadeResidents.cs:9 and TowerGameController.InternalResolution.cs:80. No runtime behavior changed.

Owner-approved leftovers (decision: fix development.md:136 only, leave the dated log as history): development.md lines 317, 352, 365, 2804, 2840, 3057, 3130, 3764 and the quoted Portuguese game text at 229, 238, 279, 280, 1194, 1557, 1584, 1645, 1731, 1736, 2061, 2106, 2128, 2129, 2147, 2156, 3180, 3282. Line 229 points to a section that no longer exists. Runtime-and-UI.md:32 ("localized labels") was left for the owner to judge. tools/render_town_cells_topdown.py matches \bT\( as an unrelated function.

DoD #3 left unchecked: only tests, docs, a tool docstring and two comments changed, nothing renders, so no WebGL build was made.

Evidence: docs/validation/TASK-046.06/ (inventory-before.txt, inventory-after.txt, editmode-t04606.xml, task-test.log, recompile.log, markdownlint-*.txt, live-run.md).

Follow-up at the owner's request: tools/extend_dialogue_font.py was deleted (it only added accented Latin glyphs for Portuguese). A repo-wide rg found no references other than backlog and docs/validation records; the earlier note about its docstring describes an intermediate state. The font asset itself (Assets/AzureDreams/Fonts/Community/ADStateDisplay/azure_dreams_dialogue.ttf) was not touched.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Removed the remaining Portuguese from docs, one tool docstring and two code comments; tests and harness tooling were already clean, and the 046.05 guard tests are untouched. task recompile: 0 errors, 0 warnings. task test: 577 total, 575 passed, 0 failed, 2 Inconclusive (the known audio import tests). markdownlint output is identical before and after on every changed doc. Not verified: WebGL or any visual check (nothing renders differently). Owner-approved leftovers in docs/development.md are listed in the notes and in docs/validation/TASK-046.06/live-run.md.
<!-- SECTION:FINAL_SUMMARY:END -->
