# Town locations, residents and services

Reference for the Monsbaiya town: retail layout and terrain recovery from `TOWN.BIN`, resident and character field sprites, building interiors with their collision and traversal fixes, and shop and service behavior. Addresses are NTSC-U unless stated; resident (RAM) addresses map to `TOWN.BIN` file offsets by subtracting `0x8007D760` (the load delta) unless noted otherwise.

## Layout and terrain

### Construction lots and doors

Verified against the US `TOWN.BIN` building records at `0x800D2644` (file `0x54EE4`), the parcel table at `0x800D2EA4`, `CheckBuildBuildingLand`, and the tile grid of `ad_model_town_max`. Every nonzero tile of each exterior matches its native stamp in the developed-town capture (108-236 matches per building).

| Building | Native record / stamp | Parcel footprint | Capture location / default parcel | Door | Interior |
|---|---|---|---|---|---|
| Casino | 6 / 17 | 16x14 | 24,28 / slot 4 | 32,36 | Interior_2b_casino_1 |
| Library | 7 / 22 | 12x8 | 106,62 / slot 18 | 112,69 | Interior_07_library |
| Gym | 8 / 23 | 16x14 | 88,28 / slot 7 | 96,38 | Interior_08_gym |
| Amusement center | 9 / 24 | 16x14 | 24,86 / slot 28 | 32,95 | Interior_09_arcade_1 |
| Theater | 11 / 26 | 16x14 | 40,28 / slot 5 | 48,37 | Interior_0b_theater |
| Bowling alley | 12 / 31 | 16x14 | 88,86 / slot 31 | 96,95 | Interior_0c_alley |

- The five interchangeable 16x14 parcels are slots 4, 5, 7, 28 and 31. The original check compares the building's width/height with the parcel's, excludes occupied/pending assignments and excludes the protected slot. The Library has one compatible free 12x8 parcel (slot 18) and is not one of the interchangeable projects. Upgrades, temple, fountain and racetrack keep dedicated sites.
- Earlier extracted filenames misidentified the exteriors (old theater = casino, alley = theater, library = gym, arcade = library, gym = amusement center, casino = bowling). `tools/build_construction_lots.py` uses the verified identities and supports `--only` to rebuild individual exterior assets without overwriting unrelated house repairs.
- Choosing another lot translates the geometry bounds, collision footprint, doorway and return position together. Touching a constructed doorway uses its project destination; leaving uses the translated outside point. Confirmation rechecks that the parcel is still free before charging gold.
- Save repair preserves valid explicit choices. Missing, invalid or duplicate active/pending assignments get distinct free parcels, preferring the native capture parcel. Old library lot keys no longer reserve a 16x14 parcel. No new purchase or reset is required.

### Exterior object placement

Constructed exterior objects are parented beneath the runtime object **Monsbaiya objects - original retail lots**, so positions follow the original lot records instead of a separately authored scene transform. Each eight-byte record at `0x800D2EA4` gives an x/z origin and width/height in the 128x128 Town grid; one Unity world unit is one grid cell. The runtime verifies that every rendered construction mesh covers its original lot before adding it.

| Object | Lot (slot) | Native x/z | Size |
| --- | ---: | ---: | ---: |
| Koh house upgrades | 11 | 50 / 44 | 12x14 |
| Hospital | 17 | 10 / 62 | 12x8 |
| Temple | 2 | 64 / 28 | 18x14 |
| Fountain | 16 | 56 / 64 | 16x16 |
| Racetrack entrance | 1 | 8 / 24 | 16x18 |

The six constructible buildings use the slots and coordinates of the construction table above. An older version of this table labeled those lots with the misidentified names (theatre, bowling alley, library, arcade, gym, casino); the construction table supersedes it.

### Terrain recovery

Imported layout data:

- `tools/extract_town_layout.py` authenticates `TOWN.BIN` by SHA-256, reads the native descriptor at RAM `0x800D1B64` and checks its decoded destination `0x8011AC98`, LBA 4126, extent 27 sectors. All 27 Mode-2 Form-1 sector payloads from `Azure Dreams.bin` are compared with `TOWN.BIN` `0x20C800..0x21A000` before import.
- The 55,296-byte bank is imported as `Assets/AzureDreams/Resources/Town/Retail/town_layout_bank.bytes`. The adjacent `town_layout_metadata.json` records provenance, tile pointers, dimensions, offsets, hashes, plot records and default assignment pairs.
- The non-null prefix of the table at RAM `0x800D17D8` has 33 entries; twelve reference nonempty width/height-prefixed tile blocks and the rest reference the empty block. No allocation bound is inferred from the terminator.

Town grid (`TownRetailTileGrid`):

- A 128x128 halfword grid from `town/map/initialize_building_shared_buffer.c`: shift 7, coordinate mask 127, span `0x2000`, 64 world units per tile. It must not use the dungeon's six-byte cell decoder.
- `copy_variant_building_tiles.c` supplies `ApplyPatch` / `ApplyLittleEndianPatch`: zero is transparent, six tile-ID families select variants by global coordinate parity, other halfwords copy unchanged. `grid_base.c:blit_nonzero_u16_block_to_grid` supplies `BlitNonzeroPatch` / `BlitLittleEndianPatch`: zero is transparent, nonzero IDs keep their value with no variant substitution.
- Queries reproduce the Town reader's wrapping and `0x3FFF` mask. Signed halfword world positions divide by 64 toward zero, including negatives. Managed writes validate the whole block/region before modifying the grid.
- The origin-prefixed image blitters (`blit_origin_block.c`, `blit_indexed_origin_block.c`) write caller-supplied 128-wide buffers. Their table at `0x800D1868` is not substituted for the world tile table without proving the destination/caller context.

Building layout data:

- The native initializer at file `0x1FF20..0x1FF30` references the plot table at RAM `0x800D2EA4` (file `0x55744`). Region initialization reads slots 0..32 at eight-byte stride; slot 0 is empty. The exporter keeps all 33 records, including raw kind/default bytes and the four rectangle bytes.
- `docs/TownRetailPlotLayout.svg` plots these source coordinates with labels `slot : default record ID` (no resident or building names).
- `copy_record_tail_bytes.c` initializes 34 assignment pairs from bytes +6/+7 of these records. The extra pair at save address `0x800133E6` is consumed by the special-building path of `CheckBuildBuildingLandNo`; it is not a 34th spatial plot. The referenced 32-byte building records at `0x800D2644` are preserved in the metadata with kind, dimensions, availability flag and raw bytes.

Original geometry and texture recovery:

- `tools/extract_town_geometry.py` reads the ISO9660 directory directly from `Azure Dreams.bin`, authenticates the executable and `TOWN.BIN`, checks the lookup instructions at `0x80046D70/74` and follows the type-0 record at `0x800D1E8C`. Four compressed chunks at LBAs 4463/4479/4495/4511 produce 208,084 bytes with 934 face-list pointers, 2,314 vertex records and space for 785 normal records (capacity, not an exact allocation count). The zero auxiliary offset is preserved.
- `TownRetailGeometry` loads these resources, keeps native signed coordinates (map X, map Y, height), reads each 24-byte packet's four indices, UVs, TPAGE, CLUT and control bytes, and implements native packet advancement. `render_shaded_map_tiles` jumps differently after front-facing and rejected polygons, so it is not a flat array of unconditional quads, and depth rejection can end a list. The caller supplies the projection result; PS1 projection and lighting are not reproduced.
- `tools/extract_town_vram.py` replays the image and palette writes of the four common texture banks, then the selected variant bank, in source order (variant 0: 39 commands, 110,336 known VRAM words). Every bank is compared with `TOWN.BIN`. The 1024x512 word snapshot has a byte-per-word coverage mask (untouched memory is unknown).
- `TownRetailVram` samples 4-bit indexed, 8-bit indexed and 15-bit direct pages, uses each face's CLUT, expands RGB555, keeps the STP bit separate, and distinguishes a known transparent zero from an unavailable word.

Validation: `Logs/TownRetailTerrainPlayMode2.xml` passes 40 Town cases (variant families, direct copies, negative coordinates, bounds, Resources load); `Logs/TownGeometryAndVramPlayMode.xml` passes 47/47 (adds 3 geometry cases over all 934 lists and 4 VRAM cases).

Open items:

- Not yet a complete retail Town mesh. Tile IDs still need Town-specific face/vertex/normal definitions, texture-page and CLUT bindings, and the full composition order. The exported dungeon tileset is not accepted as a Town tileset.
- The VRAM snapshot does not cover every palette/texture the geometry references. Uploads outside this routine, palette animation, PS1 blend modes and scene-specific order remain unrecovered, so it must not be presented as a complete texture atlas.
- Building identities, NPC placement/scripts and retail save progression are separate tasks. The playable demo keeps its provisional layout and the visible scene has not been replaced by the original Town mesh.

## Residents and sprites

### Retail town residents

Field sprites for residents are generated by `tools/extract_retail_town_residents.py` (validated byte-identical against the installed banks), installed as `Assets/AzureDreams/Resources/Town/Residents/Retail/<bank>.png|.json`, and played by `RetailTownResidentSpriteView` (same format as Vivian).

How a person is defined:

- 115 initializers in `TOWN.BIN` call `register_person` (`jal 0x800C3050`): `a1` = person slot, `a2`/`a3` = private tables, `sp+16` = idle/walk clip tables, `sp+20` = action clip tables.
- Slot = `F_act_<name>` - 62 (`script_symbols.h`). Confirmed visually (Barry 16, Cherrl 13, Vivian 12, cat 68, dancers 70-73, horses 75-78 with no sprite clips) and by the RainCast prologue cels matching `gigi`/`obasan`.
- Residents that share a body store `SpriteFrameState.clut` (+0x12), which `sprite_projection.c` adds to every command CLUT: Hush (+576) vs Tonka, Silver (+576) vs Dar (+704) and Romi (+0), Dr. Hal (+640) vs Grandpa (+0).
- Textures/palettes: TownCharacterPackages `resource_06` (rows 256-383 and all person CLUTs) plus `resource_01` (rows 384-511); Guy needs `resource_03`.

Unity mapping (`RetailResidentBanks.cs`):

| Unity id | Bank (slot) |
| --- | --- |
| hal | hal (23) |
| hush | hush (25) |
| silver, construction_silver, race_silver | silver (21) |
| tonka | tonka (24) |
| barry, gym_barry | bary (16) |
| coppe | koppe (27) |
| bar_barten | brten (19) |
| okami | okami (18) |
| bet, race_bet, arcade_bet | bet (49) |
| dar | der (44) |
| fon, *_fon | fon (15) |
| construction_pen | pen (14) |
| wookie (Wotta) | wata (20) |
| gym_kim_big / gym_kim_little | kimani (41) / kimotouto (42) |
| nico_dad | nikotiti (28) |
| grandpa | gigi (47) |
| aunt | obasan (45) |
| guy / wreath / weedy | gy (3) / rees (4) / wedy (5) |
| ghosh and *_ghosh* | gosh (6) |
| cat | neko (68) |
| gym_woman / gym_developer / gym_legs / gym_hunter | obasan (45) / ayasii (69) / oyaji (62) / hunter1 (52) |
| master (monster shop) | mamonoya (38) |
| bar_hunter_1/2/3 | hunter1/2/3 (52-54), order assumed |
| race_clerk / race_husband | kicca (50) / dai (35), inferred from the lobby speaker set |
| jorda | yoda (22) |
| isaac | ethrk (30): the dialogue selector at `TOWN.BIN` `0x2ADC20` tests the `Ftt_fkoya_isaku` flags for speaker 30 |
| shiela | slot 79 (no `F_act` symbol): sole speaker of the fortune-house overlay (table `0x62A408`, text `0x62C028`) |

Scene speaker tables: overlays keep a table of `(u16 speaker, u16 index, u32 script)` where the speaker id equals the person slot.

| Scene | Table | Speakers |
| --- | --- | --- |
| Gym | `0x47159C` | - |
| Monster shop | `0x601750` | - |
| Racetrack lobby | `0x4D1104` | bet, kicca, silver, dai, setumeiin, horses |
| Casino roulette | `0x451C8C` | setumeiin, dai, der, bet |
| Casino slots | `0x4598D8` | kicca, bany, romi, vivian |
| Hospital | `0x5976F4` | hush, cherrl, guy |
| Koh family house | `0x65A168` | obasan, neko, gigi, ozisan |
| Nico house | `0x65699C` | niko, nikotiti |
| Cherrl house | `0x647DFC` | cherrl, nerdia |
| Prologue | `0x3F55E0` | player, rees, wedy, niko, yoda |

Casino/gym atlases from `extract_minigame_residents.py` match their speaker slots (gambler = bet, broke = dai, woman = kicca, old man = romi, Kim = kimani). The atlases named RouletteAttendant and CasinoLoser match slots 44 and 43, so their names were swapped; `TowerGameController.Casino.cs` applies them to the right residents.

Pool scene (overlay `0x51E000`):

- Speaker table `0x520D34` lists the heroines, Ghosh, aniki/otouto, slots 83/84, kiku, miru, gigi (grandpa), narder, hunter1, obasan, oyaji, baba, and Barry with the two Kim brothers (slots 16, 41, 42 share the script at `0x8001AEF0`).
- Swimsuit package: `TOWN.BIN` `0x8B8000` (rows 384-511, palettes `0x7700`); with `resource_06` it renders the pool initializers `0x51690-0x51F08`. The extractor writes `pool_<name>` banks (aniki, baba, bary, gigi, gosh, hunter1, kiku, kimani, kimotouto, miru, obasan, otouto, oyaji, slot83, slot84).
- Text is Shift-JIS; script VA to file offset = VA - `0x80010000` + `0x5298D0`; bytecode switches speaker with `0x57 <slot>`. Lines and offsets are in `TowerGameController.PoolResidents.cs`. Barry/Kim replies ("You're so mean" vs. the three "Eeeek!") were assigned by meaning, not by decoding branch opcodes.
- aniki/otouto (Vivian-date hecklers) are extracted but not spawned; they belong to the Vivian pool event. Positions are free cells (native OSETDT positions not decoded).

Open items:

- Present in the original scenes but absent in Unity: the uncle (ozisan) in Koh's family house and Cherrl's mother (nerdia) in the Cherrl house.
- Extracted but unused because identity is unproven: hunters 1-5, mamonoya, ethrk, nouhuko, ett, romi, sinn, dai, nako, nerdia, mie, kei, setumeiin, ozisan, baba, kicca, aniki, otouto, miru, kiku, narder, oyaji, kyaku, ran/sun/min, ayasii, obasan2, odori1-4, yoda, serohiki and slots 79/80/82. Unity ids with no proven slot (chero, monster_shop_hunter, restaurant_hunter, arcade_attendant, theater_audience, pool_visitor) keep their current visuals.
- Bany (51/81) needs a scene package not yet decoded. The initializer block at file offset `0x516xx+` (palettes `0x77xx`) is the pool/swimsuit variant set, covered above.

### Vivian

`NPC_Vivian.prefab` uses a recovered field atlas and native animation data instead of the 112x128 dialogue portrait. Portraits, including the high-resolution ones, are unchanged.

- `tools/extract_vivian_town_sprites.py` reads the NTSC-U disc, verifies the `SLUS_006.14` and `TOWN/TOWN.BIN` hashes before decoding, and reuses the GPU upload decoder in `extract_town_character_packages.py`.
- The initializer at `0x800CCA64` registers person slot 12 and binds the presentation tables `0x800D6F74` and `0x800D6F7C`. Its private callback table at `0x800D6FA8` holds `0x800CCAAC`, `0x800CCB0C`, `0x800CCB6C`, `0x800CCBD0`. The common dispatcher subtracts 22 from private action IDs: `SSTP_VIVIAN_TURN_R_INIT` (22), `TURN_L_INIT` (23), `DANCE_A_INIT` (24), `DANCE_B_INIT` (25) in `azure-dreams-decomp/include/script_symbols.h`.
- Selector 6, LBA 6752, 30 sectors supplies the CLUTs `0x76C0` (head) and `0x76C1` (body) at VRAM word `(0,475)` and `(16,475)`. Selector 1, LBA 6782, 21 sectors supplies the 4bpp pieces at VRAM word `(640,384)` (TPAGE `0x1A`, UV 0-127 / 128-255). Other reserved packages reuse these VRAM addresses, so they cannot be combined indiscriminately.
- Output: 39 frames, 20 timed sequences, two RGB555 palettes and eight four-direction tables (clip names are Unity labels):

| Runtime clip | Native direction table |
| --- | --- |
| stand | `0x800D6ED4` |
| idle | `0x800D6EE8` |
| turn_right | `0x800D6EFC` |
| turn_left | `0x800D6F10` |
| walk | `0x800D6F24` |
| gesture | `0x800D6F38` |
| step_in | `0x800D6F4C` |
| step_out | `0x800D6F60` |

- Each sequence keeps per-frame ticks and its hold (`kind 0`) or loop (`kind 1`) terminator; playback uses a 60-tick timebase independent of render rate. Four-entry direction tables reuse the side chain for left/right (the source chain faces left; the view mirrors it for right). All frames share the original foot origin, including breathing and walking offsets; no cropping or per-frame bounds normalization. The extractor fails on unresolved texture/palette words, unknown commands, missing loops or cropped frames.
- Extraction output: `.tools/extracted_assets/reimagined_pipeline/TownResidents/Vivian/`.

Regenerate with `python tools/extract_vivian_town_sprites.py --install` (needs Pillow). It installs only `Resources/Town/Residents/Vivian.png` and `Vivian.json`. `NPC_Vivian.prefab` references them through `RetailTownResidentSpriteView`; `ActorLocomotionView` selects idle/walk with native offsets intact and facing is camera-relative. `PlayClip` exposes the other clips with original loop/hold behavior. The original private dance controllers also move and rotate the actor; the existing theater choreography is not claimed to reproduce them.

Validation: a Play Mode probe of the real prefab checks all 39 frames, eight clips in four directions, timings, holds, mirroring, foot pivot and walk transitions; report in `validation/Vivian/`.

### Guy

`python tools/extract_prologue_children.py --guy --install` rebuilds Guy from the authenticated executable and `TOWN.BIN` using `resource_06` texture uploads plus `resource_03` palettes. The native registration call at file offset `0x49940` registers slot 3 (`F_act_gy`); state tables are `0x800D5D18` and `0x800D5D20`.

The bank keeps all eight directions for twelve timed clips: 60 unique complete frames (the earlier four-direction export had 36). Sprite chains, offsets, UVs, CLUTs, package hashes, ticks and loop controls are in `Resources/Town/Residents/Retail/gy.json`. A 96px canvas prevents cropped parts without changing pixel scale or the grounding anchor.

`NPC_Guy.prefab` serializes the native atlas/animation bank on `RetailTownResidentSpriteView` at the same adult pixel scale as other native residents; the old static `GuyStanding.png` renderer was removed through PrefabUtility while preserving prefab identity, NPC and locomotion components. Direct prologue instantiation uses the native bank, and the initial facing is passed to the native presentation. Portraits are unchanged.

### Display monsters

- Before the racetrack is built, two Nyuel accompany `construction_silver` in town, placed within two units of his spawned position using the original ground/wall collision checks and spacing between the birds.
- Silver's house also has two Nyuel while he is its resident, on the clear floor next to him. The four named Nyuel at the racetrack keep their racing/conversation path.
- The monster shop has one Pulunpa inside each captured cage: X 19-21 / Z 10-12 and X 10-12 / Z 15-17. Floor is Y 0; the sampled collision height is the roof and must not be used as standing height.

`TowerGameController.InteriorMonsters.cs` spawns the existing prefabs through `SpawnActor`. Nyuel use the recovered directional body atlas from the racetrack, without a rider. Pulunpa use the community idle/walk sequences and original palette mapping. `TownDisplayMonster` alternates short walks and pauses inside a fixed rectangle that stays within the cage footprint; movement is reported through `ActorLocomotionView`, so turning and walking use the normal monster animation path. They are presentation actors only: not tower enemies, inventory familiars or interactive NPCs. Setup checks placement IDs to prevent duplicates; the controller's `_generated` ownership handles cleanup. No save keys, prefabs or art assets are added. Validation results are in `validation/CaptiveCreatures/`.

## Buildings, interiors and collision fixes

All interior wall and slope handling below goes through the kinematic movement code (`TownPositionOpen` / `MoveInTown` substeps and the `RetailTownGround` queries). Adding a PhysX collider alone does not change controller movement, so each fix supplies footprints or surface data to that path.

### Temple 2

`TowerGameController.TempleCollision.cs` is limited to `Interior_12_temple_2`. The captured `Resources/Town/Interiors/Interior_12_temple_2/geometry.json` feeds both the `MeshCollider` and Koh's kinematic movement.

- Faces with walkable slope (absolute vertical normal >= 0.65) give heights by barycentric coordinates and ramp gradient. The query picks the highest surface reachable within 0.4 units above the feet, so floor under elevated surfaces is kept and pillar tops are not reached by teleport. Small 0.375 internal risers in the ramp geometry allow up to 0.4 of passage when supported by the slope.
- Vertical walls are XZ segments with the triangle's vertical range interpolated at the nearest point, using Koh's 0.3 radius. This blocks walls and pillars without blocking someone standing on the fences.
- `RetailTownGround` and `RetailTownGroundOpen` use this support in temple 2. `TownPlayerPositionOpen` checks walls and the arrival surface; `TownObstacleTop` skips generic furniture recovery here. The whole model also gets a `MeshCollider` for physics queries. Leaving elevated support keeps height so gravity acts instead of snapping to the lower floor.
- Main ramps: centers x 14.75 and 31.25, z 14.375 -> 10, support y = 14.375 - z. Upper fence strips use y = 15 - z. Values come from the captured faces, not invented rectangles.
- Walking down the negative gradient triggers a slide, accelerating 2.5 to 7 units/s with substeps <= 0.08. Walking up is normal. Carrying an object, jumping or leaving the interior cancels it; reaching the floor or an obstacle clears animation and state. The seated animation reuses the casino's slide presentation. The slide itself was requested by the user; no original timing is claimed.
- Validation without Play/PlayerPrefs: `docs/validation/TempleTwo/Validate.cs` and `result.json` (ramp, fence, wall/pillar samples, 112 climb steps, 30 slide steps on both ramps; walking up does not slide). No owner playthrough was run.

### Casino 2 wooden ramp

Surface 10 of the captured room holds the original wooden incline (x14..18, z9..10, y 4..0), upper platform (x13..14, y4) and adjacent upper sloped faces. Navigation used to sample -128 (solid) in the ramp cells and recovered only horizontal furniture, so the diagonal could not be walked.

- `CasinoRamp` extracts only nonvertical wooden top triangles, excluding the taller rail caps; their barycentric heights give ground height and open-floor checks. A per-step height gate blocks entry through the underside or high sides while allowing incremental ascent. A solid underside collision mesh is generated separately, leaving the visible mesh unchanged, and is owned by the generated-geometry cleanup.
- Holding downhill (+X) on a supported slope starts a seated slide (2.5 to 7 units/s, collision-checked substeps) that stops at an obstacle or the bottom. Roulette control modes take priority.
- At the user's request `casino_broke` (the man without money) moves from catalog cell (17,17) to (17,19); other residents keep their positions.
- Validation (main Editor): 2/2 `CasinoRampTests`; `MoveInTown` walked (18.25,0.55,9.5) to the platform (13.64,4.55,9.5), slid back to (18.17,0.55,9.5), and underside entry is rejected.

### Restaurant walls

`Interior_0e_restaurant.unity` already had side-wall footprints at x 9 and x 34 and a partial rear wall at z 9. The front wall was missing and the rear spans at the windows were open. `TowerGameController.RestaurantCollision.cs` registers, after `room.CollisionFootprints` in `AdoptInterior`, a continuous rear wall (x 9..34, z 8.98..9.02) and two front spans (x 9..17 and 18..34, z 18.98..19.02). The one-cell opening x 17..18 aligns with the entry/exit mat (17.5, 18.5) and is wide enough for Koh's 0.30 radius. Side walls, furniture and the divider are kept. It applies to both Classic and Reimagined with no scene, prefab or material changes. `docs/validation/RestaurantCollision/Validate.cs` (isolated controller, no Play/saves) passed 97 wall and 20 door-path probes; no gameplay or door transition was run.

### Fortune House

Shiela uses the 3-unit conversation reach across the counter, like the other merchants. Talk-target selection does not raycast against the decorative ball, so it does not block conversation; the ball stays fixed, out of inventory and not pick-up interactive.

- Original floor from the geometry: main floor Y2, wooden stairs at X11-13 and X19-21 / Z12-14 linking Y2 to Y4, upper platform Y4. The stairs had been folded into solid rectangles and their sloped faces ignored. Heights are now interpolated on the original triangles and the platform's horizontal floors count. Roof, high ornaments and vases do not become walkable.
- The two stone side passages (X9-10 and X22-23 / Z15-17) are blocked, including during jumps. The front limit ends at the building (Z17), keeping access to the central door at (16, 16.5), plants and walls.
- Validation (isolated test with Koh's real movement; receipt `docs/validation/NpcRestaurant/fortune-access-passed.txt`) covers both stairs, the Y4 platform, blocked outer stairs, and talking to Shiela at 1.8 units with the ball present. Older validation that permitted the side stone stairs is obsolete.

### Koh home bath

The former extractor used town animation groups 204/205/207 (Koh getting into a small pot), unrelated to bathing. The native `SSTP_PLT_DM_BATH` and `SSTP_PLT_DM_BATH_TURN` callbacks select `D_800D01E0` -> `D_800D0060`, whose frame groups are 240/241; the extractor installs those static front/back bath poses. Holds and the single turn are reconstructed staging, as original bath timing is not established.

The bathroom cutaway had floor, walls and purchased decorations but no bath vessel. It now builds a hollow wooden barrel for house 1 and an oval porcelain tub for house 2 (also used by the house 3 cutaway), each with inner wall, rim and water surface. These meshes are reconstructed, not extracted PS1 props. Native house texture tiles and purchased furnishings are preserved. Koh sits at a bath-specific height with head and shoulders above the water, and the bath meshes/materials are released when the sequence ends. Validation was an isolated sequence probe of all three levels, not a saved-game playthrough (`docs/validation/NpcRestaurant/bath-updated-1.png`, `bath-updated-2.png`).

### Pool water and swimming

- Exit: restored-pool swimwear blocks leaving with the message "I need to change first." A contact latch set before the transition attempt stops held movement from restarting the coroutine or refreshing the message; walking outside the exit radius rearms it, normal clothes allow leaving, and pool reset clears the latch.
- Swimming: the old swimsuit locomotion branch returned before the swimming branch, which reused walking poses. `tools/extract_koh_swimming.py` installs 35 native frames from alternate town groups 50..54 (seven frames of six ticks in five views). Source: `SSTP_PLT_DM_SWIM` (41), callback `0x800992F8` -> `D_800D0158` -> alternate table `D_800CFFC0` = 52,51,50,51,52,53,54,53. Swimming is selected before swimsuit locomotion and normal swimsuit walking resumes on exit.
- Water: only the restored-pool material enables `TownWater`'s optional depth write, giving a stable surface before sprite rendering and hiding submerged body pixels; other town water is unchanged. The original opaque flat floor under the pool is removed from rendered geometry, exposing the reconstructed basin 1.2 units below the water. Water detection uses the captured water triangles, not rectangular bounds, respecting the shaped corners and slide inlet.
- Residents: `PoolSwimmerView` caches its room and retail view at configuration. In water the visual is offset below the surface with a bob; actor roots, navigation and dialogue reach are unchanged, and offsets restore on leaving.
- Validation (main Editor): 3 pool regression tests plus `PoolChangingRoomTests` and `DialogueChoiceCloseRegressionTests` passed (5/5); render in `docs/validation/NpcRestaurant/pool-fixed.png`. Saved-game pool events were not replayed.

## Shops and services

### General Store items

Regenerate with `tools/extract_general_store_items.py` (Python + Pillow) into `Assets/AzureDreams/Resources/Town/GeneralStore/`.

- `catalog.json` has 33 records: 31 goods from the furniture/equipment table, the Remove service and the inventory Music Box.
- 33 transparent 16x16 PNGs keyed by stable ID. The original shares five icon descriptors across records, so the house icon on furniture is the original icon, not a per-furniture thumbnail.
- English text is decoded from Shift-JIS and normalized from full-width to Unicode, keeping the disc's phrasing, line breaks and grammatical errors.
- 20-byte records at `TOWN.BIN` `0x573E4 + index * 20`: icon at halfword +2, name and description pointers at +4/+8, price at +16 (load delta `0x8007D760`).
- Icons: table `SLUS_006.14:0x8007361C`, native descriptors and the general store's original VRAM. Hashes of both binaries are verified before extraction.
- Music Box: inventory record `SLUS_006.14:0x45BFC`; name `0x8002F738`, description `0x8002F6DC`, icon 20. Its 700 G price comes from the existing stock, not from this record.

Validation sheet: `docs/validation/GeneralStore/original-icons.png`. This is only the text and menu-icon extraction. It does not replace the 3D furniture models or change the existing UI or purchase flow.

### Blacksmith Temper and Fortune Teller Charge

These are added gameplay services; original NPC dialogue is intact. Both show a confirmation, reject insufficient funds and stale selections, and consume no tower turns.

- Temper (Barry): offered alongside Buy, Sell and Farewell. Select a carried sword, shield or Trained Wand, review the resulting modifier and price, then confirm. Ordinary wands, Troll Hammers and Bow Guns are excluded. Each transaction adds exactly one modifier point, preserves identification/curse/equipped flags and cannot exceed +99. Cost follows the resulting level: +0 -> +1 costs 100 G, +2 -> +3 costs 300 G, +98 -> +99 costs 9900 G. Negative modifiers have a minimum charge of 100 G per step. Item change and payment persist together; inventory slots do not change.
- Charge (Fortune Teller): recharges carried balls at 200 G per charge, using the existing nine-charge cap, including empty balls.
- Validation: isolated probes (receipts `docs/validation/NpcRestaurant/BarryTemper-passed.txt`, `ShielaCharge-passed.txt`); the full main-scene UI was not visually checked.
