# HD Art (Redesigned Art Style)

This document consolidates the HD art installed for the Redesigned art style: town exteriors, interiors, vegetation and ground, title and UI icons, the Aura Bike and effects, and the remaining-work audit. Classic always keeps the native textures, shaders and property blocks. Imagegen produced all repainted art; Python tools only register, crop, resample, transfer CLUT palettes and restore native alpha.

Common rules for every installer: native SHA-256 hashes stay unchanged, native alpha masks are restored exactly, UV layout is preserved, and earlier HD pixels outside the new patches are kept. Sources, prompts, backups and manifests live under `ArtExperiments/<Topic>/`; validation scripts and reports under `docs/validation/<Topic>/`. Python tools need Pillow and NumPy. Validation ran in the Unity Editor outside Play Mode with isolated fixtures, no save or PlayerPrefs writes, and no WebGL build, unless noted.

## Exterior and town

### Building exteriors

`tools/prepare_building_exteriors_hd.py` gathers 191 reference motifs from the minimum/maximum town captures and construction geometry. Imagegen repaints twelve reference grids plus a five-door sheet; `tools/install_building_exteriors_hd.py` registers each motif into the existing atlas layout.

`BuildingExteriorArtCatalog` maps actual native Texture2D identities to HD resources by SHA-256 (page/CLUT filenames are ambiguous between captures). `TownExteriorArtView` applies them through indexed material property blocks, preserving shared materials, effects and the Classic state, and refreshes on art-style events only. Doors keep their hinges, animations and native masks.

| Item | Value |
| --- | --- |
| HD atlases | 155 (1024 square); doors 512×1024 |
| Source-identity bindings / patches | 282 / 5,262 |
| Texture settings | mipmaps with alpha coverage (cutoff .01), trilinear, anisotropy 4 |
| Combined catalog after the fountain refinement | 328 native bindings, 176 HD atlases, 5,418 patches |

Reproduce: preparation tool, imagegen grids and door sheet, installer, then `docs/validation/BuildingExteriorsHD/Import.cs` via Unity Editor script eval outside Play Mode. Never call BuildTownMap in a test; its setup may touch player progression.

Evidence: `ArtExperiments/BuildingExteriorsHD/` and `docs/validation/BuildingExteriorsHD/`. The 176 exterior overrides are DXT5 for WebGL and RGBA32 for Standalone;

### Fountain, approach and plaza

The source mesh is `Resources/Town/Retail/Construction/fountain.bytes` (SHA-256 `325a504becce2ee14a8eb0c22dbfff207ebcd44825a5e91f6a67db2a2215a8a2`); its 20 material sections cover basin/column, plaza paving, accents, perimeter masonry and approach/channel surfaces. Two 4×4 imagegen grids gave 31 motifs; 27 were installed and four pure-grass motifs remain native. `tools/prepare_fountain_plaza_hd.py` reads the actual triangle UVs and `tools/install_fountain_plaza_hd.py` merges detail into the exterior atlases. Shared UV motifs also refine masonry elsewhere, including the upgraded house's pond; the indoor pool is outside the exterior adapter. Geometry, collision, wading heights and construction progression are unchanged.

| Item | Value |
| --- | --- |
| Affected | 154 identity-matched atlases, 292 source aliases, 487 patches |
| Water atlas | native 256×256 (three animated tiles at x128..224, y96..128, cells 32); HD 1024×1024 with identical normalized UVs |
| Shader property | `_AuthoredAtlasSize` (0 keeps the original texture-size calculation); `TownExteriorArtView` supplies the native width only in its HD override block |
| Fountain config (unchanged) | `_Crystal` 1 basin / 2 jet, jet flow 24, center (63.5, 71.5), y1.25..3.38 |
| Falling-water curtain | final alpha ×.45, only with the HD atlas override and `_Crystal` > 1.5, applied after AzureWaterStyled so foam/refraction cannot overwrite it; basin and Classic unchanged |

`TownWater.shader` samples HD pixels with direct filtering instead of interpolating four widely spaced native texels, in both URP and Built-in paths.

Evidence: `ArtExperiments/FountainPlazaHD`, `docs/validation/FountainHD`. The low incline in the undeveloped town capture sits under the fountain lot and is not the plaza access; the fountain mesh supplies the approach UVs. Rebuild: fountain tool, imagegen grids, installer, then the exterior `Import.cs`.

### Cherrl house window

Native layout: wall y0..1, window y1..2, awning y2..3 (evidence: `Assets/AzureDreams/Models/Town/CapturedScenes/ad_model_town_min/Monsbaiya.obj`, faces 121304/121305 and neighbors). A prior repair raised the opening to y1.58..2.79 and replaced the awning, producing a tall black cutout; the current repair removes exactly six overlapping triangles (lower wall, glazing face, black backing) from a private mesh copy, keeps the two native awning triangles at x14..15, y2..3, z56.25, and adds eight quads. Frame strips reuse window tile `page_8_clut_29957` (wall tile `page_8_clut_29956`). No source OBJ, prefab, shared mesh or texture is modified. `TowerGameController.CherrlFacade.cs` owns geometry and anchors; `CherrlWindow.cs` uses them.

| Value | Setting (remake choices, not native dimensions) |
| --- | --- |
| Opening | x14.08..14.92, y1.08..1.92 |
| Backing / frame / reveals | dark backing z55.94; frame and base wall z56.04 with side reveals |
| Cherrl window anchor | (14.5, 0.325, 56.02) |
| Chappy drop origin | (14.5, 1.475, 56.02) |

Depth stability: the first-visit sprite sits against the facade and the default depth rotated with the camera, cutting through the wall at oblique angles (flicker). Cherrl's setup offsets 0.04 units outward and passes the fixed wall normal to; the shader intersects depth with that plane. A zero normal keeps the old behavior for other actors.

Validation: `docs/validation/CherrlWindow/validation-result.json` and `Multi.cs`. The depth test reproduced the old cut in 24 configurations and kept the silhouette in 30 angle/tilt/projection combinations; it models the sprite/facade relation, not the full town.

### Civic planters, bridges and minigames

Redesigned only. Sources, references, UV inventories and generated art: `ArtExperiments/CivicMinigameHD`.

| Asset group | Details |
| --- | --- |
| Atlases | 30 at 1024²: roulette and betting surfaces, slot lever and symbols, stone bridges, planters and adjacent surfaces, gym emblem and dumbbells |
| Other textures | three 512² coins; one 512² green enamel texture for the live bowling ball (eyes, size, physics kept; smooth 64×32 sphere) |
| Bridge identification | Real triangles of `Monsbaiya.obj` via `(64-64*x, 64*y, 64-64*z)`, four 32² UV islands, 150 matching faces in the town catalog |
| Planter selection | Inferred from flower proximity and height (`planter-inventory.json`); includes borders, soil/roots and adjacent surfaces |
| Manifest | `installed-manifest.json`: 50 patches, 34 town aliases |

Runtime: `MinigameTextureBinding` refreshes textures on style change or streaming completion; coins use pixels-per-unit equal to texture width so world size holds from 16² to 512². `TowerGameController.CasinoHdArt.cs` draws the reels at 1× (256²) or 4× (1024²) with native-unit offsets and scroll, reading compressed textures through the GPU; `TownInteriorScene.InteriorObjectStyleRefreshed` fires after materials update so the casino can apply its animated texture, and style changes do not restart reels or the prize. `BowlingBallHdView` swaps its own mesh/material and restores originals in Classic.

Tooling, in order: `tools/prepare_civic_minigame_hd.py` and `map_civic_planters.py`; `tools/install_civic_minigame_hd.py`; `docs/validation/CivicMinigameHD/Import.cs`; `tools/stream_civic_minigame_hd.py` then `--archive` (only this task's 15 city/slot atlases, paired PNG and .meta in `docs/validation/HdMove`, bottom-up orientation fixed for those blobs only); `RefreshStreamed.cs`; `tools/check_civic_minigame_hd.py`.

Full-town captures show incorrect neighboring surfaces (bridge water and sides) from earlier HD resources; they remain open and were not replaced silently (`RenderTownIsolated.cs` recomposes this task's 14 city atlases/17 patches over native pixels for diagnosis). The art is recreated with CLUT colors transferred from sources, not extracted.

### Remaining town props: windmills, restaurant sign, interior details

Redesigned only; geometry, colliders and Classic textures unchanged.

- Windmills: seven motifs applied to 51 existing atlases, plus two 512² timber/canvas sail textures. `TownNaturalSurface` samples the painted texture only when `_UsePaintedTexture` is enabled. Eight rotors keep their position and Isaac's quest rule (flag 0x1460); appearance does not affect rotation.
- Restaurant spinning piglet: 1024×512 atlas on the same 246 vertices/82 triangles and existing animation.
- Interiors: 246 motifs from 16 generated sheets applied to 13,137 regions in 965 atlases across 42 rooms (cabinet/counter panels, hardware, wood, ornaments). Already-HD cups/bottles stay in `InteriorProps`. Selection is a triangle height/normal heuristic, so it also covers architectural surfaces.

Sources and manifests: `ArtExperiments/RemainingTownPropsHD`; `tools/prepare_remaining_*_hd.py` and `tools/install_remaining_*_hd.py` (installers read sources archived by the streaming migration).

Blob streaming: `tools/stream_remaining_town_props_hd.py` reuses functions from the shared encoder `build_streamed_hd_art.py` (it and `StreamedTextures.cs` are untouched) and rebuilds only 1,016 blobs (965 interior + 51 exterior), archiving PNG/.meta pairs in `docs/validation/HdMove/Originals` and `Metas`. Repeat: install PNGs, import in Unity, run the wrapper, then `--archive`; it replaces existing blobs, unlike the original CLI. The earlier shared blob showed a vertical flip (GPU error 59.085, or 2.699 with Y inverted); the wrapper sends rows bottom-up as `LoadRawTextureData` requires. Fixing the other blobs is a pending item; do not run the generic encoder over these files first.

Evidence: `docs/validation/RemainingTownPropsHD`; `tools/check_remaining_town_props_hd.py` verifies 1,016 native hashes, alpha and earlier HD regions in 989 backed-up atlases.

## Interior

### Furniture and small props

Redesigned uses 777 registered texture overlays across the 42 captured interior scenes (chair backs, bed/cushion fragments, cabinet panels, bookshelves, crockery shelves, tables, lamp housings, trim). Cabinet doors get recessed panels, darker inner corners and raised moldings; `InteriorObjectSurface` adds restrained relief lighting. Room geometry and collision are unchanged.

`TownInteriorScene.HdObjects.cs` resolves `Town/InteriorObjects/<interiorId>/<native texture name>` through `AssetMode.Load`. Only surfaces with an overlay use the relief shader. Classic restores the captured texture, shader and properties; the selected home wallpaper stays applied; shared source materials are never edited.

`tools/install_interior_objects_hd.py` matches exact 32px native color-index topology, transfers palette differences, preserves alpha and leaves unmatched cells native. The catalog is the 1,510 texture references in `ArtExperiments/InteriorObjectsHD/scene-textures.json`. Purchased animated furnishings are not covered (see General store).

Bottle, Glass, TableProp and SmallCloth have separate HD art under `Resources/Reimagined/Town/InteriorProps/` (2048px cap, native occupied bounds kept). `TownObjectSpriteView` caches both styles, preserves world size and pivot, and owns its generated sprites.

### Floors, walls and detail objects

Uses the same overlay path, `Reimagined/Town/InteriorObjects/<room>/<native texture name>`. No mesh, UV, collider, resident position or save data changes.

`ArtExperiments/InteriorSurfacesHD/interior-floor-wall-uv-catalog.json` inventories all 42 rooms. References come from horizontal ground faces and large vertical faces, excluding the common exterior paving pages 10/13 and including Fortune House's raised floors at heights 2 and 4: 293 distinct native color-index tile layouts, so palette variants reuse one painted reference; flat unused cells are untouched. Nineteen reference sheets (up to sixteen UV tiles each) feed `tools/install_interior_details_hd.py`; runtime atlases are 1024×1024 (native 256×256), with backups in `ArtExperiments/InteriorDetailsHD/`. Rebuild order: furniture installer first, this detail installer last.

| Object | Native reference | Notes |
| --- | --- | --- |
| Monster shop cages | page 6 CLUT 29327, x64..96 / y96..128 | Both 2×2 enclosures |
| Fortune Teller table cloth | page 150 CLUT 28992, red fabric x96..128 / y0..64 | Crystal ball unchanged |
| Jorda altar | page 21 CLUT 28739, x64..96 / y224..256 | Warm ivory stone; trim keeps authored layout |
| Temple 2 pillars | page 22 CLUTs 29130, 29133, 29131 | All eight native palette slots 33..40 covered, including palette-collapse cases |
| Interior planters | library page 21 CLUT 28865 (blue/white ceramic) | Registered via `pillars-planter-refs.json`; restaurant variants keep their palettes; foliage separate |
| Theater stage | `TheaterStageCentre=(26.5,1,14.5)`, horizontal faces at y=1 | Waxed hardwood on seven UV islands (surface slots 3, 8, 15, 16, 17, 18, 33) including floor x19..33 / z9..19; earlier high-Y candidates were furniture and were restored (`theater-stage-confirmed.json`) |

Validation (`docs/validation/InteriorDetailsHD/`): 1,331 atlases across 42 rooms, 13,575 patches, no missing overlays among 510 floor and 170 wall slots. One deliberately dark arcade backing uses only three colors in its two native cells and keeps its original pixels.

### General store, home goods and wallpaper

Redesigned only; purchase, placement, examine and animation data stay on the original sources. Total 78 PNGs.

| Group | Contents |
| --- | --- |
| Sprite sheets | 14 sheets, 134 frames (table, bonsai, plant, tiger-skin head, stuffed deer, sculpture, Something with 69 frames, TV, refrigerator, washing machine, stove, lamp, phone, trophy) |
| Mesh atlases | Nine `Town/Home/Goods/home_meshes_*` atlases enlarged 4× (beds, rugs, tiger-skin body, paintings, scrolls, poster); the 28 native meshes are kept |
| Wallpaper | 21 textures for the three styles in houses 1 and 3; house 2 keeps its single native set (wallpaper choice normalizes to the base texture, including on style change) |
| Shop icons | 33 at 256², keeping the original shared menu categories; music box HD also in `Tower/MusicBox`, world size compensated by pixel density |

The HD tiger head has exactly two eyes. Clothes, AuraBike and booster are in the catalog but are not original house decor; existing AuraBike art and the four remake-added gifts are out of scope.

Sources: `tools/extract_koh_home_goods.py` (`Town/Home/Goods/koh_goods.json`, native sheets, `Town/Home/Wallpaper`), `tools/extract_general_store_items.py`; references and prompts in `ArtExperiments/GeneralStoreHD`. Animated objects were generated as sheets in native frame order and registered into each frame's alpha box without altering the JSON; color variants come from palette transfer. This is recreated art, not extraction.

Integration: `TowerGameController.HomeGoodsHdArt.cs` handles style switches and Ready; `HomeGoodsFrames` and `HomeGoodsMaterial` use `AssetMode.Load`. Pivots and world sizes stay fixed while rects and PPU follow texture scale. `KohHomeGoodsView.RefreshSpriteFrames` keeps clip, frame, tick and elapsed time, so switching does not restart reactions. `TownInteriorScene.ApplyHomeWallpaper` uses the same path; shop icon and music box caches reset on switch/Ready. Import: NPOT preserved, bilinear, no mipmaps (avoids leaking between frames), Standalone RGBA32, WebGL DXT5, max 8192.

Reproduce: `tools/install_general_store_hd.py` (writes `installed-manifest.json`), `tools/check_general_store_hd.py` (78 resources, 134 frames, hashes, alpha), `docs/validation/GeneralStoreHD/Import.cs`; `Validate.cs` and the render scripts cover style resolution, swaps, animation state and the 16 reaction cycles in `Animations`.

### Restaurant dishes

Patty's 15 menu IDs create sprite art instead of the primitive plate fallback when art exists. Classic uses imported original pixels; Redesigned uses a painted HD counterpart. Both share canvas, pivot, scale and table position via `TownObjectSpriteView`.

Original source: `.tools/extracted_assets/spriters_resource/PlayStation - Azure Dreams - Miscellaneous - Restaurant Dishes.png`, 128×71, "Rip by Davias", SHA-256 `6763b1ecff473f83c2c2521f900077216a88a30587d5ec24332826c34b020698`. The 512×284 file in Assets is a painted interpretation, not the Classic source. `tools/install_restaurant_dishes_hd.py` records crops and hashes in `ArtExperiments/RestaurantDishesHD/native-manifest.json`.

- 12 native pictures serve 15 orders (the four sushi orders share one platter). Matching pictures to food names is visual inference, not a decoded VM picture-ID table; separate original sushi palettes are unconfirmed.
- Names and prices stay in `Town/Retail/restaurant_meals.json` (TOWN.BIN text offsets 0x569960–0x56C61A).
- HD art is sprite art (three-quarter view, thicker rims, contact shadows), not dish meshes.
- `TowerGameController.RestaurantArt.cs` loads dishes and the hunter's glass. NPC orders are three distinct random picks from the ten meals strictly below 300G; the Patty-alone event guard hides dishes with the NPCs; Patty's own order uses the selected menu ID.

## Vegetation and ground

### Vegetation and props

Reimagined uses painted rosette leaves, 33 rounded shrubs, 23 layered plants and 24 trees with solid trunks, roots, branches and clustered crowns, keeping original positions, nominal heights and the green palette. Source collision stays authoritative; Classic keeps captured geometry and materials.

`tools/build_town_vegetation.py` extracts placements from the captured OBJ into `Resources/Reimagined/Town/Vegetation/placements.json` (quarter-tile canopy tiers grouped by their narrow top tiles, trunks at original centers; two trunk-only objects kept). On town load, `BuildNaturalTownVegetation` removes only the replaced foliage/trunk faces from a runtime mesh copy and builds the new meshes, skipping lots already replaced by construction; source meshes and prefabs are untouched. Rosettes use their original atlas UV rectangle; crowns use leaf patterns without alpha cards. `TownNaturalTreeMesh` builds geometry at load, with cleanup through the construction-resource list.

Windmills: eight farm mills at X 44.5/51.5/78.5/85.5 and Z 90.5/96.5 gain four timber-framed canvas sails, hubs facing +Z. `TownWindmillRotor` turns at 22 degrees per second about that axis (top blade moves screen-right, clockwise from +Z), time-based with no Update allocation.

Guild sign: procedural timber grain, splits, worn edges and weather stains; dimensions, collider and interaction unchanged. `TownNaturalSurface` supports URP and Built-in; materials are owned by the town scene.

### Flowers

Reimagined replaces yellow, pink and white corollas with painted, layered petals in the same colors, plus painted green rosette leaves. Geometry, scale and positions stay; Classic uses the original atlas.

| Variant | Texture | Remapped region |
| --- | --- | --- |
| Yellow (left) and pink (right) | `Resources/Reimagined/Town/Flowers/TownFlowers.png` (transparent, two cells, 2:1) | Original petal UV cells of `page_8_clut_29708` and `page_8_clut_29709` |
| White (variant 3) | `Resources/Reimagined/Town/Flowers/WhiteFlower.png` (ivory petals, pale yellow-green center) | 16×16 petal cell of `page_8_clut_29710`, texel centers x=144.5..159.5, y=32.5..47.5 |

`TownFlowerDetail.cginc` does the remap in both passes of `TownCaptured.shader`; other atlas regions, leaves, stems and positions are intact. All 84 yellow, 52 pink and 48 white petal faces (16 with a one-texel shorter UV range) map within their cells. `ApplyTownFlowers` enables the replacement at town load and constructed lots use `ConfigureTownFlowerMaterial`. No per-frame C# work.

### Ground detail

Reimagined adds world-space detail to the captured terrain atlas (`page_13_clut_*`): grass blades and root shadows, limestone cobbles with bevels and worn joints, soil grit and pebbles. `TowerGameController.RetailTown.ApplyTownGroundDetail` enables the shader property on terrain slots with property blocks at town build; constructed lots enable it on their owned materials; Classic leaves it at zero. `TownGroundDetail.cginc` is shared by both passes of `TownCaptured.shader`, limits detail to nearly horizontal surfaces between -0.14 and 0.42 world units, and fades fine detail with pixel footprint to limit shimmer. No geometry or per-frame C# work.

## Title and UI icons

### Title crystal and menu

The selection crystal has a registered HD animation only in Redesigned: `Resources/Reimagined/Title/RetailEffects/Crystals.png`, 3584×1024 (seven columns by two rows), keeping the original opposite rotations, UV layout, per-frame silhouette bounds and seven four-tick durations; native 448×128 art and `data.json` are unchanged. Sources: `ArtExperiments/TitleCrystalHD/`; rebuild with `tools/install_title_crystal_hd.py`. `RefreshTitleCrystalStyle` refreshes the cached atlas on art-mode change without rebuilding flare resources or altering confirmation flights.

The main title menu has three entries: Gallery was removed from the drawn rows, keyboard wrap and dispatch, though its page stays available to internal flows. Continue availability and New Game/Continue confirmation are preserved. `docs/validation/TitleCrystalHD/Validate.cs` covers dimensions, UV cells, timing, style loads and the menu guard.

### Title lens flare, crystals and sounds

Original assets come from MAIN.BIN texture package 0x257000: ten lens-flare elements and two seven-frame crystal sequences with CLUT palettes and four ticks per frame (not generated shapes, not the generic inventory crystal). Extractor: `tools/extract_title_effects.py`. Code evidence is in azure-dreams-decomp:

| File | Behavior |
| --- | --- |
| `src/frontend/settings/create_settings_controller.c` | Creates both crystals (sequences 0x8008B270 and 0x8008B230) and the lens flare with start angle 0xE00 |
| `update_settings_effect.c` | Ten reflections on an ellipse around (160,120), angle -12 per tick, brightness ramp-up, vanish at 160 ticks; tables 0x80088790, 0x800887B8, 0x800887CC give sprites, distances and color masks (additive blending, no persistent glow) |
| `update_settings_phase_motion.c` | On confirm: horizontal speeds ±2, acceleration factor 1.125, vertical speed -4; crystals cross the screen while still spinning |
| `update_settings_menu_animation.c` | 105 ticks from end of rise to menu arrival, 96-tick confirmation, blinking selected row; sound 0x51A for Continue and New Game, 0x522 for Options (0x503/0x505 were incorrect substitutions) |

`tools/extract_retail_sfx.py --files .tools/extracted_assets/full_disc/files 51A 522` decodes the original VAB commands to preloaded WAVs; 51A lasts about 1.546 s. Validation receipts: `docs/validation/NpcRestaurant/Title-lens-*.png`, `TitleEffects-passed.txt`.

### Save progress icons

The nine badges on save/load cards use HD art only in Redesigned. `TowerGameController.SaveSummary.cs:SaveSlotIcon` loads a cached set via `AssetMode.Load` from `UI/SaveIcons`; Classic uses the serialized scene textures, and a missing HD badge falls back to its original. Order: question mark, Nico, Selfi, Fur, Vivian, Cherrl, Patty, Mia, Beldo (existing filename; the last icon, a blue-haired angry head, follows the original). Milestone bits and locked-slot logic are unchanged.

`tools/install_save_icons_hd.py` crops alpha components and packs nine 256px transparent PNGs with padding; original SHA-256 values are in `manifest.json`. Source: `ArtExperiments/SaveIconsHD`; runtime images: `Assets/AzureDreams/Resources/Reimagined/UI/SaveIcons`. `docs/validation/SaveIconsHD/Validate.cs` covers style switches, index mapping, cache reuse and fallbacks without touching saves.

## Aura Bike and effects

### Aura Bike

Purchase `aura_bike` in the general store. Interact near the parked bike outside Koh's house to mount/dismount; press T on foot in the town exterior to summon it (parks 1.25 units ahead of Koh, or under him if obstructed; disabled while riding or indoors). Parking is saved. Directions accelerate and steer; release brakes. The town jump control also jumps while riding (Koh's 1.8-unit height and gravity). The booster upgrades speed and graphics. Dismount before entering buildings or handling items; bike and booster no longer use furniture slots.

Original data: `scene_object_updates_g00578.c` has F_get_bike 13, F_get_bike_b 14, saved positions and speed caps 0x1C0000/0x260000; `initialize_effect_and_adjust_value_g01140.c` has acceleration/braking and the angular step (16 + speed)/4096. TOWN.BIN tables 800D0CC4/800D0CE8 and 800D0D0C/800D0D30 supply eight-facing parked/moving clips, palettes and ticks, reconstructed by `tools/extract_aura_bike.py` against town VRAM.

| Topic | Rule |
| --- | --- |
| Units | 64 source units/tile, 60 ticks/s |
| Steering | Input gives desired heading; angular response is 3× the original formula |
| Top speed | Regular 21, booster 28.5 units/s (80% of earlier tuning) |
| Collision | Substeps at most 0.1 units; grounded rises up to 0.65, drops up to 1.01; deep water and buildings still blocked; airborne uses walking Koh's feet-clearance and landing rules |
| Impact | Stops acceleration; speed-scaled opposite recoil and small bump; low-speed contacts are weaker (0.07-0.32 s recovery, steering allowed) |
| Reverse | Input opposite the facing (dot below -0.65) brakes to zero, then reverses without turning; half the forward max and acceleration; the nose aims opposite the requested travel (left input turns it right); obstacles are checked |
| Terrain | Next support height serves as wheel clearance (low flowers/plants, bridge-to-shallow-water transitions) |
| Jump | Measured apex 1.799995 units for bike and walking Koh; dismount waits for landing |

Dust: `AuraBikeDust` particle system with `Resources/Shaders/AuraBikeDust`: soft tan world-space puffs, up to 110 particles/s, 0.5-0.95 s lifetime, max 256, emitted only on real ground acceleration.

Rider presentation: recovered table TOWN D_800D0C50, groups 225,224,223,224,225,226,227,226 with original sequence ticks; `tools/extract_aura_bike_rider.py` installs `Rider.bytes` and `RiderTimings.json`. Koh uses these poses and hides held weapons while mounted. Vehicle and rider use the native direction order (left, front-left, front, front-right, right, back-right, back, back-left) with mirrored directions 3..5; Koh's camera-relative octants map with `(6 - octant) & 7`. The bike uses 48/1.8 PPU and a fixed sole correction from the lowest parked wheel pixel (1 pixel in the regular bank).

Sound: native `update_actor_movement_and_actions` calls SD_Call(0x60A) every 2..9 ticks by speed; the selector is extracted to `Sfx/Retail/60A.wav`. Riding retriggers one dedicated voice at that cadence, stopping on blocked movement, idle, dismount or mute.

Validation: isolated tests for mounting, speed, turning, collision, jump, reverse, terrain and summon, plus a GPU render of all eight rider/bike directions; audio verified in Play Mode. Open: riding appearance in the main scene and a full saved-game playthrough.

### Aura Bike ground contact

The bike is a camera-facing sprite whose tires sit at different image heights, while the generic shadow sat only at the lower pivot, which can read as floating. `Rendering/AuraBikeGroundContact.cs` adds soft shadows under the two or three visible tires of each HD direction. Contact points were measured on the approved art, shared by the four wheel phases, and stored in the `contacts` field of the 32 frames in `Resources/Reimagined/Town/AuraBike/Bike.json` (local coordinates relative to the pivot at 280 PPU; mirrored directions have mirrored points).

`AuraBikeSpriteView` passes the current frame to the component; in `LateUpdate` each point is projected along the camera ray onto the ground sampled by `ActorGroundShadow.GroundSampler` (orthographic or perspective). Shadows are small flat sprites created once as bike siblings, with no per-frame allocations. `ActorGroundShadow.ContactOverride` turns off the generic blob/silhouette only during HD contact; Classic, no visible source, or a disabled component restores the previous route. Contact shadows fade as the bike rises and vanish at 0.5 units of elevation.

Validation: `docs/validation/AuraBikeHD/GroundContact/Validate.cs` (projected points within 0.1 pixel across directions, phases, tilts, rotations, camera types). Contact positions are an artistic approximation, not a 3D tire model, and were not checked in a live game.

### Monster Hut aura

The Redesigned stored familiar/egg effect is a translucent world-space cylinder with upward-moving chromatic bands, a soft upper fade and fine light filaments. It is a reconstruction from the owner's screenshot and motion description, with inferred dimensions, colors and timing. Locating the authentic native effect is pending. The blue bag effect is kept separately in `ArtExperiments/FamiliarBagLightHD`. Latest adjustments (2026-11-30): radius .55 to 1 world unit (matching the pale two-tile floor pad, 2×2 bounds asserted); HD geometry anchored at floor height + .015 without inheriting the familiar's rotation; RGB ×1.3 and total alpha ×1.8 then ×2.7.

`TowerGameController.Summoning.AddStoredFamiliarLight` keeps the Classic billboard in its own child and configures `StoredFamiliarAura`; `AssetMode.Changed` switches renderer and fallback without rebuilding geometry. Animation runs entirely in `StoredFamiliarAura.shader`, referenced via `Resources/Reimagined/Town/MonsterHut/Aura.mat` so builds keep it.

`docs/validation/HutAuraHD/Validate.cs` checks spawn route, mesh, parent scales, mode switches and GPU frames. The size adjustment reran successfully; the alignment/alpha adjustment compiled cleanly but its fixture rerun is pending, so older passing results predate it.

## Remaining-work audit (2026-12-02)

A load-route audit (no art or gameplay changes; not a guarantee of visual coverage). Gaps found, all loaded through AssetMode with no local or streamed overlay:

| Asset | Path | Loader |
| --- | --- | --- |
| 26 tower backdrops | `Tower/Retail/backdrop_01..26.png` | `TowerGameController.RetailFloorMesh.cs:457/514` |
| Entrance portal | `Tower/Entrance/Portal.png` | `TowerGameController.Entrance.cs:81` (EntranceMaterial) |
| Entrance icon glow | `Tower/Entrance/IconGlow.png` | `Entrance.cs:334` |
| Entrance floor title (UI, separate from floor/wall) | `Tower/Entrance/FloorTitle.png` | `Entrance.cs:398` |
| Beldo confrontation seal | `Tower/Retail/Beldo/Symbol.png` | `TowerGameController.BeldoArena.cs:76` |
| 18 Beldo flashback illustrations (scene art, not monster sprites) | `Tower/Retail/Beldo/Scene00..17.png` | `TowerGameController.Beldo.cs:243` |
| Wreath's blanket in the prologue | `Town/Prologue/BirthBlanket.png` | `TowerGameController.Prologue.cs:516` |

Not gaps: braziers (Redesigned creates TowerBrazierFire, `RetailBraziers.cs:22–23`); interiors and facades (overlays are listed in `hd_streamed.txt`; no PNG in Resources does not mean no HD); elevator, shields, weapons, floor items, Mushroom/Soilclaw and Nyuels (alternate routes already audited); town bridges and water (HD exists; defects remain open).

Update 2026-12-02: all 49 files above now have Reimagined overlays (`ArtExperiments/HandoffRemainingHD/Guided-v1/`). GPU capture and fixture execution await a session outside Play. The Redesigned tower route uses an animated Julia fractal, so the 26 HD backdrops remain alternatives; see Tower.md.

Limits: no Play Mode, full-scene capture or WebGL build; conclusions were checked against current code and no C# changed.
