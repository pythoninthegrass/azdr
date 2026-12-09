---
id: TASK-046.05
title: Remove GameLanguage, the Settings Language row and the T() helper
status: To Do
assignee: []
created_date: '2026-12-09T18:41:11Z'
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
- [ ] #1 GameLanguage.cs, the T() helper, the Settings Language row and toggle, and the HudTextCache Portuguese flags are gone and nothing references them.
- [ ] #2 A test sets ad_language to pt-BR in PlayerPrefs, starts the relevant UI path, and shows only English text; it failed before the removal.
- [ ] #3 The Settings screen shows no language option, checked in a CLI-built WebGL export.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
