---
id: TASK-054.08
title: Use the retail spell damage formula for the Glacier ice boulder
status: Done
assignee:
  - Assistant
created_date: '2026-12-11 21:04'
updated_date: '2026-12-12 09:18'
labels:
  - upstream-review
  - tower
  - monsters
  - combat
dependencies: []
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
  - docs/validation/TASK-054.08/README.md
modified_files:
  - Assets/AzureDreams/Scripts/TowerGameController.SpeciesAbilities.cs
  - Assets/Tests/Editor/IceBoulderTests.cs
  - Assets/Tests/Editor/IceBoulderTests.cs.meta
  - docs/validation/TASK-054.08/README.md
  - docs/validation/TASK-054.08/editmode-red.xml
  - docs/validation/TASK-054.08/glacier-hit.png
  - docs/validation/TASK-054.08/webgl-harness.txt
parent_task_id: TASK-054
priority: medium
ordinal: 96600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
AZDR's Glacier boulder damage (SpeciesAbilities.cs:663-681) is (7 + level) * 2 - defense with no element; its comment says the affinity is not ported. Retail pushes the first actor in the boulder's path and, when the pushed actor is blocked, calls apply_attack_power_and_element_effects(victim, 7, owner->level, 10, owner->facing, owner|0xA0000000, 2) (../azure-dreams-decomp/src/dungeon/glacier/update_pushing_effect.c:288; upstream's cited glacier/update_moving_item_effect.c does not exist). The formula (effect/screen/change.c:740-830): power = (7 + level) * 2; defense is current defense plus the shield bonus, halved for Frog, minimum 1; element mask 10 is Water (Fire 1, Water 2, Wind 4) plus bit 8, which skips the item-record trigger; affinity is +1 against a Fire target and -1 against a Wind target; a positive affinity doubles the power, a negative one becomes power + ((-power + 3) >> 2); damage = (defense - power) / 2, forced to -1 if not negative. AZDR's push-then-hit flow already matches. Upstream's hunk calls Combat.ResolveSpellDamage with caster.Level as an unexplained last argument; Combat lives in a DLL, so check the signature before copying.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 The boulder damage uses the retail spell formula with the Water element and the Fire and Wind affinities
- [x] #2 Damage is forced to -1 when the formula result is not negative
- [x] #3 The Combat.ResolveSpellDamage signature and the extra level argument are understood before use
- [x] #4 EditMode tests cover a neutral, a Fire and a Wind target
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Write failing tests for the three target types with known level and defense. 2. Inspect the Combat API for the spell damage entry point. 3. Replace the formula at SpeciesAbilities.cs:663-681. 4. Run the EditMode suite; no Play mode.

Approved by Lance: delegate as one isolated worktree from main. Provision the existing local Core DLL and provide read-only access to the verified retail source paths. Demonstrate the affinity regression with EditMode tests, verify the DLL signature and parameter semantics, preserve the push flow and minimum damage, and independently rerun verification before presenting the local commit. Keep integration separate pending owner authorization.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Orchestration preflight: no task dependencies are declared. The clean main baseline was 6d720a1e8. Retail source files are available at ../azure-dreams-decomp/src/dungeon/monster/glacier/update_pushing_effect.c and ../azure-dreams-decomp/src/dungeon/effect/screen/change.c. AzureDreams.Core.dll exists in the main checkout and is gitignored; provision it for the isolated worktree. The existing boulder code already divides by two and enforces minimum damage; regression coverage should preserve that while adding retail Water affinity. Awaiting approval of the isolated execution plan.

Approved plan launched from 6d720a1e8 on task-054.08 in /Users/lance/git/azdr.task-054.08. Restored the locked asset bundle and confirmed the Core DLL digest matched the main checkout. The gnhf script-default Pi model passed smoke testing; worker PID 90631, log Logs/task-054.08-agent.log, 3-hour bound. Independent review pending worker completion.

At Lance's request, restarted Pi in the same session and worktree after identifying inherited Honcho variables still pointed at retired mf. New run explicitly points HONCHO_BASE and HONCHO_MCP at tr100; the rendered Pi MCP config already had the correct URL. Original worker exited before relaunch. New gnhf PID 73921; log Logs/task-054.08-agent-restart.log; original deadline preserved.

Pi watchdog stopped the resumed worker before a commit. Independent review verified the two retail source sites and disassembled the locked Core DLL. The worker draft called SpellOrImpactDamage and applied unrelated spell interactions; corrected the calculation locally while preserving hit dispatch and the Golem guard. Full EditMode run: 685 tests, 683 passed, zero failures, two expected inconclusive audio tests, and no compiler warnings in the inspected logs. All nine focused cases passed. CLI Web-Dev build for isolated visual check is running.

Web-Dev CLI build succeeded with no C# warnings. Independent headless Chrome run served over throwaway loopback port 52510 and reproduced the boulder push from [31,58] to [31,59] and a 14 HP hit (16 to 2); screenshot and harness capture saved in the task evidence directory. Local worktree is clean at 4d65c3b86. Integration awaits separate owner authorization.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Apply the retail Water boulder formula, including Fire/Wind affinity, Wind Protect, defense and the one-HP minimum, while preserving the existing projectile hit path. Verified the DLL's final casterLevel parameter is only read for a 255 bonus and documented why the boulder does not use the general spell routine. EditMode: 683 passed, zero failed, two expected inconclusive. The CLI-built Web-Dev export independently reproduced a one-tile push and 14 HP loss in a throwaway Chrome session. Commit 4d65c3b86 on task-054.08.
<!-- SECTION:FINAL_SUMMARY:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
