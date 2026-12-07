---
id: TASK-032
title: Fix the Blume Brainwash roll to use the attacker's luck
status: To Do
assignee: []
created_date: '2026-12-07 04:42'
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
- [ ] #1 QueueBrainwash rolls on the attacker's luck, matching the native roll
- [ ] #2 EditMode tests cover the roll for both a wild Blume and a commanded Blume familiar
- [ ] #3 The toggle and player-side behavior are either ported or recorded as a decision in the task notes
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
