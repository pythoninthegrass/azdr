---
id: TASK-032
title: Fix the Blume Brainwash roll to use the attacker's luck
status: Done
assignee:
  - Claude
created_date: '2026-12-07 04:42'
updated_date: '2026-12-07T07:50:00Z'
labels:
  - monsters
dependencies: []
ordinal: 42600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Native try_toggle_brainwash_status (src/dungeon/actor/state/try_toggle_brainwash_status.c) rolls generate_random_value() % attacker->luck + attacker->level / 4 and needs >= 0x30. The remake's QueueBrainwash (TowerGameController.SpeciesAbilities.cs) uses the target's luck (TargetLuck(target)). Native also toggles: a target that already has the brainwash status is cleared instead of skipped, and a player-side attacker applies STATUS_PLAYER_SIDE. Check which of these the remake should port and fix the luck source first.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 QueueBrainwash rolls on the attacker's luck, matching the native roll
- [x] #2 EditMode tests cover the roll for both a wild Blume and a commanded Blume familiar
- [x] #3 The toggle and player-side behavior are either ported or recorded as a decision in the task notes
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
1. Research: native try_toggle_brainwash_status source is not in this checkout (decomp restore is TASK-036), so the roll comes from the task description: rand % attacker->luck + attacker->level / 4 >= 0x30. QueueBrainwash currently rolls RollSpawnRange(TargetLuck(target)); both callers (wild Blume at SpeciesAbilities.cs:72, familiar TryFamiliarBrainwash) already pass the Blume as `caster`.
2. TDD (AC #1, #2): add tests to Assets/Tests/Editor/BlumeBrainwashTests.cs for a commanded Blume familiar and a wild Blume. Use a low-luck attacker vs high-luck target (must always resist) and the inverse (must land). RNG is seeded through TowerRunManager.BeginRun, so results are deterministic. Confirm they fail on the target-luck code.
3. Fix: roll on caster.Luck in QueueBrainwash (not TargetLuck); guard luck <= 0 the same way the existing code does.
4. Toggle and player-side (AC #3): both callers pre-filter already-brainwashed targets and TASK-015.01 deliberately skips them; the familiar path already excludes player-side targets. Proposed decision: do not port toggle-off or STATUS_PLAYER_SIDE now (no remake behavior needs them), record in notes. Revisit if owner disagrees.
5. Verify: EditMode run must show exactly the 13-item main baseline failures and no new warnings. No Play mode. Commit with conventional commit, no attribution trailer.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
QueueBrainwash now rolls RollSpawnRange(caster.Luck) + caster.Level / 4 >= 48 (TowerGameController.SpeciesAbilities.cs). The native source was not available (decomp checkout missing, TASK-036); the formula is taken from this task's description and should be re-checked against try_toggle_brainwash_status.c once TASK-036 lands.
Tests (BlumeBrainwashTests): four new cases for a commanded familiar Blume and a wild Blume, each with a high-luck attacker vs 1-luck target (lands) and a 1-luck attacker vs 255-luck target (resists). Luck is a byte, so the landing cases use level 180 (bonus 45) with luck 255. The red run failed all four on the target-luck code; the green full run has 281 tests, 13 failures, all outside Blume and matching the documented baseline, with no new warnings from touched files. Evidence: docs/validation/TASK-032/.
Decision (AC #3): not porting native toggle-off or STATUS_PLAYER_SIDE. Both callers pre-filter already-brainwashed targets (TASK-015.01), the familiar path already excludes player-side targets, and the remake has no behavior that needs clearing brainwash or flipping sides. Revisit if the owner wants native toggling.
Environment: this checkout had no AzureDreams.Core.dll; restored with task bundle:restore ARCHIVE=<azure-dreams-reimagined/.tools/bundles/unity-assets.zip> because the v0.2.0 release is a draft without unity-assets.zip. Unity runs also touched .vscode/settings.json and Assets/UniversalRenderPipelineGlobalSettings.asset; those are left uncommitted. No Play mode or WebGL build was used (DoD #2, #3 not applicable: no visual change).
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
QueueBrainwash now rolls on the attacker's luck (RollSpawnRange(caster.Luck) + caster.Level / 4 >= 48) instead of the target's. Four new BlumeBrainwashTests cover a commanded familiar Blume and a wild Blume, each landing and resisting; they failed on the old code and pass now. Full EditMode run: 281 tests, 13 failures, none in Blume, matching the documented baseline. Toggle-off and STATUS_PLAYER_SIDE are not ported (decision in notes). The roll formula should be re-checked against the native source after TASK-036.
<!-- SECTION:FINAL_SUMMARY:END -->
