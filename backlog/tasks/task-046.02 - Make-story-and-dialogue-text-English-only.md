---
id: TASK-046.02
title: Make story and dialogue text English-only
status: Done
assignee: []
created_date: '2026-12-09T18:40:59Z'
updated_date: '2026-12-10T20:33:18Z'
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
- [x] #1 No (English, Portuguese) pair type, .Portuguese member or Portuguese parameter remains in the listed files.
- [x] #2 A script or test confirms the English text of every changed call is identical to the pre-change English argument.
- [x] #3 Story helper signatures drop the Portuguese parameter and all callers compile with no new warnings.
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
2026-12-10 done in worktree azdr.TASK-046 (commits 192505ce, e09bd8fd). A local-model agent started the task, was loop-killed after two Validation commits, and its uncommitted edits (naive T(en, pt) to T(en), no compile) were set aside as .scratch/agent-wip.patch; the work was redone with a tree-sitter C# rewriter (docs/validation/TASK-046.02/scripts: rewrite.py, triple.py, meals.py, handedits.py, apply_all.sh).

What changed: pt parameters removed from 54 helper, constructor and local-function declarations and from every call site (about 3,000 Portuguese literals removed); T(en, pt) and GameLanguage.Text(en, pt) flattened to the English argument in the 13 listed files (532 T calls); pair types and fields removed (TownStoryLine, CherrlStoryLine, JordaStoryLine, FonStoryLine, SelfiStoryLine, VisitorLine, WakeUpVisitorDefinition, BlessingPage, BuildingProject, ConstructionLot, the (English, Portuguese) params arrays, the RestaurantMeals tuple, Beldo choice tuples). Files outside the list were touched only where a shared helper or line type forced it (StoryTalk/StoryAsk callers in Pool, PoolResidents, AmbientTown, Casino, Gym, Arcade and others; Prologue.cs and Tutorial.cs share the (Speaker, En, Pt) tuple with the listed JordaPrologue).

Verification: Editor compile 0 errors and 0 warning CS (Logs/compile8.log). Full EditMode run docs/validation/TASK-046.02/editmode-t04602.xml: 557 tests, 13 failures, identical to the TASK-040.02 baseline (editmode-compare.txt, no new failures, none fixed). English identity (AC2): verify_english.py compares the string-literal multiset of every script before (HEAD) and after: 3,015 literals removed, 1 added (T(meal.English, meal.Portuguese) inside an interpolated string became {meal.English}); all removed literals were read and are Portuguese or Portuguese-side duplicates of an interjection whose English copy remains (verify-english-literals.txt). crosscheck.py confirms 1512 of the 1513 English strings in before-english.json survive as literals; the one miss is that capture recording the Portuguese arg of a concatenated English line (TownStories.cs line 2128 at HEAD; English survives as the concatenation with nextShow).

Not done: DoD3 visual check, left to TASK-046.07. Remaining Portuguese in the 13 files: none (rg for Portuguese, pt tokens and Portuguese letters is clean).

Correction: the Portuguese parameter was removed from 65 declarations (53 helper and constructor names plus 8 local functions), not 54.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Removed the Portuguese parameter, pair types and T(en, pt) calls from the story, dialogue and cutscene code (details in the implementation notes). Live check on a CLI-built Web-Dev export of main through azdr-mcp, no Editor Play mode: Patty's restaurant greeting and the heroine gift offer and reply render in English (docs/validation/TASK-046.02/live-run.md and screenshots). The full sweep of every story scene stays with TASK-046.07.
<!-- SECTION:FINAL_SUMMARY:END -->
