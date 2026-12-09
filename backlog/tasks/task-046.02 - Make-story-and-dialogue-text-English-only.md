---
id: TASK-046.02
title: Make story and dialogue text English-only
status: To Do
assignee: []
created_date: '2026-12-09T18:40:59Z'
labels:
  - i18n
  - cleanup
dependencies: []
parent_task_id: TASK-046
priority: low
type: chore
ordinal: 73600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Replace the English/Portuguese pair types and T(en, pt) calls in the town, story and cutscene code with single English strings. Known on 2026-12-09: TowerGameController.TownStoryServices.cs (161 T calls), TownStories.cs (144, plus the (English, Portuguese) line tuples and nested types at lines 167-184, 335-344, 700-761), NicoStory.cs (59), SelfiStory.cs (28), HomeResidents.cs (28), Shiela.cs (.Portuguese at lines 248-264), EventFloor.cs (the English/Portuguese line type at lines 20-31 and 575), JordaPrologue.cs, WakeUp.cs, KewneGateDialogue.cs, BeldoScript.cs, TownDialogueProgress.cs and Construction.cs. Prefer an ast-grep or script rewrite for T("literal", "literal") with a reviewed diff, and hand-edit non-literal cases. StoryTalk/StoryAsk style helpers lose their Portuguese parameter; keep their callers compiling.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 No (English, Portuguese) pair type, .Portuguese member or Portuguese parameter remains in the listed files.
- [ ] #2 A script or test confirms the English text of every changed call is identical to the pre-change English argument.
- [ ] #3 Story helper signatures drop the Portuguese parameter and all callers compile with no new warnings.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
