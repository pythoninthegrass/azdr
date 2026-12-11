# Sprites

This document covers the HD (Reimagined/Redesigned) sprite sheets for monsters, town residents and minigame creatures, the Koh eight-direction locomotion sheet, and the Spriters Resource asset inventory. HD art is generated with the built-in imagegen tool from the extracted native sprites; Python tools only crop, register, scale and pack it. Classic assets are never modified, and per-asset detail beyond this summary lives in each `ArtExperiments/<Name>HD/FullSheet-v1/README.md`.

## Shared pipeline and rules

### Authorship and fidelity

- All HD poses are authored interpretations guided by the extracted native sprites (`.tools/extracted_assets/rom_monster_sprites/<ID>_<Name>.png/.json`), not HD extractions. Where the native capture omits shared parts or detached effects, complete-body poses are reconstructed and called out as authored.
- Native weighted tick sequences are retained wherever the source has complete frames (idle, walk, usually attack and magic). Sleep, recoil, collapse and casting are usually authored; gameplay code still owns playback duration and effects.
- Python never paints anatomy. It slices, aligns, resizes, packs, derives masks and builds LUTs. Raw imagegen grids with direction rows or columns are transposed explicitly by the installer; padding cells are never runtime poses.
- Misfacing or low-quality generated cels (for example rear-left attacks facing sideways, reopened sleep eyes) are replaced by curated correct cels of the same view. These repeats are explicit, so an atlas pose count is not a unique-drawing count.

### Monster sheets

- Eight directions come from five authored views plus three mirrored views. Seven states: idle, walk, attack, magic, sleep, hit, defeated.
- Standard layout: 384px cells, 288PPU (existing 64PPU x 6 source enlargement x 0.75 packing), 3840px-wide atlas, 75 poses plus 5 unused padding rectangles (80 rectangles) unless the table says otherwise. Pivots are measured against the Classic retail atlas (128px cells, 16px pivot, 64PPU); the extracted pose sheets use 96px or 112px cells.
- Files: `Assets/AzureDreams/Resources/Reimagined/Monsters/HD/<Name>.png/.json`, `<Name>` variant mask and four LUTs (enemy, fire, water, wind). Selection is a species entry in `MonsterTurnSpriteView.Reimagined.cs` through `AssetMode.Load`. Classic, prefab, collider, AI and the default 16-tick fade are unchanged unless noted.
- Palette variants: one RGB mask separates the native CLUT index ramps listed in the table (neutral highlights, eyes, teeth, claws stay unmasked); four LUTs use the native genus palettes. Shared tooling is `tools/build_monster_hd_variants.py`; see Monsters-Familiars.md (HD color variants). Region splits are artistic approximations where the generated art cannot identify original texel indices.
- Import settings: atlas and mask RGBA32, max 4096, uncompressed, non-readable, mipmaps, Trilinear, Clamp, Standalone and WebGL overrides keep full size; mask linear; LUTs sRGB, no mipmaps, Bilinear. Configure import through the Editor (`docs/validation/<Name>HD/Import.cs`); never hand-edit `.meta`.
- Reproduce a sheet: `python tools/prepare_<name>_hd.py` (references), `python tools/install_<name>_hd.py` (needs generated raws), then Editor scripts `Import.cs`, `Validate.cs`, `Render.cs`, `Defeat.cs` outside Play, then `python tools/check_<name>_hd.py`.
- Inputs and evidence: `ArtExperiments/<Name>HD/FullSheet-v1/` (references, raws, prompts, 512px poses, atlas/JSON, `source-map.json`, GIF, ZIP) and `docs/validation/<Name>HD/`.

### Town resident banks

- Overlay files: `Resources/Reimagined/Town/Residents/Retail/<bank>.png/.json`, loaded by `AssetMode.Load` through the existing retail resident player and `RetailResidentBanks.Apply`/`ApplyBank`. `RetailTownResidentSpriteView.Reimagined.cs` keeps an allowlist (exact names plus `BankFor` aliases) and reloads on style change while keeping clip, ticks, facing, moving, seated, material, property block and renderer.
- Standard layout: 432px padded cells (24px margin per side), 6x original PPU (160PPU), transformed pivot and foot anchor. Native frame IDs, weighted ticks and loops are unchanged. Exceptions: Guy and Selfi use 4x, Nico and Selfi use 384px cells.
- Swimming costumes, portraits, dialogue and pre-rendered prologue stills are separate resources and are not replaced by these banks.
- Standard installer families: `tools/install_family_hd.py` (Guy, Weedy, Wreath), `install_barry_kim_hd.py`, `install_master_coppe_hd.py`, `install_tonka_pen_hd.py`, `install_jorda_fon_hd.py`, `install_prologue_children_hd.py`, plus a per-character `install_<name>_hd.py` and `check_<name>_hd.py`.
- Sizing: per-frame `frameScales` and `framePivots` metadata (supported by the renderer, no C# change) equalize apparent height without resampling pixels. Compare sizes in game units, not image pixels.

### Validation conventions

- All validation is Editor-only on inactive isolated objects and GPU preview renders. Never enter Play or touch PlayerPrefs or saves. In-game visual review is left to the owner for every asset.
- Monster battery: 896 weighted frame samples, 56 action/direction selections, 8 actual LateUpdate facings, 4 Classic/Reimagined mode switches, 4 palettes, status/frog/species guards, 16 fade ticks, 6 GPU renders (Classic, HD, fire, water, wind, damage flash). Classic and HD opaque bounds within 1px. Offline: alpha/bounds, rectangles, sequence entries, native weights, source SHA256, ZIP CRC.
- Resident battery: 384 weighted selections (768 for 8-direction banks), 4 style switches, 2 legacy-bank guards, real `ApplyBank` idempotence, 8 GPU renders (16 for 8-direction banks), HD bounds within 2px of Classic; regression against Nico, Selfi and Patty.
- Bounds are the acceptance criterion only for unchanged geometry. After a redraw that changes body scale, bounds differ from Classic by design (Ghosh v2: up to 14px horizontal; Vivian walk v3: up to 21px).
- With domain reload disabled, caches can hold destroyed textures after leaving Play; `MonsterPalettes.Recolor` regenerates them (`docs/validation/TyrantHD/PaletteCache.cs`). Force-reimport textures if an asynchronous refresh logged transient read errors (`docs/validation/GarudaHD/Recovery.cs`).

## Monster HD catalog

Species IDs are decimal (hex where noted in tools). "Regions" are native CLUT index ramps in the variant mask. Poses is the atlas pose count; sheets are 3840x3072 and 75 poses unless stated.

| ID | Monster | Sheet | Regions (CLUT indices) | Notes |
|---:|---|---|---|---|
| 1 | Hikewne | 75 | none | Four source palettes identical; fixed RGB, no masks/LUTs |
| 2 | Kewne | 100, 3840x3840, 243PPU | none | Palettes identical (asserted). Dedicated `KewneSpriteView.Reimagined.cs` |
| 3 | Dragon | 100, 3840x3840 | skin 1-6, belly 7-11 | |
| 4 | Kid | 75 | skin 1-6, belly 7-11 | Hop defeat 14 ticks, HD clip 0.5s, 5 fade ticks |
| 5 | Ifrit | 75 | red body 10-15, gold 8, 9, 10, 4 | |
| 6 | Flame | 60, 3840x2304 | blue 2-5, red cloth/shield 6-9 | Armored sword/shield monster; sleep/defeat hold idle, hit reuses attack recovery |
| 7 | Grineut | 75 | torso 17-22, mane 10-14, hind 23-25 |  |
| 8 | Griffon | 60, 3840x2304 | body 1-6, crest/wings 10-14, legs 7-9 | Sleep is a compressed-idle fallback |
| 9 | Saber | 75 | two masks |  |
| 10 | Snowman | 75 | two masks |  |
| 11 | Ashra | 75 | red/ivory 1-5, gold/brown 6-9, violet 10-12 |  |
| 12 | Arachne | 90, 3840x3456 | jade 3-7, olive 8-15, violet 19-23 | Defeat: 4 HD poses 0.5s then 16 fade ticks |
| 13 | Battnel | 100, 3840x3840 | blue 2-7, orange 8-11, magenta 12-14, silver 1 fixed | Native AnimateVanish defeat preserved |
| 14 | Nyuel | 75 + NyuelMounted 75 | blue 2-6, purple 8-12, gray 1/13-15 | Bare Nyuel used for tower and racetrack; mounted sheet unselected. Eyes are black lines |
| 15 | Death | 75 | red 2-6, bronze 7-10, gold 23-26 | Retail walk reuses idle; HD uses two leg poses |
| 16 | Clown | 70, 3840x2688 | green 2-8, blue 9-15, pink 17-27/30/31 | Pink CLUT1 staging squares in raw attacks are not anatomy |
| 17 | Univern | 100, 3840x3840 | blue 24-31, gold 2-7, green 8-15 | Collapse 4 stages 0.5s then 16 fade ticks |
| 18 | Unicorn | 75 | blue 24-31, gold 2-7, green 8-15 | Small green imp, not a horse. FlashFade 4 + 8 ticks |
| 19 | Metal | 75 | body 2-12, face 15, highlight 1 |  |
| 20 | Block | 70, 3840x2688 | body 2-12, eye 13-15 | |
| 21 | Pulunpa | 60, 3840x2304, 324PPU | green body | Opt-in shader `_HdSprite`, `_HdBodyHueShift`; see below |
| 22 | Troll | 4 x 50, 3840x1920, 384PPU | body 8,10,11,7,12; orange 4,5,9 | Unarmed/Sword/Hammer/Bow sheets; see Troll below |
| 23 | Noise | 55 + 1 pad, 3072x2688 | purple 6-11, gold 2-5 | Shares generalized `HdSpeciesName` lookup with Pulunpa |
| 24 | U-Boat | 75 | yellow 2-7, blue 8-15 |  |
| 25 | Baloon | 90 (85 + 5 pad), 3840x3456 | gold rim 2-7, red sac 8-13 | Spatial dome mask protects red-sac reflections |
| 26 | Dreamin | 75 | CLUT 8-13 (cap, feet) |  |
| 27 | Blume | 80, 240PPU | green 2-8, coral 10-15 | Roost Blume uses `SpawnActor` species 27 |
| 28 | Volcano | 75 | orange 1-6, blue 12-15 | Idle/sleep static as original; walk 8 intervals of 4 ticks |
| 29 | Cyclone | 80, eight native views, no mirrors | ramp 2-15 | Defeat is the unchanged 12-tick stretch/fade; wind renderers prepared at Start |
| 30 | Manoeva | 90 (85 + 5 pad), 3840x3456 | gold 1-8, eyes 9-13, tongue/pupils 14-15 | Mask B channel is a third ramp (shader accepts it) |
| 31 | Barong | 100, 3840x3840 | purple 11-15, gold 2-6, red 7-10 |  |
| 32 | Picket | 75 | green 1-7, coral 8-12, gold 24-28/30/31 | Theft uses the normal attack presentation |
| 33 | Kraken | 75 | two masks | Defeat uses the Kraken Hop route, never generic fade (20 native ticks) |
| 34 | Weadog | 75 | one mauve mask | Native rear-to-front direction order remapped |
| 35 | Stealth | 75 | two masks |  |
| 36 | Viper | 75 | emerald 9-14, red 5-8, belly 2-4 | HD casting visibly coils |
| 37 | Naplass | 75 | three masks |  |
| 38 | Zu | 75 | blue 11-15, gold 8-10, eyes 6-7 | Defeat 4 stages then 16 fade ticks |
| 39 | Mandara | 75 | red 10-14, gold 2-8, blue 18-24 | FlashFade 6 + 8 ticks; authored defeated sequence unused |
| 40 | Killer | 75 | green 2-6, skirt 7-10, buckle 18-22 | |
| 41 | Garuda | 75 | body 2-7, wings/beak 12-14, pink tip 8-11 | Green attack tip/anchor are fixed art; pink mask limited to lower 20% |
| 42 | Glacier | 75 | body 5-15, belly 1-4 | Ice wall is a separate object |
| 43 | Tyrant | 75 | red 10-14, gold 2-5, olive 6-9 |  |
| 44 | Golem | 75 | bronze 1-6 plus 12 as one value ramp | Generic attack route; extended punch selector not implemented |
| 45 | Maximum | 75 | anatomical RGB mask | |
| 46 | Frog | 25, 1920x1920 | none (identity LUTs, black mask) | Transform form; attack/cast fall back to idle; hop weights 2/4/6/4/2 |
| 56 | Beldo | 75 | none | Explicit `InitializeReimaginedPresentation` call in `TowerGameController.SpawnActor` (palette catalog has no Beldo entry); used by 31F vision and 40F boss |

### Monster details worth knowing

- Native source banks and cell/origin values are recorded in each sheet's `source-map.json`. Beldo: bank `DUNGEON.BIN+0x904800`, CLUT at +0x2F000, 96px cells, origin 47,57, command weights `[2,2,2,4,8,8,6,4]`.
- Defeat routes: most species keep the 16-tick fade. Arachne, Univern, Zu and Viper add an authored 0.5s multi-stage collapse before the fade; Kid and Kraken use their native Hop. Mandara, Unicorn, Ashra and Cyclone have native presenters that do not call the HD defeated clip.
- Kewne: JSON maps sparse source pose IDs to compact atlas indices; 243PPU = 54PPU x 6 x 0.75. `KewneSpriteView.Reimagined.cs` selects flight/walk, attack, cast, sleep and hit with source weights; stationary HD flight cycles wings at 8 cels/s. Height attacks reuse the standard attack art with the old vertical lunge. Gentle flight: `tools/install_kewne_gentle_flight.py` replaces 40 locomotion slots with 20 cels (five views, four wing phases twice, 6-tick weights); run it after `install_kewne_hd.py`, which alone restores the earlier flight. Species other than 2 keep the existing presentation; frog form hiding is respected.
- Pulunpa: 324PPU because the monster renderer uses 64PPU at source (the art export assumed 48PPU); ground at source row 63; approved art sheet is 8064x3072. Idle, sleep and defeat run at 8 cels/s with relative weights; move, attack and hit follow game action progress. Classic mode releases HD sprites and restores the palette; `Start` preserves an assigned palette. `_HdBodyHueShift` shifts only the green region toward pink, blue/violet and amber familiar families (artistic, not an exact indexed palette). Install with `python tools/install_pulunpa_hd.py`; import config in `docs/validation/PulunpaHD/ImportRuntime.cs`.
- Troll: runtime `Resources/Reimagined/Monsters/HD/TrollUnarmed|TrollSword|TrollHammer|TrollBow`, each 3840x1920 with 50 poses and its own mask and LUTs. `MonsterTurnSpriteView.UseEquipmentAtlas` keeps the source atlas and refreshes the overlay; `HdPresentationName` maps the source atlas identity to the equipment sheet. Weapon subtype 13 sword, 14 hammer, 15 bow (`TrollEquipmentView`). The renderer's sprite cache keys on `_hdAssetName` as well as species.  Current art is FullSheet-v2-integrated with sword v3 and bows v2. Reinstall with `tools/install_troll_hd.py`, then rerun import.
- Noise registers feet to ROM frame 0 base 59, origin 36,54, in the shared `HdSpeciesName` view.
- Manoeva: 6x native with common 512px anchor (256,440) packed to 384px; per-view pivots from the Classic atlas (feet sit 7-10 native px above its pivot). Attack uses native body groups 10-24 (four poses per view); magic reuses them. The optional HD defeat (hit, puddle stages) is not played; real defeat uses the default fade and retail SFX.
- Nyuel: the tower default is bare Nyuel (mounted selection was removed). Racing keeps separate Koh and jockey models over the HD bare body.

## Town resident HD banks

All banks: 432px cells, 160PPU (6x), native clips and ticks preserved, Classic bytes verified by SHA256. Frames is native frame count; Dirs is 4 or 8.

| Bank | Character | Frames | Dirs | Atlas | TOWN.BIN initializer / tables |
|---|---|---:|---:|---|---|
| obasan | Aunt | 21 | 4 | 3456x1296 | 0x4D314 / 0x800D66E8, 66F0 |
| gigi | Grandpa | 21 | 4 | 3456x1296 | 0x49740 / 0x800D5AC8, 5AD0 |
| silver | Grandpa, light blue | 21 | 4 | 3456x1296 | 0x4EAF0 (slot 21, CLUT 576) / 0x800D6C4C, 6C54 |
| bary | Barry | 21 | 4 | 3456x1296 | 0x47e60 (slot 16) / 0x800d5328, 5330 |
| serohiki | Chero | 28 | 4 | 3456x1728 | 0x51fa8 (slot 37) / 0x800d7c7c, 7c84 |
| cheril | Cherrl (hat) | 39 | 4 | 3456 wide | 0x48b6c (slot 13) / 0x800d56fc, 5704 |
| cheril_window | Cherrl, shawl | 21 | 4 | 3456 wide | 0x48964 / 0x800d55a0, 55a8 |
| cheril_bed | Cherrl, holding gray Chappy plush | 21 | 4 | 3456 wide | 0x489ac / 0x800d55e8, 55f0 |
| cheril_recovery | Cherrl, recovery | 25 | 4 | 3456 wide | 0x489fc / 0x800d5624, 562c |
| koppe | Coppe | 21 | 4 | 3456x1296 | 0x49E44 / 0x800D5F68, 5F70 |
| fon | Fon | 36 | 4 | 3456x2160 | 0x49698 / 0x800D5A50, 5A58 |
| far | Fur | 30 | 4 | 3456 wide | 0x48db0 (slot 9) / 0x800d5958, 5960 |
| gosh | Ghosh | 45 | 8 | 3456 wide | 0x497f0 (slot 6) / 0x800d5bd8, 5be0 |
| gy | Guy | 60 | 8 | 4x scale | registration 0x49940 (slot 3) / 0x800d5d18, 5d20 |
| yoda | Jorda | 37 (33 + brow frames 33-36) | 4 | 3456x2160 | 0x47EA8 / 0x800D53C4, 53CC |
| kimani | KimBig | 21 | 4 | 3456x1296 | 0x49db4 (slot 41) / 0x800d5ef4, 5efc |
| kimotouto | KimLittle | 21 | 4 | 3456x1296 | 0x49dfc (slot 42) / 0x800d5ef4, 5efc |
| mamonoya | Master | 21 | 4 | 3456x1296 | 0x4D6E0 / 0x800D6824, 682C |
| mia | Mia | 36 | 4 | 3456x2160 | 0x4ac64 (slot 10) / 0x800d62d8, 62e0 |
| niko | Nico | 48 | 4 | 3072x2304, 384 cells | 0x4c07c (slot 11) / 0x800d6568, 6570 |
| paty | Patty | 36 | 4 | 3456x2160 | 0x4d95c (slot 8) / 0x800d6988, 6990 |
| pen | Pen | 21 | 4 | 3456x1296 | 0x4fd70 (slot 14) / 0x800d7238, 7240 |
| selfy_equipped | Selfi (town and tower) | 48 IDs, 36 unique | 4 | 3072x2304, 384 cells | DUNGEON resource 50, bank 0x177d800; clips idle 33, walk 18 |
| tonka | Tonka | 21 | 4 | 3456x1296 | 0x4d800 (slot 24) / 0x800d6824, 682c |
| vivian | Vivian | 39 (36 + foot-tap 36-38) | 4 | 3456x2160 | 0x4f334 (slot 12) / 0x800d6f74, 6f7c |
| wedy | Weedy | 45 | 4 | 432 cells, 6x | 0x4fed8 (slot 5) / 0x800d72fc, 7304 |
| rees | Wreath | 24 | 8 | 432 cells, 6x | 0x49e8c (slot 4) / 0x800d600c, 6014 |
| YoungKoh | Young Koh (prologue) | 8 poses | 4 | 96px native | 0x4f134 / 0x800d6e90, 6e98 |
| YoungNico | Young Nico (prologue) | 13 poses | 4 | 96px native | 0x4eecc / 0x800d6df8, 6e00 |

### Resident rules and per-character facts

- Each bank resolves through `RetailResidentBanks.Apply(instance, bank)`; `BankFor` aliases cover `construction_*` IDs. Tables and slots are recorded in each JSON's source metadata.
- Frame scale calibration: Grandpa (`gigi` frames 0-6, front) 211.5px equivalent = 1.321875 units; Aunt (`obasan` frames 7-13, profile) 267px = 1.66875 units; Patty 27 walk/blink poses 297px; Mia 264px = 1.65 units; Ghosh v2 278px = 1.7375 units, foot offset 0.05. Pixels are not resampled.
- Elders: `tools/calibrate_elders_hd.py` measures alpha >= 128 on unaffected neutral poses; backup in `ArtExperiments/EldersHD/ScaleConsistency-v2`; the elders installer reapplies it. Three RainCast overlays per elder (`StreamingAssets/Media/Reimagined/Title/RainCast/<Name>Front|Side|Back.png`) cover the prologue; canvas and bounds are 6x, world height unchanged.
- Silver is the light-blue Grandpa variant used by the homecoming scene (`Apply(instance, "silver")`); green `gigi` and Classic `silver` stay byte-identical. There are no `construction_silver`/`race_silver` aliases; `RaceLobby` maps `race_silver` to `race_host`/`der`, which is untouched. Install and check: `tools/install_silver_hd.py`, `check_silver_hd.py`.
- Cherrl variants load only through the retail allowlist; existing CherrlWindow and CherrlWalk bank switches are unchanged. Tools: `tools/install_cherrl_hd_variants.py`, `check_cherrl_hd_variants.py`; art in `ArtExperiments/CherrlShawlHD|CherrlChappyHD|CherrlRecoveryHD`.
- Jorda: scale per view without a head normalizer (silhouette top is the staff); height calibration 1.015, anchor +2px. Brow idle (BrowIdle-v2): only the brow region varies (four variants in frames 33-36 over frame 2 front/7 profile; back uses 12); `tools/install_jorda_brow_idle.py` (`--check`) reproduces it. `PlacePrologueActor` applies the `yoda` bank only when Jorda is created in Redesigned; switching to Classic restores the native bank. Fon accepts bank IDs `fon` or ending in `_fon`.
- Patty: exact name `paty` in `HasHdResidentArt`; shares reload logic with Nico and Selfi. Front hair is stable (StableFrontHair-v2): left cel frame 3 is the approved reference; front walk 0-6 and idle 3/21/22 share its head and hair, with a closed-eye patch for 22; special actions 23-25 and all side/back poses unchanged (`tools/stabilize_patty_front_hair.py`).
- Mia (StableAnimation-v2): idle is neutral/blink only, ticks [80,80,8,80]; arm movement lives in explicit actions. `tools/install_mia_stable_hd.py`, `check_mia_stable_hd.py` (height dispersion and foot/center deviation zero within 1e-6). Editor validation (`docs/validation/MiaHD/StableAnimation/Validate.cs`, `Spawn.cs`, `Render.cs`) was pending when last recorded.
- Vivian: FootTap-v2 idle adds frames 36-38 (two short toe taps of one boot in a 2.5s cycle; `tools/install_vivian_foot_tap.py --check`). WalkGrounded-v3 redraws poses 3-17 at a fixed visible sole and alternating front/back contacts (`tools/install_vivian_grounded_walk.py`). World placement: `VivianWalkGroundPosition` uses `TownTerrainHeight` with NPC offset 0 and Koh offset 0.55; `TownStories` selects HD `Vivian_variant0/1` and maps expression 3 to `VivianRetail_variant2`.
- Nico and Selfi calm idle: rest 3.4s, short variation 0.133s, return 0.6s (cycle 4.133s); back stays one pose. Nico frames: 42/43 front, 44/45 profile, 46 back; Selfi: 0/2 profile, 4/6 front, 8/10 mirror, 12 back. `tools/calm_heroine_idle.py`. Selfi PPU 106.6667, 4x scale (96 to 384), ground 16, hat mask normalizes scale. The resident view has an optional `pixelsPerUnitScale` (default 1); Trilinear applies only to `niko` and `selfy_equipped`.
- KimBig and KimLittle gym aliases: `Town/Residents/KimBig` and `KimLittle` Classic PNG/JSON are byte-identical copies of the `Kim` minigame resource (1024x384, NPOT scale None; import via `docs/validation/BarryHD/ImportGymClassic.cs`, copying native TextureImporter settings); HD reuses the 21 painted poses with the gym's 3 clips. `ApplyNativeMinigameResident` picks the alias by NPC ID. All 21 Kim cels match retail pixels at offset (32,58), proving the pivot conversion.
- Young Koh and Young Nico load through `TownCharacterSpriteView.TryCreateRetailPrologueChild` and `AssetMode.Load` (4x PPU multiplier, 192PPU when original is 48); repeated side-facing pointers preserved and no front/back art invented. Installer: `tools/install_prologue_children_hd.py`.
- Legacy-guard fixtures must select Classic explicitly now that `nikotiti` and `pool_paty` have HD overlays.

### Remaining NPC overlays

71 retail banks (1,419 poses) and nine arcade/casino banks (183 poses) have HD overlays, so every Retail bank now has one. 48 new imagegen sources plus the SlotAttendant source; aliases reuse art only when native bank pixels are identical (for example `hunter2`/`hunter4` use `bet`; `aniki`, `ayasii`, `ethrk`, `oyaji`, `ozisan` use `tonka`; `odori2-4` use `odori1`; `pool_kimotouto` uses `pool_kimani`). Pose counts: most banks 21; `kei`, `mie`, `odori1-4`, `selfy` 33; `neko` 9; `roost` 3; most `pool_*` banks 15 (`pool_cheril` 21). Overlays live under `Resources/Reimagined/Town/Residents/`; the allowlist and path resolver in `RetailTownResidentSpriteView.Reimagined.cs` were extended. `Kim.json` and `Vivian.json` at the Residents root are legacy banks with no literal script references.

Config: `ArtExperiments/RemainingResidentsHD/config.json`; frames in `ArtExperiments/Resident_<bank>HD/FullSheet-v1`. Tools: `tools/install_remaining_npcs_hd.py`, `install_npc_minigame_hd.py`, `install_slot_attendant_hd.py`, `check_remaining_npcs_hd.py`. Evidence: `docs/validation/RemainingResidentsHD/summary.json` and `Minigames/minigames-result.json`.

## Minigame and arcade creatures

- Mushroom (bowling pins): 29 poses, six native clips, atlas 4096x2048, 512px cells, 192PPU, installed at `Resources/Reimagined/Town/Minigames/BowlingPins`. Native chains in TOWN.BIN: idle 0x800F29B4, settle 0x800F2A34/2A5C, hit 0x800F2AC4, reactions 0x800F2B04/2B2C. `TowerGameController.Bowling` replaces primitive pin models with `ArcadeOriginalSpriteView` for 16 pins on 2 lanes at 0.55 scale; scoring and trajectories unchanged.
- Takopoo: nine poses, atlas 1536x1536 (3x3 cells of 512px), 192PPU (8x the original 24PPU), origin 256/384; native idle 0x800F7968, reaction 0x800F79E8 in `Animations.json`, 60-tick timing. Overlay `Resources/Reimagined/Town/Minigames/TakopooOriginal/{Sprites.png,Animations.json}`.
- Soilclaw: ten poses, atlas 1536x2048 (3 columns, 512 cells), 192PPU, origin 256/384; native idle 0x800f7dfc, reaction 0x800f7d64, emerge 0x800f7dd4. Overlay under `Town/Minigames/SoilclawOriginal`.
- `ArcadeOriginalSpriteView` supports optional `pixelsPerUnit` (legacy fallback 24), listens to `AssetMode.Changed`, reuses its visual, releases old sprites and keeps reaction name, time and ink. Tools: `install_takopoo_hd.py`, `install_soilclaw_hd.py`, `check_*`. Validation lives in `docs/validation/MushroomHD`, `TakopooHD`, `SoilclawHD`.
- Arcade visitor: `SetupArcade` attaches `ArcadeVisitorArtView` to `arcade_visitor` in both arcade rooms; loads `Town/Residents/ArcadeVisitor` under Reimagined only and restores the prefab renderer and humanoid state on Classic. 21 poses reuse native `nikotiti` idle/walk timing; added cat-ear cap and cheerful expression, no sword. `nikotiti` assets used by Nico's father are unchanged.

## Koh redesigned locomotion

Current state (2026-12-02, "Stability-v1"): the Koh HD locomotion sheet has eight directions, 128 locomotion slots (80 drawn poses plus 48 mirrors) with eight distinct phases per cycle, and the 8 original idles.

- Runtime sheet: `Resources/Reimagined/Tower/KohLocomotion.png`, 3264x1536, 17x8 cells of 192px (136 poses: per direction 0 idle, 1-8 walk, 9-16 run), containing 85 drawn poses plus 51 mirrors. JSON: PPU 144, pivot 96/33, rows 8, `rowByOctant=[4,5,6,7,0,1,2,3]` (rows south, southwest, west, northwest, north, northeast, east, southeast), `walkRate` 8, `runRate` 10. Native 48PPU scale preserved.
- Walk and run frames were corrected with imagegen using the same idle per view as head identity. Registration is uniform on the hair anchor with one common support per cycle; height is not recomputed from each foot. Measured anchor X/Y amplitude fell from 5.5/17.81px to 1.5/1.02px at the 192 atlas. Source and prompts: `ArtExperiments/KohHDBase/Stability-v1`; tool `tools/stabilize_koh_gait_hd.py`; evidence `offline-result.json` and `docs/validation/KohHD/Stability`. Silhouette checks do not substitute for a continuity review of the generated details.
- Earlier guided sheet (2026-12-01): 85 base poses (5 views x idle + 8 walk + 8 run), 15 approved plus 70 generated, working source 8704x2560 with 512px cells in `ArtExperiments/KohHDBase/FullSheet-v1` (backup of the previous PNG/JSON/metas in `FullSheet-v1/Before`). It passed 85/85 IoU >= 0.80 and 544 selections; previews are `walk-eight-directions.gif` and `run-eight-directions.gif`.
- Earlier layouts (v12 at PPU 160, Patty/Guy style, alternating-gait v2 with `tools/install_koh_alternating_gait.py`) are superseded.
- Loader rules: HD body does not mirror explicitly drawn directions. Classic keeps its original 5-row atlas with mirroring and 10/15 timing. Attack, lift, swim, sleep and other actions without HD sheets keep existing sprites. Equipment pose and pivot index stays in the retail 5-row space; hands and weapons keep their own per-octant mirroring; level-up uses the correct HD row. Style switches in session are supported; the cache is built once and freed on destroy.
- Importer: Default texture, alpha is transparency, Bilinear/Clamp, no mipmaps, ReadWrite or NPOT scaling, max 4096, RGBA32 on WebGL and Standalone (`docs/validation/KohHD/Import.cs`, set for 1536 height). Validation: `Validate8Directions.cs`, 544 pose/direction combinations across Classic, Reimagined, Classic, Reimagined, outside Play. A UAC0005 warning from `PipelineDisconnectedResponseTests` is out of scope (see Runtime-and-UI.md, pipeline disconnect fix).
- Separate action sheets (attack, sit/eat, stand/carry/push, fall/sleep, hit reaction, egg warming) are delivered as art only in `ArtExperiments/KohActionsHD/Guided-v1`: 150 unique drawings covering 257 source positions, 8x masters, compact 3x versions, eleven GIFs and prompts (see the README and `final-validation.json` there). They are not installed. Integration requires adapting loaders to HD cells and validating equipment and pivots in the Editor.

## Spriters Resource and bundled assets

Spriters Resource PNGs (109) are in `Assets/AzureDreams/SpritersResource/`: 20 tower-floor textures (1F-2F through 38F-39F, 256x256 RGBA); characters Koh, Selfi, Ghosh, Nico, Weedy, Jorda, Guy, Wreath, Young Koh, Young Nico, Cherrl, Chappie; monsters Beldo, Kewne, Trolls; UI (fonts, minimap, open bag); miscellaneous (angel, cat and bird, credits, mugshots, pots/table, dishes, title screen, monster portraits, Koh status faces, tower elevator); and familiar portraits 1-50.

Tower floor themes (materials `Floor_<Theme>.mat`, `Wall_<Theme>.mat`, `Sky_<Theme>.mat`): StoneDungeon floors 1-10, CrystalCave 11-20, LavaChamber 21-30, IcePalace 31-40, DarkTower 41+.

- Floor tileset (proprietary 0x29 format): `Assets/AzureDreams/Models/floor_tileset.obj` (165 vertices, 22 normals, 582 faces); five theme prefab variants `Assets/AzureDreams/Prefabs/Ground/Floor_Tileset_*.prefab`; raw data `extracted_assets/verified_decode/report_verification/floor_tileset_type29_decoded.bin` (46,951 bytes).
- FX: six particle prefabs in `Assets/AzureDreams/Prefabs/FX/` (`FX_Fire`, `FX_Smoke`, `FX_Dust`, `FX_Lightning`, `FX_Water`, `FX_Magic`) with materials `Assets/AzureDreams/Materials/FX_*.mat` (additive for fire, lightning, magic; alpha blend for smoke, dust, water).
- Environment props (14 prefabs) in `Assets/AzureDreams/Prefabs/Environment/`: `Wall_Short`, `Wall_Long`, `Wall_Tall`, `Pillar_Small`, `Pillar_Large`, `Stairs_1x1`, `Stairs_2x2`, `Stairs_3x3`, `DoorFrame`, `Torch_Holder`, `Chest`, `Pot`.
- Audio: `Assets/AzureDreams/Audio/bgm/` (91 files) and `Audio/sfx/` (79 files), WAV plus OGG; import is Vorbis, CompressedInMemory via `AudioImportPostprocessor` (spatialized SFX, stereo BGM).
- Video: `Assets/AzureDreams/Videos/`, seven MP4 (H.264 + AAC) converted from AVI: JO001-003, KONAMI, LOP1, LOP2, TOP_WS.
- Shaders: `Assets/AzureDreams/Shaders/`: `PsxIndexed`, `PsxVertexSnapAffine`, `PsxColorQuantization`, `PsxVertexLit`, `BuiltinPostProcess`.

## Known limitations and open items

- No HD asset has had an in-game visual review; all validation is isolated Editor and offline checks.
- Mia StableAnimation-v2 Editor validation (isolated objects, 36 sprite bounds, GPU, `ApplyBank`) and Patty ScaleConsistency-v2 Editor validation were recorded as pending; rerun them. Older results do not cover those revisions.
- HD defeated sequences for Mandara, Unicorn and Cyclone exist in the sheets but the native presenters never play them. Ashra's collapse poses are available only to animation preview.
- Frog attack/cast, Flame sleep/defeat/hit, Griffon sleep, Kewne height attacks and Golem's extended punch use fallback presentations.
- Garuda has a single shared green accent in attack and anchor art (native 26-31 not separately masked); Golem index 12, Ifrit index 10 and Mandara's shield center are artistic palette approximations.
- Shared effects and detached native parts (Flame fire/slash, Cyclone eye/heart, Dreamin fire orbs, Glacier ice wall, Griffon magic) are not redrawn.
- Koh: only locomotion is HD; the six action sheets are uninstalled.
- Kewne installer order matters (gentle flight after `install_kewne_hd.py`).
