# TASK-054.01 evidence

Retail Bomb trap blast port (`effect/trap.c:592-642`). The EditMode runs go through `task test`; the visual check is a harness session against a Web-Dev export. No Play mode was used.

- `editmode-red.xml`: the 12 `BlastTrapTests` that existed first, run before any production code. All 12 fail with a NullReferenceException in `Pattern`, `Hits` or `Resolve` (the methods did not exist yet).
- `editmode-filtered-green.xml`: `task test -- --filter BlastTrapTests` after the implementation, 13 of 13 passed (the managed-floor test was added after the first green run).
- `recompile.json`: `task recompile` output, 0 errors and 0 warnings.
- `editmode-baseline-head.xml`: the unfiltered suite on clean `HEAD` before this change, 598 tests, 12 failed, 2 inconclusive.
- `editmode-full-with-change.xml`: the unfiltered suite with the change (12 of the 13 blast tests present), 610 tests, the same 12 failed and 2 inconclusive. The failed set is identical to the baseline.

The 12 failures exist without this change: `AssetModeTests` (2) and `BeldoKewneApproachTests` (1) need Reimagined art that is absent because this checkout has no restored asset bundle, and `EnglishOnlyDataTests` (9) report Portuguese keys in town data files. The 2 inconclusive tests are the expected audio-import ones.

Each Unity run deletes the tracked `.meta` files of assets missing from this checkout; they were restored after every run with `git ls-files -d -z | xargs -0 git checkout --`.

The visual check is in the last two sections.

## Visual check attempt (2026-12-11)

`task build:dev TAG=blast` exported `Build/WebGL-dev-blast` with exit 0 and no `warning CS` lines in `Logs/webgl-dev-blast.log`. The build was opened through `open_build("dev-blast")` in the harness's own headless Chrome profile, `new_game` and `enter_tower` reached floor 1, `invulnerable` and `teleport` to cell (5, 5) worked (the floor 1 map is cells 1 to 10 on each axis), and `command("key", {"key": "Numpad2"})` was sent with 3 and with 15 frames. The debug trap picker never opened: `picker-not-opened-webgl.png` is the screen after the second press.

Cause: `TowerGameController.DebugKeyboard` (`TowerGameController.cs:1737`) returns `Application.isEditor ? Keyboard.current : null`, so the Num 2 picker, `TryOpenDebugTrapPicker` and every other numpad debug shortcut are unreachable in a WebGL export, including the Web-Dev profile. The picker route can only be driven in the Editor, which would mean Play mode on the owner's machine and is not allowed. No blast was triggered, so this check is not passed. The build was closed with `close_build()`.

## Bundle restore and full suite (2026-12-11)

`task bundle:restore` first stopped on 382 stale local files of the gitignored payload (sprite and town art dated Dec 5, none tracked), so the restore did not run. They were copied with their paths to `~/edits/orig/azdr-bundle-20261211/`, removed, and the locked archive `unity-assets.zip` (release v0.4.0, SHA-256 matches the lock) was restored with `ARCHIVE=`; afterward all 7,422 files match the archive and `git status` is clean.

`editmode-full-restored-bundle.xml` is the unfiltered suite on that checkout at the blast commits: 611 tests, 0 failed, 2 inconclusive (the expected audio-import ones). The 12 earlier failures were caused by the missing bundle, not by the blast change. `editmode-full-with-place-trap.xml` is the same suite after the `place_trap` harness command was added: 623 tests, 0 failed, the same 2 inconclusive.

## Harness place_trap command (2026-12-11)

The Num 2 picker is unreachable in a WebGL export, so a `place_trap` harness command was added (`feat(harness): add place_trap command`). `editmode-place-trap-red.xml` is the first run with the tests and no production code: 7 failed (the 5 bad-argument cases pass because an unknown command is also an error). The filtered green run was 25 of 25 (`PlaceTrap`, `DebugTrapPlacementTests` and `BlastTrapTests`), and `task recompile` reported 0 errors and 0 warnings.

## Visual check of the blast (2026-12-11)

`task build:dev TAG=blast` (no `warning CS` lines) was opened with `open_build("dev-blast")` in the harness's own headless Chrome profile. On floor 1 an armed Bomb was placed at (5, 5) with `place_trap`, Koh stepped onto it from (5, 6) with the `key` command, and the screen was captured before, during and after. `blast-run-state.txt` has the commands, HUD messages and `state` output.

`blast2-*.png`: the burst covers the center tile and spreads left, right, up (over the wall blocks of that column) and down; the ground items on the row and the center item disappear while the off-pattern item stays; the sprung Bomb marker stays; Koh took 12 (hp 26 to 10 with a 4-point Kewne hit). `blast3-*.png`: a Poison trap on the right arm is gone after the blast, a level 1 Kewne on the left arm took 5 ("Kewne took 5 damage from a Bomb trap") and survived, and Koh took 12 from the center.

Not observed: the hit sound (the console logs nothing for it), the full length of an arm (the floor 1 map is 10 by 10, so an arm is cut at the map edge; the 8-tile length is covered by `BlastTrapTests`), and the arm-tick timing, since all 33 cells resolve at once. The Damage Guard interaction was not exercised.

## Audio check of the hit (2026-12-15)

Closes the "hit sound not observed" gap left by the visual check. `task build:dev TAG=054.01-audio` exported `Build/WebGL-dev-054.01-audio` from `89d1b2c1` with exit 0 and no `warning CS` lines; the build was opened in the harness's own headless Chrome profile (isolated `azdr-harness` session, never the owner's browser). The Bomb step `new_game` → `enter_tower` → `kill all` → `hp 16` → `teleport [5, 6]` → `place_trap {"trap":"bomb","cell":[5, 5]}` → `key Down` produced these `[audio]` console lines (`bomb-hit-audio.txt`, the whole run in `bomb-hit-run.json`):

```text
[audio] kind=sfx event=request cue=817
[audio] kind=sfx event=start cue=817 clip=Sfx/Retail/Trap817 gain=0.65 len=3.382
[audio] kind=sfx event=request cue=601
[audio] kind=sfx event=start cue=601 clip=Sfx/Retail/Trap601 gain=0.65 len=0.511
[audio] kind=sfx event=end cue=601
[audio] kind=sfx event=end cue=817
```

The Blast rumble (`817`) and then the hit (`601`, `PlayTrapSound("601")`) are requested and started with no `skip`, and both run to their `end`; the `len` values prove the clips decoded. `tools/audio_levels.py` on the shipped files reports Trap601 peak 0.76 / rms 0.17 (0.508s) and Trap817 peak 1.26 / rms 0.16 (3.382s), both non-silent, and the durations match the `len=` in the log. That the hit is the right sound at the right level is an owner confirmation: the owner listened on this build and confirmed it.

Still not verified here (unchanged, documented deviations): the full 8-tile arm length in a live run (floor 1 is 10 by 10; length covered by `BlastTrapTests`), the retail per-tick arm timing (all 33 cells resolve at once), and the Damage Guard status interaction.
