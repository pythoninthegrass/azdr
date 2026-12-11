---
id: TASK-040
title: 'Reconcile the upstream changes from GitHub issue #9'
status: In Progress
assignee: []
created_date: '2026-12-08T19:48:21Z'
updated_date: '2026-12-11T03:26:12Z'
labels:
  - upstream-review
dependencies: []
references:
  - https://github.com/pythoninthegrass/azdr/issues/9
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/commit/d180f0f92e86dc3b3cfabb4bed3837766960a02b
type: task
ordinal: 59600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Track disposition of the changes proposed in the first upstream reconciliation issue for commit d180f0f9. AZDR is a hard fork and the presence or absence of an upstream filename alone does not establish whether the corresponding behavior is already covered. Keep the shared GitHub issue open until all proposed work and review items are resolved.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Every reconciliation subtask is Done.
- [ ] #2 Each proposed upstream change has a recorded disposition: ported, already covered, or not applicable, with supporting evidence.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
- [ ] #6 After all subtasks are Done, the final commit message ends with `Closes #9`.
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Read issue #9 (gh issue view 9) and the upstream commit file list (gh api, 300 paths; the issue body truncates it) and map each path group to a subtask.
2. Read TASK-040.01 to 040.06 (notes, final summaries, acceptance criteria) and build a table: proposed change, subtask, disposition (ported, already covered, not applicable), evidence path or commit.
3. Locate 040.01 evidence (no Validation/TASK-040.01 folder) and flag proposed changes with no recorded disposition or weak evidence; ask before filling gaps.
4. Review the gap paths against AZDR (owner chose this over closing with gaps): upstream diff versus AZDR code and pixel comparison, no game code changes.
5. Write Validation/TASK-040/dispositions.md and lint it with the repo markdownlint config.
6. Check acceptance criteria and DoD only where evidence exists. DoD #1 wording (13-item baseline) is stale; use the TASK-046 bar: zero failed EditMode tests, two expected Inconclusive audio tests, no new warnings. Cite the latest recorded run instead of claiming a fresh one.
7. Set Done only if every checked item has evidence; otherwise leave In Progress and ask the owner about the open items (O1 to O9).
8. Commits: Validation evidence (docs(upstream)), backlog task file (Closes #9 only when the task closes), any .serena changes separately. No push.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-10 closeout review. All six subtasks (040.01 to 040.06) are Done, checked from their task files. Dispositions for every upstream path group are in Validation/TASK-040/dispositions.md. The issue body truncates the changed-path list, so the 300 paths came from the upstream commit via gh api. The Copilot draft in the issue was not used as evidence (filename matching only).

AC2 stays unchecked: the review found upstream differences with no recorded disposition (dispositions.md O1 to O9): NyuelIndexed.png racetrack sheet (same flattened-sheet defect as 040.05, not in its batch), equipped.png art swap, tower-return fade when carrying an item, Aura Bike town-only contacts, familiar Follow/Wait override, town cat and bird pivot, tower HUD gold icon and gear placement, elevator sheet release, debug trap names. CarpenterFenceUv.cs and KohSpriteView.ArchmageWand.cs are not applicable (no such code or history in AZDR). Touch-driven hunks across the Mobile*, HudForm, Inventory and InventoryMenu files are not applicable and go with TASK-041. No game code was changed and no follow-up tasks were created.

DoD #1: the '13-item baseline' wording is stale. The bar used is the TASK-046 one: zero failed EditMode tests, the two Inconclusive audio tests, no new warnings. No tests were run during this closeout. Cited run: Validation/TASK-046.07/editmode-results-stairs.xml (597 tests, 595 passed, 0 failed, 2 Inconclusive, result Passed) with zero warning CS in build.log and recompile.log; no files under Assets/ changed after that run. DoD #2, #3 and #4 are checked from the subtasks' own notes and the existing Validation/TASK-040.0x folders, not re-verified; 040.01 has no Validation folder and rests on notes and commits 0b7ce9d4 and 1dd8deaf. DoD #5 is checked against the commit messages of the TASK-040 commits (no attribution trailers). DoD #6 stays unchecked until the open items are resolved.

Not done: Done status, final summary, and the Closes #9 commit, because AC2 has no evidence for O1 to O9.
<!-- SECTION:NOTES:END -->
