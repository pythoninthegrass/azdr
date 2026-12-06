# TASK-024 validation

## Python and retail data

- `uv run python -m unittest discover -s tools/tests -v`: all six tests passed. The new suite first failed on the missing modules; the intermediate RGB555 regression test also failed until channel expansion matched the surviving previews. Python compilation, Ruff undefined-name checks, and `git diff --check` passed.
- The nine direct library consumers resolved the tracked imports. Verified the transitive equipment import and ran the swimsuit extractor through its entry point in a scratch copy of the expected legacy path layout. `extract_retail_town_residents.py` imported successfully; its separate input is the Town character-package export. `build_unarmed_troll.py` reads generated sprite files under the old folder and does not import either library.
- Regenerated metadata from `.tools/disc/DUNGEON/DUNGEON.BIN` and compared the full parsed objects to all 51 checked-in `Assets/AzureDreams/Sprites/DungeonCreatures/resource_*/metadata.json` fixtures. All fields and record ordering matched. The corresponding 51 index images matched the existing independent monster extractor byte for byte.
- Ran `extract_town_geometry.py`, `extract_town_vram.py`, and `extract_town_sprite_banks.py` with `--disc` against the verified raw NTSC-U BIN and with outputs directed to scratch. Geometry type 0 produced 208,084 bytes, SHA-256 `93d9a57b7004b9d9220607e61531d126421408f4db1a15b7c602f9f2c579cd68`. VRAM variant 0 replayed 39 commands and wrote 110,336 VRAM words, SHA-256 `04ebca6686c997429d65e7b783c6bea274fe25c151178ab864493f7096263b44`. Both payloads matched the checked-in `.bytes` files exactly.
- Town sprite bank exports contained 242/522 animation groups/unique chains for Koh, 75/280 for alternate Koh, 10/40 for Kewne, and 37/100 for resource `0x3B`.
- Against the installed DUNGEON and EXE bytes, the brazier extractor, Koh hit exporter, and Beldo symbol exporter produced exact RGBA matches to the checked-in previews. The 85-frame Koh swimsuit atlas from the raw BIN also matched pixel for pixel. The type-`0x29` stream at DUNGEON file offset `0x7E4000` consumed 12,031 bytes and decoded to the historically reported 46,951 bytes.
- The Koh return-pose extractor exported groups 54–58 as five rows of six frames with each row's ticks `[2, 4, 12, 2, 2, 2]`.
- The full tower extractor completed with 234 scratch output entries and regenerated the checked-in geometry blobs for `0x29`, `0x2A`, and `0x2B` byte for byte. The bath extractor replayed VRAM banks for all three room types (37, 35, and 33) from the installed TOWN container.

## Unity

- `task test TAG=task-024`: `Logs/editmode-task-024.xml` reports 250 passed, 13 failed, and two inconclusive. The 13 failed test names match `Logs/editmode-verify-20261206.xml` exactly. No C# compiler warnings appeared in the Editor log. Editor Play mode was never used.
- `task build TAG=task-024`: `Logs/webgl-task-024.log` reports `Build Finished, Result: Success.` with no C# compiler warnings.
- A fresh isolated Chrome session loaded the completed WebGL build on loopback port 18766. The screenshot showed the opening movie playing, and the error console was empty. `WebGL-task-024.data.br` and `WebGL-task-024.wasm.br` returned HTTP 200; `KONAMI.mp4` and `LOP1_WS.mp4` returned HTTP 206. The browser and loopback server were stopped after verification. The screenshot stayed in local scratch.
