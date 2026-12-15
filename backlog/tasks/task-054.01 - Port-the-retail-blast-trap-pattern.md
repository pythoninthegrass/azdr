---
id: TASK-054.01
title: Port the retail blast trap pattern
status: Done
assignee: []
created_date: '2026-12-11T21:04:00Z'
updated_date: '2026-12-15T18:02:34Z'
labels:
  - upstream-review
  - tower
  - combat
dependencies:
  - TASK-057
  - TASK-014.01
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
parent_task_id: TASK-054
priority: medium
ordinal: 89600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
AZDR's ExplodeTrap (TowerGameController.Traps.cs:446-471) hits a five-tile cross for a flat 10 through DamageFromTrap, using the victim's level and skipping walls. Retail create_five_part_target_effect (../azure-dreams-decomp/src/dungeon/effect/trap.c:592-642, per-tick callback advance_trap_effect_and_process_collisions at trap.c:367-399, sound 0x817) hits the center at power 12 and then sends four cardinal arms of 8 tiles each at power 6 (element 9), one tile per tick starting one tile out, with no wall stop. The level used for every hit is dungeon_actor_ring_anchor->level, the player's level (level/setup.c:276). Each affected tile also clears its floor object (subtype 7 through take_map_item_slot, anything else zeroed) and zeroes any ground item. Upstream matches this pattern: TowerGameController.Traps.cs (ExplodeTrap, BombTrapCells, DamageFromBomb, DestroyBombedObjects) and TowerGameController.TrapEffects.cs (PresentBlastTrap) in the upstream range, commit d54da88f. Unverified: whether the power argument of apply_attack_power_and_element_effects is base power or final damage, and the meaning of element 9. The helpers SpellOrImpactDamage (ItemEffects.cs:1013), RecordTowerHazard (Movement.cs:1373), RemoveTrapAt (TowerItemTrapManager.cs:470) and PresentBlastTrap (TrapEffects.cs:69) exist.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 The blast affects the center plus four cardinal arms of 8 tiles (33 cells) and does not stop at walls
- [x] #2 Center damage uses power 12 and each arm tile power 6, with the player's level for every hit
- [x] #3 Floor objects (traps through RemoveTrapAt) and ground items on each affected tile are cleared
- [x] #4 The unverified power semantics are resolved against the decomp or recorded as a documented deviation
- [x] #5 EditMode tests cover the cell set, the per-tile power and level, and the clearing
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
1. Write a failing EditMode test for the blast cell set (center plus 4 arms of 8) and the per-tile power and level. 2. Read apply_attack_power_and_element_effects to resolve how power maps to damage. 3. Replace the cross in ExplodeTrap with the five-part pattern and clear objects and items per tile. 4. Update PresentBlastTrap to animate the arms. 5. Run the EditMode suite; no Play mode.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Read: ../azure-dreams-decomp/src/dungeon/effect/trap.c create_five_part_target_effect (592-642) and advance_trap_effect_and_process_collisions (367-399), config/names.tsv dir_step_x and dir_step_y, include/shared/dungeon_item_entries.h (floor_objects holds traps, kind 0x15, and monsters waiting to spawn, kind 0x13), src/dungeon/level/find_entry_at_tile_coordinates.c, and src/dungeon/effect/screen/change.c apply_attack_power_and_element_effects (740-930) with try_trigger_target_record_effect.

Damage semantics established: the signature is (target, base_power, power_bonus, elements, hit_angle, source, hit_kind), so the trap call (12 or 6, player level, 9, ...) gives power = (base + level) * 2, not a final damage. Defense is current defense plus the shield bonus (halved for Frog, minimum 1); damage = (power - defense) / 2, forced to at least 1. Element 9 is Fire (bit 1) plus bit 8, which only skips try_trigger_target_record_effect, and the trap passes a null source so bit 8 has no effect. Fire against a Wind target doubles the power (positive affinity is not quartered, a retail bug the decomp notes) and against a Water target subtracts a quarter. SpellOrImpactDamage (ItemEffects.cs:1013) through Combat.ResolveSpellDamage already implements this: BlastTrapTests checks a neutral target, a Wind and a Water target and the minimum of 1 numerically, so no damage-system change was needed. The only change is that DamageFromTrap takes an optional level and element (the blast passes the player level and Element.Fire).

Implemented: TowerGameController.BlastTrap.cs (BlastTrapPattern, BlastTrapHits, ResolveBlastTrap, ClearTrapAt); ExplodeTrap now calls ResolveBlastTrap; PresentBlastTrap draws the same cells. TrapCross stays for the terrain traps (TASK-054.02).

Deviations from retail: (1) all 33 cells resolve at once, where retail moves each arm one tile per tick; (2) the center tile also clears its ground item, floor marker and loot (the previous AZDR behavior), which retail does not; the sprung trap at the center is kept, as retail only clears arm tiles; (3) retail floor objects also include monsters waiting to spawn, which have no AZDR equivalent and are not cleared; (4) every victim on a cell is hit (player, familiar, enemy, thrown egg), where retail hits the first object found near the tile height; (5) the visual draws the same 33 cells at once (up to 198 puffs in Classic, 33 particle bursts in Reimagined) with no per-tick sweep, and it also covers cells over walls.

Verification: BlastTrapTests 13 of 13 pass (red run first: 12 of 12 failed on the missing methods). task recompile: 0 errors, 0 warnings. The unfiltered suite is NOT green: 12 tests fail, but the same 12 fail on clean HEAD (598 tests, 12 failed, 2 inconclusive) and the set is identical with this change (AssetModeTests 2, BeldoKewneApproachTests 1, EnglishOnlyDataTests 9; missing Reimagined art without a restored bundle, and Portuguese keys in town data). Evidence is in docs/validation/TASK-054.01/. Each Unity run deleted about 520 tracked .meta files (no restored bundle); they were restored with git checkout after every run.

Not verified: the visual check. The harness command catalog cannot place a trap (trap_list and trap_info only describe them). The in-game debug trap picker (Num 2, DebugItems.cs) could place a disarmed Bomb trap, but it needs a rearm flow through the game UI and I did not attempt it; no task build:dev export was made. An owner confirmation session is needed: step on a Bomb trap with enemies, items and a trap on the arms, and check the five-part burst, the hit sound and the clearing. Also unverified: timing against retail arm ticks, and the Damage Guard status behavior (shown damage 0 but hp_delta still applied in retail).

Visual check attempt (2026-12-11): built `task build:dev TAG=blast` (exit 0, no warning CS lines) and drove it through the harness to floor 1, but the Num 2 debug trap picker cannot be opened in a WebGL build: `DebugKeyboard` (`TowerGameController.cs:1737`) is `Application.isEditor ? Keyboard.current : null`, so all numpad debug shortcuts are dead outside the Editor. The `key` command with `Numpad2` (3 and 15 frames) had no effect. No blast was triggered and no visual pass is claimed. Evidence: `docs/validation/TASK-054.01/picker-not-opened-webgl.png` and the README section. Options for a confirmation: an owner session, or a harness command that places a trap (a change to `tools/azdr_harness` and `IHarnessGame`, not yet requested).

Visual check (2026-12-11): the Num 2 picker could not be driven in a WebGL export (DebugKeyboard is editor-only), so a place_trap harness command was added test-first (feat(harness): add place_trap command; DebugTrapPlacementTests and TowerCommandsTests.PlaceTrap_*). A Web-Dev export was driven in the harness's headless profile: stepping onto an armed Bomb gave 'Koh took 12 damage from a Bomb trap', 'Kewne took 5 damage from a Bomb trap' for a Kewne on an arm tile, the burst covered the center and four arms including the wall-block column, the arm ground items and a second trap vanished, an off-pattern item stayed and the sprung Bomb stayed. Evidence: docs/validation/TASK-054.01/ (blast2-*.png, blast3-*.png, blast-run-state.txt, README.md). Not observed: the hit sound (nothing is logged), a full 8-tile arm (the floor 1 map is 10 by 10; the length is covered by BlastTrapTests) and arm-tick timing. Bundle restore needed 382 stale local art files moved to ~/edits/orig/azdr-bundle-20261211/; after it the unfiltered suite has 0 failed (611 tests at the blast commits, 623 with place_trap; 2 expected inconclusive audio tests), so the earlier 12 failures came from the missing bundle.

Reopened (2026-12-11): the Bomb trap hit sound (PlayTrapSound("601")) was never observed, so the task cannot close on the visual check alone. It now depends on TASK-057 (harness audio logging, to show the cue was requested and started) and TASK-014.01 (the listen pass, for what only a person can judge). Close it once the Bomb hit sound is cited from an audio_log excerpt and heard, then re-set Done.

Audio check (2026-12-15): closes the hit-sound gap. Built `Build/WebGL-dev-054.01-audio` from 89d1b2c1 (Web-Dev profile, exit 0, no warnings, no .meta churn) and drove it in the isolated azdr-harness headless session: new_game → enter_tower → kill all → hp 16 → teleport [5,6] → place_trap bomb [5,5] → key Down. The console shows cue=817 (blast) then cue=601 (PlayTrapSound("601")) request→start (clip=Sfx/Retail/Trap601 len=0.511)→end with no skip, i.e. the hit is requested, resolved, started and finished. tools/audio_levels.py on the shipped files: Trap601 peak 0.76 rms 0.17 (0.508s), Trap817 peak 1.26 rms 0.16 (3.382s), both non-silent, durations match the log len=. Owner listened on this build and confirmed the hit is correct. Evidence: docs/validation/TASK-054.01/bomb-hit-audio.txt and bomb-hit-run.json, README audio section. The log proves the cue started, not that it is audible or correct; the correctness is the owner confirmation. Remaining unverified items are unchanged documented deviations: full 8-tile arm length live (floor 1 is 10x10, covered by BlastTrapTests), retail per-tick arm timing (all 33 cells resolve at once), and the Damage Guard interaction.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Ported the retail Bomb trap blast: center at power 12 plus four 8-tile arms at power 6, the player's level, Fire element, no wall stop, and arm-tile traps and ground items cleared; the sprung center trap stays. BlastTrapTests cover the cell set, power, level and clearing (13 of 13); the unfiltered suite is green with a restored bundle (0 failed, 2 expected inconclusive) and recompile reports 0 warnings. Verified visually in a Web-Dev export through a new place_trap harness command. Verified the hit sound in a Web-Dev export (Build/WebGL-dev-054.01-audio): the Bomb step logs cue=601 (PlayTrapSound("601")) request→start (len=0.511)→end with no skip, the shipped clip is non-silent (peak 0.76), and the owner confirmed by ear on this build; excerpt in docs/validation/TASK-054.01/bomb-hit-audio.txt. Remaining open items are documented deviations, not blockers: retail per-tick arm timing (all 33 cells resolve at once here), the full 8-tile arm in a live 10x10 floor (covered by BlastTrapTests), and the Damage Guard status interaction.
<!-- SECTION:FINAL_SUMMARY:END -->
