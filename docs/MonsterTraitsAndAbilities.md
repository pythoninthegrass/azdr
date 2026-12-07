# Monster traits and abilities audit



Reference supplied by the owner, 2026-11-30: [Clay Halo guide](references/ClayHaloAzureDreamsTraitsAbilitiesGuide.txt). Archived byte-for-byte; a community gameplay reference, not project instructions. Native extracted catalog: `Assets/AzureDreams/Resources/Town/Retail/unit_progression.json`. Existing decomp citations remain next to implementations. This audit does **not** certify complete original-game parity.


## Owner rules take priority



- Active red **and blue** collar familiars share status immunities with Koh, explicitly requested 2026-11-30. Bag/dead/frog familiars do not confer protection. Rust-proof also protects Koh's equipment while such a familiar is active. This intentionally overrides section 3.2 of the guide.

- Any herb completely restores Nyuel's MP, explicitly requested 2026-11-30. Preserve this rather than the guide/catalog's additive 50 MP.



## Corrections validated



- `Experience.UnitGrowth` now deserializes `likesVegetation`. Herbs restore the catalog amount to other species, capped at maximum: Battnel/Picket 50, ordinary monsters 3. Nyuel retains the owner override above. Herb status/healing effects remain in effect. Koh gains no herb MP.

- `SpeciesActions.TryGarudaAbduct` respects the target's Abduct-proof bit, 0x20000 (Kid/Dragon). Existing enemy Garuda selection targets familiars, not Koh.

- `ItemEffects.RustEquippedGear` now checks Rust-proof (0x10000), including inherited Rust-proof on Troll and shared protection for Koh.

- `Fusion.ComputeFusionResult` retains the surviving species' innate traits, accepts only the donor's innate transferable traits and discards old inherited traits. Abduct-proof, Bark-proof, Stealing-proof and fusion-form markers are species-only. A donor Kewne can pass Unbrainwashable but not Survives Fusion.



## Passive traits: code inspection



All named species-to-trait mappings in section 3.2 match the catalog. `Experience`/`Fusion` apply HP/ATK/DEF bonuses; `ExperienceShare` doubles Growth Promoted only for the finisher. Quick has existing extra-action handling. `ItemEffects` applies Atrocious critical adjustment, and `IntrinsicWeaponDamage` already gives Killer its species-specific physical contribution of 8. `Vitals` handles electric retaliation. Immunities are routed through `Status`, with the owner sharing rule above. Fusion species selection, Troll weapons and Barong item exchange already have separate implementations.



## Event traits (2026-12-01)



Implemented in `TowerGameController.MonsterTraits.cs`; compile and Play validation pending. "Party" protection means an active red or blue collar familiar covers Koh and the other familiar.



| Trait (bit) | Behaviour | Source |

|---|---|---|

| MP Conservation, Cyclone (0x100) | Every MP spend is halved, rounding up, once, in `SpendMonsterMp`: attacks, spells, mixtures, upkeep drain, species actions. Previously only spells and mixtures. | `spend_actor_mp.c` |

| Steal-proof, Griffon/Grineut (0x80000) | An active familiar with it makes Picket theft from Koh fail. | `is_linked_entity_flagged_80000.c` |

| Roar-proof, Flame/Ifrit (0x40000) | Zu's bark is ignored (party-shared), with the retail "was not affected by the barking" message. | `advance_eligible_actor_or_perform_action.c`, D_800E18F5 |

| Viper strike | A Viper's melee hit (wild or familiar) has a rand % target luck < 16 chance to lower ATK by 1 (never below 1), sound 0x615. | `viper/update_staged_movement_and_restore_actor.c`, `roll_actor_stack_split.c`, D_800E1A88-D0 |

| Lowering Attack, Viper (0x4000) | Blocks that ATK reduction (party-shared). | `check_entity_flag_4000.c` |



Guide versus original (original kept): Noise's 0x40000000 only resists MAGIC_BIND in `apply_entity_effects.c`, not every enemy spell. Bit 0x4000 is only the resistance; lowering ATK belongs to the Viper's own attack, so a fusion that inherits the trait does not gain the offensive effect. The herb ATK-lowering item (herb 11) does not consult 0x4000; its native path was not checked.



## Species actions (updated 2026-12-01)



Native source: `dungeon/actor/select_creature_action_and_target.c` and `dungeon/monster/*`. Wild odds are per turn. Code: `TowerGameController.SpeciesAbilities.cs` / `SpeciesActions.cs`. Not compiled or played yet.



| Species | Wild behaviour | Familiar command (MP) |

|---|---|---|

| Dreamin | 1/2 hypnosis on an adjacent awake target; sleep if rand % luck < 8 | Hypnosis along a line, up to 16 tiles (12) |

| Zu | 1/2 bark on adjacent target; familiar AI turns more passive, otherwise paralysis if rand % luck < 16 | Bark (8) |

| Mandara | 1/16 spins adjacent target; confusion if rand % luck < 40 | Spin (8) |

| Noise | 1/16 magic bind on adjacent familiar with spells (rand % luck < level*4) | Seal Magic (4) |

| Cyclone | 1/8 anorexia on adjacent familiar (rand % luck < 16) | Cure Appetite (4) |

| Blume | 1/4 brainwash adjacent familiar (rand % luck + level/4 >= 48) | none |

| Baloon | 1/16 flies far away when hurt and next to Koh | Fly (16) |

| Saber, Snowman | Break an adjacent rock or ice block, no roll | Break obstacle, or 1.5x strike (4) |

| Weadog | 1/32 throws meat toward Koh when a party familiar has MP < 64 | Throw Meat (32) |

| Volcano | 1/32 creates a normal rock at distance 2 | Create Rock (4) |

| Glacier | 1/4 rolls an ice boulder along a clear line, 2..8 tiles | Ice Boulder (8) |

| U-Boat / Naplass / Garuda | 1/8 dive; 1/32 narcolepsy; 1/16 abduct | unchanged |

| Battnel, Nyuel | Heal themselves when HP is low (DeHeal), no roll | spell list |



Meat (item kind 12, id 6): an actor with MP < 64 walks to meat in its room and eats it, gaining nothing (retail behaviour); feeding it by hand restores 10 MP. Anorexia refuses all food. Confused attacks hit any adjacent unit, own side included; a wild monster that finishes another keeps the XP.



Adaptations/inferences: wild actions use the chosen or an adjacent target instead of the facing tile and are skipped while confused; Zu's native AI byte +1 is mapped to Aggressive > Direct > Support > Follow > Wait (Mix Magic > Follow); ice boulder ignores the native element-affinity mask; spell cues are reused as visuals; most ability messages are new (retail ones: D_800E18F5, D_800E195C).



Still missing: familiar commands for Blume, Manoeva, Barong, Picket, Viper, Naplass, Garuda and the U-Boat Scout command (the earlier Pulunpa entry was wrong: Pulunpa has no native command; Golem, Tyrant, Killer and Stealth now exist, provisional - see the native command table at the end of this file); Manoeva copy presentation. No Weadog MP theft was found in the native files: the previously requested 1/4 MP drain on hit is kept. The Manoeva/Picket duplication exploit stays archived as reference only.



## Diet/source discrepancies



The catalog gives Nyuel/Battnel `likesEggs=3`, whereas the guide lists 50. Preserve extracted data pending native feeding-path verification. Picket `likesAny`, egg feeding, plants beyond herbs and the complete eat-versus-use distinction need a separate audit of item action routing; this change only validates herbs. The guide's fusion example calls Griffon Sleep-proof, contradicting its own trait list (Griffon is Steal-proof); use Dreamin as the Sleep-proof example instead. The original supplied text is unchanged.



## Validation



`Validation/MonsterTraits/Validate.cs` runs only outside Play on inactive isolated objects, without saves. It checks 16 herb recovery/cap cases, 35 bearer/red/blue/dead/bag immunity cases, 10 fusion combinations, protected Garuda targeting and Rust-proof versus control Troll weapon degradation. Output: `Validation/MonsterTraits/result.json`. No live gameplay controlled. Compile and familiar-turn regression results are recorded in HANDOFF/CLAUDE.





Additional owner-supplied references: [Jjukil Fusion FAQ and AD Maths, with searchable index](references/README.md). Archived for consultation; importing these documents does not certify or change runtime mechanics.

## Native overlay findings (2026-12-01, decomp C under `azure-dreams-decomp/src/dungeon`)

Source: `actor/select_creature_action_and_target.c`, `actor/state/roll_actor_flag_once.c`, `monster/{golem,tyrant,killer,stealth}/*`, `actor/spell_resource_ids_g01008.c`. MP: native values are raw units (256 = 1 MP). Implemented 2026-12-01 in `TowerGameController.MonsterSpecials.cs` (wild AI and familiar commands) with the provisional values listed below; the table is the verified spec.

Common rule: `roll_actor_flag_once(actor, N)` rolls once per turn with chance 1/N and sets action-state bit 0x100. Wild AI then sets `action_flags = 0x8009` (action code 9 = the species special) and returns 5. The same code 9 is what a manual species command issues (code 8 = plain attack; for the player side code 8 clears bit 0x8000 of the action state).

| Species | Wild trigger | Special action | MP | Notes |
|---|---|---|---|---|
| Golem | 1/4 per turn; aware of Koh; target 2-8 tiles away on a row/column/diagonal; height difference <= 0x20; clear path | Charged ranged punch: wind-up, sound 0x808, projectile object | 8 (0x800); 2 (0x200) in the arc variant | `monster/golem/advance_multi_stage_actor_effect.c` |
| Tyrant | 1/32 per turn; aware; not already berserk (0x8000) | Berserk strike: sets 0x8000; strike animation 10 ticks instead of 4, sound 0x809 | 8 (0x800) berserk, 1 (0x100) plain attack | message "went berserk." (`went_berserk_message_slot_*`) |
| Killer | 1/64 per turn: sets 0x8000 ("is psyched up."), otherwise clears it | While 0x8000: action 0x17 "lift" attack (jump, slam, "revealed its true power."), attacker Luck forced to 0xFF for the strike and then restored; while not psyched the critical flag is cleared | 16 (0x1000) lift, 1 (0x100) plain | crit roll in `effect/screen/change.c`: luck >> 6 (angry: luck >> 1) against rand & 0x7F |
| Stealth | 1/4 per turn; aware; not already invisible (+0xA6 == 0); floor flag 4 clear | Fades to invisible (colour -0x10 per frame, translucent), +0xA6 = 1 | 8 (0x800) | attack by an invisible Stealth uses a distinct message path in `resolve_attack_damage_and_effects`; plain attack 1 MP; 1/4 spawn invisible |

Not found in the C: how long invisibility lasts, any damage multiplier for berserk or psyched-up (only animation, MP and the Luck/crit-flag changes above), Pulunpa/Blume commands beyond the wild AI already ported, Picket manual command (earlier note that the C has none is corrected in "Unconfirmed special values re-checked" below: the native command menu has two Picket rows).

**Provisional values (owner-approved 2026-12-01, NOT confirmed in the C):** Stealth invisibility lasts until it attacks or takes damage (translucent, alpha 0.3); berserk strike x1.3 damage; psyched-up strike x1.5 damage; Golem rocket punch uses the ice-boulder power formula `((7 + level) * 2 - DEF) / 2` and has no projectile art; Killer's forced-Luck critical is not ported; Tyrant/Killer states last one strike. Familiar commands: Golem Rocket Punch (aim, 8 MP, range 8), Tyrant Berserk (adjacent, 8 MP, x1.3), Killer Psych Up (adjacent, 16 MP, x1.5), Stealth Vanish/Appear (8 MP to vanish, free to appear). Golem's existing MP-doubling in `SpendMonsterMp` applies to its punch.

### Dark Wave mixture cost (resolved)

`create_actor_spell_effect` spends `alternate_spell_mp_costs[spell] << 6` in mixture mode (table at 0x800DD8B4, DUNGEON.BIN file offset 1016148). Spells 46-48 (Dark Wave family) = 32, so 2048 raw = **8 MP**. `MixtureFor` updated from the provisional 4 MP. Table: 2 (spells 1-12), 3 (13-21), 8 (22-24), 2 (25-30), 16 (31-39), 3 (40-42), 16 (43-45), 32 (46-48), 0 (49-51). The chart's Wall/Mirror 0.5 MP is 3 natively (0.75 MP); chart value kept pending owner decision.

## Unconfirmed special values re-checked (TASK-006, 2026-12-06)

Each value flagged above as provisional was re-read against the decomp C (`azure-dreams-decomp/src/dungeon`). The decoded menu text bank is authenticated: the menu cache stream at DUNGEON.BIN 0x4A3014 decodes to 30,096 bytes with SHA-256 `c6bee3b8a7a784a9...`, matching `config/decoded/menu_cache.json`, and the strings below are read from it at `cached_linked_actor_strings` (0x800160B0). Native damage, for every attacker: `prepare_directional_attack` (`effect/screen/change.c`) sets `attack_power` = two random bits + (`current_attack` + `get_clamped_adjusted_value`) * 2, and `resolve_attack_damage_and_effects` (same file) takes `hp_delta = (defense_power - attack_power) / 2`, then adds half of that again when the attacker's critical flag (flags1C bit 0x01000000) is set, so a critical hit is x1.5. No species-specific damage multiplier exists in either function.

| Value | Status | Native evidence | What changes for the remake |
|---|---|---|---|
| Berserk strike x1.3 (Tyrant) | **Not in the C: remove** | `monster/tyrant/try_begin_tyrant_attack.c`: berserk and plain attacks both use accuracy 0x7C and attack bonus 0 and call the same damage resolver. The only differences are that berserk (action-state bit 0x8000) skips `check_entity_interaction_compatibility`, so it attacks any occupied tile including allies, and `advance_tyrant_attack_animation.c` uses a 10-tick animation (4 plain) and spends 0x800 MP (0x100 plain). The menu text is "Go wild" / "Attacks everyone". | Berserk is a targeting change (hits everyone adjacent in front, allies included) and a longer, costlier animation, not x1.3 damage. |
| Psyched-up strike x1.5 (Killer) | **Not in the C: remove** | `monster/killer/begin_killer_attack_action.c`: the lift attack (action 0x17) sets attack bonus 8 and accuracy 0x7E; the plain attack (action 0x11) sets attack bonus 8 and accuracy 0x7C. No damage scaling. The menu text is "Get serious" / "Makes critical hits". | The x1.5 only exists as the critical multiplier below. |
| Killer forced critical | **Corrected: raised critical chance, not forced** | `begin_killer_attack_action` saves Luck in `unk_AC.parts.mode`, sets Luck to 0xFF for the strike, and `advance_killer_jump_attack.c` restores it afterwards. `prepare_directional_attack` rolls a critical when `(Luck >> 6) >= (rand & 0x7F)`, or `(Luck >> 1)` while the actor has the Anger status (ACTOR_ANGRY, 0x1000). At Luck 0xFF that is 3 >= rand & 0x7F, 4 in 128 (3.1%) normally, and always when angry. `begin_killer_attack_action` also clears the critical flag after every non-psyched attack, so a Killer never crits unless psyched up. | Port as: Killer crits only on the psych-up lift attack; chance 4/128 (100% with Anger); critical damage x1.5 as above. |
| Rocket punch power (Golem) | **Corrected: standard attack formula** | `monster/golem/advance_multi_stage_actor_effect.c` and `update_line_effect_toward_target.c` both call `resolve_attack_damage_and_effects(source, ..., distance)`, the same resolver as a melee hit, with the Golem's own attack. `monster/golem` never writes attack bonus, so no punch-specific term exists. The menu text is "A charged punch" / "Delivers a powerful punch". The provisional `((7 + level) * 2 - DEF) / 2` has the same shape as the native `(current_attack * 2 - defense) / 2` only if `current_attack` is `7 + level`, which is not established here. | Use the Golem's attack stat through the shared damage function. The "no projectile art" gap stays: the effect uses `create_randomized_offset_object` and line-effect objects not yet traced to a sprite. |
| Stealth invisibility duration | **Corrected: no timer exists** | The state is the actor byte at +0xA6 (`unk_A4.halves.high`). `monster/stealth/start_actor_reaction_step.c` (callback entry 0x17, `fade_out_stealth`) sets it to 1 and spends 0x800 MP. `perform_stealth_directional_attack.c` (entry 0x11, the plain attack) never writes it, so an invisible Stealth attacks and stays invisible; `resolve_attack_damage_and_effects` has a distinct message path for exactly that case. `advance_selected_motion_and_recover.c` (entry 0x12, the spell action) decrements it when the action ends. `update_entity_callbacks_and_floor.c` clears it and runs a 10-frame fade-in only while floor flag 4 is set. Callback entries 0x11, 0x12 and 0x17 were read from the retail table (DUNGEON.BIN 0xF2C590) as 0x801728C4, 0x80172AA8 and 0x80173BB8, matching the names. | Drop "until it attacks or takes damage". Native rule: invisible until the Stealth casts a spell or the floor flag fires; plain attacks keep it invisible. Unresolved: no damage-triggered reveal was found in the Stealth or damage files; the evidence that would settle it is every write to +0xA6 across the dungeon overlay images, and what floor flag 4 means. |
| Picket manual command | **Corrected: two native commands exist** | The command menu table `cached_linked_actor_action_text` (`dungeon/menu/cache_linked_actor_menu.c`) has two Picket rows. Menu actions 9 and 10 resolve variants 0 and 1 (`create_actor_command_description`, `get_actor_command_hint`). Variant 0: "Steal something" / "Steal an item from enemy". Variant 1: "Throw up" / "Throw up the stolen item". Picket's wild AI (`actor/select_creature_action_and_target.c`, `case MONSTER_PICKET`) issues action code 9 with a 1/2 roll when empty-handed and facing the player. | The "confirmed absent" note was wrong. The remake still lacks both Picket commands (tracked with TASK-002). |

No value above was confirmed as originally provisional. Two (x1.3 and x1.5) are removed as unsupported, three are replaced by the native rule, and the Stealth damage-reveal question stays open with the evidence named.
||||||| 50e4e3373

## Native manual commands, costs and targets (TASK-002, 2026-12-06)

Evidence method: the native command menu table `cached_linked_actor_action_text` (`dungeon/menu/cache_linked_actor_menu.c`; 27 rows plus terminator, stride 12, at VA 0x8002494C in the decoded menu image) was read from the retail DUNGEON.BIN. Both menu-cache streams (0x4A3014 and 0x4A7014) decode to the sizes in `config/decoded/menu_cache.json`, and the first stream matches its registered SHA-256. A row is `{species, variant, name, hint}`: the menu lists the name (`create_actor_command_description`) and shows the hint on the help line (`get_actor_command_hint`). Menu action 9 selects variant 0 and action 10 variant 1, and the same codes appear in `creature->action_flags` as `0x8009` and `0x800A`, which is how both the wild AI (`actor/select_creature_action_and_target.c`) and the player's command issue a species special. Costs are raw `spend_actor_mp` units (256 = 1 MP); a plain attack is 0x100 (1 MP) and tile moves cost 3 to 5 raw units. Rows are verbatim (the game text uses full-width letters; hint typos are the game's own).

Species with no row have no manual command: Hikewne, Kewne, Dragon, Kid, Ifrit, Flame, Grineut, Griffon, Ashra, Arachne, Battnel, Nyuel, Death, Clown, Univern, Unicorn, Metal, Block, Pulunpa, Troll, Kraken, Maximum. Pulunpa's wild action 9 only fires next to Koh while `unk_A4.bytes[3] != 0` and `unk_A8 == 0`, so "Pulunpa command" in the open list below is not a missing command. The last table row repeats Baloon variant 0 with the hint "Takes you to another floor"; the lookup returns the first match, so that hint is unreachable and the Baloon hint is always "Flies and carries you away".

| Species (id) | Native command (variant): name / hint | Native cost, source | Wild trigger and target rule | Remake status |
|---|---|---|---|---|
| Saber (9), Snowman (10) | Break obstacles / Destroys rock mass and ice wall | 4 MP (0x400): `monster/saber/advance_directional_effect_action.c`, `monster/snowman/move_and_shrink_fading_effect.c` | No roll. Adjacent actor is a wall of fire, ice, storm or a rock (`species - MONSTER_WALL_OF_FIRE < 4`). | Confirmed native. The remake adds a 1.5x "Heavy Strike" fallback that the C does not have. |
| Noise (23) | Play the flute / Seals enemy magic | 4 MP: `monster/noise/start_directional_action_and_record_tile.c` | 1/16. Forward neighbor must carry the party-member flag (ACTOR_PARTY_MEMBER, flags14 0x4000) and not be Koh. | Confirmed native. |
| U-Boat (24) | v0 Scout / Scouts and draw the map; v1 Float and sink / Submerges under the floor | 16 MP (0x1000): `monster/u_boat/update_actor_timed_effect_action.c`; moves 1/16 MP (0x10) | Dive (action 10): 1/8, 2 or more tiles from Koh, not already submerged. | Dive and Surface exist. Scout (draw the map) is missing in the remake. |
| Baloon (25) | Fly / Flies and carries you away | 16 MP: `monster/baloon/teleport_baloon.c` | 1/16. Forward neighbor is Koh and `check_scaled_value_threshold` passes (low HP); issues action 0x800A. | Confirmed native. |
| Dreamin (26) | Hypnotism / Puts the enemy to sleep | 12 MP (0xC00): `monster/dreamin/advance_familiar_defeat_sequence.c` | 1/2. Forward neighbor passes `check_entity_interaction_compatibility` and is not asleep. | Confirmed native. The remake's 16-tile line range is not traced here. |
| Blume (27) | Brainwash / Confuse the enemy | 16 MP: `monster/blume/spawn_directional_particles_and_reset_actor.c` | 1/4. One of the two linked party actors within 1 tile, height difference under 0x21, not already brainwashed. | Wild brainwash exists. The manual command is missing in the remake (the earlier "none" was wrong). |
| Volcano (28) | Create a rock / Place an obstacle | 4 MP: `monster/volcano/volcano_actions.c` | 1/32. Koh aware and exactly 2 tiles away, destination tile free. | Wild rock exists (1/6 by design). `TryFamiliarSpeciesAbility` has no Volcano case: uncertain, check in play. |
| Cyclone (29) | Cure anorexia / Cure anorexia | 4 MP: `monster/cyclone/advance_directional_target_action.c` and two more sites | 1/8. Forward neighbor carries the party-member flag, species nonzero (not Koh), not paralyzed. | Confirmed native. |
| Manoeva (30) | v0 Transform / Transforms into object in front; v1 Disguise as ally / Duplicates adjacent familiar | No special `spend_actor_mp` found in `monster/manoeva` (only the plain attack and moves): unresolved. | No selector case. | Only "Revert Form" exists. Both commands are missing or uncertain. |
| Barong (31) | Change item / Change item into another item | 16 MP: `monster/barong/advance_barong_item_replacement.c` | No selector case. | Missing in the remake. |
| Picket (32) | v0 Steal something / Steal an item from enemy; v1 Throw up / Throw up the stolen item | 2 MP (0x200): `monster/picket/update_picket_dash_and_retreat.c`, `show_picket_held_item.c` | 1/2 while empty-handed and facing Koh (action 9). | Missing in the remake. |
| Weadog (34) | Throw feed / Distracts enemy with food | 32 MP (0x2000): `monster/weadog/update_weadog_projectile_attack.c` | 1/32. Aware, in a room, and a party actor has low MP. | Confirmed native. |
| Stealth (35) | Disappear / Makes invisible things visible (sic) | 8 MP (0x800): `monster/stealth/fade_out_stealth.c` | 1/4, aware, not invisible. | Exists; invisibility rules corrected in the TASK-006 section. |
| Viper (36) | Bite / Decreases HP with poison. | Plain attack 1 MP: `monster/viper/update_staged_movement_and_restore_actor.c` | No roll. Walks to the nearest floor egg in its room while not carrying one (`find_nearest_floor_item_in_room(..., 0x12)`). | Wild egg grab exists. The Bite command is missing. |
| Naplass (37) | Sleep / Forces sleep to recover HP | No special spend found in `monster/naplass` (only the move cost): unresolved. | 1/32, action 9, no target check. | The remake treats it as involuntary only: the native menu has a command, so it is missing. |
| Zu (38) | Bark loudly / Freezes the enemy with fear | 8 MP: `monster/zu/update_zu_movement.c` | 1/2. Compatible forward neighbor, not paralyzed. | Confirmed native. |
| Mandara (39) | Spin / Confuses the enemy | 8 MP: `monster/mandara/cast_mandara_spin_spell.c` | 1/16. Compatible forward neighbor, not confused. | Confirmed native. |
| Killer (40) | Get serious / Makes critical hits | 16 MP: `monster/killer/advance_killer_jump_attack.c` | 1/64 toggles the psyched state. | Exists; values corrected in the TASK-006 section. |
| Garuda (41) | Abduct / Warps with a life-form in front | Only 0x100 spends found (`update_garuda_paired_move.c`, `complete_garuda_attack_animation.c`): 1 MP is likely, unresolved. | 1/16. A linked party actor within 1 tile, height difference under 0x21, not abduct-proof (0x20000). | The remake keeps abduct hostile-only: the native menu has a command, so it is missing. |
| Glacier (42) | Create an ice / Produces ice to crush the enemy | 8 MP (0x800): `monster/glacier/update_action_and_check_forward_tile.c` | 1/4. Aware, aligned with Koh, 2 to 8 tiles, clear path. | Confirmed native. |
| Tyrant (43) | Go wild / Attacks everyone | 8 MP berserk, 1 MP plain: `monster/tyrant/advance_tyrant_attack_animation.c` | 1/32, aware, not already berserk. | Exists; values corrected in the TASK-006 section. |
| Golem (44) | A charged punch / Delivers a powerful punch | 8 MP (0x800), 2 MP arc variant: `monster/golem/advance_multi_stage_actor_effect.c` | 1/4, aware, 2 to 8 tiles on a line, clear path. | Exists; damage corrected in the TASK-006 section. |

Open items from the earlier list: Pulunpa has no command; Blume, Manoeva, Barong, Picket, Viper, Naplass, Garuda and the U-Boat Scout command are missing in the remake; Manoeva, Naplass and Garuda costs stay unresolved (the evidence that would settle each is the MP spend in that species' action-9 and action-10 callbacks, found by dumping the species' callback table from DUNGEON.BIN the way the Stealth table was read in the TASK-006 section).

### Where the familiar manual commands live in the remake

All in the `TowerGameController` partial class under `Assets/AzureDreams/Scripts/`. Read these before searching the decomp; the C is only needed for a rule the table above does not already give.

- `TowerGameController.SpeciesActions.cs`: `HasSpeciesCommand` (which species show a command), `SpeciesCommandLabel` (the menu text) and the wild species AI.
- `TowerGameController.SpeciesAbilities.cs`: `TryFamiliarSpeciesAbility` (the per-species dispatch for the player's command), `IsDirectionalSpecies`, `QueueSpeciesAbility(caster, view, direction, mp, sound, casting, effect)` (spends `mp * 256` raw units, plays the gesture and queues the effect), `QueueBrainwash` (Blume, already 16 MP) and `InflictByLuck` (the `rand % luck < limit` status pattern used by Zu and Mandara).
- `TowerGameController.InventoryMenu.cs`: `ManualOrder` (one `Species` entry per familiar; two native commands for one species need a design decision).
- `TowerGameController.EnemyTheft.cs`: wild Picket theft; `_enemyStolenItems` maps a thief to the item it carries, which is the "carrying a stolen item" test for Throw up.
- `TowerGameController.MonsterTraits.cs`: `QueueViperAttackDown` and `ResolveViperAttackDowns`, the ATK-lowering Viper hit with the 0x4000 guard.
- Pattern to copy: the Viper Bite commit `7118659e3` (`git show 7118659e3`) touches only the three dispatch methods above plus `Assets/Tests/Editor/ViperBiteTests.cs`.

### Noise Spell-proof versus MAGIC_BIND (resolved)

`engine/entity/apply_entity_effects.c` (lines 143 to 148) maps the derived effect bit 0x40000000 to `ACTOR_RESIST_MAGIC_BIND` (flags14 0x80) and clears the active `ACTOR_MAGIC_BOUND`. The same function installs separate resistance bits for confusion, sleep, blindness, paralysis and poison, each from its own derived bit. So Spell-proof is magic-bind resistance only, not resistance to every enemy spell. No other reader of 0x40000000 exists in the decomp.

### Viper 16384 (resolved)

Bit 0x4000 is read by `check_entity_flag_4000` (`dungeon/actor`). For a party-member actor (flags14 0x4000) it passes if either of the two linked party actors has the bit; for anyone else it tests the actor's own bit. Its only consumer found is `roll_actor_stack_split`, which a Viper hit calls with chance 0x10: when not protected and `rand % luck < 16`, the target's `current_attack` drops by 1 (never below 1) and sound 0x615 plays. So 0x4000 is the immunity, party-shared; the attack effect belongs to the Viper's own hit and is not inherited with the trait. The menu hint says "Decreases HP with poison", which does not match this code (no HP or poison effect is applied here); the code is authoritative.

### Nyuel and Battnel eggs: guide 50 versus catalog 3 (resolved)

Feeding runs through `feed_actor_restore_mp` (`dungeon/actor`), whose mode gives 0, +3, +50 or +100 MP (meat gives +10 in the medium mode). The mode is a two-bit selector from `entity_action_selectors[species]` (VA 0x800DDE84, DUNGEON.BIN offset 0xF8724, one halfword per species): `feed_egg_to_monster` uses bits 2 and 3, herbs and status items use bits 6 and 7, and general items use bits 0 and 1. Species 13 (Battnel) and 14 (Nyuel) both hold 0x0384: eggs are mode 1 (+3 MP) and herbs mode 2 (+50 MP). The catalog (`likesEggs` 3, `likesVegetation` 50) is therefore the native data; the guide's 50 is the herb value. All 57 species rows of `unit_progression.json` match this table for eggs, herbs and general items with no mismatch. The owner rule that any herb fully restores Nyuel's MP is unchanged by this.
