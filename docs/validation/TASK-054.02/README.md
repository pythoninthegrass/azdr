# TASK-054.02: Crack and Upheaval

## Retail trace

Sources: NTSC-U `DUNGEON/DUNGEON.BIN`, decomp revision [`84b16975`](https://github.com/thingstuffs/azure-dreams-decomp/tree/84b169752c5a1ffbb84de425c7c9df5a04977b12), and the [upstream comparison](https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77) (terrain changes in `d54da88f`). The line numbers below match that decomp revision.

- **Dispatch and direction.** `src/dungeon/level/target_action_dispatch_g00342.c:60–83` indexes `floor_trap_effect_handlers` by the trap handler ID. `ledger/evidence/adrando_map.json` identifies Crack as ID 15 and Upheaval as ID 16. The extracted NTSC-U handler table begins at file offset `0xF9B48` (VRAM `0x800DF2A8`). Reading from `0xF9B84` gives little-endian words `800ce6f0 800ce69c` (slots 15 and 16, respectively; `xxd -g4 -e -s 0xf9b84 -l 8 DUNGEON.BIN`). `config/names.tsv` maps those addresses to `check_linked_entity_or_global_override` and `check_trap_record_or_global_override`. The callers pass `reverse_offset = 1` and `0`, respectively (`src/dungeon/effect/trap.c:1727–1753`). `get_surface_height_at_coordinates.c:8–19` returns the negated grid value for an occupied tile; thus subtracting the offset from the stored value moves the surface down and adding it moves the surface up. **Crack lowers; Upheaval raises.**
- **Footprint and lock.** `create_dual_grid_trap_effect` (`trap.c:1653–1724`) stores the grid at `(center_x - 2, center_y - 2)`, saves 25 base values and calls `random_dungeon_range_16(1, 3)` separately for each target before shifting it left by 5. The RNG helper uses inclusive bounds (`src/dungeon/system/util.c:1080–1096`). Both callers return success without allocating a second effect while either bit in `0xC0000000` is set.
- **Lifecycle and hold.** `floor_trap_update_address` and `update_long_lived_trap_effect` both map to `0x800CE028` in `config/names.tsv`. The callback (`trap.c:1455–1630`) moves each cell toward its target over `0x20` callbacks, adjusts ground items and marks actors for height refresh, then snaps to the targets. State 1 decrements the `0x10` delay only on callbacks where `g_dungeon_status.flags & 0x10` is set. The same gate appears in `src/dungeon/effect/screen/menu.c:2018–2034`; writers include `player/motion/try_move_player.c:160` and the trap dispatch itself at `target_action_dispatch_g00342.c:72` (`|= 0x812`). `player/update_player_and_actor_turns.c:244` clears `0x10` and `0x20` at the start of its pass; at lines 260–284 it consumes a separate bit (`0x02`) under idle conditions and increments the floor's turn counter. This establishes 16 action-gated callback ticks without establishing a one-for-one relationship to completed turns. The callback then restores over `0x20` callbacks, snaps all original values back, clears the active flag, and removes the object. Motion plays `0x818` every eight ticks.
- **AZDR adaptations.** AZDR uses its existing 20 completed turns after the triggering turn, immediate mesh updates at start and restore, and the bundled `818x4` cue. Walls, out-of-bounds cells and the elevator remain fixed. A floor change discards the patch. The existing Terraform equipment effect can update a cell's saved height so that its permanent raise survives restoration. Upstream used the same wall and elevator exclusions but changed the hold to 16 turns.

## Reproduction

From the repository root, build the baseline from `002ef35c` and the fixed export from the task implementation. Run the corresponding harness command after each build succeeds:

```sh
task build:dev TAG=054.02-baseline
PYTHONPATH=tools mise exec -- uv run --no-sync python docs/validation/TASK-054.02/reproduce.py 054.02-baseline

task build:dev TAG=054.02
PYTHONPATH=tools mise exec -- uv run --no-sync python docs/validation/TASK-054.02/reproduce.py 054.02
```

The script serves each export on a free loopback port, launches its own headless Chrome profile, and closes both at the end. It starts a new generated-layout run, seeds the dungeon RNG with `173`, goes to floor 4, clears enemies, and probes two open, separate 5×5 patches centered at `(21, 28)` and `(53, 56)`. `place_trap` arms each trap and `RightArrow` steps Koh onto it from the west. During the Crack hold it steps onto Upheaval. It then waits using `T`, steps onto a fresh Upheaval after restoration, and waits again. Finally it leaves floor 4 with Crack active and checks that Upheaval can fire after returning to the seeded floor.

`cells.json` records each probe as `[x, z, Koh world Y]`. Teleporting to a cell samples its surface plus Koh's constant foot offset without advancing a turn or springing a trap; the step records capture Koh's position before those probes. If a monster spawns on a probe cell during a wait, the script clears enemies and retries the sample. Each height step is `0.5` world units. The screenshots use the same Koh cell and camera setup for each trap's before/active/restored comparison.

## WebGL results

The [baseline run](baseline/cells.json) recorded Crack at `(21, 28)` and Upheaval at `(53, 56)`. Crack lowered five cells by one step; Upheaval raised another five by one step while Crack was still down. This reproduced both the narrow cross and the missing lockout. Both crosses eventually restored all their original heights. The baseline build succeeded with the Web-Dev profile and zero `warning CS` lines. Its gameplay code came from `002ef35c`; the worktree had task notes during that build. The [console excerpt](baseline/console.txt) includes the trap activation and floor movement cues.

The [fixed run](fixed/cells.json) sampled the same 50 cells. Each trap changed exactly its 25 cells, with all three magnitudes represented. Both restorations returned all 50 samples to their original values. Koh's world Y at Crack's center went `-1.45 → -2.45 → -1.45`; at Upheaval's center it went `-0.95 → 0.05 → -0.95`. The recorded position immediately after each triggering step already matched the changed height, before any teleport probes. EditMode also verified the ground-item view moves by the corresponding tile delta and returns to its original position.

| Trap | Baseline | Fixed | Fixed cells changed by 1 / 2 / 3 steps |
| --- | --- | --- | --- |
| Crack `(21, 28)` | [Before](baseline/crack-before.png) · [Active](baseline/crack-active.png) · [Restored](baseline/crack-restored.png) | [Before](fixed/crack-before.png) · [Active](fixed/crack-active.png) · [Restored](fixed/crack-restored.png) | 10 / 9 / 6 lowered |
| Upheaval `(53, 56)` | [Before](baseline/upheaval-before.png) · [Active](baseline/upheaval-active.png) · [Restored](baseline/upheaval-restored.png) | [Before](fixed/upheaval-before.png) · [Active](fixed/upheaval-active.png) · [Restored](fixed/upheaval-restored.png) | 4 / 10 / 11 raised |

The second step onto a trap appears as `reason=null-cue` in the [fixed console excerpt](fixed/console.txt), with no new rumble on that step. The [blocked Upheaval capture](fixed/upheaval-during-crack.png) and the corresponding probes show that Upheaval stayed flat and Crack's patch was unchanged. The [baseline capture at the same point](baseline/upheaval-during-crack.png) shows the second patch rising. Upheaval worked again after Crack restored and [after leaving floor 4 with Crack active and returning](fixed/upheaval-after-floor-rebuild.png). Both browser runs showed one resource 404 and completed the terrain checks. Both used isolated headless Chrome; no gameplay ran in Editor Play mode.

`task build:dev TAG=054.02` finished successfully with the Web-Dev profile and zero `warning CS` lines. The baseline and fixed build logs report the same two preexisting duplicate assembly hint paths (`system.componentmodel.composition` and `system.runtime.interopservices.windowsruntime`).

## EditMode

[`editmode-red.xml`](editmode-red.xml) is `task test TAG=054.02-red-clean -- --filter TerrainTrapTests`, run before the gameplay change. Five of seven cases fail for the expected reasons: missing corner cells, missing independent rolls in both directions, and changed heights after a second activation in both directions. The original restoration and floor cleanup cases pass. The first red run also exposed a test-only material teardown error; the saved red run includes the fixture cleanup correction.

[`editmode-full.xml`](editmode-full.xml) is `task test TAG=054.02-full` after the change: **689 total, 687 passed, 0 failed, 2 inconclusive**; all seven terrain cases passed. The two inconclusive cases are the existing audio-import checks (`AudioCliffs_Exist_InExpectedFolders` and `AudioClips_ImportSettings_AreWebGLCompatible`), which account for the Unity test process exit code 2. The profile activation and test runner logs have zero `warning CS` lines.
