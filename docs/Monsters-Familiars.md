# Monsters and familiars

Reference for monster species traits and actions, familiar magic, equipment, formation and Viper egg behavior, tower egg and battle rules, and the monster sprite pipeline (ROM extraction, HD recolor variants, coverage).

## Traits and abilities audit

References (archived, not project instructions): [Clay Halo guide](references/ClayHaloAzureDreamsTraitsAbilitiesGuide.txt) and the Jjukil Fusion FAQ and AD Maths (see Reference-Sources.md). Native catalog: `Assets/AzureDreams/Resources/Town/Retail/unit_progression.json`. This audit does not certify full parity. Decomp paths are under `azure-dreams-decomp/src/dungeon`.

### Owner rules and code corrections

- Active red and blue collar familiars share status immunities with Koh (overrides guide section 3.2); bag, dead and frog familiars confer none. Rust-proof also protects Koh's equipment.
- Any herb fully restores Nyuel's MP (not the additive 50). Other species get the catalog amount, capped at maximum (Battnel/Picket 50, ordinary monsters 3); Koh gains none. `Experience.UnitGrowth` deserializes `likesVegetation`.
- `SpeciesActions.TryGarudaAbduct` respects Abduct-proof (0x20000, Kid/Dragon); enemy Garuda targets familiars, not Koh. `ItemEffects.RustEquippedGear` checks Rust-proof (0x10000), including Troll's inherited bit and the shared Koh protection.
- `Fusion.ComputeFusionResult` keeps the survivor's innate traits, accepts only the donor's innate transferable traits and discards old inherited ones. Abduct-proof, Bark-proof, Stealing-proof and fusion-form markers are species-only. A donor Kewne can pass Unbrainwashable but not Survives Fusion.
- Guide section 3.2 mappings match the catalog; immunities route through `Status`.

### Event traits

In `TowerGameController.MonsterTraits.cs`. "Party" means an active red or blue collar familiar covers Koh and the other familiar.

- MP Conservation, Cyclone (0x100): every MP spend is halved (round up) once in `SpendMonsterMp` (`spend_actor_mp.c`).
- Steal-proof, Griffon/Grineut (0x80000): Picket theft from Koh fails (`is_linked_entity_flagged_80000.c`).
- Roar-proof, Flame/Ifrit (0x40000): Zu's bark is ignored (party), with the retail message "was not affected by the barking" (D_800E18F5).
- Viper strike: a melee hit lowers target ATK by 1 (min 1) when rand % target luck < 16, sound 0x615 (`roll_actor_stack_split.c`).
- Lowering Attack, Viper (0x4000): blocks that ATK loss, party-shared (`check_entity_flag_4000.c`). It is only the immunity: for a party actor (flags14 0x4000) it passes if either linked party actor has it, else the actor's own bit; fusion does not inherit the attack effect. The menu hint "Decreases HP with poison" does not match the code; code wins. Herb 11 (ATK-lowering) does not consult 0x4000 (native path unchecked).
- Noise's Spell-proof (0x40000000) maps to `ACTOR_RESIST_MAGIC_BIND` (flags14 0x80) in `engine/entity/apply_entity_effects.c` (lines 143-148): magic bind only, not every enemy spell.
- Nyuel/Battnel eggs: `feed_actor_restore_mp` gives 0, +3, +50 or +100 MP, selected by a two-bit field of `entity_action_selectors[species]` (VA 0x800DDE84, DUNGEON.BIN 0xF8724): eggs bits 2-3, herbs and status items bits 6-7, general items bits 0-1. Species 13 and 14 hold 0x0384: eggs +3, herbs +50. The catalog (`likesEggs` 3, `likesVegetation` 50) is native; the guide's 50 is the herb value. All 57 rows of `unit_progression.json` match.
- The guide's fusion example calls Griffon Sleep-proof, contradicting its own list (Steal-proof); use Dreamin.

### Species actions and native manual commands

Wild odds are per turn. Code: `TowerGameController.SpeciesAbilities.cs`, `SpeciesActions.cs`; native: `actor/select_creature_action_and_target.c`, `monster/<species>/`. Wild actions target the chosen or an adjacent unit (not the facing tile) and are skipped while confused. Command source: `cached_linked_actor_action_text` (`dungeon/menu/cache_linked_actor_menu.c`; 27 rows, stride 12, VA 0x8002494C; second cache stream 0x4A7014). Menu action 9 selects variant 0 and 10 variant 1, matching `action_flags` 0x8009 and 0x800A. MP is the native cost (plain attack 1).

- Saber (9), Snowman (10): wild break of an adjacent fire/ice/storm wall or rock, no roll. Command: Break obstacles (4). Remake adds a 1.5x strike fallback.
- Noise (23): wild 1/16 magic bind on an adjacent familiar with spells (rand % luck < level*4); target has party flag 0x4000, not Koh. Command: Play the flute (4). Remake: Seal Magic.
- U-Boat (24): wild dive 1/8 when 2+ tiles from Koh, not submerged. Commands: v0 Scout (draws the map), v1 Float and sink (16). Scout missing.
- Baloon (25): wild 1/16 flies away when hurt, next to Koh (action 0x800A). Command: Fly (16).
- Dreamin (26): wild 1/2 hypnosis on an adjacent awake target; sleep if rand % luck < 8. Command: Hypnotism (12). Remake uses a line up to 16 tiles (untraced).
- Blume (27): wild 1/4 brainwash of a linked party actor within 1 tile, height diff < 0x21 (rand % luck + level/4 >= 48). Command: Brainwash (16); manual missing.
- Volcano (28): wild 1/32 rock when Koh is aware and exactly 2 tiles away. Command: Create a rock (4). Remake: wild rock 1/6 by design; no familiar case in `TryFamiliarSpeciesAbility` (check in play).
- Cyclone (29): wild 1/8 anorexia on an adjacent familiar (rand % luck < 16). Command: Cure anorexia (4).
- Manoeva (30): no wild action. Commands: v0 Transform, v1 Disguise as ally (duplicates an adjacent familiar); cost unresolved. Remake has only Revert Form.
- Barong (31): no wild action. Command: Change item (16); missing.
- Picket (32): wild 1/2 steal (action 9) while empty-handed facing Koh. Commands: v0 Steal something, v1 Throw up (2); both missing (TASK-002).
- Weadog (34): wild 1/32 throws meat toward Koh when a party actor has MP < 64. Command: Throw feed (32).
- Viper (36): wild walks to the nearest floor egg in its room while empty-handed (`find_nearest_floor_item_in_room(..., 0x12)`). Command: Bite (1); missing.
- Naplass (37): wild 1/32 narcolepsy (action 9). Command: Sleep (cost unresolved); remake has it involuntary only.
- Zu (38): wild 1/2 bark; familiar AI turns passive, else paralysis if rand % luck < 16. Command: Bark loudly (8).
- Mandara (39): wild 1/16 spin; confusion if rand % luck < 40. Command: Spin (8).
- Garuda (41): wild 1/16 abduct of a linked party actor within 1 tile, not abduct-proof. Command: Abduct (cost unresolved, 1 likely); remake is hostile-only.
- Glacier (42): wild 1/4 ice boulder on a clear line, 2-8 tiles. Command: Create an ice (8).
- Stealth (35), Killer (40), Tyrant (43), Golem (44): see the special actions below. Commands: Disappear (8), Get serious (16), Go wild (8), A charged punch (8).

#### Where the familiar manual commands live in the remake

All in the `TowerGameController` partial class under `Assets/AzureDreams/Scripts/`. Read these before searching the decomp; the C is only needed for a rule the table above does not give.

- `TowerGameController.SpeciesActions.cs`: `HasSpeciesCommand` (which species show a command), `SpeciesCommandLabel` (menu text) and the wild species AI.
- `TowerGameController.SpeciesAbilities.cs`: `TryFamiliarSpeciesAbility` (per-species dispatch for the player's command), `IsDirectionalSpecies`, `QueueSpeciesAbility(caster, view, direction, mp, sound, casting, effect)` (spends `mp * 256` raw units, plays the gesture, queues the effect), `QueueBrainwash` (Blume, already 16 MP) and `InflictByLuck` (the `rand % luck < limit` status pattern used by Zu and Mandara).
- `TowerGameController.InventoryMenu.cs`: `ManualOrder` (one `Species` entry per familiar; two native commands for one species need a design decision).
- `TowerGameController.EnemyTheft.cs`: wild Picket theft; `_enemyStolenItems` maps a thief to the item it carries, which is the "carrying a stolen item" test for Throw up.
- `TowerGameController.MonsterTraits.cs`: `QueueViperAttackDown` and `ResolveViperAttackDowns`, the ATK-lowering Viper hit with the 0x4000 guard.
- Pattern to copy: the Viper Bite commit `7118659e3` (`git show 7118659e3`) touches only the three dispatch methods above plus `Assets/Tests/Editor/ViperBiteTests.cs`.

Battnel and Nyuel self-heal at low HP (DeHeal). No manual command: Hikewne, Kewne, Dragon, Kid, Ifrit, Flame, Grineut, Griffon, Ashra, Arachne, Battnel, Nyuel, Death, Clown, Univern, Unicorn, Metal, Block, Pulunpa, Troll, Kraken, Maximum (Pulunpa's wild action 9 fires only next to Koh while `unk_A4.bytes[3] != 0` and `unk_A8 == 0`).

Meat (item kind 12, id 6): an actor with MP < 64 walks to meat in its room and eats it, gaining nothing (retail); hand-feeding restores 10 MP. Anorexia refuses all food. Confused attacks hit any adjacent unit. Adaptations: Zu's AI byte +1 maps to Aggressive > Direct > Support > Follow > Wait; the ice boulder ignores the native element-affinity mask; spell cues are reused as visuals; most messages are not retail (retail: D_800E18F5, D_800E195C). No native Weadog MP theft exists; the requested 1/4 MP drain on hit is kept.

### Golem, Tyrant, Killer, Stealth

In `TowerGameController.MonsterSpecials.cs`. MP in raw units (256 = 1 MP). `roll_actor_flag_once(actor, N)` rolls 1/N per turn and sets action-state bit 0x100; wild AI then sets `action_flags = 0x8009` (9 = species special, 8 = plain attack) and returns 5; a manual command issues the same code.

- Golem: 1/4; aware; target 2-8 tiles on a line; height diff <= 0x20; clear path. Charged ranged punch, sound 0x808 (`monster/golem/advance_multi_stage_actor_effect.c`). 8 MP (2 for the arc variant).
- Tyrant: 1/32 per player turn; aware; not berserk (0x8000). The roll starts a hop that spends the turn at no MP and then sets berserk for `(rand & 7) + 8` of its turns (status slot 0x1A). Berserk strike: 10-tick animation (4 plain), sound 0x809. 8 MP; plain 1. Ends at timer expiry, at MP 0 and on level change.
- Killer: 1/64 toggles 0x8000 ("is psyched up."). While psyched: action 0x17 lift attack with Luck forced to 0xFF then restored; the crit flag is cleared when not psyched. 16 MP; plain 1.
- Stealth: 1/4; aware; not invisible (+0xA6 == 0); floor flag 4 clear. Fades to invisible (+0xA6 = 1); 1/4 spawn invisible. 8 MP; plain 1. The monster-reveal flag (floor flag 4) makes it visible and blocks a new vanish.

Native damage (`prepare_directional_attack`, `resolve_attack_damage_and_effects` in `effect/screen/change.c`): `attack_power` = two random bits + (`current_attack` + `get_clamped_adjusted_value`) * 2; `hp_delta = (defense_power - attack_power) / 2`, plus half again if the critical flag (flags1C 0x01000000) is set, so a critical is x1.5. No species multiplier exists. Menu strings: `cached_linked_actor_strings` (0x800160B0).

Native rules in force (TASK-006 findings, ported in TASK-029):

- Tyrant: no damage multiplier (the old x1.3 is gone). The familiar Berserk command enters the same timed state (no aim, no MP), and a berserk familiar strikes whoever stands in front, Koh included. Berserk is a timed state: entering costs the turn and no MP, then `(rand & 7) + 8` turns. A berserk strike skips `check_entity_interaction_compatibility`, so it hits any occupant of the one tile in front, allies included, with accuracy 0x7C and bonus 0 like a plain strike. 8 MP per berserk strike. The 10-tick animation is not ported.
- Killer: no damage multiplier (the old x1.5 is gone). The psyched-up lift attack sets Luck to 0xFF for the strike and restores it afterwards, with accuracy 0x7E versus 0x7C plain, both bonus 8. A critical rolls when `(Luck >> 6) >= (rand & 0x7F)`, or `(Luck >> 1)` with ACTOR_ANGRY, which is 4/128 at Luck 0xFF and certain when angry. A Killer that is not psyched up never crits. A critical is x1.5 through the shared damage function, and the Atrocious talent adds nothing to a Killer.
- Golem punch: the shared damage resolver with the Golem's attack and no punch term, replacing the provisional `((7 + level) * 2 - DEF) / 2` (the ice boulder keeps that formula). Projectile art is still missing (line-effect objects not traced to a sprite).
- Stealth: no timer. `fade_out_stealth` (callback 0x17) sets +0xA6 and spends 0x800. Attacks, damage and spells do not reveal it: the plain attack (0x11) never writes +0xA6, and the shared counter that the spell action (0x12) decrements belongs to the player record. `update_entity_callbacks_and_floor.c` fades it in only while floor flag 4 (FLOOR_MONSTERS_VISIBLE) is set. That flag is `_seeMonsters` in the remake: the monster-reveal items set it, it clears at floor start, and while it is set a Stealth neither vanishes nor spawns invisible.

Stealth trace status: the decompiled C is traced, and DUNGEON.BIN was scanned for MIPS stores (`sb`, `sh`, `sw`, `swl`, `swr`) at offsets 0xA4 to 0xA7 (1,551 candidates, almost all inside code rows already matched to C). The Stealth overlay holds nine such stores, and they map to the known sites: the spawn setup, the fade-in in `update_entity_callbacks_and_floor`, the fade-out in `start_actor_reaction_step`, and the shared-counter decrement in `advance_selected_motion_and_recover`. The Stealth callback table (24 entries at DUNGEON.BIN 0xF2C590) holds only Stealth overlay functions plus two resident ones (a no-op and `fade_out_and_remove_actor`, which does not write +0xA6), and every Stealth handler returns to `stealth_behavior_entry`, so the generic command path that zeroes +0xA6 (`actor/begin_actor_attack.c:24`, `player/position/begin_front_tile_attack.c:69`) is never installed on a Stealth. Not proven: a per-instruction base-register check of every other store, and the resident dungeon module's file offset was not located, so its stores were matched through the C only.

Still not retail in the remake: familiar commands Golem Rocket Punch (aim, 8 MP, range 8), Killer Psych Up (adjacent, 16 MP), Stealth Vanish/Appear (8 MP to vanish, free to appear; Appear is a design choice and damage no longer reveals a vanished familiar).

Open: costs for Manoeva, Naplass and Garuda are unresolved; dump each species' callback table from DUNGEON.BIN (as done for Stealth) and read the MP spend in its action-9/10 callbacks.

Where the commands live (`Assets/AzureDreams/Scripts/`, partial class `TowerGameController`): `.SpeciesActions.cs` (`HasSpeciesCommand`, `SpeciesCommandLabel`, wild AI); `.SpeciesAbilities.cs` (`TryFamiliarSpeciesAbility` dispatch, `IsDirectionalSpecies`, `QueueSpeciesAbility(caster, view, direction, mp, sound, casting, effect)` which spends `mp * 256`, `QueueBrainwash`, `InflictByLuck`); `.InventoryMenu.cs` (`ManualOrder`: one `Species` entry per familiar, so two commands for one species need a design decision); `.EnemyTheft.cs` (wild Picket theft; `_enemyStolenItems` is the "carrying a stolen item" test for Throw up); `.MonsterTraits.cs` (`QueueViperAttackDown`, `ResolveViperAttackDowns`). The Viper Bite change is the pattern to copy: three dispatch methods plus `Assets/Tests/Editor/ViperBiteTests.cs`.

### Open items and validation

Picket `likesAny`, egg feeding, plants beyond herbs and eat-versus-use need a separate audit of item action routing. `docs/validation/MonsterTraits/Validate.cs` runs outside Play on isolated objects without saves (herb, immunity, fusion, Garuda and Rust-proof cases); output `docs/validation/MonsterTraits/result.json`. Compile and Play validation of the event-trait and species-action code was pending when last recorded.

## Familiar magic and mixtures

References (not instructions): [Clay Halo's Spell Guide](references/ClayHaloAzureDreamsSpellGuide.txt) and the [spell and mixture chart](references/SpellMixtureReference.png) (credited to FenLupis). The chart wins where numbers differ (for example Rise: 16 MP, power 19).

One MP is 256 internal units. A mixture uses Koh's attack, consumes the familiar's action (one per strike) and uses the chosen spell's stored level and element.

- Breath, Sled, Brid, Rise, DeHeal, DeForth -> Flame Sword / Blizzard Sword / Wind Cutter (0.5 MP): Single-target melee.
- Poison, Down -> Heat Wave / Snow Wave / Thunder Wave (0.75 MP): Melee plus ranged elemental hit, power 10.
- Grave -> Heat Wave / Snow Wave / Thunder Wave (4 MP): Wave variant.
- Wall, Mirror -> Burning Blade / Aqua Blade / Thunder Blade (0.5 MP): Melee plus blind / second hit power 8 / paralysis.
- Rock -> Fire Shot / Snow Shot / Gaia Shoot (2 MP): Power 12; fire/wind 8-tile line, water all enemies in Koh's room.
- Blind, Bind, Sleep -> Mt. Burn / Aqua Wheel / Earth Shaker (4 MP): Power 16; fire 7x7 centered on Koh, water/wind current room.
- Dark Wave -> Dark Wave (8 MP): Defeats enemies in the 3x3 block ahead.

Native cost: `create_actor_spell_effect` spends `alternate_spell_mp_costs[spell] << 6` (table 0x800DD8B4, DUNGEON.BIN offset 1016148). By spell id: 1-12 = 2, 13-21 = 3, 22-24 = 8, 25-30 = 2, 31-39 = 16, 40-42 = 3, 43-45 = 16, 46-48 = 32 (2048 raw = 8 MP, so `MixtureFor` uses 8, not the earlier 4), 49-51 = 0. Wall/Mirror (16-21) are 3 natively (0.75 MP) but 0.5 on the chart; the chart value is used pending an owner decision.

The Command Menu lists direct and mixture commands for each revealed learned spell (up to three); hidden species spells stay unavailable until revealed. An explicit selected spell is kept per collar and consumed with the one-turn order. Owner-requested difference from the guide: automatic Mix Magic picks uniformly among learned mix-capable spells affordable with the familiar's current MP, not the highest level; an explicit command always wins. Code: `TowerGameController.FamiliarSpellCommands.cs`, `InventoryMenu.cs`, `SpellPresentation.cs`, `FamiliarSpellLearning.cs`.

Validators `docs/validation/SpellCommands/Validate.cs` and `Effects.cs` passed without Play Mode; no in-game visual review; direct-spell and fusion rules were not revalidated.

## Familiar equipment and Leva Fruit

- Troll weapons are owned by `ActorRecord.Weapon`. Giving one removes it from the source inventory or home storage; replacing returns the old weapon there with modifier and flags. Cursed-weapon restrictions still apply in the tower. Legacy familiar equipment marked in Koh's inventory moves to the familiar on refresh or town save.
- A tagged, versioned ten-byte equipment extension follows the original 0xBC actor snapshot when equipment exists (raw records stay readable), preserving weapons in traveling familiars, hut storage and checkpoints. Combat and the status panel read the familiar's equipment.
- Leva protection stays in the original `Flags14` bit, shows in the familiar status, cannot be applied twice while active, and a refused fruit stays in the source inventory. Restorative fruits remain ordinary food. Fusion previews clear Leva only in the result; successful tower fusion clears it on the live parents; hut fusion saves the preview result without it.
- `tools/build_unarmed_troll.py` rebuilds the original Troll body from verified resource 022 command chains and CLUT 0, omitting equipment parts. `TrollEquipmentView` switches between it and the sword/hammer/bow atlases as the weapon changes; the community action stream cannot overwrite an equipment atlas. Captures: `validation/TrollEquipment/`.

## Familiar position

The familiar action menu has **Position**: pick one of the eight cells around Koh (movement controls or mouse), confirm, leave with Cancel. The center is Koh and the other collar's reserved cell is disabled. No turn is spent.

- Formation belongs to the collar, not the monster: tracked town save variables `familiar.formation.red` and `familiar.formation.blue`. Defaults: left for red, right for blue. Directions rotate with Koh's facing as in retail; camera rotation only changes the picker.
- Following aims at the chosen cell after Koh moves; pathfinding takes another reachable adjacent cell if blocked (avoiding revealed traps and occupied cells) and resumes the preferred slot when possible. Combat, explicit commands, Stay Still and lost-familiar behavior keep priority.
- Floor arrival: active familiars spawn at their preferred cells; if blocked, the closest reachable free cell wins, excluding Koh, the exit elevator, the other familiar and active traps (ties prefer cells reached first from Koh). Red reserves blue's ideal cell while another free cell exists.
- Sources: `dungeon/menu/select.c` (`update_selection_menu_animation`, confirm sound `0x503`); `player/set_familiar_formation_offset.c` (direction at actor offset `0x45`); `actor/movement_path_g00371.c` (offset plus Koh's facing targets a neighbor tile).

## Viper egg seeking

- Empty-handed hostile Vipers with a normal available action prioritize reachable eggs in their current room, with no random roll or Koh proximity needed. A breadth-first room search picks the nearest reachable egg and a legal first step (walls, height, closed doors, sacred tiles, stairs, occupied cells, committed destinations); a room with no eggs skips the search.
- The Viper must stand on the egg tile and spend an action to collect it; adjacent eggs are not taken remotely. The exact `DungeonItemEntry` goes into the carried-egg registry while floor data and marker are removed together. A carrying Viper cannot take a second egg.
- On defeat, `DropViperCarriedEgg` places the egg with the closest-free-tile reward placement and removes the held entry only after success; species, heat/Param and identification/Flags stay intact. Status/action restrictions and Picket theft escape take priority. Covered by ViperEggTests.

## Tower equipment, eggs and battle reference

Supplied PS1 mechanics notes as implemented in Unity; percentages were converted to exact 1/1024 rolls where possible.

### Equipment and crystal balls

Sword or shield: -1 17.97% (184/1024, always cursed); 0 71.09% (728/1024); +1 5.47% (56/1024); +2 5.47% (56/1024). Wand: -1 12.5% (128/1024, always cursed); 0 87.5% (896/1024).

Dark Sword is always cursed. Tower equipment is unidentified until equipped. Rolls apply to managed tower loot and debug-generated equipment. Bow Gun, Dark Sword, Holy Sword, Roche Fruit and Trained Wand each roll 1/5000 (quest-locked and unique-item rules unchanged). Acid Rain Ball (item `0x11`) always has 1 charge; every other tower crystal ball has 4, 5, 6 or 7 charges with equal probability.

### Monster eggs

Tower eggs start at 1-40% warmth (uniform); warming adds 1-4 points (uniform). The spawn roll was halved from 50% to 25% per eligible floor. No eggs on floor 40; the frog species and previously excluded rare species stay out. Weights are units out of 32 (5 = 15.625%).

| Floors | Species weights |
|---|---|
| 1-5 | Noise 6; Flame 5; Pulunpa 5; Balloon 4; Troll 4; Blume 3; Cyclone 3; Manoeva 2 |
| 6-10 | Blume 6; Balloon 5; Cyclone 5; Manoeva 4; Clown 3; Dreamin 3; U-Boat 3; Volcano 3 |
| 11-15 | Clown 5; Dreamin 5; U-Boat 5; Volcano 5; Garuda 3; Griffon 3; Kraken 3; Nyuel 3 |
| 16-20 | Garuda 5; Griffon 5; Kraken 5; Nyuel 5; Arachne 3; Picket 3; Weadog 3; Troll 2; Barong 1 |
| 21-25 | Arachne 5; Picket 5; Weadog 5; Block 3; Stealth 3; Unicorn 3; Viper 3; Manoeva 2; Troll 2; Barong 1 |
| 26-30 | Block 5; Stealth 5; Unicorn 5; Viper 5; Mandara 3; Naplass 3; Snowman 3; Zu 3 |
| 31-35 | Mandara 5; Naplass 5; Snowman 5; Zu 5; Glacier 3; Kid 3; Killer 3; Tyrant 3 |
| 36-39 | Killer 7; Glacier 6; Tyrant 6; Golem 5; Kid 5; Maximum 3 |

### Floor generation

Single-room floor 3.13% (1/32), 70.11% for at least one across 40 floors (independent rolls assumed). Elevators: one 98.44% (252/256), two 1.54%, three 0.024%, four 0.00038%; maximum four. At most 32 traps per floor (enforced by the Unity trap manager). Single-room and elevator odds are reference only (placement stays with the Core generator).

### Status durations

`?` entries stay reference-only (source uncertain or no unique Unity action). Applied: Poison, Paralyze and Sleep herbs 8 turns (existing); Tumna fruit Frog 32; Leolam fruit MP use prevented 16; Laev fruit MP use doubled 32-63 (uniform inclusive); Limit fruit Angry 96; Mahell seed double movement 8; Slow seed half movement 10. Reference only: Water ball fire protection 12?, Seal trap Sealed 16?, Blume Brainwash 16?.

### Luck, criticals and accuracy

- Luck affects hit chance, critical chance, evasion (incapacitated units never dodge) and trap success; it does not rise with level, except Barong's. Koh's Luck is 64 at tower turn 0, 96 at 1024, 32 at 3072, repeating at 4096 (smooth sinusoid through those points; the source gives no table).
- Critical chance: normal `(floor(Luck / 64) + 1) / 128`; with ACTOR_ANGRY `(floor(Luck / 2) + 1) / 128`; a Killer's psyched-up strike forces Luck to 0xFF and a Killer never crits otherwise; Limit fruit's Angry adds 50% of the base chance. Accuracy and evasion resolve first, so a critical never turns a miss into a hit.
- Accuracy baseline and damage per equipped weapon, supplied to the Core hit check by the Unity adapter (accuracy/damage): Koh unarmed 126/0; Gold Sword 124/1; Copper Sword 118/2; Iron Sword 116/3; Steel Sword 116/4; Fire, Blizzard, Gulfwind and Vital Swords 120/5; Dark Sword 96/10; Holy Sword 120/7; Seraphim Sword 124/8; any Wand (Wooden, Trained, Life, Paralyze, Money, Scarlet, Stream, Gulf, Seal) 124/1; Troll Hammer 116/1; Troll Bow Gun 112/2; Troll Sword 120/8; non-Troll monster 124/0; Beldo 128/32.

Bow Gun accuracy falls with distance but the source gives no step; the adapter uses four points per tile beyond adjacent (approximation). The Core routine applies the leather-shield penalty and skips the accuracy check against asleep, bound or blind targets. The source's "Monster Spawns" section holds only `TK`, so no spawn changes derive from it.

## Monster sprites from the retail ROM

```powershell
python tools/extract_monster_sprites.py '.tools/disc/Azure Dreams.bin' --install
```

Run from the project root (Python, Pillow). The extractor reads `DUNGEON/DUNGEON.BIN` from the raw disc image and verifies its SHA-256. Default output `.tools/extracted_assets/rom_monster_sprites`: 46 species, 7,602 unique pose chains, PNG sheets, per-species animation commands/ticks, a manifest and a contact sheet. Parts referencing shared VRAM are omitted (shared spell effects are not reconstructed).

`--install` rebuilds 39 indexed runtime action atlases from the existing action profiles: five direction rows, twenty action columns (twenty-one for Viper and Zu), 128px cells with 16px padding around the former 96px canvas (the runtime compensates the pivot; the old canvas overflowed by at most 7px). Profiles sample poses and supply fallbacks; full timing stays in the exported JSON. Atlases in `Resources/Monsters/RetailActions` take priority over community fallback sheets (fixing incomplete actions for Arachne, Kraken, Weadog and others); specialized players for Kewne, Frog, Flame, Pulunpa, Troll, Noise and Cyclone remain. Import indexed atlases linear, uncompressed RGBA32, point filter, no alpha dilation.

Earlier DUNGEON.BIN extraction (Unity resources): 51 valid resources (4bpp indexed, 256x256 atlas, RGB555 CLUT, 16 palettes of 16 colors) in `Assets/AzureDreams/Sprites/DungeonCreatures/resource_001` to `resource_051` with prefabs in `Assets/AzureDreams/Prefabs/Monsters/`; quarantined partial resources 47, 51, 52, 53, 54 yield 40 frame_chain sprites in `Assets/AzureDreams/Sprites/Quarantined/` with prefabs in `Assets/AzureDreams/Prefabs/Quarantined/`; resource 48 has no data. Decomp `monster_ids.h` defines 55 monsters (MONSTER_HIKEWNE = 1 to MONSTER_BELDO = 55); some share sprites or are palette swaps (not implemented here). Menu items: `Azure Dreams/Rendering/Import Split Spritesheets`, `Azure Dreams/Characters/Build Quarantined Monster Prefabs`, `Azure Dreams/Rendering/Build ALL Assets`.

### Upstream palette and shader changes (d180f0f9)

Upstream commit d180f0f9 (GitHub issue #9, TASK-040.04) moved Classic indexed-sheet recoloring to the GPU and touched three actor shaders. AZDR is a hard fork, so each change was compared by behavior:

| Upstream change | Disposition | Evidence |
| --- | --- | --- |
| `AzureMonsterPalette.hlsl`, `MonsterTurnSpriteView.Palette.cs`, `MonsterPalettes` LUT, Retain/Release and `ReadPixels`, palette lookups in `ActorSpriteDepth` and `FusionGlow`, prefab `_atlas` cleared, monster `png.meta` `isReadable` 1 to 0 | Upstream-specific: a memory optimization, not a color fix. Not ported | The change comment states its goal is to avoid a 6.5 MB recolored RGBA32 copy per species and genus and says both paths give the same colors. AZDR keeps the CPU `MonsterPalettes.Recolor` path (`MonsterTurnSpriteView.cs`), and the WebGL builds showed correct enemy and Koh colors. The prefab and `png.meta` edits are sprite data and belong to TASK-040.05 |
| `ActorSpriteDepth.shader` slope keeps the sign of `UNITY_MATRIX_V[1].y` (URP and Built-in) | Needed: ported | World up in view space is `(V[0].y, V[1].y, V[2].y)`, so the upright-plane slope is `V[2].y / V[1].y`. AZDR divided by `abs(V[1].y)`, which flips the sign while the Reversal trap rolls the camera 180 degrees. WebGL capture on a dev export: with the old slope Koh and a Pulunpa nearly vanish into the floor in Classic and Reimagined; with the sign-preserving slope both are visible and stand against the wall. Screenshots in `docs/validation/TASK-040.04` (`reversal-old-slope`, `reversal-fixed-slope`, `final-*-reversal`) |
| `FlameFireHD.shader` `_FlameMotion.w` extinguish (shorter flames, no sparks) driven by the sleeping state | Upstream-specific: a behavior addition. Not ported | AZDR passes `w = 0` (`MonsterTurnSpriteView.FlameFire.cs`), so a sleeping Flame burns at full strength. No retail evidence was found that sleeping Flame fire differs, and it is not a palette or shader fault |
| `FusionGlow.shader` palette lookup for indexed monster sheets in the defeat fade | Upstream-specific: depends on the GPU palette path above. Not ported | AZDR's frames are already recolored on the CPU, so the fade samples colored texels. The fusion glow shader is unchanged here. The fusion capture was taken in TASK-043 (below) |
| `Resources/Reimagined/Monsters/HD/*.json` (Dragon, Maximum, Noise, Tyrant) and `MonsterTurnSpriteView` grounding edits | Out of scope: monster grounding and sprite data | Covered by TASK-040.05 |

Reversal check: the dev export was built from main plus temporary, uncommitted harness code (a `dbg_reversal` command and a runtime toggle between the two slope formulas), since reverted. The shipped fix was then rebuilt and captured in Classic and Reimagined, upright and under Reversal.

Genus colors: a second temporary export (`dbg_palette` command, since reverted) applied enemy, fire, water and wind to a spawned Troll, Pulunpa and two other floor creatures through `MonsterPalettes.Apply`. With the slope fix in the shader, each genus gave distinct colors in Classic and Reimagined and enemy restored the original colors (`pal-classic-*`, `pal-reimagined-*`). This exercises the unchanged CPU recolor path next to the changed depth shader. The fusion glow presentation was captured afterward in TASK-043 (next section).

Fusion glow check (TASK-043): a temporary harness verb (since deleted) staged a Kewne red and a Troll blue and ran the unmodified `PresentFamiliarFusion` on a dev WebGL export, in Classic and Reimagined, upright and under the Reversal trap (camera rolled 180 degrees). The glow camera drew both familiars lit over the darkened floor while Koh and floor enemies stayed dark, the halo, ring lights, trails and burst rendered additively, and the merged Kewne drew in front of Koh with the expected overlap. No depth or glow-layer defect was seen. Limits: the survivor was always a Kewne (a Pulunpa red replacing the Kewne did not stage), and during the fade the surviving Kewne stayed fully lit while the Troll faded to black, which TASK-045 traced by code read (no build) to `KewneSpriteView.LateUpdate` resetting the renderer color to white every frame. That line predates the depth slope change, so it is not a regression from 2ba66855. `KewneSpriteView.HoldRendererColor` now keeps the fade tint during a fusion (EditMode tests only, no capture). No retail evidence exists for the fade. Frames and notes are in `docs/validation/TASK-043` and `docs/validation/TASK-045`.

Observed, not caused by this change: a Flame spawned with the harness on floor 1 (cell 6,5) renders as a flat red and black silhouette with a hard rectangular edge and no HD fire, in Classic and Reimagined. A baseline export built from main without the slope change shows the same silhouette (`base-classic-flame`, `base-reimagined-flame`). The cause was not investigated; it is flagged for TASK-040.05 (Flame prefab atlas and sprite data). Natural tower spawns and Flame in a battle were not checked. TASK-040.05 traced the flat color to flattened sheets (next section); the leftover rectangle is TASK-044.

### Upstream grounding and sprite data (d180f0f9)

TASK-040.05 compared the sprite-data half of upstream commit d180f0f9 by behavior and by decoded pixels (upstream at the commit and at its parent, against the restored local files). Evidence is in `docs/validation/TASK-040.05`.

| Upstream change | Disposition | Evidence |
| --- | --- | --- |
| 19 monster prefabs `_atlas` cleared (Baloon to Zu, Weadog keeps `_indexedSpecies: 34`) | Upstream-specific: tied to the GPU palette path. Not ported | AZDR still builds frames from `_atlas` in `Start()`, guards `SetPalette` with `if (_atlas)` and reads pixels in `GroundedIdlePivot`. Builds with the prefabs unchanged load correct sprites once the sheets are fixed (`final-classic-nyuel`, `final2-*`). Clearing `_atlas` was not tried in a build, per the owner decision not to port it unless a build shows a need; none did |
| `png.meta` `isReadable` 1 to 0 on the monster sheets, `CommunityAssetImporter` `isReadable=false`, `texture.Apply(false, true)` on streamed Community sheets | Upstream-specific: memory optimization paired with `MonsterPalettes.ReadPixels`. Not ported | `MonsterPalettes.Recolor` returns the source when `!isReadable`, so the CPU recolor AZDR keeps needs readable sheets. Same reasoning as the `_atlas` row |
| `MonsterTurnSpriteView.cs` `_frameGrounded` rebuild and cached GPU readback of the grounded pivot | Upstream-specific: needed only when every palette shares one sheet texture. Not ported | AZDR's `Recolor` returns a distinct cached texture per palette and `SpawnActor` sets `GroundedIdle` before the deferred `Start`. Not exercised in a build. The bottom alpha row of every re-exported sheet is identical to AZDR's (`pixel-diff-vs-azdr.tsv`, `rows` columns), so the sheets themselves do not change ground contact |
| `MonsterTurnSpriteView.Reimagined.cs` palette lookup reset for HD frames, Noise (species 23) sleep holds the last pose | Not applied. Not verifiable here | The lookup reset only matters with the GPU palette path. The Noise loop change depends on the new `Noise.json`, which is not in AZDR (next row) |
| `Resources/Reimagined/Monsters/HD/{Dragon,Maximum,Noise,Tyrant}.json` | Not applied. Not verifiable here | Dragon, Maximum and Tyrant change one `pivotY` by about 0.001. Noise rewrites its sleep sequences. AZDR has no `Monsters/HD/<Name>.json` for these species: `.gitignore` excludes `Resources/**/*.json` and `unity-assets.zip` carries only `UBoat.json` there. The `.dxt5z` sheets and masks are in the bundle. How these species present in Reimagined without the layout JSON is not checked here (TASK-012.02 covers the earlier HD batch) |
| 45 sheets in `Resources/Monsters/RetailActions` and `Resources/Monsters/Community` (`monster_01` to `monster_2d`) and 327 `StreamingAssets/Monsters/Community/monster_XX_*.png` across 44 species, re-exported | Needed. Replace the payloads through the release bundle | AZDR's copies equal upstream's parent version pixel for pixel: 2 to 7 entry palette PNGs where every visible pixel has one index (`monster_02`: 45,187 visible pixels, all index 1, versus 15 distinct red values upstream), so the palette lookup sees a flat shape. The batch re-exports them as RGBA with the real red indices. Nyuel in a harness export: collapsed gray and blue shape on main (`base-classic-nyuel`, `base-reimagined-nyuel`), full shading with the upstream sheets (`final-classic-nyuel`). Alpha coverage also differs for `Community/monster_15` (2,532 pixels) and `RetailActions/monster_18` (1,286 pixels) |
| `HdArt/Town/Residents/Retail/wedy.dxt5z` | Needed. Replace the payload through the release bundle | The same DXT5 size and layout. 45 of 48 cells differ and the upstream head and hair are smaller, with the cell bounding boxes about 16 to 20 px shorter and narrower (`wedy-sheet-before-after.png`). This is the "Weedy's big head" fix. The Wedy layout JSON is unchanged. Not captured in town |
| Release bundle handling of the new payloads | Verified | A scratch pack and restore of all 373 changed paths with `tools/release_assets.py` (`bundle-roundtrip.log`): every name passes the payload rule and the restored bytes equal upstream's. `pack` takes names from tracked `.meta` sidecars, so same-path replacements need no list change. A checkout that already holds the old files stops `restore` with `local file differs`; delete the old payloads first |
| Flame (species 6) | Flat color attributable to this batch. Rectangle not | Flame loads the streamed `monster_06_*` sheets, which are flattened. With the upstream streamed sheets it renders in color, but a hard-edged mottled rectangle remains in Classic and Reimagined (`final2-classic-flame`, `final2-reimagined-flame`). The rectangle is TASK-044, an asset defect in the Community sheets (see the next section) |

### Flame shield rectangle (TASK-044)

The hard-edged mottled rectangle on a spawned Flame is part of the Flame's own sprite, not a second object or an effect. A WebGL export (`dev-044b`) dumped every renderer around a harness-spawned Flame in Classic and Reimagined: one SpriteRenderer (`ActorSpriteDepth`) draws the recolored streamed `monster_06_idle` sheet (96x96 cell, pivot 48,0), and no other quad or sprite exists. The Community sheets carry an opaque rectangular block with mottled palette indices where the shield should be (about 18x21 px in idle row 0 column 1), while the prefab atlas `Sprites/Monsters/Community/FlameActions.png` has a clean shield shape on a transparent background (`docs/validation/TASK-044/cell-comparison-streamed-resources-flameactions.png`). The alpha is byte-identical in AZDR's original sheets and in upstream's d180f0f9 re-export, so the block predates TASK-040.05 and the re-export only changed the colors. 35 to 40 cells in each action sheet have a solid opaque rectangle of 150 px or more, against a 187 px maximum for the whole of `FlameActions.png` (`sheet-scan.txt`, supporting evidence only). The block is also drawn in a combat pose (`dev-044b-reimagined-flame-battle-pose.png`).

Reimagined does not escape it because `Resources/Reimagined/Monsters/HD/Flame.json` is absent (`.gitignore` excludes `Resources/**/*.json` and only `UBoat.json` ships), so `RefreshReimaginedPresentation` returns before it loads the HD frames or creates the `FlameFireHD` quad. `Flame.dxt5z` and `Flame_VariantMask.dxt5z` are present. `FlameFireHD.shader` is not involved: its alpha is fire-only and no fire renderer exists in either style.

Decision (owner, TASK-044): document only, no fix. Candidate fixes if this is picked up later: mask the block in the seven `monster_06` sheets and the Resources copy (asset), keep `FlameActions.png` for species 6 (code, different cell size and no per-action sequences), and restore `Flame.json` so Reimagined reaches the HD sprite and fire. Not checked: a natural tower spawn (the Flame was only harness-spawned) and the fire quad with a `Flame.json` present.

Release step: pack the replacement payloads (`task bundle:pack`), commit `unity-assets.lock.json`, and follow the release workflow in `development.md`. The payloads are gitignored, so this change set carries no sprite files. Weadog was only captured in Reimagined (`final2-reimagined-weadog`); idle, movement and attack ground contact were not driven.

## HD monster color variants

One HD sheet per species, painted in enemy colors and recolored to fire/water/wind at runtime (validated on PulunpaHD: Editor GPU render versus Python preview, mean difference 2-3/255). The PS1 game recolors monsters by swapping the CLUT. `Resources/Town/Retail/monster_palettes.json` holds four 64-color palettes per species (enemy, fire, water, wind); only some ramps (runs of palette indices, light to dark) differ, while neutral horns, eyes, claws and outlines stay. Example, Pulunpa (species 21 = 0x15): ramp A = indices 6-13 and 15, enemy `#f0f8c8 ... #081818` versus fire `#f8e0f0 ... #301010`. The HD sheet plus a mask (which pixels belong to which ramp) lets the shader swap those pixels to the variant ramp at equal brightness, keeping HD shading while hue follows the original palette.

Files: `tools/build_monster_hd_variants.py`; `Assets/AzureDreams/Resources/Shaders/MonsterVariantRecolor.shader`; `<sheet>_variantmask.png` (R/G/B = weight of ramp A/B/C, B is 0 unless a third ramp is used, A = sprite alpha, same layout as the sheet); `<Name>_lut_<variant>.png` (256x4 RGB; row 0 = ramp A, 1 = ramp B, 2 = ramp C for Manoeva only, 3 reserved identity); `<Name>_variants.json`; `ArtExperiments/PulunpaHD/variants/` (Pulunpa test).

Shader math (same in the Python preview): `L = dot(rgb, (0.2126, 0.7152, 0.0722))`; `rgb = lerp(rgb, LUT[row A](L), mask.r)`, then row B with `mask.g` and row C with `mask.b`. The project uses Gamma color space. LUT import: RGB, no mipmaps, Clamp, Bilinear, no compression. Mask import: sRGB off, no compression, same filter as the sheet.

### Art rules

1. Paint enemy (default) colors only; never separate fire/water/wind sheets. `python tools/build_monster_hd_variants.py ramps <species>` prints the ramps; the classic atlas `Resources/Monsters/Community/monster_XX.png` (palette index in the red channel) shows which parts use them. Those parts keep the same hue family in HD.
2. Shade recolorable parts by brightness, not hue: no rim lights, reflections, tints or gradients into another hue.
3. Non-recolorable parts must differ clearly: colors outside the ramp hue band (ivory/grey horns, red eyes) or nearly neutral (saturation under about 12%).
4. A dark outline tinted with the body hue is recolored with the body; a neutral black outline stays black. Pick one per species.
5. Transparent background, no halo, haze, shadow or glow (see `ArtExperiments/PulunpaHD/PROMPT.md`, `FullSheet-v1/PROMPTS.md`); same layout as the sheet JSON.
6. If a color sits between ramps or near a fixed part, deliver a hand-painted mask: red = ramp A, green = ramp B, black = keep, alpha = sprite alpha.

### Steps per species

Find the species id in `AzureDreams/AzureDreams.Core/MonsterSpecies.cs` (decimal for the tool; Pulunpa = 21) and run `ramps <id>`. Make the HD sheet per the rules, then run `python tools/build_monster_hd_variants.py all <id> <sheet.png> <out_dir>` (mask, 4 LUTs, preview, json; it drops ramps the classic sprite never uses and gives each pixel to one ramp). Check `<Name>_variants_preview.png` for fixed parts identical in all four variants, no leftover enemy-color specks and no hue banding; otherwise fix the art or hand-paint the mask (rule 6) and re-run without mask generation. Extra schemes: `python tools/build_monster_hd_variants.py custom <id> <name> <out_dir> "#light" ... "#dark"`.

### Runtime integration

`MonsterTurnSpriteView.Reimagined.cs` shows `Resources/Reimagined/Monsters/HD/<Name>.png/.json` in Reimagined; Classic never loads any of this. Beside it: `<Name>_VariantMask.png` (made by `all` from the same atlas; sRGB off, uncompressed RGBA32) and `<Name>_Lut_enemy|fire|water|wind.png` (import as above). `SetHdPaletteProperties` picks the LUT from `_paletteVariant` and sets `_HdVariantRecolor`, `_HdVariantMask`, `_HdVariantLut` on the property block; `ActorSpriteDepth.shader` (URP) applies `AzHdVariantRecolor`. Without the files it falls back to the old hue shift (`_HdBodyHueShift`). `HdSpeciesName` covers the full cast and mask/LUTs load by name generically (48 atlases have 4 LUTs each).

Per-species notes:

- Noise (23): separate adjacent ramps, purple 6-11 and gold 2-5. Blume (27): green body 2-8 and coral flower 10-15. The extractor separates both explicitly.
- Manoeva (30): gold 1-8, eye structures 9-13, tongue/pupil accents 14-15. `install_manoeva_hd.py` builds the custom RGB mask and LUTs (mask B selects row 2); earlier masks have B=0. See `ManoevaRedesignedSprites.md`.
- Troll (22): selects `TrollUnarmed`, `TrollSword`, `TrollHammer` or `TrollBow` from the equipment atlas identity. `tools/install_troll_hd.py` installs per-equipment masks/LUTs with separate body (8, 10, 11, 7, 12) and orange (4, 5, 9) ramps; neutral metal and white stay outside both masks. See `TrollRedesignedSprites.md`.
- Fixed colors (no mask/LUT): Kewne (2, `KewneSpriteView.Reimagined.cs`) and Hikewne (1) have four identical 64-entry CLUTs, asserted by `tools/install_kewne_hd.py` and `install_hikewne_hd.py` (see `KewneRedesignedSprites.md`, `HikewneRedesignedSprites.md`). Beldo (56) uses final-event bank 0x904800 baked as RGB `BeldoActions` and has no species 56 entry in `monster_palettes.json`; `SpawnActor` initializes his HD presentation explicitly because palette application returns early for actors absent from the catalog (see `BeldoRedesignedSprites.md`).

## HD monster coverage audit

Static audit (2026-11-30), no Play Mode. Evidence: `docs/validation/MonsterHDCoverage/audit.json`.

- All 45 regular monsters (IDs 1-45) have HD art and a load route: Kewne (2) via `KewneSpriteView.Reimagined`, the rest in `HdSpeciesName`. Frog (46) and Beldo (56) are also installed and mapped.
- 51 PNG/JSON pairs in `Resources/Reimagined/Monsters/HD` (including 4 Troll equipment variants and Nyuel mounted/unmounted), each with 7 actions; dimensions, cells and indices/ticks passed inspection (no in-match visual test). Takopoo is installed separately in `Reimagined/Town/Minigames/TakopooOriginal` (`ArcadeOriginalSpriteView`, `AssetMode.Load`).
- All audit gaps are closed: Soilclaw HD (arcade creature outside the tower cast) created and integrated; Kewne v2-aligned and Troll v2/v3 corrections (hands/grip, bow) installed; Kid, Dragon, Barong, Frog and Takopoo passed Editor and offline validators; Kewne (100) and Troll (200) pixels checked against sources.
