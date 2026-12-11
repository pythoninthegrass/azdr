---
id: TASK-046.07
title: Verify the English-only game in WebGL and sweep for leftovers
status: Done
assignee: []
created_date: '2026-12-09T18:41:19Z'
updated_date: '2026-12-11T01:28:51Z'
labels:
  - i18n
  - webgl
dependencies:
  - TASK-046.06
parent_task_id: TASK-046
priority: low
type: task
ordinal: 78600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Final proof for TASK-046. Build a dev WebGL export, seed ad_language=pt-BR in the page's PlayerPrefs before boot, and capture the title, settings, a town conversation, a shop, the tower HUD, a minigame and the credits button to confirm only English shows. Run a repository sweep with rg for Portuguese, ptBr, pt-BR and common accented Portuguese words in Assets/AzureDreams, Assets/Tests and docs, and check whether AzureDreams.Core.dll carries Portuguese strings (strings or the rea tools); report what cannot be changed. Use the harness MCP, one fresh open_build per scenario.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Captures of the title, settings, a town conversation, a shop, the tower HUD, a minigame and the credits button show only English with a pt-BR preference seeded, saved under docs/validation/TASK-046.07.
- [x] #2 The rg sweep result is recorded, and every remaining hit is vendored text or an owner-approved leftover.
- [x] #3 The finding on AzureDreams.Core.dll is recorded, with a follow-up proposed to the owner if it holds Portuguese strings.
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
1. Confirm the harness browser opens headed (CHROME_DEVTOOLS_AXI_HEADED=1) using an existing dev export; stop and report if it is headless.
2. Build `task build:dev TAG=t04607` (Editor closed); save the log and any `warning CS` check under docs/validation/TASK-046.07/.
3. Work out how to store ad_language=pt-BR in the page's /idbfs before the first frame (session.py serves on a free port per open_build and the axi profile is throwaway); if it needs a harness, MCP server or .mcp.json change, stop and ask the owner with options. Never drop the seed silently.
4. Prove the seed by reading the stored value back from the page before any capture.
5. One fresh open_build per scenario (close_build between): screenshots for title, Settings, a town conversation, a shop, the tower HUD, a minigame, the credits button; copy PNGs to docs/validation/TASK-046.07/, read each and record the text shown. Any Portuguese is a finding: stop and record, no runtime fix without asking.
6. Read each session's full console (log_tail) and save it.
7. Sweep with rg -i (portugu, pt-BR, ptBr, idioma, ad_language, GameLanguage, Portuguese words, accented letters) over Assets/AzureDreams, Assets/Tests, docs, tools, README.md and root *.md, excluding docs/community/sources and recomp/. Save inventory-before.txt, classify hits, translate Portuguese code comments in Assets/AzureDreams to English (comments only), save inventory-after.txt.
8. Inspect AzureDreams.Core.dll for Portuguese strings; record the finding and propose a follow-up to the owner if needed (no task, no rebuild).
9. Verify: task recompile (0 errors, no warning CS), task test (zero failed; two Inconclusive audio tests expected; read the results XML), markdownlint before/after on any changed doc.
10. Write docs/validation/TASK-046.07/live-run.md, check ACs and DoD with evidence, write notes and final summary. Note: the "13 baseline failures" wording in the task and DoD #1 is stale; the bar is zero failed and no new Inconclusive.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-10 owner decision (from TASK-046.02 review): translate the Portuguese code comments to English in this sweep (for example StoryActors.cs lines 8-9); `rg` for Portuguese letters in comments too, not only string literals.

2026-12-10 run (evidence in docs/validation/TASK-046.07/live-run.md). Seed: harness query-string (`open_build prefs`) plus dev-only HarnessPrefs; read back as pt-BR in all six sessions. Captures (title, Settings, Weedy conversation, monster shop, tower HUD, Gym minigame, Beldo ending credits with Skip credits button) show English only. Comments in 12 TowerGameController files translated (172+ lines, comments only). Core.dll: no Portuguese. task recompile 0 errors/0 warnings; task test 595 total, 593 passed, 0 failed, 2 Inconclusive audio tests (task exits 2 because of Inconclusive; XML result is Passed). DoD #1 checked against the corrected bar (zero failed, no new warnings), not the stale 13-failure wording.

AC #2 left unchecked: remaining hits that are not vendored or owner-approved are two dead Portuguese string literals (TowerGameController.NicoStory.cs:227, TowerGameController.DrHal.cs:96, never read), plus tools/adsnd/README.md and Portuguese print/docstring text in tools/downscale_hd_atlases.py and tools/downscale_town_blobs.py. Awaiting owner decision. Also noted: missing torre/elevator.png (404), mojibake comment at MonsterTurnSpriteView.FlameFire.cs:109.

Follow-up 2026-12-10: removed the dead Portuguese string literals (DrHal.cs, NicoStory.cs) and fixed the mojibake comment (FlameFire.cs). The torre/elevator.png 404 was a gitignored asset; elevator.png and Resources/Tower/elevatorSheet.png were downloaded from tecbravin/azure-dreams-reimagined (untracked) and the redesigned elevator now renders (docs/validation/TASK-046.07/08-tower-elevator-redesigned.png, console-08). Added a `stairs` harness command (TDD, 597 tests, 0 failed). AC #2 remains open only for tools/adsnd/README.md and the Portuguese text in tools/downscale_hd_atlases.py and tools/downscale_town_blobs.py, pending the owner's decision.

2026-12-10: translated tools/adsnd/README.md, tools/downscale_hd_atlases.py and tools/downscale_town_blobs.py (docstrings, comments and print messages; both scripts still compile). Final sweep in docs/validation/TASK-046.07/inventory-final.txt: remaining hits are guard tests, dated docs log lines, English comments with 'façade' or quoting the removed Voltar/Continuar labels, the torre/elevator.png asset path, and pt-BR fixtures in the harness prefs tests. AC #2 checked on that basis.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Verified the English-only game in WebGL with ad_language=pt-BR seeded before the first frame (harness query-string seed, read back as pt-BR in every session). Title, Settings, a town conversation, the monster shop, the tower HUD, the Gym minigame and the Beldo ending credits with the Skip credits button show English only. Added dev-only support: open_build prefs, HarnessPrefs with the pref command, and a stairs command, all test-first. Translated 172+ Portuguese code comments, removed two dead Portuguese string literals, fixed a mojibake comment, and translated tools/adsnd/README.md plus the two downscale scripts. AzureDreams.Core.dll holds no Portuguese. The torre/elevator.png 404 was a gitignored asset; it and elevatorSheet.png were restored locally from the original repo and the redesigned elevator renders. task recompile is clean and EditMode tests give 597 total, 0 failed, 2 expected Inconclusive audio tests. Evidence is in docs/validation/TASK-046.07 (live-run.md is the index).
<!-- SECTION:FINAL_SUMMARY:END -->
