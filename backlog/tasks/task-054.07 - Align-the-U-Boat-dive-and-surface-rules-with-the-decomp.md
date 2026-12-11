---
id: TASK-054.07
title: Align the U-Boat dive and surface rules with the decomp
status: To Do
assignee: []
created_date: '2026-12-11 21:04'
labels:
  - upstream-review
  - tower
  - monsters
dependencies: []
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
parent_task_id: TASK-054
priority: medium
ordinal: 95600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Retail ../azure-dreams-decomp/src/dungeon/monster/u_boat/update_actor_turn_and_action.c treats aura_active as submerged, and surfacing is begin_actor_exclusive_action (action 0x19) with a mode argument. With MP 0 while submerged it surfaces in mode 0 and the surface consumes the turn (pending_turn_updates--, advance_status_timers). The dive commands (action 9 or 10) while submerged also use mode 0. A plain attack (action 8, begin_u_boat_attack_action.c) while submerged uses mode 1: it surfaces without consuming the turn and the pending action continues. Spells 1 to 3 while submerged use mode 1. Reaction codes 5 to 7 while submerged use mode 2, gated by a shared counter. The wild dive (../azure-dreams-decomp/src/dungeon/actor/select_creature_action_and_target.c:869-876) needs the monster not submerged, Chebyshev distance to Koh of 2 or more, roll_actor_flag_once(8), and sets action_flags 0x800A. AZDR's SpeciesActions.cs:75-81 surfaces and returns true when canAct and the distance is 1 or less, which ends the turn where retail would continue; line 85 rolls RollSpawnRange(8) every turn. Unread: the 0x19 surface callback itself.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 With no MP the U-Boat surfaces and the surfacing consumes the turn
- [ ] #2 Adjacent and able to act, it surfaces and then continues with the attack in the same turn
- [ ] #3 The wild dive follows the retail conditions (not submerged, distance 2 or more, 1/8 roll)
- [ ] #4 The unread surface callback is read or the gap is documented
- [ ] #5 EditMode tests cover the surfacing modes and the dive trigger
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Read the 0x19 surface callback. 2. Write failing tests for the mode 0 and mode 1 surfacing cases and the dive condition. 3. Rework the SpeciesActions.cs U-Boat branch. 4. Run the EditMode suite; no Play mode.
<!-- SECTION:PLAN:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
