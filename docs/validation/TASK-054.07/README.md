# TASK-054.07 — U-Boat dive and surface rules

## Retail reference

In decomp `84b169752`, the wild dive gate is [`select_creature_action_and_target.c:869–878`](https://github.com/thingstuffs/azure-dreams-decomp/blob/84b169752/src/dungeon/actor/select_creature_action_and_target.c#L869-L878) (`case MONSTER_U_BOAT`): above water (`unk_B4.parts.aura_active == 0`), Chebyshev distance to `reference_tile_object` (Koh's tile) `>= 2`, and `roll_actor_flag_once(creature, 8)` leaving `action_state_flags & 0x100` set, then `action_flags = 0x800A` — the dive is the whole turn. There is no MP gate on the dive. `roll_actor_flag_once` draws `generate_random_value() % 8 == 0` and latches the result in `flags14 & 0x8000` for the floor cycle; the fork re-rolls per turn (see Deviations).

Submerged, the same case checks who occupies the U-Boat's own tile; otherwise it falls through to the common engage tail at [`select_creature_action_and_target.c:1111–1125`](https://github.com/thingstuffs/azure-dreams-decomp/blob/84b169752/src/dungeon/actor/select_creature_action_and_target.c#L1111-L1125): `choose_best_eligible_entry(position, creature, 2)`, then `choose_usable_ability_or_attack`. That helper ([`ability_eligibility.c`](https://github.com/thingstuffs/azure-dreams-decomp/blob/84b169752/src/dungeon/actor/ability_eligibility.c)) returns action 8 only when the engage target is exactly one tile away and strikeable, else `-1` (command `0x800B`, a plain walk). A pending action 8 dispatches through [`begin_u_boat_attack_action.c`](https://github.com/thingstuffs/azure-dreams-decomp/blob/84b169752/src/dungeon/monster/u_boat/begin_u_boat_attack_action.c): above water it is the normal attack; submerged it calls `begin_actor_exclusive_action(..., mode 1, ...)`.

[`begin_actor_exclusive_action.c`](https://github.com/thingstuffs/azure-dreams-decomp/blob/84b169752/src/dungeon/monster/u_boat/begin_actor_exclusive_action.c) mode 0 (the MP-0 path from [`update_actor_turn_and_action.c`](https://github.com/thingstuffs/azure-dreams-decomp/blob/84b169752/src/dungeon/monster/u_boat/update_actor_turn_and_action.c)) spends the turn surfacing (`pending_turn_updates--`); mode 1 costs nothing. The completion handler [`leave_actor_aura_mode.c`](https://github.com/thingstuffs/azure-dreams-decomp/blob/84b169752/src/dungeon/monster/u_boat/leave_actor_aura_mode.c) clears `aura_active` and only for `unk_B4.parts.mode == 0` clears the pending action, so a mode-1 surface re-enters the action switch with action 8 still pending and strikes the same turn. Above water with MP 0, `update_actor_turn_and_action.c` only resets to idle frames: the boat acts at all — it neither dives nor attacks.

## Fork change

`TryEnemySpeciesAction` (`TowerGameController.SpeciesActions.cs`) submerged branch:

- `IsFrog || MonsterExhausted` → `Surface` and consume the turn (retail mode 0). Unchanged behavior.
- The old `canAct && distance <= 1 → Surface + return true` swallowed the strike (the turn was spent surfacing and the caller's attack planning never ran). It is replaced by the caller's own strike condition (`canAct && hasEngageTarget && !IsSacredTile(engageCell) && CanStrike`) → `Surface` and return false (retail mode 1), so `TowerGameController.Movement.cs`'s existing `canAttack`/`attack` planning — which already re-checks `!IsSubmerged` — resolves the single normal attack in the same turn. The attack is neither swallowed nor doubled: the branch itself never deals damage, and it is the only path that surfaces for a strike.
- Otherwise the boat stays submerged and the caller plans the walk (retail command `0xB`).
- `TryEnemySpeciesAction` gained an `engageCell` parameter (the caller's chosen engage target) because the retail strike gate measures reach to the engage target while the dive gate measures distance to Koh.

The dive gate (`distance >= 2` to Koh, above water, 1-in-8 roll) already matched the retail conditions and is unchanged.

## Deviations (documented, not changed here)

- The retail 1-in-8 dive roll is latched per floor cycle by `roll_actor_flag_once` (`flags14 & 0x8000`); the fork re-rolls `RollSpawnRange(8)` every eligible turn. The per-roll distribution matches; the latch semantics are TASK-054.09.
- Retail surfaces submerged actors for pending spell (mode 1) and reaction (mode 2, gated on the leader's `unk_A4.halves.high` and `pending_action_count`) actions (`update_actor_turn_and_action.c` action switch, commands 1–3 and 5–7). The fork has no pending-reaction concept and spell casting is not reachable by wild monsters, so those paths have no fork equivalent to align.
- The fork's `canAct` also excludes blind, confused, and fleeing, so those submerged boats keep their turn underwater; retail would still have queued action 8 and surfaced to swing (a confused boat swings randomly). Existing fork-wide species-action gating, outside this task's acceptance criteria.
- The 0x19 completion callback identity is an inference: the `uboat_callbacks` table (data at `0x80176374`, `include/dungeon/monster/u_boat.h:84`) is raw, never-decompiled data. `leave_actor_aura_mode` is the only function reading `unk_B4.parts.mode` at completion, and `update_rotating_actor_aura.c:60` fades the aura on `action_id == 0x19`.

## EditMode

| Command | Passed | Failed | Inconclusive |
| --- | ---: | ---: | ---: |
| `task test TAG=t05407-red2 -- --filter UBoatDiveSurfaceTests` | 3 | 4 | 0 |
| `task test TAG=t05407-green3 -- --filter UBoatDiveSurfaceTests` | 7 | 0 | 0 |

Counts from `Logs/editmode-t05407-red2.xml` and `Logs/editmode-t05407-green3.xml`. The red-phase failures were the two behavior assertions — the adjacent strike (`Expected: greater than 0, But was: 0`) and the sacred-tile case surfacing when it should stay under (`Expected: True, But was: False`) — plus two EditMode log-noise failures from `UBoatPuddleView` calling `Object.Destroy` (play-mode only) that the test now tolerates with `LogAssert.Expect`; their behavior was already correct. The two target tests went red with the exact acceptance-criteria assertions before any production change; `AnExhaustedBoatAboveWaterDoesNotDive` and the dive-gate guards were written to hold current behavior that the retail trace confirms.

The fixture (`Assets/Tests/Editor/UBoatDiveSurfaceTests.cs`) drives real enemy turn planning through `TryTowerAction(Vector2Int.zero)`: a submerged boat with `MpRaw == 0` surfaces with no damage queued and the cell unchanged (mode 0); a submerged boat with MP and an adjacent strikable Koh surfaces and queues damage in the same turn (mode 1); Koh on a sacred tile removes the strike and the boat stays submerged; the dive needs Chebyshev distance 2 with a passing roll pinned via `_run.Rng.Seed`, never dives at distance 1, and above-water MP-0 boats do not dive. Player damage is read from `_pendingPlayerDamage`: `ResolveTowerTurnEffects` is presentation-driven (`t >= 1f`) and never runs in EditMode, so the queue holds exactly the turn's committed damage (verified with temporary debug logs: the mode-1 turn plans `attack=True`).

`task test TAG=t05407-full`: 737 passed, 0 failed, 2 Inconclusive (`AudioCliffs_Exist_InExpectedFolders`,
`AudioClips_ImportSettings_AreWebGLCompatible`) — the known audio-import baseline.

`task recompile` (`Logs/recompile-t05407.log`): success, no errors, no `warning CS` lines.

## Web-Dev validation

`task build:dev TAG=t05407` succeeded with zero C# warnings (`Logs/webgl-dev-t05407.log`). The harness
served `Build/WebGL-dev-t05407` in its isolated headless Chrome profile at `http://127.0.0.1:65053/` and
`close_build` returned `{"closed":true}` after capture. Console noise was the known demo-floor
`SphereCollider` error and one resource 404. The zero-MP case below needed the `set_monster_mp` fixture, so
it was validated on `task build:dev TAG=t05407b` (`Logs/webgl-dev-t05407b.log`, zero C# warnings;
`Build/WebGL-dev-t05407b`, harness at `http://127.0.0.1:55081/`, also closed after capture).

The dive roll is the retail LCG (`RetailRng`: `seed = seed * 1103515245 + 12345; value = (seed >> 16) & 0x7FFF`)
with the fork's rejection sampler (`32768 - 32768 % 8 = 32768`, so exactly one draw). With no earlier draw in
the round, seed 9 is the smallest seed whose first draw is divisible by 8, so `seed {"seed":9}` before the
turn pins the 1-in-8 dive roll to pass. Scenario: `new_game` (a fresh boot sits at the title until a run is
started), `enter_tower {"generated":false}` (demo floor 1),
`kill {"all":true}` to clear the floor, `spawn {"species":"U-Boat","level":5,...}` (the label comes from
egg catalog id 24), `seed`, then one `step`; teleports and spawns between attempts consume no turn.

| Case | Observation |
| --- | --- |
| Wild dive, distance 2 | With Koh stepping `[5,4]` → `[5,5]` and the boat at `[7,4]`, the HUD reported [“U-Boat dives underground.”](dive-seed9.png); a second staging at distance 3 reproduced it. |
| Submerged state | After the dive the boat's renderers are off and the tile shows the [black puddle with periscope](submerged-puddle.png) (boat at `[2,5]`, Koh at `[4,5]`); the minimap keeps the red creature pixel. |
| Surface + strike, same turn (mode 1) | Koh adjacent (`[6,4]`, boat submerged at `[7,4]`), full MP, one `step {"dir":"down"}` to `[6,3]` keeping Chebyshev 1: the same turn showed [“U-Boat surfaces.” and one hit](surface-attack-same-turn.png), HP 30 → 20 — a single 10-damage strike, so the attack was neither swallowed nor executed twice. |

### Zero-MP mode-0 surfacing — live-verified with the `set_monster_mp` fixture

The earlier gap (no harness command could set a wild monster's MP) is closed: `set_monster_mp` writes the
raw `MpRaw` word on the living monster at a cell and reports `mpBefore`/`mpAfter` without taking a turn
(`IHarnessGame.SetMonsterMp`, covered by `SetMonsterMp_ChangesOnlyTheRawMpAndTakesNoTurn` and
`SetMonsterMp_RefusesACellWithoutALivingMonster`). Same build, same turn: after the dive reproduced with
seed 9 ("U-Boat dives underground."), `set_monster_mp {"cell":[7,4],"mp":0}` returned
`mpBefore 20735 → mpAfter 0`; Koh teleported to `[6,4]` (Chebyshev 1, full MP) and one
`step {"dir":"down"}` resolved [“U-Boat surfaces.” with the boat at `[7,4]` and HP 26 → 26](surface-zero-mp-no-strike.png)
— the surface consumed the turn and no strike followed, matching retail mode 0. The EditMode test
`WithNoMpLeftTheSurfaceTakesTheWholeTurnAndNoStrikeFollows` covers the same rule with the cell-unchanged
assertion the live staging cannot pin (the harness gives no read of the monster's turn budget).
