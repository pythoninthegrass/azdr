---
id: TASK-015.05
title: Add the Viper Bite manual command
status: In Progress
assignee: []
created_date: '2026-12-07 00:42'
updated_date: '2026-12-07 04:51'
labels:
  - tower
  - monsters
dependencies: []
references:
  - docs/MonsterTraitsAndAbilities.md
  - docs/DecompilationReference.md
parent_task_id: TASK-15
priority: medium
ordinal: 35600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Native: 'Bite' / 'Decreases HP with poison.' (the hint does not match the code: the Viper hit lowers ATK by 1 through roll_actor_stack_split, blocked by trait 0x4000). Plain attack cost 1 MP (monster/viper/update_staged_movement_and_restore_actor.c). The wild egg grab and the ATK-lowering hit already exist in the remake.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Bite uses the native Viper attack path, costs 1 MP and applies the attack-lowering hit with its 0x4000 protection rule
- [x] #2 EditMode tests cover command dispatch and the MP cost
- [x] #3 The command appears in the familiar command UI
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Implemented in commit 7118659e3 on branch task-015-05.

Bite (species 36) now dispatches from TryFamiliarSpeciesAbility (TowerGameController.SpeciesAbilities.cs): it strikes the enemy in the ordered direction, or the nearest enemy in reach, through QueueViperStrike, which spends the plain attack cost BiteMpRaw = 256 (native spend_actor_mp(actor, 0x100)) and resolves the contact hit with QueueCreatureDamage(contact: true), so the existing roll_actor_stack_split port (QueueCreatureDamage -> QueueViperAttackDown -> ResolveViperAttackDowns, TowerGameController.MonsterTraits.cs) supplies the ATK-lowering hit and its 0x4000 party-shared guard. Nothing was reimplemented; HasSpeciesCommand and SpeciesCommandLabel in TowerGameController.SpeciesActions.cs add the command to the collar menu (name 'Bite' / 'Mordida').

Hint mismatch, as the task says: the native hint 'Decreases HP with poison.' does not match the code (no HP or poison effect in roll_actor_stack_split; the hit lowers current_attack by 1, never below 1, chance rand % luck < 16, blocked by trait 0x4000). The command name is used verbatim and the mismatch is recorded in the code comment above QueueViperStrike.

MP rule kept from the surrounding commands: retail spend_actor_mp only subtracts what is left, but a player-ordered familiar must afford the cost, so the command refuses when MpRaw is below the cost unless MP protection is active (same shape as TryQueueSpeciesObstacle and the magic branch of PlanManualFamiliarOrder).

Tests: new Assets/Tests/Editor/ViperBiteTests.cs (4 tests) covers command registration and label, dispatch and the 1 MP cost, the no-MP refusal, and the 0x4000 guard plus the minimum-1 rule. EditMode run Logs/editmode-20261206-200254.xml: 269 total, 254 passed, the 13 documented baseline failures and no others. task recompile: 0 errors, 0 warnings. The two AssetImportValidationTests audio entries report Inconclusive ('Audio folders not found under Assets/AzureDreams/Audio'); that folder is empty on this worktree because commit 01fadecd7 moved the audio out, so it is not caused by this change.

Not done here, by design: no Unity Play mode and no WebGL export, so the task's Definition of Done items 2, 3 and 4 (play/visual evidence under Validation) remain for the owner session.
<!-- SECTION:NOTES:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
