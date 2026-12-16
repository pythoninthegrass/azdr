# TASK-011.03 checklist

Dev export `Build/WebGL-dev-011.03` (log `Logs/webgl-dev-011.03.log`, zero `warning CS` lines), driven through azdr-mcp in an isolated headless session on 2026-12-10. Never Editor Play, never the owner browser profile. Screenshots are named `<UTC timestamp>-<label>.png`; `run-log.md` is the dated narrative of every step. Scope agreed with Lance: full run in Classic, key moments in Redesigned. Audio is not observable headless (agreed: marked not observed). The "3 original lines" of AC2 could not be mapped to anything in the script (agreed: unmapped).

Status values: observed, not observed, defective (possible).

## AC1: both scenes play end to end

| Item | Art | Status | Evidence |
| --- | --- | --- | --- |
| Floor 31 apparition, 14 of 14 `Say` lines, then control returns | Classic | observed | `*f31-classic-*.png`, `run-log.md` |
| Floor 31 apparition, first and mid and late pages, scene ends and control returns | Redesigned | observed | `*f31-redesigned-vision-*.png` |
| Floor 40 Introduction unskipped: Kewne approach, fusion, flashback, seal break, control returns | Classic | observed | `*f40-classic-*.png`, `run-log.md` |
| Floor 40 Introduction unskipped | Redesigned | observed | `*f40-redesigned-kewne-approach.png` to `*f40-redesigned-after-intro.png` |
| Rescue scene unskipped through the choice and the homecoming | Classic | observed | `*f40-classic-rescue-*.png`, `*f40-classic-forgive-*.png`, `*f40-classic-homecoming-1.png` |
| Rescue scene unskipped through the choice and the homecoming | Redesigned | observed | `*f40-redesigned-rescue-*.png`, `*f40-redesigned-never-*.png`, `*f40-redesigned-homecoming.png` |
| Victory branch (kill Beldo outright, remake-only script) | both | not observed | not run; not part of the task ACs, cited only from `docs/validation/TASK-040.06/redesigned-05-victory-prompt.png` |

## AC2: lines, pictures, voices, SFX

| Item | Status | Evidence |
| --- | --- | --- |
| 14 floor 31 lines | observed (Classic 14 of 14, Redesigned partial) | as AC1 |
| "3 original lines" | not observed: unmapped. Neither the task, `docs/Story-Events.md` nor `TowerGameController.BeldoScript.cs` identifies them | none |
| 18 sepia flashback pictures | observed in Classic (all 18, in script order 0 1 2 3 2 4 5 16 6 7 8 9 10 17 6 11 12 13 14 15). Redesigned: several pictures (Guy kick, Beldo arms raised, tower, rune circle, Beldo portraits) | `*f40-classic-*.png`, `*f40-redesigned-intro-c.png` to `*-intro-h.png` |
| 6 voices | started per `audio_log` (2026-12-16, Classic): Voice1 to Voice4 in the Introduction, Voice5 and Voice6 in the Rescue, no `skip`. Audibility not proven | `audio-rerun.md` |
| SFX 601 / 602 / 605 | started per `audio_log` (2026-12-16, Classic): 601 once, 602 three times, 605 once, no `skip`. Audibility not proven | `audio-rerun.md` |

## AC3: seal, egg, blink, duel sprites

| Item | Art | Status | Evidence |
| --- | --- | --- | --- |
| Seal circle alignment | both | not observed: the camera follows Koh, who must stay within the 8-cell trigger radius (y 45 or less) and the seal is at cell 32,32, outside the frame during the cutscene. After the break the seal is gone | `*f40-classic-arena-seal-view.png`, `*f40-redesigned-duel-view.png` |
| Egg ground icon height | both | not observed, same reason | same |
| Planted sword (Redesigned only) | Redesigned | not observed, same reason | same |
| Blink with sound 0x818 | both | sound: 11 `start` events for cue 818 in the Classic Introduction (`audio-rerun.md`); the visual window is still not observed | `audio-rerun.md` |
| Duel sprites, Beldo human and arm and sword forms | Classic | defective (possible): in the duel Beldo is a large teal swirling gourd-shaped mesh, not the retail combat-bank sprite. During the first Introduction pages a retail Beldo sprite shows behind the dialog, then the gourd takes its place | `*f40-classic-duel-beldo-view*.png`, `*f40-classic-rescue-start.png` |
| Duel sprites | Redesigned | defective (possible): same gourd mesh | `*f40-redesigned-duel-view.png`, `*f40-redesigned-rescue-start.png` |
| Floor 31 apparition sprite | both | defective (possible): same gourd mesh behind the portrait | `*f31-classic-*.png`, `*f31-redesigned-vision-*.png` |

The gourd also appears in `docs/validation/TASK-040.06/classic-03-rescue-prompt.png` and `docs/validation/TASK-040.02/webgl-redesigned/20261208T151001-B-near-seal.png`, so it predates this build. The console shows `Can't add component because class 'SphereCollider' doesn't exist!` three times in WebGL; `SphereCollider` is a physics module component that WebGL may have stripped. Whether it is the cause of the mesh is not established. No fix attempted.

## AC4: Forgive and Never complete

| Path | Art | Status | Evidence |
| --- | --- | --- | --- |
| Forgive: Kewne "Koh!", rainy town, Koh house homecoming (Weedy line), state `area Town, interior Interior_01_koh_house_1` | Classic | observed | `*f40-classic-forgive-*.png`, `*f40-classic-homecoming-1.png` |
| Never: Kewne "Of course. I'm sorry... Good-bye.", rainy town, homecoming; state `area Town` | Redesigned | observed | `*f40-redesigned-never-*.png`, `*f40-redesigned-homecoming.png` |
| Never: Kewne gone from the party and the hut afterward | both | not observed | none |
| Rewards granted at return | both | not observed (HUD gold shows 0G; not inspected further) | none |

## Observed versus taken from earlier notes

Everything marked observed above comes from this session's screenshots. Cited from earlier tasks and not re-observed: the Victory branch screenshots (TASK-040.06), Classic Never branch (TASK-040.06 `classic-07-never-branch-prompt-returns.png`).
