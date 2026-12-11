---
id: TASK-046.04
title: Make UI, minigame, graphics and debug text English-only
status: Done
assignee: []
created_date: '2026-12-09T18:41:05Z'
updated_date: '2026-12-10T17:35:05Z'
labels:
  - i18n
  - cleanup
dependencies:
  - TASK-046.02
  - TASK-046.03
parent_task_id: TASK-046
priority: low
type: chore
ordinal: 75600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Replace the remaining T(en, pt) calls and Portuguese branches: Graphics.cs (32 T calls), Settings.cs (31, except the Language row and toggle, which the removal subtask owns), Theater.cs, Bowling.cs, Casino.cs, Arcade.cs, DebugItems.cs, DebugQuests.cs, AmbientTown.cs, InternalResolution.cs, HudTextCache.cs consumers, WithInteractHint and WithCancelHint callers (45 uses) and any file still matching T(" after the other text subtasks. Finish with an rg sweep for T(" and for non-ASCII Portuguese letters in Assets/AzureDreams/Scripts, and list any intentional leftover.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 rg for the T( helper in Assets/AzureDreams/Scripts finds no call outside GameLanguage.cs and the T definition itself, which the removal subtask deletes.
- [x] #2 A script or test confirms the English text of every changed call is unchanged.
- [x] #3 The Settings Language row and toggle are untouched by this subtask and listed for the removal subtask.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Done in worktree azdr.TASK-046, commits 0c0711aa (source) and ee10c5bb (docs/validation/TASK-046.04). Flattened 731 T/GameLanguage.Text calls in 85 files; removed the Portuguese parameter from WithCancelHint (19 calls) and WithInteractHint (27 calls); DebugQuestVariable (3 ctors, 38 rows) by a one-off script; Portuguese element dropped from tuple tables in Theater (3 elements, 13 rows), CheroConcert (35 rows), BeldoHomecoming (2 tables plus the reunion property), Casino role (6 arms), Settings _mappingRows (21 rows), TrapNames became TrapName (18 arms; Harness consumer updated). RetailArt Portuguese HP style, HudTextCache portuguese flags and the DebugItems pt-BR comparer (now InventoryNameOrder.Compare) removed by hand. Compile: unity run, 0 error CS, 0 warning CS. EditMode: 559 tests, 13 failed, failing names equal the 13-name baseline, no new failures (compare_failures.py). verify_english: removed 948 literals, all Portuguese; added 3, the interpolated hint helpers and the debug quest row. AC1 caveat: the only T( call left outside the T definition is T("Language", "Idioma") in the Settings Language row, which AC3 reserves for TASK-046.05. DoD 3 (visual check) left unchecked for TASK-046.07.

Spots for TASK-046.05 (Settings.cs): line 257 GameLanguage.Select(GameLanguage.Portuguese ? "en" : "pt-BR") in the keyboard handler for row 2; lines 396-398 the Language row UI (T("Language","Idioma"), the { "English", "Português (Brasil)" } choices, GameLanguage.Portuguese, GameLanguage.Select(...)). Also GameLanguage.cs and the T definition at TowerGameController.cs:2001.

Intentional leftovers: sourcePt parameter of DamageFromTrap/RecordTowerHazard and six Portuguese literals at its callers (Traps.cs 368, 462-469; ItemEffects.cs 1314). The brief called it 'point' but it is an unused Portuguese label; see DECISIONS-TASK-046.04.md (uncommitted, in the worktree root). Comments mentioning Portuguese (ArcadeResidents, InternalResolution, Title, TowerGameController.cs) are left for TASK-046.07. Evidence: docs/validation/TASK-046.04/.

Update: the sourcePt parameter of DamageFromTrap and RecordTowerHazard (an unused Portuguese label, not 'point') and its six Portuguese call-site literals were removed, owner-approved, commit 401a9813; compile 0 error CS and 0 warning CS (EditMode not re-run, the change only drops an unused argument; the XML in docs/validation/TASK-046.04 predates it). This supersedes the earlier 'Intentional leftovers' note: no Portuguese string literal remains outside the Settings Language row. Sweep refreshed in docs/validation/TASK-046.04/sweep.txt (commit after 401a9813). Remaining Portuguese is comments only, for TASK-046.07: accent-free Portuguese comments in SpeciesActions (6 lines), Traps (6), SpeciesAbilities (4), Movement (3), SpellPresentation (2), Prologue (2), plus one each in KohHomeDecor, ItemEffects, StreamedMedia, PicketCommands (heuristic word scan, not exhaustive), and comments mentioning Portuguese in ArcadeResidents, InternalResolution, Title and TowerGameController.cs. The accent-based sweep alone misses these.

Not visually verified: no WebGL build or Editor run was done for this task, so DoD item 3 stays unchecked. The change is verified only by compile (0 error CS, 0 warning CS), the EditMode baseline comparison, and the verify_english literal comparison. The visual pass is left to TASK-046.07. Marked Done at the owner's request.
<!-- SECTION:NOTES:END -->
