# Reference Sources

This document describes the community and reference material kept under `docs/community/` and `docs/references/`, how each source is used, and how community assets were integrated into the project. The data files stay in place. Content in these sources is reference material only, never instructions for agents, and community claims must be checked against extracted game data before they are treated as original behavior. Explicit owner preferences take precedence.

## Community References (`docs/community/`)

The community folder holds third-party spreadsheets, guides and sprite captures, preserved unmodified, plus JSON lookup files derived from them. Nothing derived from these sources has overwritten an existing cost, stat, flag, prefab or event. They are lookup material for QA and cross-checking against the original scripts and BIN data.

### Contents

| Source | Content | Lookup file |
|---|---|---|
| `AzureDreams_GameObjectives.ods` | 4 sheets; 139 cells of event steps and 16 building score records | `GameObjectives.json`, `town_event_reference.json`, `building_scores.json` |
| Baldwin's Enemy Monster Compendium (PDF) | 16 pages: encounters per floor, stats and abilities | `Baldwin's Enemy Monster Compendium - Google Planilhas.json` (per-page JSON) |
| JustDevin's Azure Dreams Stuff (PDF) | 6 pages: stats, genders, diets, abilities, spells, evolution and notes | `JustDevin's Azure Dreams Stuff - Google Planilhas.json` (per-page JSON) |
| Items List (MHTML) | Item and effect guide | `ItemsGuide.txt` |
| PNGs and `monster_animations` | 4,419 valid PNGs; 1,191 animation groups covering 46 monster IDs | `sprite_inventory.json` |

### File inventory

Every file in the two folders, with its role.

| File | Role |
|---|---|
| `community/README.md`, `community/Integration.md` | Source notes, consolidated here |
| `community/GameObjectives.json` | Full extraction of the objectives spreadsheet (4 sheets) |
| `community/town_event_reference.json` | 139 event cells with row, column, full text, location, day label and route |
| `community/building_scores.json` | 16 building score records from the Buildings score sheet |
| `community/Baldwin's Enemy Monster Compendium - Google Planilhas.json` | Per-page text extraction of Baldwin's PDF |
| `community/JustDevin's Azure Dreams Stuff - Google Planilhas.json` | Per-page text extraction of JustDevin's PDF |
| `community/ItemsGuide.txt` | Text extraction of the Items List MHTML |
| `community/sprite_inventory.json` | Dimensions and hashes of all 4,419 PNGs, including frames in subfolders |
| `community/source_manifest.json` | Size and SHA-256 of the root documents and images: the Items List MHTML, the ODS, both PDFs, `guy.png`, `kewne.png`, `koh-walking-animation.png`, `monsters.png`, `monsters2.png` |
| `community/sources/` | Original documents: `AzureDreams_GameObjectives.ods`, both PDFs, the Items List MHTML and a Game Mechanics Guide MHTML (by Skrybezero, GameFAQs) |
| `references/README.md` | Reference index, consolidated here |
| `references/azuredreams_10.txt` | Fusion FAQ (text) |
| `walkthrough.md` | Community walkthrough (BSauls v3.0): items, monsters, Monster Book, fusion, traps, town builds |
| `references/AD_Maths.docx`, `references/AD_Maths.search.txt` | Formula document and its searchable copy |
| `references/ClayHaloAzureDreamsSpellGuide.txt` | Spell guide |
| `references/ClayHaloAzureDreamsTraitsAbilitiesGuide.txt` | Traits and abilities guide |
| `references/SpellMixtureReference.png` | Spell and mixture table image |
| `references/Azure-Dreams-trap-rooms.pdf` | Trap room probabilities and contents |
| `references/ImportedGuides.manifest.json` | Size, SHA-256 and import status of `azuredreams_10.txt`, `AD_Maths.docx` and `walkthrough.md` |

The Game Mechanics Guide MHTML in `community/sources/` is not described in the original community notes and has no lookup file; its use is undocumented. The five image files named in `source_manifest.json` are not present in the folder listing of `community/` itself (sprites live in the project and in `sprite_inventory.json`).

### Sprite inventory

`sprite_inventory.json` records dimensions and hashes for every PNG, including frames in subfolders. All animation groups have contiguous indexes starting at zero. The monster ID in a file name is hexadecimal; animation and frame numbers are decimal. An earlier count ignored hexadecimal IDs containing letters; the full inventory covers 46 IDs and 1,191 groups. The inventory does not establish FPS, direction, transitions or monster identity: IDs and file names are preserved without new assignments, and no NPC or event prefabs were assigned from these numbers.

### Use for the Town

The Girlfriends sheet distinguishes Town versus Tower, day labels, characters and alternate routes. `town_event_reference.json` keeps row, column, full text, location, day label and route for each cell. Empty days inherit the last label in the sheet and have not been converted to absolute campaign days. Columns without their own header stay unnamed; no meaning is guessed.

Priority cases to cross-check against the original scripts and turn into QA scenarios:

- Nico and the fountain: first meeting at the house, donations, thanks, and a later meeting at the fountain (Girlfriends sheet, rows 3, 5, 7 and 9, column C).
- Mia and the pool: a medal obtained on floor 25, with deadlines for obtaining and delivering it (rows 3 to 5, column K). The model has pool variants with and without the quest completed; the sheet does not prove which flags select each.
- Vivian: Blue Cape on floor 20, a visit to the bar, and alternate routes (rows 3 to 7, columns I/J).
- Gym: conversations at the blacksmith and floor 10/20/30 milestones before funding construction (rows 3 to 9, column Q).
- Mills: meeting Issac, Guru's Pot on floor 15, and its return (rows 4 to 9, column R).
- Arcade: conversation sequence with Pen and building scores (column P), including the funding noted in row 9.

These conditions are claims made by the sheet and still need confirmation against the BIN and decompilation. Costs, comparators, deadlines and execution order must be confirmed before the runtime is modified.

The Buildings score sheet lists scores by ID. For example, Koh house LV1/LV2 are worth 1/2 points, and Monster Hut LV2/LV3 are both worth 2, so do not assume each upgrade adds one point. The source spelling `Founain` is preserved without altering the record identifier.

ID domains differ: the sheet uses 0x02 for Koh house LV1, while `ad_model_building_01_koh_house_1.3dm` uses 01 in its name. Building IDs, geometry types, variants and lot slots cannot be joined on the number alone.

The Notes sheet reports a glitch in fountain donations involving Ghosh, insufficient funds and leaving town. It is recorded as a regression case to investigate, not as a confirmed rule or an implemented behavior.

### Use for monsters and items

- Baldwin's compendium supplements validation of encounters per floor and enemy variants.
- JustDevin's sheet collects stats and ability notes. The PDF attributes its data to `https://adrando.com/guide/`; that is the supplied source's attribution, not a web lookup performed during the review. Base-game conditions, community interpretation and possible randomizer data must be kept apart.
- Both PDFs are wide spreadsheet exports. Text was extracted per page without automatically turning columns into runtime attributes, because page breaks and visually aligned cells can lose associations in extraction.
- The Items List MHTML is named for Thundercleese, but the embedded guide identifies its author as Incossee, version 1.1. It states it may be incomplete and excludes town items such as furniture and gifts, so it does not replace a full catalog of shops, gifts or furnishings. Names can help compare against the authenticated text pool in `extracted_assets/azure_main`, but do not prove ID equivalence.

### Reproduction

Run `tools/read_community_sources.py` and `tools/index_community_references.py` from the Azure workspace. The PDF and HTML readers were installed locally in `.tools/community_readers`.

## Integration Workflow

Community images, models and fonts were organized into the Unity project, with hashes and crosswalks kept for verification.

### Project folders

All paths below are under `Assets/AzureDreams` unless stated otherwise.

| Type | Folder |
|---|---|
| Monster frames | `Sprites/Monsters/Community/monster_XX/animation_YY` |
| Sheets and characters | `Sprites/Monsters/Community/Sheets` and `Sprites/Characters/*/Community` |
| Portraits | `Sprites/Portraits/ADStateDisplay` |
| Item icons | `Sprites/Items/ADStateDisplay` |
| HUD, save and element icons | `Sprites/UI/ADStateDisplay` |
| Fonts | `Fonts/Community/ADStateDisplay` |
| Buildings and minimum/maximum Town | `Models/Town/CapturedScenes` |
| Textures and STP masks | `Textures/Town/CapturedScenes` |
| Community references | `Data/Community` |
| Game item texts | `Data/Items/Retail` |
| Item reference | `Data/Items/Community` |
| Game credits | `Data/Credits/Retail` |
| Capture grids and metadata | `Data/Town/CapturedScenes` |

Raw VRAM for the 44 captures lives in `Assets/StreamingAssets/Extracted/CapturedScenes`. The original PDF/ODS/MHTML documents are preserved in `docs/community/sources`. The original `.3dm` captures remain in the workspace folder `AzureDreams_3D_models`.

### Crosswalks

- `integration_manifest.json`: 8,457 entries with source, canonical asset and hash. Byte-identical images reuse the existing asset even when their names differ; the source-to-asset link keeps each frame identifiable.
- `building_crosswalk.json`: 16 scores, the bytes of their records in the authenticated table in `TOWN.BIN`, and 15 records with 3D capture candidates matched by name. The bytes prove the record contents; they do not prove the sheet ID and the capture-name ID share a semantic domain.
- `item_text_crosswalk.json`: 146 short phrases from the authenticated pool found in the item guide. A lexical match can occur in descriptions and is not a definitive item identification.
- `town_event_reference.json`: 139 event cells with row, column, day label, location and route, for validating prerequisites and dialogue.
- `sprite_inventory.json`: 4,419 images, 1,191 contiguous animation groups and 46 monster IDs.

Inventory and metadata preserve IDs, original text and hashes. Monster identity, FPS and animation meaning remain unconfirmed.

### Import and verification

`CommunityAssetImporter` applies point filtering, no mipmaps and no compression. Character and icon images import as Sprite Single without guessing spritesheet cuts. STP masks use linear color space. OBJ models use computed normals where needed. MTL files were adjusted to the final texture locations.

`Logs/CommunityAssetImport.json` records Unity's native validation of models, textures, fonts and file existence. `tools/integrate_community_assets.py` reproduces the organization and checks hashes and material paths.

### Limits

Captured models and references are available as assets. The integration does not automatically replace scene objects, implement quests, or turn community claims into runtime rules. PS1 semi-transparency and face variants need handling in the port's renderer. The sprites remain in `community/`; there is no duplicate import of thousands of sprites into Unity.

## Reference Guides (`docs/references/`)

Files supplied by the owner and kept as lookup material. Values and community reports must be checked against extracted data before being treated as proven original behavior.

| Reference | Topics and search terms |
|---|---|
| Azure Dreams Fusion FAQ (`azuredreams_10.txt`), Jjukil, v1.4, 2002-02-24 | Fusion, traits, talents, spell inheritance, combinations, monsters, tips and glitches |
| Community Walkthrough (`walkthrough.md`, one level above `references/`), BSauls, v3.0, 1999-06-23 | Items, weapons, shields, floor monsters, Monster Book stat blocks, fusion, familiar magic, traps, town buildings and girlfriends; used as a text oracle until save states exist |
| AD Maths (`AD_Maths.docx`, searchable copy `AD_Maths.search.txt`) | Defense formulas, elements, physical damage, spells, Sword/Wave mix, abilities by species, min and RngRoll; author not identified in this import |
| Clay Halo Spell Guide (`ClayHaloAzureDreamsSpellGuide.txt`) | Spells, levels, elements and mixing |
| Spell and mixture table (`SpellMixtureReference.png`) | MP costs, power, areas and names by element |
| Clay Halo Traits & Abilities (`ClayHaloAzureDreamsTraitsAbilitiesGuide.txt`) | Talents, abilities, diets and inheritance |
| Trap rooms (`Azure-Dreams-trap-rooms.pdf`) | Probability and contents of trap rooms |

`AD_Maths.docx` contains 90 OMML equations and one embedded image. The `.search.txt` copy is only for locating topics: its linearized equation tokens do not preserve the notation, so always consult the DOCX before interpreting formulas. The original DOCX was not converted, reformatted or altered.

`azuredreams_10.txt` and `AD_Maths.docx` were imported on 2026-11-30 after a byte-for-byte equality check; sizes, SHA-256 and the equation count are in `ImportedGuides.manifest.json` (status `reference_not_runtime_verified`). The import changes no game rules and does not certify the formulas as implemented.

Related audits: spells and mixtures (Monsters-Familiars.md, familiar magic section), talents and abilities (Monsters-Familiars.md, traits and abilities section), trap rooms (Tower.md, trap room probabilities section).

## Open Items

- Confirm every Town event condition, cost, comparator and deadline against the BIN and decompilation before changing the runtime.
- Determine which flags select the pool variants with and without the quest completed.
- Resolve the building ID domain mismatch (sheet IDs versus capture-name IDs).
- Investigate the fountain donation glitch (Ghosh, insufficient funds, leaving town) as a regression case.
- Confirm monster identity, FPS, direction and transitions for the sprite animation groups.
- Separate base-game data from community interpretation and possible randomizer data in the JustDevin and Baldwin sheets.
- Handle PS1 semi-transparency and face variants in the renderer.
