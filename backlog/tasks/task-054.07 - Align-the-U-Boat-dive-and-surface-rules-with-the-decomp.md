---
id: TASK-054.07
title: Align the U-Boat dive and surface rules with the decomp
status: Done
assignee: []
created_date: '2026-12-11T21:04:00Z'
updated_date: '2026-12-16T22:01:41Z'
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
  - docs/validation/TASK-054.07/README.md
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
- [x] #1 With no MP the U-Boat surfaces and the surfacing consumes the turn
- [x] #2 Adjacent and able to act, it surfaces and then continues with the attack in the same turn
- [x] #3 The wild dive follows the retail conditions (not submerged, distance 2 or more, 1/8 roll)
- [x] #4 The unread surface callback is read or the gap is documented
- [x] #5 EditMode tests cover the surfacing modes and the dive trigger
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Read the 0x19 surface callback. 2. Write failing tests for the mode 0 and mode 1 surfacing cases and the dive condition. 3. Rework the SpeciesActions.cs U-Boat branch. 4. Run the EditMode suite; no Play mode.

Retail re-trace (decomp 84b169752), all read directly:

- u_boat/update_actor_turn_and_action.c:48 MP 0 while submerged -> begin_actor_exclusive_action(entity, ctx, sprite, 0, 0), i.e. mode 0. Above water with MP 0 it only resets to idle frames, so it never acts (no dive either).
- Same file, line 179 action switch: action 8 -> try_turn_actor_toward_target + begin_u_boat_attack_action. Actions 9/10 while submerged -> mode 0. Actions 1-3 (spells) while submerged -> mode 1. Actions 5-7 (reactions) -> mode 2 gated on the leader's unk_A4.halves.high and pending_action_count. Command 0xB/default -> choose_and_execute_actor_step (walks while still submerged).
- begin_u_boat_attack_action.c: aura_active == 0 -> the normal attack (action 0x11). aura_active != 0 -> begin_actor_exclusive_action(..., 1, 1): mode 1.
- begin_actor_exclusive_action.c: mode 0 does pending_action_count++ plus advance_status_timers and pending_turn_updates-- (the turn is spent). Mode 1 costs no turn and leaves the pending action in place.
- leave_actor_aura_mode.c (the 0x19 completion handler): clears aura_active; only when unk_B4.parts.mode == 0 does it clear the pending action (action_flags &= ACTOR_ACTION_CLEAR_PENDING_MASK). Mode != 0 therefore re-enters update_actor_turn_and_action with action 8 still pending and now above water, so the strike lands the same turn.
- select_creature_action_and_target.c:869-893 wild dive: chebyshev distance to reference_tile_object (Koh) >= 2 AND aura_active == 0 AND roll_actor_flag_once(creature, 8) set action_state_flags 0x100 -> action_flags = 0x800A. Submerged with nobody on its own tile it falls through to the common tail at 1111.
- ability_eligibility.c:185 choose_usable_ability_or_attack returns action 8 only when the distance to the engage target is exactly 1 (plus the height and diagonal-side checks); otherwise -1, which the caller turns into command 0x800B. So the pending attack, and therefore the mode-1 surface, requires a strikable target, not merely distance <= 1.
- roll_actor_flag_once.c: divisor 8 -> generate_random_value() % 8 == 0, latched by flags14 0x8000. The latch clear is TASK-054.09's scope; this task keeps the fork's per-call roll.

Fork change (TowerGameController.SpeciesActions.cs TryEnemySpeciesAction, submerged branch):
1. IsFrog or MonsterExhausted -> Surface + return true (mode 0: turn spent, no strike). Unchanged.
2. Replace "canAct && distance <= 1" with the caller's own strike condition (canAct && engage target chosen && CanStrike), then Surface + return false so Movement.cs's canAttack/attack planning resolves the normal attack in that same turn (mode 1). The attack is neither swallowed (the branch no longer returns true) nor doubled (it is the only path that strikes).
3. Neither applies -> stay submerged and let the caller plan the walk, matching command 0xB.
The dive gate (distance >= 2 to Koh, above water, 1-in-8) already matches the retail conditions and stays as is.

Known deviation to document: the fork's canAct also excludes blind/confused/fleeing, so a blinded or confused submerged U-Boat keeps its turn under the water, where retail would still have queued action 8 and surfaced to swing. Spell/reaction surfacing (modes 1 and 2 for actions 1-3 and 5-7) is outside this task's acceptance criteria; the fork has no pending-reaction concept.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Implemented: TryEnemySpeciesAction gained an engageCell param (caller passes targetCell); submerged branch is now IsFrog||MonsterExhausted -> Surface + turn spent (mode 0); canAct && hasEngageTarget && !IsSacredTile(engageCell) && CanStrike(from, engageCell) -> Surface + return false so the caller's attack planning strikes the same turn (mode 1); otherwise stay submerged and walk (retail command 0xB). Dive gate unchanged (already matched retail conditions). Deviations documented in docs/validation/TASK-054.07/README.md: per-turn RollSpawnRange(8) vs the flags14 0x8000 latch (TASK-054.09), spell/reaction surfacing has no fork equivalent, fork canAct also excludes blind/confused/fleeing, 0x19 callback identity remains an inference (AC #4 gap documented).

Verified EditMode: Assets/Tests/Editor/UBoatDiveSurfaceTests.cs (red confirmed first on the acceptance assertions), 737 passed 0 failed 2 Inconclusive baseline. Harness fixture tests added later (see below): full run 743 passed 0 failed 2 Inconclusive.

Verified Web-Dev (task build:dev TAG=t05407, harness, demo floor 1, seed 9 pins the 1-in-8 dive roll as the round's first RetailRng draw): dive at distance 2 and 3 with the 'U-Boat dives underground.' HUD message; submerged puddle + periscope visual; adjacent full-MP surface resolved 'U-Boat surfaces.' plus one 10-damage hit in the SAME turn (HP 30->20, single strike).

Gap closed (DoD #3): added harness command set_monster_mp (raw MpRaw on the living monster at a cell, reports mpBefore/mpAfter, takes no turn; commit 12c39810 with command + controller tests). On task build:dev TAG=t05407b: dive reproduced with seed 9, set_monster_mp mpBefore 20735 -> 0, Koh adjacent full MP, one step -> 'U-Boat surfaces.' with HP 26 -> 26 (no strike): mode-0 surface consumed the turn. Evidence: docs/validation/TASK-054.07/surface-zero-mp-no-strike.png + README section.

Harness fact learned: a fresh open_build sits at the title; run new_game before enter_tower ('this command needs the town' otherwise).
<!-- SECTION:NOTES:END -->
