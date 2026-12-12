# TASK-014.01 audio listen pass

Build `Build/WebGL-dev-audio-014` (`task build:dev TAG=audio-014`, no `warning CS` in `Logs/webgl-dev-audio-014.log`), commit `f952601af` (adds the harness `play_cue` command). Driven through azdr-mcp in the harness's own headless Chrome profile, 2026-12-12. Nothing here was heard by a person.

## Proved by the run

- File check (`audio-levels-resources.txt`, `audio-levels-music.txt`): all 101 shipped clips under `Resources` (92 `Sfx/Retail` OGGs, Beldo `Voice1` to `Voice6`, `BabyCry`, `LevelUp` OGG and MP3, `ElevatorAscent`, `TowerDoor`) and all 71 music files under `StreamingAssets/Media` decode with signal; none is silent. The `.bytes` rain loop is not an audio file and is not covered by this check.
- Runtime, direct calls (`play-cue-starts.txt`): each cue below logged exactly one `start` after a `request`, no `skip`, and a runtime `len=` within 0.05 s of the decoded file duration (checked for all of them): 65 retail ids (501 to 819, including the arcade cues 50C and 510), 14 trap clips (`Trap50D` to `Trap818`), `Fusion`, `Casino700`, `Casino701`, `Theater700` to `Theater702`, `Prologue700` to `Prologue706`, `RainIntro` and `RainLoop` (the `.bytes` loop), `TowerDoor`, Beldo `Voice1` to `Voice6`, and `LevelUp` music (Reimagined art 5.88 s from `Reimagined/Music/LevelUp.mp3`, Classic art 4.839 s from `Music/LevelUp.ogg`). These are direct `play_cue` calls: they prove the clip resolves, decodes and starts, not that the game triggers it at the right moment.
- Runtime, gameplay triggers (`gameplay-trap-starts.txt`): Poison 608, Slam 50D/701/601, Prison 50D/701/612, Seal 70A, Blinder 612 and Reversal 818 each logged the cues the HANDOFF entry lists. Bomb 817/601 is in `docs/validation/TASK-057/bomb-step-audio.txt`. Area music started from the page for Town, `VeiledGenuine` (floor 40) and `Tower1` (floor 2), with no `autoplay-blocked`.
- Skip paths exercised: `clip-missing` (cue 513), `not-in-tower` (`LevelUp` in Town), `same-frame-duplicate` (601 and 805 on a trap step), `null-cue` (Slam and Crack).

## Findings

- No code loads the Q_GUY_M lines: `rg Q_GUY` matches only tools and docs, and the `Audio/sfx` Q_GUY_M OGGs were moved out of the build on 2026-12-03. AC 1 was reworded to confirm their absence.
- Cue 513 (arcade perfect hit, `PlayArcadeSound(0x513, Confirm)`) has no clip in `Sfx/Retail`, so it logs `clip-missing` and the arcade falls back to 503. Whether retail has a 513 sample is not established here.
- Crack made no `818x4` sound on floor 1 (the tutorial layout returns early) or floor 3 (no `818x4` request logged within 10 s of stepping on it). `Trap818x4.ogg` passes the file check, but no run reached it: `play_cue` only takes `Trap` plus three hex digits. Upheaval was not tried.
- The `Fusion` clip logs `start` with no `request` line (`PlayHutFusionCue` traces only the skip and the start).
- The music request for floor 40 names `VeiledGenuine.mp3` while the start line names `VeiledGenuine` and an `.ogg` path. This is log naming, not a missing clip.
- The first levels pass missed `Resources/Reimagined/Music/LevelUp.mp3`, which Reimagined art loads instead of the OGG; it was added afterward (5.853 s, matching the runtime 5.88 s).

## Not exercised

- The floor 40 Beldo scene by gameplay (walking to the arena from `[32, 41]` started no voice within 30 s), so the Beldo voices and the seal blink 818 were only played by direct call.
- The elevator ascent by gameplay (teleporting onto the stairs cell and pressing E started nothing within 15 s); `ElevatorAscent` has no `play_cue` target.
- Aura bike (`Town60A`), homecoming rain, theater and arcade by gameplay (the interiors), the real prologue rain bed, and the skip reasons `load-failed`, `autoplay-blocked` and `no-audio-track`.

## Owner must listen (build `Build/WebGL-dev-audio-014` or the next release build)

This is AC 2 and stays open until a person confirms it.

- Trap sounds: step on Slam, Prison, Poison, Blinder, Seal, Bomb and Reversal and check each sounds like the retail trap, at a level that sits over the music.
- The rain loop: start a new game with the prologue and listen for the rain bed through the scenes, checking the loop has no seam or click.
- Music: Town, a few tower floors, floor 40, and the level-up jingle in both art modes.
- Fusion, an arcade run (hit and perfect hit; the perfect hit uses the 503 fallback), the Beldo voices, and the Theater and Casino sounds.

## Owner confirmation (headed run, 2026-12-12)

Lance listened in a headed Chrome driven by azdr-mcp (`CHROME_DEVTOOLS_AXI_HEADED=1`), build `Build/WebGL-dev-audio-014` for the traps, rain and first music cues and `Build/WebGL-dev-audio-014b` (adds `stop_audio`) for the rest. Each cue was announced, played, checked in the `[audio]` log, and then confirmed by ear.

- Traps by real trigger: Poison (608), Slam (50D, 701, 601), Prison (50D, 701, 612), Seal (70A), Blinder (612), Reversal (818) and Bomb (817, 601) were heard and sounded right.
- Rain loop (`RainIntro`, `RainLoop`): heard, loops cleanly with no seam.
- Music: `Tower1` audible; `VeiledGenuine` on floor 40 heard and the music changed from the tower track; the level-up jingle heard in Reimagined art (5.88 s) and Classic art (4.84 s).
- Fusion clip, arcade 50C and 510, and 503 as the perfect-hit fallback for the missing 513: heard and accepted.
- Beldo `Voice1` to `Voice6`: all six played. Voice4 has audible clipping in its last 1 to 2 seconds; tracked as TASK-058. Voice5 and Voice4 were replayed on request.

Heard later in the same session (build `audio-014b`): Theater700 to Theater702, Casino700 and Casino701, Prologue700 to Prologue706 (the "Yes" after Prologue703 and Casino701 arrived mid-cue and is taken as confirming them), `TowerDoor`, and the Town music after a session restart (TASK-059 covers a command to return to town without one).

Retail ids (build `audio-014b`, played in batches by direct call with a pause after each clip, each batch confirmed fine by ear): 501, 502, 505, 506, 508, 509, 50A, 50D, 511, 512, 515, 516, 517, 519, 51A, 51E, 520, 522, 523, 524, 525, 526, 601, 602, 603, 605, 606, 608, 609, 60A, 60F, 611, 612, 613, 700, 701, 702, 704, 705, 707, 708, 70A, 802, 804, 805, 806, 807, 808, 80A, 80B, 80C, 80D, 80E, 812, 815, 816, 817, 818 and 819. Together with 503, 50C and 510 (arcade) that is every retail id file under `Sfx/Retail` except the `Trap*`, `Casino*`, `Theater*` and `Prologue*` clips, which were heard separately above. Each batch's `[audio]` log showed one `start` per cue and no `skip`.

Not heard by ear: the 71 music files under `StreamingAssets/Media` other than `Town`, `Tower1` and `VeiledGenuine` (all 71 pass the file check), `Trap818x4` (unreachable, see Findings), the Beldo scene and elevator triggers, the aura bike, and the homecoming rain.
