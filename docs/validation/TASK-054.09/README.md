# TASK-054.09: per-turn species AI roll cache

## Decomp trace (AC #1)

- `roll_actor_flag_once` (`src/dungeon/actor/state/roll_actor_flag_once.c`) rolls only while `flags14 & 0x8000` is clear, then sets the bit.
- `apply_scaled_entity_velocity` (`src/dungeon/level/tile.c:28`) clears `flags14 &= 0x7FFE7FFF` on one actor. `process_unflagged_linked_entries` and `_alt` (`tile.c:41`, `tile.c:56`) walk the whole actor ring and call it, split on flag `0x4000`.
- Those two are called from every player turn-committing path: `try_move_player.c:81`, `try_move_carrying_player.c:67`, `begin_front_tile_attack.c:72`, `dispatch_dungeon_category_action.c:70` (mode `0x15`), `target_action_dispatch_g00342.c:70` (trap), `update_player_sleep_action.c:57,67`, `update_lift_object.c:111`, `update_throw_carried_object.c:186`, `update_put_down_carried_object.c:64`, `update_familiar_summoning.c:161`, `update_familiar_deployment_change.c:253` and `update_player_height_step.c:45`.
- `update_player_and_actor_turns.c:362` clears the same bits on the player's own actor only; it is not the ring reset.

Result: resolved. The roll is drawn once per actor per player turn. The earlier "exact caller not located" note was wrong about the caller (it is a ring walk from the player's action, not a per-monster reset).

## Fix (AC #2)

`CommitTowerTurn` now clears `_speciesAiRolls` with the rest of its per-turn state (`TowerGameController.Movement.cs`).

## Which species use the cache (AC #4)

`RollSpeciesAiOnce` has two callers only: Picket theft (`EnemyTheft.cs`, divisor 2) and the Manoeva disguise roll (`FamiliarOrders.cs`, divisor 16). Both were stuck for the rest of the floor after a failed or passed roll.

Tyrant (`MonsterSpecials.cs:70`), Stealth (`MonsterSpecials.cs:46`, `SpeciesActions.cs:111`) and U-Boat dive (`SpeciesActions.cs:102`) never used the cache. They call `RollSpawnRange` directly, once per creature per `CommitTowerTurn`, which already matches one roll per player turn. No change needed for them. The task text assumed they depended on the cache; they do not.

## Tests (AC #3)

`Assets/Tests/Editor/SpeciesAiRollTests.cs`: a roll holds within one turn, a failed roll can pass on a later turn, a passed roll can fail on a later turn.

- `editmode-red.xml`: filtered run before the fix, 3 total, 1 passed, 2 failed (the two cross-turn tests).
- `editmode-full-green.xml`: full suite after the fix, 748 total, 746 passed, 0 failed, 2 Inconclusive (the expected audio-import pair).
- `task recompile`: 0 errors, 0 warnings.

No Play mode and no WebGL run: the change is deterministic RNG bookkeeping covered by EditMode.
