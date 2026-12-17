# TASK-011.03 visual re-run (2026-12-17)

Build: `Build/WebGL-dev-011.03b` (`task build:dev TAG=011.03b`, revision `d26a9fa8`, clean tree, `Logs/webgl-dev-011.03b.log` reports `Build Finished, Result: Success` and zero `warning CS` lines). Driven headless through azdr-mcp on a throwaway port, never Editor Play. Two isolated sessions: Redesigned art first, then a fresh boot in Classic art, each `new_game`, `enter_tower {"generated": false}`, `art`, `invulnerable`. Screenshots are the `20261217T*` PNGs in this folder. The build includes the TASK-053 fix (8972fe0d, e9c2e4a2).

## Camera and seal observation

The 2026-12-10 note that the cutscene camera stays on Koh was wrong. `FrameBeldoScene` focuses the camera on Beldo for the whole Introduction (`TowerGameController.BeldoArena.cs`), and `BeldoBreakSeal` pans it halfway to the seal. At the first Introduction page Koh stands at cell 32,44, Beldo is at 32,37 and the raised seal platform at 32,32 is in frame with the circle, egg and planted sword. The break itself lasts a few seconds, so three back-to-back `screenshot` calls issued right after the `E` that leaves the "Break this spell!" page caught it in both art modes.

## Results

| Item | Art | Observation | Evidence |
| --- | --- | --- | --- |
| Seal circle alignment | Redesigned | circle is centered on the platform top and inside its edges; glow pulses between pages | `f40-redesigned-intro-start`, `f40-redesigned-fusion`, `f40-redesigned-break-spell-page` |
| Seal circle alignment | Classic | same: centered on the platform, yellow circle fully within the platform | `f40-classic-intro-start`, `f40-classic-fusion`, `f40-classic-blood-is-yours` |
| Egg height | Redesigned | egg hangs directly above the planted sword hilt, lower tip just above the hilt | `f40-redesigned-intro-start` |
| Egg height | Classic | egg hangs above the hilt; the retail icon is larger and its top reaches the HUD strip at this camera | `f40-classic-intro-start` |
| Planted sword | both | sword stands in the circle center before the break and is gone after it | break a, b, c frames in both modes |
| Seal break sequence | Redesigned | break a: circle fading, sword ghosted, camera panned toward the seal; break b: circle and sword gone, egg left; break c: camera back on Beldo, egg remains | `f40-redesigned-break-a`, `-b`, `-c` |
| Seal break sequence | Classic | break a: Beldo turned toward the seal, circle bright, sword gone; break b: circle and sword gone, egg left; break c: camera back | `f40-classic-break-a`, `-b`, `-c` |
| Blink sound 0x818 | both | `audio_log` cue 818: 11 `start` events in each mode, then cue 819 once (Redesigned). Start lines only, audibility not proven | audio_log |
| Visual of the sword blink | both | only the fade of the circle and the disappearance of the sword were caught; a distinct per-blink flicker was not isolated in three frames | break a, b, c |
| Fusion with Kewne | both | the fusion moment (window empties, Kewne absorbed) was not caught; the fused state was: Beldo carries Kewne's blue and gold arm | `f40-redesigned-duel-beldo-view`, `f40-classic-fusion` |
| Sword summon pose | both | not isolated; Beldo turns toward the seal in `f40-classic-break-a` | `f40-classic-break-a` |
| Arm plus sword (duel form) | both | blue-haired Beldo, fused arm with a thin dark blade rising from it | `f40-*-duel-beldo-view`, `f40-*-rescue-a` |
| Idle laugh | Redesigned | two frames seconds apart show slight head motion; a laugh pose is not identified | `f40-redesigned-duel-beldo-view`, `f40-redesigned-duel-beldo-idle2` |
| Rescue separation | both | arm gone, Beldo in human form, Koh knocked down | `f40-redesigned-rescue-c`, `f40-classic-rescue-separation` |
| Rescue sword strike | both | Kewne with Guy's sword, Koh rises and strikes Beldo | `f40-redesigned-rescue-d`, `-e`, `f40-classic-rescue-strike` |
| Beldo in-world sprite, floor 40 duel | both | retail blue-haired sprite, not the teal gourd mesh | `f40-*-duel-beldo-view` |
| Beldo apparition, floor 31 | Redesigned | green armored retail sprite with blade arms, HD portrait; gone after the scene | `f31-redesigned-line01`, `f31-redesigned-after-vision` |
| Beldo apparition, floor 31 | Classic | blue hair visible behind Koh (Koh's back occludes most of it), no gourd; gone after the scene | `f31-classic-line01`, `f31-classic-after-vision` |

## Floor 31 lines, Redesigned

All 14 `Say` lines observed in order, one screenshot each (`f31-redesigned-line01` through `-line14`), compared with `BeldoScript.cs` lines 28 to 41. After line 14 one more `E` closed the scene and Koh was controllable (`f31-redesigned-after-vision`). The stairs command returned 53,25 and the teleport cell was 53,24 (Classic session: stairs 11,53, teleport 11,52).

## Console

Both sessions: `[error] Can't add component because class 'SphereCollider' doesn't exist!` three times. TASK-053 attributes them to the spherical demo item markers on floor 1. The one `404 (File not found)` line appeared in the Redesigned session only. No other errors.

## Not observed

- The first Introduction pages ("Well done...", "[?????]", "this guy is a part of me!") were not screenshotted in this session; they were advanced past before the first screenshot.
- The 18 pictures were not screenshotted in this session.
- Audibility of anything.
- The fusion moment, the sword-summon pose and the idle laugh as distinct animation frames.
