# TASK-054.08: Glacier boulder damage

The retail call at `../azure-dreams-decomp/src/dungeon/monster/glacier/update_pushing_effect.c:288` passes base power 7, the boulder owner's level as the power bonus, and element mask 10 (Water with the item-record trigger suppressed). The calculation in `src/dungeon/effect/screen/change.c:740–845` includes shield defense and shield affinity. Frog halves defense, Wind Protect quarters Water power before affinity, and nonnegative HP deltas become −1. For a level 9 Glacier against 10 defense, the expected HP losses are 11 (neutral), 27 (Fire), and 7 (Wind).

## Managed spell routine

`ilspycmd -t AzureDreams.Core.Combat Assets/Plugins/AzureDreams.Core.dll` confirmed the signature `ResolveSpellDamage(ActorRecord caster, ActorRecord target, int basePower, int bonus, int attackerElements, int targetElements, int casterLevel)`. DLL SHA-256: `7402345396c86c526a2caf5ae7ac5b60072c25046029a93e65949c7d90334f7c`. The final argument is used only for `bonus == 255`, when it supplies `clamp(4 * casterLevel, 0, 99)`. In a normal boulder hit the owner level is already the fourth argument, so passing it again as the last argument has no effect. The DLL also omits elemental protection from this method and resolves Fire before Wind for a Water hit when both target bits are set. Retail evaluates both bits independently, so Glacier calculates this hit directly and shares the existing projectile hit dispatch with Golem.

## EditMode

- The [initial pre-fix capture](editmode-red.xml) records the Fire and Wind regressions: both took 11 damage instead of 27 and 7. Two additional failures in that initial run used draft fixture expectations; the final fixtures exercise the real friendly-versus-wild push path and the retail shield calculation.
- The subsequent draft failed Wind Protect with 31 HP damage instead of 3; it incorrectly went through the normal tower spell path.
- `task test TAG=task-054.08-final`: 685 total, 683 passed, 0 failed, 2 expected inconclusive audio import tests. All nine Glacier and shared-projectile cases passed. No C# compiler warnings were reported in the profile log or test Editor log. The test CLI's nonzero exit is expected with the two inconclusive tests; the XML reports `Passed`.
- Full results are in `Logs/editmode-task-054.08-final.xml` (SHA-256 `f9843a1cd1db154ce18881e0e113a61231199e14351d5a8c5321c516b1a338fd`). No gameplay was driven in Editor Play mode.

## WebGL

`task build:dev TAG=task-054.08` succeeded with zero `warning CS` lines. The build ran on loopback port 52510 in a throwaway headless Chrome session. A level 9 Glacier spawned at `[31, 55]` on floor 1. On the first wait turn, it rolled the ice boulder, pushed Koh from `[31, 58]` to `[31, 59]`, and dealt 14 HP (16 to 2). The [screenshot](glacier-hit.png) shows both battle messages, and the [harness capture](webgl-harness.txt) records the coordinates, HP change, and cues `80A`, `808`, and `80B`. Fire and Wind damage are verified by EditMode.
