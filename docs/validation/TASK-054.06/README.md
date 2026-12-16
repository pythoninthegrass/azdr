# TASK-054.06 — Manoeva copy rule

## Retail reference

In decomp `84b169752`, [`select_creature_action_and_target.c:1111–1180`](https://github.com/thingstuffs/azure-dreams-decomp/blob/84b169752/src/dungeon/actor/select_creature_action_and_target.c#L1111-L1180) returns through the engage-target branch whenever `choose_best_eligible_entry` finds a target. The fallback uses the current facing to pick one tile. It tries an eligible monster first in mode 0 (species 1–45, excluding Manoeva), then the ground item on the same tile; mode 1 checks only the item and mode 2 skips both. Neither sight of Koh nor a chance roll gates that lookup.

[`spawn_floor_monster_from_table.c:92`](https://github.com/thingstuffs/azure-dreams-decomp/blob/84b169752/src/dungeon/item/spawn_floor_monster_from_table.c#L92) takes the second byte of the selected table entry and passes it through `entity_spawn_variant_code` before spawning. [`spawn_manoeva.c:70–80`](https://github.com/thingstuffs/azure-dreams-decomp/blob/84b169752/src/dungeon/monster/manoeva/spawn_manoeva.c#L70-L80) maps that byte to mode 2 below 10, mode 1 at 10–19, and mode 0 at 20 or higher. Current level can change independently of the mode.

The fallback excludes `flags14 & 0x20000000`. [`spawn_manoeva_from_record.c`](https://github.com/thingstuffs/azure-dreams-decomp/blob/84b169752/src/dungeon/monster/manoeva/spawn_manoeva_from_record.c#L49-L91) sets that bit on the actors it creates for both forms. The fork uses `ActorRecord.Flags14` for the raw check and its existing `_manoevaDisguised` state for an active disguise. These observations do not establish a general meaning for the bit. The familiar's floor gate, 1-in-16 roll, and scan remain fork behavior; the retail evidence does not verify that allied rule.

## Spawn state in the fork

Both floor builders use the enemy factory's resolved spawn level: a level override, the second-tower level, or the matching floor-table level, with level 1 as the fallback. `CreatureState` retains that value through turns, level changes, and lift/drop. Checkpoint loads rebuild the floor and spawn wild actors again; they do not restore individual wild actors from saved records. The fork's split spawns a clone with the parent's current stats level and carries over its original copy threshold.

## EditMode

| Command | Passed | Failed | Inconclusive |
| --- | ---: | ---: | ---: |
| `task test TAG=t05406-red -- --filter ManoevaCopyTests` | 1 | 14 | 0 |
| `task test TAG=t05406-green -- --filter ManoevaCopyTests` | 15 | 0 | 0 |
| `task test TAG=t05406-full` | 725 | 0 | 2 |

Counts are from `Logs/editmode-t05406-{red,green,full}.xml`. The red failures are behavior assertions. The green fixture drives real enemy turn planning from hostile spawns. Cases cover the threshold edges, monster priority and item fallback, valid species boundaries, a sideways target and an item on Manoeva's own tile, an engage target, lack of sight, the `Flags14` exclusion, and level changes across both thresholds. The full run's two inconclusive cases are the expected `AssetImportValidationTests` audio-import cases.

`task recompile` reported zero errors and zero warnings (`Logs/recompile-t05406.log`).

The Web-Dev flag fixture's targeted TDD run (`--filter SetManoevaFlags14Bit`) went from three expected missing-command failures to five passes, with zero failures (`Logs/editmode-t05406-flags-{red,green}.xml`). The green run also verifies the live controller changes only the raw bit without taking a turn and refuses empty cells and other species.

`task test TAG=t05406-flags-full`: 732 total, 730 passed, zero failed, and the same two expected audio-import inconclusives (`Logs/editmode-t05406-flags-full.xml`). `task recompile` reported zero errors and zero warnings (`Logs/recompile-t05406-flags.log`).

## Web-Dev validation

`task build:dev TAG=t05406` succeeded with zero C# warnings. The distinct WebGL toolchain warnings matched `t05405`. The harness opened `Build/WebGL-dev-t05406` in its isolated headless Chrome profile at `http://127.0.0.1:56091/`. The only console error was the existing demo-floor `SphereCollider` message ([TASK-053](../TASK-053/README.md)), reported three times. The session was closed after capture.

The live layout uses floor 2 from `enter_tower {"generated":false}` with `seed {"seed":173}` before the floor jump. The floor starts without random enemies. Put Kewne in the bag via Inventory → Items → Familiars → Deselect. The test cells are Manoeva at `[31,54]`, the facing tile `[31,55]`, an off-heading tile `[32,55]`, and Koh's protected tile `[32,54]`. Use a Holy Scroll on the protected tile. With Koh on `[31,55]`, an empty swing lets Manoeva attack toward him without striking Manoeva. Teleporting Koh to the protected tile removes the engage target and leaves both cells on screen. For an item case, discard a Gold Sword at `[31,55]` before spawning Manoeva.

Each case starts on a fresh floor layout. `spawn` returned the requested levels and cells. The evaluation turn used `attack {"dir":"down"}` into an empty tile and returned `consumed: true`. The existing disguise presentation is a HUD message, so the result is read there.

| Case | Observation |
| --- | --- |
| Spawn level 10, sword ahead | [Manoeva disguises as the item](level10-item.png). |
| Spawn level 9, sword ahead | The [Malicious Bell raises Manoeva to 10](level9-bell.png) while Koh remains on the facing tile. Once Koh moves to the protected tile, [no disguise is shown](level9-spawn-no-copy.png), unlike the level-10 spawn control. |
| Spawn level 20, Pulunpa ahead and a wild Kewne off-heading | [Manoeva copies Pulunpa](level20-monster.png). |
| Spawn level 20, wild Kewne off-heading and facing tile empty | [No disguise is shown](off-heading.png). |
| Spawn level 20, sword ahead and a wild Kewne off-heading | [Manoeva disguises as the item](level20-item-fallback.png). |
| Spawn level 19, raised to 20 | The [Malicious Bell raises Manoeva](level19-bell.png). With Pulunpa on the facing tile, [no monster copy is shown](level19-spawn-no-monster-copy.png), unlike the level-20 spawn control. |
| Engage target present, Pulunpa ahead | In the control without the Holy Scroll, Manoeva [hits Koh for 30 damage](engage-target.png) instead of copying Pulunpa. |
| Koh far from Manoeva | With Koh at the far staircase `[55,9]`, the HUD still reports [Manoeva copies Pulunpa](out-of-sight.png). |

### Monster and item on the same facing tile — verified

The initial run could not stage this with `spawn`, which avoids tiles with ground items. Normal enemy movement put Pulunpa on the sword tile. The setup worked in a fresh isolated headless session with `Build/WebGL-dev-t05406` (port 61983) and was repeated for the captures below with `task build:dev TAG=t05406-priority` (port 62525). The fresh build succeeded with no C# warnings.

1. Rebuild floor 2 with seed 173, bag Kewne, and use a Holy Scroll on `[32,54]`. Teleport to `[31,55]` and [discard a Gold Sword under Koh](priority-sword-drop.png).
2. Teleport Koh to `[31,54]`, spawn level-1 Pulunpa at `[32,56]`, and use `attack {"dir":"down"}`. The empty swing at `[31,53]` returned `consumed: true`. Pulunpa walked to `[31,55]` to approach Koh. A teleport to `[31,55]` now returned `teleport: cell (31, 55) is not walkable`; it had succeeded on the same tile before Pulunpa moved there.
3. Teleport Koh back to the sacred tile `[32,54]` and spawn level-20 Manoeva at `[31,54]`. The [pre-turn capture](priority-level20-before.png) shows Pulunpa and the sword together on `[31,55]`. Send `seed {"seed":8}` immediately before Manoeva's first turn to select its initial heading toward `[31,55]`.
4. Use `attack {"dir":"down"}` from the sacred tile. The swing at `[32,53]` returned `creaturePresent: false` and `consumed: true`. The HUD reported [“Manoeva copies Pulunpa!”](priority-level20-result.png) while the sword was still visible on Pulunpa's tile.

After rebuilding floor 2, the same setup with a level-19 spawn produced [“Manoeva disguises as the item!”](priority-level19-control.png), confirming the sword was a valid copy target even with Pulunpa on it.

Both sessions were closed after capture. Each console reported the known demo-floor `SphereCollider` error and one resource 404.

### Raw `Flags14` exclusion — verified

EditMode verifies that a hostile Manoeva with `ActorRecord.Flags14 & 0x20000000` skips copying. The fork's disguise path records state in `_manoevaDisguised` without setting the bit. The item-effect path that writes this mask is restricted to party familiars, and brainwash does not move one into the wild creature list that runs hostile copy logic.

In Web-Dev, `set_manoeva_flags14_bit {"cell":[31,54]}` finds the living hostile Manoeva at that exact cell, sets only `0x20000000`, and returns `cell`, `flags14Before`, and `flags14After`. It does not advance a turn. The command refuses a cell without a living hostile Manoeva. Run the control on a fresh floor with the same positions and seed, omitting the command.

`task build:dev TAG=t05406-flags` succeeded with zero C# warnings. The export ran in the isolated headless harness on loopback port 62926. For both runs, rebuild floor 2 with seed 173, keep Kewne in the bag, and use a Holy Scroll under Koh at `[32,54]`. Spawn level-1 Pulunpa at `[31,55]` and level-20 Manoeva at `[31,54]`. Send `seed {"seed":8}` immediately before the evaluation turn, then `attack {"dir":"down"}`. Both swings targeted the empty `[32,53]` and returned `creaturePresent: false`, `targetFound: false`, and `consumed: true`.

| Run | Observation |
| --- | --- |
| Bit clear | The HUD said [“Manoeva copies Pulunpa!”](flags14-clear-control.png). |
| Bit set | The command returned `{"cell":[31,54],"flags14Before":16384,"flags14After":536887296}` (`0x00004000` → `0x20004000`). On the same turn setup, [Manoeva stayed in its original pose with no copy message](flags14-set-no-copy.png). |

The fixture also refused Pulunpa's cell `[31,55]`. The browser console reported the known demo-floor `SphereCollider` error and one resource 404. `close_build` returned `{"closed":true}` after capture.
