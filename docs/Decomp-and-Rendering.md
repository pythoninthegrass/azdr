# Decompilation and Rendering

This document covers the upstream decompilation that serves as the source of truth for original game behavior, the reconstructed retail decode tooling built on it, the PSX-accurate indexed-sprite render integration, and the planned render pipeline improvements for the Unity project. Start with the decompilation reference whenever a question is about what the original game does.

## Decompilation reference (upstream source of truth)

The C reconstruction of the original game is the authority for "original" behavior. AGENTS.md and docs/development.md make `../azure-dreams-decomp/` the first lookup for anything original: "original" means extracted from the source, never invented.

### What and where

- Upstream repository: <https://github.com/thingstuffs/azure-dreams-decomp>
- Local checkout: `~/git/azure-dreams-decomp`, which is `../azure-dreams-decomp` relative to this repo's root. If it is missing: `git clone https://github.com/thingstuffs/azure-dreams-decomp.git ~/git/azure-dreams-decomp`
- Older notes cite a folder named `azure-dreams-decomp-master`; it no longer exists. Every citation was updated to `../azure-dreams-decomp` on 2026-12-06. Paths inside the tree (`src/...`, `include/...`, `docs/...`) are unchanged.
- Local HEAD when this was written: `07134436a` (2026-12-05). The upstream `STATUS.md` is generated from its ledger by `tools/status.py`; read live numbers there.

It is a readable C reconstruction of *Azure Dreams* for PlayStation, NTSC-U (`SLUS_006.14`), checked byte-for-byte against a user-supplied disc, and is independent community research unaffiliated with Konami. At the local HEAD: 21,692 registered function and data rows covering 8,285,440 bytes, 97.3% of rows byte-identical to retail, and 99.4% of classified code bytes reconstructed as C. Remaining work is typing, declarations and naming, not missing code.

### How to use it

It is the authority for combat formulas, leveling, familiars, items, dungeon and floor generation, monster behavior and spawn tables, town events, trap rooms and text codings. Standing caveats:

- Function and data names are evidence-backed reconstructions, not recovered original identifiers. Cite them as "the decomp names this X", never as the retail symbol.
- Values this repo marked provisional (TASK-006: invisibility duration, berserk x1.3, psyched-up x1.5, rocket punch formula, Killer forced crit) are what the decomp can resolve: find the code, read the value, cite the file and function, then update the doc and the task.
- Upstream renames functions and moves files as accuracy passes land (r121 renamed `create_default_state_object` to `create_circular_segment_object` and moved `depth_strip_projection_g00337.c` up to `src/dungeon/actor/`). When a citation stops resolving, look the old name up in the upstream `config/names.tsv`, which records every rename with its evidence.

Start with the mechanics guide for gameplay questions; it is written from the code with links to each function.

- `docs/guide/mechanics/README.md`: combat, leveling, familiars, items, dungeon generation, monsters, town.
- `docs/LAYOUT.md`: tree map of the reconstruction.
- `docs/guide/README.md`: reader guides per source folder.

| Source folder | Covers | Guide |
| --- | --- | --- |
| `src/slus/` | Executable and resident services | `docs/guide/slus.md` |
| `src/engine/` | Shared game systems | `docs/guide/engine.md` |
| `src/main/` | MAIN and the card server | `docs/guide/main.md` |
| `src/frontend/` | Card menus and settings | `docs/guide/frontend.md` |
| `src/town/` | Town scenes, people and shops | `docs/guide/town.md` |
| `src/dungeon/` | Floors, actors and monsters | `docs/guide/dungeon.md` |
| `src/movie/`, `src/ovmovie/` | Movie playback | `docs/guide/movie.md` |

To find the editable translation unit for a known address without the disc (stable row IDs retain disc-container and address identity): `python3 tools/source_layout.py path town/func_8008D54C`. Other entry points: `docs/BUGS.md` (known game bugs mapped to code), `docs/PLAN.md` (readability levels L0-L5), `docs/FIDELITY.md` (what scaffolding means), `docs/BUILD.md` (build proof), `docs/README.md` (documentation index).

### Building it

The full decomp build requires Linux x86_64 and your own NTSC-U BIN/CUE in `bin/` as `Azure Dreams.bin` and `Azure Dreams.cue`. From the decomp root: `bash tools/setup.sh`, then `make configure`, `make -j4`, and `make check`.

### Extracting retail disc containers on macOS

Build the patched `dumpsxiso` with CMake, Ninja and the Xcode command-line tools. From the decomp root, build the revision pinned in `tools/toolchain.lock.json` once:

```sh
lock=tools/toolchain.lock.json
src="$PWD/toolchain/src/mkpsxiso-macos"
git clone "$(jq -r .mkpsxiso.repo "$lock")" "$src"
git -C "$src" checkout --detach "$(jq -r .mkpsxiso.commit "$lock")"
git -C "$src" submodule update --init --recursive
git -C "$src" apply "$PWD/$(jq -r .mkpsxiso.patch "$lock")"
cmake -S "$src" -B "$src/build" -G Ninja -DCMAKE_BUILD_TYPE=Release
cmake --build "$src/build" --target dumpsxiso
mkdir -p toolchain/bin
install -m 755 "$src/build/dumpsxiso" toolchain/bin/dumpsxiso
```

If Git stalls fetching a pinned submodule, use the exact revision from `git -C "$src" ls-tree HEAD <submodule>` and the URL in `.gitmodules`. Export the pinned mkpsxiso checkout with `git archive HEAD` to a fresh directory under `toolchain/src/`, then populate its submodule directories from archives of the pinned revisions (for GitHub, `https://codeload.github.com/<owner>/<repo>/tar.gz/<commit>`, stripping the top-level directory). Apply the same decomp patch and build `dumpsxiso` from that directory. Both routes produced identical extracted files on Apple silicon.

Pass the path to your retail BIN directly. `extract` checks the image SHA-1 and regenerates the decomp checkout's gitignored `work/disc/extract/`, `work/disc/containers/` and `baserom/slus_006.14`. Compare all five reported container hashes with the lock before copying: `SLUS_006.14`, `MAIN_MAIN.BIN`, `TOWN_TOWN.BIN`, `DUNGEON_DUNGEON.BIN`, `OVMOVIE.BIN`.

```sh
disc="$HOME/Downloads/azure_dreams/Azure Dreams (USA).bin"
"$(mise which python)" tools/disc.py extract --disc "$disc"
```

Place the five verified files from `work/disc/extract/` in the Reimagined checkout under `.tools/disc/`, preserving disc-relative paths: `SLUS_006.14`, `MAIN/MAIN.BIN`, `TOWN/TOWN.BIN`, `DUNGEON/DUNGEON.BIN`, `OVMOVIE.BIN`. If a destination exists, compare its hash before changing anything. Maintained scripts live in `tools/`; `.tools/disc/.gitkeep` is the only tracked file under the local disc directory. Extractors with a container default use the repo-local file first and can fall back to the historical path; explicit source arguments take precedence. The raw BIN can stay where it is; tools that read the whole image use their own disc path or `--disc`.

To verify that a Reimagined extractor finds and authenticates the local `TOWN.BIN`, run this from the Reimagined root (the report goes to stdout): `"$(mise which python)" tools/extract_town_selection_table.py`

### Legal boundaries

The decomp project distributes no disc images, extracted game files, retail dumps or compiled objects. Its license (The Unlicense for project-original work) does not grant rights in Konami's material; initialized game tables remain game material (see its `NOTICE` and `LICENSE`). Here, cite decomp file and function paths as evidence. Do not copy disc-derived data or binaries from the decomp repo into this repo.

### Current work that leans on it

- TASK-002: native manual commands, costs and targets per species.
- TASK-005: original combat log texts, dictionary coding around 0xFB63E in DUNGEON.BIN, symbols D_800E0D92 through D_800E0DEA.
- TASK-006: the unconfirmed monster special values listed above.
- The trap room probabilities in [Tower.md](Tower.md), already checked against `src/dungeon/level/generate.c` (`choose_random_region_feature`, `place_room_trap_records`).

## Verified retail decode reconstruction

The original `extracted_assets/verified_decode/` scripts and reports are unavailable. The supported Python interfaces are reconstructed under [`tools/verified_decode/`](../tools/verified_decode/) from the retail NTSC-U disc, the decompilation (see above), and surviving extractor outputs. Install the verified containers under `.tools/disc/` as described above. Extractors that take a raw BIN still accept `--disc`.

### Container LZ

`verify_container_reports.decode_lz(data, limit=0x200000)` delegates to `../azure-dreams-decomp/tools/decoded/lz.py`, which implements the bitstream from `src/engine/graphics/decompress_lz.c`. It returns the decoded payload and the number of source bytes consumed through the terminator; sector padding after that stays unread. The default caps one stream at 2 MiB; callers with tighter bounds can pass them. The sibling decomp checkout is required when decoding a stream.

`run_image_load_commands.c` and `run_cd_image_commands.c` distinguish compressed writes from raw image and palette uploads. `runtime_load_packed_resource_chunks.c` advances the geometry source LBA by `0x10` per chunk and appends the decoded chunks. The Town geometry and VRAM tools follow the executable descriptors rather than searching for compression signatures.

| Retail input | Location | Recovered detail |
| --- | --- | --- |
| `DUNGEON.BIN` | File offset `0x7E4000` | Type `0x29` floor geometry: 12,031 compressed bytes consumed, 46,951 bytes decoded, SHA-256 `53c0f169aa4a75f0b16a0229025315e0e75db83b0b374c2115838b3ab1ce0824`. |
| `DUNGEON.BIN` | File offset `0x4DB800` | Koh metadata bank with 216 animation groups. Header words 3 and 7 give the texture and 64-color body CLUT offsets. Compressed body parts use texture mode 1 and CLUT `0x7A00`; equipment and callback parts are separate. |
| `DUNGEON.BIN` | File offsets `0x941F30`, `0x942000` | Beldo symbol chain and page. The page holds the 16-word CLUT at `+0x24` and the LZ stream at `+0x44`. |
| Raw disc | LBAs `6803`, `6985` | Town Koh and alternate Koh (swimsuit), from the executable table at `0x80071210`. |
| Raw disc | LBAs `0x1B8D`, `0x1BB8` | Town resources `0x3A` (Kewne) and `0x3B`. Image data starts 26 sectors after metadata. |

### Sprite metadata and CLUTs

- `parse_metadata(bank)` follows `src/engine/texture/relocate_sprite_metadata_pointers.c`: word 9 is the relocation anchor, word 0 points to the animation table, word 1 gives its entry count, and word 2 marks the end of the typed reference records. The parser subtracts the anchor when reading file offsets and preserves raw pointers in the returned records. The records follow the animation pointer table with layout `<u16 flags/ticks, u16 kind, u32 pointer>`.
- Kind 2 references a chain of 12-byte parts. `stamp_sprite_part_chain_values` walks those parts through the `0x80` flag; its runtime palette stamping is separate from the raw metadata. In extracted records `0x20` marks callbacks and `0x40` selects the resource atlas. Parts without `0x40` refer to the alternate/shared page. Texture mode is stored in texture-page bits 7-8.
- `detile_4bpp(data)` expands the `0x8000`-byte packed atlas. The 128x128 blocks appear top-left, bottom-left, top-right, bottom-right, low nibble first within each byte. The indexed image bank stores 16 palettes of 16 little-endian RGB555/STP words immediately after the atlas. `load_indexed_sprite_bundle.c` shows runtime uploads to CLUT slots `0x7A00` and `0x7980`, with an STP adjustment between uploads.
- `color(word)` expands each 5-bit channel by replicating its high bits into the low positions. This matches every RGBA pixel in the surviving Koh hit and swimsuit previews. Only the zero word is transparent; bit 15 carries the PS1 semi-transparency flag, which the PNG preview does not simulate.

### Regenerated data (TASK-025)

[`tools/regenerate_verified_decode.py`](../tools/regenerate_verified_decode.py) regenerates the data folder under `.tools/extracted_assets/verified_decode/` from the authenticated containers:

- 51 `sprites/resource_NNN/` trees (`metadata.json`, `atlas_indices.png`, `clut_rgb555_le.bin`) plus `sprites/manifest.json`.
- `report_verification/floor_tileset_type29_decoded.bin` and `parent_verified_report.json`.
- The `kcet_report.md` and `geometry_report.md` classifications.

The quarantine (resources 047, 048, 051-054) is excluded from the manifest by design. All 51 metadata fixtures, index atlases and CLUT word sets match the checked-in `Assets/AzureDreams/Sprites/DungeonCreatures` and `Sprites/Indexed` fixtures and the independent monster extractor. The type-`0x29` blob is byte-identical to the checked-in `Resources/Tower/Retail/geometry_29.bytes`.

### Limits

- The 11 KCET/TSDB/KDT2 containers were classified as audio sequence containers, not textures. A separate verification of 20 records against track lengths and container limits passed, but those reports were lost and the audit was not repeated; the KCET report is historical.
- The type-`0x29` stream decodes, but that alone does not establish mesh export, texture binding or floor rendering.
- The PSX render import rule still applies: only sprites listed in the manifest are imported (see the next section). Quarantined resources and the lost manifest and report files were outside this reconstruction.

## PSX render integration

Indexed 4 bpp sprites with their original CLUTs render through a Built-in pipeline shader that follows PS1 rules for RGB555 words, the STP bit and ABR blend modes. The code is written and compiles; GPU, import and test validation is still pending (see Validation status).

### Components and status

| Requirement | Implementation | Status |
| --- | --- | --- |
| Indexed 4 bpp Built-in shader with original CLUT | `Assets/AzureDreams/Shaders/PsxIndexed.shader` | Code written; GPU/Unity validation pending |
| RGB555, zero word transparent, black `0x8000`, STP gated by primitive | `ReadPixel`, passes `OPAQUE_TEXELS`/`STP_TEXELS` | Tests owned by the game tester |
| ABR Half/Add/Subtract/AddQuarter | `PsxIndexedMaterial.Configure/ApplyBlendState` and inspector | Blend equations implemented; do not claim bit-exact equivalence to the PS1 GPU |
| Materialize the validated banks | `Azure Dreams > Rendering > Import Verified Indexed Sprites` | Importer implemented; run it and read `Logs/PsxShaders/import-report.json` |
| Indices/CLUT without sRGB, filtering or destructive compression | `PsxDataTextureImporter`, `CreateClutTexture` | Explicit settings, including a WebGL RGBA32 override |
| Postprocess used missing URP and nonexistent properties | `PostProcessingController`, `BuiltinPostProcess.shader`, `BuiltinPostProcessProfile` | Replaced with real Built-in; needs GPU run |
| Postprocess prefab/profile had invalid GUIDs and Volume types | `PsxShaderIntegration.CreatePostProcessingAssets` | Recreates typed assets when the importer runs; old stub copied to Logs |
| `AudioImporter.spatialize` does not exist | `Assets/Editor/AudioImportPostprocessor.cs` | Removed; spatialization belongs to the AudioSource |
| AudioImporter edited a copy of `defaultSampleSettings` | Assigns `importer.defaultSampleSettings = settings` | Fixed in code |
| Test asmdefs cannot reference Assembly-CSharp | `AzureDreams.Runtime.asmdef`, `.asmref` in the second root, `AzureDreams.Editor.asmdef` | Runtime once produced a DLL in the Editor; tests/runner kept by the game tester |
| Animation/Audio/IMGUI removed wrongly from the manifest | Modules restored after confirming they exist in the installed Editor | `Library` and packages-lock untouched |

### Material contract

- Atlas `atlas_indices.png`: index byte 0-15 in the R channel, normalized by 255. It is not an albedo texture.
- CLUT `clut_words.asset`: 16x16 RGBA32 linear Texture2D. R = low byte, G = high byte of the original halfword. Row = palette, column = index.
- Transparency depends on the color word, not the index. Index 0 can hold a valid color. Only word `0x0000` is discarded.
- `0x8000` is black with STP and must not disappear.
- STP enables blending only when the primitive's `_SemiTransparency` is on.
- `Configure` and the inspector sync the fixed blend states. Changing `_AbrMode` alone is not enough.
- `SetPrimitiveColor` treats 0x80 as neutral modulation; raw-texture commands ignore modulation.
- Each bank gets one opaque material and four ABR materials, initially on palette 0. The consumer must select each part's original palette and preserve primitive order. These materials do not replace existing actor materials by guesswork.
- The API can adjust depth test/write and queues. That does not implement the PS1 ordering table.
- Blending in Linear color space does not reproduce PS1 gamma arithmetic. Even in Gamma, PS1 framebuffer quantization, dithering and rounding are not promised to be bit-exact.

### Built-in postprocess

The controller must sit on the Camera that renders the scene; the old global Volume did not work in this project's pipeline. The importer rebuilds `PostProcessingVolume.prefab` as a camera prefab with a real controller and preset. It does not instantiate it or save the open scene.

Effects: FXAA, local bloom, color adjustments, vignette, depth-only simplified AO, DOF, chromatic aberration and grain. A serialized legacy SMAA setting falls back to FXAA (it is not SMAA). MSAA also depends on Quality Settings. All effects are optional and not part of the faithful PS1 look; turn them off when comparing against the original extraction.

### Showcase builder

`Assets/Editor/PsxIndexedShowcaseBuilder.cs` captures with temporary culling-mask scene isolation (user scene objects are not rendered), restores state, and keeps the demo material GUIDs across reruns. Its proof file is `Logs/PsxShaders/showcase-parent-verification.json` (source hash, exit code, computed framing bounds, STP confirmed on palette 1 of resource 1). This is structure verification only: there is no saved scene, GPU capture or confirmed import report, and glyph framing and visual result must be observed after a run.

### Reproduce and verify

1. Let the Editor import and compile naturally (do not open a second instance on the same project).
2. Run `Azure Dreams > Rendering > Import Verified Indexed Sprites`, or create the marker `Library/PsxShaderImport.request` for an already loaded Editor bridge.
3. Read `Logs/PsxShaders/import-report.json`: status, counts, compile messages, graphics device and GPU capture path.
4. Inspect `Logs/PsxShaders/resource_001_gpu.png` and compare it with the original extraction.
5. Run the game tester's GPU/Editor tests; results must be real files, not substring inspection.

The bridge imports only the resources listed in `.tools/extracted_assets/verified_decode/sprites/manifest.json` and never the quarantine. `.tools/extracted_assets/verified_decode/README.md` documents offsets, CLUTs, loaders and the reverse-engineering corrections.

### Validation status

- `Logs/PsxShaders/implementation-status.json` and `current-csharp-graph-verification.json` record diagnostic compiles with the Roslyn compiler shipped with Unity. Runtime code, the Editor helpers (including runner and showcase) and the `AzureDreams.Reimagined.EditorTests` and `PlayModeTests` assemblies all finished with exit 0. DLLs were redirected away from the open Editor.
- That proves C# compilation only. It does not prove Editor project resolution/reimport, shader correctness, material import, GPU capture, passing tests or a WebGL build. The GPU/import fixtures still need corrected expectations, sampling and valid PNGs from the game tester.

### Not validated or out of scope

- The 11 KCET/TSDB/KDT2 containers are audio sequences (`kcet_report.md`, see Limits above).
- The type-`0x29` geometry resource was located and decompressed from DUNGEON offset 0x7E4000 (`geometry_report.md`; reproducible payload in `report_verification/`). There is no mesh export, texture binding or floor rendering yet.
- The old 128x192 grayscale PNGs and supposed 512-vertex TMDs are not validated assets.
- Floor/wall textures, original geometry, quarantined resource IDs and runtime part selection/animation need separate investigation.
- No WebGL build or browser check was run. WebGL-compatible settings are not a validated build.

## Render pipeline improvements

Planning notes for Unity 6 rendering and WebGL performance. Nothing here is applied unless stated.

### Current state

- Built-in Render Pipeline (not URP); `m_CustomRenderPipeline: {fileID: 0}` is correct. Keep Built-in for WebGL because URP has higher baseline overhead and Built-in is more compatible with WebGL 1.0/2.0.
- Quality: Very Low (`m_CurrentQuality: 5`; pixelLightCount=0, shadows=0, no AA). MT rendering enabled.
- Color space: Gamma (to be verified).
- No LOD groups, occlusion culling or lightmap baking.
- Post-processing exists (see Built-in postprocess above). Disable DOF on WebGL and use half-resolution post-processing on low quality.

### Recommended changes

1. Quality tiers. Low (WebGL fallback): 0 pixel lights, no shadows, 0 AA, 1 mip limit. Medium (default): 2 pixel lights, hard shadows, 2x MSAA, 0 mip limit. High (desktop): 4 pixel lights, soft shadows, 4x MSAA, streaming mips.
2. Texture compression. DXT5 (BC3) for RGBA with alpha, DXT1 (BC1) for opaque textures (ground, walls), ASTC for mobile/WebGL2; set `m_TextureCompression` to ASTC for WebGL. Indexed PSX data textures must stay uncompressed (see Material contract).
3. Batching and shaders. Static batching for environment (ground, walls); dynamic batching for small objects (under 300 vertices); GPU instancing on materials with repeated meshes (tiles, trees); minimize shader variants (`#pragma multi_compile` sparingly). The SRP Batcher is not available in Built-in.
4. LOD groups. Floor tileset (LOD0 full, LOD1 simplified 50%, LOD2 billboard), monster models (full, 50%, 25%), environment objects (trees, rocks, buildings). `m_LODBias` 1.0 (default) or 1.5.
5. Occlusion culling. Bake occlusion for tower floors (each is a closed room), use `Occlusion Area` components per floor, enable `m_OcclusionCulling` on the camera.
6. Lightmaps. Bake static lighting for tower interiors with low-resolution `Lightmap Parameters`; `m_LightmapBakeQuality` = 1.
7. Memory. Enable `m_TextureStreaming` for large textures; audio is Vorbis 80% (already set); consider Asset Bundles for on-demand WebGL loading.
8. WebGL. Memory size 512 MB (default 256 MB is too small); Gzip compression (not Brotli) for compatibility; enable `m_WebGLDataCaching`; enable `m_WebGLThreads` for Unity 6; Name Files As Hashes for caching.
9. Camera. Clear Flags Skybox (not solid color), near 0.1 / far 100, FOV 60, full-screen viewport.

### Implementation priority

1. Quality tiers (quick win).
2. GPU instancing on materials (quick win).
3. Static batching (moderate).
4. LOD groups (moderate).
5. Occlusion culling (moderate).
6. Lightmap baking (high effort).
7. Texture streaming (high effort).
8. WebGL memory/compression (deployment).
