# TASK-046.07 live run: English-only game in WebGL

Date: 2026-12-10. Build: `task build:dev TAG=t04607` (Web-Dev profile), log in `build.log` (zero `warning CS`, zero `error CS`). `build-pre-seed.log` is the earlier build without the seed hook.

## Pt-BR seed method

The goal was to prove that a player with a stored Portuguese preference still sees only English. A dev-only harness change seeds PlayerPrefs before the first frame.

- `open_build(build, prefs={"ad_language": "pt-BR"})` appends `?pref=ad_language%3Dpt-BR` to the page URL.
- `Assets/AzureDreams/Harness/HarnessPrefs.cs` (compiled only with `AZDR_HARNESS`; only `ad_` keys) writes the value in a `RuntimeInitializeOnLoadMethod(BeforeSceneLoad)` hook and logs `[harness] seeded 1 PlayerPrefs key(s) from the page URL`.
- The `pref` harness command reads a key back. Every session returned `{"key":"ad_language","value":"pt-BR"}` before and after its captures (`seed-proof-*.json`).
- Tests: `Assets/Tests/Harness/HarnessPrefsTests.cs` (18 tests; red by compile error first, then green) and two Python tests for `open_build` prefs.

## Captures

Each scenario used a fresh `open_build` session with the seed. Every screenshot was viewed. All visible text is English; no Portuguese appeared in any capture.

| Scenario | Files | Text seen |
| --- | --- | --- |
| Title and intro | `01*`, `02a` | Intro video frames, title menu |
| Settings | `02-settings.png` | English row labels, no "Idioma" row |
| Town conversation | `03*` | Weedy's dialogue, Monster Book index and entry |
| Shop | `04*` | Monster shop greeting, services, Buy list |
| Tower HUD | `05*` | 1F HUD, status menu, Items list |
| Minigame | `06*` | Gym: Hunter and Big Bro Kim dialogue, choice "Let's work out together." / "No, I don't think so.", instructions, "RECORD 0020 / SCORE 0000", "GAME OVER" |
| Credits | `07*` | Beldo intro with "Skip [Q]", Koh's victory line, Wreath homecoming and reunion lines (Vivian, Kewne), credits roll "Presented by Kitaue Kazumi" with the "Skip credits" button bottom right |

Consoles are saved in full in `console-01` to `console-06` (every message accounted for via `console-get`).

## Console findings

- One `[warn]` per session: Unity's deprecated `JS_FileSystem_Sync()` notice.
- Tower and credits sessions: `Can't add component because class 'SphereCollider' doesn't exist!` and one 404. These match what TASK-040.06 recorded. The 404 is `torre/elevator.png` (`TowerGameController.Elevator.cs:9`), an asset missing from `Assets/StreamingAssets/torre/`. Not changed.
- No Portuguese string appears in any console.

## Sweep

- `inventory-before.txt` (159 lines) and `inventory-after.txt` (117 lines). Both include a few hits from the new pref test and docs.
- 172+ Portuguese comment lines in 12 `TowerGameController.*.cs` files were translated; only comment text changed. `comment-detector-after.txt` is empty (no Portuguese comment left in `Assets/AzureDreams` by the word-list detector).
- Remaining hits in `Assets/AzureDreams`, all classified:
  - Dead Portuguese string literals, never read: `TowerGameController.NicoStory.cs:227`, `TowerGameController.DrHal.cs:96`. Owner decision needed.
  - `Elevator.cs:9` `"torre/elevator.png"`: asset path (identifier), the missing asset above.
  - English comments quoting "Voltar" or "Continuar" (`Title.cs:545`, `TowerGameController.cs:1766`, `:1948`): describe removed Portuguese labels; kept.
  - `MonsterTurnSpriteView.FlameFire.cs:109`: mojibake `â€“` in an English comment. Not touched.
  - "façade" in English comments (`KohHome.cs`): valid English; kept.
- Outside `Assets/AzureDreams` (not changed, owner to decide): `tools/adsnd/README.md` (Portuguese documentation), Portuguese `print` messages in `tools/downscale_hd_atlases.py:95,145`, Portuguese docstring in `tools/downscale_town_blobs.py:4`.
- Kept by owner decision: guard tests (`EnglishOnly*Tests`) and the dated `docs/development.md` log lines.

## AzureDreams.Core.dll

Checked UTF-16 string literals and ASCII metadata names: no Portuguese found.

## Verification

- `task recompile`: 0 errors, 0 warnings (`recompile.log`).
- `task test`: 595 tests, 593 passed, 0 failed, 2 Inconclusive (`AudioCliffs_Exist_InExpectedFolders`, `AudioClips_ImportSettings_AreWebGLCompatible`; the known audio tests). `task test` exits nonzero because Unity returns code 2 for Inconclusive; the results XML (`editmode-results.xml`) reports `result="Passed"`.
- `python` harness tests: 124 passed.
- markdownlint on `docs/development.md`: 471 lines before and 471 after (`markdownlint-dev-*.txt`); the change adds no new findings.

## Not verified

- Non-seeded runs (no stored preference) were not captured separately; the seeded runs cover the harder case.
- Only the Gym minigame was captured, not the other minigames.
- Credits were captured up to the start of the roll and the "Skip credits" button, not to the final frame.

## Elevator assets follow-up

The tower 404 was `Assets/StreamingAssets/torre/elevator.png`, missing because `.gitignore` excludes PNGs under `Assets/`. Both `elevator.png` and `Resources/Tower/elevatorSheet.png` were downloaded from the original repo (`tecbravin/azure-dreams-reimagined`) into their paths; they stay untracked. A rebuild (`t04607c`, `build-stairs.log`) no longer logs the 404 (`console-08-elevator-stairs.txt`; the only error left is the `SphereCollider` one). A new `stairs` harness command reports the stairs cell (10, 10 on 1F), and `08-tower-elevator-redesigned.png` shows the redesigned elevator pad (gold frame, green orb) drawn there. `editmode-results-stairs.xml`: 597 tests, 0 failed, 2 Inconclusive.

## Final sweep

`inventory-final.txt` is the sweep after the leftover fixes. The dead string literals, the mojibake comment, `tools/adsnd/README.md`, and the Portuguese text in `tools/downscale_hd_atlases.py` and `tools/downscale_town_blobs.py` are now English. Remaining hits outside the guard tests and the dated `docs/development.md` log are English "façade" comments, the `"torre/elevator.png"` path (an asset identifier), English comments that quote the removed "Voltar" and "Continuar" labels, and the `pt-BR` fixtures in the harness prefs tests.
