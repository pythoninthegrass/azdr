# TASK-054: dispositions for upstream range d180f0f9..1f2d0266 (issue #10)

Draft from three read-only reviews (tower and gameplay, mobile and UI, art and data), merged and spot-checked on 2026-12-11. Path list: `docs/validation/TASK-054/upstream-paths.tsv`. Dispositions use the TASK-040 vocabulary: ported (PORT), already covered, not applicable, plus OWNER DECISION for behavior the owner must approve and DEFER for work that belongs to another task. The owner answered the eleven open decisions on 2026-12-11; outcomes are in the Owner decisions section and in each row. Nothing here has been built or run; decomp citations marked "unverified" were quoted from upstream comments and not opened.

Ground rules applied: AZDR is English-only (TASK-046), so Portuguese-only hunks are not applicable and ported logic takes the English string; assets are gitignored and ship through the release bundle, so a tracked `.meta` without a payload is normal; the memory and GPU-palette work declined in TASK-040.04, TASK-040.05 and TASK-040 O8 stays declined.

## Verified spot checks

- No `Stench` exists in AZDR scripts or in the decomp (`src`, `docs`). Retail trap IDs are 1 to 19. AZDR picks `% 19 + 1` at `RetailTowerFloor.cs:627`; upstream moves to `% 20 + 1`.
- AZDR `Traps.cs:446` `ExplodeTrap` and `Traps.cs:119` (`TerrainTrapTurns = 20`, `TrapCross`) are the pre-fix versions. The decomp has `create_five_part_target_effect` (`effect/trap.c:592`) and `create_dual_grid_trap_effect` (`effect/trap.c`, near line 1720).
- `check_diagonal_side_height` exists at `level/tile.c:357` and `player/position/begin_front_tile_attack.c` exists. AZDR has no `BlocksDiagonal` or `IsDiagonalSideWall`.
- The six `ai-*.png.meta` files in AZDR are byte-identical to upstream's at 1f2d0266 (commit 2a097bc1, 2026-12-10). Their PNG payloads are not in git and the bundle contents could not be checked.
- `LowObstacleTop`, `HomecomingFurnitureNear`, `StartKohActionPreload`, `ManoevaDisguiseTier` and `BlocksDiagonal` are absent from AZDR scripts.
- `Frog.json` and `Noise.json` exist locally only as `.meta` files.
- Level-up popup, as read in the C: `src/dungeon/player/object/can_entity_gain_level.c`, `raise_entity_level` at line 85. Line 387 is `create_actor_value_popup(stat_gain_m, actor, -2, 1)` and is the level-up popup (`stat_gain_m` is 0x8003, or 0x8002 when `flags14 & 0x2000`). Line 700 (`0x8003, entity, -3, 1`) is the level-down path. The label string "LEVEL UP!!" is not in the decomp; only the label index is confirmed.

## Dispositions

### Tower and gameplay

| Path or group | Disposition | Evidence | Notes |
| --- | --- | --- | --- |
| `Traps.cs` `ExplodeTrap`, `BombTrapCells`, `DamageFromBomb`, `DestroyBombedObjects`; `TrapEffects.cs` `PresentBlastTrap` | PORT | Decomp `effect/trap.c:592`: center power 12, four arms of 8 ticks at power 6, each tile clears its floor object and ground item. AZDR `Traps.cs:446` hits a flat 5-tile cross for 10. | Upstream matches the decomp. Needs `SpellOrImpactDamage`, `RecordTowerHazard` and `_towerItemTraps.RemoveTrapAt`; their existence in AZDR is unchecked. |
| `Traps.cs` `ChangeTrapTerrain`, `FloorMesh.cs` reset | PORT | Decomp `create_dual_grid_trap_effect`: 5x5 patch, 1 to 3 levels. AZDR `Traps.cs:119, 495-505`: cross, 20 turns, fixed delta. | Upstream's 16 turns is its own reading of `unk_6C = 0x10` and may be ticks, not turns. Treat the duration as an inference. Walls and the elevator stay fixed (upstream adaptation). |
| `RetailTowerFloor.cs` `BlocksDiagonal`; `ActorAI.cs`, `Movement.cs` `IsDiagonalSideWall`; `Actions.cs` strike gate | PORT | Decomp `level/tile.c:357` and `player/position/begin_front_tile_attack.c`. AZDR `Movement.cs:880-885`, `ActorAI.cs:86`. | Wall-corner diagonals currently allow strikes. One item; it changes the player attack as well as AI. |
| `TrapStench.mp3` (+.meta), `TrapSounds.cs` Stench cue, `RetailTowerFloor.cs` `% 20 + 1`, Stench enum and case | DECLINED (decision 1) | Not in the decomp or AZDR. Upstream comments call it a "remake addition". | Not a fix: a new non-retail trap that changes trap-room RNG and distribution. Upstream's commit message calls it a stench fix. The sound payload ships in the bundle. |
| `SpeciesActions.cs` Tyrant berserk, `MonsterSpecials.cs` `BeginTyrantBerserk`, `SpeciesAbilities.cs`; Manoeva copy rule; u_boat surface rule; Glacier boulder damage | PORT (verify decomp first) | Upstream cites `select_creature_action_and_target.c`, `u_boat/update_actor_turn_and_action.c`, `glacier/update_moving_item_effect.c`. AZDR has no `_berserkActors`. | Unverified: none of the cited C was opened. One task, each sub-item gated on reading the C. `ManoevaDisguiseTier` is defined outside this batch's paths and is absent from AZDR; port it with the Manoeva item. |
| Stealth: invisibility lasts until the floor's monsters are revealed (`RevealAllInvisible`, `!_seeMonsters`) | PORT (approved, decision 2; read the cited decomp C first) | AZDR `MonsterSpecials.cs:39` reveals on attack. The old AZDR comment says "NOT CONFIRMED". | Replaces a provisional rule with a rule upstream says is decomp-backed (`stealth/start_actor_reaction_step.c` and others, unverified). Check TASK-029 (native special values) before deciding. |
| `SequentialTurns.cs` QuickMonsters phase with the `Movement.cs` hunks | DEFERRED (decision 3) | Upstream: "native: speed adds a pending turn update". Unverified. | Changes combat pacing and balance for Speed, Picket and Quick monsters. |
| `LevelUpPopup.cs` (+.meta), `DamageNumbers.cs` hook, `Experience.cs` `ShowLevelUpPopup` | PORT | Retail popup exists: `can_entity_gain_level.c:387` and `:700`. AZDR has none. | Confirm which call is the level-up text and the literal string before building. World scale and tint are upstream's remake choices; mark them as such. |
| `Experience.cs` `LevelUpCelebrationDuration` 2.4 s to 1.0 s with `PresentLevelUp(progress, elapsed)` | DECLINED (decision 4; keep AZDR's 2.4 s) | Upstream comment: retail holds 0x78 frames (4 s) and "the owner asked" for less. AZDR's 2.4 s is also not retail. | Preference, not fact. Tied to the Koh hop in the art group. |
| `HitchPreload.cs`, `Floor.cs` `PreloadFloorMonsterArt`, `TowerEncounterTable.FloorSpecies`, `MemoryTrim.cs` | DECLINED (decision 5) | TASK-040 O8 (memory-only trimming); AZDR has no `PreloadHdPresentation`. | Part of the resource-optimization batch below. Do not split. |
| `ActorAI.cs` `_turnIntentIndex` and cached `EnemyStepOpen`; `Movement.cs` cached hop state; `HomeRoof.cs` `CachedHomeRank`; `Camera.cs` blind-view renderer cache | PORT (optional, low priority) | AZDR `ActorAI.cs:218` `PlannedCell` scans the list; `Camera.cs:195` calls `GetComponentsInChildren` per update; `HomeRoof.cs:10` reads `CurrentHomeRank` directly. | Same logic, fewer allocations. Group into one task; each hunk is independent. |
| Touch hunks in `Movement.cs` and `TowerGameController.cs` | DEFER to TASK-041 | No touch layer in AZDR. | |

### Mobile and UI

| Path or group | Disposition | Evidence | Notes |
| --- | --- | --- | --- |
| `MobileControlsOverlay.cs`, `MobileGameInputDevice.cs`, `MobileCoinFlip.cs`, `SettingsGearVisual.cs`, `MobileInput.cs`, `MobileGestures.cs` | DEFER to TASK-041 | None of these files exist in AZDR. | `gear.png` is unchanged across the range. |
| `FamiliarCollarButtons.cs`; `collar_blue.png`, `collar_red.png` (+.meta) | DEFER to TASK-041 | Absent from AZDR; TASK-040 O5. | Owner-requested upstream behavior, not retail. When TASK-041 lands, add the `.meta` files and PNGs to the bundle and update the lock. |
| `ai-aggressive`, `ai-attack`, `ai-follow`, `ai-mix`, `ai-prefermagic`, `ai-wait` (.meta) | Already covered | Identical `.meta` files, commit 2a097bc1. | Payload unverified. No AZDR code uses the icons yet; consumers go with TASK-041. |
| `FamiliarOrders.cs` touch hunks (hint gating, collar refresh, Follow/Stop toggle) | DEFER to TASK-041 | AZDR has no `MovementOverride`; keyboard path is `_familiarWaiting` (`TowerGameController.cs:690-699`). | Continues TASK-040 O5. |
| `FamiliarOrders.cs` formation diagram (`DrawFormationDiagram`) | DECLINED (decision 7) | AZDR keeps the 3x3 grid (`docs/Monsters-Familiars.md:126`). Upstream: "follows the owner's description". | Not retail. Recommend decline. |
| `FamiliarOrders.cs` Stay strikes an adjacent enemy | DECLINED (decision 7) | No `MovementOverride` in AZDR. | Read `FamiliarAi.Wait` first. |
| `Settings.cs`, `ShopText.cs` `DrawDoorIcon` replaces "X" and "[Q]" on every back and close button | DECLINED (decision 6) | AZDR `ShopBackButton` at `ShopText.cs:80` draws the door plus the key text. | Not gated to touch, so desktop loses key hints. Recommend decline or gate on touch. |
| `BarryShop.cs`, `MonsterShop.cs`, `GeneralStore.cs` drop the "Just looking around" and "Leave" option | DECLINED (decision 6) | AZDR keeps the retail four-option pages (`BarryShop.cs:293-296`, `MonsterShop.cs:415-416`, `GeneralStore.cs:304`). | Barry's line comes from `TOWN.BIN`. Recommend decline. |
| `Inventory.cs`, `InventoryMenu.cs` swipe and tap hunks, hint gating | DEFER to TASK-041 | `ConsumeFacingSwipe`, `_mobileControls`, `_commandSingleCollar`. | |
| `Title.cs` background release, `Inventory.cs` `KewneStatusSheet()` lazy loader, `AssetMode.cs` `StartKohActionPreload()` | DECLINED (decision 5) | Same memory theme as TASK-040 O8; the definitions live in `MemoryTrim.cs` and the Authored sheets. | Reviewers split on PORT versus decline; the O8 stance wins. Do not port a call without its definition. |

### Art, data and town

| Path or group | Disposition | Evidence | Notes |
| --- | --- | --- | --- |
| Action sheets moved from `Sprites/Monsters/Community` to `Resources/Monsters/Authored` (Cyclone, Ghosh, Kewne indexed, Noise); matching prefab `_atlas` clears; manifest path | Not applicable | AZDR prefabs bind the sheets by GUID (`Cyclone.prefab:121`, `Noise.prefab:121`, `Kewne.prefab:49`, `Ghosh.prefab:153`); upstream's moves keep the GUIDs. Clearing `_atlas` would break `Recolor` and `GroundedIdlePivot` (TASK-040.04, .05). | Memory-only runtime loading. Part of the resource-optimization batch. |
| `Sprites/Characters/Kewne/Community/kewne.png` to `Resources/Tower/KewneStatusSheet.png`; `ReimaginedDemo.unity` (-3060 lines) | Not applicable | AZDR `_kewneStatusSheet` is a serialized field (`Inventory.cs:14`, used at `:787`). | Same batch. |
| `KewneSpriteView*.cs`, `MonsterPalettes.cs`, `MonsterTurnSpriteView.Palette.cs` and matching hunks, `EventFloor.cs` `UseGhoshFallbackSheet`, `ProfilerSessionCapture.cs` | Not applicable | AZDR still recolors on the CPU (`MonsterTurnSpriteView.cs:241, 256, 337`); sheets stay readable. | Profiler-driven fixes for the declined GPU-palette path. The editor tool is marked "Temporary diagnostic". |
| `MonsterTurnSpriteView.cs` `CastColumn` Noise flute; `Noise.json` `magic` action; `install_noise_hd.py` | DEFERRED (decision 9) | AZDR `CastColumn` (`:675-680`) has no Noise case; AZDR's `tools/install_noise_hd.py` lacks 9 upstream lines. | Upstream added it at its owner's request; retail evidence not checked. `Noise.json` is bundle-only here, so its values cannot be compared. |
| `Frog.json`, `Noise.json` pivots; `KohActionsHD/hit.png` | PORT (approved, decision 8; pivots only, see note) | JSON is meta-only locally (`docs/Monsters-Familiars.md:222`). | Cannot verify against AZDR values. Needs a bundle check and a visual comparison. Continues TASK-040.05. |
| `Tools/ground_monster_hd_pivots.py`, `scale_weedy_hd_head.py` | Not applicable | AZDR has its own `tools/ground_hd_monsters.py`; no Weedy tool. | Revisit only if the Frog decision is a port. |
| Resident JSON `far`, `selfy_equipped`, `yoda`, `vivian` (`pixelsPerUnitScale`); `vivian.dxt5z` | PORT | `pixelsPerUnitScale` is read at `RetailTownResidentSpriteView.cs:106`; payloads are meta-only locally and ship through the bundle, as `wedy.dxt5z` did in TASK-040.05. | Scales and the Vivian sheet (head shrunk to 0.865) must change together. Compare with Vivian's retail dimensions first. |
| `RetailTownResidentSpriteView.Reimagined.cs` `!this` guard | PORT | AZDR line 31 has no guard. | Crash guard for destroyed views. Fold into the resident task. |
| `KohSpriteView.cs`, `.ReturnPose.cs`, `.ActionsHD.cs` level-up hop, classic lift fallback, per-cel pivots | PORT | Decomp `player/begin_selected_target_level_up.c`. AZDR still spins (`KohSpriteView.cs:462-465, 1005-1014, 1110-1115`; fixed 11/64 pivot at `ReturnPose.cs:30`). | Frame order beyond cel 1 is upstream's inference. Needs the `Experience.cs` signature change; the duration stays an owner decision. |
| `MonsterTurnSpriteView.Beldo.cs` `RebuildRetailBeldo` | PORT | AZDR still has `if (_beldoSprites != null) return true;`. | Fixes a stale `_beldoClips` null reference. Check against TASK-053 (Beldo gourd mesh) before starting. |
| `RetailTown.cs` `RouletteWalkSurface`; wall-index reload | PORT (roulette part only) | AZDR `RetailTown.cs:409`. | The wall-index reload only helps after a script reload in Play; skip it. |
| `BeldoHomecoming.cs`, `TownInteriorScene.Obstacles.cs` | PORT (repro first) | AZDR checks `TownPositionOpen` only (`BeldoHomecoming.cs:198`); it lacks `LowObstacleTop` and `HomecomingFurnitureNear`. | Table-legs bug probably exists but is not reproduced. |
| `ArrivalWalk.cs` (`TowerEntryKewneWalks`, `PreferKewneForTowerEntry`) | DECLINED (decision 10) | AZDR has no `ArrivalWalk.cs`. | Builds on a staging feature AZDR never ported. |
| `BeldoCredits.cs` removes the Skip credits button | DECLINED (decision 11; keep the button, TASK-042 still fixes its label) | AZDR keeps it (`BeldoCredits.cs:102`); TASK-042 is the clipped-label fix. | Decide together with TASK-042. |
| `Assets/_Recovery/0 (3).unity` | Not applicable | Unity crash-recovery scene. | |
| `CLAUDE.md`, `HANDOFF.md`, `Documentation/CODE_INDEX.md`, `Documentation/MonsterAiCorrections.md` | Not applicable | Upstream docs, mostly Portuguese (CLAUDE.md 94 of 117 added lines, HANDOFF.md 43 of 58). | AZDR has its own `AGENTS.md` and `docs/`. |

## Follow-up tasks

Created on 2026-12-11 as children of TASK-054 after a second pass that read the cited decomp C (results below).

| Task | Scope |
| --- | --- |
| TASK-054.01 | Retail blast trap pattern |
| TASK-054.02 | Crack and Upheaval 5x5 terrain patch |
| TASK-054.03 | Diagonal side-height rule for steps and strikes |
| TASK-054.04 | Level-up value popup |
| TASK-054.05 | Koh level-up hop with latched facing |
| TASK-054.06 | Manoeva copy rule |
| TASK-054.07 | U-Boat dive and surface rules |
| TASK-054.08 | Glacier ice boulder damage formula |
| TASK-054.09 | Per-turn species AI roll cache (verify first) |
| TASK-054.10 | Resident scale JSONs and the Vivian sheet through the bundle |
| TASK-054.11 | Homecoming guest placement (reproduce first) |
| TASK-054.12 | Stale Beldo clip rebuild (depends on TASK-053) |
| TASK-054.13 | Roulette rim walkability |
| TASK-054.14 | Allocation and caching fixes (optional, low priority) |
| TASK-054.15 | Frog and Noise pivot JSON and Koh hit art through the bundle (Noise flute action excluded) |

Not separate tasks: the Tyrant berserk port and the approved Stealth reveal rule were already in TASK-029, so the verified findings were added there (with a correction to its Stealth text). The touch items were appended to TASK-041.

## Verification results

A second pass read the decomp C behind each PORT item. These supersede the table rows above where they differ.

- Blast trap (confirmed): center power 12, four cardinal arms of 8 tiles at power 6, no wall stop, floor objects and ground items cleared, level is the player's (`effect/trap.c:592-642`, `advance_trap_effect_and_process_collisions` at `trap.c:367-399`). The power argument semantics are unread.
- Crack and Upheaval (partly): 5x5 patch, an independent 1 to 3 times 0x20 per tile, lockout while a patch is active (`trap.c:1735-1802`). Do not port upstream's 16 turns: the hold of 0x10 counts callback ticks gated by a status flag. The Crack versus Upheaval sign mapping is unread.
- Diagonal corners (partly): the retail rule is a side-tile surface height above 0x200 (`level/tile.c:357-381`), not "heights differ", so upstream's `BlocksDiagonal` is an approximation. The mapping to AZDR heights is open.
- Level-up popup (partly): the level-up call is line 387 (-2); line 700 is level-down. The text "LEVEL UP!!" is an upstream inference.
- Koh hop (mostly inference): the C confirms a latched facing and a 0x78 timer with no spin (`player/begin_selected_target_level_up.c:20-43`). The hop, the cel order and the 4 s length are upstream's design.
- Tyrant berserk (partly): the C differs from upstream in several ways (timed status 8 to 15 ticks, not a per-floor set; 10 ticks and 8 MP per strike; any occupant in front is hit). Recorded in TASK-029.
- Manoeva (confirmed with corrections): facing tile only, no roll, three modes set from the spawn-table level byte (`monster/manoeva/spawn_manoeva.c:70-80`), so the tier must use the spawn level; upstream's allied 1/16 roll has no support in the C.
- U-Boat (confirmed): surfacing has three modes with different turn costs (`monster/u_boat/update_actor_turn_and_action.c`); the surface callback was not read.
- Glacier boulder (partly): upstream's cited file does not exist; the real code is `glacier/update_pushing_effect.c:288` with the formula at `effect/screen/change.c:740-830`.
- Stealth (partly, supports the approved rule): flag 4 reveals every Stealth and nothing else does; the TASK-029 and `docs/Monsters-Familiars.md:85` statement that casting a spell reveals one is a misread. Recorded in TASK-029.
- Per-turn rolls (strongly indicated, not proven): retail rolls `roll_actor_flag_once` each turn, while AZDR and upstream latch the result per floor. Tracked in TASK-054.09.
- All seven helpers upstream ports depend on exist in AZDR (`SpellOrImpactDamage`, `RecordTowerHazard`, `RemoveTrapAt`, `PresentBlastTrap`, `PresentLevelUp`, `LevelUpCelebrationDuration`, `TerrainBlockHeight`).

## Owner decisions

Answered by the owner on 2026-12-11.

| # | Decision | Outcome | Effect |
| --- | --- | --- | --- |
| 1 | Stench trap and its sound | Declined | `TrapStench.mp3`, the Stench cue, the ID20 pool and the Stench case are not ported. AZDR keeps `% 19 + 1`. |
| 2 | Stealth invisibility ends on floor reveal | Approved | Port, replacing the provisional "until it attacks" rule. Read the cited decomp C first and reconcile with TASK-029. |
| 3 | QuickMonsters second turn phase | Deferred | No port now. Revisit with native turn-order evidence. |
| 4 | Level-up celebration 2.4 s to 1.0 s | Skipped | Keep AZDR's 2.4 s. The Koh hop port must fit the existing duration. |
| 5 | Resource-optimization and memory batch | Declined | Stays declined, consistent with TASK-040.04, .05 and O8. Includes HitchPreload, MemoryTrim, Title release, Kewne lazy loader and the Koh preload. |
| 6 | Shop UI changes | Declined | Keep the retail four-option pages and the key hints. |
| 7 | FamiliarOrders formation diagram and Stay striking | Declined | Keep the 3x3 grid and current Wait behavior. |
| 8 | Frog and Noise HD grounding JSON and the new Koh `hit.png` | Approved | Port through the release bundle. Take the Noise pivot changes only; see the note below. |
| 9 | Noise flute cast | Deferred | No port now. |
| 10 | Tower-entry Kewne walk-in | Declined | `ArrivalWalk.cs` is not ported. |
| 11 | Remove the Skip credits button | Declined | Keep the button. TASK-042 still fixes its clipped label. |

Conflict between decisions 8 and 9: upstream's `Noise.json` change mixes pivot values with the new `magic` flute action. Port the pivots and leave the `magic` action out, and do not take the `install_noise_hd.py` flute line either. Each file has to be split by hand, so compare the diff before installing it. The Frog JSON and Koh `hit.png` carry no such conflict.

## Could not verify

- The release bundle contents (`ai-*` PNGs, `Frog.json`, `Noise.json`); no unpacked bundle or zip is in the repo.
- Whether the table-legs bug reproduces, whether Frog floats today, and whether the new Koh `hit.png` and Vivian sheet are correct. Nothing was built or run.
- Decomp not read: the U-Boat 0x19 surface callback, the action-9 per-tick handler for the Koh hop, the item table behind the monster-reveal items, `apply_attack_power_and_element_effects` power semantics, the sign mapping of the terrain trap callers, and the exact per-turn caller that clears `flags14`.
- `Combat.ResolveSpellDamage` (in a DLL) and its extra level argument.
- The remainder of the `MobileControlsOverlay.cs` diff beyond confirming it is touch code, and the `TowerGameController.cs` and `Movement.cs` hunks, which were read by their changed lines only.
