---
id: TASK-054.09
title: Verify and fix the per-turn species AI roll cache
status: To Do
assignee: []
created_date: '2026-12-11T21:04:00Z'
updated_date: '2026-12-16T22:12:11Z'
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
ordinal: 97600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Retail roll_actor_flag_once (../azure-dreams-decomp/src/dungeon/actor/state/roll_actor_flag_once.c) rolls only while actor flags14 & 0x8000 is clear, then sets that bit and writes action_state_flags bit 0x100 on success or clears it on failure. level/tile.c:34 (apply_scaled_entity_velocity) clears flags14 &= 0x7FFE7FFF for each actor in the ring, which is the per-turn reset, so the 1/N rolls (Tyrant 1/32, Stealth 1/4, U-Boat dive 1/8 and others) look per turn. The exact per-turn caller was not located, so 'per turn' is strongly indicated and not proven. AZDR's RollSpeciesAiOnce (SpeciesActions.cs:60-66) caches one result per actor until the floor resets (SpeciesActions.cs:435); upstream keeps that behavior too. If the roll is per turn, every species that uses the cache is wrong. This task is verify-first: find the caller that resets flags14 each turn, then clear or redraw the cache every monster turn. It overlaps the Tyrant and Stealth work in TASK-029.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 The per-turn reset of flags14 & 0x8000 is traced to its caller, or the question is recorded as unresolved
- [x] #2 If per turn is confirmed, the species roll cache is redrawn or cleared every monster turn
- [x] #3 EditMode tests show a failed roll can succeed on a later turn
- [x] #4 Species that depend on the cache (Tyrant, Stealth, U-Boat) are checked against the new behavior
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
1. Trace the per-turn reset in the decomp. 2. Write a failing test that a failed roll can succeed on a later turn. 3. Change RollSpeciesAiOnce and the floor reset. 4. Run the EditMode suite; no Play mode.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Per-turn reset traced: process_unflagged_linked_entries[_alt] (level/tile.c) walks the whole ring from every player turn-committing path and clears flags14 & 0x8000, so the roll is once per actor per player turn. The caller at update_player_and_actor_turns.c:362 only resets the player's own actor. Fix: CommitTowerTurn clears _speciesAiRolls (e68e996e). Only Picket theft and the Manoeva disguise use the cache; Tyrant, Stealth and U-Boat roll directly once per creature per turn and were already correct. Evidence in docs/validation/TASK-054.09 (d1d1ba5b). EditMode: 748 total, 0 failed, 2 expected Inconclusive; recompile 0 errors 0 warnings. Status left for the owner to close.
<!-- SECTION:NOTES:END -->
