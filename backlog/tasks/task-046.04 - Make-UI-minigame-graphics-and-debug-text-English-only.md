---
id: TASK-046.04
title: Make UI, minigame, graphics and debug text English-only
status: To Do
assignee: []
created_date: '2026-12-09T18:41:05Z'
updated_date: '2026-12-09T18:41:19Z'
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
- [ ] #1 rg for the T( helper in Assets/AzureDreams/Scripts finds no call outside GameLanguage.cs and the T definition itself, which the removal subtask deletes.
- [ ] #2 A script or test confirms the English text of every changed call is unchanged.
- [ ] #3 The Settings Language row and toggle are untouched by this subtask and listed for the removal subtask.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
