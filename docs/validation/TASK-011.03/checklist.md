# TASK-011.03 checklist

Dev export `Build/WebGL-dev-011.03` (log `Logs/webgl-dev-011.03.log`, zero `warning CS` lines), driven through azdr-mcp in an isolated headless session on 2026-12-10. Never Editor Play, never the owner browser profile. Screenshots are named `<UTC timestamp>-<label>.png`; `run-log.md` is the dated narrative of every step. Scope agreed with Lance: full run in Classic, key moments in Redesigned. Audio is not observable headless (agreed: marked not observed). The "3 original lines" of AC2 were mapped on 2026-12-17 by inference (see AC2). A second run on 2026-12-17 (`visual-rerun-2026-12-17.md`, build `WebGL-dev-011.03b`) supersedes the 2026-12-10 AC3 findings for the camera and the Beldo sprite; the rows below say which date each observation comes from.

Status values: observed, not observed, defective (possible).

## AC1: both scenes play end to end

| Item | Art | Status | Evidence |
| --- | --- | --- | --- |
| Floor 31 apparition, 14 of 14 `Say` lines, then control returns | Classic | observed | `*f31-classic-*.png`, `run-log.md` |
| Floor 31 apparition, first and mid and late pages, scene ends and control returns | Redesigned | observed 2026-12-10 (partial); all 14 lines and control returning observed 2026-12-17 | `*f31-redesigned-vision-*.png`, `20261217T*f31-redesigned-line*.png`, `20261217T*f31-redesigned-after-vision.png` |
| Floor 40 Introduction unskipped: Kewne approach, fusion, flashback, seal break, control returns | Classic | observed | `*f40-classic-*.png`, `run-log.md` |
| Floor 40 Introduction unskipped | Redesigned | observed | `*f40-redesigned-kewne-approach.png` to `*f40-redesigned-after-intro.png` |
| Rescue scene unskipped through the choice and the homecoming | Classic | observed | `*f40-classic-rescue-*.png`, `*f40-classic-forgive-*.png`, `*f40-classic-homecoming-1.png` |
| Rescue scene unskipped through the choice and the homecoming | Redesigned | observed | `*f40-redesigned-rescue-*.png`, `*f40-redesigned-never-*.png`, `*f40-redesigned-homecoming.png` |
| Victory branch (kill Beldo outright, remake-only script) | both | not observed | not run; not part of the task ACs, cited only from `docs/validation/TASK-040.06/redesigned-05-victory-prompt.png` |

## AC2: lines, pictures, voices, SFX

| Item | Status | Evidence |
| --- | --- | --- |
| 14 floor 31 lines | observed: Classic 14 of 14 (2026-12-10), Redesigned 14 of 14, one screenshot per line, text matches `BeldoScript.cs` 28 to 41 (2026-12-17) | `20261217T*f31-redesigned-line01..14.png` |
| "3 original lines" | mapped by inference, owner confirmation pending: `docs/development.md` (2026-12-01, "40F: 3 opening lines that were missing") says the floor 40 Introduction gained 3 opening lines, which are the first three pages at `BeldoScript.cs` 65 to 67 ("Well done...", Koh "[?????]", "...this guy is a part of me!"). Classic observed 2026-12-10 (relayed, not re-screenshotted 2026-12-17); Redesigned not screenshotted | `run-log.md`, `*f40-classic-intro-p1..p3.png` |
| 18 sepia flashback pictures | observed in Classic (all 18, in script order 0 1 2 3 2 4 5 16 6 7 8 9 10 17 6 11 12 13 14 15). Redesigned: several pictures (Guy kick, Beldo arms raised, tower, rune circle, Beldo portraits) | `*f40-classic-*.png`, `*f40-redesigned-intro-c.png` to `*-intro-h.png` |
| 6 voices | started per `audio_log` (2026-12-16, Classic): Voice1 to Voice4 in the Introduction, Voice5 and Voice6 in the Rescue, no `skip`. Audibility not proven | `audio-rerun.md` |
| SFX 601 / 602 / 605 | started per `audio_log` (2026-12-16, Classic): 601 once, 602 three times, 605 once, no `skip`. Audibility not proven | `audio-rerun.md` |

## AC3: seal, egg, blink, duel sprites

| Item | Art | Status | Evidence |
| --- | --- | --- | --- |
| Seal circle alignment | both | observed 2026-12-17: the camera focuses on Beldo, not Koh (the 2026-12-10 note was wrong), and the circle is centered on the platform in both modes. Alignment is judged against the platform only, not against retail frames | `20261217T*f40-*-intro-start.png`, `*-fusion.png`, `*-blood-is-yours.png` |
| Egg ground icon height | both | observed 2026-12-17: egg hangs above the planted sword hilt in both modes; Classic icon is larger and reaches the HUD strip at the intro camera. Not compared with retail frames | `20261217T*f40-*-intro-start.png` |
| Planted sword | both | observed 2026-12-17 in both modes (the Classic run shows it too): stands in the circle center, gone after the break | `20261217T*f40-*-intro-start.png`, `*-break-a..c.png` |
| Blink with sound 0x818 | both | sound: 11 `start` events for cue 818 in Classic (2026-12-16 and 2026-12-17) and in Redesigned (2026-12-17). Visual: the break was caught in three frames per mode (circle fades, sword disappears, egg stays); a distinct per-blink flicker was not isolated | `audio-rerun.md`, `visual-rerun-2026-12-17.md`, `20261217T*f40-*-break-a..c.png` |
| Duel sprites, Beldo human and arm and sword forms | Classic | 2026-12-10: gourd mesh (defect, fixed by TASK-053). 2026-12-17 on `011.03b`: retail blue-haired sprite with the fused arm in the duel, human form after the separation. Fusion moment, sword-summon pose and idle laugh not isolated as frames | `20261217T*f40-classic-*.png` |
| Duel sprites | Redesigned | 2026-12-10: gourd mesh. 2026-12-17 on `011.03b`: same retail sprite as Classic, fused arm, human form after separation, Rescue strike seen. Fusion moment, sword-summon pose and idle laugh not isolated | `20261217T*f40-redesigned-*.png` |
| Floor 31 apparition sprite | both | 2026-12-10: gourd mesh. 2026-12-17: Redesigned shows a green armored retail sprite with blade arms; Classic shows blue hair behind Koh (mostly occluded by Koh), no gourd | `20261217T*f31-*.png` |

The gourd was fixed by TASK-053 (8972fe0d, e9c2e4a2) and is not present on `011.03b`. The 2026-12-10 evidence is kept as the before state. The gourd also appeared in `docs/validation/TASK-040.06/classic-03-rescue-prompt.png` and `docs/validation/TASK-040.02/webgl-redesigned/20261208T151001-B-near-seal.png`, so it predates the 2026-12-10 build. The console still shows `Can't add component because class 'SphereCollider' doesn't exist!` three times in WebGL; TASK-053 attributes them to the spherical demo item markers on floor 1, not to Beldo.

## AC4: Forgive and Never complete

| Path | Art | Status | Evidence |
| --- | --- | --- | --- |
| Forgive: Kewne "Koh!", rainy town, Koh house homecoming (Weedy line), state `area Town, interior Interior_01_koh_house_1` | Classic | observed | `*f40-classic-forgive-*.png`, `*f40-classic-homecoming-1.png` |
| Never: Kewne "Of course. I'm sorry... Good-bye.", rainy town, homecoming; state `area Town` | Redesigned | observed | `*f40-redesigned-never-*.png`, `*f40-redesigned-homecoming.png` |
| Never: Kewne gone from the party and the hut afterward | both | not observed | none |
| Rewards granted at return | both | not observed (HUD gold shows 0G; not inspected further) | none |

## Observed versus taken from earlier notes

Everything marked observed above comes from this session's screenshots. Cited from earlier tasks and not re-observed: the Victory branch screenshots (TASK-040.06), Classic Never branch (TASK-040.06 `classic-07-never-branch-prompt-returns.png`).

## 2026-12-17 burst re-run

The owner accepted the mapping of the "3 original lines" to the first three floor 40 Introduction pages. Both art modes now have screenshots of those pages and of the 18 pictures, plus the fusion, seal break burst, duel and Rescue frames. See [burst-rerun-2026-12-17.md](burst-rerun-2026-12-17.md). Still unproven: the per-blink sword frames, the sword-summon pose as its own frame, the idle laugh in Classic, the Classic Rescue separation frames and audibility.
