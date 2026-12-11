---
id: TASK-046.05
title: Remove GameLanguage, the Settings Language row and the T() helper
status: Done
assignee: []
created_date: '2026-12-09T18:41:11Z'
updated_date: '2026-12-10T21:53:51Z'
labels:
  - i18n
  - cleanup
dependencies:
  - TASK-046.01
  - TASK-046.02
  - TASK-046.03
  - TASK-046.04
parent_task_id: TASK-046
priority: low
type: chore
ordinal: 76600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
After the text subtasks leave no caller, delete the language machinery: GameLanguage.cs (Portuguese, Text, Select, the ad_language PlayerPrefs key and its RuntimeInitializeOnLoadMethod reset), the T() helper in TowerGameController.cs:2001, the Settings Language row and toggle (Settings.cs near lines 257 and 396-398), and the HudTextCache Portuguese change flags (_hudHpPortuguese, _hudFloorPortuguese). A previously saved ad_language value must be ignored with no startup error and no cleanup write. Test-first: a test that a stored pt-BR preference changes no text, which fails while the setting is still honored.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 GameLanguage.cs, the T() helper, the Settings Language row and toggle, and the HudTextCache Portuguese flags are gone and nothing references them.
- [x] #2 A test sets ad_language to pt-BR in PlayerPrefs, starts the relevant UI path, and shows only English text; it failed before the removal.
- [x] #3 The Settings screen shows no language option, checked in a CLI-built WebGL export.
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
1. Confirm with rg that the only callers left are the Settings Language row, its toggle, and the T() definition; check whether the HudTextCache Portuguese flags still exist.
2. Extract the main Settings row labels into a static helper (still calling T for the Language row) so the label list is reachable without a GUI frame. Behavior-preserving, no deletion yet.
3. Write EnglishOnlySettingsTests: with ad_language=pt-BR in PlayerPrefs, the row labels are English only and contain no Language row; the row count matches the navigation clamp; a saved ad_language triggers no DeleteKey/Save (key still present afterward). Run it and confirm it fails because the label reads "Idioma".
4. Delete GameLanguage.cs and .meta, T(), the Language row and toggle; renumber _settingsRow indices (0 BGM, 1 SFX, 2 Game style, 3 Autorun, 4 Graphics, 5 Input Mapping, 6 Return to title, 7 Close) and derive the clamp from the helper; test the shifted rows.
5. Verify: task recompile, task test (read results XML), dev WebGL build via azdr-mcp for AC3 with plist hash before and after, release build harness-marker scan. Evidence under docs/validation/TASK-046.05/.
6. Leave test and doc mentions of the language (docs/development.md etc.) for TASK-046.06 and list them in the notes.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Callers before deletion (rg for GameLanguage, T(, ad_language, pt-BR, Portuguese, _hudHpPortuguese, _hudFloorPortuguese): only the T() definition in TowerGameController.cs, GameLanguage.cs itself, and the Settings Language row (toggle in HandleSettingsInput, draw in DrawMainSettings). The HudTextCache Portuguese flags were already gone: TowerGameController.HudTextCache.cs holds only HP and floor value caches. No change needed there.

Method: extracted the main Settings row labels into a static MainSettingsRowLabels list (still using T for the Language row) so the label is reachable without a GUI frame, then wrote EnglishOnlySettingsTests. Red run (Logs/editmode-t04605-red.xml): with ad_language=pt-BR the list contained "Idioma" and 9 rows instead of 8; the row-constant tests failed on missing constants. StoredPreferenceIsLeftUntouchedAtStartup passed before the removal as well; it is a regression guard for the no-cleanup-write requirement, not a red test. Then deleted GameLanguage.cs and .meta, T() and the Language row and toggle. No code calls PlayerPrefs.DeleteKey or Save for ad_language.

Row shift: rows after Language moved down by one (0 BGM, 1 SFX, 2 Game style, 3 Autorun, 4 Graphics, 5 Input Mapping, 6 Return to title, 7 Close). Input handling, draw code and the Open* helpers now use SettingsRow* constants, and the navigation clamp is MainSettingsRowLabels.Length - 1. SettingsRowIndexPointsAtItsLabel covers each constant; the WebGL run confirmed seven Down presses land on Close.

Results: task recompile 0 errors, 0 warnings. task test (TAG t04605): 577 total, 575 passed, 0 failed, 2 Inconclusive (the two AssetImportValidationTests audio tests, expected). Dev and release builds have no warning CS. Release export has none of DevHarness, HarnessBridge, IHarnessGame, HarnessKeyDriver; the dev export contains them (positive control). Evidence in docs/validation/TASK-046.05/ (live-run.md).

DoD #1 wording says a 13-item baseline; the suite is now at zero failures, so I checked it against that.

Plist hash: the hash taken before task build:dev (9a9ec9ee) differs from the one taken after the WebGL session (4b25aaee). The file was rewritten at 15:33:37, when the batchmode Editor started for the build, not during the web session. A control with no Unity process running (open_build, close_build) left the hash unchanged. The file holds only unity.cloud_userid and UnityGraphicsQuality.

Left for TASK-046.06: docs/development.md still has historical mentions (line 136 "Reply to the user in Portuguese", 317, 352, 365, 2804, 2840 "existing T/StoryTalk", 3057, 3130); docs/Town-Minigames.md lines 32 and 85, docs/Town-Locations.md line 237, docs/Runtime-and-UI.md line 35 ("including Portuguese text"), tools/extend_dialogue_font.py docstring, comments in TowerGameController.InternalResolution.cs:80 and ArcadeResidents.cs:9. Only development.md line 3764 was changed here, because it pointed at the deleted GameLanguage.cs.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Removed the language machinery: GameLanguage.cs (and .meta), the T() helper, and the Settings Language row with its toggle. The HudTextCache Portuguese flags were already gone. A saved ad_language value is never read, deleted or rewritten. The remaining Settings rows are addressed through SettingsRow* constants and a MainSettingsRowLabels list, so the row shift is covered by tests. EnglishOnlySettingsTests was red before the removal (label list contained "Idioma") and is green after. task test: 0 failed, 2 expected Inconclusive. Checked in a CLI-built WebGL export: the Settings screen has 8 rows, no language option, and navigation reaches Close after seven Down presses. Release build has no harness markers. Commits 58fe3060 (code and tests) and c1a3de8f (evidence and one docs line). Not verified: a stored pt-BR value inside the WebGL export itself (only in the EditMode test), and the straddling plist hash differs because of the Editor launch for the build, while a WebGL-only control left it unchanged.
<!-- SECTION:FINAL_SUMMARY:END -->
