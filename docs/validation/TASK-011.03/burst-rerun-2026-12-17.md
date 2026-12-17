# TASK-011.03 burst re-run (2026-12-17)

Build: `Build/WebGL-dev-011.03b` (revision `d26a9fa8`, clean tree, zero `warning CS`), driven headless through azdr-mcp on a throwaway port, never in Editor Play. Redesigned session first, then a fresh Classic session. Screenshot files are prefixed `20261217T16xxxx-r2-<art>-`; the table cites the label suffix. This follows the owner decisions of 2026-12-17: accept the "3 original lines" mapping, capture the missing animations with burst screenshots, screenshot the Redesigned first three pages and the 18 pictures.

## AC #2 evidence

| Item | Art | Observation | Evidence |
| --- | --- | --- | --- |
| 3 original lines (first three floor 40 Introduction pages, owner-accepted mapping) | Redesigned | Beldo "Well done...", Koh "[?????]", Beldo "...this guy is a part of me!" each shown with text matching `BeldoScript.cs` lines 65 to 67 | `intro-p1`, `intro-p1b`, `intro-p2`, `intro-p3` |
| 3 original lines | Classic | same three pages | `intro-p1`, `intro-p1b`, `intro-p1c`, `intro-p2`, `intro-p3` |
| 18 sepia pictures | Redesigned | all 18 indices (0 to 17) shown in script order, including the repeats of 2 and 6, one frame each | `pic00` to `pic17`, `after-pic17-a` |
| 18 sepia pictures | Classic | same | `pic00` to `pic17`, `after-pic17-a`, `after-pic17-b` |
| Redesigned floor 31 lines | Redesigned | 14 of 14 observed in the earlier 2026-12-17 run (`visual-rerun-2026-12-17.md`) | see that file |

The picture order was compared against `BeldoScript.cs` lines 80 to 155 by contact sheet, not by pixel match. Picture text pages (the sepia dialogue) were read from the frames.

## AC #3 evidence

| Item | Art | Observation | Evidence |
| --- | --- | --- | --- |
| Fusion with Kewne | Redesigned | window empties, then Beldo with the blue and gold fused arm and "Now I shall tell you everything" | `fusion-1` to `fusion-4` |
| Fusion with Kewne | Classic | same sequence | `fusion-1` to `fusion-3` |
| Seal break burst | Redesigned | circle fading, sword ghosted, camera pans to the seal; then circle and sword gone, egg remains | `burst-01` to `burst-06` |
| Seal break burst | Classic | circle and sword gone after the break, egg remains, camera back on Beldo | `break-01` to `break-03`, `burst-01` to `burst-07`, `seal-01` to `seal-04` |
| Blink 0x818 visual | Classic | `burst-04` to `burst-07` show the circle alternating bright and dim between frames; this is the best flicker evidence available from burst screenshots | `burst-04` to `burst-07` |
| Blink 0x818 visual | Redesigned | circle fade only; no bright and dim alternation isolated | `burst-01` to `burst-03` |
| Blink 0x818 sound | Classic | `audio_log` cue 818 logged 11 `start` events, then cue 819 once, then 503 ticks, `BeldoDuel` music, 804, 601, `HeroFinale` music and Voice5 and Voice2 in the Rescue. Start lines only | `audio_log`, `log_tail` |
| Sword summon pose | both | not isolated; Beldo turned toward the seal is visible, and the planted sword vanishes between frames, but no separate summon pose frame exists | `summon-01` to `summon-03` (Redesigned), `summon-01`, `summon-02` (Classic) |
| Arm plus sword (duel) | both | blue-haired Beldo with the fused arm and a blade, egg on the platform | `duel-step1`, `duel-near-1` (Redesigned), `seal-03`, `seal-04` (Classic) |
| Idle laugh | Redesigned | whole-frame difference to frame 1 grows 1.6, 1.9 and 2.4 percent at fuzz 3 percent across four frames, and frames 1 and 3 differ from 2 and 4, so something animates; no laugh pose is identified | `duel-idle-1` to `duel-idle-4` |
| Idle laugh | Classic | Beldo sprite crop differs by at most 16 pixels of about 108,000 across the four frames: no idle animation observed | `duel-idle-1` to `duel-idle-4` |
| Rescue | Redesigned | collapse, Kewne's lines, "Woooo! For the blood and love of your father! Lethal Soul Shooter!", Beldo human portrait "Oh my god! I don't wanna die...!" | `rescue-01` to `rescue-16` |
| Rescue | Classic | Koh down, Kewne "Please avenge Guy with this.", the strike line, Beldo "Oh my god! I don't wanna die...!" | `rescue-01` to `rescue-10` |

In the Classic Rescue frames `rescue-07` to `rescue-10` the sprites stay in the pre-strike stance while the dialogue advances, so the separation animation itself is not shown there; Redesigned `rescue-01` to `rescue-16` does show the sequence. Alignment and egg height were judged against the platform, not against retail frames.

## Console

`[error] Can't add component because class 'SphereCollider' doesn't exist!` three times in the final Classic session (TASK-053 attributes them to floor 1 item markers). No 404 in the Classic session.

## Not proven

- Audibility of any sound.
- A distinct per-blink frame sequence of the sword, and the sword-summon pose as its own frame. There is no slow-motion or frame-step command in the harness; adding one is a code change that needs owner permission and tests.
- An idle laugh animation in Classic.
- Classic Rescue separation frames (the Redesigned ones exist).
