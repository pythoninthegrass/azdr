---
id: TASK-054.06
title: Align the Manoeva copy rule with the decomp
status: Done
assignee:
  - pythoninthegrass
created_date: '2026-12-11T21:04:00Z'
updated_date: '2026-12-16T15:47:35Z'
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
  - docs/validation/TASK-054.06/README.md
parent_task_id: TASK-054
priority: medium
ordinal: 94600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Retail check_forward_target (../azure-dreams-decomp/src/dungeon/actor/select_creature_action_and_target.c:1131-1180) is reached only when choose_best_eligible_entry found no target (so !_speciesHasEngageTarget is right). It examines the facing tile only, with no roll and no sight check: mode 0 copies a monster there whose species is 1..45 and not Manoeva, otherwise checks the item on the tile; mode 1 uses items only; mode 2 never copies. The mode is set at spawn for hostile Manoeva (monster/manoeva/spawn_manoeva.c:70-80) from the spawn-table level byte (spawn_floor_monster_from_table.c:92): below 10 gives mode 2, 10 to 19 mode 1, 20 and up mode 0. It is skipped when flags14 & 0x20000000 (meaning unknown). Upstream's ManoevaDisguiseTier (Level < 10 ? 0 : Level < 20 ? 1 : 2, defined in upstream SpeciesActions.cs) maps onto the modes, but it should use the spawn level stored at spawn, not the live Level. Upstream's 1/16 roll for allied Manoeva in FamiliarOrders.cs:535 has no support in the C and is an inference. AZDR changes: SpeciesActions.cs:107-108 (drop the sight check and the 1/16 roll and use !hasEngageTarget, with _speciesHasEngageTarget set in Floor.cs before TryEnemySpeciesAction), :146 (replace ManoevaCanDisguise with the tier), :152-175 (scan the facing tile only, not all of BellSteps, and read the item on that tile), and FamiliarOrders.cs:535.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 A hostile Manoeva copies only from the facing tile, and only when it has no engage target
- [x] #2 The copy mode follows the spawn-time level tiers (below 10 none, 10 to 19 items, 20 and up monsters and items)
- [x] #3 The allied Manoeva behavior is either left as is or marked as an inference
- [x] #4 EditMode tests cover each mode and the facing-tile restriction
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
1. Add EditMode tests that spawn Manoeva through SpawnManagedCreature and commit a real tower turn. Cover threshold edges, facing and fallback, engage-target precedence, the raw flags14 exclusion, and live level changes. Run the fixture red before changing production code.
2. Carry the resolved spawn-table/override level in CreatureState from enemy creation. Both floor builders initialize it; lift/drop transfers the full state, and checkpoint loading rebuilds the floor rather than deserializing wild actors.
3. In Movement.cs, pass the existing target-selection result to the enemy species dispatch. In SpeciesActions.cs, use the actor's heading and spawn level for the hostile copy branch. Keep the allied scan and roll unchanged and describe them only as fork behavior.
4. Run the full EditMode suite and recompile. Build Web-Dev and exercise the scenarios the isolated harness can set up, capture evidence, and document unresolved checks before local commits.

5. With approval, add a Web-Dev-only command that selects an exact hostile Manoeva cell, ORs only raw Flags14 0x20000000, and returns before/after words without taking a turn. Drive the command contract red first, then verify the controller mutation and refusals in EditMode. Run the full EditMode suite and recompile before building a fresh Web-Dev export. Compare bit-clear and bit-set copies on the same protected setup, capture evidence, close the session, and finish DoD #3 only if both runs prove the exclusion.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Verified decomp: spawn_entry[1] becomes entity_spawn_variant_code before calling the factory; spawn_manoeva stores mode 2/1/0 at 10 and 20. Normal engage-target selection returns before the fallback. The fork exposes the correct word as ActorRecord.Flags14 (distinct from the poison mask in StatusFlags); it tracks current disguises in _manoevaDisguised rather than creating the replacement actor that gets the raw bit in spawn_manoeva_from_record.c. No semantic name for the bit is established.

Red run: Logs/editmode-t05406-red.xml executed all 15 cases; 14 assertion failures exposed the old floor gate, RNG/sight, scan, engage and flag behavior. Implemented explicit hasEngageTarget from Movement.cs (the actual dispatch in this fork), facing-only selection, and spawn-level state initialized from the same input as stats. Allied copy retains the original floor gate, roll, scan and item lookup.

Focused green: 15/15. Full EditMode: 727 total, 725 passed, zero failed, two expected audio-import inconclusive. task recompile reported zero errors and zero warnings. Web-Dev verification remains in progress.

Implementation and tests committed locally as 6dffa9f8. Remaining gate: isolated Web-Dev validation and evidence; no Editor Play mode was used.

Web-Dev t05406 built successfully, without new compiler warnings. The isolated headless run confirmed all three spawn tiers, the front-tile item fallback, off-heading rejection, engage-target precedence, and copy-mode retention when Malicious Bell raised level 9→10 and 19→20. Evidence and reproduction steps: docs/validation/TASK-054.06/README.md (9fddd079).

Leave DoD #3 open and TASK-054.06 In Progress: the existing harness cannot set Flags14 0x20000000 on a hostile unit, and simultaneous monster/item priority on the same tile was not staged through the harness (spawn avoids item cells). Both cases passed EditMode.

Live same-tile priority verified in the isolated Web-Dev t05406 export: discarded a Gold Sword at [31,55], then let Pulunpa walk there from [32,56]. Teleport to the previously walkable tile was refused after Pulunpa arrived, and the pre-turn screenshot shows Pulunpa and the sword together. From sacred [32,54] with Kewne in the bag, an empty swing triggered level-20 Manoeva at [31,54] to copy Pulunpa while the sword remained visible. Captures and reproduction steps: docs/validation/TASK-054.06/README.md. The browser session was closed.

DoD #3 remains open for the raw ActorRecord.Flags14 & 0x20000000 exclusion. Existing spawn has no raw flag input or readback. The fork records disguises independently, and the existing item-effect writer is restricted to party familiars. No gameplay or harness path was found that sets the bit on a hostile Manoeva. A Web-Dev-only fixture that sets and reports that raw bit on a selected hostile Manoeva needs approval; no code was changed.

Repeated the same-tile check on the fresh CLI build `task build:dev TAG=t05406-priority` (zero C# warnings). Level 20 copied Pulunpa; after a floor rebuild, the same setup with a level-19 spawn disguised as the item. The level-19 control confirms the sword remained a valid target even while Pulunpa occupied its tile. The fresh isolated session was closed. Only the raw flag live check remains open.

Owner approved the narrow Web-Dev fixture for the remaining raw-bit check.

Harness command TDD: Logs/editmode-t05406-flags-red.xml recorded three expected failures (unknown command). Logs/editmode-t05406-flags-green.xml recorded 5 passed, zero failed, including the controller tests for the exact raw change, no turn advance, and refusals.

Harness fixture and tests committed as c700ee6e. Full task test TAG=t05406-flags-full: 730 passed, zero failed, two expected audio-import inconclusives (Logs/editmode-t05406-flags-full.xml). task recompile reported zero errors and warnings (Logs/recompile-t05406-flags.log).

Sleep checkpoint: the fixture is committed and all EditMode/recompile checks are complete. Started `task build:dev TAG=t05406-flags`; it was still running at the checkpoint, and no browser session was opened. On resume, confirm build success before using the export. Run matched level-20 Web-Dev cases from sacred [32,54] with Manoeva at [31,54], an eligible front target at [31,55], and seed 8 before the evaluation turn. Set the bit only in the second run and capture the before/after raw word and HUD results. DoD #3 remains open.

Final live check passed on CLI export `task build:dev TAG=t05406-flags` (zero C# warnings). With the bit clear, level-20 Manoeva copied facing Pulunpa. On the matched floor after setting only 0x20000000 (raw 0x00004000 → 0x20004000), the consumed turn produced no copy; the fixture also refused Pulunpa's cell. The isolated headless session was closed. Evidence: docs/validation/TASK-054.06/README.md (b8c83c4a).
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Align hostile Manoeva copy with the retail spawn-level tiers, facing tile, engage-target precedence, monster-before-item priority, and raw Flags14 exclusion while preserving allied behavior. The full EditMode run had 730 passes, zero failures, and two expected audio-import inconclusives; recompile reported zero errors and warnings. Isolated CLI-built WebGL runs verified the copy rules, including same-tile priority and the matched raw-bit comparison. Evidence is in docs/validation/TASK-054.06/README.md.
<!-- SECTION:FINAL_SUMMARY:END -->
