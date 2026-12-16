# TASK-011.03 audio re-run (2026-12-16)

Build: `Build/WebGL-dev-011.03a` (`task build:dev TAG=011.03a`, zero `warning CS`), Classic art, headless harness, read with `audio_log` (the `[audio]` console lines added in 7a99bdbe). A `start` line proves the game handed the clip to the audio system; it does not prove the clip was audible (docs/development.md, "Audio verification"). No `skip` event was logged anywhere in the run.

## Result

| Item | Scene | Evidence |
| --- | --- | --- |
| Voice1 | Introduction (several pages) | `start` cue=Voice1 clip=Tower/Retail/Beldo/Voice1 len=3.360 |
| Voice2 | Introduction (fusion, flashback), Rescue (separation) | `start` len=3.627 |
| Voice3 | Introduction (flashback) | `start` len=11.467 |
| Voice4 | Introduction (flashback) | `start` len=16.320 |
| Voice5 | Rescue, first beat | `start` len=4.587 |
| Voice6 | Rescue, after the sword strike | `start` len=13.973 |
| SFX 601 | Introduction (hit) | `start` clip=601 len=0.532 |
| SFX 602 | Introduction, three Beldo strikes | three `start` events, len=0.663 |
| SFX 605 | Introduction (weapon swing) | `start` clip=605 len=0.290 |
| SFX 818 (sword blink) | Introduction, seal break | 11 `start` events, clip=Sfx/Retail/818 len=2.716 |

Floor 31 (the vision) logged only the dialogue tick (cue 503) and no voice events. The scripts call no voice there (`PlayBeldoVoice` appears only in the Introduction and Rescue scripts), so that is correct.

## Not covered

- Redesigned art was not re-run for audio. The cues are called from the shared script, not the art path.
- Audibility is not proven by log lines. An owner listening session is still the strict check.
- The "3 original lines" are still unmapped.

## Visual observation (not an AC #3 sign-off)

After the Introduction, Beldo stood in front of Koh as a blue-haired sprite with a sword arm (`20261216-audio-f40-duel-beldo-sprite.png`), not as the large teal gourd mesh the 2026-12-10 run saw in both art modes. This is one Classic frame on a newer build. The seal circle, egg height and duel sprites were not checked.
