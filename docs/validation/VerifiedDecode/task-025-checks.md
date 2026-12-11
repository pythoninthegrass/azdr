# TASK-025 validation

## Data regeneration

- `uv run python tools/regenerate_verified_decode.py` regenerated `~/git/extracted_assets/verified_decode/` from the repo-local `.tools/disc/` containers (DUNGEON.DUNGEON.BIN SHA-256 `3b94aaa7b4f54f2fa9486b2b5ce419a8a399e6957b3452b113723460c71ce537`, SLUS_006.14 SHA-256 `ae19d8d4bdd2db9a933b1e44d70dd61be670781e441d7cb37da85250a7aed31f`, both authenticated in TASK-023/024).
- 51 resources exported (1-57 minus the quarantine 47, 48, 51-54). Per resource: metadata.json, atlas_indices.png (256x256 L), clut_rgb555_le.bin (512 bytes, 256 LE words).
- All 51 metadata.json files match the checked-in `Assets/AzureDreams/Sprites/DungeonCreatures/resource_NNN/metadata.json` fixtures field for field (header_words, anchor, animation_table_offset, animation_count, typed_references_end, kind_counts, references, chains) and re-parse identically from the disc bytes with `parse_metadata`.
- All 51 atlas_indices.png images match the checked-in `Assets/AzureDreams/Sprites/Indexed/resource_NNN/atlas_indices.png` byte for byte, and all 51 CLUT word sets match the independent `extract_monster_sprites.decode_bank` output and every `palettes.json` palette (16 per resource, 816 palette checks).
- Species 49 and 56 use the documented bank exceptions (bank `0x1768000` image `0x1775000`; bank `0x904800` image `0x92B800`); the other 49 use the standard `(0x56D6 - 12310 + (species - 1) * 43) * 2048` stride with the image page at bank + 26 * 2048.
- `sprites/manifest.json` lists the 51 regenerated resources with per-file SHA-256, the import rule (manifest-listed only, never the quarantine), and the type-0x29 report pointer.
- `report_verification/floor_tileset_type29_decoded.bin` is the bare 46,951-byte payload, byte-identical to the checked-in `Assets/AzureDreams/Resources/Tower/Retail/geometry_29.bytes` after its 28-byte ADG1 header (the header values are in `parent_verified_report.json`). The payload SHA-256 is `53c0f169aa4a75f0b16a0229025315e0e75db83b0b374c2115838b3ab1ce0824`, decoded from DUNGEON file offset `0x7E4000` (ISO LBA 16350), 12,031 compressed bytes consumed, 1 chunk. The chained descriptor decode and the direct decode agree.
- `report_verification/parent_verified_report.json` records the source offsets, executable descriptor VAs, ADG1 header values, and both hashes for reproducible verification.
- `kcet_report.md` is marked historical (the original 20-record audit was lost; the surviving notes classify the 11 KCET/TSDB/KDT2 containers as audio sequence containers). `geometry_report.md` is regenerated with the verified numbers.
- Consumer check: `uv run python tools/build_unarmed_troll.py` (reads resource_022 metadata.json, atlas_indices.png, clut_rgb555_le.bin) completed and its output was reverted; no Assets/ change remains from this task.
- `uv run python -m unittest discover -s tools/tests` passed all 6 tests. `uv run ruff check tools/regenerate_verified_decode.py` passed. `git diff --check` passed.
- The Pyright `reportMissingImports` for `from PIL import Image` on the new script is the same environment artifact already present on `tools/extract_monster_sprites.py`, `tools/extract_town_sprite_banks.py`, and `tools/build_unarmed_troll.py`: Pillow is declared in `pyproject.toml` and installed in `.venv`, but the analyzer resolves no virtual environment. Not a new code issue.

## Unity

- Not run for this task. The change is Python tooling plus data outside Assets/; no C# was touched, so the EditMode baseline and WebGL checks of TASK-024 remain the current proof. The acceptance criteria for this task are data-only.
