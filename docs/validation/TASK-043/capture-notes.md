# TASK-043 fusion glow capture (WebGL dev exports 043 and 043b)

Date: 2026-12-08. Builds: `task build:dev TAG=043` and `TAG=043b` from main plus temporary, uncommitted harness code (`dbg_fusion`, `dbg_scale`, `dbg_cameras`, `dbg_renderers`), since deleted. Sprite-sheet state: the working tree held the upstream re-exported monster payloads and no `localbak` copies, the same state as TASK-044.

## Staging

- Flow: `new_game`, `enter_tower`, `invulnerable`, teleport to cell (6,6), wait for the tower arrival to settle, `art` set to classic or reimagined, then `dbg_fusion {"red":"Kewne","blue":"Troll","reversal":bool}`.
- `dbg_fusion` spawns the blue Troll collar ally beside the player, builds the fusion preview and starts the unmodified `PresentFamiliarFusion` coroutine.
- `dbg_scale 0.12` to `0.2` slows `Time.timeScale` so screenshot latency can catch each state; `dbg_scale 1` restores it.
- Reversal: `_trapReversalUntil` set to turn count plus 21, the same value the trap sets. The 180 degree camera roll and `CameraFacingSprite.ScreenRoll` were active in the frames.

## Result

- Glow layer: the glow camera (overlay, layer 29, clear Depth only) draws both familiars lit over the darkened floor while Koh and floor enemies stay dark. The halo, ring lights, light trails and burst render additively over everything.
- Monster depth: the merged Kewne draws in front of Koh with the expected overlap, upright and under Reversal, in Classic and Reimagined. No sprite vanished into the floor and no sorting inversion was seen. The actor depth slope change did not produce a visible defect in the fusion presentation.

## Observation, not a depth defect

During the fade (state 9) the Troll fades to black while the surviving Kewne stays fully lit. The fade tints both red and blue sprites in the code path, but the Kewne frames show no dimming. Retail may halve both. Not confirmed as a regression: it would need a build from before commit 2ba66855. Raised with the user; no fix chosen.

## Limits

- The survivor is always a Kewne (a Kewne red always survives, priority 2). Staging a Pulunpa red replacing the existing Kewne stalled twice with no start log and was not diagnosed. A non-Kewne survivor was not captured.
- Troll appears with an Enemy palette in the staging (the temporary bag entry), which is a staging artifact.
- Reimagined without Reversal missed the ring and halo frames; Reimagined with Reversal and Classic both with and without Reversal cover those states.
- Frames are screenshots of a slowed run; no side-by-side with retail or a pre-change build was taken.
