# macOS retail disc extraction

- Source BIN: 298576992 bytes, SHA-1 `fab68454be5e4e48f7a43ac797cc8c47325c6a20`.
- Built the arm64 `dumpsxiso` target with AppleClang 21, CMake, and Ninja. mkpsxiso source: `633adc6778b7a7c677eecaebc7da41bd19068048`. Applied `tools/patches/mkpsxiso-abstract-bibliographic.patch` from the decomp checkout and verified it with `git apply --reverse --check`. Used exact gitlink revisions for all five submodules; the slow Git fetch was bypassed with pinned source archives for miniaudio, ThreadPool, and tinyxml2. The Git fetch eventually completed, and a build from the patched checkout extracted five byte-identical files. CMake reported an upstream deprecation warning in ghc.
- Ran the decomp `tools/disc.py extract` with the verified BIN and the arm64 binary. Compared the extracted files and the installed `.tools/disc/` files independently against the locked hashes.

| File under `.tools/disc/` | SHA-1 |
|---|---|
| `SLUS_006.14` | `e6bfbb95ff6676899e077481221d73ddd4d3bf52` |
| `MAIN/MAIN.BIN` | `69f63236b7ab2260e2e9aa2048ce7aa540bdbe6d` |
| `TOWN/TOWN.BIN` | `b946a57aa5fc8cec29db3ecabad6e6b76df418b7` |
| `DUNGEON/DUNGEON.BIN` | `27f9fcc384a570a991e349b920881e7070c0e13c` |
| `OVMOVIE.BIN` | `4f6f2cb2b4a74a601137b7dc0ed5168493b2c7bb` |

SHA-256 also matched for `SLUS_006.14` (`ae19d8d4bdd2db9a933b1e44d70dd61be670781e441d7cb37da85250a7aed31f`) and `TOWN/TOWN.BIN` (`907725012d8d9e1deab18c28b62f4d304057e86a6415df605b9ffb87cfb2fe18`).

- `tools/extract_town_selection_table.py` reported the expected TOWN SHA-256, module offset `0x3e5000`, and nine service argument pairs with its default source. The explicit `--source` argument also authenticated the decomp extraction.
- `tools/extract_retail_sfx.py` used its default container paths to render theater cue `700` from `TOWN.BIN` and cue `806` from `DUNGEON.BIN`. Both produced nonempty PCM WAVs in a temporary output directory.
- Python path regression tests: 2 passed. `compileall` for `tools/`, Ruff's undefined-name check for touched Python, and `git diff --check` passed.
- Unity EditMode: `Logs/editmode-task-023.xml` and `Logs/editmode-verify-20261206.xml` both reported 250 passed, 13 failed, and two inconclusive. Compared the full names of all 13 failed cases; the sets are identical. No compiler warnings appeared in `Logs/Editor.log`. The CLI also logged a license access-token error, but the complete test XML was written.
- `task build TAG=task-023` succeeded with no C# compiler warnings in `Logs/webgl-task-023.log`. In an isolated Chrome session on loopback port 18765, the WebGL build rendered the intro, the compressed data and Wasm returned HTTP 200, the intro videos returned HTTP 206, and the browser console showed no errors. The browser session and local server were shut down after the check.
