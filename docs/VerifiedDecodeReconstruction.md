# Verified retail decode reconstruction

The original `extracted_assets/verified_decode/` scripts and reports are unavailable. The supported Python interfaces are reconstructed under [`tools/verified_decode/`](../tools/verified_decode/) from the retail NTSC-U disc, the [decompilation](DecompilationReference.md), and surviving extractor outputs. Install the verified containers under `.tools/disc/` as described in the decompilation reference. Extractors that take a raw BIN still accept `--disc`.

## Container LZ

`verify_container_reports.decode_lz(data, limit=0x200000)` delegates to `../azure-dreams-decomp/tools/decoded/lz.py`, which implements the bitstream from `src/engine/graphics/decompress_lz.c`. It returns the decoded payload and the number of source bytes consumed through the terminator; any sector padding after that remains unread. The default caps one stream at 2 MiB; callers with tighter bounds can pass them explicitly. The sibling decomp checkout is needed when decoding a stream.

`run_image_load_commands.c` and `run_cd_image_commands.c` distinguish compressed writes from raw image and palette uploads. `runtime_load_packed_resource_chunks.c` advances the geometry source LBA by `0x10` per chunk and appends the decoded chunks. The Town geometry and VRAM tools follow the executable descriptors rather than searching for compression signatures.

| Retail input | Location | Recovered detail |
| --- | --- | --- |
| `DUNGEON.BIN` | File offset `0x7E4000` | Type `0x29` floor geometry: 12,031 compressed bytes consumed, 46,951 bytes decoded, SHA-256 `53c0f169aa4a75f0b16a0229025315e0e75db83b0b374c2115838b3ab1ce0824`. |
| `DUNGEON.BIN` | File offset `0x4DB800` | Koh metadata bank with 216 animation groups. Header words 3 and 7 give the texture and 64-color body CLUT offsets for this bank. Compressed body parts use texture mode 1 and CLUT `0x7A00`; equipment and callback parts are separate. |
| `DUNGEON.BIN` | File offsets `0x941F30` and `0x942000` | Beldo symbol chain and page. The page contains the 16-word CLUT at `+0x24` and the LZ stream at `+0x44`. |
| Raw disc | LBAs `6803`, `6985` | Town Koh and alternate Koh (swimsuit), from the executable table at `0x80071210`. |
| Raw disc | LBAs `0x1B8D`, `0x1BB8` | Town resources `0x3A` (Kewne) and `0x3B`. Image data starts 26 sectors after metadata. |

## Sprite metadata and CLUTs

- `parse_metadata(bank)` follows `src/engine/texture/relocate_sprite_metadata_pointers.c`: word 9 is the relocation anchor, word 0 points to the animation table, word 1 gives its entry count, and word 2 marks the end of the typed reference records. The parser subtracts the anchor when reading file offsets and preserves raw pointers in the returned records. The records directly follow the animation pointer table and have the layout `<u16 flags/ticks, u16 kind, u32 pointer>`.
- Kind 2 references a chain of 12-byte parts. The `stamp_sprite_part_chain_values` implementation walks those parts through the `0x80` flag; its runtime palette stamping is separate from the raw metadata. In the extracted records `0x20` marks callbacks and `0x40` selects the resource atlas. Parts without `0x40` refer to the alternate/shared page. Texture mode is stored in texture-page bits 7–8.
- `detile_4bpp(data)` expands the `0x8000`-byte packed atlas. The 128×128 blocks appear top-left, bottom-left, top-right, bottom-right, with the low nibble first within each byte. The indexed image bank stores 16 palettes of 16 little-endian RGB555/STP words immediately after the atlas. The decomp's `load_indexed_sprite_bundle.c` also shows runtime uploads to CLUT slots `0x7A00` and `0x7980`, with an STP adjustment between uploads.
- `color(word)` expands each 5-bit channel by replicating its high bits into the low positions. This matches every RGBA pixel in the surviving Koh hit and swimsuit previews. Only the zero word is treated as transparent; bit 15 carries the PS1 semi-transparency flag, which the PNG preview does not simulate.

## What the surviving integration notes establish

[`PsxRenderIntegration.md`](PsxRenderIntegration.md) classified the 11 KCET/TSDB/KDT2 containers as audio sequences. It records a separate verification of 20 records against track lengths and container limits. Those reports were lost; this reconstruction did not repeat the audio audit.

The type-`0x29` stream was decoded again, but the output alone does not establish mesh export, texture binding, or floor rendering. The PsxRender import rule also still applies: only sprites listed in its manifest are imported. Quarantined resources and the lost manifest and report files were outside this reconstruction.

## Regenerated data (TASK-025)

[`tools/regenerate_verified_decode.py`](../tools/regenerate_verified_decode.py) regenerates the data folder itself under `.tools/extracted_assets/verified_decode/` from the authenticated containers: 51 `sprites/resource_NNN/` trees (metadata.json, atlas_indices.png, clut_rgb555_le.bin) plus `sprites/manifest.json`, `report_verification/floor_tileset_type29_decoded.bin` and `parent_verified_report.json`, and the `kcet_report.md` / `geometry_report.md` classifications. The quarantine (resources 047, 048, 051-054) is excluded from the manifest by design. All 51 metadata fixtures, index atlases, and CLUT word sets match the checked-in `Assets/AzureDreams/Sprites/DungeonCreatures` and `Sprites/Indexed` fixtures and the independent monster extractor; the type-`0x29` blob is byte-identical to the checked-in `Resources/Tower/Retail/geometry_29.bytes`. The KCET report is historical: the original 20-record audit was lost and was not repeated.
