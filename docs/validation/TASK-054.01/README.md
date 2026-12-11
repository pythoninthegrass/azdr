# TASK-054.01 evidence

Retail Bomb trap blast port (`effect/trap.c:592-642`). All runs are EditMode through `task test`; no Play mode and no browser session was used.

- `editmode-red.xml`: the 12 `BlastTrapTests` that existed first, run before any production code. All 12 fail with a NullReferenceException in `Pattern`, `Hits` or `Resolve` (the methods did not exist yet).
- `editmode-filtered-green.xml`: `task test -- --filter BlastTrapTests` after the implementation, 13 of 13 passed (the managed-floor test was added after the first green run).
- `recompile.json`: `task recompile` output, 0 errors and 0 warnings.
- `editmode-baseline-head.xml`: the unfiltered suite on clean `HEAD` before this change, 598 tests, 12 failed, 2 inconclusive.
- `editmode-full-with-change.xml`: the unfiltered suite with the change (12 of the 13 blast tests present), 610 tests, the same 12 failed and 2 inconclusive. The failed set is identical to the baseline.

The 12 failures exist without this change: `AssetModeTests` (2) and `BeldoKewneApproachTests` (1) need Reimagined art that is absent because this checkout has no restored asset bundle, and `EnglishOnlyDataTests` (9) report Portuguese keys in town data files. The 2 inconclusive tests are the expected audio-import ones.

Each Unity run deletes the tracked `.meta` files of assets missing from this checkout; they were restored after every run with `git ls-files -d -z | xargs -0 git checkout --`.

The visual check of the blast was not done: see the task notes.

## Visual check attempt (2026-12-11)

`task build:dev TAG=blast` exported `Build/WebGL-dev-blast` with exit 0 and no `warning CS` lines in `Logs/webgl-dev-blast.log`. The build was opened through `open_build("dev-blast")` in the harness's own headless Chrome profile, `new_game` and `enter_tower` reached floor 1, `invulnerable` and `teleport` to cell (5, 5) worked (the floor 1 map is cells 1 to 10 on each axis), and `command("key", {"key": "Numpad2"})` was sent with 3 and with 15 frames. The debug trap picker never opened: `picker-not-opened-webgl.png` is the screen after the second press.

Cause: `TowerGameController.DebugKeyboard` (`TowerGameController.cs:1737`) returns `Application.isEditor ? Keyboard.current : null`, so the Num 2 picker, `TryOpenDebugTrapPicker` and every other numpad debug shortcut are unreachable in a WebGL export, including the Web-Dev profile. The picker route can only be driven in the Editor, which would mean Play mode on the owner's machine and is not allowed. No blast was triggered, so this check is not passed. The build was closed with `close_build()`.
