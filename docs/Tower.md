# Tower

Reference for the playable procedural tower: movement architecture, floor/item/run managers, original-backed action predicates, delivery gates, trap rooms, monster dens, the Pulunpa spawn port and Redesigned tower art. It is a playable implementation, not a complete retail port; non-retail fallbacks are called out.

## Playing the tower

- Open `Assets/AzureDreams/Scenes/ReimaginedDemo.unity` and enter Play Mode. Face the east town gate and press E.
- Controls: WASD moves; Shift + direction aims; F attacks; Space waits; E interacts or uses a carried potion; R returns to town. On floor 2, E near the visitor talks instead of using a potion. Step onto the exit stairs to advance.
- Every production-scene floor uses the procedural 64x64 generator (not 32x32). The camera (`TowerGameController.Camera.cs`) follows the interpolated player view in `LateUpdate`, keeping the authored offset; it does not change town or authored-demo cameras and is not a port of the PSX camera equations.
- Floor 2 is an event floor: procedural terrain with random monsters, creature views and occupancy flags suppressed. One visitor spawns near the entry, away from stairs and items/traps where possible; dialogue costs no turn and the visitor neither blocks corridors nor is targetable. Leaving floor 2 by stairs advances to floor 3, removes the visitor and restores normal spawns. The parameterless core `Generate()` still populates monsters; `Generate(bool populateMonsters)` adds the control and `TowerFloorManager` passes `false` for floor 2.
- `TowerDamageLedger` keys player and familiar damage to each pre-turn enemy index. Shared-target hits combine, different targets do not share damage, and all queued effects apply before defeated creatures are removed.

Remaining fidelity work: terrain meshes and some visuals are proxies; heights, encounter tables, monster abilities, item/trap effects and combat values use authored fallbacks; the run seed is the deterministic demo seed. The floor-2 visitor has a placeholder visual and authored dialogue (original visitor selection, story conditions and event scripts are unbound). Koh's walking sheet has one direction and authored timing.

## Architecture and movement

- `TowerGameController.cs` keeps scene construction, input, inventory and area transitions. `TowerGameController.Movement.cs` adapts the tested pure core to Unity. Town uses continuous, normalized movement with bounded collision substeps; NPC, building and wall footprints block. The tower gate switches to the grid-based tower.
- Tower actions read one pre-turn snapshot for player, creature and familiar. The pure resolver commits cell changes and all views interpolate on one shared clock. A frame that completes a turn cannot accept a second action. Wait and a successful potion use consume one shared turn. Idle frames do not advance AI. Stairs are processed after presentation completes.
- `AzureDreams.Core/TurnSystem.cs` applies deterministic demo conflict rules: no swaps, higher-priority same-target winner, stable input-order ties, recursive blocking propagation, and guards for malformed moves and duplicates. Every actor, including waiters, must appear exactly once. It rejects diagonal movement intents, so movement stays cardinal.
- Fidelity boundary: conflict priorities, simplified damage/AI, the demo map and recruitment are demo decisions, not retail behavior; town locomotion visuals are not recovered animation data.

### Core integration

- `Assets/Plugins/AzureDreams.Core.dll` is consumed explicitly by `AzureDreams.Runtime.asmdef`. `tools/sync_core.py` runs the core tests and builds/imports the Unity-safe netstandard2.1 assembly. Build property `UnityPort=true` excludes the filesystem-based `SaveSystem.cs` and its System.Text.Json dependency; Unity keeps its browser-compatible persistence adapter.
- Run the sync with `TMPDIR` set to a private scratch directory, never in parallel with other core builds. `docs/core-import.json` records the DLL SHA-256 and source digests. Re-run the sync after any core source change, before Unity QA. Only the lead publishes Core.dll.

### Renderer repair

- `PsxSpriteRenderer` keeps serialized atlas, metadataJson and palettesJson and supports import data plus opt-in StreamingAssets downloads (raw bytes decoded to a linear texture so index bytes are not color-managed). Frames are built with Color32 buffers in bounded coroutine batches; leases share frames, an in-flight registry prevents duplicate baking, and the last release destroys generated Sprites/Textures. The shared lookup holds at most 32 active resources. Real RGB555/STP words take precedence (word 0 transparent, STP black visible); there is no retail callback sequencing or PS1 ABR blending.
- `PsxLowResRender` downsamples the actual source and presents to Unity's actual destination. It is a pixelation effect, not reduced shading; WebGL speedups are unmeasured.

### Open verification items

The movement snapshot (Unity 6000.6.7f1, isolated copy) passed 97 pure core, 63 PlayMode and 37 EditMode tests; later totals below supersede it. Still open: independent smoke testing, `DemoSceneMovementSmokeTests` (added afterward), WebGL execution and profiling. Original floor generation/geometry, complete sprite animation semantics and verified retail combat remain separate reconstruction work.

## Generation contract and managers

Managers live in `Assets/AzureDreams/Scripts/`, separate from `TowerGameController*.cs`, and reuse Core (`DungeonGenerator`, `Inventory`, `SaveSystem`, `RetailRng`, `TurnSystem`) unmodified. Public signatures are stable. Tests: EditMode `TowerFloorManagerTests`, `TowerItemTrapManagerTests`, `TowerRunManagerTests`. Decomp references: `docs/guide/mechanics/dungeon-generation.md`, `items.md`.

### TowerFloorManager

- API: `Generate(floorNumber, seed)`, `AdvanceFloor()`, `Reset()`, `IsWalkable`, `IsBlocked`, `GroundHeight`, `SetHeight`, `FindOpenCell(Vector2Int preferred, params Vector2Int[] blocked)`; properties `CurrentFloor`, `Seed`, `Dungeon`, `StairsDownCell`, `StairsUpCell`, `Heights`, `IsGenerated`, `OpenCells`, `RoomCount`, `MonsterCount`, `ItemCount`, `HasReachableExit`.
- `Generate` is deterministic for (floor, seed); floor below 1 becomes 1 and the int seed is not normalized. `AdvanceFloor` saturates at `int.MaxValue` and does not generate. `Reset` clears seed, both stairs, dungeon, heights and the open-cell index, returning to floor 1.
- `HasReachableExit` is a four-neighbor terrain BFS capped at 64x64; it returns false when ungenerated, stairs are missing or the exit is disconnected, ignores actors and height, repairs nothing and is not called automatically.
- `FindOpenCell` revalidates previously indexed candidates; the legacy `(0,0)` return can mean exhaustion, so consumers must revalidate. Cells opened externally after `Generate` are not indexed. `Dungeon`, `Heights` and the open-cell index are live, not immutable snapshots.
- Controller hooks: `BuildTowerFloor()` calls `Generate(_floor, seed)` then applies walls/stairs; the stairs branch of `CompleteTowerCell()` calls `AdvanceFloor()` then `Generate`.
- Non-retail fallback: ground heights are flat (0). Retail applies room-patch height deltas (`generate.c` room feature rolls); tables are not ported.

### TowerItemTrapManager

- API: constructor `(TowerFloorManager floor, int seed)` or `(floor, RetailRng rng)`; `UseRunRng(RetailRng)`; `SpawnItems(int)` returning `List<(Vector2Int cell, DungeonItemEntry item)>`; `SpawnTraps(int)` returning `List<Vector2Int>`; `TryPickup(cell)`; `TryTriggerTrap(cell)`; `IsTrapTriggered(cell)`; `ResetFloor()`; `PickedCount`, `TriggeredTrapCount`, `Capacity`.
- Spawns walk candidates in stable y/x order, choose without replacement from the supplied RNG and stop when candidates run out. Item slots cap at 64. Only Floor/Corridor cells are candidates; stairs and flags `HasItem`, `HasTrap`, `HasActor`, `Blocked`, `Door` exclude a cell. Consumers must mark actors/reservations in the grid first; there is no GameObject discovery.
- This filtering and RNG order are not retail distribution. Item selection is a 4-way modulo roll; retail uses rarity-weighted selection (`spawn.c` `build_cumulative_item_weights` / `select_weighted_floor_item`) with definition flags and floor overrides, not yet ported.
- Items the manager creates keep an exact cell-to-slot association (reverse-order pickup and `ResetFloor` on the same dungeon preserve identity). Pre-existing Core items are matched by scan inference, not retail identity.
- A manager-created trap stores and restores its original terrain (Floor or Corridor); imported traps without metadata fall back to Floor. No retail trap effect or damage was invented.
- Replacing the `floor.Dungeon` reference (including `Generate` with the same floor/seed) invalidates counters, associations and stored terrain. The RNG is the supplied stream and is never reseeded. `ResetFloor()` zeroes counters but keeps associations and terrain for live objects; it does not regenerate or resurrect consumed items.

### TowerRunManager

- States: `NotInRun, InTower, FloorTransition, Victory, Defeat, Returning`. API: `BeginRun(seed, startFloor, townInventory, health, gold, townLevel, familiarName, potions)`, `AdvanceFloor()`, `CompleteFloorTransition()`, `Defeat()`, `Victory()`, `ReturnToTown(bool survived)` (computes reward, transfers inventory, persists town progress), `FinishReturn()`, `ApplyDamage`, `AddLoot`, `SetHealth`, `SaveRun/LoadRun/ClearRun`; properties `CurrentState`, `Floor`, `Seed`, `Health`, `Gold`, `RunLoot`, `Potions`, `RunInventory`, `TownInventory`, `Rng`, `IsInTower`.
- `BeginRun` only accepts `NotInRun`; repeats never discard inventory, loot or RNG. Finish ReturnToTown plus FinishReturn before starting another run. `AdvanceFloor` only accepts `InTower` with floor below `int.MaxValue`; a repeat during `FloorTransition` does not advance. `CompleteFloorTransition` is idempotent.
- `ApplyDamage`, `AddLoot`, `SetHealth` mutate only in `InTower`; non-positive damage is ignored, lethal damage saturates health at zero, and terminal states reject them. `SetHealth` is a sync setter and does not imply Defeat. `ReturnToTown` is a single deposit with unchanged reward policy.
- Controller hooks: `EnterTower()` calls `BeginRun(...)`; set `Potions` before `ReturnToTown`; stairs call `AdvanceFloor()` then regenerate; death calls `Defeat()` then `ReturnToTown(false)`; R calls `ReturnToTown(true)`; pass `run.Rng` via `UseRunRng`.
- Mid-run persistence is unsupported: `SaveRun`/`ClearRun` are no-ops and `LoadRun` returns false. Only town progress persists (via `SaveSystem`).

Evidence: `Logs/ArchitectTowerGeneration/ARCHITECT_HANDOFF.md`. Manager tests do not replace independent acceptance of controller pickups/markers, WebGL, soak or visual approval.

## Action eligibility and front attacks

### Eligibility predicates

`Assets/AzureDreams/Scripts/TowerActorEligibility.cs` holds engine-independent static predicates (no UnityEngine dependency). Tests: `Assets/Tests/Editor/TowerActorEligibilityTests.cs` (71 cases including the diagonal follow-up).

- `IsTargetEligible(ActorRecord target, byte linkedX, byte linkedY, Func<int,int,int,ushort> linkedTileFlags)` follows `azure-decomp2/src/dungeon/actor/ability_eligibility.c:554-575`: (1) add unsigned-byte Hp and signed-short HpDelta as promoted ints and require a positive total, with no byte/short wrap; (2) for `Flags1C.PlayerSide (0x2000)`, query the caller-supplied linked-entity position `(linkedX-1, linkedY, direction 0)` and reject bit 2, before the later flag mask and without substituting ActorRecord tile fields; (3) reject flag mask `0x290000`; (4) reject an occupied status slot `0x1B`, including zero-valued slots (the original `get_entity_effect_value` returns `0x100` for that match).
- `CanReachPhysicalAttack(...)` ports the physical branch of `choose_usable_ability_or_attack` (same file, 181-228 and 308-316): promoted signed height difference must have magnitude below `0x40`; adjacency is Chebyshev (eight neighbors; same cell and farther cells rejected before any terrain query); use the caller's rounded facing; preserve `(u16)((s16)angle >> 9)`, signed16 source height minus `0x20`, and signed16 interpretation of the side-height result. It is not the whole selector and invents no spell chances, priorities, heights or mapping of original action 8 to the demo enum.
- `CheckDiagonalSideHeight` ports `azure-decomp2/src/dungeon/level/tile.c:423-451` (`map_height_wrapped(u16 x, u16 y, s16 minimum)` returns a signed short, per `include/modules/dungeon_engine_tile_map_abi_views.h`). Cardinals succeed without a query. Diagonals query sides -1 then +1, masked to 0..7 after keeping the original signed-short direction assignment. A zero side-cell value skips that side's height sample. Direction offsets are raw unsigned-short words; world sample coordinates narrow to unsigned16 at the call boundary and the minimum stays signed16. Only a signed sampled height strictly greater than `0x200` blocks (equality and negatives do not); the first blocking side short-circuits.
- Missing map/probe dependencies raise `ArgumentNullException` rather than assuming clear terrain; rejected targets and ranges short-circuit without queries, matching original ordering.
- Integration boundary: the predicates are implemented and tested but not wired into demo attack selection. No linked-map query or terrain-height decoder was fabricated. A real consumer must supply the original linked-position and side-height/occupancy semantics and cover the full action path before claiming original target selection. Pending ActorStatusEffects slot storage is separate and permission-blocked.

### Eight-direction front attacks

Original `azure-decomp2/src/dungeon/player/position/begin_front_tile_attack.c:66-93` indexes eight `dir_step` entries with `((u16)facing >> 9) & 7`, selects the front target before entering the attack sequence, and still appends the attack action when no target is found.

- `TowerGameController.Actions.cs`: facing and explicit front attacks accept the eight nonzero unit offsets; zero, out-of-range and extreme inputs are rejected without turning or advancing the clock.
- `TowerGameController.cs`: Shift plus two directional keys keeps both axes for aiming; F attacks the selected direction. Ordinary movement keeps its cardinal projection.
- Target selection happens pre-turn, so an enemy entering the attacked diagonal during resolution is not hit. Facing costs no turn; an accepted swing (including an empty diagonal swing) costs one shared turn; busy input cannot queue a second attack.
- `TowerActorActionsIntegrationTests.cs` covers diagonal hits, all eight empty swings, malformed inputs, the incoming-target snapshot and real Shift+W+D then F; the malformed fixture uses (2,1) since (1,1) is supported.
- Not implemented: side-height probe, allied-target suppression, species abilities, damage arithmetic, original scheduling, diagonal movement, original terrain/height queries and party-target policy.

## Delivery and acceptance

### Priorities and ownership

1. Koh player prefab with Koh art (jump, lift objects, run, NPC interaction).
2. Pulunpa prefab with original species data, behavior, movement pattern, animations and level-stat progression.
3. Integrate both into a working tower, maximizing implemented original behavior rather than unused helpers.

The original implementation is the behavior specification: match mode restrictions, integer semantics, RNG consumption and action timing; town and tower actions are not interchangeable. Unknown assets and formulas stay unresolved rather than replaced by invented retail claims.

- Architect owns new Koh/Pulunpa components, prefab variants and focused tests, proposes exclusive paths before shared edits, starts with a Pulunpa vertical slice, reuses verified art without overwriting it, and ships each delivery with source functions, integration API, executed tests and artifact paths.
- The lead owns `TowerGameController*.cs`, action/input wiring, shared integration and sole publication of Core.dll, and keeps the manager contracts stable.
- Independent QA stays separate: a message receipt is not acceptance, a written pseudo-tool call is not execution, and an author's isolated green test is not integrated approval. Approval is per frozen snapshot.

### End-to-end gate

- Load the real scene and enter the tower from town; generate a walkable floor with reachable entry/exit and preserved placement metadata.
- Exercise player commands and Pulunpa behavior through the shared action flow, not a substitute simulation.
- Collect items exactly once with identity preserved; trigger traps per their implemented effect and restore recorded terrain.
- Change floors without inheriting destroyed enemy state or leaking procedural resources.
- Die/return with one-time inventory and reward transfer and correct saved town progress.
- Verify controller APIs plus real input and record hashes and logs. Rendering, WebGL and original-rule parity are separate gates.

### Verified baseline

Latest snapshot (isolated clone, Unity 6000.5.6f1, D3D11): 190/190 EditMode (`Logs/PlayableTowerFinalEditMode.xml`) and 182/182 PlayMode (`Logs/PlayableTowerFinalPlayMode.xml`), plus 123/123 core tests. Screenshots: `Logs/TowerPlayable/`.

Intermediate runs (`Logs/TowerRunIntegration/`, with `*-verification.json` hashes) grew from 99 PlayMode/149 EditMode to 113/187 (Pulunpa spawn).

Known test conflict: `CoderGeneratedLifecycleTests.Trap_UsesAuthoredFiveDamage_AndClearsTrapFlag` expects the triggered cell to become `Floor` while the manager restores its recorded `Corridor` (`_trapTerrain`); earlier combined PlayMode runs were therefore not all green, and the later PlayableTower run reports all passing. Confirm which is authoritative.

### Open gaps

Eight-direction facing and attacks are connected while movement stays cardinal; the diagonal side-height provider is unwired; generated floors, flat terrain, authored damage/spawns/trap effects and unsupported mid-run saves must not be described as original-complete; Koh is not implemented.

## Trap rooms and monster dens

### Trap rooms

Reference: `references/Azure-Dreams-trap-rooms.pdf` pages 2-4, checked against `azure-dreams-decomp/src/dungeon/level/generate.c` (`choose_random_region_feature`, `place_room_trap_records`).

- Retail rolls once per room on 0-255. Result 4 makes a trap room only if the shared lock (1 special, 2 items, 4 traps) is free. Do not add a second roll or a fixed per-floor percentage. For n rooms without redraws, P = 1/3 x (1 - (253/256)^n): 6 rooms about 2.28%, 10 rooms about 3.71%. Room redraws raise this slightly (per the PDF). Fixed layouts skip the roll.
- Root cause of the remake bug: `RetailTowerFloor.RoomTraps` never reached `TowerItemTrapManager`. `SpawnTraps` now registers room traps first and keeps their positions/types even beyond the normal-pass limit. Room traps consume the slot budget first (maximum 32). Conflicts with stairs, items and unwalkable tiles are discarded without retry; the destructive Beldo-view bug and wall traps are not reproduced.
- Content per room: `special & 255` equal to 0 yields only ID 7 (Bomb) at conditional chance 1/256. Attempts = `min(area/8 + bonus 0..7, 28) + 1`, with a type roll 1..19 per attempt. IDs 6 and 19 (rarity 3) are discarded and each trap sets `TILE_HAS_OBJECT 0x20` so traps do not stack. ID, name and rarity were verified in `SLUS_006.14` RAM `0x80072CD0` (20 rows of 12 bytes); hash and extraction in `docs/validation/TrapRooms/source.json`. Frequency of ordinary traps outside rooms is unchanged from earlier project behavior.
- Validation: `docs/validation/TrapRooms/Validate.cs` (results in `result.json`) and `TowerItemTrapManagerTests` 20/20; no PlayMode or save writes.

### Bomb trap blast

Source: `effect/trap.c` in the local decompilation, `create_five_part_target_effect` (lines 592-642) and the per-tick `advance_trap_effect_and_process_collisions` (lines 367-399); sound 0x817 at the trigger and 0x601 on a hit. Implemented in `TowerGameController.BlastTrap.cs` (`BlastTrapPattern`, `BlastTrapHits`, `ResolveBlastTrap`), with `ExplodeTrap` in `Traps.cs` and `PresentBlastTrap` in `TrapEffects.cs`; covered by `BlastTrapTests`.

- Pattern: the trap tile is hit at power 12, then four cardinal arms of eight tiles (directions 0, 2, 4 and 6 of `dir_step_x` and `dir_step_y`) are hit at power 6, 33 cells in all. The arms start one tile out and do not stop at walls; cells outside the map are skipped.
- Damage: the call is `apply_attack_power_and_element_effects(target, base_power, power_bonus, elements, hit_angle, source, hit_kind)` with `power_bonus` set to `dungeon_actor_ring_anchor->level`, the player's level, for every victim. Power is `(base + level) * 2`, defense is current defense plus the shield bonus (halved for Frog, minimum 1), and damage is `(power - defense) / 2`, forced to at least 1. Element 9 is Fire (1) plus bit 8, which only skips the item-record trigger and has no effect here because the source is null. A Wind target doubles the power and a Water target loses a quarter of it (`effect/screen/change.c:740-830`).
- Floor contents: each arm tile clears its floor object (a trap in the remake; retail floor objects are traps and monsters waiting to spawn) and its ground item. The sprung trap on the center tile is not cleared.
- Remake deviations: all 33 cells resolve at once, where retail moves each arm one tile per tick, so a victim that would step out of an arm before it arrives is still hit; the center tile also clears its ground item, floor marker and loot, which retail does not; retail's monsters waiting to spawn have no remake equivalent and are not cleared. `SpellOrImpactDamage` (through `Combat.ResolveSpellDamage` in the Core DLL) reproduces the formula above, including the affinity rule, which `BlastTrapTests` checks numerically.

### Monster dens

Sources: `generate.c` (`choose_random_region_feature`, `initialize_random_room_slot`) and `effect/trap.c` (`advance_monster_den_sequence`) in the local decompilation.

- Planning uses `RetailTowerFloor.Dens`, with trigger and counter rolled by the generator rather than an independent `System.Random` roll. Result 1/256 per room while the shared lock 1/2/4 is free, so at most one special/items/traps room per floor. Floor 31 disables the den through the native flag. Fixed layouts get no invented dens.
- Attempts = `min(floor(area/4) + bonus 0..7, 28) + 1`, maximum 29; the generator's stored counter is inclusive. Each monster rolls a room position up to 16 times and loses the attempt if all are invalid (no guaranteed free-cell list). Actor occupancy and sacred terrain block spawns; items and traps no longer do. Species and levels still use the floor encounter table. PS1 memory and sprite-node limits are not emulated, so console allocation failures do not occur.
- Evidence: `docs/validation/MonsterDenOriginal` (isolated Editor objects, no Play or saves).

## Pulunpa spawn port

First real C# slice of the Pulunpa spawn factory (`create_actor_grid_object`, `spawn_pulunpa.c` lines 56-129). Only identity, ally/enemy flags, the original sleep RNG roll and normal/variant state selection are ported. Attribute formulas, animation tables, node allocation, movement and sprites are deliberately not invented. 

- File `Assets/AzureDreams/Scripts/Actors/PulunpaSpawn.cs`, type `AzureDreamsReimagined.PulunpaSpawn : MonoBehaviour`, holding a fresh `AzureDreams.Core.ActorRecord` in `Record` (also `LastResult`). Signature: `SpawnResult Initialize(int flags, int kindId, int variant, int spawnValue, AzureDreams.Core.RetailRng rng, byte variantCode)`. RNG is `RetailRng`; no parallel Random class.
- `Species` (`+0x13`) = `MonsterSpecies.PULUNPA` (0x15); `kind = flags & 3`.
- Kind 1: `Flags14 |= ClassEnabled (0x2000) | PartyMember (0x4000)`; `Flags1C |= PlayerSide (0x2000) | PartyMember (0x4000)`; normal callback, FrameSet1.
- Kind 2/3: `Flags14 |= ClassEnabled`; `Flags1C |= PlayerSide`; normal callback, FrameSet1.
- Kind 0 with `(flags & -4) == 0`: if not sleep resistant, consume one RNG value; if odd, consume a second and `SetStatus(3, StatusId.SLEEP, (random & 0x3F) | 0x20)`. Then `variantCode < 10` selects normal callback/FrameSet1 (overriding DirectionFrames when sleep applied); otherwise `ByteA7 = 1`, variant callback, FrameSet2.
- Kind 0 with extra flag bits: normal callback, FrameSet1, no RNG.
- Final raw bytes: `0x9A = 0xFF`, `0x9C = 0xFF` (-1), `0xA8 = 0`; `0xA7 = 1` only in the variant branch.
- Integration: call `Initialize` once per spawn, outside any turn tick, then feed `Record` into the existing actor pipeline. It does not advance turns, register nodes, move actors or touch clocks, and is not yet wired into `TowerGameController`.
- Tests: `Assets/Tests/Editor/PulunpaSpawnTests.cs` 7/7, `Assets/Tests/PulunpaSpawnRuntimeTests.cs` 1/1.
- Sleep resistance is `Flags14 & PulunpaSpawn.ResistSleepMask` (`0x200`), matching `ACTOR_RESIST_SLEEP` in the decomp's `include/shared/actor_property_flags.h` as read by `spawn_pulunpa_in_slot_g` in `src/dungeon/monster/pulunpa/spawn_pulunpa.c`. An earlier revision of the port tested `0x4000`, which is `ACTOR_PARTY_MEMBER` (the bit kind 1 sets); that was wrong. Checked against decomp commit `84b169752`.
- Limitations: a fresh record starts with `Flags14 = 0`, so the sleep-resistance branch is represented but unreachable in practice; `unk_8C` callback pointers and frame tables are choices, not engine addresses; the unpublished status-slot algorithm is not replaced; visual binding is unresolved and no proxy prefab exists.

## Level-up value popup

`TowerGameController.LevelUpPopup.cs` shows a flashing `LEVEL UP!!` popup over a unit when it gains a
level. Retail `raise_entity_level` (`../azure-dreams-decomp/src/dungeon/player/object/can_entity_gain_level.c:387`)
calls `create_actor_value_popup(0x8003, actor, -2, 1)` (0x8002 when `actor->flags14 & 0x2000`). In
`create_actor_value_popup` the `0x8000` flag flashes, a negative value selects
`value_popup_label_texts[~value]` (so `-2` is label index 1) and an index above 0 sets `start_delay`
0x18; callback mode 1 attaches the popup to the actor via `update_attached_fading_effect`.

- Inference: the label text is not in the decomp and the `value_popup_label_texts` table (0x800DF24C)
  is not in `SLUS_006.14`; "LEVEL UP!!" at index 1 is upstream's reading of retail data and stays an
  inference. Only the index mapping is confirmed.
- Remake choices: world scale (1.35x), tint (pale gold `1, .92, .3`), and the flash blink cadence
  (0.1s on/off, since only the flash flag is in the decomp).
- The popup reuses the damage-number presenter (`ShowCombatPopup`, `TowerGameController.DamageNumbers.cs`)
  with a start delay (`0x18` frames at 60fps = 0.4s) and flashing. Simplification: it is drawn at the
  unit's head at trigger time, not re-attached to a unit that moves over the popup's ~2s lifetime.
- Scope: a level **loss** shows no popup (retail `lower_entity_level` uses value `-3`, out of scope).
  The hook is `SetActorLevel` (`level > oldLevel && _area == Area.Tower`), so it fires for Koh, the
  active familiar, reserve familiars and tower monsters on a real level gain, not on level set at
  spawn.

## Tower HD art

Redesigned-only unless noted; Classic always keeps the original extracted pixels and geometry. All assets live under `Assets/AzureDreams/Resources/Reimagined/Tower/Retail/`.

### Backdrop (retail correction)

Evidence: `azure-dreams-decomp/src/dungeon/actor/state/advance_object_phase_counters.c`, `create_circular_segment_object.c` (renamed from `create_default_state_object`), `src/dungeon/actor/depth_strip_projection_g00337.c`. The DUNGEON.BIN instruction at `0x800AFCA4` is `lbu ...,6(...)`, so the angle uses the low byte of the phase counter. Eight texture records at `0x800DEF90` give alternating 32x64 half-quads in a 128x128 page.

- Angular counter: +2 per 30 Hz tick (5.2734375 deg/s; 4096 units/turn); Beldo +4 (10.546875 deg/s). Low-byte wrap is seamless.
- Vertical phase is static normally; second-tower mode advances it by `0x40` modulo `0x1C00` without spinning.
- Native radius 6*4096 PSX units at 64 units/tile; 32 segments, 14 strips of `0xE00`, native UVs and depth shading; height `+0x4000` applies after signed strip conversion so the last strips do not overflow above the floor.
- The backdrop stays at its world origin for parallax. Its shader keeps projected XY but puts depth at the far plane, matching the retail ordering table without shrinking to the map camera's clip distance. The opaque black floor cap was removed; native strips and a black clear color fill the view. Tutorial/legacy geometry uses the same per-floor extracted backdrop. Normal rotation no longer rebuilds the mesh; only second-tower vertical scrolling updates vertices.
- This replaces an earlier conversion of the 32-pixel water-copy loop into a whole backdrop turn.

### Braziers

The eight first-floor braziers use original geometry resource `0x2B`, tile 111 (`0x6F`); the upper bowl is at native Z=-80; the retail pedestal stays in both styles; flames follow tile height and rebuild/remove with the retail floor surfaces.

- `setup_run_and_load_track` selects track special 2 for layouts 3/6/7/8, loading item module 0 (callback list `0x800F8A58`; descriptor `0x800DF3EC`, LBA `0x3FB3` at `0x800F6000`, DUNGEON.BIN offset `0x7CE800`). Its callbacks call `create_positioned_view_marker` (`0x800F6090`) at centers X=1824/2208, Y=2144/2464/2784/3104 (1/64 units), which despite its name selects `ribbon_sprite_entries` (`0x800DEAE0`): eight frames from `0x800DE258`, 16x32 px, TPAGE `0x1B`, CLUT `0x7DCD`, UV 64/80/96/112 by 64/96, two 30 Hz ticks each (15 fps), looping. `tools/extract_brazier_flame.py` extracts the pixels from reconstructed VRAM uploads with the verified LZ decoder; Classic uses them with no particles, added light or synthesis.
- Redesigned uses procedural additive flame particles (limit 40), sparse embers (12) and a cached flickering amber light per brazier, with no per-frame lookups; the shader has URP and Built-in passes.

### Foliage and soil

- Redesigned replaces the five stacked foliage cards of resource `0x2B` tile 115 with curved, folded leaves and slender stems (olive palette, veins) merged into one floor-owned mesh with one material; no per-frame script or allocation. It applies only to `tiles_t2`; Classic keeps the original atlas and geometry.
- The skipped faces are TPAGE `0x99` / CLUT `0x70C0`. The base face (CLUT `0x7140`) keeps its geometry and collider but gets procedural dark soil, roots and edge shading. Tile kinds, heights, flags and placements are unchanged; missing shaders fall back to retail art.
- First-floor layouts 3/6/7/8 contain 4/33/111/27 plants of 588 vertices and 648 triangles each. The opaque double-sided shader supports URP and Built-in with no alpha-card overdraw.

### Floors and walls (first pass, 2026-12-01)

Repaint of all 24 procedural themes and the two fixed sets: `tiles_v00..23.png`, `tiles_t1.png`, `tiles_t2.png`. The built-in imagegen tool turned the extracted textures into painted stone, metal and ornament; these are interpretations of the extracted layouts, not newly extracted artwork. Sources and manifest: `ArtExperiments/TowerSurfacesHD/`.

- `tools/install_tower_surfaces_hd.py` crops, resamples and packs overlays. Page `0x98` local rectangle (0,128)-(128,256) and page `0x99` rectangle (32,0)-(96,128) (PNG top-left origin) are replaced across the palette cells; native alpha and all other pixels are kept.
- Atlases double to 2048x2048 (procedural) and 2048x1024 (fixed), keeping UVs, combo-table bytes and geometry. `AssetMode.Load` picks the HD atlas in Redesigned. `TowerGameController.TowerSurfacesHD.cs` refreshes cached textures via `OnAssetModeChanged`.
- Import: sRGB/RGBA, uncompressed, no mipmaps, Bilinear/Clamp; native 1024-wide textures keep Point sampling. Runtime cost is 16 MiB per procedural atlas (was 4) and 8 MiB per fixed set.
- Fidelity fix: the earlier RGB ratio transfer from one reference CLUT carried wrong colors to other palettes (v00 olive floor as blue marble, v08 purple floor as rusted rings, v22 grass as leaf litter). `colour_variant` (shared with the elements installer) now works per native 32x32 tile: shapes and colors come from the native tile of that CLUT, painted luminance detail is added only where its local structure correlates strongly with native (ramp 0.75-0.98), and elsewhere the sharpened native upscale stays. On 1512 tile samples from geometry 29/2A/2B, median top-face color distance went 18 to 1.0 and samples with luminance correlation below 0.5 went 141 to 0. Comparisons: `docs/validation/TowerTiles/compare_floors_*.png`.
- Validation: the installer asserts exact alpha and unchanged non-surface pixels for 26 atlases; `docs/validation/TowerSurfacesHD/` `Validate.cs`, `Materials.cs`, `Render.cs` cover imports, 52 style loads, combo tables, 208 material bindings and eight corner previews. Long-distance appearance and full traversal are not covered.

### Elements layer (2026-12-01)

Layers water, atlas details and obstacle art on the surface pass. Sources, prompts, backups and manifests: `ArtExperiments/TowerElementsHD/`. Artistic restorations, not extractions.

- Water: 26 `Resources/Reimagined/Tower/Retail/water_*.png` overlays at 256x256 (native 32x32). Only the 15 wide-caustic themes (t2, v00, v03, v06, v08-v12, v14-v19) use the generated sample; the other 11 (t1 clouds; v01/v04/v13/v23 dense ripples; v02/v05/v07/v20-v22 slanted waves) are seamless sharpened upscales of their own native frame because the generated drawing did not match. Boundary blending makes opposite edges identical. Native two-pixel/30 Hz scrolling, opacity, UVs and the water shader are unchanged; the fixed Beldo set keeps its non-scrolling behavior. `RetailWaterMaterial` uses Bilinear for HD and Point for native; `RefreshRetailSurfaceStyle` refreshes water as well as atlases, preserving Repeat, material identity and scroll offsets.
- Atlas details: page `0x99` local U0-95/V0-127 is restored across all palette entries in the 26 HD atlases (blocks, ramps, corridors, doorways, decorations, brazier bowl); page `0x98` U0-127/V0-127 for first-floor `tiles_t2` architecture. Everything outside the patches, alpha, geometry, UVs, combo tables and Classic PNGs is preserved.
- Obstacles: Volcano rock and Glacier ice wall are an original sphere and blue cube. `TowerObstacleArtView` gives Redesigned a faceted boulder and beveled ice slab with painted 512 px materials and restores the exact original mesh/material/tint in Classic; assets are reused across mode changes and destroyed with the object. No Update, collider or rule change. The ice mesh cancels the Koh-only +0.55 offset from `CellPosition` so it sits on the ground. `TowerObstacleSurface.shader` supports tower light pools and an ice sheen and is in shader warm-up.
- Native evidence: `tools/extract_tower_retail.py:water()` extracts VRAM U96-127/V64-95; `geometry_29` kinds 5-106 use the restored page `0x99` region; `geometry_2b` kind 111 samples page `0x99`/CLUT `0x7140` U32-95/V64-127 and `0x70C0` U64-95/V128-159; kind 81 is the first-floor arch. Kind 115 keeps procedural foliage. Trap icons, flames, particle banks, backdrop effects and monster sheets are untouched.
- Reproduce: run `tools/install_tower_surfaces_hd.py` first if rebuilding walls/floors, then `tools/install_tower_elements_hd.py`. The second preserves current non-patch HD pixels (first-run backups kept separately) and performs only crop/resample, native palette transfer, alpha registration and boundary blending. Never use the surface installer alone to rebuild the layered result.
- Validation (no Play, no saves): `docs/validation/TowerElementsHD/` `Water.cs`, `Geometry.cs`, `Obstacles.cs`, `Spawn.cs`, `Render.cs` plus offline hash and alpha checks for 26 atlases.
- Not run: full gameplay traversal and a WebGL build. Collision, generation probabilities, native timing and Classic resources were not replaced.
