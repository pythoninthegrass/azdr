---
id: TASK-029
title: Replace the provisional monster special values with the native rules
status: To Do
assignee: []
created_date: '2026-12-07T00:42:00Z'
updated_date: '2026-12-16T23:08:27Z'
labels:
  - tower
  - monsters
  - combat
dependencies:
  - TASK-006
references:
  - docs/Monsters-Familiars.md
  - Assets/AzureDreams/Scripts/TowerGameController.MonsterSpecials.cs
priority: medium
ordinal: 39600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-006 found that the values owner-approved on 2026-12-01 are not in the decomp (docs/Monsters-Familiars.md, 'Native rules in force'). Port the native rules: Tyrant berserk is a timed state whose strike hits any occupant of the tile in front, allies included, at 8 MP, with no damage multiplier; Killer's psych-up lift attack sets Luck to 0xFF for the strike (crit chance 4/128, certain with Anger), the Killer never crits when not psyched up, and a crit is x1.5; Golem's punch uses the shared damage function with the Golem's attack; Stealth invisibility has no timer and is ended only by the monster-reveal flag (attacks, damage and spells do not reveal it).
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Tyrant berserk, Killer psych-up, Golem punch and Stealth follow the native rules in the TASK-006 section, and the x1.3 and x1.5 multipliers are gone
- [x] #2 EditMode tests cover the Killer crit chance with and without Anger, the Tyrant target rule, and the Stealth reveal rule
- [x] #3 The Stealth damage-reveal question is either traced (every write to actor byte +0xA6 across the dungeon overlay images, and the meaning of floor flag 4) or kept as a documented deviation
- [x] #4 docs/Monsters-Familiars.md no longer lists the old provisional values as in force
- [x] #5 Stealth follows the corrected rule in the 2026-12-11 notes: visible when the monster-reveal flag is set, no re-vanish while it is set, and neither attacks, damage nor spells reveal it
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-11, from the TASK-054 review (docs/validation/TASK-054/dispositions.md). Decomp findings below were read in the C by a reviewer; the DUNGEON.BIN overlays were not scanned, so AC #3 is only traced for the decompiled C. TYRANT: the wild trigger is select_creature_action_and_target.c:594-612 (roll_actor_flag_once 1/32, action_state_flags & 0x100, player aware, not already berserk; action_flags 0x8009). Action 9 goes to action 0x17 (advance_tyrant_hop_sequence, two 8-step hops, sound 0x51C at phases 0 and 4), and at phase 7 (lines 109-112) it sets action_state_flags |= 0x8000 and status slot 0x1A with duration (rand & 7) + 8; entering costs no MP. Berserk is action_state_flags bit 0x8000, not action_flags. try_begin_tyrant_attack.c: berserk skips check_entity_interaction_compatibility, so any occupant of the single tile in front is hit, allies included; accuracy 0x7C, bonus 0, no damage multiplier; strike sound 0x809. advance_tyrant_attack_animation.c:30-70: 10 ticks berserk versus 4 plain, 8 MP (0x800) versus 1 MP (0x100) per strike. It ends when the status timer expires (end_status_effect_message.c:233-242, case 25 clears 0x8000), at MP 0 (tyrant/update_dungeon_actor_behavior.c:65) and on level change. Upstream's _berserkActors set clears only per floor and never expires, so do not copy it. AZDR changes: MonsterSpecials.cs:13 BerserkNum/Den 13/10 to 1/1, MonsterSpecials.cs:70 per-strike 1/32 multiplier replaced by a timed berserk state, an enter action near SpeciesActions.cs:100 and the command at SpeciesAbilities.cs:147. STEALTH: owner approved porting the reveal rule on 2026-12-11. dungeon_floor_flags & 4 is FLOOR_MONSTERS_VISIBLE, set when the monster-reveal items finish their map markers (item/apply_monster_location_reveal_item.c:49, menu/update_map_marker_reveal.c about 55-66) and cleared only at floor start (level/setup.c:124). Actor byte +0xA6 is 1 when invisible: set by start_actor_reaction_step.c:39 (action 0x17, sound 0x811, 8 MP through fade_out_stealth.c) and at spawn when rand & 3 == 0 (spawn_stealth_slot_a.c:71-87). Wild selection (select_creature_action_and_target.c:709-723) needs the 1/4 roll, awareness, +0xA6 == 0 and flag 4 clear. stealth/update_entity_callbacks_and_floor.c:83-91: flag 4 set and +0xA6 != 0 makes it visible with a 10-frame fade-in; the minimap hides an invisible Stealth unless flag 4 is set. The only writes to +0xA6 are those, so attacks, damage and spells do not reveal a Stealth. CORRECTION: this task's description and docs/Monsters-Familiars.md:85 say it ends when it casts a spell; stealth/advance_selected_motion_and_recover.c:130 decrements the player record's shared counter (primary_actor_record->unk_A4.high), not a Stealth flag. AZDR changes: MonsterSpecials.cs:39-41 and 80-82 (RevealActor on a wild attack), Movement.cs:1361 (reveal on damage), SpeciesActions.cs:96 (add !_seeMonsters), MonsterSpecials.cs:44-48 (spawn); SpeciesAbilities.cs:162 (familiar Appear) is a design choice, not retail. The per-turn nature of the 1/32 and 1/4 rolls is tracked in TASK-054.09.

2026-12-16, TASK-029 session (single checkout, one species per commit: Golem 94bef751, Killer 67b32b73, Tyrant 7a702c0e, Stealth 96ada115; docs f6b43907; evidence 81aebbed in docs/validation/TASK-029/). Not parallelized: all four species edit MonsterSpecials.cs and Tyrant and Stealth also edit SpeciesActions.cs and Movement.cs, a worktree lacks gitignored data and needs its own Unity import, and task test spawns its own Editor.

Re-derived in this session: the decomp C for Tyrant (select_creature_action_and_target.c:594-612, advance_tyrant_hop_sequence.c phase 7, try_begin_tyrant_attack.c, advance_tyrant_attack_animation.c, update_dungeon_actor_behavior.c MP 0 branch, end_status_effect_message.c case 25), Killer (begin_killer_attack_action.c luck 0xFF and accuracy 0x7E, advance_killer_jump_attack.c luck restore, select_creature_action_and_target.c:672 once-per-turn 0x40 roll), Golem (shared resolver calls) and Stealth (select_creature_action_and_target.c:709-723, update_entity_callbacks_and_floor.c:82-91). The cited AZDR lines had shifted; the Tyrant and Stealth edit points were located again by search. EditMode: 768 total, 766 passed, 0 failed, 2 Inconclusive. Not re-derived: the Killer crit formula (Luck >> 6 versus rand & 0x7F) and the x1.5 crit, which live in AzureDreams.Core.dll and the docs, and DUNGEON.BIN overlays.

Findings: (1) RollSpeciesAiOnce was used only by Picket and Manoeva, so TASK-054.09 did not cover the Tyrant 1/32, Killer 1/64 and Stealth 1/4 rolls; those three now use it. The Golem 1/4 roll still calls RollSpawnRange directly. (2) Killer psych-up is a per-turn roll (0x8000 is set or cleared by each turn's roll), so the existing one-strike model matches. (3) The Atrocious talent added a flat 10 percent crit to a Killer; it is now skipped for Killers. (4) Berserk in retail also flips side flags and the palette (end_status_effect_message.c case 25 restores ACTOR_PLAYER_SIDE and clut); not ported or traced. (5) The 10-tick berserk animation and the Golem projectile art are not ported. (6) A familiar Tyrant Berserk command is now a plain 8 MP strike with no berserk state. (7) AC #3: the C has more writers of +0xA6 than the 2026-12-11 note says (begin_actor_attack.c:24 and begin_front_tile_attack.c:69 zero it in the player command path; Mandara, Cyclone and effects reuse the halfword as a timer). Overlays not scanned; see docs/validation/TASK-029/README.md.

Live: Stealth stayed ghosted while attacking and being hit (two turns, screenshots). Tyrant berserk was not reproduced live because the harness seed command applies to the next floor built; it is covered by EditMode only. No end-to-end EditMode test of a berserk strike on an ally: the fixture floor has no rooms, so the front-tile rule is pinned through TryBerserkFront instead.

Definition of Done #1 says exactly the 13-item main baseline; main has 0 failed tests and 2 expected Inconclusive audio-import tests, so the wording should change to zero failures.

2026-12-16, follow-up after the owner's decisions (1 A keep Appear, 2 B scan overlays, 3 B real familiar berserk, 4 A leave Anger as is). Commit 3fc3636f: the familiar Tyrant Berserk command now starts the same timed state at no MP with no aim, and a berserk familiar strikes whoever stands in front (Koh and monsters included) for 8 MP; FamiliarBerserkTests, 5 tests, full run 773 total, 771 passed, 0 failed, 2 Inconclusive. Not run live. Retail side effect not ported: berserk end (end_status_effect_message.c case 25) restores ACTOR_PLAYER_SIDE from action_state_flags 0x4000 and the palette, which suggests retail berserk also flips the actor's side; the begin handler was not traced.

AC #3 scan (details in docs/Monsters-Familiars.md and docs/validation/TASK-029/README.md): DUNGEON.BIN scanned for stores at actor offsets 0xA4 to 0xA7; the nine in the Stealth overlay all map to known sites, the Stealth callback table (0xF2C590) never reaches the generic writers, and prepare_actor_directional_action writes the ring anchor (player). AC #3 is checked on the strength of that plus the documented limits: no per-instruction base-register proof for the other stores and the resident dungeon module's file offset was not located. Uncheck it if that is not enough.
<!-- SECTION:NOTES:END -->
