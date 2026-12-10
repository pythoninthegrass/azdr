# TASK-046.05 live run

Date: 2026-12-10. Code under test: commit `58fe3060` (language machinery removed). Everything ran in a CLI-built WebGL export through azdr-mcp; Editor Play mode was never used.

## Builds

- Dev build: `task build:dev TAG=t04605`, output `Build/WebGL-dev-t04605`, log `webgl-dev-t04605.log`. No `warning CS`.
- Release build: `task build TAG=t04605`, output `Build/WebGL-t04605`, log `build-release.log`. No `warning CS`.

## AC3: Settings screen in the WebGL export

Path from a cold boot (no save in the headless browser profile, so Continue is greyed out). Each screenshot was taken before the next key press.

1. `title-menu-selected.png`: title menu, New Game / Continue / Menu, Menu selected after one Down press.
2. Enter, then `title-options-page.png`: Menu page with Settings, Manual and Back.
3. Enter, then `settings-screen.png`: the Settings screen. Rows: BGM, SFX, Game style, Autorun, Graphics Effects, Input Mapping, Return to title screen, Close. There is no Language row and no Portuguese option.
4. Seven Down presses, then `settings-last-row.png`: the cursor sits on Close, the last row. This shows that navigation follows the shifted rows and clamps at the new last index.

The page was closed with `close_build` afterward. The console tail I read (the middle of it was truncated by the tool) showed Unity memory setup lines and "sound not loaded" notices; I did not scan it for errors.

## Owner PlayerPrefs plist

File: `~/Library/Preferences/unity.Bravini Games.Azure Dreams.plist`. Contents (`plist-contents.txt`): `unity.cloud_userid` and `UnityGraphicsQuality`; it holds no game keys and no `ad_language`.

- `plist-before.txt` (9a9ec9ee...) was taken right before `task build:dev`. `plist-after.txt` (4b25aaee...) was taken after the WebGL session. They differ.
- The file's mtime is 15:33:37, 13 seconds after the before-hash and about 8 minutes before the build finished and the page ran. The batchmode Editor that `task build:dev` launches is the most likely writer (I did not capture the write itself). The straddling hash therefore does not isolate the WebGL page.
- Control, run with no Unity process active: `plist-before-webgl-only.txt` and `plist-after-webgl-only.txt` are both 4b25aaee... across one `open_build` / `close_build` session. The WebGL session does not change the plist.

## Release build harness scan

`harness-marker-scan.txt` counts `DevHarness`, `HarnessBridge`, `IHarnessGame` and `HarnessKeyDriver` in each decompressed `.br` file. The release export has 0 for every marker in `data`, `framework.js` and `wasm`. The dev export is the positive control: `data.br` contains all four markers.

## Not verified here

- The EditMode test that sets `ad_language` to `pt-BR` ran in the Editor test runner, not in the WebGL export. The export check shows the Settings screen without a language row but does not set a stored `pt-BR` value in the browser.
- Whether a real player's existing `ad_language` value stays untouched across a session is covered by an EditMode test of controller startup only, not by a WebGL run.
