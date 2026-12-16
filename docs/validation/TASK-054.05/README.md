# TASK-054.05 — Koh level-up hop

## Retail evidence and presentation choices

[`begin_selected_target_level_up.c:20–40`](https://github.com/thingstuffs/azure-dreams-decomp/blob/84b169752c5a1ffbb84de425c7c9df5a04977b12/src/dungeon/player/begin_selected_target_level_up.c#L20-L40) sets action 9 and looks up `return_magic_frames[((viewAngle + target->facing + 0x100) >> 9) & 7]` once. The expression selects a direction. The function also starts sound `0x201` and sets the action timer to `0x78`. This confirms the direction selected at startup; it does not establish the later cels or the timer's frame rate.

**Upstream inference:** The [upstream compare](https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77) describes two standing frames (cel 5, zero-based), a 16-frame hop (cel 4), then the standing cel again. At upstream's assumed 30 Hz, Koh takes off about 67 ms after the celebration starts, peaks at about 333 ms, and lands at 600 ms. The 0.28-unit parabolic arc is a presentation choice. AZDR holds the standing cel for the remainder of its 2.4-second celebration. The action-9 tick handler and exact retail timing remain unverified.

The return-bank pivots use the lowest pixel row with alpha at least 32 in each 64×64 cel of the extracted `Tower/KohReturnPose.png`. The pivot sits a quarter pixel below that row, clamped between the cell bottom and the previous 11-pixel pivot. The HD bank inherits the normalized native pivot. Classic held walking reuses native cels 8–10 when the Reimagined-only second-stride cels 12–14 are unavailable.

## EditMode

`KohLevelUpPoseTests` starts the real sprite presentation facing diagonally relative to the camera, changes both the facing and the camera before the first render, and checks that both art styles keep the starting row and mirror through takeoff and landing. It also checks cel indices, the peak offset, normalized support pivots, reset to locomotion, and the three Classic held-walk fallbacks.

```sh
task test TAG=t05405-red -- --filter KohLevelUpPoseTests
task test TAG=t05405-green -- --filter KohLevelUpPoseTests
```

Red: five failures (locomotion instead of the return bank in both styles; three null Classic lift sprites). Green: all five passed.

Full `task test TAG=t05405-full`: 712 tests, 710 passed, 0 failed, and the two expected audio-import tests were inconclusive. The counts are from `Logs/editmode-t05405-full.xml`.

## WebGL procedure

Build with `task build:dev TAG=t05405` and open `Build/WebGL-dev-t05405` through the harness's isolated headless Chrome session (`azdr-harness`, bridge port 9335). The harness serves the build on a temporary loopback port.

The build succeeded with zero C# compiler warnings. The WebGL toolchain emitted the same four Firefox/WebGPU notices as the TASK-054.04 build. `task recompile` reported zero errors and warnings.

1. Select the art style with `art`, then send `new_game` and `enter_tower {"generated":true}`. Wait for floor 1 to load.
2. Send `attack {"dir":"right"}` to turn Koh sideways. Use `levelup {"who":"koh","delta":1}` once to warm the sprite bank, then wait for that celebration to finish.
3. Trigger a second level-up and schedule `freeze` in the browser about 350 ms later for the airborne capture. Resume for about 400 ms, freeze again for the landed capture, then resume and capture ordinary idle after the celebration.

## WebGL results

Each screenshot strip reads left to right: **before, airborne, landed, back to idle**. Koh faces right in all four captures in [Classic](classic-level-up.png) and [Reimagined](reimagined-level-up.png). The Classic hop capture also shows the flashing `LEVEL UP!!` text.

The [harness transcript](webgl-transcript.json) records both gains from level 2 to 3, `popupShown: true` in both runs, the same player cell before and after, the freeze timings, and no browser console errors. Both sessions were closed after capture.
