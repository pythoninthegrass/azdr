# Development guide — Azure Dreams Reimagined

Formerly the root `CLAUDE.md`. The short agent rules and the workspace map live in `AGENTS.md`.

Unity remake of the PlayStation 1 game **Azure Dreams** (Konami, NTSC-U `SLUS_006.14`).
The goal is to recreate the game faithful to the original (data, rules, texts, town and tower layout),
with redesigned graphics and media.

## Golden rule: "original" = extracted source

When the user asks for something **original** (text, rule, table, stats, position, timing, sound, sprite),
**do not invent**: search the extracted sources, in this order:

1. `../azure-dreams-decomp/` — **C** reconstruction of the game code (`src/`, `include/`, `docs/`, `tools/`).
   Remote: https://github.com/thingstuffs/azure-dreams-decomp; navigation and lookup notes in docs/Decomp-and-Rendering.md.
   It is the logic reference: formulas, tables, AI, events, state machines.
2. `.tools/extracted_assets/` — data and graphics already extracted from the disc (textures, VRAM, audio, models, `azure_main/items_and_spells.json` etc.).
3. Disc containers in `.tools/disc/`: `MAIN/`, `TOWN/`, `DUNGEON/`, `OVMOVIE.BIN`, `SLUS_006.14`.
   Original disc: `.tools/disc/Azure Dreams.bin`, a symlink to the retail BIN kept outside the repo.
4. `.tools/community/` and `docs/community/` — community guides/spreadsheets (useful, but **provisional**: confirm against the decomp).
5. `../Azure Dreams (USA) Game Manual.pdf`, `../pro_grammar's RNG guide to Azure Dreams.txt`.

If there is no evidence in the source, say so and mark what is an inference.

### Invented data from the previous maintainer

Parts of the upstream code and data are **not** extracted: the previous maintainer added values
and mechanics that could not be confirmed. In the reddit DM: "there are just some stuff I
couldn't validate like, the values of the killer and tyrant traits so I invented those. And there
are some stuff I created like equipment set bonus, so if you wanna keep a vanilla experience you'd
have to remove those." Both cases are already visible here: the Killer and Tyrant damage
multipliers and state durations are the owner-approved provisional values listed at the bottom of
`docs/Monsters-Familiars.md` ("NOT confirmed in the C"), not retail data, and the
equipment set bonus is the maintainer's own invention — no set-bonus code or data exists in this
repository (`Assets/Scripts`, `Data`, `tools` and `documentation` have no match for it), so it must
not be ported as if it were original. Treat upstream numbers as invented until they are re-derived
from the disc or the decompilation.

## Workspace folder map (`Projetos Pessoais/Azure/`)

| Folder | What it is | Use? |
|---|---|---|
| `Azure Dreams Reimagined/` | **This Unity project** (git repository) | yes — this is where the code is written |
| `_Redesigned assets/` | **New** art/media (Genus, Portraits, item_icons, music) | yes — source of the redesigned assets |
| `azure-dreams-decomp/` | C decompilation | yes — original logic reference |
| `.tools/extracted_assets/` | Output of the extractors (raw), gitignored, shared by all worktrees | yes — original data reference |
| `.tools/extracted_assets/reimagined_pipeline/` | Intermediates of the `tools/` scripts (old `Extracted/` of the project) | via tools only |
| `AzureDreams/` | Pure C# core (`AzureDreams.Core`) compiled to `Assets/Plugins/AzureDreams.Core.dll` | via `tools/sync_core.py` |
| `Builds/` | Generated WebGL builds (outside the Unity project) | output |
| `Tools/` (root) | External tools (ffmpeg, Noesis, NinjaRipper, timmy) | utilities |
| `Old Files/` | Retired files (.m4a sources, OST recordings) | reference only |
| `.tools/extracted_assets/music_rendered/` | The 57 music sequences rendered from the disc (+ variations) | reference |
| `bkp/` | Old backup | **NEVER use** |
| `azure-decomp*`, `azure-main`, `extracted`, `extracted_re`, `*.iso` | Old extraction attempts | avoid; prefer the sources above |

The table above is the upstream maintainer's workspace, not this clone's. Many tools and notes in this repo reference folders from it that were never committed, including `docs/validation/HdMove/Originals` and about 200 other `docs/validation/<name>` scratch and evidence folders. They cannot be restored; tools that read them will not run here, while tools that only write backups or previews create their folders on first run. See TASK-022 for the sibling data that can be rebuilt.

## Unity project

- Editor **Unity 6000.6.7f1** (see `ProjectSettings/ProjectVersion.txt`). Main target: **WebGL**.
- Main scenes: `Assets/AzureDreams/Scenes/ReimaginedDemo.unity` (town/tower), `MonsterTower.unity`,
  `Monsbaiya.unity`, interiors in `Scenes/Interiors/Interior_XX_*.unity` (one per building, original model ID).
- Packages: Input System (embedded in `Packages/com.unity.inputsystem`), Timeline (embedded), Localization, uGUI, TextMesh Pro, Test Framework.

### Structure of `Assets/`

- `AzureDreams/` — all of the game:
  - `Scripts/` — runtime (`AzureDreams.Runtime.asmdef`). `TowerGameController` is a `partial` class
    split into many `TowerGameController.<Feature>.cs` files (shops, NPCs, stories, title, actions…).
    Add new features as a new partial file, do not bloat the existing ones.
  - `Scripts/Rendering/` — PSX-style rendering (indexed palettes, `PsxSpriteRenderer`).
  - `Shaders/` — `PsxIndexed`, `PsxVertexSnapAffine`, `PsxColorQuantization`, `TownCaptured`, etc.
  - `Resources/` — loaded by `Resources.Load` **by path** (e.g. `Town/Retail/...`, `Tower/...`, `Sfx/Retail`).
  - `Data/`, `Definitions/` (ScriptableObjects), `Prefabs/`, `Sprites/`, `Textures/`, `Models/`, `Audio/`, `Fonts/`, `Videos/`.
- `StreamingAssets/` — loaded by URL at runtime (`Title/`, `Media/` [Portraits, Music, Prologue, Manual], `Monsters/Community`).
  Everything here goes into the build: **do not put raw/diagnostic data**.
- `Scripts/` (legacy, via `AzureDreams.Runtime.asmref`) — still referenced by prefabs; do not remove without migrating.
- `Textures/` (root) — dungeon TIMs used by the materials in `AzureDreams/Materials`.
- `Resources/FX/` — effect prefabs (`Resources.Load("FX/...")`).
- `Editor/` — importers and builders (`AzureDreams.Editor.asmdef`), `BuildConfigurator`, `CloudflareWebBuild`.
- `Tests/` (EditMode in `Tests/Editor`, PlayMode, `ArchitectTowerPlayMode`) and `CoderTests/`.

### Other project folders

- `tools/` — Python scripts of the extraction/import pipeline. They use
  `PROJECT = Path(__file__).parents[1]` and import the gitignored data locations (`TOOLS_DATA`,
  `EXTRACTED_ASSETS`, `COMMUNITY`, `DISC_DIR`, `DISC_IMAGE`) from `tools/workspace_paths.py`, which resolves
  them under the main checkout's `.tools/` so linked worktrees share one copy; a few older scripts use
  `Path.cwd()` and must be run from the old workspace root. Intermediates go to
  `.tools/extracted_assets/reimagined_pipeline/`, never inside the project.
- `tools/sync_core.py` — tests and recompiles the C# core (`../AzureDreams`) and copies the DLL to `Assets/Plugins`.
- `tools/package_webgl.py <build> <destino>` — packages a WebGL build (Cloudflare).
- `tools/adsnd/` — renderer for the original music (sound driver + SPU in C) and export scripts.
- `docs/` — technical notes by topic (tower, town, render, sprites, WebGL). Update when the described system changes.

## Classic vs Reimagined mode

The player chooses in **Settings → Game style** (saved in `PlayerPrefs` `ad_asset_mode`; default Reimagined).
Central code: `Scripts/AssetMode.cs` (+ `TowerGameController.AssetMode.cs`, which clears caches and reloads the music when switching).

- **The original stays at the normal path; the redesigned one uses the SAME relative path inside a `Reimagined` folder:**
  - `Assets/AzureDreams/Resources/Reimagined/<caminho>` → loaded by `AssetMode.Load<T>(caminho)`
    (always use `AssetMode.Load`, never `Resources.Load`, at runtime).
  - `Assets/StreamingAssets/Media/Reimagined/<caminho>` → resolved by `AssetMode.ResolveMedia` (portraits, images, music).
- Reimagined uses the new version if it exists and falls back to the original; Classic never reads the `Reimagined` layer.
- `Resources/Reimagined/media_overlay.txt` indexes the media layer (WebGL does not list StreamingAssets). It is generated by the
  editor (`ReimaginedMediaManifest`: on import, before the build and in the menu *Azure Dreams > Rebuild Reimagined Media Manifest*).
  A line with `\t*` = Reimagined-only file (in Classic nothing appears / the code uses the original fallback).
- **Music:** Classic = `Media/Music/<cue>.ogg`, **rendered from the disc itself** (KDT sequences + VAB banks)
  by `tools/adsnd` (see the README there; cue → sequence mapping in `export_classic.py`). Each file is an
  exact loop cycle, seamless. Reimagined = `Media/Reimagined/Music/<cue>.ogg|.mp3`.
  Level-up fanfare: `Resources/Music/LevelUp` (+ Reimagined layer).
- **Item icons:** Classic = 16px from the ADStateDisplay/original atlas; Reimagined = `Resources/Reimagined/Items/<nome>.png`.
- Graphics effects (post-processing/PSX shaders) are a **separate** option, they are not part of the mode.
- To add new art: place the file with the same name/path as the original inside `Reimagined/`. Do not overwrite
  the original. Raw sources (m4a, giant PNG) stay in `../_Redesigned assets`; what goes out of use goes to `../Old Files`.

## Days and tower visits
- Each return from the tower advances one "day" (`town.story.day`, in `FinishManagedTowerRun`). Original: `into_dn_door_jobs` (`apply_building_pending_updates`, `clear_resident_bit_patterns`).
- Tonka's works (and Nico's fountain) stay pending on payment (`town.construction.pending`, `town.construction.fountain.pending`) and are only finished in `ApplyPendingConstruction`, on return. Only one order at a time; pending does not count as built.
- Story steps that `town_event_reference.json` places on different days use `StoryNewDay(rota)`.

## Retail tower (maps, tiles, backdrop)
- `tools/extract_tower_retail.py` extracts from `DUNGEON/DUNGEON.BIN` + `SLUS_006.14` to `Resources/Tower/Retail/`: tilesets `geometry_29/2a/2b` (types 0x29 random floors, 0x2A Beldo arena, 0x2B floors 1-2), fixed layouts `layout_NN`, `floor_variants` (texture variant per floor), atlas `tiles_vNN`/`tiles_t1`/`tiles_t2` (one 256x256 frame per tpage+CLUT), `water_*` (animated strip) and `backdrop_NN`.
- `RetailTowerFloor.cs`: transliteration of `generate_floor_layout` (rooms, 2-tile corridors, steps, pillars, doors) and of `sample_terrain_surface_height`. Floor 1 = layouts 3/6/7/8, floor 2 = layout 2, floor 40 = layout 1; the rest = random generator. Floor 31 disables the lair room (Beldo vision record; the trap correction stays in `PlaceBeldoVision`).
- `TowerGameController.RetailFloorMesh.cs`: tile mesh like `render_map_cell_mesh.c` (faces of both visibility branches, occlusion by the neighbor) and cylindrical backdrop from `depth_strip_projection_g00337.c`.
- Python prototype (visual validation) in `extracted_assets/tower_research/`.

## Conventions

- **Never** move/rename an asset inside `Assets/` without its `.meta` (breaks GUIDs).
  Before removing an asset, check the GUID in `.unity/.prefab/.mat/.asset` and strings in `Resources.Load`/StreamingAssets.
- Duplicates inside `Assets/` are usually **intentional** (same frame in several animations, same
  geometry in several buildings, loaded by path). Do not deduplicate without changing the loading.
- Builds, zips, logs, `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `.csproj/.slnx` and `.vs/` are not versioned.
- New code in C# with the project namespace; editable data via ScriptableObject; no Rigidbody physics on the grid.
- Texts and character/monster/item IDs follow the original game names (e.g. Koh, Kewne, Nico, Cherrl, Selfi, Wreath).
- Reply to the user in **US English**.

## Verification

- Run tests through the Test Runner (EditMode + PlayMode) or CLI:
  `Unity -batchmode -projectPath . -runTests -testPlatform PlayMode -testResults Logs/PlayMode.xml`.
- For visual changes, open the scene and check in Play; record the result in `docs/` when relevant.

### Compile check and builds with the Unity CLI

- Unity Hub must be running for the license check: without it the Editor cannot start and `unity build` fails. On macOS start it with `open -a "Unity Hub"`.
- `unity recompile` only talks to a running Editor that has the Pipeline package loaded; with no Editor it returns `EDITOR_NOT_RUNNING`. Without the owner's Editor open, start a windowless one, which never enters Play mode and so never writes the owner's saves:

  ```bash
  open -a "Unity Hub"
  unity projects open "$PWD" --batchmode --until-ready --timeout 900 --format json
  unity recompile --project-path "$PWD" --timeout 600 --format json
  unity command --project-path "$PWD" console status --format json
  unity close "$PWD"
  ```

- `recompile` reports the error and warning counts; `console status` gives the Console ground truth (`compilationFailed`, `consoleErrors`, `consoleWarnings`). `unity close` exits without saving.
- Opening the project imports the worktree as it is. Compare `git status --porcelain` before and after, so the import does not silently regenerate deleted `.meta` files or rewrite assets.

### Task runner (`taskfile.yml`)

- The repo root carries a lowercase `taskfile.yml` (go-task discovers it; it is the second-priority name after `Taskfile.yml`) plus the `re:` namespace in `taskfiles/re.yml`. Conventions follow `recomp/` and `megabonk_mods`: mise shims first on PATH, `set: [e, u, pipefail]`, dotenv `.env` (`.env.example` documents the overrides), a `desc`/`summary` per task, and `check` as the sequential gate.
- Unity workflow: `task recompile` (compile check; opens a windowless Editor only when none is running and closes the one it opened), `task test` (EditMode; exit 2 with zero failed tests is green because two audio-import tests are Inconclusive, so read the results XML; the last green run is `docs/validation/baseline/editmode-main-green.xml`), `task build TAG=<tag>` (WebGL export through the Web profile into `Build/WebGL-<TAG>/`), `task editor:open` / `task editor:close`, and `task check` (recompile + test).
- Reverse engineering: `task re:layout -- <container>/<row-id>` and `task re:find -- <pattern>` search the decomp checkout (`DECOMP_DIR`, default `../azure-dreams-decomp`; `re:find` also greps the `config/names.tsv` rename ledger), while `task re:disasm` and `task re:decompile` delegate to `recomp/` (override with `RECOMP_DIR`), which contains the Ghidra project, symbols, and scripts.
- Python: `.tool-versions` pins python, ruff, task and uv through mise, and `pyproject.toml` declares the tools/ dependency baseline (numpy, pillow), so `uv run tools/<script>.py` resolves it reproducibly; the bare mise python has neither installed.

## Release workflow

Unity media and HD art ship as `unity-assets.zip` on GitHub Releases. Editable Unity source and `.meta` sidecars stay in Git. The retail disc image and local extraction files stay out of the bundle.

1. **Prepare the bundle if assets changed.** In a fully restored checkout, stage any added or removed `.meta` files, run `task bundle:pack`, and commit the sidecar changes and `unity-assets.lock.json` before merging the release PR. Keep the generated ZIP at `.tools/bundles/unity-assets.zip`. If the lock is unchanged, reuse the previous release's exact ZIP.
2. **Approve the release.** Merge the Release Please PR into `main` and wait for its workflow to create the draft. Keep `"draft": true` in `release-please-config.json` so the release waits for its bundle.
3. **Attach and publish.** Pull the release PR's merge commit so the first version heading in `CHANGELOG.md` matches the draft's tag, then run `task bundle:upload` from the repo root. The task uploads the ZIP if needed, checks GitHub's attachment SHA-256 against the release commit's lock, and publishes automatically. It reuses a matching attachment on retry. There is no separate publish step.

After publication, run `task bundle:restore` in a fresh checkout before opening Unity. Use `task bundle:restore ARCHIVE=/path/to/unity-assets.zip` if you already have the matching ZIP. The restore checks the archive against the checkout's lock.

### Missing `AzureDreams.Core.dll`

`Assets/Plugins/AzureDreams.Core.dll` ships only in the asset bundle; Git carries just its `.meta`. In a checkout that was never restored, Unity cannot compile (`error CS0246` for `ActorRecord`, `RetailRng` and the `AzureDreams` namespace) and `task test` exits with code 1 before running any test. Running Unity in that state also deletes the tracked `.meta` files whose assets are absent, thousands of them. Run `task bundle:restore` first. If the current release is still a draft with no `unity-assets.zip` attached, pass a matching ZIP with `ARCHIVE=` (for example one from another checkout's `.tools/bundles/`). If a run has already deleted the sidecars, restore them with `git ls-files -d -z | xargs -0 git checkout --`. Unity can also rewrite `Assets/UniversalRenderPipelineGlobalSettings.asset` (empty `m_RuntimeSettings`) when assets are missing; revert it with `git checkout` instead of committing it. Git worktrees need the same restore, since the bundle contents are gitignored.

## Interior doors, pool and monster deaths

- Exit of each interior = blue mat with an arrow (texture page 149, UV ~0.25,0.63) on the front wall. Centers in `RetailInteriorDoors` (KohHome.cs); Koh spawns 2 houses inward (`InteriorDoorInward`). The pool is the exception: the mat sits on the top edge of the platform and Koh enters downward (+z).
- The pool `heights.bytes` is generated by `tools/build_pool_heights.py`: platform (y=1) walkable, water (y=0.75) walkable only in the restored pool; the lawn outside stays blocked.
- Monster deaths: `MonsterDefeatPresenter.cs` reproduces the retail callbacks (default 16-tick additive fade; Cyclone stretches; Mandara/Unicorn blink; Kraken/Kid jump; Baloon pops, spins across the screen and falls). SFX 0x806 (Ifrit/Manoeva) and 0x807 (Baloon) extracted with `extract_retail_sfx.py`.
- Town NPCs: the retail draws residents as sprites. Coppe/Bet/Barry/Tonka use `OriginalTownSpriteView` (sprites in `Resources/Town/Residents/OriginalSprites`); Silver uses the "Grandpa" sprites (`RacetrackResidentSpriteView`).

## Academy (Gym)

- `TowerGameController.Gym.cs`. Scene overlay in TOWN.BIN 0x470000 (VA 0x80010000); dialogue table at 0x8001159C (speakers 0x34 bar hunter, 0x29/0x2A Kim Brothers, 0x10 Barry, 0x3E, 0x45, 0x2D); texts at 0x473000 (VA 0x80017874 = file - 0x45B78C).
- Minigame = overlay ovl_79617c (VA = file - 0x776000 + 0x80000000): lanes X 800/896/992 at Y 0x380, bar leaves from X 0x2A0, interval max(1, 32 - record/10) ticks, minimum record 20 (`gym.record`). SFX 0x506/0x512/0x525.
- NPC positions not decoded yet (scene's OSETDT records); the Kim Brothers have no extracted sprite and use the hunter prefab.

## Casino

- `TowerGameController.Casino.cs`. Interior_2b_casino_1 (entered from the street) = slot machines; Interior_06_casino_2 = roulette with a trampoline. Passage: 2b (9.5, 15.5) ↔ 06 (23.5, 16).
- Overlay ovl_79ded0: VA = file - 0x77D800 + 0x80000000. Reels at 0x800244B8, payouts at 0x800244E8 (7=200, bell=50, kiwi=20, orange=8, pink=4, blue=3, green=1, x100 G x coins).
- The reels are the captured texture page_134 (lines 128-223), redrawn in real time from the symbols at the top of the page (draw_scrolling_column).
- Roulette: 3 buttons x6/x3/x2 (X 0x460/0x4E0/0x560, Y 0x360); wheel at (13.5, 13.5), sectors by angle & 0x7FF = 2,1,2,1,2,0. Prizes come out as 100/1.000/10.000 G coins that Koh has to pick up.
- Dialogue: scripts in TOWN.BIN 0x464000 (roulette) and 0x466000 (slot machines). Original meshes of the wheel, lever and buttons were not extracted (made with primitives).

## Theater (Fon and Dodo comedy) and scene sounds

- Show script: TOWN.BIN 0x4B7D8A-0x4B9238. × agrees, ○ retorts; wrong answer agreeing = 0x8001C129, retorting = 0x8001C1E5, taking too long = 0x8001C29B (scolding + hit). The line "Calm down" accepts both answers; "Don't stop me!" requires agreeing.
- Each town scene has its own VAB bank for the 0x7xx sounds: theater = TOWN.BIN 0x4A2800 (700 applause, 701 laughter, 702), casino = 0x45A000 (700, 701 roulette click). `extract_retail_sfx.py --scene theater 700 701 702` generates `Sfx/Retail/Theater700.wav` etc. The 0x7xx of the tower bank (700/701.wav) do not apply to the town.

## Second tower elevator (floor 2)

- `TowerGameController.SecondTowerElevator.cs`. Layout 2 has four equal rings; the normal elevator sits at the center of the northeast ring (55, 9) and the extra one at the center of the northwest ring (8, 9), which receives the elevator base tile (kind 1) in `TowerFloorManager`.
- Sealed (gray center + Seal trap symbol, message on stepping on it) until `tower.beldo_defeated`. Once released, it leads to the second tower (see below); it does not count toward the main tower floor record.

## Second tower (retail dungeon mode 2)
- `TowerGameController.SecondTower.cs` + `SecondTowerItems.cs`. Internal floors 41–140 = 1st–100th of the second tower (`SecondTowerFirstFloor`/`SecondTowerTopFloor`, `EffectiveTowerFloor`). On the 100th there is no elevator; elevator/go-up show "No more floors above you!" (text from DUNGEON.BIN).
- Retail (`setup_dungeon_floor_encounters`, generate.c): no events/special floors (12, 15, 25, 31/40, the 2nd's visitors only run in mode 0); music = `rng & 7` each floor; 4 monster groups, random species DRAGON..MAXIMUM, level = floor + (rng&1) (max 99); on the 1st floor it rolls all 4, then groups 2,3 become 0,1 and 2,3 are new (`RollTowerSpecies`, `SecondTowerMonsterLevel`).
- Items: `mark_category_items_flag_400(2)` + `shuffle_enabled_item_category_pointers` — herbs, fruits, seeds, balls, scrolls, bells, glasses and loupes stay unidentified with shuffled appearance names (strings +0x0C of the records in SLUS 0x80073414, e.g. "Erva vermelha"). The type is identified on use or with the Glasses of Truth; state saved in `tower2.item_seed`/`tower2.known_items`; reset on returning to town.
- Loot: weighted retail table (rarity flags&0x3000 → 0x80/0x55/0x20/1; flag 0x40 = mode 2 only: Poison/Paralyze/Sleep/Harash/Horrey/Shomuro herbs, Pita, Big Pita, Geropita, Lar/Slow/Tovar seeds, Flat/Alchemic, Focus Loupe, Trained Wand). Gold: floor budget ×200 (± half) in stacks gold 160–240 / silver 80–120 / copper 16–24 (`place_floor_gold`). Eggs: all tower eggs plus Picket and U-Boat (flag 0x40 in category 19).
- HUD: floor number tinted blue (draw_mode 1, color 0x202080). Quake/time limit also applies in the second tower.
- Real retail entrance: type 4 marker at (8,8) on floor 2 with flag 0xA2 + item 0x0C/8 (Balloon); the port uses the elevator at (8,9) released by `tower.beldo_defeated` (user request).

## Girls' graphics / Noise / Cyclone
- `Town_Selfi.png` (town and 2nd floor) recomposed with the hat and the staff from the "Selfi & Ghosh" sheet (tower parts, scale 42/23 of the old sprite). Original in `~/edits/orig/Town_Selfi.png`.
- Portraits checked (AdResourcesDumper): Nico = green hair/roller skates (NicoSpriteView is correct), Weedy = blue hat/yellow apron, Mia = green/glasses. **Vivian uses her own portrait (`Vivian_variant0_frame0.png`, 112x128) as a town sprite — wrong, her town sprite still has to be extracted from the `TownCharacterPackages` packages (no palettes yet).**
- Noise: `MonsterTurnSpriteView` keeps the atlas `NoiseActions.png` (64px, flute in every frame) instead of the indexed dump `monster_17`, which loses the flute in most walk/attack frames. Same rule as Cyclone (`KeepsAuthoredAtlas`).
- Cyclone (advance_backward_forward_motion): backs up ~0,18, advances while spinning (passes through the 8 directions), two translucent whirlwinds (effects 0x30, 8 palette steps) and sound 0x80E (`RetailSfx.CycloneDash`; 80E/808 extracted).

## Koh house furniture (general store) and bath scene — reverse engineering
- Source: real captured mesh of each house in `Town/Interiors/Interior_0N_koh_house_N/geometry.json` (same grid reference used by `BathPoints`/`Beds`/`BedroomDoors`/`HutLinks` in `TowerGameController.KohHome.cs`). No .NET/emulator available in this environment to run PSXPrev/Ghidra interactively, so the extraction was done by analyzing the maximum height of each grid cell (walls/pillars = 3, fixed objects = 0,5–2, free floor = 0) and the vertex clusters per material (page/clut).
- `TowerGameController.KohHomeDecor.cs` (`HomeDecorationSlots`): the old points were "invented" (the code's own comment: "free floor display points"). Recomputed from the real mesh — flat floor cells (height ~0), with the neighborhood also free, outside the bed, the bath box and the doors. Result: house 1 = 8 points (before 9), house 2 = 19, house 3 = 30. There is no (or none was located in the decomp, which does not have that function decoded yet) original table of "item X goes at position Y"; the retail game probably distributes the purchased furniture across those same free cells sequentially, which is what the code already does.
- Bath: the old analysis (position of the tub in the house mesh) was superseded on 2026-12-01: the original bath is a separate cutout, see the section "Banho da casa do Koh (original, 3 níveis)" at the end of this file.
- None of this was tested in the Unity Editor.

## Stretched Koh in the tower (fixed)
- `KohSpriteView.ConfigurePresentation`: applied `scale.y *= _uprightHeightScale`, where `_uprightHeightScale = 1/cos(pitch)` (≈1,8× at the tower's 56,25° pitch, ≈1,74× in interiors, ≈1,22× in town). The intent was to compensate the natural "flattening" of a Y-axis billboard seen from above, but the retail game never made that correction — the original sprites simply do not compensate the camera pitch. The result in the remake was Koh visibly taller than the authored size, to the point of crossing wall beams/decorations in the tower (reported by the user with a screenshot).
- Removed the application to the `scale.y` of Koh's own sprite; `_uprightHeightScale` is still computed and is used only in `LiftHandPosition` (hand displacement when carrying an object, town only), which was not changed. Koh's size is now fixed at the authored scale (`_baseVisualScale`), independent of the camera pitch.
- Not tested in the Unity Editor.

## Autorun (settings menu)
- `TowerGameController.Settings.cs`: new option "Autorun" / "Correr automático" between "Game style" and "Graphics Effects" (menu line 4). Turns on/off with the same confirm/horizontal key as the other options. Saved in `PlayerPrefs` (`ad_settings_autorun`), default on (`_autorun = true`).
- Fixed description below the button, like the one for "Game style": "If on, Koh always runs in town." / "Se estiver ligada, Koh sempre corre na cidade."
- `TowerGameController.cs`: `MoveInTown(direction, Time.deltaTime, runHeld || _autorun)` — with autorun on, Koh always runs in town even without holding the run key; holding the key still works normally if autorun is off. It does not touch the turn-passing behavior in the tower (`runHeld` still comes only from the key there).
- Not tested in the Unity Editor.

## Tower entrance arch (floor 1) blocking passage (fixed)
- `TowerGameController.Entrance.cs`: the floor 1 entrance portal/arch (`CreateInnerTowerDoor`, the "Tower inner double doors" from the user's screenshot — the structure with the red curtain right at the entrance) kept blocking that grid cell forever after the arrival cutscene.
- `CrossesClosedTowerDoor` only checked whether `_innerTowerDoor` existed and was active — it never checked whether the door was actually open or closed. In `PlayTowerArrival`, the door closes (`door.SetOpen(0f)`) at the end of the cutscene, but the `_innerTowerDoor` reference was only cleared on the rare path (floor generated without a fixed wall); on the normal path (fixed floor, `_towerEntranceWidth == 1`, which is the floor 1 case) it was never cleared — so that specific cell stayed blocked for the rest of the floor, for Koh and for the monsters alike.
- Fixed: after the cutscene, `_innerTowerDoor` is zeroed on that normal path too, so the arch becomes scenery again (like any other tower decoration) and the passage opens up.
- Backup in `~/edits/orig/TowerGameController.Entrance.cs.bak`. Not tested in the Unity Editor.

## Beam for familiars/eggs stored in the Monster Hut (fixed)
- `TowerGameController.Summoning.cs`, `AddStoredFamiliarLight`: used `frames[^1]` from `FamiliarLightFrames()`, the last frame of the "take familiar out of the bag" animation (`PresentFamiliarSummoning`) — that frame has the little brown pot/bag drawn in at the bottom of the sprite, right for the animation but wrong here: used as a static beam on top of an already stationary familiar (or an egg), it left a little pot floating stuck to it.
- Created `StoredFamiliarBeamSprite()`: crops only the beam from inside the same frame (`SummoningSheet.png`), stopping exactly at the transparent cut that already exists between the beam and the little pot in the original sheet — no little pot, the way it appears in the retail game (user's screenshot: only the shaft of light rising, with nothing below).
- `AddStoredFamiliarLight` now takes the target (familiar OR egg) and compensates the parent's scale before attaching the beam, because the egg sprite (`CreateEggView`) is scaled at runtime (the familiars were already at scale 1, so this changes nothing for them).
- `TowerGameController.KohHome.cs`, `RefreshHutMonsters`: eggs stored in the Monster Hut (`TryReadHutEgg`/`CreateEggView`) had no beam at all before — the call was added there too, as already happened for hatched familiars.
- Backups in `~/edits/orig/TowerGameController.Summoning.cs.bak` and `TowerGameController.KohHome.cs.bak2`. Not tested in the Unity Editor.

## "blue_cape" and "trap" icons (Reimagined/Items)
- They were missing in `Assets/AzureDreams/Resources/Reimagined/Items/` (used by `ReimaginedItemSprite`, which is the only place in the code that reads that folder, both for the item on the ground and in the inventory/shop). The source art was already in `_Redesigned assets/item_icons/blue_cape.png` and `trap.png` (1254×1254, RGBA, already with a transparent background, same pattern as the other icons in that folder).
- Generated `blue_cape.png`/`trap.png` at 128×128 RGBA (Lanczos resize from the source art, no crop — the content already fills almost the whole 1254×1254 canvas, like the other icons in the folder), matching the size of all the other icons already in `Resources/Reimagined/Items/` (herb, scroll, sword, roses etc., all 128×128). `.meta` created mirroring the import settings of `herb.png.meta` (default texture, uncompressed sRGB, sprite created at runtime via `Sprite.Create`), with a new GUID for each one.
- I did not touch the classic atlas (`GroundItemIcons.png`, 16×8 cells of 144×144 = the original PS1 icons at 9×): "blue_cape" already has a reserved slot there (index 29 in `GroundIconNames`) with the real art extracted from the game; "trap" is not in that list (it only exists as a Reimagined icon).
- Not tested in the Unity Editor.

## Shaders: affine warp bug and new "PS1 vertex wobble" toggle in the graphics menu
- Survey of the shaders in `Assets/AzureDreams/Shaders/` and `Resources/Shaders/` via GUID (not by shader name, which does not appear in the `.mat`): `PsxVertexLit.shader` is in ~45 materials (tower floors/walls, generated town buildings/NPCs), `PsxIndexed.shader` in 255 materials (retail CLUT textures), `FusionGlow.shader` is instanced by script (monster fusion), and `PsxVertexSnapAffine.shader` **is not used in any material** — it only sat loose in the folder, with nothing applying it.
- **Bug fixed in `PsxVertexSnapAffine.shader`**: the "affine" deformation (which imitates the PS1's lack of perspective correction on textures) had the math inverted. The vertex did `uv * (1/w)` and the fragment undid it with `uv / (1/w)` — but hardware interpolation already divides by `w` and multiplies back by the pixel's `w`; pre-multiplying by `1/w` (instead of by `w`) makes the math come out wrong (a leftover `w²`), producing a deformation unrelated to the intended effect. Fixed to `uv * w` in the vertex and `uv / w` in the fragment (w recovered via the classic trick of passing `clipPos.w` as an interpolated variable).
- **New**: since this example shader was not in use, instead of applying it to materials I took the same (fixed) vertex-snap + affine warp logic into the two shaders the game actually already uses (`PsxVertexLit.shader` and `PsxIndexed.shader`), controlled by **global shader properties** (`_PSXVertexSnapResolution`, `_PSXAffineWarpStrength`, set via `Shader.SetGlobalFloat`) instead of per-material properties — so a single toggle in the menu affects all surfaces at once, without having to swap the material of each object.
  - `PostProcessingController.cs`: new fields `psxVertexSnap`/`vertexSnapResolution` and `psxAffineWarp`/`affineWarpStrength`, method `ApplyPsxVertexGlobals()` (calls `Shader.SetGlobalFloat`, 0 = off = unchanged look), included in `OnEnable`, `ApplyPrefabPreset` and in the "Pixel Art" preset (which now turns both on by default).
  - `TowerGameController.Graphics.cs` (`DrawGraphicsSettings`): two new controls — "PS1 vertex snapping" (snap resolution, 60–480) and "PS1 affine texture warp" (strength, 0–1) — alongside the other "retro" effects (color quantization, CRT). It calls `effects.ApplyPsxVertexGlobals()` every frame the menu is open.
  - The same global properties were also added in `RetailTowerTile.shader` and `RetailTowerTranslucent.shader` (floor/wall of the floors with the captured retail layout, `TowerGameController.RetailFloorMesh.cs`) — without that, the tower floor under the player would be left out of the effect, since it uses those two shaders and not `PsxVertexLit`/`PsxIndexed`. `RetailTowerBackdrop.shader` (the background cylinder) was left out on purpose: it already follows the camera, so "snapping"/deforming its vertices would have no visible effect consistent with that of the other surfaces.
- Backups in `~/edits/orig/PsxVertexSnapAffine.shader.bak`, `PsxVertexLit.shader.bak`, `PsxIndexed.shader.bak`, `RetailTowerTile.shader.bak`, `RetailTowerTranslucent.shader.bak`, `PostProcessingController.cs.bak`, `TowerGameController.Graphics.cs.bak`. Not tested in the Unity Editor — it is worth opening the graphics menu and visually comparing the two new toggles, and confirming that materials with `PsxVertexLit`/`PsxIndexed`/`RetailTowerTile`/`RetailTowerTranslucent` stay identical when both are off (0 in the globals).

## Tower camera and backdrop (zoom and black void below — fixed)
- `TowerGameController.Camera.cs`: `_towerCameraDistance` (tower camera distance, before the scroll zoom) was `8` — the player reported it felt "too close"/wrong zoom compared to the original. Increased to `10` (both the default value in the code and the serialized override in the scene `Assets/AzureDreams/Scenes/ReimaginedDemo.unity`, which had its own `_towerCameraDistance: 8` saved on the component). The mouse-scroll zoom keeps working the same, from 0.55x to 1.8x around this new value.
- `TowerGameController.RetailFloorMesh.cs` (backdrop of the floors with the captured retail layout, i.e. `UsesRetailFloorMesh`): two distinct problems, both reported by the user with an image of the current floor:
  1. **Black void below**: the retail backdrop (`BuildRetailBackdrop`/`RebuildRetailBackdrop`, a translation of `project_depth_strips_and_quads`) only draws 14 horizontal texture "strips" in a band around the camera height — those were the only strips that existed in the original game too, but there the screen never showed the void because the lowest strip already covered the visible area at the camera tilt used. Here, looking down/near the ground, you could see straight through to the solid background color (black) below the strips. Unlike the backdrop of the *generated* floors (`BuildTowerBackdrop` in `TowerGameController.FloorMesh.cs`), which already had a "bowl" closing the background for this same reason (original comment: "the camera sees a closed environment instead of the outside void") — the retail backdrop never had the equivalent. Fixed by adding `BuildRetailBackdropFloorCap()`: a simple black disc, well below the floor (y = -15, radius = 1.5x the camera's far clip plane), a child of the same transform as the backdrop (`_towerBackdrop`, which already re-centers in X/Z on the camera position every frame via `UpdateRetailBackdrop`). Since it uses the same black as the strips' `clearColor`/fade, it closes the hole without creating a visible "line".
  2. **Backdrop did not rotate**: in the decompiled code (`process_circular_segments`/`project_depth_strips_and_quads`, `dungeon/actor/depth_strip_projection_g00337.c`), the 14 strips only had *vertical texture scroll* (a depth/parallax effect, based on each floor's `phase`/`BackdropSpeed`) — that was already implemented and correct in `RebuildRetailBackdrop`. But, unlike the backdrop of the generated floors (which really did rotate in Y via `_towerBackdrop.Rotate(...)` in `UpdateTowerBackdropRotation`), the retail path (`UpdateRetailBackdrop`) never called `Rotate` — the cylinder always stayed in the same orientation, with only the texture sliding vertically. Added the same clockwise rotation (same formula/speed used in the generated backdrop: `360° × 2px × 30Hz / 32px × 0.02`), scaled by the floor's `BackdropSpeed` (double in the Beldo arena, same as the vertical scroll) — now the retail backdrop rotates along with the texture sliding, like the original's look.
- Backups in `~/edits/orig/TowerGameController.Camera.cs.bak`, `~/edits/orig/TowerGameController.RetailFloorMesh.cs.bak` and `~/edits/orig/ReimaginedDemo.unity.bak`. Not tested in the Unity Editor — in particular, it is worth checking live whether the radius/height of the black disc (`capRadius`/`capY` in `BuildRetailBackdropFloorCap`) cover the gap well at all camera angles, and whether the new camera distance (10) is right or needs more fine tuning.

## Koh house level 1 teleports (fixed)
- `TowerGameController.KohHome.cs`, array `HutLinks`: the passage marker for house 1's Monster Hut (`HutLinks[0]`) had the same raw value `(12, 13)` as the exit door marker (`InitialHouseDoor`), even though the code's own comment says they are two different points ("o tapete marrom à esquerda" vs. "o vão da porta preta capturado em (12, 13)"). Since both go through equivalent transformations (`HomeLayoutPoint`/`HomeLayoutCell`, same `32 - x` reflection for house 1) and land on exactly the same point in the world, the two teleport triggers (back to town vs. entering the Monster Hut) competed over the same cell near the door — hence the broken/ambiguous behavior that was reported.
- Fix: `HutLinks[0]` went from `(12, 13)` to `(12.5, 8.5)`. The new value comes from the real captured mesh (`Interior_01_koh_house_1/geometry.json`): it is the only isolated floor tile (1×1, height 0) near the door that is not part of the large bedroom/living-room floors, a few steps from the door on the same wall — consistent with "o tapete à esquerda" from the original comment. The exact texture of that little square (`page_22_clut_29062`) shows up as an "X" of an unused slot on the captured page, so the mat's visual appearance could not be confirmed 100% by the texture; the choice was based on the geometry (the only plausible isolated floor candidate in the region) and on a safe distance from the other triggers (door and bed).
- After the fix, the hut marker sits ~4,5 units from the door (before: 0), well above the touch radii used (0,58–1,2), so the two triggers no longer overlap.
- Backup of the original file in `~/edits/orig/TowerGameController.KohHome.cs.bak`. Not tested in the Unity Editor.

## Visual bounds validation errors in town (library/alley/gym/theater/casino) — false positive, fixed

- The user reported 5 `Debug.LogError` in the console when entering town: `'library'`, `'alley'`, `'gym'`, `'theater'`, `'casino'` "no longer covers original lot N", coming from `TownRetailOriginalObjectLayout.ValidateVisualBounds` (called in `TowerGameController.CreateConstructionMesh`).
- Investigation: `CreateConstructionMesh` computes `visualBounds` from `mesh.bounds` (vertices read from the construction binary) and compares them against a fixed table in `TownRetailOriginalObjectLayout.Lots`. These 5 constructions are exactly the 5 interchangeable 16×14 slots (`FlexibleConstructionLots` in `TowerGameController.Construction.cs`, slots 4/5/7/28/31) — any of the 5 can occupy any of the 5 slots. Each one's `BuildingProject.Bounds` (computed by hand, already includes the eaves/roof) is **on purpose** smaller than the whole generic 16×14 lot (sidewalk/margin is left around the building) — it is no regression, the mesh matches each building's registered `Bounds` exactly.
- That is: the validator was right for the 7 fixed-lot buildings (home_1/2, hospital, temple, fountain, circuit, arcade — each with its own dedicated slot of its own size), but it does not apply to the 5 flexible-slot buildings, whose "lot" is a generic parcel larger than the construction itself.
- Fixed in `TownRetailOriginalObjectLayout.cs`: added `Lot.FlexibleParcel` (bool). The 5 flexible lots (library, alley, gym, theater, casino) now set `flexibleParcel: true` and `IsContainedBy` skips the containment check for them (they stay in the table only to keep the "— retail lot N (x,y)" name in the `ObjectName`). The other 7 keep being validated normally.
- No change in visual/gameplay behavior — it just stopped logging a false error to the console. Backup in `~/edits/orig/TownRetailOriginalObjectLayout.cs.bak`.

## Koh too small in town interiors (fixed)

- The user reported (with a screenshot, inside an interior with a wood floor/round rug — probably the bowling alley) that Koh (the red character) was visibly smaller than the NPCs next to him.
- Cause: `ConfigurePlayerView` (`TowerGameController.Movement.cs`) applied a `framingScale = InteriorCameraDistance / _townCameraDistance` (7 / 9.5 ≈ 0,737) only to Koh's own sprite whenever `_interior` is true — the intent was to compensate the interior camera being closer (which, by perspective, would make everything look bigger). But **no other character** (`TownCharacterSpriteView`, used by all regular residents; `SilverSpriteView`/`RacetrackResidentSpriteView`; `NicoSpriteView`; etc.) has any such compensation — they are always drawn at the authored size, letting perspective act freely. Result: only Koh shrank ~26% inside any building, while the rest of the cast stayed normal (larger, for being closer to the camera) — exactly the asymmetry in the screenshot.
- Same finding was already recorded earlier in the section "Stretched Koh in the tower": the retail game never corrects sprite scale because of camera distance/angle, it only lets the engine's natural perspective act.
- Fix: removed the interior compensation from both Koh (`ConfigurePlayerView`, which now always passes `framingScale = 1f` to `KohSpriteView.ConfigurePresentation`) and the special "wookie" NPC (`SpawnStoryResident` in `TowerGameController.StoryActors.cs`, which had the same formula to match Koh's height — removed as well, otherwise the two go out of sync again). `KohSpriteView` and `TowerGameController.Camera.cs` keep `InteriorCameraDistance`/`_townCameraDistance` as normal (that only controls the camera's actual position/distance, it did not change).
- General character audit (at the user's request): the `pixelsPerUnit` of each sprite sheet (Koh 48, regular residents 48, Nico 30, pool outfits 32, decorative vase ~28,6) are distinct, correct authored values — each sheet has a different native resolution and the PPU converts it to the right world size; it is not an inconsistency, it is the expected case. I found no other character with off-pattern scale/framing.
- Backups in `~/edits/orig/TowerGameController.Movement.cs.bak`, `TowerGameController.StoryActors.cs.bak`. Not tested in the Unity Editor.

## Inventory: familiars were not counted in the "Items X/Y" count (fixed)

- User request: count the stored familiars in the total shown in the inventory menu's "Items X/Y".
- In `TowerGameController.Inventory.cs` (`DrawTowerInventory`), the header showed `itemCount/Inventory.SlotCapacity`, where `itemCount = count - FamiliarInventoryCount` — that is, it excluded the familiars from the count, even though the familiars occupy the same 20 shared inventory slots (confirmed by `TowerGameController.HomeStorage.cs`, which already sums `_townInventory.TotalItems + FamiliarInventoryCount` against the same `Inventory.SlotCapacity` when showing the total in the storage). Result: with familiars stored in the bag, "Items X/Y" showed an X lower than the bag's actual usage.
- Fixed: the "Items" header now shows `count/SlotCapacity` (`count` is already the items+familiars total, via `VisibleItemCount`). As a bonus, the "Familiars" tab (which before showed only the name, no number) now also shows `FamiliarInventoryCount/SlotCapacity`.
- The "Sort" button still uses `itemCount` (items only) to decide whether it appears, since sorting does not rearrange familiars.
- Backup in `~/edits/orig/TowerGameController.Inventory.cs.bak`. Not tested in the Unity Editor.

## OpenDyslexic font across the whole game + log colors (red damage, blue XP)

- Source font: `opendyslexic/OpenDyslexic-Regular.otf` (folder provided by the user). Imported at `Assets/AzureDreams/Fonts/OpenDyslexic/OpenDyslexic-Regular.otf` with a new `.meta` (`TrueTypeFontImporter`, same settings as the other `.ttf` already in the project: `fontSize 16`, `includeFontData 1` etc.).
- Important finding: the whole game UI (dialogue, combat log, menus, inventory, shop, settings, title, tutorial — everything that uses `GUILayout`/`GUIStyle`) already goes through a single central point: `TowerGameController._windowFont` (serialized field), applied to the whole `_windowSkin` in `InitialiseWindowSkin`. That field, in the scene `ReimaginedDemo.unity`, pointed at `LiberationSans.ttf` (the default font that comes with the TextMesh Pro package — there was no "PSX" font on purpose, even though there are two community fonts sitting loose in `Fonts/Community/ADStateDisplay/` (`azure_dreams_dialogue.ttf`, `azure_dreams_menu.ttf`) that are not referenced anywhere in the scene/prefabs — unused leftovers). I changed the `_windowFont` GUID in the scene to point at the new OpenDyslexic — that alone covers practically 100% of the game's text.
- The only place outside that system: the casino roulette payout labels (`TowerGameController.Casino.cs`, `SetupRouletteRoom`), which used a `TextMesh` 3D in the world with Unity's builtin font (`LegacyRuntime.ttf`). Changed to use the same `_windowFont` (with a fallback to the builtin if for some reason it is not set).
- I did not touch the two unused community fonts or the TextMesh Pro package's `LiberationSans.ttf` (it is not ours, and nothing in the project actually uses TMP).
- **Text colors** (user request: white for dialogue/log, blue for XP gain, red for damage):
  - Dialogue and log were already white by default (`_bodyStyle.normal.textColor = Color.white`, inherited by `_messageStyle`/`_dialogueTextStyle`/`_logLineStyle`) — kept, no change needed there.
  - **Damage**: `TowerGameController.Movement.cs`, new helper `DamageLogSpan(int damage) => $"<color=#FF5454>{damage}</color>"`, used at the two places that build damage text for the log (`RecordTowerHit` — attack damage — and `RecordTowerHazard` — trap/hazard damage), in both English and Portuguese. I enabled `richText = true` explicitly on `_bodyStyle` (and by inheritance on `_messageStyle`/`_dialogueTextStyle`/`_logLineStyle`) to make sure the tag actually renders as a color instead of appearing as literal text. Checked that the log's line wrapper (`WrapTowerLogLines`) measures width via `GUIStyle.CalcSize`, which already ignores rich text tags correctly, so the tag does not interfere with line breaking.
  - **XP gain**: the floating "+N EXP" notice (`_experienceNotice`, shown only in the tower for 2s after leveling up/gaining XP) got its own style `_experienceNoticeStyle` (a copy of `_bodyStyle` with the color `TowerStatusColors.Paralysis` — the same blue already used in the game for the paralysis status, reused to keep the palette consistent instead of inventing a new blue).
  - The "etc" of the request: I did not invent more categories (healing, level up, item, etc.) without confirming — damage and XP are the only ones explicitly mentioned. If you want more colored categories (healing in green, for example), just ask.
- Backups in `~/edits/orig/ReimaginedDemo.unity.bak2`, `TowerGameController.cs.bak`, `TowerGameController.Movement.cs.bak2`, `TowerGameController.Casino.cs.bak`. Not tested in the Unity Editor — open the scene and check that the font loads (new GUID) and that the log/dialogue/menus appear in OpenDyslexic, and that damage in combat shows the number in red.

## Koh proportion inconsistent across town/interiors/tower + idle breathing (fixed)

- **Cause of the different proportion**: `KohSpriteView.LateUpdate` rotated Koh's sprite only on the Y axis to follow the camera (`Quaternion.Euler(0, camera.eulerAngles.y, 0)`) — a "fixed vertical" billboard that does NOT follow the camera's pitch. Such a billboard suffers genuine flattening the more the camera looks down: town uses a 35° pitch, interior 55°, tower 56,25° — that is why it flattened more inside buildings/the tower than in town. Meanwhile, **every NPC and monster** uses `Rendering.CameraFacingSprite`, which copies the camera's FULL rotation (`transform.rotation = camera.transform.rotation`) — a full billboard, with no flattening at any angle. Only Koh was divergent.
- Fixed: Koh's billboard now uses the camera's full rotation (`billboard = camera.transform.rotation`), like `CameraFacingSprite`. Same proportion at any camera pitch, like the rest of the cast. This is also consistent with the earlier removal of `_uprightHeightScale` (section "Stretched Koh in the tower"): with no flattening to compensate, no per-angle scale correction is needed — the root cause of both problems (stretched before, flattened now) was always this inconsistency between Koh's billboard and the other characters'.
- **Idle breathing**: there is no "animated idle" sprite sheet for Koh at all (standing still he uses a single static frame, `cycle.idle`) — what existed was an `idleBob` that displaced the whole sprite (feet included) up and down, looking like floating/hopping rather than breathing. Replaced by a light vertical "stretch" (~2,5%, slow rhythm, `Mathf.Sin` instead of the fast `1-cos` from before) applied via `transform.localScale.y`, instead of position. Since the pivot of Koh's sprite sits near the feet (`pivotY` in `CreateRetailBodyFrame`), stretching the scale from that pivot keeps the feet planted on the ground and concentrates the movement in what is farthest from the pivot — chest and head — reading as breathing rather than a whole-body sway. It is only active when he really is standing still (not swimming, eating, sleeping, paralyzed, walking, in the air, carrying, pushing, attacking or leveling up).
- Backup in `~/edits/orig/KohSpriteView.cs.bak2`. Not tested in the Unity Editor.

## Tower arch still blocking (different cause: skipping Kewne's conversation) + line height of the new font (fixed)

- **1st floor arch still blocking**: the previous fix ("Tower entrance arch blocking passage") handled the normal path (full arrival cutscene), but there was a second path I had not seen: holding cancel during Kewne's opening conversation calls `SkipKewneMeeting()` (`TowerGameController.Tutorial.cs`), which sets `_kewneSkipTransition = true` and calls `EnterTower()` directly. In `EnterTower` (`TowerGameController.cs`), `BuildTowerFloor`/`BuildManagedTowerFloor` always create the 1st floor door closed (`CreateInnerTowerDoor`), but the only thing that opens it and then clears the `_innerTowerDoor` reference is the coroutine `PlayTowerArrival` — which only runs when `!_kewneSkipTransition`. Result: skipping Kewne's introduction, the door was created closed and was **never** opened or released — a permanent block for the rest of the run, exactly the user's screenshot (arch with a red curtain, impassable).
- Fixed: in `EnterTower`, when `_kewneSkipTransition` is true (also skipping the arrival cutscene), the door is opened and the `_innerTowerDoor` reference cleared right away, instead of only when the coroutine runs.
- **OpenDyslexic font line height cutting text**: I found the concrete clipping point — `DrawMessageWindow` (dialog box/combat log) used `const float logLineHeight = 21f`, a fixed value calibrated for LiberationSans (the old font, more compact) at 15pt, used as the height of each line drawn with `_logLineStyle`, which has `TextClipping.Clip` on. OpenDyslexic is visibly taller (larger x-height, thicker ascenders/descenders) — at 15pt the real line height went past 21px, cutting the base of letters with a descender (g, y, p, j) and leaving wrapped lines closer together than they should be.
- Fixed: `logLineHeight` is now measured on the spot with `_logLineStyle.CalcHeight(new GUIContent("Ag"), 1000f)` (a string with an ascender and a descender, to get the real height the active font needs), with a floor of 21 (it never goes below the old value). This way it keeps working even if the font changes again in the future, without having to recalibrate a magic number every time.
- **Note for later**: the save/load screen (`TowerGameController.SaveSummary.cs`, `DrawSaveSlotList`/`DrawSaveSlotSummary`) also uses `TextClipping.Clip` with 18-19px lines at 13pt (`_saveSlotLabel`) — a similar ratio (18/13 ≈ 1.38, same as the 21/15 that caused the clipping in the log). I did not touch it yet because there the lines already have a little intentional overlap in the Rects (compensated by the text's centered vertical alignment), and changing the height without also readjusting each line's Y offset could turn "clipping" into "overlap" without me being able to see the result in the Editor. If after testing the log/dialogue clipping still shows up on the save screen, I will flag that as the next place to look.
- Backups in `~/edits/orig/TowerGameController.cs.bak2` (door) and `~/edits/orig/TowerGameController.cs.bak3` (line height — applied on top of `.bak2`, both preserve the state before each edit). Not tested in the Unity Editor.

## Inventory text still clipped after the font fix (fixed)

Problem: even after the `logLineHeight` adjustment in the combat log/dialogue,
the Inventory screen kept showing the top of the letters clipped (e.g.:
"Serapim", "Antidoto") in the item list rows. User screenshot:
"STILL CLIPPED".

Root cause: the Inventory list (`TowerGameController.Inventory.cs`) draws
each row in a `Rect` of FIXED height (23f, spacing 24f), calibrated for
the old font. OpenDyslexic has larger ascent/descent metrics than the
old font for the same `fontSize`, so the 17pt text (`_bodyStyle`)
no longer fit inside the 23px row - the top of the letters was clipped.
This same pattern (fontSize taking up almost 100% of the row height) existed
in several other places of the code (shop, save screen, title, settings, HP HUD
in Portuguese).

Fix: instead of rewriting the geometry of each screen (which risked
breaking the number of visible rows per page, pagination, etc.), I reduced the
`fontSize` of all legacy text styles that use fixed width/height,
giving some breathing room for OpenDyslexic:

- `_bodyStyle` (default text, used in the Inventory): 17 -> 15
- `_messageStyle` (dialogue/log): 15 -> 13
- `_shopDialogueStyle` (monster shop): 15 -> 13
- `_saveSlotLabel`/`_saveSlotHeading` (save screen): 13 -> 12
- `_settingsHeadingStyle` (settings title): 17 -> 15
- `_dialogueSkipStyle` (skip dialogue notice): 14 -> 12
- `_portugueseHpStyle` (HP HUD in Portuguese): 14 -> 12
- `_titleOptionStyle` (title menu, `Title.cs`): previously used
  `fontSize = rowHeight` (taking up 100% of the row height, with no
  margin at all); it now uses `fontSize = rowHeight * 0.78f`, leaving ~22% of
  free space for the font's ascent/descent.

Since `InventoryNameStyle()` derives from `_bodyStyle` without overriding the
`fontSize`, the fix directly covers the Inventory item and familiar list,
as well as preventively protecting the other screens that use the
same fixed-height Rect pattern.

Changed files: `TowerGameController.cs`, `TowerGameController.MonsterShop.cs`,
`TowerGameController.SaveSummary.cs`, `TowerGameController.Settings.cs`,
`TowerGameController.Tutorial.cs`, `TowerGameController.RetailArt.cs`,
`TowerGameController.Title.cs`.

## "Continue" button replaced with a page corner icon (in the style of the original)

Request: in the dialog boxes where the only option is "Continue"/"Continuar" (an
NPC/story line being merely confirmed, with no real choice), replace the
whole button bar with a small symbol in the bottom right corner, like a
book page being lifted - like the one in the original game.

Cause of the old look: every single-line story talk (`StoryTalk` in
`TowerGameController.TownStories.cs`) always goes through `StoryAsk` with a
single choice labeled "Continue"/"Continuar". That single choice fell into the same
path as `DrawStoryChoices`, which draws a full-width button bar
(`DrawInventoryButton`) reserving a whole row of height in the panel -
hence the blue "Continue" rectangle in the screenshot.

Fix (`TowerGameController.cs`, method `DrawMessageWindow`): added
the `singleContinueChoice` flag (true when there is exactly 1 story choice
labeled "Continue"/"Continuar"). When it is true:
- `choicesHeight` becomes 0 (it no longer reserves the button row in the panel);
- the text indicator "  ›" (already used for simple dialogue with no choice) is
  suppressed so it does not duplicate the new icon;
- instead of `DrawStoryChoices`, it calls the new `DrawContinuePrompt(panel)`.

`DrawContinuePrompt` draws a small icon (20x20) anchored in the bottom
right corner of the dialog panel itself, with a light vertical
"breathing" animation (sine, the same technique already used in Koh's idle animation)
simulating the page being lifted. The icon is generated at runtime by
`BuildPageCornerIcon()` (procedural 28x28 texture, no imported asset
needed): a triangle in the corner representing the page fold, with a parchment
tone in the middle, a light edge on the diagonal (shine of the lifted tab) and
a shadow at the tip right in the corner (crease of the fold). The whole panel stays
clickable (an invisible `GUI.Button` over the `panel`) calling
`PickStoryChoice(0)`, so clicking anywhere in the box also advances -
besides the keyboard/controller interact button, which already worked before without
needing the drawn button (`HandleTownStory` already dispatched
`PickStoryChoice(_storyChoice)` directly on `_interact.WasPressedThisFrame()`).

This path only applies to the SINGLE choice case named "Continue"; dialogues
with 2+ real options (yes/no, multiple story responses, visitor
choices etc.) keep drawing the buttons normally.

Changed file: `TowerGameController.cs` (method `DrawMessageWindow` +
new methods `DrawContinuePrompt` and `BuildPageCornerIcon`).

## First floor arches still blocking Koh (real root cause: aborted coroutine left the door stuck)

Request: "there are still arches on the first floor that won't let koh through. review
all the arches" - after the previous fix (the path that skips Kewne's
conversation), the problem kept appearing.

Investigation: the game has only ONE playable door object on the floor (a
single `_innerTowerDoor` field in `TowerGameController.Entrance.cs`) - all the
other arches visible on the floor are just decoration from the dungeon
generator (`RetailTowerFloor`/`Doorway()`, faithful to the original), with no blocking
logic of their own. So "several arches stuck" in practice always comes back to
this same blocking mechanism of the floor 1 entrance door
(`CrossesClosedTowerDoor`), only able to get stuck on different occasions.

Root cause found: `CrossesClosedTowerDoor` blocks the whole floor
as long as the `_innerTowerDoor` field points at any door, no matter
whether it is visually open or closed - the `TownGateDoor` stored
no state of "how open it is", only the visual rotation of the leaves. The
cleanup of that field (`_innerTowerDoor = null`) only happened at the END of the
coroutine `PlayTowerArrival()` (the arrival walk). But that coroutine's
loop had a guard `if (!_towerArrivalPlaying || !actor || !door)
yield break;` right after the `for`: if the sequence were interrupted midway
(for example via `StopTowerEntrance()`, or the actor/door being destroyed in
the middle of the animation) that `yield break` jumped RIGHT over the cleanup -
the door was left physically half open/closed and `_innerTowerDoor`
kept pointing at it, blocking that pair of tiles forever
for the rest of the floor (for Koh and for monsters alike).

Fix (two layers, so as not to depend only on remembering to clear the
reference in each new path that shows up in the future):

1. `TowerGameController.Entrance.cs`, `PlayTowerArrival()`: the
   `yield break` guard was replaced with unconditional cleanup after the loop - `if (door) {
   door.SetOpen(0f); ... }`, `if (actor) { ... }`, `_innerTowerDoor = null`
   always run, no matter how the loop ended.
2. `TownGateDoor.cs`: the property `public float OpenAmount` was added,
   updated inside `SetOpen`. `CrossesClosedTowerDoor` now also
   checks `_innerTowerDoor.OpenAmount >= 0.98f` besides the reference existing -
   so even if a reference is left behind in some future path,
   a door that is really open never blocks the floor again. The two layers
   are independent: only one of them failing no longer freezes the game.

Changed files: `TowerGameController.Entrance.cs`, `TownGateDoor.cs`.

## Special abilities and passive traits of monsters (partial)

Request: implement special abilities (e.g.: Dragon ingesting metal, Manoeva
copying a target) and passive traits (e.g.: Naplass's narcolepsy, Dreamin's sleep
resistance passed on to Koh) of the monsters, using the original game's decomp
as a reference.

What was implemented:

1. **Naplass's narcolepsy**: each turn in which the Naplass is aware of
   Koh, there is a 1 in 32 chance of it dozing off on its own for 4 turns (same as
   the original, see `start_naplass_status_action.c` in the decomp). This uses
   the same generic status immunity gate (`Status()`), so if
   the Naplass ever gains a Sleep-proof talent (through fusion, for
   example), the narcolepsy stops applying automatically. This ability
   is involuntary, which is why it was deliberately kept OUT of the
   `HasSpeciesCommand`/collar command menu system (which is for abilities
   the player can order a tamed familiar to use, such as Dive or Create
   Stone) - a tamed Naplass does not gain a manual "sleep" command in
   the menu, it keeps dozing off on its own.
   New: `NaplassNarcolepsy()`, `HasInvoluntarySpeciesAction()` in
   `TowerGameController.SpeciesActions.cs`; trigger point adjusted in
   `TowerGameController.Movement.cs`.

2. **Dreamin's sleep resistance passed on to Koh**: while the Dreamin
   is out of the bag and actively following Koh (not stored), the
   Dreamin's Sleep-proof talent also protects Koh against being
   put to sleep - imitating the "resistance lent by the active familiar"
   trait of the original game. The implementation is generic: any status
   immunity talent an active familiar has (Sleep-proof,
   Confusion-proof, Blind-proof, Paralysis-proof, Poison-proof,
   Magic-Bind-proof, Brainwash-proof) starts protecting Koh as well, not only
   the Dreamin's sleep specifically. This union was deliberately restricted
   to the single place where the game decides "does this status land or not"
   (inside `Status()`), and not to `HasTalent()` in general, so as not to leak the
   familiar's attribute talents (Quick, HP Increased, Growth Promoted etc.) to
   Koh - only status resistances are shared.
   New: `HasActiveFamiliarImmunity()` in
   `TowerGameController.ItemEffects.cs`.

What was **not** implemented in this pass, and why:

- **Dragon ingesting metal**: the `unit_progression.json` JSON already has the
  `likesMetal` field per unit, but the `UnitGrowth` struct in
  `TowerGameController.Experience.cs` does not deserialize that field yet (it only
  reads `likesPitas`/`likesBigPitas`), and there is no
  Metal/Egg/Vegetal/Meat case in `ApplyInventoryEffect`
  (`TowerGameController.ItemEffects.cs`) - only Herb/Fruit/Seed/Scroll/
  Bell/Glasses/Loupe/Ball/Crystal. On top of that, it was not possible to confirm
  whether `ItemSystem.Kind` (inside the closed DLL `AzureDreams.Core.dll`) really
  has a `Metal` member - that DLL is pre-compiled and closed, and this
  environment has no .NET reflection/decompilation tool to
  verify for sure (only the `strings` utility, which is inconclusive
  for confirming enum members). Risking a reference to an enum member that
  may not exist would break compilation with no way to
  detect that here. It stays as a next step, ideally confirming in
  the Unity Editor whether `ItemSystem.Kind.Metal` exists before implementing.

- **Manoeva "copy a target"**: it is already implemented in
  `TowerGameController.SpeciesActions.cs`
  (`QueueManoevaSplit`/`ResolveManoevaClones`), but the real mechanism (confirmed
  in the decomp, `copy_linked_position_and_check_status.c`) is the Manoeva
  cloning/splitting itself when it takes damage - not copying a target's attributes. No
  change was needed.

- **The other ~19 species with unique AI in the original game** (per the
  dispatcher `select_creature_action_and_target.c` of the decomp): Baloon,
  Troll, Golem, Tyrant, Weadog, Garuda, Killer, Stealth, Zu, Mandara,
  Picket, Viper, Blume, Saber/Snowman, Noise, Cyclone, Pulunpa, and the
  ACTIVE ability of the Dreamin to put an adjacent target to sleep (separate from
  its passive Sleep-proof trait, which already existed in the JSON and is now also
  passed on to Koh). None of them has been ported yet - they stay as the scope of
  a next pass, if the user wants.

Changed files: `TowerGameController.SpeciesActions.cs`,
`TowerGameController.Movement.cs`, `TowerGameController.ItemEffects.cs`.

---

## Session: monster AI - Garuda, Nyuel, Dragon, turn order, Manoeva and ~6 new species

**Important correction about the Manoeva**: the note from the previous pass said
that the Manoeva clones/splits when it takes damage
(`QueueManoevaSplit`/`ResolveManoevaClones`), based on the decomp file
`copy_linked_position_and_check_status.c`. Rereading that file more
calmly in this pass, it became clear that it is only a low-level helper for
copying position/sprite for a chain of linked entities (rendering),
not evidence of a "clone when taking damage" mechanism. The Manoeva's real
ability, confirmed in `select_creature_action_and_target.c` (label
`check_forward_target`), is **disguise**: it aims at the cell in front of it and,
if there is an eligible monster there, it copies it (it never copies another Manoeva); if
there is no monster but there is an item on the floor, it copies the item. The old
cloning code was removed and replaced with the real disguise (details
below). This also corrects the earlier caveat "No change was
needed" about the Manoeva - everything changed.

1. **Monster turn order**: the monsters decided their target/direction
   using `_playerCell` (Koh's position BEFORE he moved this turn),
   even though `ResolveTurn` (closed, from the DLL) applies Koh's movement with
   the highest priority. That made the AI react to Koh's old position, one
   turn "behind". Now the monsters' target/line of sight uses
   `kohActedCell` (= `destination`, the cell where Koh will actually
   be this turn), as if the turns were sequential. The physical
   occupancy check used to validate the random attack of a confused
   monster still uses the real `_playerCell` (that is not an AI
   decision, it is occupancy validation).
   Changed: `TowerGameController.Movement.cs` (`CommitTowerTurn`).

2. **Garuda's Abduct**: a 1 in 16 chance per turn of picking up an adjacent
   familiar (red or blue - never Koh, by construction: it only scans the
   two familiar slots, same as the decomp) and teleporting it to a random
   open cell of the floor, reusing the same teleport as the warp
   traps (`WarpTrapActor`). Garuda joins
   `HasInvoluntarySpeciesAction` (together with the Naplass) so it never shows
   up as a manual command in the collar menu.
   New: `TryGarudaAbduct()` in `TowerGameController.SpeciesActions.cs`.

3. **Nyuel recovers MP with any herb**: before, it only healed MP with Pita
   Fruit (like any other species); now, when eating ANY herb
   (`ApplyHerb`), the Nyuel recovers full MP, regardless of the type.
   Changed: `ApplyHerb()` in `TowerGameController.ItemEffects.cs`.

4. **Dragon eats metal**: the `likesMetal` field already existed in the
   `unit_progression.json` JSON but was not read (`UnitGrowth` did not have the
   field), and there was no "item is metal" logic at all. Fixed:
   `UnitGrowth` gained the `likesMetal` field; `ApplyInventoryEffect` gained
   a case for metal items (`IsMetalItem`: all swords and all
   shields except Wood/Leather/Mirror/Diamond, ids confirmed in the
   catalog `Resources/Town/Retail/inventory_text.json`) that restores the monster's
   MP according to `likesMetal`, same as the pattern already used for
   likesPitas/likesBigPitas. Confirmed via the .NET reflection tool
   (item 6) that `ItemSystem.Kind` does NOT have a `Metal` member - which is why the
   detection is by `Kind == Sword || (Kind == Shield && subtipo nao excluido)`
   instead of a dedicated enum.
   Changed: `TowerGameController.Experience.cs` (`UnitGrowth`),
   `TowerGameController.ItemEffects.cs` (`IsMetalItem`, `ApplyMetal`).

5. **.NET reflection tool**: as requested, a .NET metadata reader (ECMA-335) was
   built from scratch in pure Python (no network, no sudo,
   no dependencies - none of the three usual ways of installing a
   reflection tool worked in this environment). It lives in
   `~/tools/dotnet_reflect.py` on the machine where Unity runs (outside the
   game repository). Usage: `python3 dotnet_reflect.py <dll> list-types`,
   `... type NomeDoTipo` (lists fields, including enum values) or
   `... find trecho` (search by name). It was used to confirm the values
   of `ItemSystem.Kind` (item 4) and of `MonsterSpecies` (items 6-7).

6. **Manoeva's disguise** (see the correction at the top of this section): from
   floor 16 (or in the second tower - `ManoevaCanDisguise`, a threshold chosen
   because that exact data was not extracted; Manoeva floors 5-19 are left
   without the ability, 27-30 always have it because they are in the second tower and above
   floor 16) the Manoeva aims at the cell in front of it: if there is another
   monster (not another Manoeva), it copies it; otherwise, if there is an item on the floor,
   it copies the item. While disguised it stays still (it does not move), but
   it keeps attacking if a target comes adjacent. Attacking or taking
   any damage undoes the disguise (hooked both into the damage computed against
   monsters and against the familiar/blue ally, in
   `TowerGameController.ItemEffects.cs`). While disguised, no other
   monster will choose that Manoeva as a target (exclusion in
   `targetFamiliar`/`targetBlue`). Familiars (red and blue) can also
   disguise themselves automatically by the same rule; a familiar
   disguised as an ITEM cannot move (a familiar disguised as a monster
   keeps moving normally, as requested), and the player can
   order the familiar back to its original form at any time through the new
   "Forma Original" command in the collar menu (`ManualOrder.Species`).
   New: `_manoevaDisguised`, `ManoevaCanDisguise`, `TryManoevaDisguise()`,
   `RevertManoevaDisguise()` in `TowerGameController.SpeciesActions.cs`;
   trigger/revert/movement-block points in
   `TowerGameController.Movement.cs`; manual command in
   `TowerGameController.InventoryMenu.cs`. Removed:
   `QueueManoevaSplit`/`ResolveManoevaClones`/`_manoevaCopies`/
   `_manoevaCloneCandidates` (old mechanism, based on the wrong
   understanding of the decomp).

7. **~6 of the ~19 species with their own AI that were missing**: while investigating
   the dispatcher `select_creature_action_and_target.c` of the decomp, I found that
   almost every species already has a `hiddenSpellId` configured in
   `unit_progression.json`, and the generic monster magic system
   (`PrepareMonsterSpell`) already uses that spell automatically at range -
   that is, Golem (paralysis at range), Stealth (blindness at range),
   Tyrant (damage at range), Killer (damage at range), Noise and Dreamin
   (sleep at range - the ACTIVE ability of the Dreamin, separate from the
   passive Sleep-proof trait) and Baloon (damage at range) **already worked**
   without any change, only with data that was already in the JSON. What actually
   was missing were contact abilities that the generic magic system does not
   cover (it only covers ranged attacks):
   - **Troll**: attacks at range (up to 10 cells) throwing a weapon
     when aligned in a row/column/diagonal and with a free line of sight -
     the same damage resolution as the normal attack, only farther away (the Troll is
     deliberately excluded from the generic magic system, so it needed
     its own path).
   - **Zu and Cyclone**: paralyze in the melee attack.
   - **Blume**: brainwash (Brainwash) in the melee attack.
   - **Viper**: poisons in the melee attack (the decomp shows the Viper
     chasing items on the floor before attacking; I simplified it to only the
     poison on contact, which is the monster's best known/documented
     behavior in the original game, and left the item chasing out).
   - **Weadog**: MP drain (status MP_DRAIN) in the melee attack,
     instead of the normal damage (in the decomp it targets the player when an ally is
     low on MP; I simplified it to apply whenever it attacks, without checking the
     ally's MP).
   All of those five (Zu/Cyclone/Blume/Viper/Weadog) replace the attack's damage
   with a status, in the same pattern already used for Mandara's confusion
   (`TryMandaraSpin`) - the melee attack "turns into" the ability
   instead of causing normal damage that turn.
   New: `trollRangedAttack` (extension of the `attack` bool) and
   `TryStatusOnAttack()` in `TowerGameController.Movement.cs`.

What was **still not** implemented, and why:

- **Saber/Snowman**: in the decomp their ability is to attack/destroy
  adjacent constructions (fire/ice wall), not an action against Koh or
  familiars - there is no direct equivalent in the systems that already exist
  (damage, status, teleport) and it would require new logic to interact with
  the Volcano/Glacier obstacles. It stays pending.
- **Pulunpa**: the configured `hiddenSpellId` (26) generates neither damage nor
  status through the generic system (`DirectSpellPower`/`DirectSpellStatus`
  return 0 for that magic family), and the decomp shows a very
  specific condition (an internal counter == 0 and the touched neighbor has to be
  exactly the main ally) that cannot be mapped with confidence onto
  the current systems without risking inventing an effect that does not exist in
  the original game. It stays pending.
- **Picket**: it already chases/attacks normally through the generic movement AI,
  but its special ability in the decomp is a more complex state
  machine (chases vs. flees vs. "tangles up" near a specific
  ally) that I did not map with confidence onto a concrete effect.
  It stays pending.
- **Killer**: the generic ranged attack (via `hiddenSpellId`) already
  works, but the decomp shows that it turns an internal "ambush" flag on/off
  that probably grants a critical bonus when it attacks without having
  been noticed - I did not find a clear and safe hook in the current combat
  system for that nuance without risking changing everyone's critical
  chances by mistake. It stays pending.

As in this whole session, nothing was compiled/tested in the Editor (no Unity
available here) - the changes were verified by careful reading and
brace balance checking, not by real compilation.

Changed files in this section: `TowerGameController.Movement.cs`,
`TowerGameController.SpeciesActions.cs`, `TowerGameController.ItemEffects.cs`,
`TowerGameController.Experience.cs`, `TowerGameController.InventoryMenu.cs`.

## Verifying the combat calculations against the original game (2026-11-18)

User's request: confirm whether the combat calculations (physical damage, magic
damage, defense, critical, elemental affinity) match the original game,
with the explicit exception of "evade" (dodge), which was broken in the
original and was deliberately fixed - that fix must be kept.

### Where the real calculation lives

The combat formula is not in the Unity project (`Scripts/`) - it lives in the
library project `AzureDreams/AzureDreams.Core/Combat.cs` (compiled
into `AzureDreams.Core.dll`, referenced as a plugin by Unity). That
file is itself a commented line-by-line translation of the
decomp function `resolve_attack_damage_and_effects`
(`azure-dreams-decomp/src/dungeon/effect/screen/change.c`, definition
at line 271) and of `prepare_directional_attack` (same file, line 626).

### What was checked and matches the original exactly

- **Physical elemental affinity** (`Elements.AffinityPhysical` /
  `ProtectingStatusId`): the cycle Fire -> Wind (+1) -> Water (+1) -> Fire
  (+1), with -2 for the unfavorable element, and the statuses that nullify 1/4 of
  the attack (`WATER_PROTECT` against fire, `WIND_PROTECT` against water,
  `FIRE_PROTECT` against wind) match bit for bit with the decomp's three
  `if (attack_elements & 1/2/4)` blocks.
- **Height modifier** (`Combat.HeightModifier`): -1 if the attacker
  is 32+ units above the target, +1 if it is 32+ units below, 0 otherwise -
  same as the decomp (`height_diff >= 0x20` / `< -0x1F`).
- **Attack power scaling**: `a += (a * modifier) >> 3;` followed by
  the "occupied slots" bonus `a += (a >> 3) * occupiedSlots;` reproduces
  exactly the two equivalent lines of the decomp
  (`element_product >> 3` added to the original value, then the bonus for
  `count_occupied_entity_slots`).
- **Effective defense**: defense plus equipment bonus, halved with the
  Frog status (`FROG`), minimum 1 - same logic as the decomp (it only
  differs in the implementation detail of how "zero" is handled, with no gameplay
  effect).
- **Final damage and critical**: `delta = (defesa - poder) / 2`, and if it is a
  critical `delta = delta + delta/2` (that is, 1.5x), with the minimum damage
  forced to 1 if the result is not negative - it matches exactly with the
  decomp's `half_delta`/`quarter_delta` block, including the
  "critical multiplies by 1.5" logic.
- **Critical roll**: a threshold of `Luck/2` (if under the rage status) or
  `Luck/6` (the exact bits `>>1` / `>>6`), compared against a random
  number from 0-127 - identical to the decomp.
- **Hit roll (accuracy)**: the attacker's base value (`unk_84`) plus
  a bonus proportional to luck (`Luck`), halved if the target is the
  player with a subtype 2 shield - identical to the decomp, including the
  specific shield case.

### The "evade" (dodge): confirmed that the documented bug and the fix match the request

I traced the full flow: `prepare_directional_attack` sets a flag
(`0x4000000` in the attacker's `flags1C`) as soon as it finds the target, and only
gets to clearing that flag if the attack is considered "connected". The damage
function (`resolve_attack_damage_and_effects`) checks that same flag at
the start and, if it is still set, shows the error popup (-1) and returns
without applying any damage - that is, it is that flag that decides "hit" vs
"miss", not the return value of the functions (the two places that call
`prepare_directional_attack` - `begin_actor_attack.c` and
`begin_front_tile_attack.c` - completely ignore the return value).

The decomp has, inside the function itself, a comment from the decompilation
project's authors citing a bug documented by the community
(adrando.com/guide/bugs.html): the target's luck-based dodge roll
is only executed if the target is incapacitated (sleeping, paralyzed, blind
or out of MP) - an aware target never has a chance to dodge, only the
attacker's "accuracy" counts. Worse: even for incapacitated targets, that
roll uses a field (`unk_70`) that stays zeroed, that is, in practice it
never really works even there.

The fix already present in `Combat.PhysicalDodgeRoll` resolves exactly
this: every conscious (not incapacitated, valid species) monster now
gets a real dodge chance proportional to its Luck (1% for every 8
points of Luck, minimum 1% if Luck > 0), applied AFTER the attacker's
original hit roll - that is, the original dodge (broken,
practically nonexistent) was replaced by a mechanic that in fact
works, without changing anything of the attacker's hit roll. I confirmed that
this fix is intact and was not reverted.

### Not verified in this pass

The magic damage (`Combat.ResolveSpellDamage`) already has detailed
comments in the code citing the formula (affinity -1 per unfavorable
element, default bonus of `min(4*nivel, 99)` when it comes from `0xFF`), but I
did not locate and did not read the equivalent function in the decomp in this session to
confirm it line by line (the physical damage took most of the time
available). If you want, I can do that second verification in a next
batch.

**Conclusion**: the physical combat calculations (damage, defense, critical,
elemental affinity, height, hit roll) match the original game exactly.
The dodge (evade) stays fixed as requested - it was not, and should not be,
reverted to the original broken behavior.

## Monster special abilities - Viper, Weadog, Manoeva, Picket, Atrocious and the Dragon's diet (2026-11-18)

Six mechanics requested in the same batch were implemented, all in
`TowerGameController.ItemEffects.cs`, `TowerGameController.Movement.cs` and
`TowerGameController.SpeciesActions.cs`:

### 1. Atrocious (Killer's talent): +10% fixed critical

Before, the Atrocious talent (`AtrociousTalent`) set the `ActorFlag.ANGRY` flag
on the attacker, which indirectly (and unpredictably) altered the base
critical chance formula, with side effects of the ANGRY flag in other
places of the game. I replaced it with a direct and predictable bonus, reusing
the same additive mechanism used by the swords (`DarkSword=+30`,
`SeraphimSword`/`Keepsake=+20`, etc.):

```csharp
// Atrocious talent (Killer): +10% de critico fixo, independente da arma.
if (HasTalent(actor, AtrociousTalent)) critAdjustment += 10;
```

In `TowerGameController.ItemEffects.cs`, inside the calculation block of
`critAdjustment`.

### 2. Picket: Quick ability (Haste) - two actions per turn

`MovementSpeedTurns` already controlled how many "extra steps" an actor gains per
turn through the `StatusId.SPEED` status (used by speed traps etc.).
I gave the Picket that bonus permanently and innately, but without overriding
an explicit status (for example, a Slow trap) that happens to affect it:

```csharp
private static int MovementSpeedTurns(CoreActor actor)
{
    if (actor == null) return 0;
    for (int i = 0; i < 4; i++)
        if (actor.StatusId(i) == StatusId.SPEED) return actor.StatusValue(i);
    // Habilidade inata do Picket ('Quick'/Haste - duas acoes por turno): sempre
    // hasteado quando nao ha um status de Speed explicito (ex: armadilha de Slow)
    // sobrepondo o valor acima.
    if (actor.Species == (byte)MonsterSpecies.PICKET) return 2;
    return 0;
}
```

In `TowerGameController.Movement.cs`.

### 3. Dragon (and any species with `likesMetal > 0`) eats coins and bells

The "eat metal" mechanic (`IsMetalItem`/`ApplyMetal`) already existed for
swords, shields etc. I extended it to copper/silver/gold coins (`ItemKind.Coin`)
and all bells (`ItemKind.Bell`: Sacred, Malicious, Familiar).

Problem found: the `ItemKind.Bell` branch of `ApplyInventoryEffect` already
unconditionally captured any bell BEFORE reaching the catch-all of
`IsMetalItem`, making the extension dead for bells. Fixed by adding an
exception to that branch, so that bells given to a creature that eats metal
fall into the eat-metal branch, preserving the bell's normal use by the player
or by allies that do not eat metal:

```csharp
else if (item.Kind == ItemKind.Bell &&
    !(target != _playerActor && (UnitProfile(target.Species)?.likesMetal ?? 0) > 0))
{
    PlayRetailSound(RetailSfx.Spell);
    ApplyBell(item.Subtype);
}
```

In `TowerGameController.ItemEffects.cs` (inside `ApplyInventoryEffect`).

### 4. Viper: "eats" (carries) eggs off the floor, gives them back when defeated

Confirmed in the decomp (`update_viper_item_grab.c`): the Viper detects an egg
(`ItemKind.Egg`) in an adjacent cell, "swallows" it (removes it from the floor) and spends 1 MP.
The decomp showed no logic for carrying persistently or for returning the
egg on death - that was implemented by explicit user instruction.

- New dictionary `_viperCarriedEgg` (`ActorRecord -> DungeonItemEntry`) in
  `TowerGameController.SpeciesActions.cs`, cleared in `ResetSpeciesActions()`.
- New method `TryViperGrabEgg(actor, cell)`: looks for an egg in a
  neighboring cell (via `BellSteps`), removes it from the floor with `_towerItemTraps.TakeItem`,
  stores it in the dictionary.
- New case in the species AI (`TryEnemySpeciesAction`): the Viper tries to grab a
  nearby egg (1/8 chance per turn) if it is not already carrying one.
- In `TowerGameController.Movement.cs`, in the creature defeat loop: if the
  defeated Viper was carrying an egg, it is returned to the floor via
  `DropTowerReward` (the same function used for the Water Medallion).

### 5. Weadog: normal physical damage AND MP drain at the same time

Correction of a wrong mechanic: the Weadog was in the same pattern as
Zu/Blume/Viper in `TryStatusOnAttack`, where the status REPLACES the normal
damage (1 in 4 rolls). The user confirmed that the Weadog must deal normal damage AND
apply the MP drain in the SAME hit, not one or the other.

- Removed `case MonsterSpecies.WEADOG` from `TryStatusOnAttack`.
- Added, inside the normal melee attack block (after
  `RecordTowerHit`), a separate chance (1 in 4, the same frequency as the old
  pattern) of queueing `StatusId.MP_DRAIN` in `_pendingMonsterStatuses`,
  WITHOUT skipping the normal damage:

```csharp
// Weadog drena MP no mesmo golpe que causa dano normal (nao substitui o
// dano, diferente de Zu/Blume/Viper - ver TryStatusOnAttack).
if (cs.Actor.Species == (byte)MonsterSpecies.WEADOG && RollSpawnRange(4) == 0)
    _pendingMonsterStatuses.Add((cs.Actor, target, targetCell, StatusId.MP_DRAIN, false));
```

In `TowerGameController.Movement.cs`.

### 6. Manoeva: restored the ability to multiply (besides copying form)

**Important correction**: in an earlier session I had removed the Manoeva's
ability to multiply when hit, because I understood (wrongly) that
it was an incorrect mechanic, and replaced it with the copy-form ability
(disguise). The user confirmed that they are TWO distinct abilities and that the
removal was a mistake - both must coexist.

I investigated the whole decomp of the `manoeva/` folder (`spawn_manoeva.c`,
`spawn_manoeva_from_record.c`, `update_actor_target_effect_action.c`,
`copy_linked_position_and_check_status.c`) and did not find the exact function
responsible for the multiplication - only the disguise/copy-form logic was
visible. There was also no recoverable backup of the earlier version (no
git history available in the session, no remaining `.bak` files).

**IMPORTANT - mechanic reconstructed, not extracted from the original**: I implemented
it from design judgment, without an exact source. If the user remembers the
original numbers (exact chance, proportion of the HP split), they should
replace the values below.

New method `TryManoevaSplit(ActorRecord target, int damage)` in
`TowerGameController.SpeciesActions.cs`:

- It only applies to WILD Manoevas (present in `_creatures`); a tamed
  Manoeva (familiar/ally) does not multiply in this implementation.
- Reconstructed chance: 50% (`RollSpawnRange(2) == 0`) per hit that would
  not be fatal.
- It only happens if there is a free adjacent cell (the same search logic used
  in `TryViperGrabEgg`) and if the HP remaining after the damage is > 1.
- It splits the remaining HP in half: the clone is born with `half` HP (via
  `SpawnManagedCreature(..., levelOverride: target.Level, allowSpawnSleep: false)`
  followed by overriding `Actor.Hp`/`Health`), and the original Manoeva is left with
  `half` HP as well.
- Important technical detail: since the damage returned by the combat function
  has NOT yet been applied to the target's HP at the moment `TryManoevaSplit` is
  called (the real application happens later, in the deferred damage
  pipeline), the method returns an ADJUSTED damage (`target.Hp - half`) instead of the
  original damage, so that the deferred damage pipeline leaves the original
  Manoeva with exactly `half` HP, without counting the damage twice.
- Called at the two points where `RevertManoevaDisguise(target)` was already
  called in `TowerGameController.ItemEffects.cs` (physical damage and
  `SpellOrImpactDamage`), right after the calculation of `damage`:

```csharp
if (damage > 0) damage = TryManoevaSplit(target, damage);
```

The copy-form ability (disguise, `TryManoevaDisguise`/
`RevertManoevaDisguise`) was kept intact and unchanged - the two
abilities now coexist, as requested.

## Magic graphics effects - audit and scrolls with no visual feedback (2026-11-18)

The user asked to "implement the magic graphics effects". I investigated
before writing anything, because there is already a very extensive and
working system for that: `TowerGameController.SpellPresentation.cs` (~560 lines),
with an orb/projectile that travels from the caster to the target, an
impact explosion, a fire wall (Fire Wall), sprites for Koh's sword
mixing and magic reflection (when the target has reflection active). That system was already connected in:

- Crystal ball (`CastCrystalBall`, `ItemEffects.cs`)
- Koh's manual wands/manual mixtures (`TryManualMixMagic`, `SpellPresentation.cs`)
- Familiar orders (`FamiliarOrders.cs`)
- Inventory menu / direct use of magic items (`InventoryMenu.cs`)
- Native monster magic in combat, including hidden abilities
  (`hiddenSpellId`) (`Movement.cs`)

I asked the user what exactly was missing, and they chose two things:

### 1. Scrolls (Scroll) with no visual feedback whatsoever - FIXED

I found a real gap: `ApplyScroll` (used when a scroll is
given/used on a target - sacred stone, confusion, reveal traps, remove
curse, skip a floor, convert items to gold) only played the sound
`RetailSfx.Spell`, with NO visual effect at all. And the THROWN
scroll (`ResolveThrownItem`, `ItemKind.Scroll` branch) had neither sound
nor any visual effect at all.

Fixed:

```csharp
private void ApplyScroll(DungeonItemEntry item, ActorRecord actor)
{
    // Efeito visual generico de magia no local de quem usou o pergaminho - antes
    // nao havia nenhum feedback visual aqui (so o som RetailSfx.Spell).
    Vector2Int scrollCell = actor == _playerActor ? _playerCell : actor == _familiarActor ? _familiarCell :
        actor == _blueCollarAlly?.Actor ? _blueCollarAlly.Cell :
        _creatures.Find(creature => creature.Actor == actor).Cell;
    SpawnFx(_fxMagic, CellPosition(scrollCell));
    switch (item.Subtype) { ... }
}
```

And in the thrown scroll branch in `ResolveThrownItem`:

```csharp
else if (target != null && item.Kind == ItemKind.Scroll)
{
    // Pergaminho arremessado nao tinha nenhum feedback visual/sonoro de magia.
    PlayRetailSound(RetailSfx.Spell);
    SpawnFx(_fxMagic, CellPosition(impact));
    if (item.Subtype == 1) CreateSacredTile(impact);
    else if (item.Subtype == 2) Status(target, StatusId.CONFUSION, 10);
}
```

Both in `TowerGameController.ItemEffects.cs`.

### 2. Review of the effects that already exist - no bug found

I did a careful read of all of `SpellPresentation.cs` and of the points where it
is called (`TickTurnPresentation` in `Movement.cs`), looking for logic bugs
(not fidelity of color/palette to the original game, which I have no way to
verify without running in the editor or finding the exact source in the decomp):

- I confirmed that `TickSpellPresentation` is NOT called twice per frame
  (the two call sites in `Movement.cs` are mutually exclusive branches
  of the same function `TickTurnPresentation`, called once per frame).
- The orb's life cycle (`SpellCue.Orb`) is created/destroyed correctly,
  including in the sword mixing path (`PresentSwordMixture`) and when
  clearing everything (`ClearSpellPresentation`).
- The magic reflection logic (`ReflectFrom`) interpolates correctly
  caster -> reflection point -> target, with the impact burst firing
  at the right moment (t >= 0.5).

I found no functional bug. If the user notices something specific
wrong when running in the editor (wrong color, odd timing, FX missing in
some particular magic), tell me with the specific case so I can
fix it - without knowing the exact target, rewriting palettes/timings would
be a guess, not a fix.

## Fix: elemental magics (mainly the "mix" ones) without an impact graphic (2026-11-18)

The user tested in the editor and confirmed that some magics - mainly
the "mix" ones (elemental families shared between a monster's native
casting and Koh's manual mixture) - showed no graphic effect. I asked him
to investigate before changing anything, but since he asked me to
compare with the original myself, I did the following:

1. I tried to find the exact magic effect rendering function in the decomp
   (`src/dungeon/actor/spell_resource_ids_g01008.c`, `begin_actor_spell_action.c`).
   Confirmed: in the original game, each magic's visual effect is overlay
   code loaded from the CD by ID (`load_spell_effect_code` -> `Control_CD`),
   not something that survives as readable C in the decomp - the same situation as the Weadog
   (only visible as a binary jump table). That is, there is no way to confirm the exact
   color per magic directly in the decomp; the logic below comes from internal
   consistency of the remake's own code, not from the original.

2. I simulated in Python the procedural sprite generator of the sword's "Mix Magic"
   (`BuildSwordMixtureSprites`) pixel by pixel to confirm that it really
   draws something visible in all 8 frames x 3 palettes (~100-116 pixels
   filled out of 1024, per frame/palette) - it is NOT generating an empty/
   invisible texture. That system (used by `TryManualMixMagic` via
   `QueueSwordMixtureCue`/`PresentSwordMixture`) is ok.

3. I found the real bug by reading `QueueSpellCue` (used when ANY magic is
   cast natively by a monster - including the same elemental
   families used by Koh's manual mixtures, see `MixtureFor`):

   - Families 0,1,2,3 (Breath/Sled/Brid/Rise - the "Sword" mixture group):
     the `impact` field only had a value for the Fire element
     (`<= 3 when element == Element.Fire => "FX_Fire"`); for Water or Wind
     it fell into `_ => null`, that is, **no impact effect was shown**.
   - Families 7 (Summon), 8 (Sword) and 9 (Sword): color and/or impact fixed in
     blue/water (`FX_Water`) **regardless of the caster's element** -
     a fire monster using a family 8 magic showed a water splash
     instead of fire.
   - Family 13 (Wave) and 15 (elemental variant of LoGrave, per the
     comment in `DirectSpellPower`: "LoGrave and its elemental variants"
     for families 14/15/16): both fell into the visual group of status
     (purple/smoke, together with blindness/sleep), instead of being elemental like
     family 14 (which stays in the same `Mixture.Wave` group). That made the
     SAME family have a different visual depending on being cast
     natively (fixed purple) or mixed manually by Koh (always
     elemental via `MixtureArt`).
   - Family 14: same as the families 0-3 case, the `impact` fell into `null`
     always (it is not in `<=3` nor in any other case).
   - Family 16 (the only magic with its own family, spell 49): fixed green
     color but fixed impact "FX_Water" - a combination inconsistent with itself.
   - Family 5 (elemental wall - fire/water/wind, `WallProtectionStatus`):
     the wind variant (spell 18) fell into the same `_ => azul/agua` as the
     others, instead of green/wind.

   **Fixed** in `TowerGameController.SpellPresentation.cs`,
   `QueueSpellCue`: the elemental families (0,1,2,3,6,7,8,9,13,14,15,16) now
   fall into the switch's `_` case (color/impact based on the REAL element of the
   caster, the same formula already used and proven in `MixtureArt`), instead of
   fixed values. Only the genuinely non-elemental families stay fixed:
   poison (4, green/smoke), wall (5, now with fire/water/wind correct
   by spell id), blindness (10), paralysis (11), sleep (12) and the placeholder for
   the spin without magic (17, spell==0).

**Expected result**: any monster casting natively a magic of the "mix"
families (sword/blade/summon/wave) now always shows an impact
effect, with the right color for the element of whoever cast it - before, several
family+element combinations showed nothing or showed the wrong color.
Since I have no way to open the editor, I asked the user to confirm whether this
fixes what he saw, and to point out any specific case that is still
wrong.

## 2026-11-18 - Traps: redesigned assets, Go Up spring, glowing pentagrams and new Go Down trap

Four-part user request, using the PNGs from
`_Redesigned assets/traps` for the Reimagined version of the traps.

### 1) Replacing the sprites of the Reimagined version

The 16 PNGs from `_Redesigned assets/traps` (blind, bomb, chaos, crack, frog,
go_up, go_up2, poison_trap, prison_trap, reversal_trap, rust_trap, seal_trap,
slam_trap, sleep_trap, slow_trap, upheaval, warp_trap) were copied to
`Resources/Reimagined/Tower/Traps/`, renamed to the exact resource name
that `TrapSprite()` (`TowerGameController.Traps.cs`) expects (e.g. `blind.png`
-> `Blind_trap.png`), with a new `.meta` for each one (own GUID, based on the
template already used in `Reimagined/Items/trap.png.meta` - `textureType: 0`,
`filterMode: 1`, `alphaIsTransparency: 1`). Since `AssetMode.Load` already looks
first in `Reimagined/...` before falling back to the classic, no code
needed to change - just the presence of the files in the right folder makes the swap.

There was no redesigned asset for the `Bump` trap: it keeps using the classic
sprite (automatic `AssetMode` fallback), since the user did not
provide that file.

### 2) `go_up2.png` - open spring after being triggered

I visually confirmed that `go_up.png` is the closed platform and `go_up2.png` is
the same platform open with a visible spring in the middle (the "swinging spring"
mentioned by the user). I copied `go_up2.png` as
`Go_up_trap_sprung.png` and implemented, in `TowerGameController.Traps.cs`:
- `GoUpSprungSprite()`: loads and caches that sprite (it exists only in the
  Reimagined; in Classic it stays `null` and the old behavior is kept).
- `AnimateTrapMarkerEffects()` (called every frame from
  `LateUpdate()` in `TowerGameController.Camera.cs`, right after
  `OrientVisibleTrapMarkers()`): when a Go Up trap has already been triggered
  (`!trap.IsActive`) and the spring sprite exists, it swaps the marker's sprite
  to `Go_up_trap_sprung` and applies a small continuous oscillation of
  rotation and scale (sine over time, with a seed per cell so they do not
  all stay synchronized) to give the swinging feel.

### 3) Seal and Frog pentagrams glowing

`seal_trap.png`/`frog.png` are each a single glowing pentagram image
(no separate "base" and "glow" layer), so the effect was
done as a continuous alpha pulse over the whole marker sprite -
same pattern already used for the second tower elevator's seal
(`AnimateSecondTowerElevator` in `TowerGameController.SecondTowerElevator.cs`).
This was also placed inside `AnimateTrapMarkerEffects()`: for
`Seal` or `Frog` traps, the opacity oscillates between ~56% and 100% (multiplied
by the base opacity that already indicates whether the trap is active or not).

### 4) New trap: Go Down

Implemented as a direct mirror of the Go Up, but descending one floor instead of
ascending:

- **`TowerItemTrapManager.cs`**: new value `GoDown` in the
  `TowerTrapEffect` enum, also added to `GeneratedTrapEffects` (it enters the
  normal per-floor draw cycle). In `GeneratedTrapEffect(floor, index)`,
  if the drawn result is `GoDown` and the floor is 3 or
  `TowerFloorRules.BeldoFloor` (40), it is swapped for `Slam` - that is, Go
  Down never appears on floors 1, 2 (already covered by the generic rule
  `floor <= 2 => Slam`), 3 or 40, exactly as requested.
- **`TowerGameController.Traps.cs`**:
  - `TrapSprite()`: `GoDown => "Go_down_trap"` (follows the same naming pattern
    as the Go Up, which also avoids the duplicated generic `_trap` suffix).
  - `TriggerTrapFor`: new `case TowerTrapEffect.GoDown`, which sets
    `_trapGoDown = true` when the one who stepped on it was the player and the game is in the
    `InTower` state. I did not need any extra floor restriction (like
    the `CanAscendFromFloor` used by the Go Up): since the trap is never generated
    below floor 4, the destination floor (`_floor - 1`) never goes below
    3, and `JumpToFloor` has no lower bound - the same mechanism used
    by the elevator to ascend works the same for descending.
  - `TrapDisplayName`: new entry `GoDown => "Go down"/"Descida"`.
  - New fields `_trapGoDown` and `_goDownTransition` (mirroring
    `_trapGoUp`/`_goUpTransition`).
  - `PlayGoDownTransition()`: coroutine identical in structure to
    `PlayGoUpTransition()` (fade to black in 0.3s, waits 2s, calls
    `CompleteTrapDescent()`).
  - `CompleteTrapDescent()`: `_towerRun.JumpToFloor(_floor - 1)` (with
    `Mathf.Max(1, ...)` as extra protection), rebuilds the floor and shows the
    message "Você cai para o Andar X".
- **`TowerGameController.Movement.cs`**: right after the block that consumes
  `_trapGoUp`, a new identical block for `_trapGoDown`, calling
  `PlayGoDownTransition()`.
- **`TowerGameController.cs`**: `_goDownTransition` added to the input
  guard (next to `_goUpTransition`) and reset to `false` together with
  `_trapGoUp` when switching floor/area.

**Generated assets for the Go Down** (there was no reference in the decomp
or in the redesigned assets for this new trap - it does not exist in the original
game, so the two sprites below are my own creations, generated
procedurally with Python/Pillow, and not hand-made art):
- `Resources/Reimagined/Tower/Traps/Go_down_trap.png` (1254x1254, with
  `.meta` following the same template as the other Reimagined textures): a
  hatch with a dark metal rim, two wooden doors with X-shaped iron straps
  and a dark central gap, in the same "3D button" style as the other
  redesigned traps, but in earth tones/dark metal (instead
  of the Go Up's gold/blue) to visually differentiate "going down" from
  "going up".
  same position/scale as the others (uses the same `TrapMarkerWidth` and
  `CreateTrapMarker` as always).
- `Resources/Tower/Traps/Go_down_trap.png` (80x60, `.meta` same as the
  classic template): a simple brown disc with a darker center,
  following the same blurry low-resolution "blob" style of the other
  classic sprites (which are also simple colored discs, not detailed
  pixel art).

Since I do not have access to the Editor, I could not check visually inside the
game (scale, framing on the marker, contrast on the tower floor) - I asked
the user to review these two sprites and the spring/pentagram animation
in-game and to say if anything needs adjustment.

## 2026-11-18 - Large images moved to StreamingAssets (async loading)

User request: move the graphics that can be streamed to `Assets/StreamingAssets`,
to make editing easier and improve loading in the Web version.

### What was moved (Resources -> StreamingAssets/Media)

Chosen destination: `Assets/StreamingAssets/Media/<mesmo caminho relativo>`, following
the convention that already exists in the project (`Media/Manual`, `Media/Portraits`,
`Media/Prologue`, overlay `Media/Reimagined`). `StreamedMediaUrl()` always builds the URL
from `Media/`, so using `StreamingAssets/Title` directly would require
a second loading path - I preferred not to create that exception.

- `Title/AngelOpeningFrames.png` (sprite sheet 1700x260, 10 angel frames)
- `Title/JordaImpactStar.png`
- `Title/Newborn.png`, `Title/WreathResting.png` (birth scene)
- `Title/RainCast/{Aunt,Grandpa}{Back,Front,Side}.png` (6 poses of the rain flashback)
- `Tower/Entrance/KewneDialogueSkip.png` (skip dialogue icon, 2.3 MB)

They deliberately stayed in Resources (small, or they are not images that can
stream): `Title/RetailEffects/*` (Crystals, Flare0-9, TitleLens shader,
data.json - a few KB in total and the shader cannot be streamed),
`Title/AuntRain`, `Title/GrandpaRain` (40x48 px), `Title/Manual/` and the
remaining `Title/Wreath*`. The old `.meta` files of these files were
removed and the new ones were generated with a new GUID.

The redesigned trap PNGs and the Go Down stay in Resources: they are used
in gameplay all the time and are small enough for the Resources cost
not to be relevant.

### New loader: `TowerGameController.StreamedMedia.cs`

- `StreamMediaTexture(relativePath, filterMode, wrapMode)`: cache per path
  (`_streamedTextures`), downloads via `UnityWebRequestTexture` (works in WebGL,
  where `Resources` is already bundled but StreamingAssets needs a request),
  resolves overlay/classic with `AssetMode.ResolveMedia` and respects the
  "redesigned-only" case (Classic shows nothing). While it has not loaded, it returns
  `null` and fires the request; when it arrives, the next call returns the texture.
- `StreamMediaSprite(relativePath, pixelsPerUnit)`: builds a `Sprite` with pivot
  0.5/0.5. `pixelsPerUnit` was checked in each original `.meta` before moving:
  48 for the rain cast, 96 for Newborn/WreathResting. Getting this value
  wrong leaves the sprite at the wrong scale in the scene.
- `ReleaseStreamedTextures()`: releases everything when the Classic/Reimagined
  style changes (`OnAssetModeChanged`) and in `OnDestroy`. Cache without LRU on purpose:
  several of these images stay visible at the same time (aunt + grandpa in the flashback),
  so dropping one in the middle of the scene would make it disappear.

### Updated call sites

- `TowerGameController.Prologue.cs`: `StartPrologue` and `DrawPrologueAngel`
  (Angel uses `Bilinear` + `Repeat`, like the original; the flight timer is only
  restarted when the texture arrives, so as not to lose the first frames);
  `PlaceBirthSprite` (ppu 96); `SetRainPose` (ppu 48); `DrawJordaImpactStars`
  (Point + Clamp, like the original).
- `TowerGameController.Tutorial.cs`: `DrawDialogueSkipPrompt` (Bilinear + Clamp).
- `TowerGameController.AssetMode.cs` (`OnAssetModeChanged`) and
  `TowerGameController.FloorMesh.cs` (`OnDestroy`): call `ReleaseStreamedTextures()`.

Brace/paren balance checked in every file touched.

### Pending

- The "title screen" itself is not in Resources as a single image. The
  big thing there is `AngelOpeningFrames` (already moved); the rest of the
  title screen is RetailEffects, which stayed in Resources because it is small.
- Bump trap: the user asked to use a rock image as the Bump sprite. The file
  was not accessible in the environment, so
  `Resources/Reimagined/Tower/Traps/Bump_trap.png` was NOT generated. When the file arrives:
  remove the white background (so it becomes transparent, like the other traps), save
  it with that name and create the `.meta` with the Reimagined template.

It was not possible to test in Unity (no Editor). I asked the user to check,
mainly in the Web build, whether the Title/Prologue/rain sprites in
StreamingAssets appear at the right scale.

## 2026-11-18 - Silver: Reimagined portrait and StreamingAssets movement regression fix

### Silver's portrait (Reimagined)

`SilverPortrait` (`TowerGameController.StoryActors.cs`) is now a property:
Reimagined uses `Dialogue/Grandpa_variant1_frame0` (a Reimagined-only file, already
listed as `*` in `Resources/Reimagined/media_overlay.txt`); Classic keeps
`Dialogue/Grandpa_variant0_frame0`, because Classic does not have variant 1.

### Fixed regression: Silver's sprites (RainCast)

`RacetrackResidentSpriteView` (the Grandpa Front/Back/Side sprites used by the
Silver) still loaded `Title/RainCast/*` with `AssetMode.Load<Sprite>`. Since
those PNGs were moved to `StreamingAssets/Media/Title/RainCast` in the
previous change, the load returned `null`, and the component fell back
to the `NPC_Dar` prefab look (wrong model). Now it downloads the cels with
`UnityWebRequestTexture` via `AssetMode.ResolveMedia`, with `filterMode` Point,
`pixelsPerUnit` 48 and pivot 0.5/0.5 (the same values as the original `.meta`). The
prefab's renderers stay hidden until the load finishes and are restored if it
fails.

### Pending: Hush's and Dr. Hal's models

I could not confirm the original model of these two. Findings:
- Hush uses the `NPC_Hush` prefab with `Town_Hush.png` (20x48, a 20x48 crop).
- Dr. Hal uses the `NPC_Dar` prefab (`Town_Dar.png`, 30x29). The comment in
  `TowerGameController.StoryActors.cs` says `Town_Dar` is "o sprite retail do
  velho", but the code leaves Hal's portrait as `null`, although the comment
  says he gets the Grandpa portrait. The comment and the code diverge.
- Silver: the documentation (`docs/Town-Minigames.md`) confirms that the original
  model is the Grandpa (Aunt/Grandpa cels), consistent with the fix above.

To fix Hush and Dr. Hal according to the original, what is missing is identifying each
one's resident record in `TOWN.BIN` (the method used for Vivian in
`docs/Town-Locations.md`: resident addresses minus
`0x8007D760`, person slot, presentation tables) or having a visual
reference from the original.

## 2026-11-18 - Reimagined sprite for the Bump trap

Rock image sent by the user installed as
`Resources/Reimagined/Tower/Traps/Bump_trap.png` (1024x1024, background already
transparent; the near-opaque alpha 250-254 normalized to 255 so the rock does
not stay slightly translucent). `.meta` copied from the `Go_up_trap.png.meta`
template with a new GUID. `TrapSprite()` already resolves `Bump` to `Bump_trap` by the standard name,
so no code changed; Classic keeps the original sprite.

## 2026-11-18 - RE of the town NPCs (Dr. Hal, Hush, Silver and minor ones)

Full details in `docs/Town-Locations.md`.

- Each retail person is registered by `register_person` (`jal 0x800C3050`,
  115 calls in TOWN.BIN): slot = `F_act_<nome>` - 62. Several NPCs share the
  same body and only change the palette through the `SpriteFrameState.clut` written in the init.
- Result: **Hush** = Tonka's body with palette +576 (the earlier `Town_Hush.png`
  was wrong); **Silver** = Romi/Dar's body with palette +576 (the
  Grandpa cels used before were the grandfather's); **Dr. Hal** = grandfather's (gigi) body with
  palette +640 (before it used the NPC_Dar prefab).
- `tools/extract_retail_town_residents.py` generates 63 animated banks (atlas +
  json with the original ticks) in `Resources/Town/Residents/Retail/`.
- `RetailResidentBanks.cs` applies the bank per npcId in `Spawn`,
  `SpawnStoryResident` and in the interior residents; it removes old views
  (OriginalTownSpriteView, RacetrackResidentSpriteView, SilverSpriteView,
  TownCharacterSpriteView, TownHumanoidView, WeedyIdleAnimation).
  `MatchHushVisualToKoh` and `SpawnRetailResident` respect the bank.
- Excluded: the 7 girls, Beldo, Koh, Kewne. Mapped only the NPCs with
  proven identity (table in the document).
- Not compiled yet: the PC shell is a Linux VM; compiling in Unity
  depends on computer use (activation pending).

### Continuation - dialogue tables and casino

- In the scenes, the dialogue table `(u16 falante, u16 indice, u32 script)` uses
  speaker = person slot. With this the following were mapped: gym (gym_woman,
  gym_developer, gym_legs, gym_hunter), the monster shop master (mamonoya),
  the bar hunters (hunter1-3, assumed order), the racetrack receptionist and husband
  (kicca/dai, inferred) and Jorda (yoda).
- The native atlases `RouletteAttendant` and `CasinoLoser` had their names
  swapped (the pixels match slots 44 and 43); `Casino.cs` now applies each
  one to the right resident.
- `RetailTownResidentSpriteView.Configure` can now be called again
  (it discards the previous frames/visual); before, a bank applied in Spawn
  prevented the scene's specific atlas (casino/gym) from being applied.
- Missing in Unity: the uncle (ozisan) in the family house and Cherrl's mother
  (nerdia). Without proven identity: isaac, chero, shiela,
  monster_shop_hunter, restaurant_hunter, arcade_attendant.

## 2026-11-18 - Familiar learns orb spell (10+ charges)

User request (a design rule, it did not come from the decomp):
- Giving a familiar an orb with 10 or more charges makes the familiar
  learn the spell instead of casting it. Level learned = charges / 10
  (same formula as `BallSpellLevel`). The orb is consumed entirely.
- An Acid Rain orb (subtype 17, spell 49) cannot be given to the familiar
  (`IsGiveableToFamiliar` excludes it; the option does not even appear).
- Maximum of 3 spells: it uses the actor record's 3 native
  slots (offsets 8/11/14: id, stored level, level), the same ones fusion,
  seeds and level-up already maintain. If the familiar only had the implicit native
  spell, it is written to slot 0 first, so it is not lost.
- If it already knows the spell's family: the level goes up if the orb's is higher;
  otherwise it refuses without consuming. If it already has 3 and it is a new spell: it refuses without consuming.
- The learned spell is converted to the familiar's element (as in fusion).
- It works in the tower and in the town (in the town only orbs of 10+ can be given).
- Orbs with fewer than 10 charges continue as before (the familiar casts them).
- The support AI (`TryFamiliarSupportMagic`) now tries every known
  spell in order; the manual order and Mix keep using slot 0.

Files: new `TowerGameController.FamiliarSpellLearning.cs`;
`TowerGameController.ItemCommands.cs` (IsGiveableToFamiliar, CanGiveToFamiliar,
branch in ExecuteItemCommand); `TowerGameController.FamiliarOrders.cs`
(TryFamiliarSupportMagic -> TryFamiliarSupportSpell). Not compiled.

### Isaac, Shiela and the pool

- Isaac = slot 30 (`F_act_ethrk`): the dialogue selector in TOWN.BIN 0x2ADC20
  tests the flags `Ftt_fkoya_isaku_scene00_*` (5214/5215) only for speaker 30.
- Shiela (fortune teller) = slot 79 (no F_act symbol): the only speaker of the
  seer's house scene (table 0x62A408; text 0x62C028). Both mapped in
  `RetailResidentBanks`.
- Pool (overlay 0x51E000): Barry and the Kim brothers appear together (same
  script 0x8001AEF0), plus several minor residents. The swimwear versions
  need the pool scene package (not decoded). Unity
  today does not put any of them in the pool.

## 2026-11-18 - Pool residents and Chero

- Chero (traveling cellist) = slot 37 `F_act_serohiki`; mapped in `RetailResidentBanks`.
- Pool restored: swimwear package in TOWN.BIN 0x8B8000; the extractor generates
  `pool_*` banks. New `TowerGameController.PoolResidents.cs` creates 13 residents
  (Barry + Kim brothers, 2 bathers, girl, boy, grandfather, woman, hunter, aunt,
  man, grandfather) with the original dialogue (Shift-JIS from overlay 0x51E000) and translation.
- The old `pool_visitor` (reconstructed/invented text) was removed; the pool's Ghosh
  uses the original swimwear sprite; `ApplyPoolPresentation`
  only runs when the NPC has no retail bank.
- Positions: free pool cells (native positions not decoded).
- Not compiled.

### Vivian's pool event: the two brothers

- Script 0x8001C9B4 (text TOWN.BIN 0x536312-0x536687), shared by speakers
  0x39 (aniki) and 0x3A (otouto). Implemented in `VivianPoolHecklers`
  (`TowerGameController.PoolResidents.cs`), with sprites `pool_aniki`/`pool_otouto`.
- They appear only during the date (VivianPoolDateKey 1 or 2), near Vivian. The full
  scene plays once (`vivian.poolHecklers`); after that only "Bye!".
- "He's been to level N": the game prints a number; we use the highest floor reached.
- The exact appearance condition in the original was not decoded; the existing
  date (invitation at the theater, visits 1-3) was already implemented and did not change.

## 2026-11-19 - Chero's concert and Magic Infusion

### Chero plays songs at the fountain (`TowerGameController.CheroConcert.cs`)
- After Nico's route ends (`StoryStage("nico") == StoryComplete`), Chero appears at the fountain again (`SpawnOutdoorStoryResidents`, cell `chero` 58,72, bank `serohiki`).
- When talked to: "Quer ouvir uma musica?" Yes -> scrollable list with the 35 tracks from `StreamingAssets/Media/Music` (+ "Deixa pra la"); No -> farewell line. Routed in `NicoStory` (`npc.npcId == "chero" && stage == StoryComplete`).
- The chosen track plays via `PlayAreaMusic(cue)`; `MusicFileName` picks the Classic version (`Media/Music/<cue>.ogg`) or the Reimagined one (overlay `Media/Reimagined/Music`), and switching modes restarts the track via `RestartAreaMusicForAssetMode`.
- `UpdateCheroConcertMusic` (called at the start of `UpdateOutdoorSelfiMusic`) returns to the `Town` theme when Koh moves more than 9 units away from Chero; on entering an interior the area music replaces the concert music normally.
- Chero's lines in this post-event are new (they do not exist in the original).

### Magic Infusion at the Monster Shop (`TowerGameController.MagicInfusion.cs`)
- New option "Magic Infusion / Infusao Magica" in the Master's services menu (sell / buy / infusion / just looking).
- New pages `MonsterShopPage.InfusionFamiliar` (active familiar + all the ones in the hut, non-temporary `_bagFamiliars`) and `InfusionSpell` (the familiar's spells via `FamiliarSpellList`).
- Each purchase raises one spell by +1 level for 500G (`MagicInfusionCost`), only if the spell's level is lower than the familiar's level; otherwise it shows "(max.)". It writes to native slots 8/11/14 (`WriteSpellSlot`); an implicit native spell is written to slot 0 first. Saved with `PersistTownProgress`.
- Esc/Back: spell list -> familiar list -> services.
- Unity compiled without errors (only the old Theater.cs warning).

### Weedy's fruit (`TowerGameController.HomeResidents.cs`)
- With the house at level 3 (`CurrentHomeRank >= 2`), the first conversation with Weedy at home after each tower run gives a random fruit (type Fruit ids 1-10: Pita, Pita grande, Tumna, Leva, Leolam, Laev, Roche, Limit, Oleem, Geropita) and then goes on to the Monster Book offer.
- Key `home.weedy_fruit_given` (cleared in `EnterTower`, like Wreath's Pita). With the inventory full he warns and keeps the fruit for the next conversation. New lines (not original). Entry in the quest Debug.

### Jorda's blessing and Purification Scroll (`TowerGameController.PriestBlessing.cs`)
- In any temple, if Koh carries cursed equipment, Jorda inspects it, gives a "*TOC!*" (sound `RetailSfx.Punch`) and removes the curse from everyone for free (it also identifies). Hook at the start of `TryConstructionStory` (before the temple stories).
- On the 3rd visit: "Again? Boy, you need a blessing." / "Mumble, mumble..." / *BONK* / "Done. You should feel more fortunate now." -> `temple.priest_blessing` = true (counter in `temple.decurse_visits`).
- Blessing: coins picked are worth +10% (minimum +1) in `CreditCoinPickup` via `BlessedCoinValue`; in `TowerItemTrapManager.CreateTowerEquipment` the cursed -1 cut drops 51/1024 (~5 percentage points: swords/shields 184->133, wands 128->77). The Dark Sword stays always cursed.
- Temple level 2: after the story lines, Jorda opens a menu that sells the De-curse Scroll / Pergaminho de purificacao (type 5, id 5) for 1000G (`JordaTempleShop`).

### Fix: media textures 404 (`TowerGameController.StreamedMedia.cs`)
- `StreamMediaTexture`/`StreamMediaSprite` received the path without extension ("Title/Newborn", "Title/AngelOpeningFrames", "Title/WreathResting", "Tower/Entrance/KewneDialogueSkip", "Title/RainCast/...", "Title/JordaImpactStar"), but the files in StreamingAssets/Media are .png -> HTTP 404. Now the path without extension gets ".png" before `AssetMode.ResolveMedia` (the Reimagined overlay also lists with extension).

### Fix: size of the NPCs with retail sprite (`RetailTownResidentSpriteView.cs`)
- Cause: `SpawnActor` scales Koh's sprite up by 1.8x (now the constant `RetailTownResidentSpriteView.KohVisualScale`), but the residents come from `Spawn` without that factor, so at 48 px/unit they appeared at 1/1.8 of Koh's size (the retail cels have the same pixel scale: Koh 42 px, Barry 42 px, Okami 43 px...).
- Fix: the frames are created with `TownPixelsPerUnit = 48 / 1.8` (~26.67) instead of scaling the transform; texture without resampling, square pixels. It applies to all banks (town, pool, minigames via NativeMinigameArt) and to the serialized `_pixelsPerUnit` of NPC_Vivian.prefab (48 -> 26.666666).
- Nico (ppu 30) and Selfi (scale 1.54) use other paths and were not touched.

## 2026-11-24 - Frame stability (7 adjustments)

- **HUD**: `InventoryFittedStyle` (`InventoryLayout.cs`) keeps the fitted style by (style, text, width, height); before it measured with `CalcSize` in a loop on every OnGUI event. Cache limited to 4096 entries.
- **Second tower background** (`RetailFloorMesh.cs`, mode 2, 30 Hz): lists reused; UVs/indices only on the first build, afterwards only vertices and colors.
- **`ActorSpriteDepth`**: no `yield` iterator in interiors (`AuthoredFurnitureSurfaces`/`CapturedFurnitureSurfaces` in `TownInteriorScene`); `GetComponentsInChildren` only when `hierarchyCount` changes or every ~4 frames. The `MaterialPropertyBlock` keeps being written every frame on purpose (other scripts rewrite the block of the same sprite).
- **New `TowerGameController.FramePacing.cs`**:
  - `WarmUpRendering()` (in `Start`, during the title): draws once, on a 4x4 RT, each loaded material (one per shader+keywords) + shaders created by code + the FX materials, 6 per frame. It replaces the missing `ShaderVariantCollection`.
  - `PrewarmTowerPresentation()` (in `EnterTower`): Koh banks for hit/faint/egg-cracking (`KohSpriteView.PrewarmTowerFrames`), sword-fusion atlas, fusion glow and 1 instance of each FX.
  - FX pool: `SpawnFx` uses `SpawnPooledFx`; `TickFxPool()` in `LateUpdate` returns the instances. The particle's speed is reset from the prefab.
  - `Time.maximumDeltaTime = 0.1` (before 0.333): after a hitch the animation advances by at most ~3 retail ticks; below 10 fps the game slows down instead of skipping.
- Compiled outside the Editor with Unity's Roslyn (runtime assembly without errors). Not tested in Play.

## 2026-11-24 - Tower performance (render scale + text measurement)

- **`URP/UrpRenderScale.cs`** (new): the PS1 look (`PsxLowResRender` + `AzurePostProcessFeature`) reduces the frame to 320x240, but the scene was drawn at the window's resolution. Now, every frame (`RenderPipelineManager.beginContextRendering`), the URP asset's `renderScale` is set to 2x the low height (or 2x the retro `pixelHeight`, if larger) divided by the camera height, with Point upscale. The asset's original values are restored when leaving Play (`Application.quitting`), and the event is unsubscribed so it does not touch the asset in edit mode.
- `PsxLowResRender` no longer creates the Built-in RT when an SRP is active (`OnRenderImage` does not run in the URP).
- **Text measurement with cache** (`CachedTextHeight`/`CachedTextSize` in `InventoryLayout.cs`): dialogue/log box, inventory description, speaker window, story choices, skip prompt and prologue. The measured styles are not modified after being created (if any starts being, the cache goes stale).
- Small things: `GUIContent` reused in the settings button; `MonsterTurnSpriteView`/`KewneSpriteView` cache in `PresentMonsterExhaustion` (cleared in `ClearGenerated`); `DiscoverMinimapItems` every 3 frames.
- Runtime and URP compiled with Unity's Roslyn. Not tested in Play.

## 2026-11-24 - Reimagined trap textures
- The 19 traps in `Resources/Reimagined/Tower/Traps/` (1254x1254 PNGs, Bump 1024) now import with `maxTextureSize: 256` on all platforms (only the `.meta`; the original PNG did not change). 1254 is not a multiple of 4, so before they went to the GPU uncompressed (~8 MB each with mipmaps). All uses (`CreateTrapMarker`, `RefreshTrapMarker`, the Go Up spring, the 2nd elevator's seal) scale by `sprite.bounds`, so the on-screen size does not change.
- `UI/Hud/gold_coin` was already at 128.
- 7 unreferenced lowercase copies (`blind`, `bomb`, `chaos`, `crack`, `frog`, `go_up`, `go_up2`) were moved with their `.meta` to `../Old Files/Traps - copias nao usadas (Resources Reimagined)/`.

## 2026-11-24 - Directive: optimize for modern hardware + portrait and ground icon caches
- **User directive:** the remake should use current hardware to look nicer. Optimize frame stability (hitches, waste, cache thrashing), not save memory. Do not reduce art shown at native resolution (portraits, UI); only reduce what is truly invisible (sprites in the 3D world, which comes out at 320x240) and explain why.
- Portrait cache (`StreamedMedia.cs`): 24 items / 128 MB (before 8 / 32 MB, which held about 5 portraits of 1024x1536 and made 6-frame animated portraits reload during speech).
- Reimagined ground icons (`StreamingAssets/Media/Reimagined/GroundItems`): PNGs reduced from 1254 to 256 px (Lanczos, premultiplied alpha); 1254 copies in `../Old Files/GroundItems - originais 1254px (StreamingAssets Reimagined)/`, sources also in `../_Redesigned assets/item_icons`. `LoadGroundItemIcons` now downloads the bytes and uses `LoadImage` into a texture with mipmaps, Trilinear filter (`UnityWebRequestTexture` does not generate mipmaps; before they flickered). The world size does not change (ppu = max(w, h)).

## 2026-11-24 - Anti-aliasing: 4x supersampling in the PS1 look
- `PsxLowResRender.supersampling` (default 4; 2 = previous behavior). `UrpRenderScale` renders the scene at `targetHeight x supersampling` (limited to the native resolution) and `AzurePostProcessFeature` reduces in 2:1 bilinear (box) steps until near 320x240, so each low pixel is the average of 4x4 samples. It reduces the flicker of Point textures without mipmaps (tower/town atlases) and of edges when the camera moves or the zoom is far out. The big pixels stay sharp (Point upscale).
- Anisotropic filtering does not apply: the tower atlases use Point without mipmaps.
- `Town/InteriorProps/Glass.png` limited to 256 (it was 2048x2048 uncompressed; the world size uses `48 * width / 128`). `ArcadeGirl_upscayl_4x...png` (unreferenced) moved to `../Old Files/Residents - ArcadeGirl upscayl nao usado/`.

## 2026-11-24 - Internal resolution (graphics menu) + 8x8 supersampling
- `TowerGameController.InternalResolution.cs`: selector at the top of the graphics menu, saved in `PlayerPrefs` key `ad_internal_resolution` (default 240p, independent of Classic/Reimagined). 240p = 320x240 (original); 480p = 640x480; Native = `PsxLowResRender.nativeResolution` (without the low-resolution pass).
- `PsxLowResRender.supersampling` = 8. `UrpRenderScale` now lets `renderScale` go up to 2 (the URP maximum), with the rendered height limited to 2160 lines: 240p at 1080p renders 1920 lines (real 8x8); 480p stays at ~4.5x; Native renders at up to 2x the screen (2x2) and the URP's final blit averages it. Point upscaling only when the scale is < 1.
- With scale > 1, the URP's final blit reduces the image with a linear filter, so the edges of the big pixels come out slightly soft (less than 1 screen pixel).

## 2026-11-24 - 480p default, square pixels, integer scale and smoothed portraits
- The default internal resolution is now **480p** (Classic and Reimagined). Anyone who already saved another option keeps theirs.
- `PsxLowResRender.ResolveTarget(screenW, screenH)`: the grid is computed per camera every frame. `squarePixels` (on in both pixelated modes): width = height x screen aspect. `integerScale` (only at 480p): height = screen height / the integer nearest to 480 (540 at 1080p, 480 at 1440p, 540 at 4K). 240p keeps exactly 240 lines.
- `UrpRenderScale`: in integer-scale mode the `renderScale` stays at 1 or 2, so the path grid -> intermediate -> screen is all in integer multiples (2x at 1080p = 4x supersampling; 1x at 1440p = 3x).
- Portraits (`StreamImage`/`LoadPortrait`): downloaded as bytes and decoded with `LoadImage` into a texture with mipmaps. Images >= 512 px (Reimagined paintings) use Trilinear; smaller ones (enlarged Classic pixel art) stay Point. `TextureBytes` counts the mipmaps in the cache budget.

## 2026-11-24 - Sharp HUD text (CrispLabel)
- `TowerGameController.CrispText.cs`: `CrispLabel(rect, texto, estilo)` replaces `GUI.Label`. On Repaint it undoes the `GUI.matrix` scale (virtual layout 640x480) and draws the same text in the same rectangle with `fontSize x escala` (rounded down, so it never gets wider than what was measured in the layout), so the glyphs are rasterized at the screen's real size instead of being stretched. Scaled styles are cached by (style, size); font, color, alignment, wrapping and rich text are copied from the original style on each use.
- It falls back to the regular `GUI.Label` when it is not safe: events that are not Repaint, a rotated/non-uniform matrix (minimap) or inside a scroll area/group (`GUIUtility.GUIToScreenPoint` with offset).
- Used in `DrawHudText` (dialogue, log, inventory, `DrawInventoryFittedText`, `DrawInventoryButton`) and in all direct `GUI.Label` calls (shops, debug, title, damage numbers, theater, Koh's home).
- Still stretched: menus in `GUILayout` (settings, graphics, gallery; most are inside a scroll area) and buttons with their own text (`GUI.Button(rect, "texto")`). In new HUD code, use `CrispLabel`/`DrawHudText` instead of `GUI.Label`.
- **Phase 2:** `CrispButton(rect, texto/GUIContent, estilo)` replaces all `GUI.Button`. The real button draws only the background (same look, same input, tooltip preserved) and the text goes on top with `CrispLabel`. Buttons without text, with an image, or in an unsafe place (scrolling) use the regular `GUI.Button`.
- **Known limit:** inside `GUILayout.BeginArea`/`BeginScrollView`, changing the `GUI.matrix` also transforms the clipping (the same problem that the editors' zoom trick works around), so menus in `GUILayout` (settings, graphics, gallery, title, Koh's home etc.) keep stretched text. Making them sharp requires drawing the whole menu in screen coordinates, and then the default skin's textures (buttons, checkboxes, sliders) end up at native size (thin and small).

## 2026-11-24 - HUD-style menus (HudForm): Settings, Graphics and Key Mapping
- `TowerGameController.HudForm.cs`: its own row-by-row layout, in virtual coordinates and without `GUILayout.BeginArea`/`BeginScrollView` (which clip in matrix space and prevented sharp text). Scrolling without clipping: only the whole rows inside the visible area are drawn; mouse wheel and draggable scrollbar (`BeginHudForm`/`HudFormRow`/`EndHudForm`).
- HUD-style controls (dark blue background, gold lines): `HudFormButton` (uses `DrawInventoryButton`; `confirmSound: false` for back/close), `HudFormToggle` (gold box), `HudFormSlider` (gold track with a draggable knob), `HudFormChoice` (label + buttons side by side), `HudFormLabel`, `HudFormTooltip` (per-row hint under the mouse, shown by `DrawSettingsTooltip`). They respect `GUI.enabled` (they fade and do not receive clicks).
- Settings (`Settings.cs`): rows of 31 + 4 px = 35, the step `HandleSettingsInput` already uses to scroll by keyboard; key mapping uses `MappingRowHeight` (36,4) for the same reason. Graphics (`Graphics.cs`) and the internal resolution became form rows, with the sliders indented under the toggle they belong to; each group's enablement rules were kept.
- Still in `GUILayout` (stretched text): gallery, title menus (new game/load), checkpoints, Koh's home (hut), bowling/race results, traps, interior list. Convert them to HudForm when touching them.
- **Clipping fix:** glyph widths are rounded by font size, so text fitted at the virtual size could come out larger at the real size and get clipped. `CrispFittedStyle` measures again at the real size and reduces the font until it fits (minimum 70%), only when the text fit in the virtual layout; cache by (style, text, box). The internal resolution description now has height computed from the text.

## 2026-11-25 - Dark band in interiors (wall dither under supersampling)
- `KohWallFade.cginc` makes walls between the camera and Koh transparent with a 4x4 dither (80% of pixels discarded). With 4x/8x supersampling, each final pixel became the average of a 4x4 block, so the pattern turned into a dark smooth band following Koh. Now the dither uses the final-pixel grid: `UrpRenderScale` publishes `_AzureDitherPixelSize` (rendered pixels per final pixel: 8 at 240p, 4 at 480p in 1080p, the scale in Native mode) and the include divides the screen position by that value. It applies to `TownCaptured`, `KohForegroundWall`, `RetailTowerTile`/`Translucent`.

## 2026-11-25 - Cleaner text and fewer draws in the HUD
- **Real bold/italic**: `Resources/UI/OpenDyslexic-Bold/Italic/BoldItalic.otf` (from `../Old Files/opendyslexic`). `CrispFace` (`CrispText.cs`) swaps the synthesized bold for the real font on the sharp path and in the damage numbers. Layout keeps being measured with the original style; `CrispFittedStyle` reduces the font if the real bold comes out wider.
- **Shadow**: `CrispShadowLabel` draws shadow + text in a single step (the fitted style resolved once), with an offset of `round(escala)` screen pixels on both axes. Before it was (1, 2) virtual pixels stretched (2 x 4.5 px at 1080p), which looked like duplicated, blurry text. The `dialogue` parameter of `DrawHudText` does not change anything anymore.
- **Pixel grid**: `CrispScreenRect` rounds the position in final screen space (with the matrix translation). The damage numbers also use integer position.
- **Events**: `CrispLabel`/`DrawHudText` return immediately on events that are not Repaint (OnGUI runs 2-4 times per frame) and with empty text.
- **Title menu outline**: 4 diagonal copies instead of 8 neighbors (from 36 down to 20 text draws in the menu).
- **No clipping groups** (which left text stretched): familiar names in the inventory and in the sheet; story choices, familiar strip, item target selection and the save list use `HudForm` rows (`HudFormRow(altura, gap: 0)` + `EndHudForm(rowStep)`): only whole rows inside the area appear, the wheel moves one row per click and the bar is the HUD's. The familiar strip scrolls to the selected one.
- The title "Menu" menu and the checkpoint/elevator menu now use HUD buttons (no GUILayout).
- `DrawHudBorder` (one `GUI.DrawTexture` with `borderWidth`) replaces 4-strip outlines (`DrawFlatHudPanel`, the toggle box).
- **Phase 2 (same day):** no GUILayout at all in the HUD. Converted: Koh's home (hut, a single form), the fusion list, handing over the familiar, disarming/re-arming a trap, bowling (menu/rules), race (tickets/result), gallery (tabs and controls in rectangles), interior list (F2). Helpers `BeginHudPanelMenu(chave, painel)` / `HudMenuLabel(texto, estilo, wrap)` / `HudMenuButton` / `EndHudPanelMenu` (`HudForm.cs`) replace the "frame + GUILayout.BeginArea" pattern; each menu keeps scrolling/height by key.
- `DrawScrollingParagraph(chave, área, texto, estiloDeLinha, rolagem, caracteresVisíveis)` (`TowerGameController.cs`): a scrolling paragraph without a scroll view, broken once per text into lines by `BuildTowerLogLines` (wraps at the full width and only reduces if it needs a bar). Used in long dialogue (with the per-line typing effect) and in Weedy's Book description.
- **`useGUILayout = false`** in `TowerGameController`'s `Start`: the IMGUI Layout event no longer runs (the whole HUD was processed one extra time per frame). **Do not use GUILayout in code called by OnGUI**; use `HudForm`/`HudMenu*`/rectangles.
- The debug lists (traps, items, quests) also became `HudForm` rows; long lists skip the off-screen rows with `HudFormSkip`. The only remaining `GUI.BeginScrollView` is the manual's enlarged page (image only).
- Invisible draws: `DrawHudFill` ignores a color with alpha ~0 (this `DrawTexture` overload uses the color passed, not `GUI.color`); `CrispLabel`/`CrispShadowLabel` ignore text with `GUI.color.a x GUI.contentColor.a` ~0 (fades, title options leaving).
- Weedy's Book: the index shows only "NN Nome" (without the evolution number in parentheses); header "All"/"Todos" (was "All Genus"/"Todos os generos").
- Runtime compiled with Unity's Roslyn without errors. Not tested in Play.

## 2026-11-25 - Post-processing at the low grid, HDR bloom, new AO and actor shadows
- **New order** (`URP/AzurePostProcessFeature.cs`): supersampled scene -> box reduction down to the `PsxLowResRender` grid -> effects (bloom, AO, composition, retro quantization) **on the low grid** -> upscale straight into the camera target (no extra full-resolution copy). Before, the effects ran on the image of up to 2160 lines, where 4 px bloom/AO became half a final pixel. In Native mode (without `PsxLowResRender`) the effects run on the full image.
- The color/dither quantization now runs on the low grid (before the dither was computed at high resolution and then averaged out).
- FXAA only runs without supersampling (`!lowRes && renderScale <= 1`), via `_AzureEffectFlags.x`.
- **Bloom**: HDR on in `AzureDreams_URP.asset` (`m_SupportsHDR: 1`); prefilter with a soft knee + a chain of downscales/upscales in double filter (up to 6 levels, mix 0.7). The composition has a "shoulder" that keeps everything below 0.8 and compresses the highlights to 1.0 before the quantization.
- **AO**: 10 samples with rotation by noise, comparing against the local depth plane (the camera's tilted floor does not darken) + a 2-pass blur that respects depth; R8 texture, on the low grid (half if it goes past 720 lines). Radius 5 px of a 480-line image, range 0.8 unit.
- Per-pass values go as command buffer globals (`_AzureSourceTexelSize`, `_AzurePassParams`, `_AzureEffectFlags`, `_AzureBloomTex`, `_AzureBloomLevel`, `_AzureAOTex`): a material shared between passes does not keep one value per draw. The Built-in path (`BuiltinPostProcess.shader`/`OnRenderImage`) was not updated.
- **Shadows** (`Rendering/ActorGroundShadow.cs` + `Resources/Shaders/ActorGroundShadow.shader`, wired up in `TowerGameController.GroundShadows.cs`): added automatically by `ActorSpriteDepth.Awake` (every actor/resident/familiar). Sibling objects of the actor (not children, so they do not enter `ActorSpriteDepth`'s sweep/anchor), destroyed with it. They skip seated actors and facade ones (Cherrl's window).
  - Classic: ellipse from `render_active_sprite_parts_and_shadows` (decomp): 2:1 quad, disappears 2 units above the ground (`(dz*32+4096)/4096`). Only in the tower (the retail code is from the dungeon).
  - Reimagined: soft contact shadow at the feet + the current frame of the sprite laid on the ground (length 0.55, backwards and to the right of the camera). Indexed-palette sprites (shader with "Indexed") keep only the contact shadow (the transparency is in the palette). It respects the color key of the original Koh.
  - No stencil (the first version used bit 128 and the contact disc, drawn first, cut the silhouette in a "circle of light"): overlaps multiply, which darkens a bit more near the feet. The ground comes from `TowerGroundY`/`TownTerrainHeight` so the shadow stays on the floor during jumps.
- Backups: `~/edits/orig/AzureURPPostProcess.shader.bak`, `AzurePostProcessFeature.cs.bak`, `AzureDreams_URP.asset.bak`. Runtime and URP compiled with Unity's Roslyn; shaders not compiled outside the Editor. Not tested in Play.
- **Shadow adjustment (same day):**
  - **Ground:** terrain under the actor (`TowerGroundY` in the tower; `TownTerrainHeight` in the town **and in interiors**, which swap `_townHeights`), limited to at most 0.25 above the sprite's base. With no sampler, it uses the sprite's base. Before it was "root - 0.55", which buried the residents' shadows (root on the ground via `RetailTownActorPosition(.., 0)`).
  - **NPCs:** `NPCController.Awake` also adds `ActorGroundShadow` (covers residents created outside `Spawn`). Speakers without a sprite (absent Weedy, locker room) show nothing.
  - **Light fixed in the world:** `ActorGroundShadow.LightCast` = (0,78, 0, 0,62): nothing depends on the camera, so the shadow does not rotate with it. The blobs are circles in the world (the camera's tilt already draws the original's ellipse on screen); the Reimagined contact shadow is slightly elongated and offset toward the light.
  - Actors without a SpriteRenderer (3D mesh) still have no shadow.
  - **Fix 2:** an SpriteRenderer's foot is the sprite's **pivot** (the Koh/resident banks align the pivot to the foot; the frame's box includes the transparent margin below, which sank idle Koh's shadow). Sprites with the pivot at the center (pivot.y > 30% of the height) use the box's base. The terrain always applies, except when it is more than 0.6 above the foot (bridge).
  - Actors drawn with a **MeshRenderer** (prefab quads: Wreath, Weedy, hunters) now have the round/contact shadow (no silhouette), with the foot at the quad's base. **Seated** actors (bar, restaurant) show only the contact shadow. The silhouette stays at the pivot (no offset from the box).
- **Closing out the graphics list (same day):**
  - Graphics menu: SMAA (it was only a nickname for FXAA) and MSAA (the URP pass forces without MSAA) left the menu; the fields stay false for saved presets. FXAA is only active at the Native internal resolution (label "só na resolução Nativa" in the 240p/480p modes, which already do supersampling).
  - Composition: triangular dither of ±1/255 before the 8-bit output (`_AzureEffectFlags.w`), against banding in dark gradients with HDR; turned off when the retro pass quantizes with its own Bayer dither.
  - Shader warm-up (`FramePacing.cs`): included ActorGroundShadow, TowerBrazierParticle, TowerNaturalFoliage and TownNaturalSurface.
  - Fog: see the next section (implemented in the post-processing).

## 2026-11-25 - Fog by area, per-area color mood and live fractals
- **Post-processing fog** (`PostProcessingController.Atmosphere.cs`, composition of the `AzureURPPostProcess.shader`): no game shader applies the Unity fog (no `MixFog`/`multi_compile_fog`), so `RenderSettings.fog` never appeared on screen; it is now turned off (`PsxFogSetup.DisableFog()`) and the fog is done by camera depth. The background (the backdrop does not write depth) gets its own amount (`FogSettings.background`).
  - **Classic:** the retail one (`init_dungeon_view.c`/`setup.c`): `SetFarColor(0,0,0)` + `SetFogFar(0x1000, 0x200)` read as black, linear from 8 to 64 units (0x200..0x1000 / 64). The mapping of the GTE values is an interpretation, not a measured curve.
  - **Reimagined** (more visible): dark red tower 9-24, density 0.8, a 0.3 veil on the fractal; town warm sunlight fog 12-40, 0.42; interiors dark amber 8-20, 0.5.
- **Color mood by area** (part of "Color correction"; applies in both styles, like the other effects): tower exposure 0.84, reddish shadows; town exposure 1.08, golden highlights and slightly cool shadows, saturation 1.10; interiors lamp light (amber shadows/highlights, 2% flicker, vignette +0.25). `TowerGameController.Atmosphere.cs` picks the zone (title/prologue = neutral) and does a ~0.5 s transition.
- **Tower fractals (Reimagined)**: the Julia is now computed live in `RetailTowerBackdrop.shader` (`AzureFractalLive` in `FractalBackdropFlow.hlsl`, 72 iterations, smooth count, cosine palette, orbit glow). Motion: the shape morphs (c orbits the floor value), it rotates 4°/s, the zoom "breathes" (~22 s), it drifts, and the color bands flow. `CreateFractalBackdrop` only picks color/shape per floor (same seed) and returns a 1x1 texture: the 384x384x64 per-floor CPU computation is gone.
- Runtime compiled; shaders not compiled outside the Editor. Not tested in Play.
- **Adjustment (same day, "heavy fog, ugly fractals"):**
  - Fog reduced: Classic black 16-64 with a 0.7 cap (visual adjustment; the near value/cap do not come from the retail); Reimagined tower 11-30 / 0.35 (veil 0.1 on the fractal), town 16-55 / 0.16, interiors 9-24 / 0.2.
  - Fractal redone with a Python prototype of the same math (renders compared before porting): curated list of `c` with filaments (`FractalJuliaSets`; values with a large center dropped out), 110 iterations, glow rising toward the filaments over a dark sky, the floor's palette like the old texture (dark/mid/highlight/interior, `_FractalDeep/Middle/High/Interior`), very light morph of `c` (0.006). Fixed NaN: the smooth count went negative near the boundary and `sqrt`/`pow` produced invalid pixels that the bloom spread.

## 2026-11-25 - Fractals v4 (full-screen backdrop), seamless tower tiles + relief, GC audit
- **Fractals (Reimagined):** 18 patterns (`FractalPatterns`: 14 quadratic Julias + 4 cubics, each with its own zoom; `_FractalShape.y` = power, `_FractalPattern.x` = zoom), chosen by Python renders. Livelier palette with a neighbor-hue accent (`_FractalAccent`, only near the filaments; the complementary one left the sky gray). **Geometry:** in Reimagined the backdrop is a full-screen triangle (`ApplyFractalBackdropGeometry`, vertices already in clip space in the shader when `_FractalFlow.x > 0.5`), covering the whole backdrop around and below the tower; the retail cylinder stays off. Classic keeps the cylinder with the original textures.
- **Seam between tiles (measured cause):** many faces of the retail geometry have UV with a span of 32 texels (213 in `geometry_29`, 269 in `geometry_2b`; the normal one is 31). The PS1 fill rule never drew that last row/column, which belongs to the neighboring tile in VRAM; here it showed up as a thread of another texture. `BuildRetailFloorMeshes` maps spans that are multiples of 8 as exclusive at the maximum. Also `DilateRetailFace` grows each face 2 mm to close the thin gaps where the backdrop showed through.
- **Soft edges and volume** (`Shaders/TowerTileRelief.hlsl`, used by `RetailTowerTile.shader`): TEXCOORD1 = the face's texel rectangle (relief samples clamped to it, no leaking from the atlas); TEXCOORD2 = (u, v of the face, edge mask from `RetailFaceEdgeMask`). Convex edges (top with a drop alongside per `TowerGroundY`, wall top) get a chamfer highlight; concave ones (floor leaning on a taller cell, wall base) get a contact shadow; relief from the texture's luminance (1 texel differences, light from the upper left). "Relief and soft edges on tower tiles" option in Graphics (`TowerGameController.TileRelief.cs`, PlayerPrefs `ad_tile_relief`, on by default, global `_AzureTileRelief`). Meshes without the extra channels keep the old look.
- **GC audit (measured in the Editor, in Play, title screen only):** Profiler recording 600 frames: **0 `GC.Alloc` samples in the PlayerLoop** (the marker was validated with the Editor recorded: ~12 KB/frame from the Editor alone). Town/tower were not measured, to avoid writing a save to the user's PlayerPrefs (backup at `~/edits/orig/playerprefs_backup_2026-11-25.reg`; after the test only the Unity session counters changed). Fixed: `ActorGroundShadow` read `shader.name` (allocates a string) per actor per frame; now cached.
- Shaders `AzureURPPostProcess`, `ActorGroundShadow`, `RetailTowerBackdrop` and `RetailTowerTile` checked in the Editor (`ShaderUtil.ShaderHasError` = false); scripts compile in the Editor (`unity recompile`). Tower look not checked in Play.
- **Adjustment (same day):** fractal zoomed in (pattern zoom × 0.55) and without darkening the edges, so the filaments fill the whole screen around the floor (at base zoom the set sat in the middle of a dark sky). Edges: wider convex band (0.18, squared falloff) and lighter (0.2); concave 0.28/0.3; **vertical** edges of blocks now become convex when the cell next to the block is lower than the wall top (outer corners).
- **Music:** `StreamingAssets/Media/Reimagined/Music/Tower3.ogg` was an MP3 with a `.ogg` extension (error "FMOD: Unsupported file or audio format" loading the floors 10-14 music in Reimagined). Renamed to `Tower3.mp3` via `AssetDatabase.MoveAsset` (same GUID) and `media_overlay.txt` regenerated. All other music checked by header.
- **Fractal "disappearing" on some floors (same day):** with the 0.55 zoom-in, several patterns centered on (0,0) filled the screen with the flat center or with empty sky, which looked like "no fractal". Each pattern now has a view center (`_FractalPattern.yz`), chosen by an offline search (Python) that scores filaments against empty sky and a large center; 16 patterns remained (2 thin cubics dropped out). Also: the generated mesh now always builds the backdrop (before, only with tile material: floors without material, such as a random floor whose retail elevator did not fit, or second-tower floors in that mesh, were left with no backdrop at all), and `BuildRetailBackdrop` uses `backdrop_03` if the package is missing.

## 2026-11-25 - See-through walls between Koh and the camera (rewritten)
- `Shaders/KohWallFade.cginc` (`ClipKohWall`, used by TownCaptured, RetailTowerTile/Translucent and KohForegroundWall): the old test was a band in the ground plane in front of Koh and ignored every horizontal surface (which is why the top of the walls did not lighten), with dither on the final pixel grid (stray pixels in the middle).
- New test, per fragment: (1) closer to the camera than the middle of Koh's body (view depth − 0.25); (2) on screen, inside Koh's column: width ≈ 0.42 × the projected body height to each side, from the feet up, no upper limit (the whole wall in front of him lightens, top included); (3) above the feet + 0.12 (the floor never lightens). Koh (feet from `_KohWallFadeTarget`, body of 1.6) and the fragment are projected with `UNITY_MATRIX_V/VP`, so it holds for any rotation/tilt/zoom. Uniform opacity 0.25, soft edge only on the sides and just below the feet.
- 4x4 dither now on the grid of **rendered** pixels: with supersampling each final pixel averages 4x4 (480p) or 8x8 (240p) of them, and it becomes smooth transparency. `_AzureDitherPixelSize` is still published, but it is no longer used here. Without supersampling (Native at 1x) the pattern stays visible.
- Shaders compiled in the Editor; not tested in Play.
- **Revision (same day):** the screen test (Koh's column) was replaced by a geometric test in the plane of each surface (normal from screen derivatives). Vertical faces lighten when the plane **separates** the camera from Koh (opposite sides) and the wall faces the line of sight (|horizontal normal · direction| ≥ 0.45): the whole band of the wall lightens, up to `KOH_WALL_SPAN` = 6 on each side of the line of sight. Walls behind or beside Koh, even touching him, stay opaque. Tops lighten when they are in front of Koh (up to `KOH_WALL_THICKNESS` = 2.5) and above the line of sight − 0.6. Floor (up to feet + 0.12) never. Opacity 0.25.
- **Fractal disappearing from the 2nd floor of the climb (e.g. floor 21):** `ClearGenerated` destroys the full-screen triangle, but `Destroy` only takes effect at the end of the frame and the next floor's backdrop is built in the same frame; the stale reference made the code reuse (and activate) the doomed object. Now `ClearGenerated` zeroes `_fractalScreen` and `_retailBackdropRenderer`.
- **Revision 2 (same day, "it catches the side walls"):** the infinite-plane test lightened walls to the left/right that faced forward and sat slightly in front of Koh. Now `TowerGameController.WallFade.cs` (`UpdateKohWallFade`, in `LateUpdate` in place of the old `SetGlobalVector`) casts 3 rays from the camera to Koh (feet 0.3 / body 0.8 / head 1.4) and sends the shader the planes (`_KohWallPlanes`) and points (`_KohWallPoints`) of the faces hit (up to 4; with no hit, nothing lightens). The shader lightens only what is coplanar with a hit face (the whole row of that wall, up to 6 on each side) and the top behind it (up to 1.6); a directly hit top lightens only near the point, along the view direction. Environment meshes with a "see through" shader and no collider get a child `MeshCollider` "See-through occluder" on the Ignore Raycast layer (2), which the game's raycasts (`DefaultRaycastLayers`) ignore; meshes not readable at runtime are left out. Sweep when `_generated`, area or interior change, and every 600 frames.

## 2026-11-25 - Precomputed fractal, light pools, object shadows, water and smooth camera
- **Precomputed fractal** (`Resources/Shaders/FractalBake.shader`, `BakeFractal` in `RetailFloorMesh.cs`): each frame the Julia is drawn (`Graphics.Blit`) into a `RenderTexture` of ~2× the final grid (240p→480 lines, 480p→~1080; Native = half the screen; height capped at 180..1080) and the backdrop only samples `_FractalScreenTex` by screen position. Before, it was computed per supersampled pixel (up to ~6 M pixels × 110 iterations). Released in `ReleaseFractalBackdrop`.
- **Light pools** (`Shaders/AzureLightPools.hlsl` + `TowerGameController.LightPools.cs`): the environment shaders are unlit and ignored the Unity lights. The 8 nearest active point/spot lights to Koh (braziers, theater spotlights, any new light) become light pools (quadratic falloff, color × intensity (max 4) × 0.35; spotlight: a pool at 60% of the range along the cone direction). Applied in RetailTowerTile, TownCaptured and KohForegroundWall (URP passes). The braziers' flicker comes from the light itself. Sweep when `_generated`/area/interior change and every 300 frames.
- **Object shadows:** `ActorGroundShadow` also on ground items (`BindGroundItemIcon`), eggs (`CreateEggView`), pots (`TownPotView.Awake`, including loaded ones) and display monsters (`TownDisplayMonster.Configure`).
- **Water** (`Shaders/AzureWater.hlsl`, in `TownWater` and the tower water via `_IsWater` in `RetailTowerTranslucent`): both styles get ripple (distortion of the original texture by two crossing waves) and foam at the edges (by depth difference, broken up by noise). Reimagined gets real refraction (`_CameraOpaqueTexture` with displacement growing with depth, without pulling what is in front of the water), tinted by the water texture according to depth, and animated sparkles. `PostProcessingController.WaterQuality` (1 Classic, 2 Reimagined, set in `LateUpdate`); the `AzurePostProcessFeature` requests depth/color (pass inputs + the camera's `requiresDepthOption`/`requiresColorOption`) and publishes `_AzureWaterDepth`/`_AzureWaterRefraction`. **Renderer:** `m_CopyDepthMode` 1→0 (depth copy after the opaques, so the transparent water can read it); opaque copy already at half resolution (`m_OpaqueDownsampling: 1`). Backup at `~/edits/orig/AzureDreams_Renderer.asset.bak`.
- **Camera:** rotation and zoom with a damped spring (`SmoothDampAngle`/`SmoothDamp`, 0.22 s / 0.18 s, unscaled time) in place of the exponential lerp: it accelerates and decelerates, and quick repeated pushes become one continuous movement.
- Everything compiled in the Editor (0 errors/warnings) and shaders checked (`ShaderHasError` = false). Not tested in Play.

## 2026-11-25 - Adjustments (water, fractal, walls in town), pool slide and the Vivian date at the pool
- **See-through walls:** off in the open town (`UpdateKohWallFade`: `_area == Town && !_interior`); interiors and tower keep it.
- **Water (Reimagined):** near-continuous color (tone (0.16, 0.36, 0.46) with 25% of the 32-texel texture, which repeated too much), sparkles rare and faint (pow 60, ×0.12).
- **Fractal "turning into a line of color":** the backdrop sampled the precomputed texture with `i.pos.xy / _ScreenParams.xy`, which goes above 1 with the URP render scale; now `GetNormalizedScreenSpaceUV(i.pos)`.
- **Pool slide:** every interaction with a `TownObject` puts the town state into `TownDialogue` (`TownEventController.OnObjectInteracted`) and `MoveInTown` only walks in `TownIdle`; the slide opens no dialogue box, so Koh stayed stuck in the water (and next to the slide after a refusal). `ReleasePoolSlideInput` returns to `TownIdle` at the end of the descent and, on refusals, in the next frame.
- **Leaving the pool (original, `TowerGameController.VivianPoolDate.cs`):** doors in table 0x521720 of the pool overlay → script 0x53935C..: in swimwear Wotta blocks it ("Wookieeee!? You going out to town in that?" / "Use the changing room to get changed."), otherwise "Come again!" and back to the town (`0D 00 06`). Before, it was only the message "I need to change first." and a silent exit.
- **Vivian date (decoded from the bytecode 0x533602–0x533D25; speaker 12 = Vivian, `57 xx` swaps speaker, `19 02 1a [ptr][ptr]` choice, `15 ptr` call, `17 ptr` jump):** one continuous scene from the arrival: Wotta "Have lots of fun!" → Vivian "Wait for me at the pool side." (she goes to change and comes back) → "Sorry to keep you waiting!…" → "Can you swim?" (option 1: "Let me see!" and Koh dives, sub-routine 0x533EA0; option 2: "What? What's that?") → "Wow, that's great!…" / "You just keep swimming…" → Koh dives (0x8001A640, "(Splash.)") → **right after that** "Are you finished? Shall we go now?" ("swim more" → "Okay…" → another dive → asked again) → "Let's go." … farewell → jump to the exit routine: Wotta "Come again!" and the **town** (before, the remake took him to the bar). Koh puts the swimwear on automatically before the dive and takes it off at the end. The arrival detection now waits for Vivian to exist (up to 3 s) and places her next to Koh. Visit 2 only remains as a way to resume after a reload.
- The brothers (aniki/otouto) in the original are conversation-only (speakers 57/58 → 0x536284); the remake's automatic approach was left as it was (it now barely triggers, because the scene is continuous).
- Compiled in the Editor; not tested in Play.
- **Vivian in the theater:** 4 tiles further down the screen (+Z; the theater door sits at Z 27.5, at the bottom of the screen), applied in `Interiors.cs` after the authored placement (`cell` and position). If the new point is blocked, it falls back to the usual free cell.

## 2026-11-25 - Theater: original audience, Vivian's dancers, spotlight and Fon at the door
- **Theater overlay:** script VA → file = VA − 0x80010000 + 0x4AD188. Dialogue table in TOWN.BIN 0x4A1574 with pairs `(u32 falante, u32 script)`: audience = aniki 57, otouto 58, hunter1 52, romi 33; another table at 0x4A1614 with player 1, Vivian 12 and Fon 15. The audience has 3 dialogue sets (text at 0x4BD5D8–0x4BDE6E). The flag that picks the set was not decoded; the choice follows Vivian's stage (**inference**): before she dances in the theater, comedy only (+ Romi "I'm in heaven"); with her dancing ("She was so much livelier at the night club"); full route (fans: "Vivian! I love you!", "L-O-V-E", and the hunter with Nico, speaker 11).
- `TowerGameController.TheaterStage.cs`: `SpawnTheaterAudience` places the spectators in the stands (Z 23–26), facing the stage, with the retail banks (`theater_aniki/otouto/hunter/romi` in `RetailResidentBanks`). This replaces the old `theater_audience`, which used the monster-shop hunter prefab with a single stray line. `TheaterAudienceTalk` holds the original lines with the speaker swaps.
- **Vivian's dance:** it starts at the center of the stage (26.5, 1, 14.5), no longer in the audience. The 4 backup dancers (slots 70–73, banks `odori1..4`) stand two on each side, one step behind her, and repeat the moves with a 0.18 s delay. A spotlight (spot light + screen darkening) follows Vivian. Theater only; the bar dance did not change.
- **Fon at the theater door (TOWN.BIN 0x2D6800, "We will finish the preparation soon"):** before, he stayed forever in the cell in front of the door, so you could not get in. Now he stays until the day after the thank-you (`fon.theaterDoorDay`, `FonGuardsTheaterDoor`); after that he leaves and the theater opens (Fon is inside it). Saves that already had the thank-you open it right away.
- **Dance length:** before it ended at 8 s; now it lasts as long as the music (`VivianDanceLength`). Reimagined = the whole track (`DanceAtPub.ogg`, 134.8 s). Classic = the file, which is a 16.7 s loop cycle, played twice (33.4 s); the exact length in the original was not decoded. Canceling still ends the dance.
- **Theater collision:** the old `heights.bytes` ignored the walls (you could walk through them and reach the backstage). It was regenerated from the mesh by `tools/build_theater_heights.py` (backup at `~/edits/orig/theater_heights.bytes.bak`). Mesh cell (x, z) becomes grid point (x, z), with an error of up to half a cell. Walkable are the floor up to 0.6 in height, the lobby (X10–17) and the corridor behind the stands (Z28–29). Blocked are the walls, the stage, the stands, the backstage (Z ≤ 15) and the side corridors that lead to them (X ≤ 9, X ≥ 35), which closes the back door of the stage.
- **Audience:** seated in the mesh's seat rows (row Z25 at y 1.5 and Z24 at y 1.0; seats at X21, 24–25, 28–29 and 32). They are talked to from the back corridor (range 4.3 for `theater_*`). Added at request, one woman (`narder`) and two children (`miru`, `kiku`), who **do not exist in the original**. Talking to any of them: Woman "É bom vocês ficarem quietos ou não trago mais vocês aqui!" → Child "Olha, mãe, eu sei fazer a dança da Vivian! Tchuu tchuu tchuu!" → Woman "Ai, ai...".
- Compiled in the Editor; not tested in Play. The dancers' positions are approximate (the OSETDT positions were not decoded), and the spectators use the idle pose on the seats.

## 2026-11-25 - Pool: edge, water, swimmers and curb
- **Flickering edge:** the submerged basin's walls (`BuildPoolBasin`) sat in the same plane as the original curb's walls and fought in the depth buffer. The basin now sits 2 cm inward (`Inset`). In the water, the refraction rejection became gradual instead of a hard cut, and the foam uses hash-based noise with a 0.25 depth transition.
- **Repeated dots on the diagonal:** they were the sin×sin sparkle pattern and the rolling original 32-texel texture. The sparkles are now rare (6% of the cells, they turn on and off in place, no grid), and the texture enters at 8% (before 25%) in the Reimagined color.
- **Swimmers:** the waterline sits at 60% of each sprite's visible height (top of the opaque pixels of the idle frame in `RetailTownResidentSpriteView.VisibleBodyHeight`), instead of a fixed height: before, Nico disappeared and others sat too high. Every pool resident with a retail body (grandpa, swimmers, Barry, Kims…) gets a `PoolSwimmerView`; before, only the girls/Wotta/Ghosh list got one, and the rest floated above the water.
- **Green curb (mesh: walls up to y 1.25, surface 14):** the grid points of the ring X17–18/29–30, Z17–18/30–31 now have height 1.25 (the deck is 1.0 and the water 0.75). The pool's walkable height limit went up to 1.26. The step was added in `tools/build_pool_heights.py`; backup at `~/edits/orig/pool_heights_before_rim.bytes.bak`.
- Compiled and shaders checked in the Editor; not tested in Play.
- **Girls' changing room:** the changing-room hut has two doors (mesh: panels over X20 and X22, niches at Z13). Koh uses the one at X20; Vivian and Mia (`PlayPoolOutfitChange`) now enter through the one at X22 (`PoolWomenChangingRoomX`).

## 2026-11-25 - Theater: audience door and entrance wall; pool: sun loungers and half body
- **Theater:** the lobby door to the audience (mesh, surface 52: X18–19, Z19.75–21.25) is now walkable and leads to the area in front of the stage (Z20–23). Blocked are the outer band (Z ≥ 29, and X ≥ 18 at Z ≥ 28) and the backstage. The mesh had no wall to the right of the entrance rug (X18–20, Z28–30); `AddTheaterEntranceWall` creates one, with the lobby walls' texture (surface 19's material, the "see through" shader) and a "See-through occluder" collider, so Koh shows through it like the other walls. The audience moved to rows Z24/Z25, reachable from the front (conversation range 3).
- **Pool:** the sun loungers (surface 16, seats at y 1.5 in X31–36, Z19–20) are now walkable at 1.5, and the pool's height limit went up to 1.51 (also in `build_pool_heights.py`). The swimmers' waterline sits at 35% of the visible height (at most 0.55 of depth). The visible height is measured in the current frame; since the atlases are not CPU-readable, the read goes through the GPU once. Before, the measurement fell back to a default value and only the top of Nico's head stayed out.
- Compiled; not tested in Play.
- **Theater spotlight (dance and comedy):** the darkening was done with 4 rectangles around the light hole, and the seams, at fractional coordinates after the GUI scale, showed up as a vertical tear next to the stage center. Now `DrawSpotlightMask` makes a single full-screen draw of the spotlight texture, with texture coordinates that put the circle in place; the dark edge (wrap Clamp) covers the rest.
- **Pool, slide flickering:** the original mesh has no overlapping coplanar surfaces (checked on the y 1, z 26 and z 27 planes). What fought were the submerged basin's walls (`BuildPoolBasin`) in the water cutout around the slide, which coincide with the slide's and the edge's walls (surfaces 11 and 18); the old offset only applied on the outer edges. Now each basin wall retreats 3 cm into the water, edge by edge (normal pointing into the interior of the water triangle).
- **Pool: see-through walls off** (`UpdateKohWallFade` also returns in `PoolOpenRoom`/`PoolClosedRoom`).
- **Curb around the slide:** the deck points inside the pool's frame that had stayed at 1.0 (the water cutout around the slide, X28 at Z23–25/28–29) are now at 1.25, like the rest of the edge.
- **Slide (surfaces 17/18, Z26–27):** the low chute nearest the water (X26–28, y 1.25–1.62) is walkable at 1.25. The ramp, the top and the ladder (X29–35) are solid outside the event. The interaction stays at the foot of the ladder (34.5, 26.5; radius 1.6), reachable from the side or via X36. All of this also in `build_pool_heights.py`.

## 2026-11-25 - Pool caustics and dust motes in interiors (Reimagined)
- `Resources/Shaders/PoolBasin.shader` (URP): when `_AzureWaterRefraction` = 1 (Reimagined), the bottom and the submerged walls get caustics: two animated Voronoi layers (F1) whose bright seams move across the bottom and weaken with depth. Classic does not change.
- `TowerGameController.DustMotes.cs` + `Resources/Shaders/DustMote.shader`: fine dust floating in the town interiors, Reimagined only (outside the pool, the tower and the open town). It is 60 additive particles in a 9×2.6×7 box that follows Koh, with light noise and fade in/out. Called in `LateUpdate` together with `UpdateLightPools` and included in the shader warmup. It does not exist in the original.
- Compiled and shaders checked in the Editor; not tested in Play.
- **Cloud shadows (Reimagined, open town):** `AzureLightPools.hlsl` darkens the environment with soft patches that move slowly (value noise over 3 octaves on XZ, up to −24%), controlled by the global `_AzureCloudShadow`. `UpdateLightPools` sets it to 1 only in Reimagined outside interiors, with a 0.5 s fade. It applies to the town's 1,644 `TownCaptured` materials and, through the same include, to RetailTowerTile and KohForegroundWall (where the global stays at 0). It does not exist in the original.

## 2026-11-25 - Reimagined graphics pack (light on characters, halos, smooth zoom, wind, waves, light shafts, time of day, transition, DOF)
Reimagined only; Classic does not change. None of this exists in the original. Compiled and shaders checked in the Editor; not tested in Play.
- **Light on characters:** `ActorSpriteDepth.shader` (the shader of all actors) applies the same light pools (`AzureLightPools`, ×0.9) and cloud shadows as the environment, per vertex. It turns on with the global `_AzureActorLight`, set in `UpdateLightPools`.
- **Pixel art at high zoom (`Shaders/AzureSharpSample.hlsl`, global `_AzureSharpPixels`):** hand-made "sharp bilinear" (4 samples at the texel centers, works with Point textures). Inside the texel the color is flat; only the seam (~1 screen pixel) is blended. It only acts when the texture is magnified (fwidth < 0.7 texel per pixel); otherwise it samples normally. Applied to actor sprites (premultiplied, no dark fringe; the color-key path of Classic Koh is left out), in `TownCaptured` (color; the cutout's alpha still comes from the Point sample) and in `RetailTowerTile` (samples clamped to the face's rectangle in the atlas, without leaking the neighboring tile). The low grid of the PS1 look (240p/480p) stays pixelated, because it is intentional.
- **Halos (`Rendering/GlowHalo.cs`):** a pulsing additive glow behind the object, fixed size in the world. Eggs, quest items (type 0x0D) and the 5 rares from `RollRareFloorItem` (Bow Gun, Dark Sword, Holy Sword, Trained Wand, Roche) receive a halo, via `HasGroundItemHalo`/`CreateGroundItemView`. The tower braziers get an orange halo that follows the light's flicker.
- **Wind on vegetation:** `TownNaturalSurface.shader` (foliage, `_SurfaceKind` 1) sways in the vertex shader, more the higher it is, with gusts.
- **Waves while swimming (`TowerGameController.WaterRipples.cs`):** rings that open on the pool surface every 0.3 s while Koh swims (0.9 s when stopped). Quads using `DustMote` in ring mode (`_Ring` 1, queue 3100), reused from a pool.
- **Light shafts in interiors (`BuildInteriorLightShafts`, in DustMotes.cs):** 3 tilted shafts coming down from the back wall (`DustMote` shaft mode, `_Ring` 2), spread across the middle of the room's width. **Generic position:** each building's windows were not mapped. They stay children of the interior.
- **Time of day in town (`TownTimeOfDay`, Atmosphere.cs):** each town day (return from the tower) starts on a cold clear morning, reaches the normal sunlight color in ~5 min played in town, and turns into a golden late afternoon between 10 and 18 min.
- **Transition (`ScreenDissolve.shader` + `ScreenTransition.cs`):** the black fade (`_fadeToBlack`) becomes a noise dissolve that closes from the edges to the center; in the tower the edge glows purple. Classic keeps the flat fade.
- **Depth of field on story dialogues:** with `_storySpeaker` active, the composition blurs what is outside Koh's distance (`_AzureDialogueDof`: amount and focus, with a ~0.3 s fade). It does not interfere with the menu's DOF option, which has priority, and it only runs with post-processing on.

## 2026-11-25 - Bloom of the rare items, Shin's stall, Koh's staff, casinos, thieves
- **Bloom of the rare items:** `GlowHalo.Attach(..., bright: true)` uses an HDR halo (`DustMote` with `_Boost` 2.2) and a warm core with a 4-point star (`_Core` 1, `_Boost` 3.5) that flickers every ~2 s, with values above 1 so the HDR bloom spreads it. Eggs, quest items and the 5 rares.
- **Shin's stall (octopus balls):** the vendor is speaker 0x22 = slot 34 (`F_act_sinn`, bank `sinn`). He is now a real resident (`SpawnStoryResident("dar","shin",...)`, standing behind the counter), and the dialogue follows the original (TOWN.BIN 0x2DC76A–0x2DCA96, `ShinStall`): on the first visit he gives a portion for the opening (flag `F_takoyaki_morau` 4811); then "Octopus balls are …G, do you want to buy some?". Without money, he gives them anyway ("you thief!"); refusing, "Is that right? Well, next time maybe.". The price is a variable in the script (kept at 100G). "(...can't wait any longer)" was left for the full bag (branch not decoded). The invented shop window no longer opens. **The stall's model was not found:** it is not among the extracted building models, and the two town captures (min/max) differ only on construction lots. The stall is still made of primitives.
- **Koh's staff in the tower:** the test image (body + staff with the game counter) confirmed that the positions extracted from the disc are correct. The manual offset (+7, −2 px) of the front pose, which took the staff out of the hand, was removed. The front/back order relative to the body is now the original one: in the PS1 part chain the last part is drawn first, and the staff ends up behind when it is the last one. The per-pose `behind` flag was recorded in `KohWandEquipment.json` (`extract_koh_equipment.py` also generates it); before, it was guessed from the angle.
- **Casinos:** `tools/build_casino_heights.py` regenerates the collision of the two rooms from the mesh (before, it was all open). Blocked are walls, machines, the counter and the x6/x3/x2 bet boxes; walkable goes up to 0.45 in height (slot-machine plate 0.25, step 0.38). Backups at `~/edits/orig/Interior_*casino*_heights.bytes.bak`. Since the boxes are now solid, bets are placed on the nearest box up to 1.5 (`NearestRoulettePad`). Positions at request (`PlaceCasinoResidents`): the slot-machine attendant in the niche behind the counter (18.5, 11.5), with conversation through the counter (range 3); the man who stood outside the room (casino_broke) moved near the roulette (16.5, 17); the old man next to the red box (casino_loser) came down 3 tiles. The gambler uses Bet's portrait.
- **Thieves (Picket):** the theft already followed the original (single roll next to Koh, action 0x8009). Now the escape only accepts steps that move away from Koh (`StolenItemEscapeStep`); with none, the thief is cornered, stays put and only then attacks whoever is next to him.

## 2026-11-25 - Crystal fountain, magic effects, hits, monsters and tower ambience (Reimagined)
- **Town fountain:** `TownWater` gained `_Crystal` (only the fountain water's material, `Construction.cs`: `project.Id == "fountain"`; the pool and the house lake do not change). With refraction (Reimagined), the water shows almost only the refracted bottom, it ripples 2.4× faster, the texture flow goes to 2.5×, and there are fast sparkles and splash rings across the basin (`AzureWaterStyled` in AzureWater.hlsl).
- **Spells (`TowerGameController.SpellVfx.cs`):** every magic orb has a particle trail, and every impact gets a particle burst, a 0.45 s point light (which enters the light pools and lights the ground and characters) and a short camera shake. The style comes from the genre (family) and the element: fire = rising embers, water = falling drops, wind = whirlwind, poison = green smoke, blindness/spin = purple smoke, paralysis = fast sparks, sleep = slow bubbles; on the elemental walls (family 5), by color. **Koh's Mix magic:** by element and by weapon (`SpellCue.Mix/MixSword`): with a sword, bright cuts stretched into an arc; with a wand, a spiral of sparks rising from the target. Particles using `DustMote` `_Boost` 1.9 (HDR, they enter the bloom).
- **Hits:** on every damage presented (`PresentTowerHit`), the target flashes white (`ActorSpriteDepth.Flash` → `_Flash` in the shader, decays in ~0.15 s), a few sparks come out (4, or 7 on a strong hit), and there is a light shake (stronger if the hit takes ≥ 25% of max HP). The shake sums in `TowerQuakeShake` (`ImpactShake`).
- **Monsters:** breathing stopped (a 3% vertical stretch from the feet up, phase per monster) via `_Breath` in `ActorSpriteDepth.shader`, turned on for actors with `MonsterTurnSpriteView`. The knockback when taking damage already existed (`PresentHit`).
- **Tower ambience (`TowerGameController.TowerAmbience.cs`):** low purple-tinted fog drifting over the ground and fine dust falling, in boxes that follow Koh. Heat distortion on the torches was left out.
- **Casino:** see-through walls off in both rooms. The passage from room 2 to room 1 (x 23.5, inside the wall) became reachable again: `build_casino_heights.py` opens the passage cells.
- **T-shirt vendor:** `center_pop` (speaker 62, bank `oyaji`, original lines in TOWN.BIN 0x2CEE5A) is now called "T-shirt vendor".
- **PENDING:** extract the models of the T-shirt and octopus-ball stalls (Shin). They are not in the extracted building models nor in the captured town mesh (the ground at those positions is empty): they must be separately loaded objects, and the town object loading in TOWN.BIN has to be decoded. The octopus-ball stall is still made of primitives; the T-shirt one has no stall.
- Compiled and shaders checked in the Editor; not tested in Play.
- **See-through walls:** now only in the tower (`UpdateKohWallFade`: disabled whenever `_area != Area.Tower`, that is, in the open town and in all interiors).
- **Fountain, adjustment:** the fountain's mesh has two waters: `page_44_clut_32390` = basin (flat at y 1.25) and `32448` = jet column (2×2, y 1.25–3.38, center 63.5, 71.5, in world coordinates). The jet (`_Crystal` 2) is bent into a parabola in the vertex shader (the radius grows with the square root of the fall, up to +0.85 at the base) and the texture runs 4× faster. In the basin (`_Crystal` 1), the original texture is mapped in radial coordinates and the water runs from the center to the edge, smooth and without the extra distortion. The ripple went down (1.3× and refraction 0.006); the splash rings became rarer and softer, and only in the basin. Center and heights in `_FountainCenter`.
- **Leads for the stall extraction (in progress):** the town geometry's full catalog (`extracted_assets/virtual_monsbaia/type_00`, 933 catalog cells) has 35 page+CLUT combinations that **do not appear** in the `ad_model_town_max` capture, that is, geometry the capture was not showing (variants by flag). They concentrate in catalog rows y = 0 (objects of 7–14 faces), y = 8 (objects of 5 faces, open boxes), y = 14/15 and y = 17. The stalls should be among them. Next step: render those cells (catalog.obj, in the same faces.json order) to identify the T-shirt and the octopus-ball ones, find in the scene grid the cell/flag that activates them, and export as in `extract_scene_captures.py`.
- **Fountain, adjustment 2:** the jet (`_Crystal` 2) became white and foamy (55–80% white over the refraction, with streaks running down); the basin's water became nearly transparent (the bottom shows with a minimum tone).

## 2026-11-25 - Town doors (reverse engineering in progress) and Fur's stock
- **Doors:** in the original, the town buildings' doors are animated objects (`town/map/door.c`: the leaf swings from 0 to 0x400 = 90° when opening, `open_door_to_target`, and then it switches maps), and they are not part of the captured mesh. In this capture (`AzureDreams_3D_models/ad_model_town_max.3dm`, 2 MB of RAM + 1 MB of VRAM), the door code starts at **0x800A0668** (`check_door_status_inverted`; the decomp's INDEX.md lists 0x800A2F08 at another base, with offset −0x28A0). Addresses at this base: `handle_door_check_result` 0x800A0708, `emit_door_position_effect` 0x800A07E8, `open_door_to_target` 0x800A0884. The RAM has 6 objects with this handler (0x801EB5AC, step 0x124). Fields: +0x94 = (z<<16 | x) in 1/64, +0xCC/+0xD0 = x/z in 16.16, +0xA8 = pointer to the door record in the overlay (0x8001C480…, step 0x14), +0xA4 = variant/destination, +0x114–0x120 = pointers to the interior objects (model). Only object 5, at (54, 53), is marked as an entrance door (`emit`), because objects are only created near the player. **Next step:** follow +0x114/+0x118 to the door leaf's geometry, decode the door-record table in the overlay (position and angle of each building door) and export.
- **Fur's stock:** the shop's original catalog (text in TOWN.BIN 0xC8E0–0xD3AC) has Bed, Canopy, Table, Bonsai, Plant, Carpet 1–3, Tiger Fur, Stuffed D., Wall P. 1–3, Painting, Scroll, Poster, Sculpture, Something, TV, Fridge, W Machine, Range, Light, Good Vest, Jacket, Trousers, Shoes, Aura Bike, Booster, Telephone and Trophy, plus the Expand/Remove services. It is exactly what the remake sells (plus the Music Box, which is a gift). **There is no "diamond ring" in the game:** the only ring is the ruby "Ring" ("When you want to express passion. Ruby is the gem."), a quest item (type 0x0D) from the gift list (Ring, Hand Bag, Roses, Cream, Duck, Music Box), which does not appear in the shop catalog.

## 2026-11-25 - Gifts for sale at Fur and Roost's portrait
- **Gifts:** they are type 12 items, ids 11–15, in the SLUS item table (records of 0x14 bytes starting at 0x8007226C: flags, icon, name, description, buy/sell price). Cream 100/50, Roses 400/150, Bag 1500/1000, Ring 8000/5000 (ruby), Duck 10/7. The icon field says that Cream, Bag and Ring use the gift-box icon (the same as the "Box" item); Roses and Duck have their own icons. Fur's shop has a generic buy menu (TOWN.BIN 0x40D42B), and Cream is bought there in Ghosh's scene (0x40B2FA / 0x40CCEC). The house's merchandise table (TOWN.BIN 0x573E8) has no gifts. **Implemented:** Cream, Roses, Bag and Ring in Fur's buy list (`GeneralStock` "gift_*"; they go to the inventory and do not enter "Purchased"). Only Cream has direct evidence of being sold there; the others were added because they are in the same category (**inference**). The Duck (10G) was left out, since it is probably an event item. Also registered: `inventory_text.json` (original names and descriptions), `GroundItemMap.bytes` (ground icons 25/28/32) and `item_resale.bytes` (sell values, used in the girls' reactions). Backups at `~/edits/orig/`.
- **Roost's portrait (Reimagined):** `StreamingAssets/Media/Reimagined/Portraits/Dialogue/Roost_variant0_frame0.png` (from `_Redesigned assets/Portraits/Accepted`), already in `media_overlay.txt` as Reimagined-only; mapped in `StoryAsk` for the id `roost`.
- **Restaurant hunter:** his line (TOWN.BIN 0x569427) belongs to speaker 0x34 = slot 52 (bank `hunter1`), mapped in `RetailResidentBanks` (`restaurant_hunter`). Before, it used another hunter's prefab from the bar.
- **Restaurant:** the collision (`heights.bytes`) let you walk outside the building. Blocked are now z ≥ 20 (below the door wall; the exit is at 17.5/18.5), z ≤ 8, x ≤ 8 and x ≥ 33 (outside the mesh's walls). The interior did not change. Backup at `~/edits/orig/restaurant_heights.bytes.bak`.

## 2026-11-26 - Dr. Hal's and temple 2's doors, stream, fountain jet
- **Dr. Hal's house:** the facade door at (16, 98) was the only residence with no interior linked in `Resources/Town/Retail/Doors/placements.json`. It now leads to `Interior_24_dr_hal_house` (**inference**: the only free door).
- **Temple level 2:** after the renovation, the built lot removed the old facade door, and only the hospital and Koh's house had the door put back at the new building's entrance (`RetailTown.cs`). The temple was included: the door goes to the renovated temple's entrance (74, 41) and leads to `Interior_12_temple_2`. At request, that door's leaf stays invisible and always open: only the entry trigger remains there.
- **Stream (`TowerGameController.StreamWading.cs`):** Koh sinks 0.32 (up to the knee) when walking over the stream's water, and his part below the surface is clipped (`ActorSpriteDepth.SetWaterClip` → `_WaterClip` in the shader). The surface is read from the town meshes using the TownWater shader (the fountain's crystal water is left out). Bridges and crossing stones keep Koh above. Visual only: the walkable ground did not change.
- **Fountain jet:** more transparent (22–42% white, before 55–80%).
- **Building doors:** in the captured town RAM, the per-building object table (0x8001C480, records of 0x14: u16 flags, u16, u8 type 3 = door, u8 target interior, u16, u32 script, u16 object type, u16 building|0xC000, u16 x, u16 z local in 1/64) places the **same door object** (type 0x50) at each building's entrance. The door leaf is a 32×32 POLY_FT4 sprite (descriptor at 0x800F8C44: page 0x17, CLUT 0x780B), the same texture type as `Resources/Town/Retail/Doors`. Now every built lot with an interior (library, gym, theater, casino, arcade, rink, pool, bowling…) gets a door leaf (Residence style) at the entrance (`_constructionDoors`), which opens when Koh enters (`EnterConstruction`). Houses, hospital and temple already had theirs.
- **Fountain, jumping in:** the water faces (basin 32390 and jet 32448) were taken out of the collision. Inside the basin the floor is the surface minus 0.35 (Koh with water up to the knee and legs clipped, `FountainWaterSurface`). The edge (1.5) still requires jumping to get in and out.
- **Roost:** on the other side of the stream's bridges, below Isaac (75, 93) and the pair of mills on the right (cell 80, 101; before 37, 86).
- **Dr. Hal (`TowerGameController.DrHal.cs`):** replaces the invented `HalStory` (renamed to `HalStoryLegacy`, unused) with the original scene from TOWN.BIN 0x6E5809–0x6E698E (speaker 0x17): (1) introduction; asking about the tower takes him to the bookshelf ("There should be something in that book..."), the books collapse (coroutine `HalShelfCollapse`: he walks to the shelf, a crash, a shake, books falling; the shelf's exact positions were not decoded) and he says "can't it wait 'til another time?"; (2) and (3) on following days, the library wish in both versions (Ishtaria / Dracula); (4) "If only this city had a Library..." → [I'll build it for you] turns on `F_hal_build` (4800, the library plan at Tonka's); (5) with the plan pending, "What happened about the Library?" (wait / give up, which turns the plan off); (6) with the library under construction or done, "You really are building a Library!". **Inference:** the order advances one step per new day (the script's flag checks that pick the line were not decoded). Keys: `hal.originalStep`, `hal.originalDay`.
- **Cherrl's walk (fainting):** Koh carried Cherrl to a fixed point (32, 39), in front of the casino, and the hospital interior only loaded afterward. Now he carries her to the hospital's own door (`hospital` lot entrance + 3.75 of approach). Inside (`CherrlHospitalBedScene`), Cherrl lies on the bed at X12–14/Z12–16 of the mesh (bank `cheril_bed`) and the mother (Nadia, bank `nerdia`) stands next to her, and it runs the original scene (TOWN.BIN 0x661361–0x66157E): "I'm really sorry, {name}. I'm always causing trouble for you." / "But I'm still very happy..." / "Phew... I think I'm getting tired." [Get some sleep / See you later] / "Okay. See you again." and the mother: "It is not unusual for Cherrl to faint. Do not feel guilty about it.". Then comes Hush's assessment, as before.
- **Temple 2:** the door leaf stays invisible and always open; the entry trigger remains in the same place.
- **Roost, sprite:** `tools/generate_roost_sprite.py` generates `Resources/Town/Residents/Retail/roost.png/.json`: pixel art in the residents' bank format (64 cell, feet at 15 px), idle in 4 directions (side mirrored by the view, front and back), with the accepted portrait's colors (straw hat with red band, plaid shirt, overalls with straps and buckles, beard and boots). It replaces the primitives of `PlaceRoost`. He turns to face Koh when talking. He is not a character from the original.
- **Portraits:** Hush uses `drhush_variant0_frame0.png` (Reimagined, from `_Redesigned assets/Portraits/Accepted`, mapped in `StoryAsk` to `hush`). The `drhal_variant0_frame0.png` portrait was removed (the `hal` mapping went out and the file moved to `Old Files/Portraits - drhal removido (Reimagined)/`). Dr. Hal keeps the default NPC portrait.

## 2026-11-26 - Town object sprite bank (general store items, stalls), Roost
- **Finding:** the captured town RAM (`ad_model_town_max.3dm`) holds the town object sprite bank at 0x800F4000–0x800FB300, in the same format as the resident banks: animations (u16 ticks, u16 type 2, u32 part chain) and 12-byte parts (flags, GPU 0x2C, x, y, tpage, CLUT, u, v, w, h). Rendered from the capture's VRAM, the furniture and the general store and stall items come out: light fixtures (the Light, animated), a Venus statue, a tiger pelt, a trophy, vases, a "crystal ball" TV (?), a music box (?), a T-shirt with a red print (Koh's stall?) and octopus dumplings (1 and 3 in a row). **Exported** to `extracted_assets/town_objects/obj_<endereço>.png` (176 sprites + README); the identification was made by appearance and is not yet confirmed in the scripts. Some objects use palettes that were not loaded in this capture and come out with the wrong color.
- **Restaurant pig:** still not identified in this bank. The restaurant's object table (building 0x0E) only has the door, so the pig head must be another object or be in another capture.
- **Next step for the items in Koh's house:** locate the object table of the house interiors (like the one for the buildings at 0x8001C480) to know where each purchased piece of furniture appears, and map each catalog item (TOWN.BIN 0x573E8) to the sprite.
- **General store items in Koh's house: original graphics and positions (extracted):**
  - **Item → sprite mapping:** `town_map_mod_yorozu_item` (decomp `src/town/map/town_map_mod_yorozu_item.c`, field function 180) takes `object_type` = catalog index + 1 and gets the graphics from `D_800D21B4[object_type]` (RAM from the house capture). These have a sprite: Table, Bonsai, Plant, Tiger Fur (4 parts + graphic), Stuffed D., Sculpture, Something, TV, Fridge, W Machine, Range, Light, Telephone and Trophy. No sprite (other handling in the function): Bed/Canopy (swaps the bed's actor), Carpet 1–3 (floor grid), Wall P. 1–3 (wallpaper), Painting/Scroll/Poster (wall object with orientation, table `D_800D2134`), clothes, Aura Bike and Booster.
  - **Positions:** each house scene module (TOWN.BIN, loaded at 0x80010000 from the files 0x3DF000, 0x3EF000, 0x3F3800, 0x3FA000 and 0x651800, all with the same table) walks the ownership vector (`work+0x3640`) and, for each purchased item, takes the cells in the table `[categoria 0–9][nível da casa 0–2]` → {quantity, pointer to s16 x, y, ?, orientation}. The category is the 1st field of the catalog record (0 bed, 1 plants, 2 table/appliances, 3 carpets 1–2, 4 carpet 3, 5 pictures, 6 sculpture/TV/light, 7 deer, 8 tiger, 9 Something/telephone/trophy; 10–12 are not positioned). Items in the same category occupy the cells in order; the function uses (x + 8, y + 8) as the cell.
  - **Output:** `extracted_assets/town_objects/goods_layout.json` (items with category, price, original description, animation, sprite and sprite source, plus the cell table by category and level) and `goods_NN_<nome>.png` (14 sprites with the house palettes).
  - **Conversion applied (`TowerGameController.HomeGoods.cs`):** the table position becomes (x + 9,5, y + 9,5) in each house's `geometry.json` frame and then passes through `HomeLayoutPoint`, like the house's other markers (house 1 is mirrored). The offset was tuned against the mesh of the three houses: floor furniture lands on floor and pictures/deer land on floor against a wall. Hits: house 1 17/22, house 2 44/55, house 3 58/64 (the rest land on steps or edges of the captured mesh). The 14 original sprites are in `Resources/Town/Home/Goods` (billboard, 26,67 px/unit like the residents) and the table is in `goods_layout.json`. Bed, carpets and pictures keep the remake's models, but now on the original cells (pictures rotated by the table's orientation, 90° per step: **inference**). The old points (`HomeDecorationSlots`) only apply if the JSON is missing. Compiled; not tested in Play.

## 2026-11-26 - Restaurant pig and "foods" from the object bank (investigation, no result)
- **Pig:** not in any extracted source. These were ruled out:
  - the per-building object table (0x8001C480): the restaurant (building 0x0E) only has the door;
  - the town sprite bank (0x800F4000–0x800FB300), rendered with the palettes of the 45 captures;
  - the TOWN.BIN symbols (only `F_act_tonka`, `FNO_p_came_rotset`);
  - the captured town mesh: the cell (79, 78), in front of the restaurant, is a pedestal with a 16×16 icon (page 8, CLUT 29708, UV 128,48), the same as (81, 52)/(88, 52); the pedestals (24, 78)/(24, 80) use CLUT 29578, UV 128,64.

  It must be an object created only when Koh is nearby, which no capture caught. To extract it, a RAM/VRAM capture (save state) with Koh in front of the restaurant is still missing.
- **"Breads/foods" (0x800F8FA8–0x800F9B34):** with Koh's house palette, the sequence is a pot's animation, not food: the closed pot, the face opening its mouth, something sprouting, the pot bursting and the shards falling, and finally little colored pots (f9aa4–f9b1c, 6 colors). The first four (f8fa8–f8ff0) only change the base's CLUT. The restaurant's dishes are not in this bank nor in the 0x800E0000–0x80100000 ranges of the restaurant capture (only character banks).
- **Pot face extracted:** `extracted_assets/town_objects/pot_face/`, with 49 frames (f9168–f99e4, Koh's house palette) and the sheets `pot_face_sheet.png`/`pot_face_sheet_x4.png`, aligned by the origin.
- **Decorative pots (user request; invented positions, original graphics):** in `TowerGameController.DecorPots.cs`, with the sprites in `Resources/Town/Props/Pots`.
  - **Little colored pots (f9aa4–f9b1c) on the bar tables:** came out of the generic houses (they looked like cups). 2 go on each long table (y 0,75; x 11–14 and 21–24, z 14–16). The round table tops at y 1,12 (15,5/19,5, 18,5) are rose bushes and stay free. They are decoration only.
  - **Large general store vases (f8bcc, f8c80, f8d10, f8cec):** 4 vases at x 48,2, z 77,3–80,2. They are real town pots: `TownPotView.UseSprite` gives the sprite and the same solid box as the other pots, so you can pick them up, drop them and throw them.
  - **Throwing against a wall:** `TowerGameController.TownPots.cs` calls `PlayPotShards`, which plays the original break f95ac–f99e4 (14 frames, 1/15 s, Koh's house palette) at the last free point before the wall and leaves the shards (last frame) on the ground, with no collision.
  - Compiled; not tested in Play.
- **Town pot throwing rebuilt** (`TowerGameController.TownPots.cs`; backup in `~/edits/orig/TowerGameController.TownPots.cs.bak`). The original's throwing routine is not decoded in the decomp (the object-loading code, `carry_event.c`, only has the player's movement), so the constants below are tuning, not extracted values.
  - **Flight:** it used to be a continuous time `Lerp` with a sine arc, which looked smoothed. Now it moves in 30 Hz steps, like the PS1 logic, without interpolating between steps: 0,25 of advance per step, an upward impulse of 0,06 and gravity of 0,012 per step, capped at 60 steps.
  - **Collision:** before, the vase only stopped before another object. Now, if there is a wall, building, person, or a pot/item taller than the vase's bottom in the path, it hits and breaks (sprite vases leave the shards at the last free point).
  - **Landing:** the vase falls to the ground or on top of pots and items (`TownStackTop` = top of `TownPotTop`/`TownItemTop`).
  - **Putting on the ground:** with another pot or item in the spot, the vase is stacked on top of it, instead of showing "No room to put the pot down." The message only appears if there is no space even on top. The town's loose items already stacked (`_townItemStacks`).
  - Compiled; not tested in Play.
- **Throwing, tuning:** the message "The vase hits something and breaks" was removed. The logic still runs in 30 Hz steps (same speed, collision and break), but the drawn position is now interpolated between the previous and current step each frame, so the flight no longer appears frame by frame.

## 2026-11-26 - Dodge and critical (original + Reimagined extras)
- **Source:** `resolve_attack_damage_and_effects` (decomp `src/dungeon/effect/screen/change.c`).
  - **Dodge/miss** (attacker's flag 0x04000000): popup of value −1, which becomes the text "MISS!!" (DUNGEON.BIN 0xA3BA8), a log message and no hit sound.
  - **Critical** (flag 0x01000000): sound 0x700, then `create_type_212_object(atacante & 0x2000, 4)`, which is an additive full-screen flash (`draw_fullscreen_fade`: 192/144/96/48 over 4 frames; red, or gray with the 0x2000 flag), and then the normal hit 0x601. The damage number is the same red number.
  - The original log texts are in DUNGEON.BIN with dictionary encoding (0xFB63E…) and were not decoded. The log phrases ("X dodged Y's attack!", "Critical hit!") are from the remake.
- **Implementation:** `TowerGameController.CombatOutcomes.cs`.
  - `WithItemCombatEffects` records the miss when `PrepareDirectionalAttack` returns null and records the critical.
  - `TakeTowerDamageMessages` presents the dodges (white "MISS!!" popup + log) and, before the critical hit, plays `RetailSfx.Critical` (0x700), fires the 4-frame flash (red veil in IMGUI, since there is no additive blend) and writes "Critical hit!".
  - The damage popup gained per-number color/scale (`ShowCombatPopup`).
- **Reimagined:**
  - Critical: gold number 1,45× larger, an explosion of gold sparks, a stronger shake and a white flash on the target.
  - Dodge: a translucent ghost image that slides to the side, dust and the 0x80E whoosh (the original has no dodge sound).
- Compiled; not tested in Play.
- **Sprite flash color (Reimagined):** `ActorSpriteDepth.Flash(view, cor)`, with `_FlashColor` in the `ActorSpriteDepth.shader`.
  - **Red** (`HitFlash`) when the unit is hit. It is the default: hits, criticals and Dr. Hal's books.
  - **Green** (`BenefitFlash`) when it is healed or helped (`BenefitFlash(actor)` in `CombatOutcomes.cs`, tower only):
    - HP rising (`AdjustItemHealth`, delta > 0);
    - an item that raises MP, max HP/MP, attack, defense or level (`ApplyInventoryEffect`, which compares before and after the new `ApplyInventoryEffectCore`);
    - a protective status applied (positive Speed, fire/water/wind protections, Damage Guard, Player Side);
    - a harmful status cured.
  - Compiled; shader checked in the Editor (`ShaderHasError` = false).

## 2026-11-26 - Object carry sounds, prologue videos, and collaboration between agents
- **Carry sounds (originals, decomp `src/dungeon/player/object`):**

  | Action | Original function | Sound |
  |---|---|---|
  | Lift | `try_begin_lift_object` | 0x511 |
  | Failed lift | `update_lift_object` | 0x510 |
  | Throw | `begin_throw_carried_object` | 0x512 |
  | Put down | `update_put_down_carried_object` | 0x50C (0x517 in a cell with flag 0x400, not used yet) |

  - Extracted with `tools/extract_retail_sfx.py 511 50C 517 510`.
  - `RetailSfx.Lift/LiftFail/Throw/PutDown` play in the tower (`Lift.cs`: lift, a resisting monster, drop, throw item) and in town (pots in `TownPots.cs`, items in `TownGroundItems.cs`/`ItemCommands.cs`).
  - A first version used by-ear chosen sounds (0x505/0x605/0x508) and was replaced.
- **Prologue/opening videos:** "AudioSampleProvider buffer overflow. 13312 sample frames discarded".
  - **Cause:** the VideoPlayer's `AudioSource` mode, used on the desktop. In this mode the audio goes through an AudioSampleProvider, which overflows when the decoder gets ahead of the audio (during the prep or after a dropped frame). The tracks are AAC 48 kHz, and JO001's has 6,93 s against 7,73 s of video.
  - **Fix:** `ConfigureCinematicAudio` (`Title.cs`) uses `VideoAudioOutputMode.Direct` on all platforms, as WebGL already did. The volume goes through `SetDirectAudioVolume`, which already existed in `PlayCinematic`.
  - Backup in `~/edits/orig/TowerGameController.Title.cs.bak`. Compiled; not tested in Play.
- **Claude + ChatGPT/Codex collaboration:**
  - `AGENTS.md`: short entry point, with rules and a task handoff protocol.
  - `HANDOFF.md`: open, blocked and to-test items, and where each task stopped.
  - `docs/CODE_INDEX.md`: generated by `python tools/build_code_index.py`; lists each script with the summary and the methods, each Tools script and the Resources folders.
  - When finishing a task, log it here and update `HANDOFF.md`. Re-run the index generator when creating or renaming scripts.

## Okami and the Blue Cape (closed bar) — already implemented, documented on 2026-11-26
- Code in `TowerGameController.OkamiBar.cs` (commit 4f93a64b) and `VivianStory` (`TownStories.cs`), wired in `Run.cs` (`AdvanceOkamiBarAfterTowerReturn`, called before the day advances), `AmbientTown.cs` (Barten does not appear with the bar closed) and `StoryActors.cs` (`ShouldSpawnStoryResident`: only Okami at the closed bar; Vivian only from stage 3).
- Phases (`vivian.capeBarPhase`):
  - **Silent:** on delivering the cape, her line is just "...", without the "cute".
  - **Closed:** on the next tower return, the bar is closed and only Okami appears. "Zzzzz... I'm closing the bar down" leads to the drink (soda) or the sad talk. After either one, she repeats only the last line ("I've got some work to do...").
  - **Reopened:** on the next return, the residents come back, the route goes to stage 3 (Vivian appears for the first time at the bar), and Okami's thank-you ("Thanks to the time I took off...") plays once.
  - After that it returns to the greeting "Looking cute, as always" (TOWN.BIN 0x6A7DCE).
- Checked by reading on this date; not tested in Play.

## 2026-11-26 — Context hooks, checkpoints and the official index (Codex)
- Reinforced the workspace and project AGENTS.md: read AGENTS/HANDOFF before each task and resume; search CODE_INDEX before opening scripts/querying Graphify; log where it stopped and the next step.
- Local hooks in .codex/hooks.json at both roots; tools/agent_workflow_hook.py injects notes, requires an active checkpoint's conclusion/pause at Stop and preserves the last checkpoint at Interrupt/SessionEnd. Subagents receive their own key. Auxiliary state ignored; HANDOFF updated with lock/replace without erasing other notes. It does not automatically infer progress that was not logged.
- Hook trust must be reviewed by the user in /hooks in the Codex CLI, per the official documentation; it was not bypassed nor presumed active in this session. Fixed a stray `toml` line that made the existing .codex/config.toml invalid; models and other preferences preserved.
- tools/build_code_index.py expanded: all Assets/Tools C#, recursive Python, methods with lines with no limit of 40, resource folders with no depth limit. Missing descriptions marked as inferred. C# uses lexical member detection, not semantic analysis; Python AST.
- docs/CODE_INDEX.md regenerated: 373 C#, 83 Python, 226 folders. docs/AgentWorkflow.md documents installation, commands and limits.
- Validation: 8 Python tests passed; TOML/JSON and callback execution with JSON stdin/stdout verified; coverage of the 456 paths confirmed. No game logic was changed in this task.
- Restaurant pig search still not identified: the paused checkpoint in HANDOFF holds candidates 6/31 from geometry 0 and the next step; no candidate was published as a confirmed extraction.

## 2026-11-26 — imagegen Koh HD experiment (Codex)
- Created two 8x8 walk sheets, based on koh-retail-locomotion.png; ArtExperiments/KohWalkHD holds PNGs, GIFs, prompts and reports.
- tools/check_koh_hd_sheet.py measures alpha bounds, height/base per direction and generates a GIF to check the sequence. CODE_INDEX regenerated.
- v1 preferred for the clean transparency; v2 holds residual haze. Step and silhouette variations persist; the experiment is not integrated into the game nor approved as a ready cycle. No Unity change, no Play Mode.

## 2026-11-26 - Prologue (freeze, music, sounds, Wreath) and waking at home
- **Freeze near the tower movie:** the console had hundreds of `IndexOutOfRangeException` per frame in `MonsterTurnSpriteView.LateUpdate`. The fallback for an invalid frame used `frame = 0` and still threw with the frame table empty; it now only assigns the sprite if `_frames.Length > 0`. The movie flow (Rain → JO003 → ReturnInRain, with prep/end deadlines) was checked and is correct. See also the switch to `Direct` audio in the videos (previous section).
- **Wreath, translation:** the English was already the original ("... I was prepared..." / "... I was prepared that this / might happen someday."). The translation, which sounded like acceptance, became "... I already expected it..." / "... I knew this could / happen one day."
- **"Aaaa, ......" / "Guy!" (original, same window, with the Wreath's motions 05 and 09 between the parts):** the text is revealed slowly (7 characters/s). After the first part, the Wreath turns her back to the camera, there is a pause and "Guy!" appears (`WreathCryVisibleCharacters`).
  - The disc text is "Aaaa, ......" / "Guy!" (TOWN.BIN 0x4281CB). The user remembered "Aaahh... Guy...", but the disc text was kept.
- **Music:** "Memories of Hero's Father" (town_1511 sequence) was exported as `Media/Music/MemoriesOfHerosFather.ogg` by `tools/adsnd/export_extra_cue.py` (same loop and loudness cut as `export_classic.py`). It plays from birth to the end of Guy's conversation with little Nico and Koh (user request).
- **Rain scene sounds** (`TowerGameController.PrologueAudio.cs`):
  - The house's VAB bank in the prologue, TOWN.BIN 0x3D6000. The script opcode `1E lo hi` plays 0x07hi:lo.
  - Extracted with `extract_retail_sfx.py --scene prologue 700..706` to `Sfx/Retail/Prologue70X.wav`.
  - Wreath/aunt/grandfather scene: 0x705 when the necklace breaks (ominous sound).
  - Return in the rain: looping rain (noise from 0x704; the loop is from the remake, it is not a script cue) from the first line until the familiar arrives. Before "A... Guy?" 4 beats of 0x702 play (waits of 10/60/10/30 ticks). On the familiar's arrival, door 0x701 + 0x706 and the rain stops. After "Guy!" 0x703 + 0x704 play.
  - The role of each sound was inferred by its position in the script and its sound type. Check by ear.
- **Waking at home** (`WakeUp.cs`): the visitor is already at the foot of the bed while Koh sleeps and speaks when he gets up (`_wakeUpKohUp`). The entry through the door is gone; the exit still walks to the door.
- **Weedy** (TOWN.BIN 0x41C47A): each word stays on a line of the same window, as in the original ("Get up!" / "Yup!" / "Up!" / "Pp!" / "p!" / "!"), and then comes "{name}! Yup!". She does 6 jumps with the arms-raised pose (bank `action_04`, the script's motion 0x1D). This also applies to her line in the conversation with the Wreath.
- **Nico, prologue wake:** a two-handed hit (bank `action_07`, then `action_08` to return), sound 0x606 (`RetailSfx.Punch`) and a shake on impact.
- Backups in `~/edits/orig/` (`WakeUp`, `Prologue`, `HomeResidents`). Compiled; not tested in Play.

## 2026-11-26 — Koh: visual target correction (Codex)
- The user rejected the HD reinterpretation: it demands maximum fidelity to the original, only higher quality. This preference prevails over the previous direction.
- A direct imagegen attempt over the original sheet is saved in ArtExperiments/KohWalkHD/koh-faithful-v3.png, prompt and evaluation in PROMPTS.md. Closer, but it still alters the head and the directions; not approved as a faithful replacement and not integrated.
- **Nico's wake with a hit before her route** (`TowerGameController.NicoMorningWake.cs`; script in TOWN.BIN 0x41965C–0x4198A8, in the house's wake module, VA = file + 0x7FC09640):
  - Nico: "Get up!" and "Pow!" (her motion 0x1D, Koh's 0x17); Weedy: "Yup!".
  - Choice: [Good Morning. Nico.] leads to "It's almost high noon! / Hurry up and get up!"; [Can't you be bit more gentle?] leads to "I can't help my tomboy / attitude, so there!" and then to the same high-noon line.
  - After: "Here."; Weedy "Get up!"; the script sets flag 0x93; Wreath: "Thanks again for waking him up / every morning."; Nico: "Don't mention it." / "He will never get up until I / get a good kick into him."
  - **Inference:** the code that chooses this script was not found (there is no direct pointer to it, and it is not one of the 7 entries of the 0x3E5000 table). It takes the family visit's slot in half of the mornings while `StoryStage("nico") < StoryComplete` (`_nicoPowWake` in `TryStartWakeUpVisit`).
  - The hit uses Nico's `action_07`/`action_08`, sound 0x606, a shake and a red flash on Koh. Flag 0x93 is not written (no known use).
  - Compiled; not tested in Play.

## 2026-11-26 — Koh HD v4: outfit/face/backpack (Codex)
- The user's explicit corrections: brown pants; gray only on the sole; face without distortion; a faithful green backpack.
- A smaller imagegen4x3 test in ArtExperiments/KohWalkHD/koh-details-v4.png, GIF and measurements saved. The silhouette base is stable at 0–1px, but there is horizontal drift and the face is still stylized. Not integrated nor ready for use; it needs faithful alignment/refinement.

## 2026-11-26 — Kewne transparent HD portrait (Codex)
- User reference Desktop/frames/Kewne_variant0_frame0.png; imagegen integrated with instructions for strict fidelity to the drawing/pose/colors.
- Result ArtExperiments/KewnePortraitHD/Kewne_variant0_frame0_hd-v1.png; 1254x1254 same as Nico/Aunt redesigned, RGBA with transparent alpha verified and the whole character uncut. Prompt and validation in the same folder. Kept separate for review; no runtime portrait replaced. Reconstructed details are AI interpretation, not original extraction.

## 2026-11-26 — Koh v5 sprites with an HD outfit reference (Codex)
- Used the Accepted/Koh_variant0_frame0.png image for the bracelets, red jacket with pockets, white gloves, light pants tucked into the boots and the boot details; the original sheet for hair/face/proportions; v4 as the 4x3 target.
- ArtExperiments/KohWalkHD/koh-details-v5.png and walk-preview-v5.gif, 1448x1086; report and prompt in the same folder. Measurements: base 0/0/2px per direction; silhouette center 18/11/11px, including limbs/hair. Still experimental, not replacing the runtime. Do not claim perfect fidelity or validated pivots.

## 2026-11-26 — Koh v5 expanded to a full test sheet (Codex)
- The user approved v5 and asked for a full sheet WITHOUT overwriting the original. Imagegen generated 85 poses 17x5 with idle/8walk/8run per direction.
- ArtExperiments/KohWalkHD/FullSheet-v1: raw PNG 2170x725; packed PNG 3264x960 cells 192px, walk/run previews and atlas-and-validation.json. The irregular row spacing was fixed in the packing, without scaling/redrawing content, using Y crops 0/165/302/440/577/725.
- 85 occupied cells, transparent alpha; the original SHA256 64984C76D17CEC628D9621AF6195C135D31142C2726714BF19DE347545743692 confirmed intact. No integration or gameplay change. The phases still need visual test (walk too narrow/repetitive, rear angles similar); the 64px loader does not accept 192px without a separate adjustment.

## 2026-11-26 - Gifts for the girls: check against the original
- **Checked and equal to the original** (`TownHeroineGifts.Select`, `TowerGameController.HeroineGifts.cs`):
  - Real functions: `get_group_record_table_entry` and neighbors in TOWN.BIN, with VA = decomp INDEX − 0x28A0, for example `find_sentinel` at 0x800A9878.
  - Groups [11, 7, 9, 10, 8, 12, 13] (0x800D1054) and love flags [5230, 5234, 5232, 5236, 5242, 5238, 5240] (0x800D1064), per matrix row.
  - 4×4 matrices (0x800D1038 → 0x800D0E78…).
  - Filter: type 13 only subtypes 3/4; herb 8 refused.
  - Fur (group 9) with dumplings: needs flag 0x12CB (4811), otherwise there is no response. Her other type 13 items go to column 3.
  - Row: love flag = 3; 0x11FA (Nico), 0x11FB (Fur) or !0x4FA (Mia) = 0; counter ≥ 3 or (Mia and !0x4FB) = 2; else 1.
  - Column: only the types [11, 4, 6, 7, 8, 9, 18, 13] (0x800D1074) use price bands < 100 / < 5000 / rest (0x800D1080); the rest go to column 3.
  - Counter per group capped at 3; accept = call 0x800A9D00 and increment = 0x800A9C18 in the responses.
- **Fixed:** the sell price used in the column ignored the category callback.
  - The original is `calc_item_value(item, 1)`: value1 × 1, then the category 4/15/16/17 callback 0x8004A4E4: `v + (v/10)·param`, ×5 with the 0x40 bit, minimum 1.
  - For gifts only the **balls** matter (the charges change the band); equipment always falls to column 3.
  - `GiftSellPrice` now reproduces this; before it used Barry's price for equipment and a fixed table for balls.
- **Offer** (SLUS 0x8006C894): it is a window of Koh himself (speaker 01), only with "[This is for you.]" / "[Well... Nothing.]". The girl's portrait was taken from this window (the Fur dumplings line keeps hers). The name in the window stays the girl's (a `StoryAsk` limit).
- Backup in `~/edits/orig/TowerGameController.HeroineGifts.cs.bak`. Compiled; not tested in Play.

## 2026-11-26 — Koh HD active only in redesigned (Codex)
- New sheet in Assets/AzureDreams/Resources/Reimagined/Tower/KohLocomotion.png + layout JSON: 85 poses 17x5, cell 192, PPU120 (height close to the original) and X pivots measured in the hair region to reduce drift. Importer configured through the Editor with alpha, Bilinear/Clamp, no mipmaps/ReadWrite/NPOT scale, RGBA32 and a 4096 maximum in WebGL/Standalone.
- KohSpriteView uses AssetMode to load the sheet and selects HD only in Reimagined, including a style switch during the session. Classic keeps the original serialized reference. Changed signature balanced; the per-actor sprite cache is released on destruction, the shared texture is not destroyed.
- Attacks and special actions without new frames preserved; equipment uses the retail frame pivot equivalent to the HD so it does not displace the weapon/shield with 192px coordinates. Other preexisting/concurrent edits in KohSpriteView (WadeDepth, wand behind etc.) preserved.
- Editor connected: compile with no errors; isolated validation of 544 pose/direction combinations Classic->Reimagined->Classic->Reimagined, texture/cell/PPU/mirroring, attack/lift, equipment without excessive displacement and cache reuse passed. No Play and no PlayerPrefs written. Console with no current errors; UAC0005 warning in PipelineDisconnectedResponseTests out of scope.
- Reproducible scripts in docs/validation/KohHD; details in docs/Sprites.md. CODE_INDEX regenerated. Original SHA256 64984C76D17CEC628D9621AF6195C135D31142C2726714BF19DE347545743692 intact. The generated sheet is still experimental; transitions to special actions show existing sprites.
- Graphify updated with --update --code-only and exclusions of the generated folders: 42 sources re-extracted, 28.909 nodes/85.578 edges. Full semantic extraction required an external key and was not run; 6 data JSONs had an incomplete AST and kept their earlier records. This did not affect the Unity compile/validation.

## 2026-11-26 — Koh HD: cadence and step order (Codex)
- User report: too fast/legs stuttering. Diagnostic contacts showed repetitive generated poses and an irregular support order; there is no double clock advance (an existing guard Time.frameCount).
- KohLocomotion.json now sets walkFrames/runFrames per direction with four held poses per two intervals. KohSpriteView applies curation and 8/10 intervals/s only in HD locomotion (before 10/15). Classic and the special-pose cadence preserved; travel speed/turns not changed.
- Compile with no errors; ValidateGait.cs measured 10/8/15/10, verified 160 sequence selections and 544 poses/directions +actions/equipment/cache. No Play/PlayerPrefs. Previews walk/run-curated.gif and contacts in docs/validation/KohHD. The generated sheet's anatomical quality remains a limitation; do not claim a perfect cycle nor a test in a playthrough.

## 2026-11-26 — Koh teen test v6 (Codex)
- Request: a bit slimmer, 15 years old, a larger pompadour and looser clothes. Imagegen edited v5 keeping the identity/outfit/4x3 grid.
- Saved ArtExperiments/KohWalkHD/koh-teen-v6.png, 1448x1086 RGBA 12 poses, with the GIF walk-preview-v6.gif and consistency-v6.json; prompt in PROMPTS.md. Taller pompadour, thinner frame and baggier clothes. Verified alpha and 12 cells. Visual test only, no runtime asset/code replaced; do not certify anatomy/gait by the count.

## 2026-11-26 - Roost's Blume, Reversal and trap sounds
- **Blume in the Roost field** (`TowerGameController.RoostBlume.cs`, called after `SpawnRoost` in `Town.cs`; user request, it is not an original scene):
  - After delivering the Blume, from the first new day (`town.roost.firstRewardDay`), a Blume walks very slowly (0,35/s) on the row z = 108,5, x 76,5–83,5, of the raised herb field below the Roost (heights 0,5 at z 107–111).
  - Every ~2 cells it stops, does the skill-cast pose (`MonsterTurnSpriteView.BeginAction(casting)`, the same as the native pollen magic) and releases a pollen cloud.
  - After two stops, it turns and repeats in the opposite direction.
- **Reversal:**
  - Before, the camera rolled 180° and only the Koh sprite added the 180°. The other billboards copied the camera's rotation, which cancels the turn, and stayed upright on the screen.
  - Now `CameraFacingSprite.ScreenRoll` (180 while the Reversal is active in the tower, set in `Camera.cs`) is applied by `CameraFacingSprite.Billboard()` to all billboards: `CameraFacingSprite` (monsters, ground items, residents), `KewneSpriteView`, `MonsterExhaustedView`, `RetailBrazierFlame` and Koh itself (`KohSpriteView` no longer adds its own flag).
  - The trap markers stay fixed in the world and already turned with the camera.
- **Trap sounds** (decomp `src/dungeon/effect/trap.c`):
  - Every trap first plays the generic sound 0x614 (`create_owned_tile_center_effect`) and then its own:

    | Trap | Sound | Original function |
    |---|---|---|
    | Chaos | 0x611 | — |
    | Impact | 0x612 | — |
    | Toad | 0x613 | — |
    | Slowness, blindness, poison | 0x615 | `attempt_random_status_effect` |
    | Sleep | 0x520 | the same as the sleep item |
    | Prison, seal | 0x50D | `create_four_owner_sprite_effects` / `spawn_source_sprite_effect` |
    | Rust | 0x70A | `apply_chance_based_trap_effect` |
    | Rift, elevation | 0x818 | — |
    | Teleport | 0x705 | — |

  - The link of prison, seal, rust, blindness and poison is a deduction from the function names and comments.
  - The Go Down (it does not exist in the original) plays 0x818 together with 0x614, to sound different from the Go Up, which only has 0x614.
  - Sounds extracted: `extract_retail_sfx.py 520 50D 70A`.
  - Backup in `~/edits/orig/TowerGameController.Traps.cs.bak`.
- Compiled; not tested in Play.
- **Racetrack run (check):** already implemented in `TowerGameController.Racetrack.cs`, with the piloted race (Koh = jockey nº 1) and the assisted one. The bet is on the winner: up to 10 tickets of 100 G on one of the 4 Nyuel, with ×3–×9 odds drawn on entering the lobby. The prize is tickets × 100 × odd, paid once in both modes (`FinishNyuelRace`/`RaceTicketWon`). The original bookmaker bets on **combination**, so the winner bet is the user's choice. `docs/Town-Minigames.md` was updated.

## 2026-11-26 — Koh test v7: voluminous hair/tight pants/short vest (Codex)
- Edited v6 with imagegen per the user's correction: rounded hair volume without spikes, tighter pants and a vest ending at the waist, keeping the teen body and accessories.
- ArtExperiments/KohWalkHD/koh-teen-v7.png, 1448x1086 RGBA 12 poses; GIF/validation and prompt in the same folder. The residual background from the first generation was removed in a second imagegen call; alpha 0 and 12 cells verified. No runtime asset replacement.

## 2026-11-26 — Koh test v8: reconstruction of the original hair (Codex)
- The v7 vest preserved; only a slight volume of the hem tucked over the boot. Imagegen created a truly bald base in koh-bald-base-v8.png and then added hair from scratch using five enlarged original idle views without redrawing and portrait_koh.png as references.
- ArtExperiments/KohWalkHD/koh-teen-v8.png 1448x1086 RGBA 12 poses, GIF/validation/prompt in the same folder. Alpha 0 and 12 cells checked, compact hair with an asymmetric fringe/small tuft. Do not claim an exact replica of the original; the user is still evaluating. No runtime asset altered.
- **Race would not start (fixed):**
  - **Cause:** every interior gets the touch-exit marker ("Interior return marker"), and on the track the touch led back to the lobby (`TryExitInterior`). Koh arrives on the track over this point (`HomeEntry`), so during the count he was sent back to the lobby and the race never started. The blue disc was also the visible "teleport" on the track.
  - **Fix** (`Interiors.cs`): the track no longer creates the marker and `TryExitInterior` exits early with `InRaceCourse`. The return to the lobby is only through the results screen (`ReturnFromRace`).
  - Backup in `~/edits/orig/TowerGameController.Interiors.cs.bak`. Compiled; not tested in Play.

## 2026-11-26 — Koh v9/v10: hair asymmetry and dark outline (Codex)
- v9 discreetly raised the hair's right anatomical side (left in the front view), following the original references and keeping the v8 outfit/poses. The user also asked for dark outer pixels; imagegen applied an edge cleanup in v10, preserving the inner whites.
- ArtExperiments/KohWalkHD/koh-teen-v10-dark-outline.png, 1448x1086 RGBA 12 poses, walk-preview-v10.gif and consistency-v10.json. Mean brightness of the alpha>=128 edge 36,33->31,24; light neutral pixels 1->0. Do not claim an absolute absence of translucent residue nor perfect fidelity to the original. Inspection on a dark background completed. Intermediate versions preserved, runtime intact.

## 2026-11-26 — Koh v11: arm joints and colors (Codex)
- Edited v10 via imagegen to clean loose white pixels between sleeve/bracelet/glove, keep the dark outline and the legitimate whites; a lighter green backpack and whiter shirt/sleeves.
- ArtExperiments/KohWalkHD/koh-teen-v11.png 1448x1086 RGBA 12 poses; GIF/validation/prompt in the same folder. Alpha and 12 cells checked and a preview on a dark background inspected; the remaining hair and clothes visually preserved. Do not claim an absolute absence of residual pixels. No runtime change.

## 2026-11-26 — Koh v12: bracelets/boots/gait (Codex)
- Imagegen edited v11 with larger bracelets in the detailed reference's drawing (brown leather, light plates and rivets), larger boots and a request for supports on separate tracks, keeping the approved hair and colors.
- ArtExperiments/KohWalkHD/koh-teen-v12.png 1448x1086 RGBA 12 poses; GIF/JSON/prompt in the same folder. Alpha and 12 cells verified, a preview on a dark background inspected. Do not claim a perfect anatomy/cycle; the user is evaluating. No runtime change.

## 2026-11-26 - Pen (arcade) with the original lines; Dr. Hal hidden in the wall
- **Pen** (speaker 0x0E, Tonka's apprentice at the carpentry shop; TOWN.BIN 0x5EB002–0x5EBCA0): the `PenConstructionStory` had invented lines ("A town needs to grow before it can play...") and now uses the disc's.
  - Progress by `ConstructionUpgradeScore`: 0 = "Hi {name}, fancy seeing you here." / "The Boss will still not recognize me..."; 1 = "Did you bring some work again?"; 2 = "The other day, I was finally given work that I'm in charge of..."; 3+ = "You've been bringing us a lot of work lately..." and the dream "I have a dream... amusement center".
  - In the next conversation: "Before you know it, you're developing that warrior look..." and "I talked to you about my dream... It's going to cost {price}G...", with [Do you want me to pay for it?] / [You're right.] and then [I'll hand you that money.] / [I don't have enough money.].
  - With the money: "You're such a nice guy!... Where did you want to build it?", the plan is released (flag 0x12C9, `F_playland_build`), he says "Watch closely, Pen the Carpenter's at work!" and opens the carpentry screen to choose the lot and pay. Without the money: "I thought so. It was too good to be true."
  - **Inference:** the native selector that chooses which entry to play was not decoded, so the order by construction progress is a deduction. In the original Pen himself chooses the lot; here the choice uses Tonka's screen. Backup in `~/edits/orig/TowerGameController.Construction.cs.bak`.
- **Dr. Hal did not appear:** the catalog cell (16, 11) sits inside the right wall/bookshelf of the captured room (free floor at x 10–14, z 10–16). He was spawned hidden in the mesh. He moved to (12, 11), in front of the back bookshelf (`TownResidentPlacementCatalog`).
  - The Dr. Hal flow (`DrHal.cs`) is complete: the introduction, the bookshelf collapsing, the wish for a library (Ishtaria and then Dracula), the library request, the wait/giving up and the library under construction.
  - The house door is still the facade one (16, 98), chosen by inference.
- Compiled; not tested in Play.

## 2026-11-26 — Koh v12 approved: full sheet with eight directions (Codex)
- The user approved v12 and asked for the complete version with diagonals. Imagegen generated separate idle/walk 9x8 and run 8x8 pages, guided only by v12. Final atlas ArtExperiments/KohWalkHD/FullSheet-v12/Koh-v12-full-8directions.png 3264x1536, 17x8 cells 192px, 136 poses; four explicit diagonals.
- Sources, full prompts, README, atlas-and-validation.json and walk/run GIFs in the same folder. tools/pack_koh_directional_atlas.py detects the real spacing and packs without redrawing/scaling, aligning head X and the baseline per direction/action; 136 cells and alpha checked, with no source warning on the outer border. The initial uniform crop was fixed before delivery.
- CODE_INDEX regenerated. No automatic integration or change to the original sheet/runtime; the current loader uses 5 rows and needs a separate adaptation for 8. No Play. The anatomy/fluency of the generation still depend on visual review, not guaranteed by the count.

## 2026-11-26 — Koh: partial in-game playback fixed (Codex)
- The user confirmed the problem INSIDE THE GAME. An old 5-row atlas and tables of 4 repeated poses were found; the new 8-direction atlas was kept separate. The new GIFs already walked through 8 full frames, they were not the reported place.
- Activated the full v12 136 poses in Resources/Reimagined/Tower/KohLocomotion.png 3264x1536 and JSON rows 8, rowByOctant [4,5,6,7,0,1,2,3], PPU160, pivots 96/16, rate 8/10. Removed the four-pose repetition tables. KohSpriteView crops dynamic rows and uses the octant in the move/level-up calls, keeping the retail index for equipment and its separate mirroring. The global AtlasRows stays 5 for actions/Classic. Backups in docs/validation/KohHD/Before8Directions.
- Compile with no errors. Validate8Directions.cs passed 544 combinations with an EXACT column 1–8/9–16 and a row per octant, 136 sprites, style switch, attack/lift/cache, the eight equipment directions and the level-up. No Play/PlayerPrefs. Console with no new errors; UAC0005 warning out of scope. Original hash intact. README now in docs/Sprites.md, index regenerated. Do not claim a perfect art anatomy or a validation in a playthrough.
- Graphify code-only updated: 34 sources re-extracted, 28.925 nodes/85.590 edges. Six data JSONs with an incomplete AST kept their earlier records; eval scripts without types produced no symbols. The graph covers the supported code, not all of the project's resources.
- **Koh's Reimagined spritesheet (check, nothing changed; the Classic was not touched):**
  - `Resources/Reimagined/Tower/KohLocomotion.png/.json`, added today outside this session: 3264×1536, cells of 192, 17 columns × 8 rows (directions). Columns: idle (0), walk (1–8) and run (9–16); 136 pivots; `rowByOctant` [4,5,6,7,0,1,2,3]; walkRate 8, runRate 10.
  - In the Editor the texture loads whole (import with a 4096 limit, RGBA32) and passes all of `KohSpriteView.LoadReimaginedLocomotion`'s validations.
  - All the idle/walk/run branches (and the level-up pose) go through `LocomotionFrame`, which uses the 8 rows and the 17 columns.
  - These are still classic, because the new sheet does not have these frames: attack, lift/carry, push, take a hit, sleep, swim/swimsuit, eat, bath and bicycle.
  - In the tower, between one step and the next (`IsMoving` false), column 0 (idle) shows.

## 2026-11-26 - Save sound, Dr. Hal's house, Pen, librarian, Mia's exit, Blume diagnostic
- **Save:** `RetailSfx.Restore` (0x702, the success sound for records and prizes) plays:
  - when the game finishes saving (`WriteCheckpoint`: a new queue or "Replace");
  - on the elevator menu's "Save" button and its keyboard confirmation.

  The decomp shows no save sound in the memory card routines.
- **Dr. Hal's house** (`TowerGameController.DrHalClutter.cs`, called in `AdoptInterior`; user request, it is not original scenery):
  - 4 extra bookshelves, made of primitives with rows of books, on the side walls (x 10,25 and 14,75; z 12,0 and 13,4), with collision (`_townBuildings`).
  - 4 stacks of books on the ground, away from Hal (12, 11), the door (12,5, 15,5) and the corridor between the two.
  - Everything disappears with the library built (`StoryBuilding("library")`). From there Hal says: "A man is as important as the change he brings to the world." / "Thank you very much, {name}. Now, I need to go to the little shop to buy some furniture." (user's text). With the construction pending, he still says "You really are building a Library!".
- **Pen:** (20, 13) was inside the carpentry's right wall. Now he stays at (13, 13), in front of the counter (x 12–17, z 11–12).
- **Librarian:** `library_keeper` (19, 10, behind the desk) accepts conversation up to 3,6 (`Town.cs`), across the desk.
- **Mia** (`TowerGameController.MiaWalkOut.cs`): in the three goodbyes of the early dates ("Well, I must be going.", "Well, I've got to go." and "Well, I've got to get going."), she walks to the room's exit (`HomeEntry`) when the dialogue closes and disappears on arrival.
- **Roost Blume:** the spawn now logs to the console `[RoostBlume]` with the reason when it does not appear (waiting for the day, no prefab, a `SpawnActor` failure) and the position when it appears.
  - The row used (z 108,5) is dirt between the flower beds (textures: beds at z 107/109/111, dirt at 106/108/110, path at x 85–86).
  - The day advances before leaving the house (`Run.cs`), so the first tower return is already enough.
- Compiled; not tested in Play.

## 2026-11-26 — Kewne: 13 HD portraits per HANDOFF (Codex)
- Generated with integrated imagegen the 13 files Kewne_variant0_frame0.png..Kewne_variant12_frame0.png, 1024x1536 RGBA, following the original poses + the Fon style in Kewne_reference's PROMPT.md. The common base was fixed to remove an invented ring at the eye; variants 2/9/10 had their gestures refined. Variant 12 green sword/purple hilt intact. These are art reconstructions, not new native extractions nor pixel-by-pixel replicas.
- tools/prepare_kewne_portraits.py validates 13 files/alpha/edges, applies the same 0,978593 scale and center/base framing, generates a contact sheet/report and installs with backups without changing existing metadata. Art/cleanup via imagegen; Pillow used only for technical prep, validation and the contact sheet. No separate wings/tail layer: static portraits, an option anticipated in the HANDOFF.
- Finals in `_Redesigned assets/Portraits/Accepted/` and Assets/StreamingAssets/Media/Reimagined/Portraits/Dialogue. Sources, prepared, backups, full prompts, generation manifest, contact JPG and ZIP in ArtExperiments/KewnePortraitSetHD. Reimagined manifest rebuilt in the Editor.
- docs/validation/KewnePortraits/Validate.cs decoded 13 PNG 1024x1536, checked each variant's corner alpha and AssetMode; Classic does not access HD. The prepared/Accepted/runtime hashes match. Classic 0 SHA256 CB934417C4A435EBC1FFA85D70FEE11BD0CED1A6E63C54AA864E5D9CFCC4183C intact. Compile with no errors, no Play/PlayerPrefs. CODE_INDEX regenerated.
- Checked selection by line: FindDialoguePortrait always uses 0 for Kewne; there are no per-line cues in the code nor a factual mapping found in the decomp. The IMG_BKEW_N/F0..FB IDs only establish the 0–12 numbering. Without inventing emotions/mapping: variant 0 is the one currently used, the other 13 assets are available by name; the exact link remains as a separate pending item in the HANDOFF. The art-generation pending item was moved to Done recently.

## 2026-11-26 - Roost with volume and rounded silhouette

- Refined the native generator `tools/generate_roost_sprite.py`: elliptical surfaces with banded lighting, hat with curved crown and brim/under shadow, rounded face and beard, arms and legs with volume, suspenders and buckles guided by the accepted portrait. Roost is a custom character, not an extraction from the original.
- Regenerated the existing atlas `Resources/Town/Residents/Retail/roost.png`; three views (mirrored side, front, back), cells64, pivot, scale and sequence preserved. Art change shared by the current bank, with no new3D mesh and no quest change.
- Backups and before/after comparison in `docs/validation/Roost/`. PNG validation: transparency, three cells without cuts and feet on line50. Unity configured the view on a temporary inactive object, atlas256x64 and PPU26.6667. Recompile without errors and Console without new errors; no Play/saving. In-game visuals are left to the user.
- **Reimagined portraits swapped for the Accepted folder** (user request, 2026-11-26):
  - The 216 portraits from `StreamingAssets/Media/Reimagined/Portraits/Dialogue` (with `.meta`) went to `../Old Files/Portraits - Reimagined antes da troca (2026-11-26)/Dialogue/`.
  - The 175 from `_Redesigned assets/Portraits/Accepted` were copied in their place. The `.meta` were generated by Unity and `media_overlay.txt` was redone (175 Dialogue lines).
  - **43 left out that Accepted does not have**, almost all animation frames: `frame3` of Cherrl, Fur, Nico, Patty, Selfi, Vivian, Weedy and Miya; Cherrl v3 and v8 f4/f5; Ghosh v1 f2/f3; Nico v6 (base/closed/half); Vivian v1 f0–f3; `SelfiRetail`/`VivianRetail`; `GhoshSwimsuitHD`; `Koh.png`. These frames now fall back to the classic portrait (`AssetMode` fallback). If they are needed, they are in Old Files.
  - **2 new ones came in:** `Jorda_variant0_frame4.png` and `Fur_variant2_frame02.png`. The last one has an off-standard name (the game looks for `Fur_variant2_frame2.png`), so it is not used as it stands.

## 2026-11-26 - Wings in the13 Kewne HD portraits

-13edits with imagegen over the approved poses generated3wing positions per pose.39newframes1–3 in Accepted and StreamingAssets/Media/Reimagined/Portraits/Dialogue;13frame0 and Classic preserved by hash. Includes the sword of variant12, expressions and hands kept. Generated sheets have cells smaller than1024x1536; technical packing normalizes to that canvas with resampling, without claiming native generation at that resolution.
- `tools/prepare_kewne_wing_animation.py`: crops cells by main rectangle to exclude tips of the neighboring cell, common envelope/scale and aligned golden center/base; PNGalpha/GIF/ZIP/hash/reports in ArtExperiments/KewneWingAnimation. Y deviation of the golden center <3px between frames.
- New partial `TowerGameController.KewnePortraits.cs`, branch in FindDialoguePortrait and StoryDialoguePortrait. Cycle1,2,3,2 at140ms, unscaled, cache of3cels with the last one ready during streaming. Timings are HD authoring, not extracted data. Does not change the per-line selection (default0); native mapping remains pending.
- Editor validation without Play/PlayerPrefs:39decodes1024x1536alpha,156selections,13Classic guards; `docs/validation/KewneWings/result.json`. Compile0errors, preexisting UAC0005 warning in the PipelineDisconnectedResponseTests test. New Console verified. Graphify updated code-only (6large JSONs with incomplete AST preserved); index regenerated. Not tested in game.
- **Adjustments after the portrait swap:**
  - `Fur_variant2_frame02.png` became `Fur_variant2_frame2.png` (with the `.meta`, same GUID).
  - Returned from Old Files: `Cherrl_variant3_frame0` and `Vivian_variant1_frame0–3`.
  - `Ghoshvariant1_frame0.png` from Accepted is the Ghosh in a loincloth and came in as `Ghosh_variant2_frame0.png`, the `GhoshSwimsuitRetail` portrait.
  - **Kewne:** the 39 HD portraits from Accepted (13 expressions × 3) came in renumbered: frame1→0, frame2→1, frame3→2. `TowerGameController.KewnePortraits.cs` now animates the wings over 3 frames (0, 1, 2, 1, every 0,14 s), and frame0 also serves as the still image.
  - `media_overlay.txt` redone (207 Dialogue portraits).

## 2026-11-26 - Pulunpa HD: reduced test spritesheet

-9poses3×3 generated with imagegen fromROMframes0–8 (3phases×3angles), preserving green/light horns/small feet/tail. Raw1280×1280 packed to1536×1536/cells512 by tools/prepare_pulunpa_hd_test.py, without algorithmic redraw. Art/references/prompt/PNG/GIF/comparison/report in ArtExperiments/PulunpaHD.
-9cells validated without cuts, common scale, base464; cornersalpha<=1/255, subvisual resampling residue in1frame. SHA256ROM intact. Separate visual proposal, not installed in the game, no C#/Play/PlayerPrefs. Not tested in game. Index regenerated.

## 2026-11-26 - Pulunpa HD: full sheet of the project's actions

- Approved test style expanded with imagegen:9approved poses reused+51new=60base poses ROM0–59, seven actions per the community generator's ACTION_GROUPS (idle/walk/attack/magic/sleep/hit/defeated).5source directions+3mirrors like MonsterTurnSpriteView, total168cells384 at8064×3072. It is not equivalent to all250frames/parts/palettes of the raw bank; it covers the7character states the game uses in the approved green palette.
- New tools/pack_pulunpa_hd_full.py preserves ROManchor44,56 and native movements; atlas/JSON/60PNG512/7sheets/GIF/ZIP/prompts/reports in ArtExperiments/PulunpaHD/FullSheet-v1. Batch2 had its background fixed by imagegen; previous source preserved.
- Validation:168cells without cuts,60poses,176entries/ticks againstROM, SHAoriginal intact; Unity decoded atlas8064×3072alpha, compilation/Console without new errors. No Play/PlayerPrefs. The art is a separate experiment: runtime/originals not replaced, no test in game. Index updated.

## 2026-11-26 - Kewne expressions per line (original) and the important message as dialogue
- **Expression code in the script:** `1C 02 NN` sets the portrait of speaker 02 (Kewne) to variant NN before the line, and the choice holds until the end of the script (`01`).
- **Scan of the two discs** (list in `scratchpad/kewne_lines.json`):
  - Variant 0: tutorial (DUNGEON.BIN 0x7D3BEA–0x7D45B6), meeting at the gate (TOWN.BIN 0x2D9870–0x2DA2B1) and monster hut (TOWN.BIN 0x6EFB03–0x6EFCD5).
  - **Final Beldo scene** (DUNGEON.BIN 0x135E4C5–0x135ECF2), the only one with several expressions: 12 ("This man is my master…" up to "…Soul Shooter!"), 4 ("Please avenge Guy"), 6 ("Woooo! … Lethal Soul Shooter!"), 5 ("You will regret your stupidity"), 7 ("Hmmm... I didn't die"), 8 ("looks like I am your master now!"), 9 ("I'm so sorry… I tricked you" up to "Can you forgive me?"), 10 ("{name}!") and 11 ("Of course. I'm sorry… Good-bye.").
  - Variants 1–3 do not appear in any script on these discs.
- **In the remake:**
  - The gate, the tutorial and the hut stay on variant 0, as in the original.
  - Kewne's three lines in the remake's Beldo scene (remake text, not from the disc) were **without a portrait**. They now use the original expression of the closest moment: "Ainda estou do seu lado" = 9, "Esta é a Seraphim…" = 12, "Acabou…" = 11 (`DrawBeldoDialogue`).
- **Kewne's important message** (`AddKewneFloorHint`, quest item floors): instead of going into the log, it clears the log (`_messageStack`) and opens Kewne's dialogue window (tutorial topic 9, `KewneImportantTopic`) with the variant 6 animated portrait: "Ei, sinto cheiro de algo importante aqui! Fique atento!".
- Backups in `~/edits/orig/` (`Tutorial`, `Floor`, `Beldo`). Compiled; not tested in Play.

## 2026-11-26 - Pulunpa HD integrated only into the redesigned

- New partial `MonsterTurnSpriteView.Reimagined.cs`: species21, seven actions/eight directions, selection by tick weights inside the existing action's progress. The old cadence for idle/sleep/defeat is preserved. `AssetMode.Changed` switches the presentation of the existing actors; other species and the frog do not load Pulunpa HD. Start preserves the assigned palette.
- Compact atlas `Resources/Reimagined/Monsters/HD/Pulunpa.png/.json`, 3840×2304,60unique poses384px, same definition as the approved sheet. `tools/install_pulunpa_hd.py` generates the atlas/manifest and per-pose crops with a common anchor. PPU324 adjusted to the64PPU renderer and fontey63; crops avoid transparent bounds under the feet. The Editor configured mipmaps/Trilinear/Clamp/sRGB/RGBA32/non-readableCPU, maximum4096. Originals/prefab not replaced.
- `ActorSpriteDepth.shader` and include `AzureHdBodyHue.hlsl`: HD opt-in for filtering and the green hue→pink/blue/amber familiar families. Defaults0 preserve the other actors. The hue is an artistic approximation, not an exact indexed remap; status/light/damage/depth preserved.
- Editor validation without Play/PlayerPrefs:896weighted selections,56actions/directions,8directions throughLateUpdate,4mode changes,4palettes,Start/species/frog/status;6GPUrenders confirmed colors/flash and alignmentClassic64–189px vsHD65–189px. Scripts/reports in docs/validation/PulunpaHD. Recompile/Console withoutnew errors, SHAoriginal intact; there was a preexisting UAC0005 warning during intermediate compilations. Graphify updated code-only (6large JSONs with incompleteAST preserved), index regenerated. Not tested in game.
- Persistent details in docs/Sprites.md.

## 2026-11-26 - Aura Bike HD as a trike motorcycle

- Generated with imagegen a standalone proposal in ArtExperiments/AuraBikeHD/AuraBike-trike-HD-v1.png: one front wheel, two rear ones (the far one partially hidden), blue/brass/leather, cyan core inspired by the original. The user allowed departure from the original model. Reference cropped from the existing atlas; prompt, preview and alpha/hash validation in the same directory.
- Transparent PNG without cuts, original source intact per SHA. Not integrated in the runtime and no new scripts/gameplay changes; there was no Play/PlayerPrefs. It is not a complete directional sheet.

## 2026-11-26 - Aura Bike HD trike spritesheet approved

- Imagegen generated five base views (N,NW,W,SW,S) with four wheel/tire phases, always referencing the approved art. Three opposite directions are technical mirrors: NE/E/SE. Total32frames,20generated+12mirrored, preserving three wheels, blue/brass/leather/cyan core and the absence of a rider.
- `tools/pack_aurabike_hd.py`: crops2×2sheets, keeps the side view's proportion (wide source), applies a common uniform scale and aligns center/tires on line464. Sheet2048×4096 in cells512,32separate PNGs, idle/moving10FPS and crops/pivots inJSON, movement/spin GIF andZIP in `ArtExperiments/AuraBikeHD/SpriteSheet-v1/`. Raw files/prompts/traceability preserved; angular phases in theJSON are what was requested from the generator, not a3D measurement.
- Silhouette varies<2% between phases;32cells/12mirrors/baseline/alpha/SHAof the approved artwork/ZIPCRC validated. PNG2048×4096alpha verified withPillow; compilation/Console withoutnew errors. The decode evaluation inUnity aborted at the NoPlay guard, because the owner was inPlay; no in-game test was done and no state/PlayerPrefs was changed. There was no installation in the runtime and no change to AuraBikeSpriteView; the sheet/rider still requires integration when requested. Index updated.

## 2026-11-26 - HD monster color variants (one sheet, 4 or more colors)
- **Specification and manual:** `docs/Monsters-Familiars.md`, cited in `AGENTS.md` (rules for artist and generator, complementary prompt, steps per species).
- **Tool `tools/build_monster_hd_variants.py`:**
  - `ramps` finds the palette ramps that change between enemy, fire, water and wind (`monster_palettes.json`) and discards the ones the classic sprite does not use (`monster_XX.png` has the index in the R channel).
  - `all` generates the mask (R = ramp A, G = ramp B, by hue/saturation, one pixel per region), the 4 LUTs 256×4 (luminance → variant color, at the point where the enemy ramp has that luminance) and the preview.
  - `custom` creates a LUT from any color ramp.
- **Shader `AzureDreams/MonsterVariantRecolor`** (`Resources/Shaders`): swaps the color of the mask's pixels for the variant's ramp, preserving the shading. LUT row 0 is the top of the PNG, so v = 1 − (r + 0,5)/4.
- **Test on PulunpaHD** (`ArtExperiments/PulunpaHD/variants/`): ramp A = indices 6–13 and 15 (the whole body and the tail; horns and claws stay the same), and ramp B is not used.
  - The GPU rendering, through the Editor, matches the Python preview (average difference of 2–3 in 255).
  - The version of the full sheet of 8 directions and a custom color example ("shadow") were also generated.
- **Missing:** wiring the HD sheets to `MonsterTurnSpriteView` in the Reimagined (open item in the HANDOFF).

## 2026-11-26 - AuraBike trikeHD installed in the Reimagined

- Overlay `Resources/Reimagined/Town/AuraBike/Bike.png/.json` uses32approved frames,8directions/4phases, per-frame crops and pivots,280PPU. PNG2048×4096imported by theEditor withalpha/sRGB/mipmaps/Trilinear/Clamp/RGBA32/non-readableCPU, limit4096.
- `AuraBikeSpriteView` accepts theHD layout keeping theClassic defaults128px, maps6-octant direction toatlas rows, does not mirrorHD directions already ready; idle clip first phase, moving10FPS. Reload onAssetMode.Changed, sprite cleanup and idempotent Initialize; camera cached outside theLoop. Property_HdSprite usesHD filtering that already exists. Booster uses the sameHD art keeping speed/gameplay, Classic continues with the originalBike/Booster. Existing riderKoh/offsets preserved.
- ValidationEditor withoutPlay:80checks of direction/phase/idle/movement/Classic/Booster/modechanges,32sprites,noduplicate renderer. Result docs/validation/AuraBikeHD/runtime-result.json, script ValidateRuntime.cs includes importconfig. OriginalSHA intact,metasgenerated byEditor. Compile0errors (preexisting warningUAC0005during recompilation),Console checked. Not tested in game; approved art/experiment sheet preserved. Index/graph updated.

## 2026-11-26 - End of the Wreath scene, exact Pulunpa HD colors, Dr. Hal's bookshelves
- **Prologue:** the rain scene ends on Wreath's scream ("Aaaa, ......" / "Guy!") and on her turning around with her back (user request). The following 6 lines between the aunt and Wreath, which exist in the original, were removed from the array in `TowerGameController.Prologue.cs`.
- **Pulunpa HD in the Reimagined:** the HD sheet was already wired (`MonsterTurnSpriteView.Reimagined.cs`, Codex), but the variants used an approximate hue rotation. They now use the exact recoloring by ramp of the original palette.
  - Files: `Resources/Reimagined/Monsters/HD/Pulunpa_VariantMask.png` (generated by `build_monster_hd_variants.py all` from the game's own atlas; sRGB off, mipmaps like the atlas, RGBA32) and `Pulunpa_Lut_enemy|fire|water|wind.png`.
  - Code: `ActorSpriteDepth.shader` (URP pass) gained `AzHdVariantRecolor` with `_HdVariantRecolor`/`_HdVariantMask`/`_HdVariantLut`; `SetHdPaletteProperties` picks the LUT by `_paletteVariant`. Without the files it falls back to the hue rotation. The Clássico does not change.
  - Shader without error in the Editor; preview checked (horns and claws the same, body with no green left over). Not tested in Play.
- **Dr. Hal:** the 4 primitive bookshelves on the side walls went out. In their place, 4 columns of the house's own book shelves: flat panels with a book texture on the left wall (x 9,5; columns z 10–13, 2–3 tall, surfaces `page_149_clut_28672`, `page_22_clut_29442/29441`) copied from the interior mesh, rotated to the door and placed on the back wall (z 9,03, x 10,5–14,5, above the windows), with the room's materials (`AddHalBackWallBookcases`). The book piles on the floor remain, and everything disappears once the library is built. Backup at `~/edits/orig/TowerGameController.DrHalClutter.cs.bak`. Checked by rendering the mesh; not tested in Play.

## 2026-11-26 - Broken familiar prefabs (Roost's Blume did not appear)
- **Cause:** the log `[RoostBlume] no Blume prefab.` led to `Resources/Town/Retail/EggFamiliarPrefabs.asset`. 23 of the 57 entries pointed at the right prefab (valid GUID) but with a fileID that no longer exists (the prefabs were recreated). Among them: Hikewne, Dragon, Kid, Ifrit, Grineut, Griffon, Saber, Snowman, Ashra, Arachne, Battnel, Nyuel, Death, Clown, Univern, Unicorn, Metal, Block, U-Boat, Dreamin, Blume, Volcano and Manoeva. This affected everything that uses `RegisteredMonsterPrefab`/`HatchedFamiliarPrefab`: hatched familiars, the hut, display monsters and Roost's Blume.
- **Fix:** each entry was repointed by the Editor to the root of the same prefab (`SerializedObject`, without swapping the GUID). Validator: 0 broken; the empty ones (indices 0 and 47–55) were already empty. Backup at `~/edits/orig/EggFamiliarPrefabs.asset.bak`.
- `MonsterPrefab` used `RegisteredMonsterPrefab(...) ?? _creaturePrefab`; C#'s `??` does not recognize a broken Unity reference, so it never fell back to the generic prefab. It now tests with Unity's null.
- Compiled; not tested in Play.

## 2026-11-26 - AuraBikeHD tires contacting the ground

- Evidence: AuraBikeHD had a bottom pivot but received generic character blob/silhouette; tires at the different heights of the drawn perspective were left without local contact. Without moving root/gameplay, new Rendering/AuraBikeGroundContact projects2–3soft shadows per frame onto the terrain from the visible tires, using the camera's ray (orthographic/perspective). Points measured in the art and registered in theHD JSON of the32frames; the samephase uses the same points, matching mirrors.
- AuraBikeSpriteView initializes the component/camera/shadow explicitly and providesthe frame's contacts; ActorGroundShadow.ContactOverride suppresses the generic shadow whileHDactive. Shadows are siblingobjects (outside theActorSpriteDepth sweep), resources created outside theLoop, cleanup inDestroy. Camera/floor tracked withoutGetComponent/Camera.main intheLoop. Fade by elevation prevents a shadow stuck on during a jump; Classic/invisible fountain/deactivation restorethe previous route. Reload ignores a destroyed renderer.
- ValidatedEditor withoutPlay:1368projections in8directions×4phases×3pitches×3yaw×2cameratypes, maximum error0,0119934pixel, planeheight0,012, fade in1unit andClassic. Result docs/validation/AuraBikeHD/GroundContact/result.json; scriptValidate.cs. The first test needed explicit shadow initialization inEditMode; cleanup oftheEditor event adjusted. Compilation0errors/Console checked. There was no visual test in game; points are an artisticapproximation, not a3D mesh.
- docs/HD-Art.md explains the mechanism and limits. Index andGraphifycode-only updated (6large JSONs with incompleteAST preserved). ArtPNG/originals/colliders/speed intact.

## 2026-11-26 - Mia's glasses and Vivian's walk (theater, stage 6)
- **Mia's glasses:** when Ghosh drops them, they fall 2 tiles to the right (+x) and 2 up on screen (−z), as requested. The offset lives in `SpawnMiaGlasses`, so it also applies when the scene is restored on reload.
- **TOWN.BIN text:** it is in full-width Shift-JIS (0x82 0x60 = "Ａ"), which is why an ASCII search finds nothing. Support decoder in `scratchpad/sjis_dump.py` (NFKC normalization; marks `57 xx` speaker, `1C 0C NN` expression, `19 02 1A` choice, `FE 00` name).
- **Vivian's walk redone** (`TowerGameController.VivianWalk.cs`), checked against the original: the theater script ends at "Sure, I've got nothing else to do. Let's go." and the walk is another scene, in the street (TOWN.BIN 0x6B88D0–0x6B8C61). The remake did everything inside the theater and parts were missing.
  - **Now:** fade, Koh leaves through the theater door with Vivian at his side and the two walk 2 houses.
  - **Koh's choice restored** (only his window): [Vamos ao restaurante.] / [Quero te apresentar à minha mãe!]. It did not exist in the remake, and both options lead to the same line.
  - "Prefiro dar uma volta lá fora...", 2,5 more houses of walking, a pause, "Nossa... tinha esquecido como o céu é azul", Ghosh arrives walking and the rest of the dialogue follows as before.
  - **Expression 3** in all of Vivian's lines in this scene: the original uses `1C 0C 03`, and the remake used 2 and 0.
  - **Outcomes:** at "Dance de novo no teatro!", after "Eu... preciso... voltar...", she walks back to the theater door and disappears, and the route advances to stage 8 (her return at the bar), same as the other outcome but without going to the bar right away. The walk does not repeat (user request). "Vamos ao bar!" stays the same (stage 8 and bar).
  - The exact route was not decoded; the distances and pauses are from the remake.
  - During the walks the control stays locked (`_vivianWalkAnimating`, in the `Update` blocklist).
  - Backup at `~/edits/orig/TowerGameController.TownStories.cs.vivianwalk.bak`.
- Compiled; not tested in Play.

## 2026-11-26 - Temple2: walls, pillars, ramps and railings

- New partialTowerGameController.TempleCollision: recovers triangular supports/gradients and wall segments withinterpolated Y range from the captured geometry Interior_12_temple_2. AddsMeshCollider on interior adoption and real queries for kinematic movement; Unity physics alone is not enough forthis controller. Restrictionbyinterior, bothmodes.
- Movement/RetailTown use reachable support (up to0,4above thefeet), collide againstwalls/pillars without generictemple furniture; ramps/railings keepcontinuous height. Small internal ramp mirrors are treated as a transition, not a wall. Exiting an elevated bordakeeps height forthe fall.
- Going down the gradient slides2,5→7units/s; climbing is normal, sampled support/substeps0,08, blocks/NPCs respected, reset on reachingfloor/leaving/jumping/carryingan object. ClearGenerated resets state. Reuses the casino slide's seated presentation; theoriginal script is not claimed.
- docs/validation/TempleTwo:86ramps/80rails/29wall-pillars including12pillars at2heights/112climbing steps/30slide steps on bothramps up tothe floor, uphill guard andMeshCollider; noPlay/PlayerPrefs. Compiled with0errors,Console current withouterrors. There was a temporary concurrent CS0111PlayVivianWalkScene error out of scope, resolved in the parallel edit; Vivianfiles not modified. Documentation Town-Locations.md,index/graph updated (6preexisting incompleteAST JSONs preserved). Not tested in the game.

## 2026-11-26 — Aura Bike: original town sound bank
- AuraBike used the correct selector0x60A with a WAV extracted from the DUNGEON. Switched to Town60A, extracted from the town's bank2: TOWN25B800/25C800, descriptors SLUS8006E61C+24, confirmed by the loading in sound_selection_g00648 and by calls in the original movement.
- tools/extract_retail_sfx.py accepts --scene town; the original dungeon resource is preserved. Current cadence/gain kept. Evidence and playback in docs/validation/AuraBikeAudio/source.md. Compilation without errors; no Play/listening test in the game. CODE_INDEX regenerated. Resource change without refactoring C# classes/dependencies.
- **Mia after the glasses** (user request): in the two answers at the end of the conversation where she receives the glasses (TOWN.BIN 0x43E4C3–0x43EC16), she walks to the door and disappears (`MiaLeaveUntilTower`). Before, only the "Eu não estava ouvindo" branch did that.
  - She stays away until Koh returns from the tower: the key `story.mia.goneDay` stores the day, and while `StoryDay` is the same, `ShouldSpawnStoryResident` and `SpawnStoryResident` do not create her (library, town and pool).
  - Compiled; not tested in Play.

## 2026-11-26 — Noise HD reduced
- Imagegen generated9poses/3views referencingROM23_Noise frames0–8. ArtExperiments/NoiseHD contains raw, atlas1536×1536alpha/cells512, individuals, GIF, preview, source/validationJSON and local technical packing. Dark outline, purple/gold palette, instrument and eyes preserved as anHD interpretation.
- Inspection on a gray background and automatic bounds/alignment passed. No integration/runtime/Play; no original class or asset altered. Sheet delivered for visual review before expansion.

## 2026-11-26 - Jorda's scroll, temple 2 wall, Koh stopped during dialogue, motorcycle breaks pots, Nyuels, Blume error
- **Jorda (temple 2):** starts selling the Restore Scroll / "Pergaminho de ressurreição" (type 5, id 4: revives a fainted familiar) in place of the De-curse Scroll, as requested. The price stays 1000G: I did not find the item's original price in the extracted data. In `TowerGameController.PriestBlessing.cs` (`TempleScrollId`, `BuyTempleScroll`); the free curse-removal blessing did not change. Backup at `~/edits/orig/TowerGameController.PriestBlessing.cs.bak`.
- **Temple 2, door wall:** the captured mesh (`Interior_12_temple_2`) does not have the front wall; at z 30 only the ends exist (x 8–9 and 37–38), and you could walk out past the exit rug (22,75, 29,5). `AddTempleFrontWall` (`TempleCollision.cs`) places an invisible wall from x 9 to 37, 3 tall, in the temple collision (`_templeWalls`, used by `TempleBlocks`). Backup at `~/edits/orig/TowerGameController.TempleCollision.cs.bak`.
- **Koh stops walking when a dialogue opens** (`TowerGameController.DialogueHalt.cs`, called at the start of `LateUpdate`): with a resident, story, Kewne, object or visitor dialogue open, the walk animation is stopped (the `ActorLocomotionView` stayed stuck in "walking") and the movement momentum is zeroed.
- **Aura Bike breaks pots** (`TowerGameController.AuraBikePots.cs`): before each step of the motorcycle, the pots up to 0,6 from the path (except the carried one) break with the same dust and shards as the throw, and the motorcycle keeps going instead of hitting them.
- **Town Nyuels:** `SpawnSilverTownNyuels` no longer creates the two street Nyuels once the race track (`circuit`) is built.
- **Roost's Blume error** (NullReferenceException in `RetailTownHeight`): with the prefabs fixed the Blume appears, but its coroutine kept running between areas, with the height map unloaded. Now the coroutine ends outside the open town, and `RetailTownHeight` returns −128 if the map is empty.
- Compiled; not tested in Play.

## 2026-11-26 — Noise HD full approved
- Expanded the approved style to55base poses:9reused+46new imagegen, the project's seven actions in eight directions,120cells384 in theatlas5760×3072RGBA. Five native views and3mirrored; JSON preserves the selectors/ticks ofNoise23. ArtExperiments/NoiseHD/FullSheet-v1 contains atlas/JSON/individuals512/action sheets/GIFs/ZIP/source-map/validation/pack.py/prompts.
- Inspection revealed incomplete/empty native impact cells; explicitly documented artistic reconstruction for40,41,43,44,46,47,49,50,52,53. Impact batches redone and side/rear directions corrected by a new generation. Special crop preserves the lateral extension of the fallen pose.
-55poses/120cells/7actions/8directions/alpha/margins/original hash/ZIPCRC validated. Compilation0errors; no Play and no installation in the runtime. There is noC# change and no newTools scripts; local packing accompanies the experiment. Future elemental variants should follow docs/Monsters-Familiars.md.

## 2026-11-26 — Noise HD installed Reimagined only
- AtlasNoise55poses384 +1padding3072×2688/288PPU in Resources/Reimagined/Monsters/HD withJSON7actions/8directions and crops/pivots. tools/install_noise_hd.py preserves sources and fixes the scale/base59 ofROM0. Classic keeps its own bank; frog-form guards kept.
- MonsterTurnSpriteView.Reimagined generalized byHdSpeciesName21/23, layout limits variable, per-species LUT resources and cleanup when changing species. Pulunpa tested loading60frames and Noise56 when switching; without reusing wrongframes.
- Noise uses2distinct contiguous ramps at the original indices:purple6–11,gold2–5. build_monster_hd_variants.py separates those ramps to generate theR/G mask and4LUTs; runtime files installed and imported. A single sheet for allpalettes. docs/MonsterHDColorVariants andHANDOFF updated.
- Editor withoutPlay:896selections/56action-directions/8LateUpdate/4modechanges/4palettes/guards/species/support passed.6GPUrenders showClassiccolored/HD/enemy-fire-water-wind/flash. The firstClassic preview was reading theatlasindexed asRGB in the test; setup corrected toUseCommunityAtlas, repeated and passed. Import/mask/LUTconfig validated; compile0errors, preexisting warningUAC0005andEditorStyles history out of scope. docs/validation/NoiseHD and docs/Sprites.md. Not tested ingame; the reconstructedHD impact is inherited inference alreadydocumented.
- **Roost's Blume floating and with no collision:** the height map (`MonsbaiyaHeights.bytes`) gives 0,5 for the whole herb field (z 107–112), but the captured town mesh (`ad_model_town_min/Monsbaiya.obj`, world = (x+1)·64, y·64, (1−z)·64) is flat at 0 on the row z 108,5, and the Blume sat half a tile above the ground. The height now comes from that mesh (`RoostBlumeGroundY = 0`). It also started blocking Koh: a circle of 0,35 enters `TownPlayerPositionOpen` (`RoostBlumeBlocks`), and the Blume waits standing still if Koh is in the way. The prefab's own colliders stay off, because they would push the actor. Compiled; not tested in Play.

## 2026-11-26 — Blume HD reduced study
- ArtExperiments/BlumeHD:9poses/3views generated with imagegen fromROM27_Blume frames0,1,2/4,5,6/8,9,10. Atlas1536×1536alpha/cells512, individuals/GIF/preview/raw/prompt/sourcehash/validation/pack.py. Green body/coral-yellow flower separated chromatically for future palettes.
- Transparency/bounds/base464 and gray inspection passed; the front keeps7petals, even though the prompt text cited6 by mistake (note corrected in thePROMPT). No integration/runtime and no original changes. Proposal delivered for review before expansion.

## 2026-11-26 — Blume HD full approved
-80base poses(9reused+71newimagegen),7actions/8directions/160cells384,7680×3072RGBA; referencesROM27_Blume/JSON. ArtExperiments/BlumeHD/FullSheet-v1:atlas/JSONtimings/individuals512/actions/GIFs/ZIP/prompts/source-map/validation/pack.py.
- Artistic correction9impact cells for front/diagonal/side directions; flower parts/closure in60–79 are anHD interpretation of native partialframes, limitation stated explicitly in the README. Sourcehash preserved,80poses/160cells/alpha/margins/ZIPCRC passed, visual matrix checked. Without replacing assets/runtime; next step only when the user asks for integration.
- Unity decoded the atlas7680×3072 withoutPlay; recompile0errors. The Console contains a MissingReferenceException from a destroyedGameObject(nativeObjectGetName,noprojectstack,seq7392) during parallel work; this task only readPNG/created validationTexture2D and did not create/destroyGameObjects. Do not declare theConsoleclean.

## 2026-11-26 — Blume HD installed in the Reimagined
- OverlayBlume.png/.json in Resources/Reimagined/Monsters/HD:80poses384,3840×3072,240PPU,7actions/8directions; tools/install_blume_hd.py usesorigin42,66/base71ROM0 for pivots. HdSpeciesName includes27; dynamic count validation alreadyexists. Classic/frog andoriginalsources preserved; BlumeRoost uses the sameSpawnActor species27.
- MaskR/G and4LUTs generated, imported and installed:green body2–8/coral flower10–15, ramps separated explicitly inthe generator. docs/BlumeReimaginedSprites andMonsterHDColorVariants/HANDOFF/index updated. TheC# change is onlylookup27, no newedges/refactoring; the existing graph remainsapplicable.
- Editor withoutPlay:896weighted selections/56action-directions/8LateUpdate/4modechanges/4palettes/guards/Pulunpa regression approved. Import3840×3072RGBA32/sRGB/mips/Trilinear/Clamp,nonreadableCPU,linearmask/LUTwithoutmips;6GPUrendersconfirmClassicHD/4palettes/flash. The firstCLI import exceeded30s, completion/importconfig confirmed by a120s repeat; tests passed. Compilation0errors. docs/validation/BlumeHD contains scripts/results. No test ingame/save. Inherited artistic limitations of impact from the approved sheet remaindocumented.

## 2026-11-26 - Arcade: pinball door, original attendant; Mia's glasses fix
- **Passage to the pinballs:** the blue rugs of the two rooms are at x 15–16, z 16–17 (the left door of the mole room; on screen left is +X, because the interiors camera has yaw 180) and at x 9–10, z 20–21 (the return, in the pinball room). The `TryArcadePassage` triggers were one tile outside each rug ((15,5, 17,5) and (8,5, 20,5)), so only the attendant's dialogue took you from one room to the other. They now sit at the centers of the rugs ((15,5, 16,5) and (9,5, 20,5)).
- **Original attendant:** in the script of the two rooms (TOWN.BIN 0x4B2059 and 0x4B4011) the attendant is speaker 0x2B = slot 43 = `F_act_setumeiin` ("explanation person"). `arcade_attendant` starts using that retail bank (`RetailResidentBanks`). Before it was the `dar` prefab with no bank, positioned without the foot height, and for that reason it sank into the floor.
- The attendant of the mole room got a fixed cell, (13, 17) in `TownResidentPlacementCatalog`, outside the board (the holes go down to y −1) and away from both rugs. The original position (OSETDT) was not decoded.
- **Other speakers of the pinball room** (for reference, unchanged): Bet 0x31, visitor 0x1F (`nouhuko`) with Bet's secret, girl 0x3B (`miru`), boy 0x3C (`kiku`), and the comment "Those two seem to really enjoy..." is by speaker 0x3D (`narder`). In the remake, the visitor says both lines.
- **Mia's glasses (fix):** "right on screen" is −X in the interiors; the offset went from (+2, −2) to (−2, −2).
- Compiled; not tested in Play.

## 2026-11-26 — Kewne spriteHD reduced study
-9frames3views imagegen based onROM02_Kewne0,1,2/8,9,10/16,17,18 + the approvedHDportrait. Atlas1536RGBA/cells512,frames/GIF/preview/raw/prompt/sourcehash/validation/pack inArtExperiments/KewneSpriteHD. Blue/gold/olive green wings preserved; noaura.
- Alpha/bounds/base464 alignment and gray inspection passed. No integration/runtime/alterationof originals; proposal to assess fidelity and wing cycle beforeexpansion.

## 2026-11-26 - Selfi and the U-Boat (chase), pinball room
- **U-Boat rescue redone** (`TowerGameController.SelfiUBoatChase.cs`), checked against the original script (DUNGEON.BIN 0x7D2600–0x7D2A40): Koh "?" → "!!" → "!!!!!!" → "Woahhhhh...!" while a U-Boat chases him, then "Oh!" → "Selfi!?" → "S...Selfi." when Selfi arrives to help, and "Puffy lips... Are you OK?" and the choice. The remake showed Selfi waiting and the U-Boat appearing stopped next to her.
  - **Now:** Selfi stays hidden. On stepping onto the meeting point (floor 2), the U-Boat appears 2 houses from Koh ("?"), advances one house per "!!" and "!!!!!!", and at "Woahhhhh...!" Koh flees 2 houses with the U-Boat behind. Before "Oh!", Selfi runs in, casts a spell (sound 0x5xx `Spell`, magic effect, red flash), and the U-Boat disappears.
  - The actions sit between the lines, through `PlayUBoatChaseBeat`, called in `AdvanceVisitorDialogue`. The control stays locked during each action (`_uBoatChaseBusy`).
  - The original's movement commands between those lines were not decoded: the distances, timings and the spell are from the remake.
- **Pinballs:**
  - The interval between paint balls is 1,6× the original table's (`ArcadeBallSpacing`), within each round and between rounds, as requested. Backup at `~/edits/orig/TowerGameController.Arcade.cs.bak`.
  - The attendant of the pinball room was in the scene's cell (13, 11), behind the low wall at x 16 and stuck to the counter, outside the room where you play. He went to (17, 11) in the catalog, 4 houses to the screen's left (+X), inside the room.
- Compiled; not tested in Play.

## 2026-11-26 — KewneHD full sheet approved
-100base poses,7actions/8directions/272cells384/13056×3072RGBA inArtExperiments/KewneSpriteHD/FullSheet-v1.9approved posesreused; imagegen generated the rest anddedicated corrections for diagonals/attacks/alpha. PNGs512/actions/JSONtimings/GIFs/ZIP/prompts/source-map/validation/pack.py preserved. ROMsource02Kewnehash intact.
- Kewne has its own groups: explicit map idle/walk0–4,attack5/9/13/17/21,magic66–70,hit61–65,sleep/defeat71–75. HD action labels are a mapping, not a claim of literal semantics for allcallbacks. Slopes andother specials require specific mapping whenintegrated.207–236partial extraction recomposed artistically, idle scale; README explicit.
- Alpha/margins100poses/272cells andZIPCRC passed, visualmatrix checked. Runtime/portraits/originals intact; eventual integration requires compacting100poses and adapting the specific KewneSpriteView. There was noPlay or saves.
- Unitydecode validation interrupted by theNoPlay guard: the owner was inPlay. No state was changed; PNG/Pillow/ZIP validated, recompileup_to_date0errors. Do not claim aUnity decode of this sheet. In-game visual review not done.
- **Roost's Blume, MissingReferenceException:** the Blume was destroyed on the area switch during the coroutine's waits (0,6 s and 0,8 s). Now the coroutine checks the Blume and the area after each wait.

## 2026-11-26 - Mia at the pool: walking back to Koh and walking together
- Original script (TOWN.BIN 0x536A0A–0x536E39, Ghosh at 0x536E9D): there are command blocks between "Um, I'm going to go and get changed." and "How do you like my swimsuit?", and others between "I'm so excited." and Ghosh's "Hey! {name}!". The movement opcodes were not decoded; the movement follows the user's description.
- **After changing clothes,** Mia comes back across the deck to Koh's side (`ChangePoolOutfit(..., returnTo: MiaBesideKoh())`, 1 house to +X). Before, she returned to the starting point.
- **After "I'm so excited.",** the two walk together (`PlayMiaPoolWalkTogether`): first to the north deck (z 15) and then along it to the screen's left (+X) until x ≥ 22,5, with Mia 1 house ahead. Only then does Ghosh enter (`MiaPoolGhoshEntrance`, as before). The control stays locked through `_poolSceneAnimating`.
- The rest of the event did not change. Backups at `~/edits/orig/TowerGameController.PoolEvents.cs.bak` and `TowerGameController.TownStoryServices.cs.miapool.bak`. Compiled; not tested in Play.


## 2026-11-26 — Kewne HD integrated only in Reimagined (Codex)

Approved100pose gameplay sheet installed compact3840x3840 in Resources/Reimagined/Monsters/HD/Kewne.png/json. Dedicated KewneSpriteView partial maps weighted8direction sequences for flight/attack/cast/hit/sleep, preserves town/carried/height lunge/status and frog renderer hiding; Classic and source atlases/prefab/portraits untouched. Body/feet registered against existing54PPU atlas, HD243PPU. Source species2 has identical64entry enemy/fire/water/wind CLUTs (installer assertion), so no artificial palette LUT. Height attacks reuse standard approved art with existing lunge; defeated sequence remains data because view has no defeat callback. Editor compile0errors/0warnings;100sprites,896weighted samples,48action-directions,8LateUpdates,4mode switches,4palettes,3height attacks and carry/status/town/hidden/species guards passed, noPlay/PlayerPrefs writes. Full docs docs/Sprites.md, validation docs/validation/KewneHD/. In-game visual review remains with owner. Unrelated prior RoostBlume coroutine destroyed-object exception logged before validation; current Console ground truth0errors.


## 2026-11-26 — Troll HD armed/unarmed proposal (Codex)

Imagegen12pose reduced preview in ArtExperiments/TrollHD/Troll-HD-test-v1.png,4equipment rows(unarmed,curved sword,spiked hammer,bow) x3views(front,quarter,profile). References assembled from original extracted Troll action atlases; raw ROM22_Troll also inspected. Transparent alpha/12cell bounds validated. Body consistency is approximate at concept stage; lock anatomy between weapon rows before full animation expansion. Generated art proposal only, no runtime/Classic replacement or Unity code changes. README/reference/validation accompany asset.

## 2026-11-27 - Selfi: questions after the U-Boat checked against the original
- Original script of the town conversations after the rescue (TOWN.BIN 0x2DE0A1–0x2DE7xx), compared with `TowerGameController.SelfiStory.cs`:
  - **1st question ("Why is that, I wonder?"):** the answer "You love me" ends at "Ha ha ha... Who me? Ha ha ha." (the remake added "I knew I shouldn't have asked you"; removed). "I have no idea" keeps the two lines.
  - **2nd question, "I have no idea":** in the original (target 0x8001F5AD) she continues in the same conversation with "{name} doesn't understand my feelings... More mystery here.", and the next visit is "Mr. {name}. You came to see me, right?". The remake said another line and left the sadness for another day (`SelfiMisunderstanding`). It now goes straight to `SelfiVisitQuestion`; the old stage is still handled for saves already in it.
  - **Expressions:** the questions use 2 (`1C 07 02`) and the declaration ("I must be in love..." up to "I'm so embarrassed") uses 4. The remake used 0.
- Each step of this route (1st question, 2nd question, "you came to see me?", final greeting) only happens on a new day, that is, after going to the tower and coming back (`StoryNewDay`). On the same day she only has the loose conversations. The code that decides this in the original was not decoded.
- Backup at `~/edits/orig/TowerGameController.SelfiStory.cs.bak`. Compiled; not tested in Play.


## 2026-11-27 — Troll HD complete four-equipment art package (Codex)

Approved Troll expanded with built-in imagegen into200base poses(50each unarmed/sword/spiked hammer/bow),5painted views+3mirrors,320packed cels. Four3840x3072transparent sheets,200PNG512frames,7authored actions/8directions JSON,individualwalk/attack GIFs,all-actions GIF,preview/ZIP/prompts/raw8sources in ArtExperiments/TrollHD/FullSheet-v1/. Technical pack.py segments connected alpha runs and aligns body/feet; removes alpha<16generationresidue, keeps complete weapon silhouettes. Authored cycles use neutral recovery and hit-to-sleep defeat, not verbatim ROM sequences. Defaultenemycolors only; future22palette mask must separate graybody/orange families (generictoolmergesadjacentindices).320alpha cells/736sequenceentries/120mirrors/2sourcehashes/ZIPCRC passed; Unitydecoded4sheets withoutPlay; compilationup-to-date0errors/Console0newerrors. No runtime/Classic assets replaced. README documents scope and integration requirements.

## 2026-11-27 - Nico jealous of Selfi (stage 4): route unlocked
- **Problem:** `NicoSelfiEggConversation` (stage `NicoAfterSelfiEgg` = 4) only happened inside Nico's house, with `StoryDay >= 7` and with Selfi's egg already given. Without the egg, Nico's route stopped forever at stage 4. The day 7 condition had no source.
- **Original:** the conversation (TOWN.BIN 0x2D257D, face 4) sits in the fountain plaza script, next to the fountain party (0x2D220D) and the introduction of the cellist. "Is that right?" leads to two pages and ends. "Just a joke" ("Oh, I see.....") and "Heh heh" ("(Disgusting laugh.)") lead to the variant "But still, I thought she's a girl...". The "......." is a separate block.
- **Now:**
  - With Selfi's egg (`SelfiGaveKohEgg`: `selfi.eggGranted` or flag 5211), on a new day, Nico appears in the plaza and the conversation happens there or in the house.
  - Without the egg, at stage 4 the house already shows the first culture conversation and advances, so the route does not lock.
  - The day 7 condition went out.
  - The answer branches follow the original (`ReplyButStill`).
- Backups at `~/edits/orig/*.nicoegg.bak`. Compiled; not tested in Play.


## 2026-11-27 — Troll HD installed only in Redesigned/Reimagined (Codex)

tools/install_troll_hd.py installs4compact3840x1920atlases(50poses each),7actions8directions,384PPU,trimmedflooranchors,4masks/16LUTs. Native species22body indices8,10,11,7,12 separated from orange4,5,9; neutralmetal/white/redmouth excluded by dedicated mask. MonsterTurnSpriteView HD cache now keys species+equipment assetname; UseEquipmentAtlas preserves Classic source and refreshes HD so Awake/enemyspawn/familiar changes all route correctly. Mode switch preserves equipment/palette; TrollEquipmentView caches view outside LateUpdate. Editor4480weighted/280action-facings/40LateUpdates/10modes/20palettes/5equipment transitions/status/defeat/frog and otherHDspecies checks passed;24GPUrenders(4equipment xClassic/default/fire/water/wind/flash) and24textureimports passed. Compile0errors, unrelatedexistingUAC0005warning; Console0newerrors. NoPlay/PlayerPrefs writes. Sourceart/prefab/Classic preserved; noauthoring regenerated. docs/Sprites.md and docs/validation/TrollHD/ contain details/evidence. Owner should review visual in normal game.


## 2026-11-27 — Manoeva HD reduced preview (Codex)

Imagegen9poses based on extracted30_Manoeva native0–8,3views x3idlephases. ArtExperiments/ManoevaHD: raw1254sheet, finalaligned1536sheet/512cells/baseline464,individualPNGs/GIF/prompt/reference/README/validation. Two rawcels crossed nominalrowdivisions; recropped by verticalalpha groups percolumn before common-scale packing; no anatomy repainted.9bounds/alpha/base/sourcehash verified. No runtime/Classic asset modifications; generated visual interpretation for owner review before full expansion. Compilationup-to-date0errors.


## 2026-11-27 — Manoeva full HD art and Redesigned integration (Codex)

85baseposes(9approved+76newimagegen),208expandedcels/7actions8directions in ArtExperiments/ManoevaHD/FullSheet-v1; PNGs/JSON/GIF/prompts/sourceguides/ZIP. Native idle/walk/puddle ticks and body attack component groups retained; hitfullbodies reconstructed from sparseparts,magic reuses bodyattack,defeat authored hit-to-flatpuddle. Actual gameplay fade/alternateManoevaSFX and currentdisguisestate unchanged(noexistingvisualtargetswap). tools/install_manoeva_hd.py installs85+5padding90sprites3840x3456/288PPU,matching original body center/foot height using128pxClassicopaque bounds. Species30 added genericHDlookup. CustomRGBmask nativebody1–8/eyes9–13/accents14–15; shaders+Pythonpreview support thirdBregion,existingB0unchanged. Editor896weighted/56actionfacing/8LateUpdate/4mode/4palette/status/frog/species checks passed;6GPUrenders with Classic/HD bounds exactly92,98,167,199;24TrollGPUregression pixelerror0.85alpha/288sequence/sourcehash/ZIPCRCpassed. Compile0errors0warnings,Consolechecked separately; noPlay/PlayerPrefs. Classic/prefab/source preserved. docs/Sprites.md and docs/validation/ManoevaHD/ evidence; in-game visual review by owner.


## 2026-11-27 — Cyclone HD generated and installed Redesigned (Codex)

No priorHDsheet existed; generated80poses with imagegen using extracted8nativeviews/commands. Art/raw/guides/prompts/GIF/ZIP ArtExperiments/CycloneHD/FullSheet-v1; installer tools/install_cyclone_hd.py writes3840x3072/288PPU overlay/JSON/mask4LUTs. Species29HDlookup; attack spinOctant passed toHDframe selector; dash/SFX/12tickstretchfade preserved. Whirls share source sprites with pivot-transform compensation, rendererpreparationStart, no Sprite.Create perframe. Body-only originalramp2–15,eye/mint teeth excluded. Editor896weighted/56action-direction/8LateUpdate/4mode/4palette/status/frog/species/48dashwind checks andretailstretchpassed;6GPUrender Classic/HD boundswithin1px.80alpha/sourcehash/ZIPCRCpassed. Compile0errors0warnings,Consolechecked; noPlay/PlayerPrefs. Docs docs/Sprites.md,evidence docs/validation/CycloneHD/. Ownerreviewingame.


## 2026-11-27 — Flame HD generated/installed Redesigned (Codex)

60imagegenposes based native06_Flame0–44,137–151;7states8directions. Art/raw/PNGs/GIF/ZIP/prompts in ArtExperiments/FlameHD/FullSheet-v1, installer tools/install_flame_hd.py writes3840x2304/288PPUoverlayJSON/mask4LUTs. Species6HDlookup; originaldarkarmor/redscarf-shield/blueaccents preserved. Nativewalk/attack/guardticks,otherstatesholdidle/recoverexplicitfallbacks; separatefire/slash/effectbanks not regenerated. Actual16tickdefeatfade/prefab/Classic unchanged. Two nativepalettefamiliesblue2–5/red6–9,neutralarmor preserved. Editor896weighted/56actiondirection/8LateUpdate/4mode/4palette/status/frog/speciesguardpassed;6GPUrendersClassictoHDwithin1px.60alpha/hash/sequence/ZIPCRCpassed;compile0errors0warnings;noPlay/PlayerPrefs. Docs docs/Sprites.md,evidence docs/validation/FlameHD/. Ownerin-gamevisualreview.


## 2026-11-27 — Baloon HD only Redesigned (Codex)
Imagegen85 body poses from native species25 ROM bank22429696. tools/prepare_baloon_hd.py and install_baloon_hd.py produce compact3840x3456/90sprites(5padding),288PPU,7weighted states8directions. Curated attack/magic intermediates; partial hit120/123 reconstructed; side-on sleep uses correct-angle idle fallback and rear sleep corrected with spare back cels. Native gold2..7/red8..13 masks and4LUTs; dome spatial mask resolves gold/red highlight overlap. Lookup25 added in MonsterTurnSpriteView.Reimagined.cs; Classic/prefab/presenter untouched. Existing Baloon spin/drop/fade preserved. Editor896weighted/56action-directions/8LateUpdate/4modes/4palettes/86defeatticks and6GPU renders passed, frame0Classic/HDwithin1px.85alpha/bounds/320entries/90rects/sourceSHA/ZIPCRC recorded; compile0errors0warnings, Console0currenterrors. NoPlay/PlayerPrefs. docs/Sprites.md; ArtExperiments/BaloonHD/FullSheet-v1 art/GIF/ZIP/prompts; docs/validation/BaloonHD evidence. Graphify updated29216nodes/86165edges; preexisting6largeJSON AST failures preserved. Owner in-game visual review remains, no implementation pending.


## 2026-11-27 — Griffon HD only Redesigned (Codex)
Generated60poses with imagegen using extracted08_Griffon.png/.json. tools/prepare_griffon_hd.py/install_griffon_hd.py/check_griffon_hd.py reproduce reference crops,3840x2304 atlas/60rects/288PPU,3CLUTregions(body1..6,red10..14,legs7..9),4LUTs and validationZIP. Native idle0/walk5/attack20; guard15 supplies complete casting body instead of detached/shared magic50 particles; sleep30 lacks local body pixels, so authored crouches match existing retail compressed-idle fallback. Hit135..144; existing actual16tickfade retained. Only runtimeC#change: species8 lookup in MonsterTurnSpriteView.Reimagined.cs. Actual currentClassic retail atlas128px/pivot16/64PPU; prefab/spawn collider preserved, no flight offset. Editor896weighted/56action-direction/8LateUpdate/4modes/4palettes/16fade ticks +6GPU passed, Classic/HDframe0boundswithin1px.60alpha/bounds/120sequenceentries/sourceSHA/ZIPCRC; compile0errors0warnings, Console0currenterrors. NoPlay/PlayerPrefs. Docs docs/Sprites.md, evidence docs/validation/GriffonHD, raw/frames/GIF/ZIP/prompts ArtExperiments/GriffonHD/FullSheet-v1. CODE_INDEX regenerated; Graphify incremental refresh preserves6preexistinglargeJSON AST failures. Owner in-game visual review remains, no manual setup needed.


## 2026-11-27 — Clown HD only Redesigned (Codex)
Imagegen70complete poses from native16_Clown and existing marker-filtered retail composition. Atlas3840x2688/70sprites/288PPU,7states8directions. Native idle/walk0,attack30 and magic35 curated3keyposes/view with original ticks; authored complete sleep/recoil where source has fragments, front casting110/112/114 corrected in batch2 after cropped first generation. PinkCLUT1 staging squares excluded through established retail builder. Native green2..8/blue9..15/pink17..27+30/31 mask3regions and4LUTs, explicit hue separation. Added species16 lookup in MonsterTurnSpriteView.Reimagined.cs, no prefab/collider/lift/fade or Classic changes. ActualClassic128cells/16pivot/64PPU used for registration, native raw96cells. Editor896weighted/56action-directions/8LateUpdate/4modes/4palettes/16fade ticks and6GPU passed; frame0Classic/HDwithin1px.70alpha/bounds/272entries/sourceSHA/ZIPCRC,compile0errors0warnings,Console0currenterrors,noPlay/PlayerPrefs. tools/prepare_clown_hd.py/install_clown_hd.py/check_clown_hd.py; art/GIF/ZIP/prompts ArtExperiments/ClownHD/FullSheet-v1; docs docs/Sprites.md; evidence docs/validation/ClownHD. CODE_INDEX regenerated, Graphify incremental refreshed keeping6preexistinglargeJSON AST failures. Owner visual review in game remains; no setup pending.


## 2026-11-27 — Arachne HD only Redesigned (Codex)
Generated90poses using imagegen based on12_Arachne local ROM bank21284864. Atlas3840x3456/90sprites/288PPU; lookup12 added to MonsterTurnSpriteView.Reimagined.cs. Native idle0/attack15, walk5 curated5/8steps with original ticks. Casting complete-body rotations(-60/0/60/180 references) reconstruct partial/shared native35; authored curled sleep/recoil. Four-stageHDdefeat(.5s) uses recoil/roll/curl before existing species12 AnimateFade+16ticks; defaultClassic/prefab/collider/lift untouched. Body bounds registered to actual retail128cells/16pivot/64PPU, raw96cells.3palettefamilies(jade3..7,olive8..15,violet19..23),4LUTs. Batch2 grouped21cels; explicit mapping and temporary unused-column segmentationpadding prevent dropped/misassigned frames; batch3 rearroll/sleep/hit. Technical tools prepare_arachne_hd.py/install_arachne_hd.py/check_arachne_hd.py. Editor896weighted/56action-directions/8LateUpdate/4modes/4palettes/31stageddefeatticks4collapseframes and6GPU passed,Classic/HDwithin1px.90alpha/bounds/264sequenceentries/sourceSHA/ZIPCRC; compile0errors0warnings,Console0currenterrors,noPlay/PlayerPrefs. Final fade validation samples just after30Hz boundaries to avoid float rounding, no runtime timer change. Art/GIF/ZIP/prompts ArtExperiments/ArachneHD/FullSheet-v1, docs docs/Sprites.md,evidence docs/validation/ArachneHD. CODE_INDEX regenerated,Graphify incremental refresh preserves6preexistinglargeJSONAST failures. Owner visual review remains, no setup pending.


## 2026-11-27 — Picket HD only Redesigned (Codex)
Imagegen75bodyposes based on32_Picket ROM bank23046144. Atlas3840x3072/80sprites(5duplicatepadding)/288PPU; lookup32 added MonsterTurnSpriteView.Reimagined.cs. Native idle0/walk5curated5of7localposes, attack15+40 asretaildefinition; shared/partial40 reach callbacks reconstructed complete2poses/view and reused as casting body instead of45detachedeffects. Sleep30 complete lying/curl, hit50 reconstructed recoil/view. Authored4stagecollapse(.5s) then existing species32 AnimateFade16ticks; theftAI/MP/itemstate/drop/prefab/collider/Classic untouched.3palettemasks(green1..7/coral8..12/gold24..28+30/31),4LUTs; warm face highlights assigned coral rather than bulb gold. ActualClassic128cells/16pivot/64PPU, raw96cells. Editor896weighted/56action-directions/8LateUpdate/4modes/4palettes/31stageddefeatticks4collapseframes and6GPU passed,Classicwithin1px.75alpha/bounds/320entries/sourceSHA/ZIPCRC;compile0errors0warnings,Console0currenterrors,noPlay/PlayerPrefs. tools/prepare_picket_hd.py/install_picket_hd.py/check_picket_hd.py, art/GIF/ZIP/prompts ArtExperiments/PicketHD/FullSheet-v1, docs docs/Sprites.md,evidence docs/validation/PicketHD. CODE_INDEX regenerated,Graphify refresh keeps6preexistinglargeJSONAST failures. Ownervisualreview remains,no setup pending.


## 2026-11-27 — Viper HD only Redesigned (Codex)
Imagegen75bodyposes based on36_Viper ROM bank23398400,atlas3840x3072/80sprites(5duplicatepadding)/288PPU. Lookup36 added MonsterTurnSpriteView.Reimagined.cs, Classic/prefab/collider/poison/egg pickup-drop untouched. Native idle0/walk5/attack15 weightedcommands retained. Shared/partial coil36..40/hold41..45 reconstructed complete charge/sleep based on native anatomy+coil50; this HDcasting body intentionallycoils instead of retail25attackbody. Complete recoil71..75 reconstructed. Authored4stagecollapse(.5s) before existing species36AnimateFade16ticks. ActualClassic128cells/16pivot/64PPU,raw96cells.3paletteregions emerald9..14/red5..8/tan2..4 and4LUTs; no runtime per-frame allocations added. Editor896weighted/56action-directions/8LateUpdate/4modes/4palettes/31stagedticks4collapseframes +6GPU passed,Classicwithin1px.75alpha/bounds/232entries/sourceSHA/ZIPCRC;compile0errors0warnings,Console0currenterrors,noPlay/PlayerPrefs. tools/prepare_viper_hd.py/install_viper_hd.py/check_viper_hd.py; ArtExperiments/ViperHD/FullSheet-v1 art/GIF/ZIP/prompts; docs/Sprites.md; docs/validation/ViperHD evidence. CODE_INDEX regenerated,Graphify incremental refresh preserves6preexistinglargeJSONAST failures. Ownervisualreview remains,no setup pending.


## 2026-11-27 — Block HD Reimagined

Species20 (0x14). Seventy complete body poses generated with imagegen from extracted `20_Block.png/.json`; five native views plus three mirrors give eight directions. Seven actions retain the native weighted ticks: idle, walk, attack, guard/casting, sleep, recoil, defeat. The original captures for sleep/recoil are partial: complete lowered sleeping and recoil bodies are artistic reconstructions, not newly extracted frames. Batch2 generation grouped phases in rows, corrected explicitly in the packer.

Installed only under `Assets/AzureDreams/Resources/Reimagined/Monsters/HD/Block`: 3840x2688 atlas,70 trimmed rectangles,288PPU, mask and four native CLUT LUTs. Body uses indices2..12; pink-red eye uses13..15. `MonsterTurnSpriteView.Reimagined.cs` species lookup selects these through AssetMode. No prefab/collider/gameplay edits. Classic source files retained. Existing sixteen-tick fade presentation remains unchanged.

Tools: `tools/prepare_block_hd.py`, `install_block_hd.py`, `check_block_hd.py`. Source references, raw generations, individual frames, JSON, GIF, prompts and delivery ZIP in `ArtExperiments/BlockHD/FullSheet-v1/`.

Validation in Editor without Play or saved settings:70sprites,896 weighted samples,56 action/direction presentations,8 LateUpdate facings,4 mode switches,4palettes, frog/species guards;16 fade ticks;6GPU renders. Classic/HD bounds agree within1pixel. Compilation zero errors/warnings. Technical alpha/bounds/ZIP CRC checks recorded in validation.json. Visual review during gameplay remains with owner.

Console check: groundTruth reports zero current errors/warnings. Historical UnityConnect token-exchange errors7420/7421 are Editor service authentication failures, unrelated to Block rendering. No Play test was performed.


## 2026-11-27 — Glacier HD Reimagined
# Glacier HD — Redesigned

Species42 (0x2A). Original source `.tools/extracted_assets/rom_monster_sprites/42_Glacier.png/.json`, bank23926784; retail action definition `tools/build_retail_monster_actions.py` ActionSet Glacier0/5/15/20/35.75 imagegen body poses, five source directions plus three mirrors. Native walk/idle/sleep commands and weighted ticks retained. The source omits61shared parts; attack and casting command captures contain missing/partial bodies, so these HD full-body claw poses are authored reconstructions guided by the native idle silhouette. Hit recoil is authored; defeat combines recoil/lowered sleep while the actual presenter retains default16tickfade.

Atlas3840x3072,384cells,80rectangles (75poses+5unusedpadding),288PPU. Generation batches1/2 grouped directions into columns; packer explicitly transposes phases to map native sequence IDs. GIF, individual512PNGs, raw images, references, prompts, JSON and ZIP in this folder. Tools `prepare_glacier_hd.py`, `install_glacier_hd.py`, `check_glacier_hd.py` reproduce technical packing/checks.

Installed through species42 lookup in `MonsterTurnSpriteView.Reimagined.cs`, assets under `Resources/Reimagined/Monsters/HD/Glacier`. Body/ice mask follows native CLUT5..15, orange belly1..4, neutral highlights retained; four LUTs enemy/fire/water/wind. Classic atlas/prefab/collider/AI/ice-wall spawning preserved. Casting animates the monster; the spawned ice wall is a separate object and unchanged.

Validation: see `docs/validation/GlacierHD` runtime/GPU/fade results. Editor-only, no Play and no persistent AssetMode settings. Gameplay visual review remains with owner.

Validation completed:896weighted/56action-directions/8LateUpdate/4mode switches/4palettes/frog-species guards,16fade ticks and6GPU renders passed.75alpha/bounds,80rectangles,208sequence entries andZIPCRC passed. Classic/HD rendered bounds within1pixel after2.4%height/2.4%width/0.4nativepixel horizontal calibration; original files preserved. Compilation and current Console zero errors/warnings. Graphify updated29310nodes/86377edges; six existing JSON extraction failures retained. No Play test.


## 2026-11-27 — Death HD Reimagined
# Death HD — Redesigned

Species15 (0x0F). Authority: extracted `15_Death.png/.json`,112pxsourcecells,bank21549056; retail definition `tools/build_retail_monster_actions.py` ActionSet Death0/0/(20,25)/40/10. Original capture omits416shared parts. HD uses75complete bodyposes (80runtime rectangles including5unusedpadding),8directions from5views+3mirrors,7actions. Idle retains native weightedticks. Locomotion,scythe attack,casting,sleep,recoil are authored reconstructions guided by the complete original idle silhouette; they are not newly extracted complete native frames. Original retail walk reuses idle; HD uses two restrained leg poses. Durations recorded in source-map.json.

Imagegen rawbatches grouped views incolumns; packer transposes them explicitly. Batch0rear-left erroneously faced forward; correctly oriented windup/recovery frombatch1 replace its idle/walk cels. Narrow redarmored figure,curvedhelmet,goldenorbs,silvercrescent scythe retained. Body width calibrated+3%, horizontal-.2nativepixel to match rendered Classic silhouette.

Reimagined-only atlas3840x3072/384cells/288PPU under `Resources/Reimagined/Monsters/HD/Death`, selected via species15lookup in `MonsterTurnSpriteView.Reimagined.cs`. Three palette regions: redCLUT2..6, bronze7..10,gold23..26; neutralsilver stays. Enemy/fire/water/wind LUTs use extracted palette data. Classic assets/prefab/collider/AI/gameplay remain unchanged. Default16tickfade preserved.

Tools: `prepare_death_hd.py`, `install_death_hd.py`, `check_death_hd.py`. Rawart/reference/prompts/75individuals/GIF/atlasJSON/ZIP in `ArtExperiments/DeathHD/FullSheet-v1`. Runtime/GPU/fade evidence in `docs/validation/DeathHD`. Editor-only; noPlay or persistent setting changes. Owner visualreview during gameplay remains.

Validation completed:75alpha/bounds,80rectangles,144sequence entries,896weighted/56action-directions/8LateUpdate/4modes/4palettes/frog-species guards,16fade ticks,6GPUrenders passed. Final Classic/HD bounds [93,65,164,224]/[93,66,164,224], within1pixel. Final calibration width+3%,height+1%,x-.2nativepixel,baseline+.4nativepixel. Compile0errors/warnings; noPlay. Codeindex andGraphify updated29324nodes/86407edges; six preexistingJSON extraction failures retained.


## 2026-11-27 — Grineut HD Reimagined
# Grineut HD — Redesigned

Species7 (0x07). Native reference `.tools/extracted_assets/rom_monster_sprites/07_Grineut.png/.json`,96pxsourcecells,bank20844544. Retail action definition `tools/build_retail_monster_actions.py`: Grineut0/5/(15)/50/30, magic_body0. The extracted bank omits511sharedparts. HD75complete poses follow25nativewalkposes and15attack/guardposes; firsttwo attack phases follow55/56 etc plus curated third57 etc. Idle/walk preserve native frames and ticks. Casting/sleep/recoil are authored complete-body poses guided by the original, not newly extracted frames. Attack uses a frontleg kick witharmscrossed. Five nativeviews plus3mirrors yield8directions. Batch1/2 explicitly transpose directioncolumns into poseIDs; no framefragment runtime.

Installed atlas3840x3072/384cells/288PPU,80rectangles (75poses+5unusedpadding) at `Resources/Reimagined/Monsters/HD/Grineut`, selected by species7lookup in `MonsterTurnSpriteView.Reimagined.cs`. Three native CLUTregions: tan torso17..22, burgundymane10..14, greenhindquarters23..25. Mask excludes low-saturationclaws and protects torso from overlapping red/greenhighlightclassification. Four LUTs enemy/fire/water/wind follow extracted palette data. Classic/prefab/collider/AI/movement/default16tickfade preserved.

Tools `prepare_grineut_hd.py`, `install_grineut_hd.py`, `check_grineut_hd.py`. Rawart/reference/prompts/75individualPNGs/GIF/atlasJSON/ZIP in `ArtExperiments/GrineutHD/FullSheet-v1`. Editor-only validation evidence in `docs/validation/GrineutHD`:896weighted/56action-directions/8LateUpdate/4mode switches/4palettes/frog-species guards,16fade ticks,6GPUrenders passed. Classic/HD bounds[103,55,154,181]/[104,56,153,180],within1pixel. Compilation zeroerrors/warnings. No Play or persistentsettings changed; owner visualreview in game remains.


## 2026-11-27 — Metal HD Reimagined
# Metal HD — Redesigned

Species19 (0x13). Original reference `.tools/extracted_assets/rom_monster_sprites/19_Metal.png/.json`,112pxsourcecells,bank21901312; retail action definition `tools/build_retail_monster_actions.py` Metal0/5/(15)/40/10. Sourcecapture omits386sharedparts.75complete HDbodyposes use25idle/walkposes,15nativeattackposes plus10casting/15sleep/10recoil reconstructions. Native walk/attack weightedticks retained. Native idle frames1/2 (and equivalentotherdirections) alias the fullidlepose0 while preserving native timing. Casting/sleep/recoil are artistic complete-body reconstructions guided by original silhouette, not newROMextractions.

Five originalviews plus3mirrors give8directions,7states. Batch0followssource directionrows; batches1/2 are explicitlytransposed fromdirectioncolumns. Atlas3840x3072/384cells/288PPU with80rectangles(75poses+5unusedpadding). Heightcalibrated+1.2% to match opaqueClassicrender; defaultbottompivot registration retained. Paddingusespose0.

Installed only under `Resources/Reimagined/Monsters/HD/Metal`, species19lookup `MonsterTurnSpriteView.Reimagined.cs`, AssetMode loader. Native bodyCLUT2..12 pluscyanface15, neutralhighlight1; oneenemy sheet,mask,fourCLUTLUTs. Classic/prefab/collider/AI/metaliteminteractions/default16tickfade preserved. Unsupported-species diagnostic now uses18 because19is supported.

Tools `prepare_metal_hd.py`, `install_metal_hd.py`, `check_metal_hd.py`. Rawart/references/prompts/75individualPNGs/GIF/atlasJSON/ZIP in `ArtExperiments/MetalHD/FullSheet-v1`; Editor evidence `docs/validation/MetalHD`.896weighted/56action-directions/8LateUpdate/4modes/4palettes/frog-speciesguards,16fade ticks,6GPUrenderspassed. Classic/HD bounds[88,60,169,201]/[89,61,168,200],within1pixel. Compilation0errors/warnings. NoPlay orpersistedsettings; owner visualreviewin game remains.


## 2026-11-27 — Mandara HD Reimagined
# Mandara HD — Redesigned

Requested as Madara; original species39 (0x27) is Mandara. Source `.tools/extracted_assets/rom_monster_sprites/39_Mandara.png/.json`,96pxsourcecells,bank23662592; retail definition `tools/build_retail_monster_actions.py` Mandara0/5/(15)/35/25,magic_body30. Sourcecapture omits468sharedparts.75complete HDbodyposes:25idle/walk,15attack/guard,10cast,15sleep,10recoil. Nativewalk timingretained; nativeidle1/2aliascompleteidle0, neutralwalk15/20/25/30/35aliasdirectionidle. Attackaddsinitialguard pose40/43/etc before native41/42. Cast/sleep/recoil are fullbody artisticreconstructions guided byoriginal,not newnativeextractions.

5nativeviews+3mirrors,8directions,7states. Batch0directionrows; otherbatches transposecolumns. Rearcast/rest generation swapped equipmenthands: packer reuses correctlyoriented approvedrearbody cels instead, restscaledlower. Sphericalred/goldbody,hookstaff/right,blue/goldshield/left preserved. Runtimeatlas3840x3072/384cells/288PPU,80rectangles(75poses+5unusedpadding),installedonlyunder `Resources/Reimagined/Monsters/HD/Mandara`. Species39lookup `MonsterTurnSpriteView.Reimagined.cs`,AssetMode. Maskregions nativeCLUTred10..14,gold2..8,blue18..24. Shieldcenter sharesgoldramp asHDcolorfamily approximation; nativealternative tan26..30 not separatelymasked. Four nativevariantLUTs fromoneenemyart.

Classic/prefab/collider/AI/confusionspin unchanged. Native `MonsterDefeatPresenter` FlashFade6flash+8fade ticks retained; noBeginDefeat during nativeFlashFade, so authoreddefeatedsequence is available butnotplayedbythatpresenter. Validationassertsexactbrightness for14ticks and correctspecies39. Tools `prepare_mandara_hd.py`, `install_mandara_hd.py`, `check_mandara_hd.py`; raw/reference/prompts/individuals/GIF/atlasJSON/ZIPin `ArtExperiments/MandaraHD/FullSheet-v1`; Editorevidencein `docs/validation/MandaraHD`. NoPlay/persistedsettings; ownervisualreviewingame remains.

Validationpassed:75alpha/bounds,80rectangles,896weighted/56action-directions/8LateUpdate/4modes/4palettes/frog-speciesguards,14FlashFadeticks(6flash+8fade),6GPUrenders. Classic/HD bounds[76,58,184,194]/[76,58,184,193],within1pixel. Compile0errors/warnings; currentConsolecheckedseparately. NoPlay. Codeindex/Graphifyupdated; sixexistingJSONASTfailuresretained.


## 2026-11-27 — Garuda HD Reimagined
# Garuda HD — Redesigned

Species41 (0x29). Original `.tools/extracted_assets/rom_monster_sprites/41_Garuda.png/.json`,112pxsourcecells,bank23838720,389omittedsharedparts. Retail action definition `tools/build_retail_monster_actions.py`: Garuda0/5/(15)/55/35,magic_body45.75complete HDbodyposes:25idle/wingflap,15attack/guard,10authoredcast,15native sleep-body poses156..178withchain,10authoredrecoil. Idle/walk/sleep nativeweightedtimingretained; attackaddsinitialguard25etc before27/28. Cast/recoil are completebody artistic reconstructions,not newlyextractednativeframes.

5sourceviews+3mirrors=>8directions,7states. Batch0directionrows,otherbatches transposedcolumns. Misfacingrear-leftattack uses correctlyoriented castingrearview cels; rear-leftsleepphase172usesfirstcomplete rearrestpose. This rearattackcuration retains pinktip; otherattackviews usegreentip. Sleepincludes chain/greenanchor fromoriginalcapture. Greenattack/anchor is fixedartaccent (native26..31 not separatelymapped), while three masks mapbody2..7,wings/beak12..14,pinktip8..11. Pinkmaskreserved forlower20% to avoid recoloringpurplebodyhighlights. Four nativeenemy/fire/water/windLUTs; this shared greenaccent limitation is explicit.

Runtimeatlas3840x3072/384cells/288PPU,80rectangles(75poses+5unusedpadding),only `Resources/Reimagined/Monsters/HD/Garuda`, species41lookup `MonsterTurnSpriteView.Reimagined.cs` through AssetMode. Classic retailatlas2560x640/128cells,bottom16pxpivot preserved; native112cellsareseparateextractiongeometry. AIabduction/liftability/collider/prefab/default16tickfade unchanged.

Tools `prepare_garuda_hd.py`, `install_garuda_hd.py`, `check_garuda_hd.py`; raw/reference/prompts/75individualPNGs/GIF/atlasJSON/ZIPin `ArtExperiments/GarudaHD/FullSheet-v1`. Editor evidence `docs/validation/GarudaHD`:896weighted/56action-directions/8LateUpdate/4modes/4palettes/frog-speciesguards,16fade ticks,6GPUrenderspassed. Classic/HD bounds[71,60,187,186]/[71,60,186,186],within1pixel. Compile0errors/warnings. NoPlay orpersistedsettings; owner visualreviewingame remains.

Import recovery: initial asynchronous Editor refresh overlapped mask regeneration and logged two transient read/import errors. Final `docs/validation/GarudaHD/Recovery.cs` force-reimported and decoded all6textures; GPU6renders rerunpassed afterwards. Console historical entries were notcleared; no newerror aftercursor7425. This supersedes any inference that currentConsolecount alone is zero. Graphifyupdated29380nodes/86527edges, sixpreexistingJSONASTfailuresretained.


## 2026-11-27 — Zu HD Reimagined
# Zu HD — Redesigned

Species38 (0x26). Original `.tools/extracted_assets/rom_monster_sprites/38_Zu.png/.json`,96pxsourcecells,origin26/40,bank23574528,121omittedsharedparts. Retaildefinition `tools/build_retail_monster_actions.py`: Zu0/5/(15)/30/10.75complete HDposes:25idle/hover,15attack,10authoredcasting,15authoredsleep/slump,10authoredrecoil. Idle/walk retainnative timing; nativeattack25/29/etc aliases directionidle, otherthreeattackposes preserveframes/ticks. Cast/sleep/recoil reconstructcompletebody because sourcecommands include missing/sharedparts. These are artistic reconstructions,not newcompleteROMextractions.

5sourceviews+3mirrors,8directions,7actions. Batch0directionrows; otherbatches transposecolumns. Rear-leftattackface incorrectly generated side-on: curatedcorrectrearcastingposes replace38/39/40. Bluehead,goldmane,redtinyeyes,creamwingtips andthinblue/goldtufttail retained. Nativepaletteramps blue11..15,gold8..10,eyes6..7,neutralcream1..5. Mask+fourLUTs fromoneenemyart. Atlas3840x3072/384cells/288PPU,80rectangles(75poses+5unusedpadding),only `Resources/Reimagined/Monsters/HD/Zu`, selectedvia species38 in `MonsterTurnSpriteView.Reimagined.cs`/AssetMode.

Existing AnimateFade calls BeginDefeat, so HDdefeatedsequence has4distinctcuratedstages [recoil0,recoil1,slump0,slump2],.5seconds,then16nativefade ticks.31tickEditorvalidation assertsall4frames,HDthroughout,noearlyfade,brightness.25. Classic/prefab/collider/paralysisAI/movement/status unchanged.

Editor validation `docs/validation/ZuHD`:896weighted/56action-directions/8LateUpdate/4modes/4palettes/frog-speciesguards,31defeatticks,6GPUrenderspassed. Native anchorvalidation readsClassicfirstcell alpha bottom113 vs pivot112; floatingtail extends1nativepixelbelowpivot. Genericground-foot assertion was inappropriate and replacedbyactualnativeanchorcomparison. Classic/HD bounds[91,38,167,121]/[92,39,166,120],within1pixel. Compile0errors/warnings. NoPlay/persistedsettings; ownervisualreviewingameremains.

Tools `prepare_zu_hd.py`, `install_zu_hd.py`, `check_zu_hd.py`; raw/reference/prompts/75individualPNGs/GIF/atlasJSON/ZIPin `ArtExperiments/ZuHD/FullSheet-v1`. Codeindex/Graphifyupdated; sixexistingJSONASTfailuresretained.

## 2026-11-27 — Unicorn HD Reimagined
# Unicorn HD — Redesigned

Species18 (0x12), original `.tools/extracted_assets/rom_monster_sprites/18_Unicorn.png/.json`,96px source cells, origin35/49, bank21813248,473 omitted/shared parts. Classic `Monsters/RetailActions/monster_12.png` retained. This species is the small green segmented imp with tall conical horn, blue brim/wing arms/boots and curved tail; no horse redesign.

75 complete HD poses:25 idle/walk,15 attack,10 casting,15 sleep and10 recoil. Five source views plus three mirrored views give8 directions and7 action sequences. Native idle/walk and attack timing retained, repeated neutral poses alias direction idle. Cast/sleep/recoil are artistic complete-body reconstructions based on the native silhouette, not newly extracted ROM animations. Source-map records every pose and weighted sequence; batch0 uses direction rows, batches1/2 use direction columns. Sleep height80% of standing, anchored to the same baseline. Atlas3840x3072,384px cells,288PPU,80 rectangles including5 unused padding cells. Retail silhouette bounding boxes drive registration.

One enemy sheet plus three anatomical hue masks and four native CLUT LUTs: blue24..31 (brim/wings/boots), gold-orange2..7 and green8..15 (cone/body/tail). Near-neutral highlights are kept. Blue, gold and green regions use brightness shading and native variant ramps. LUTs are shared through the existing HD cache, not generated per frame.

Only lookup18 in `MonsterTurnSpriteView.Reimagined.cs` enables the new art through AssetMode. No original atlas, prefab, collider, AI, movement, status or gameplay changes. Existing Unicorn FlashFade remains4 flash ticks then8 fade ticks at30Hz. The optional authored defeated sequence is available to the generic view but the native FlashFade presenter does not invoke it.

Tools: `prepare_unicorn_hd.py`, `install_unicorn_hd.py`, `check_unicorn_hd.py`. Raw generated sheets, source references, exact prompts,75 individual PNGs, transparent atlas/JSON, all-actions GIF and ZIP are in `ArtExperiments/UnicornHD/FullSheet-v1/`. Generated through built-in imagegen; Python only slices, aligns, resizes, packs and makes masks/LUTs.

Editor evidence is in `docs/validation/UnicornHD/`:896 weighted selections,56 action-directions,8 LateUpdate facings,4 mode switches,4 palettes and frog/species guards passed. Native12tick FlashFade and6 GPU renders passed.75 alpha/bounds,80 rectangles,200 sequence entries, source hashes and ZIP CRC passed. GPU bounds Classic[83,60,174,169] versus HD[82,60,175,169], within1pixel after width1.034/height1.045 registration and fractional center adjustment. Compilation and current Console have0errors/warnings. Code index and Graphify updated;6 pre-existing JSON AST failures retained saved records. No gameplay Play mode or persisted settings are used. Visual review during an actual game remains with the owner.


## 2026-11-27 — Univern HD Reimagined
# Univern HD — Redesigned

Species17 (0x11). Native sources `.tools/extracted_assets/rom_monster_sprites/17_Univern.png/.json`:96px cells, origin40/56, bank21725184,643 omitted/shared parts. Classic atlas `Monsters/RetailActions/monster_11.png` retained. Retail action definition in `tools/build_retail_monster_actions.py`: idle0,walk5,attack15,magic45,sleep10.

100 HD poses:25 idle,25 locomotion,15 attack,10 casting,15 sleep and10 recoil. Five source views plus three mirrored directions. Native idle and locomotion frame order/ticks retained. Attacks reconstruct complete bodies: native windup50/52/54/56/58 at4ticks and follow-through51/53/55/57/59 at2ticks plus authored4tick recovery500..504. Casting, sleep and recoil are artistic reconstructions informed by the native body; they are not newly extracted complete ROM animations. Generated rear-left lunge57 was side-on and replaced with the correctly oriented rear-left recovery503. No body parts are drawn with Python.

The compact wyvern retains a long pointed green face and thin swept horn, blue bat wing arms/feet, gold-orange bands and green segmented curved tail. One enemy-color atlas with three anatomical hue masks: blue24..31, gold2..7 and green8..15. Four LUTs use native species17 CLUTs. Near-neutral highlights kept. No separate elemental sheets.

Atlas3840x3840,100 rectangles,384px cells,288PPU. Every complete sprite is aligned using native bounding boxes and retail registration. Source map stores native/authored IDs and weighted sequences. Batch0/1 have direction rows; batch2/3 have direction columns. Sleep height80% at the same anchor. Assets live only under `Resources/Reimagined/Monsters/HD/Univern`; lookup17 in `MonsterTurnSpriteView.Reimagined.cs` enables them through AssetMode. No original atlas, prefab, collider, AI or status changes.

Existing AnimateFade plays four authored collapse stages [recoil0,recoil1,sleep0,sleep2] for.5s, then16 native fade ticks. Classic defeat route remains unchanged. Tools `prepare_univern_hd.py`, `install_univern_hd.py`, `check_univern_hd.py`; source references/raw imagegen outputs/prompts/individuals/GIF/atlas/JSON/ZIP in `ArtExperiments/UnivernHD/FullSheet-v1/`. Validation scripts/results are in `docs/validation/UnivernHD/`. No gameplay Play mode or persisted settings are used; owner visual review in game remains.

Editor checks passed:896 weighted selections,56 action-directions,8 actual LateUpdate facings,4 mode switches,4 palettes, frog/species guards,31 defeat ticks and6 GPU renders.100 alpha/bounds and100 frame rectangles verified. Classic/HD GPU bounds[71,70,187,151]/[71,70,186,151],within1pixel after height1.025 calibration. Native visible alpha bottom100 vs retail pivot112 means.1875world units of hover: validation reads actual opaque pixels, because the HD rectangle includes transparent space down to pivot and its bounds.min.y therefore0 is correct. Compilation passed0errors. Import initially stopped at NoPlay guard while owner was playing; resumed after owner replied, without controlling gameplay/saves. Code index/Graphify updated;6 pre-existing JSON AST failures retain saved records.


## 2026-11-27 — Kid HD integration in progress
# Kid HD — Redesigned

Species4 (0x04), source `.tools/extracted_assets/rom_monster_sprites/04_Kid.png/.json`,96px cells, origin28/43, bank20580352,129 omitted shared parts. Original retail atlas `Monsters/RetailActions/monster_04.png` preserved. Native action definition: idle0,walk5,attack50,sleep10; no native casting action.

75 complete imagegen poses:25idle/walk,15attack,10authoredcasting,15sleep,10authoredrecoil. Five source directions plus3 mirrors give8 facings and7 actions. Native idle/walk and attack/sleep ticks preserved; directional neutral walk poses4/10/16/22 alias the first idle pose, matching silhouette. Attack145..159 uses native2/4/6 timing. Sleep source28..51 is partial: complete crouched bodies are artistic reconstructions, not new complete ROM extractions. Cast and recoil are authored. Rear views curated through direction references. A compact darkpurple baby dragon, orange belly, ivory horns/claws and black winglets retained.

Atlas3840x3072,384px cells,288PPU;80 rectangles including5 unused padding. Source-map records all native aliases. Skin1..6 and belly7..11 native CLUT ramps are separate masks; neutral horns/claws/wings are kept. Four native variant LUTs from one enemy sheet. Only `Resources/Reimagined/Monsters/HD/Kid` and species4 lookup use this art via AssetMode. No original prefab/collider/AI/gameplay changes.

Native Hop defeat remains:14tick parabola and facing drift, HD four-stage clip.5s, then5 fade ticks with Kid-specific sinking. Total20ticks with HD clip; Classic uses its existing animation duration. No presenter changes. Validation in `docs/validation/KidHD/` checks hop offsets, timing, fade and sprite continuity. No gameplay Play mode or persisted settings. Actual in-game visual review remains with the owner.

Tools `prepare_kid_hd.py`, `install_kid_hd.py`, `check_kid_hd.py`. Raw outputs/reference/prompts/75individualPNGs/GIF/atlasJSON/ZIP in `ArtExperiments/KidHD/FullSheet-v1/`. Built-in imagegen created anatomy; Python only slices/resizes/aligns/packs and creates masks/LUTs.

Validation status:75alpha/bounds and80rectangles offline passed. Editor Import blocked by NoPlay guard; owner asked to exit Play. Compilation CLI interrupted by script reload; no final compile/GPU/runtime results yet. Next: Import,Validate,Render,Defeat,check_kid_hd,Console. Do not mark complete before those checks.


## 2026-11-27 — Dragon HD integration
# Dragon HD — Redesigned

Species3 (0x03). Native `.tools/extracted_assets/rom_monster_sprites/03_Dragon.png/.json`:96px cells,origin35/65,bank20492288,534 omitted/shared parts. Original `Monsters/RetailActions/monster_03.png` preserved. Retail action definition:idle0,walk5,attack50,magic40 (body50),sleep25.

100 complete HD poses:15 native idle,30 native walk,5 unused neutral poses,10 reconstructed attack,15 authored casting,15 authored sleep,10 authored recoil. Native idle8/10/16/10 and complete six-phase walking8/10/8/6/8/10/8/6 with neutral interleaves retained. Attack native100/101,105/106,etc2/6ticks reconstructed into complete bodies because source commands omit shared parts. Casting6/12/18 andsleep14tick breathing are artistic complete-body reconstructions; not newly extracted ROM animations. Five source views plus3 mirrors,8directions/7actions. Generated rear-left attack116 and charge211 faced sideways; curated back-view counterparts121/214 replace them rather than displaying a face toward camera.

Adult silhouette with longneck/smallangularhead,ivory horns,darkpurple scaledskin,orange platedbelly/throat,black foldedbatwings and thicktail retained. Atlas3840x3840/100rectangles/384pxcells/288PPU. One enemy-color sheet, skin1..6 and belly7..11 masks plus native4LUTs; neutral details kept when outside colored ramps. Only `Resources/Reimagined/Monsters/HD/Dragon` and species3 lookup in `MonsterTurnSpriteView.Reimagined.cs` enable it via AssetMode. Original prefab/collider/AI/status remain unchanged; native16tick defaultfade retained.

Built-in imagegen created anatomy; Python only slices/aligns/resizes/packs and creates masks/LUTs. Tools `prepare_dragon_hd.py`, `install_dragon_hd.py`, `check_dragon_hd.py`; raws/references/exactprompts/100individuals/GIF/atlasJSON/ZIP in `ArtExperiments/DragonHD/FullSheet-v1/`. Editor evidence `docs/validation/DragonHD/`. No gameplay Play mode or persisted settings used. Owner visual review in game remains.

Validation so far:100alpha/bounds/rectangles offlinepassed; compile0errors/warnings. Import/runtime/GPU/defeat blocked by NoPlay ownerplaying; pending outsidePlay. No gameplay/saves controlled.


## 2026-11-27 — Killer HD integration in progress
# Killer HD — Redesigned

Species40 (0x28). Native `.tools/extracted_assets/rom_monster_sprites/40_Killer.png/.json`:96px cells,origin47/74,bank23750656,339 omitted shared parts. Classic atlas `Monsters/RetailActions/monster_28.png` preserved. Retail definition idle0/walk5/attack15/magic40(body45)/sleep10.

75 complete HD poses:25idle/walk,15attack,10casting,15sleep,10recoil. Five source views plus3 mirrors give8directions and7actions. Idle1/30 etc alias directionneutral0/2/4/6/8 while preserving native weighted ticks; four native walkphases retained. Attacks31/32 etc retain2/8ticks and authored2tick recovery. Native profileextra2tick duplicate retained as an extra recovery entry. Casting two authored11tick stages, sleep14tick breathing and recoil4tick stages reconstruct complete bodies from partially extracted shared commands. These are artistic reconstructions, not new ROM extractions. Original silhouette: green broadcarapace/helmet,2thin green armsending silvercrescentblades,bluevioletpleatedskirt,brownwaistband/orangegoldbuckle,greenjointedlegs.

One enemy sheet with three nativeCLUT maskregions:green2..6,skirt7..10,buckle18..22;neutral silverblades kept. Four native LUTs. Atlas3840x3072/80rectangles(75poses+5unusedpadding),384pxcells/288PPU. Nativeboundingboxes/retailpivots control registration. Assets only under `Resources/Reimagined/Monsters/HD/Killer`; lookup40 in `MonsterTurnSpriteView.Reimagined.cs` enables through AssetMode. Classic/prefab/collider/AI/status/default16tickfade retained.

Tools `prepare_killer_hd.py`, `install_killer_hd.py`, `check_killer_hd.py`; originalreferences/raws/exactprompts/75individualPNGs/GIF/atlasJSON/ZIP in `ArtExperiments/KillerHD/FullSheet-v1/`. Built-in imagegen created anatomy; Python only slices/aligns/resizes/packs and makes masks/LUTs. Editor evidence `docs/validation/KillerHD/`. No gameplay Play mode or persisted settings. Owner visual review in game remains.

Validation:75alpha/bounds/80rectangles/ZIPCRC/sourcehashes offlinepassed; compile0errors/warnings. Import/Validate/Render abortedNoPlay guard whileownerplaying. Editor GPU/runtime/fade andfinaltextureimport stillpending. Next outsidePlay rundocs/validation/KillerHD scripts andcheck_killer_hd.py. No gameplay/saves controlled.


## 2026-11-27 — Tyrant HD integration in progress
# Tyrant HD — Redesigned

Species43 (0x2B). Native `.tools/extracted_assets/rom_monster_sprites/43_Tyrant.png/.json`:96px cells,origin33/51,bank24014848,814 omitted shared parts. Classic retail `Monsters/RetailActions/monster_2b.png` preserved. Retail actions idle0/walk5/attack15/magic45(body20)/sleep25.

75 complete HD poses:25idle/walk,15attack,10casting,15sleep,10recoil. Five source views plus3mirrors give8directions/7actions. Native idle0/1/2 etc alias neutral0/3/6/9/12 with weighted ticks8/10/12/8 retained; allfour walkphases and8entrywalktiming retained. Attack36/37/38 etc native2/2/6/2 ticks retained. Casting two22tickstages, sleep14tickbreathing and recoil4tickstages are authored completebody reconstructions, not newly extracted ROM animations. Generated frontal recoil701 facedbackwards and uses correct frontalneutral0. Original squat redquadruped/hugegoldhorns/olivesegmentedscorpiontail retained.

One enemy sheet,3 masks and4 nativeCLUT LUTs: redbody10..14,goldhorn2..5,olivefeet/tail6..9. Atlas3840x3072,384pxcells,288PPU,80rectangles(75poses+5unusedpadding). Nativeboundingboxes and retailpivots drive registration. Art only under `Resources/Reimagined/Monsters/HD/Tyrant`; species43 lookup in `MonsterTurnSpriteView.Reimagined.cs` enables via AssetMode. Original prefab/collider/AI/status/default16tickfade unchanged.

Built-in imagegen created anatomy; Python slices/aligns/resizes/packs and produces masks/LUTs. Tools `prepare_tyrant_hd.py`, `install_tyrant_hd.py`, `check_tyrant_hd.py`; reference/raw/exactprompts/75individuals/GIF/atlasJSON/ZIP in `ArtExperiments/TyrantHD/FullSheet-v1/`. Editor evidence `docs/validation/TyrantHD/`. No gameplay Play mode or persisted settings used. Owner visual review in game remains.

Validation:75alpha/bounds/80rectangles/ZIPCRC/sourcehashes offlinepassed;compile0errors/warnings. Import blockedNoPlay ownerplaying;finaltextureimport/runtime/GPU/fade remainpending. NextoutsidePlay rundocs/validation/TyrantHD scripts andcheck_tyrant_hd.py. No gameplay/saves controlled.


## 2026-11-27 — Barong HD integration in progress
# Barong HD — Redesigned

Species31 (0x1F). Native `.tools/extracted_assets/rom_monster_sprites/31_Barong.png/.json`:96px cells,origin36/52,bank22958080,316 omitted shared parts. Classic `Monsters/RetailActions/monster_1f.png` preserved. Retaildefinition idle0/walk5/attack15/magic40/sleep20. Native idle4poses and walk4phases retained with full weighted sequences. Attack2/2/6/2 native timing retained in three regenerated complete bodies. Source-map records every pose/timing.

100 atlas poses:25idle(includes5unusedneutrals),25walk(includes5unusedneutrals),15attack,10authoredcasting,15authoredsleep,10authoredrecoil.5nativeviews+3mirrors,8directions/7actions. Sleep/casting/recoil are artistic reconstructions based on original body, not newly extracted ROM animations. Generated sleep rows2/3 reopened eyes; replaced with the matching first closed-eye row. Strong recoil added extra forelimbs and uses matching first recoil pose. Those curated repeats are explicit;100atlasposes are not100unique drawings.

Goldornatelionmask/greeneyes/redmuzzlecrestpaws/purplelayeredmane/darkhiddenbody retained. Maskregions:purple11..15,gold2..6,red7..10; greeneyes andivoryfangs kept. Deep torso shadows belowbrightness55 retained to avoid lifted red blocks.4nativeLUTs fromoneenemy sheet. Atlas3840x3840/100rectangles/384pxcells/288PPU. Originalboundingboxes/retailpivots drive registration. Only `Resources/Reimagined/Monsters/HD/Barong` and species31 lookup in `MonsterTurnSpriteView.Reimagined.cs` enable viaAssetMode. Classic/prefab/collider/AI/itemexchange/status/default16tickfade unchanged.

Built-in imagegen creates anatomy; Python slices/aligns/resizes/packs and makes masks/LUTs. Tools `prepare_barong_hd.py`, `install_barong_hd.py`, `check_barong_hd.py`; references/raws/exactprompts/100individuals/GIF/atlasJSON/ZIP in `ArtExperiments/BarongHD/FullSheet-v1/`. Editor evidence `docs/validation/BarongHD/`. No gameplayPlay or persistedsettings used; owner visual review in game remains.

Validation:100alpha/bounds/rectangles/ZIPCRC/sourcehashes offlinepassed;compile0errors/warnings. Import abortedNoPlay ownerplaying; finaltextureimport/runtime/GPU/fade remainpending. NextoutsidePlay rundocs/validation/BarongHD scripts andcheck_barong_hd.py. No gameplay/saves controlled.



## 2026-11-27 — Battnel HD Reimagined (Codex)
Imagegen100bodyposes,5sourceviews+3mirrors,7states; installed only Resources/Reimagined/Monsters/HD/Battnel and lookup13. Native species13 bank0x1462000;idle6phase/staticwalk/attack40/magic45 timing retained. Fragmented command bodies reconstructed; hit/collapse/sleep authored, rear sleep curated closed-eye; not claimed original art. CLUT blue2..7/orange8..11/magenta12..14 mask and4LUTs. Classic/prefab/collider/AI preserved. Editor import/896weighted/56actions/8facings/4modes/4palettes/frog/16defeat ticks/6GPU passed without Play. Anchor identical; GPU bounds within1px; compile/currentConsole0errors. Art/prompts/GIF/ZIP ArtExperiments/BattnelHD/FullSheet-v1;tools/install_battnel_hd.py/check_battnel_hd.py;docs/validation/BattnelHD;docs/Sprites.md. Owner visual review in-game remains.


## 2026-11-27 — Nyuel HD with and without jockey (Codex)
Two sheets imagegen75poses/80rectangles each,7states8facings,3maskregions/4nativeLUTs. Native14 bank0x1477000; mounted0..4/bare5..9 and pairedwalking referenced. MonsterTurnSpriteView.Reimagined lookup14 selects NyuelMounted unless native NyuelIndexed racing atlas, then Nyuel bare, preserving separate Koh/jockey in races. Default Classic and original assets/gameplay/colliders/AI/fade untouched. Walk/attack/cast timings retained; complete sleep/recoil/collapse authored. Idle directional cels curated instead of mixing views as phases. User requested visible eyes then refined to black strokes only: final6raw *-lines.png, no white eyes installed. Rider fixed palette mask is coarse approximation, documented. Editor both896weighted/56actions/8facings/4modes/4palettes/frogguards,4form switches,32defeat ticks,12GPU passed without Play;nativeanchor0.09375both,Classic/HDwithin1px. Compile/currentConsole0errors.150alpha/bounds,160rectangles,384entries,originalSHA/bothZIPCRC passed. tools/install_nyuel_hd.py/check_nyuel_hd.py;ArtExperiments/NyuelHD/FullSheet-v1;docs/validation/NyuelHD;docs/Sprites.md. Owner visual review in-game remains.


## 2026-11-27 — Dreamin HD Reimagined (Codex)
75imagegenposes/80rectangles,5views+3mirrors,7states,enemyorangegoldCLUT8..13mask/4nativeLUTs. Source species26 bank0x1579800. Native3phaseidle/4entrywalk timing retained;attack25/magic30 durations mapped to reconstructed completebodyposes; authoredsleep/recoil/collapse documented. Nativefireorb command graphics not baked into HDbody. Lookup26 added to MonsterTurnSpriteView.Reimagined only;Classic/prefab/AI/sleepabilities/collider/SFX/fade unchanged. Editor896weighted/56actions/8facings/4modes/4palettes/frog/16fade/6GPU passed,noPlay. Nativeanchor0.109375 identical,Classicwithin1px;compile/currentConsole0errors0warnings;75alpha/bounds/272entries/originalSHA/ZIPCRC passed. Art ArtExperiments/DreaminHD/FullSheet-v1,tools/install_dreamin_hd.py/check_dreamin_hd.py,docs/validation/DreaminHD,docs/Sprites.md. Ownerreviewingame.


## 2026-11-29 — Takopoo HD Reimagined (Codex, needs Editor test)
9imagegenposes aligned to native arcade frames (TOWN.BIN idle0x800F7968/reaction0x800F79E8). Installed1536x1536/512cells/192PPU onlyResources/Reimagined/Town/Minigames/TakopooOriginal. Nativeclips60ticktiming/scale/origins retained;originalSHA unchanged. ArcadeOriginalSpriteView optionalPPU24fallback, modeChanged/re-enable reload preserves ink/reaction/time, reusesrenderer and releasesoldsprites. Soilclawfallback maintained by design butruntime test pending. Texture-only import passed1536x1536;compile0errors;9alpha/bounds/nativeclip/ZIPCRC/hash checks passed. Validate.cs abortedNoPlay twice while ownerplays; no gameplay/saves driven. OutsidePlay rundocs/validation/TakopooHD/Validate.cs, inspectGPU/Console,check_takopoo_hd.py,update docs/complete. tools/install_takopoo_hd.py/check_takopoo_hd.py;ArtExperiments/TakopooHD;docs/Sprites.md. FrogHD separately paused with exactnextstepinHANDOFF.


## 2026-11-29 — Three Troll HD sheets corrected (Codex)
User attachments exec-6daed875/15052474/f5f30886 regenerated with builtin imagegen. Sword action sheet duplicatehands corrected; bow action/walk sheets replaced with recognizable compact crossbows. Three5x5transparent sheets/75cells verified with existing splitter, visual anatomy/prop review;ZIPCRC passed. Saved ArtExperiments/TrollHD/Corrections-v2 with PROMPTS/README/validation/ZIP. Delivery is replacement art for the attached3sheets;runtime atlases not repacked or changed. Unitycompile up-to-date0errors.


## 2026-11-29 — Kewne HD: smaller scale and sheet alignment

tools/normalize_kewne_hd.py applies a uniform reduction using the head as reference on the smallest locomotion poses of each view, without enlarging frames. It records head x256 and feet y440 across 100 poses; it re-exports 7 actions, 8 directions and 272 cells. Four rear poses that were incorrectly frontal/side were replaced with existing rear phases. Art in ArtExperiments/KewneSpriteHD/FullSheet-v2-aligned, with PNGs, GIFs, JSON, contact sheet and ZIP. Sources preserved by SHA256; 100 bounds/contacts/scales, ZIP CRC, compilation and current Console without errors passed. Visual preview reviewed; the drawing/direction limitations of the earlier special actions remain. Runtime not replaced in this sheet delivery. CODE_INDEX regenerated.


## 2026-11-29 — Ashra HD integrated only in Redesigned

Generated75poses with imagegen from extracted11_Ashra, bank0x1437000/cells128/origin33,99. Installed atlas3840x3072/80rectangles/288PPU, JSON7actions8directions and RGBmask/4nativeLUTs; lookup11 in MonsterTurnSpriteView.Reimagined.cs. The source omits964shared parts; special actions andHDviews are artistic reconstructions, not a new extraction. Idle/walk keep8commands and native weights; gameplay remains the owner of the durations. Classic/prefab/AI/colliders/status and native fade16ticks preserved.

tools/install_ashra_hd.py and check_ashra_hd.py; docs/Sprites.md; ArtExperiments/AshraHD/FullSheet-v1 withsources/prompts/75PNGs/GIF/ZIP/JSON. Separate palettes red/ivory1..5,gold6..9,violet10..12. Asset import passed3840x3072/12mips/uncompressed/notreadable. Initial Editor query hit a timeout30s; ready/compilation status confirmed; the import and the remaining evals completed afterwards. User releasedEditor: Validate896weighted/56action-directions/8LateUpdate/4modes/4palettes/guards/anchor passed; Render6GPU/Classic-HD within1px/damageflash; Defeat16ticksfade passed. Offline75alpha/80rects/256sequenceentries/ticks/originalhashes/ZIPCRC passed; compile andcurrentConsole0errors0warnings. NoPlay/save. Index regenerated. Final in-game visual review by the user.


## 2026-11-29 — Killer HD: import and validation completed

The atlas and lookup40 were already installed; what was left was to finish the import/tests previously blocked by Play. Executed docs/validation/KillerHD/Import.cs,Validate.cs,Render.cs,Defeat.cs outsidePlay:3840x3072/12mips,896weighted/56action-directions/8LateUpdate/4modes/4palettes/guards/grounded and6GPU passed. BoundsClassic[76,58,182,191],HD[76,58,181,191],difference<=1px. Fadeoriginal16ticks preservedHD. tools/check_killer_hd.py passed75poses/80rects/194entries/ZIPCRC;compile/currentConsole0errors0warnings. No new drawing or gameplay/prefab change was needed; Classic preserved. HANDOFF pending itemKiller removed.


## 2026-11-29 — Troll sword: three hand/prop corrections

User identified r2c3/r3c3 with forward hand disconnected from sword behind head and r5c2 holding sword on wrong side. Built-in imagegen edit saved separately as ArtExperiments/TrollHD/Corrections-v3/TrollSword-actions-HD-v3.png with README,prompt,validation. Two forward hands now grip blade handle, old rear weapon removed; rear r5c2 sword is anatomicalRIGHT/viewerRIGHT.25alpha/nonclipping cells passed and grips visually reviewed; original image preserved. Other art may be resampled by imagegen. No runtime integration requested/performed. Compile/currentConsole0errors.


## 2026-11-29 — Beldo HD Redesigned only

Authenticated bankDUNGEON0x904800/CLUT+0x2F000 exported648poses/159anim/96px/origin47,57 in ArtExperiments/BeldoHD/FullSheet-v1/56_Beldo. Body references and the Accepted portrait guide75cels imagegen;7states8directions/3840x3072/80rects/288PPU. The art and actions areHDreconstructions; weights from96..100/104..108/112..116 preserved,no new extracted effect. Species56RGB hasnoCLUTcatalog:no inventedLUT/mask/elementrecolor.

Lookup56 inMonsterTurnSpriteView.Reimagined;new InitializeReimaginedPresentation loadstheoverlaywithoutrebuildingClassic early. SpawnActor56calls it explicitly (includeInactive) becauseMonsterPalettes.Apply returnsearly formissingCLUT. The first SetPalette call onthenativeprefab failedBuildFrames with0columns;atestactualSpawn captured it; theoverlayAPI was fixed and4repeatedchecks passed. Both boss40F/vision31F usetheroute,prefabClassicunchanged;dialogues/rescuestrikeremoval/AI/colliders/fade16ticks preserved.

docs/validation/BeldoHD Import3840x3072/12mips,Validate896weighted/56actions/8LateUpdate/4modes/4paletteenum RGBidentical/guards/anchor,Render6GPU/Classic-HD<=1px/flash,Defeat16ticks,Prefab6checks andSpawn4checks passed outsidePlay. TheControllerhost was neveractivated,nostartsave/PlayerPrefs. Offlinecheck75alpha/80rects/312entries/nativeweights/hashes/ZIPCRC passed. Compile/Console0errors,1preexistingUAC0005 PipelineDisconnectedResponseTests108. tools/install_beldo_hd.py/check_beldo_hd.py,docs/Sprites.md,PROMPTS/README/GIF/ZIP. Index updated;graph updated incrementallycode-only (29583nodes/86957edges),with.graphifyignoreexcludingLibrary/Temp/Obj/Builds/Logs.


## 2026-11-29 — Golem HD Redesigned only

Generated75celsimagegen guidedby44_Golem native,bank0x16fc800/96px/origin33,68/229sharedpartsomitted. Atlas3840x3072/80rects/288PPU/7states8directions;lookup44HDonly. Nativeweights idle0/walk5/attack15/magic50/sleep10retained; complete poses/in-between poses are artistic reconstruction. FonteClassic/prefab/colliders/AI/combat and16tickfade preserved. The current C# usesgenericattack/cast;the extended decomp selectorpunch was not anewscope.

Maskbronzeindices1..6+12combined (12midtoneapproximated by theHDmaterial),4nativeLUTs;blackjoints remainneutral. LUTendepsblack/whiteoutsideoriginalrangeavoidflatshadows/highlights, keeping theoriginalknots. tools/install_golem_hd.py/check_golem_hd.py,docs/Sprites.md,ArtExperiments/GolemHD/FullSheet-v1raws/75frames/GIF/ZIP/prompts/JSON. Import3840x3072/12mips andEditor896weighted/56actions/8LateUpdate/4mode/4palettes/guards/anchor/6GPU/16fade passed,Classic-HD<=1px. Offline75alpha/80rects/400entries/nativeweights/hashsource/ZIPCRCpassed;compile/currentConsole0errors0warnings. NoPlay/saves;indexupdated. User toreview the visuals in game.


## 2026-11-29 — Hikewne HD Redesigned only

75celsimagegen guidedby01_Hikewne native/bank0x1360000/96px/origin43,60/754sharedpartsomitted. Atlas3840x3072/80rects/288PPU/7states8directions;lookup1 intheHDoverlay. Nativeidle4/2/6/8 andwalk2/4/6/8 and sleep4weightsretained;originalattack/magiccontain1pose/2ticks,HDcontinuity authored explicitly. Four identical64entrynativeCLUTs asserted,fixedRGBcolors with noinventedmask/LUT. Classic/prefab/AI/combat/status/collider/16tickfadeunchanged.

tools/install_hikewne_hd.py/check_hikewne_hd.py,docs/Sprites.md,ArtExperiments/HikewneHD/FullSheet-v1 sources/75PNGs/GIF/ZIP/prompts/JSON. Import3840x3072/12mips andEditor896weighted/56actions/8LateUpdate/4modes/4identicalpalettes/guards/anchor/6GPU/16fade passed. Width2%calibrationClassic-HD<=1px. Offline75alpha/80rects/184entries/sourceSHA/ZIPCRCpassed;compile/currentConsole0errors0warnings. NoPlay/saves. Index updated;user toreview the visuals in game.


## 2026-11-29 — Ifrit HD Redesigned

75posesimagegen referenced05_Ifrit/bank0x13b6000/96px/origin48,59;packed3840x3072/80rects/288PPU/7states8directions. Lookup5onlyHD;Classic/prefab/AI/combat/collider/SFX/fade16ticks unchanged. Nativeidle/walk/sleep/magicweights retained;partialattack continuityHDauthored. RGBmaskred10..15/gold8,9,10,4 materialapproximation,4nativeLUTs/black-whiteendextension;neutralblack/silver/white preserved. Transparentalpha verifiedcomposite;toolinlinebrownwasRGBintransparentpixels. Extraalternativegenerationdiscarded. tools/install_ifrit_hd.py/check_ifrit_hd.py;docs/Sprites.md;artprompts/raws/75PNGs/GIF/ZIP/metadata. EditorImport3840x3072/12mips,896weighted/56actions/8LateUpdate/4modes/4palettes/guards/anchor/6GPU/16fadepassed,Classicwithin1px. Offline75alpha/80rects/259entries/nativeweights/hash/ZIPCRCpassed;compile/currentConsole0errors0warnings. NoPlay/saves. Indexregenerated.


## 2026-11-30 — Kraken HD Redesigned only (Codex)

Generated75HD poses with imagegen using native species33/bank0x1610000,96px cells/origin30,54. Installed80rects/7actions/8directions via existing AssetMode HD lookup33. tools/install_kraken_hd.py and check_kraken_hd.py; ArtExperiments/KrakenHD/FullSheet-v1; docs/Sprites.md. Native idle/attack/magic/sleep weights preserved, native walk stages subdivided without changing total duration. Special poses reconstructed rather than extracted; shared VRAM effects not reinvented. Three native palette families2..7/8..11/12..15; cyan jewel uses blue family as documented approximation. No Classic/AI/collision/gameplay changes.

Editor docs/validation/KrakenHD import/896weighted/56actions/8facings/4modes/4palettes/6GPU/20Hop ticks passed without Play or saves. Bounds Classic<=1px; native hop drift/no sinking retained. Offline75alpha/80rects/224entries/timings/hashes/ZIPCRC passed. Compile/currentConsole0errors0warnings. Owner visual review in game remains; no implementation pending.


## 2026-11-30 — Maximum HD Redesigned only (Codex)

Generated75poses with imagegen from extracted species45/bank0x1712000,112px cells/origin45,81. Installed80rectangles/7actions/8directions via existing AssetMode lookup45. tools/install_maximum_hd.py, check_maximum_hd.py; ArtExperiments/MaximumHD/FullSheet-v1; docs/Sprites.md; docs/validation/MaximumHD. Idle0/walk5/attack15/sleep10 native weights retained; shared magic45 effect has reconstructed HD body20 casting cycle. Explicit claw strike/follow-through/casting/sleep/recoil, head-size and horizontal registration; no claimed HD extraction. Three native ramps1..6/8..11/12..15; tiny green eye fourth family remains fixed approximation. Classic/AI/collision/combat/default16tickfade unchanged.

Editor import/896weighted/56actions/8facings/4modes/4palettes/6GPU/16fade passed without Play or saves. Bounds Classic<=1px and native anchor; offline75alpha/80rectangles/256entries/native timing/hashes/ZIPCRC passed. Compile/current Console0errors0warnings. Owner visual review in game remains; implementation complete.


## 2026-11-30 — Tower Nyuel without jockey (Codex)

MonsterTurnSpriteView.Reimagined.cs default species14 now selects Nyuel (bare); removed atlas-name conditional choosing NyuelMounted for tower source. Existing mounted artwork retained; race still renders its independent riders. Classic assets unchanged. Updated docs/validation/NyuelHD/Forms.cs,Validate.cs,Defeat.cs and docs/Sprites.md. Editor4source/mode form checks,896weighted/56action-directions/8facings/4modes/4palettes/native anchor/16fade passed outside Play. Compile0errors0warnings/current Console0errors. No save writes.


## 2026-11-30 — Golem HD reconfirmed (Codex)

Repeated request already implemented. Confirmed species44 HD lookup and existing75poses/8directions/4palettes. Re-ran offline75alpha/80rects/400entries/nativeweights/hashes/ZIPCRC and Editor896weighted/56actions/8facings/4modes/4palettes/nativeanchor guards successfully. Existing artwork retained; no regeneration or gameplay change.


## 2026-11-30 — Naplass HD Redesigned only (Codex)

Generated75imagegen poses from native species37/bank0x1666000/112px cells/origin45,76. Installed80rectangles/7actions/8directions and lookup37. Three palette families gold2..5/ochre6,7,8,9,12/pink10,11,13;4native LUTs with HD value endpoints. Native idle0/walk5/attack15/magic30/sleep25 command weights retained; HD body/in-betweens/neck-strike/sleep/recoil authored rather than extracted. Per-row walk/cast crest registration prevents folded neck from shrinking body;1.5%height calibration matches Classic. Narcolepsy/status/gameplay/collision/Classic/default16fade unchanged.

tools/install_naplass_hd.py/check_naplass_hd.py, docs/Sprites.md, ArtExperiments/NaplassHD/FullSheet-v1, docs/validation/NaplassHD. Import passed while owner Play; guarded object checks waited until user exited. Then896weighted/56actions/8facings/4modes/4palettes/6GPU/16fade passed without Play/save writes,Classic<=1px. Offline75alpha/80rectangles/200entries/nativeweights/sourcehash/ZIPCRC passed. Compile0errors0warnings/currentConsole0errors,3existing warnings. Owner visual review in game remains.


## 2026-11-30 — Tyrant HD integration completed (Codex)

Existing species43 HD75poses/80rects/7states8directions/4palettes imported and validated. Import3840x3072/12mips,896weighted/56actions/8facings/4modes/4palettes/nativeanchor/6GPU/16fade passed,Classic<=1px. Offline75alpha/200entries/ZIPCRC passed. Updated docs/validation/TyrantHD/Validate.cs and Render.cs, new PaletteCache.cs. MonsterPalettes.Recolor now rejects destroyed cached Unity textures and replaces stale entries through indexer; explicit destroy/rebuild/reuse test passed. No artwork regeneration or gameplay changes. docs/Sprites.md and HANDOFF pending item closed; no Play/save writes. Compilation0errors0warnings. Owner visual review in game remains.


## 2026-11-30 — Saber HD Redesigned only (Codex)

Generated75imagegen poses using native species9/bank0x140c000,96px cells/origin34,55. Installed80rects/7actions/8directions via lookup9. Indigo2..6/teal7..13 masks and4nativeLUTs; black/ivory/orange details fixed. Native idle0/walk5/attack15/magic45/sleep25 command weights retained, complete HD motion/specials reconstructed. Largest connected teal region registers head/shoulder scale excluding raised wrists;2.5%height calibration matches Classic within1px. Gameplay/wall-break ability/prefab/collision/AI/default16fade and Classic preserved.

tools/install_saber_hd.py/check_saber_hd.py, docs/Sprites.md, ArtExperiments/SaberHD/FullSheet-v1, docs/validation/SaberHD. Import3840x3072/12mips/896weighted/56actions/8facings/4modes/4palettes/nativeanchor/6GPU/16fade passed outsidePlay. Offline75alpha/80rects/216entries/nativeweights/sourcehash/ZIPCRC passed. Compilation0errors0warnings. Owner visual review in game remains. No Play/save writes.


## 2026-11-30 — Snowman HD Redesigned only (Codex)

Generated75imagegen poses from native species10/bank0x1421800,96px cells/origin36,41. Installed80rects/7states/8directions,lookup10. Native spherical teal horned body, indigo arms, tiny feet, pale patches reconstructed; no conventional white snowman additions. Indigo2..6/teal7..14 masks/4nativeLUTs, pale details fixed where neutral. Native single-frame idle0 retained; walk5/attack15/magic45/sleep25 weights retained; shared-effects/body40 references and complete HD specials authored. Classic/prefab/AI/wall-break/status/collision/combat/default16fade preserved.

tools/install_snowman_hd.py/check_snowman_hd.py; docs/Sprites.md; ArtExperiments/SnowmanHD/FullSheet-v1; docs/validation/SnowmanHD. Import3840x3072/12mips/896weighted/56actions/8facings/4modes/4palettes/nativeanchor/6GPU/16fade passed outside Play. Classic<=1px. Offline75alpha/80rects/200entries/nativeweights/sourcehash/ZIPCRC passed. Compile/currentConsole0errors0warnings. No Play/save writes. Owner visual review in game remains.

## Stealth HD Redesigned (2026-11-30)
Art imagegen75poses/80rects,lookup35 Reimaginedonly. Bank0x163b000,2ramps4LUTs, native weights and blindness/AI preserved. HDspecials reconstructed. Editor896weighted/56actions/8facings/4modes/4palettes/6GPU/16fade passed,Classic<=1px. Offline75alpha/160entries/hash/ZIPCRC passed. docs/Sprites.md,docs/validation/StealthHD. NoPlay;visual review in game by the user.

## Weadog HD Redesigned (2026-11-30)
Imagegen75poses/80rectangles/7states8directions,atlas3840x3072/288PPU,lookup34 Reimaginedonly. Bank0x1625800/96px/origin45,68;native rear-to-front directions remapped4-d. Positive weights idle0/walk5/attack15/magic40/sleep10 preserved;commands with0ticks did not become intervals. HDspecials reconstructed,not extracted. One mauve mask and4nativeLUTs;indices1,2,4,5,6,8,10..15,19..21,23;cyan18 excluded. RGBmask artistic approximation. Head normalized by the upper30%bandwithout arms;width+1.5%calibrated onGPU. Physical attack+MP drain/AI/colliders/Classic/fade16unchanged. Editorimport/896weighted/56actions/8facings/4modes/4palettes/6GPU/16fade passed;Classic<=1px. Offline75alpha/80rects/256entries/hashes/ZIPCRC passed. Current compile andConsole0errors0warnings;noplaysaves. tools/install_weadog_hd.py/check_weadog_hd.py,docs/validation/WeadogHD,ArtExperiments/WeadogHD/FullSheet-v1,docs/Sprites.md. Visual review in game by the user.

## Volcano HD Redesigned (2026-11-30)
Imagegen75poses/80rectangles/7states8directions,atlas3840x3072/288PPU,lookup28 Reimaginedonly. Bank0x15a4800/96px/origin37,53;idle0/sleep25static,walk5/attack30/magic50weights preserved. HDspecials reconstructed,magic_body15native composited. Two masks shell1..6/blue12..15 and4nativeLUTs;RGBsegmentation artistic. The side orange component isolates the shell from the beak;height+2%calibrated onGPU. Classic/AI/obstacles/colliders/combat/SFX/fade16unchanged. Import/896weighted/56actions/8facings/4modes/4palettes/6GPU/16fade passed,Classic<=1px/identical anchor. Offline75alpha/80rects/272entries/hash/ZIPCRC passed;compile/currentConsole0errors0warnings. NoPlay/saves. tools/install_volcano_hd.py/check_volcano_hd.py,docs/validation/VolcanoHD,ArtExperiments/VolcanoHD/FullSheet-v1,docs/Sprites.md. User toreview in game.

## U-Boat HD Redesigned (2026-11-30)
Imagegen75poses/80rectangles/7states8directions,atlas3840x3072/288PPU,lookup24 Reimaginedonly. Bank0x154e800/96px/origin48,62;idle0/walk0/attack35/magic65/sleep70weights preserved. HDspecials reconstructed,not extracted. Two masks jaw2..7/hull8..15 and4nativeLUTs;RGBsegmentation artistic. Measurement by21pxerosion only in the calculation mask excludes narrow partsanddoes not modify the art;hull diameter andcenter normalized. Classic/AI/SelfiChase/combat/colliders/SFX/fade16unchanged. Editorimport/896weighted/56actions/8facings/4modes/4palettes/6GPU/16fade passed,Classic<=1px. Offline75alpha/80rects/400entries/hash/ZIPCRC passed;compile/currentConsole0errors0warnings. The validator usesKewne2as the species withoutgenericHD (dedicatedview),because24now hasHD. NoPlay/saves. tools/install_uboat_hd.py/check_uboat_hd.py,docs/validation/UBoatHD,ArtExperiments/UBoatHD/FullSheet-v1,docs/Sprites.md. Review in game by the user.

## Nico HD Redesigned (2026-11-30)
Imagegen art48poses of the townNico based on theRetail/niko.png/json and the details of theHDportrait. SourceF_act_niko slot11,TOWN.BINinitializer0x4c07c,tables0x800d6568/6570,packages6/1. OverlayResources/Reimagined/Town/Residents/Retail/niko3072x2304/384cells/160PPU,originalpivot/grounding24. Same48IDs,12clips4directions and100%ticks/loops;HDspecialsreconstructed. Hairgreenregistration/crouchmarginfit andalphacleanup32/255;imagegenremoved the initial graybackground. RetailTownResidentSpriteView is now partial,PPUscaleoptional(default1),safepro-editorcleanup;new partial.Reimagined listens forAssetMode onnikoonly,preserves clip/ticks/facing/moving/seated/material/MPB and reusesrenderer. RetailResidentBanks preservesTrilinearforHDnikoonly. No newUpdate/LateUpdate allocations. YoungNico/pool/portraits/quests/AI/colliderspreserved. Editorimport3072x2304/12mips/384weighted/12clips/4directions/4modes+state+sameRenderer/2legacyguards(NicoDad,pool)/ApplyBankreal+idempotent+oldmodularremoved/8GPU≤2px passed;offline48alpha/nativeclipsticks/hashes/ZIPCRC passed. Compile/currentConsole0errors0warnings. The initialimportCLIexceeded thetimeout,Editorready/re-executionconfirmed it. Graphifyupdated. tools/install_nico_hd.py/check_nico_hd.py,docs/validation/NicoHD,ArtExperiments/NicoHD/FullSheet-v1,docs/Sprites.md. NoPlay/saves;usertoreviewthe visuals in game.

## Selfi HD Redesigned (2026-11-30)
Town/towerSelfi uses selfy_equipped;overlayReimagined3072x2304/384cells/106.6667PPU,scale4from96,nativepivot/ground16. SourceDUNGEONresource50/bank0x177d800,idle33/walk18,tools/build_selfi_equipped.py. Imagegen36uniqueposes across48original IDs (repeated side),2clips4directions/ticks30Hz preserved. Purplehat/goldband/bluehair/staffwith crescent1orb;detailled clothing from the Acceptedportrait. The extraglobewas removed fromtheidle and8separate sideposes were generated for the correctedwalk. Pythonalpha32/slicing/hatregistration/pivots/packing;author art,not extractedinHD. PartialRetailTownResidentSpriteView.Reimagined generalized for the exact namesniko/selfy_equipped;PPUoptionalalready existing,reloadpreservesstate/material/MPB/facing/samerenderer;RetailResidentBankspreservesTrilinearHDfor these two. Pool/civilianSelfi/portraits/dialogues/quest/AI/music/colliderspreserved. Import/64weighted/4modes/3legacyguards/ApplyBankreal+idempotence/8GPU<=1px passed;Nicoregression384weighted/4modes/2guards passed. Offline48alpha/atlas/clips/ticks/hashes/ZIPCRC passed;compile/currentConsole0errors0warnings. Graphifyupdated. NoPlay/saves;usertoreviewin game. tools/install_selfi_hd.py/check_selfi_hd.py,docs/validation/SelfiHD,ArtExperiments/SelfiHD/FullSheet-v1,docs/Sprites.md.

## Patty HD Redesigned (2026-11-30)
Imagegen art36poses ofPatty for the paty bank,sourceF_act_paty slot8,TOWN.BINinitializer0x4d95c,tables0x800d6988/6990,packages6/1. OverlayResources/Reimagined/Town/Residents/Retail/paty3456x2160/432cells/160PPU,content384nominalscale6with24pxmargins,pivot recalculatedbythe margin/ground30 keepingthenativeanchor. Paddingwas needed for the thin hair tip thatreached the edgeoftheoriginalcel;frontal height+1%onGPU. Same36IDs/12clips4directions/ticks60Hz/loops;gestures reconstructed guidedbythe poses,clothing/hair details from the Acceptedportrait. Pythonalpha32/slicing/pinkhairregistration/nativebounce/paddingpacking;imagegen draws. HasHdResidentArt adds the exact paty,reusingtheNico/Selfiinfrastructure/reloadpreservingstate/renderer. Without altering the service/procedural plates/quests/AI/dialogues/music/colliders/portraits/pool. Editorimport/384weighted/4modes/2guards/ApplyBankreal+idempotence/8GPU<=1px/serve walk→idleHD passed;Nico384weighted andSelfi64weightedregressions passed. Offline36alpha/atlas/clips/ticks/hashes/ZIPCRC;compile/currentConsole0errors0warnings. Graphifyupdated. tools/install_patty_hd.py/check_patty_hd.py,docs/validation/PattyHD,ArtExperiments/PattyHD/FullSheet-v1,docs/Sprites.md. NoPlay/saves;usertocheckthe visuals in game.

## 2026-11-30 — Vivian, Fur, Cherrl, Mia and Ghosh HD

- Imagegen created 186 HD poses based on the native retail banks: Vivian36, Fur30, Cherrl39, Mia36, Ghosh45. Authored art interpreted from the sprites, not HD extraction. The full sheets, sources, hashes, alignment, individual PNGs, GIFs and ZIPs live in ArtExperiments/<Nome>HD/FullSheet-v1.
- PNG/JSON in Resources/Reimagined/Town/Residents/Retail, the RetailTownResidentSpriteView.Reimagined allowlist was widened. Classic intact; same IDs/12clips per bank/ticks/loops and ground anchor. Cells432 with margin24 and PPU160. Ghosh keeps8directions, including diagonals and native mirrors; the others4directions. The tower's SpawnVisitor already uses Apply Ghosh; the shared retail route covers the town and the scenes. Portraits and the separate pool outfits preserved.
- tools/install_vivian_hd.py and install_remaining_residents_hd.py package the art; the split of install_patty_hd gained an optional count for the last incomplete row without changing existing calls. tools/check_remaining_residents_hd.py verifies the atlas, alpha, hashes, clips and Editor evidence.
- Import of the5atlas passed; 2304 weighted selections,20mode switches preserving time/clip/material/MPB/seated/renderer,10guards and5realApplyBank/idempotent routes passed.48GPUrenders Classic/HD with maximum error2px. Nico/Selfi/Patty regression passed. Offline186poses/alpha/bounds/hash/ZIPCRC passed. Current compilation and Console0errors0warnings, no Play/PlayerPrefs. The appearance in the match was not tested. docs/Sprites.md and docs/validation/<Nome>HD contain details.

## Cherrl with shawl / Chappy / recovery — 2026-11-30

Completed the previously omitted alternate banks: cheril_window21poses (shawl), cheril_bed21poses (holding gray Chappy rabbit plush), cheril_recovery25poses. Native TOWN.BIN initializers0x48964/0x489ac/0x489fc and tables0x800d55a0/55a8,55e8/55f0,5624/562c retained in the JSON source metadata. Authored HD artwork from native references, same identity as the approved hat version.

Each bank is loaded only via the Reimagined retail allowlist. Existing CherrlWindow and CherrlWalk scene bank switches are unchanged.67poses/36nativeclips/4directions;432pxcells/6xPPU/native ground anchors. Sources, frames, PNG/JSON/GIF/ZIP, provenance and validation: ArtExperiments/CherrlShawlHD, CherrlChappyHD, CherrlRecoveryHD. Native reference grids: ArtExperiments/CherrlHD/Variants-v1. tools/install_cherrl_hd_variants.py and check_cherrl_hd_variants.py reproduce packing/checks.

Validation:3imports,1152weighted selections,12style switches,6legacy guards,3actualApplyBank/idempotence,24GPUrenders(max2px Classic/HD bounds),14cross-bank transitions in both styles without duplicate renderers; alpha/nativehash/ZIPCRC passed. Compilation0errors0warnings,currentConsole0errors0warnings. Historical UnityConnect token exchange service exceptions occurred outside this code; no new game errors. No Play Mode/saved game test.

## 2026-11-30 — HD monster coverage audit

Regular cast45 + Frog/Beldo covered by51validatlas pairs and HDroutes; Takopoo separate. Still to create theSoilclawarcade; integrate the newKewnev2/Trollv2-v3 corrections; validateKid/Dragon/Barong/Frog/Takopoo in theEditor. See docs/Monsters-Familiars.md and docs/validation/MonsterHDCoverage/audit.json. Static audit,noruntime/art changes,andnoPlay. The old HANDOFF palettes item is outdated; the current generic route and48x4LUTs exist.

## 2026-11-30 — Guy, Wreath and Weedy HD

Imagegen created129poses:Guy60(8directions),Wreath24(8nativdirections with repeated pointers),Weedy45(4directions). References: the extracted retail atlas and the Acceptedportraits. Newsheets andJSON underResources/Reimagined/Town/Residents/Retail/gy,rees,wedy,allowlistRetailTownResidentSpriteView.Reimagined;Classic and portraitsintact. SourceGuyregister0x49940/state0x800d5d18/5d20;Wreathinit0x49e8c/tables0x800d600c/6014;Weedyinit0x4fed8/tables0x800d72fc/7304.

12clips perbank/ticks/loops/original IDs preserved,432pxcells withpadding24. Guy source96 scale4PPU106.6667;Wreath/Weedysource64 scale6PPU160. The install_remaining_residents_hd tool gained optional parameters scale/width_scale/height_scale keeping the old defaults; Guy calibrated width+4% andheight+1.5% through theGPUcomparison,keepingthe nativeanchor. tools/install_family_hd.py/check_family_hd.py;ArtExperiments/<Nome>HD/FullSheet-v1(rawPNG,originals,129individuals,GIF,ZIP,prompts,alignment,hashes). Field banks only; the separate prologue stills WreathResting/Newborn remain out of the sheet.

IsolatedEditor:3imports/1920weighted/12modes/6guards/3ApplyBank and idempotence/40GPUrenders<=2px passed. Offline129alpha/bounds/clips/hash/ZIPCRC;compile and currentConsole0errors0warnings. NoPlay/PlayerPrefs. docs/Sprites.md anddocs/validation/<Nome>HD recordtheevidence;the visuals in the match not tested.

## 2026-11-30 — Closing the HD pending items

- Soilclaw created/integrated:10poses/3clips native/512cells/192PPU. The first atlas2560 exceeded the observed import limit2048; the repack1536x2048 keeps512cells and avoids reduction. Import/4stylechanges/ink/time/clip/visualreuse and6GPU<=1px passed;offline10alpha/registration/hash/ZIPCRC. Created install_soilclaw_hd.py/check_soilclaw_hd.py,docs/validation/SoilclawHD,docs/Sprites.md.
- Kewne FullSheet-v2-aligned installed via install_kewne_hd.py:100poses normalized with a technical pivot readjustment perview to preserve the ground anchor of the previous version.243PPU/100rects/actions/ticks kept;896weighted/48action-directions/8facings/4modes/4palettes/3heightattacks/carry/status/town/frog-hide passed;48GPU renders reviewed.
- Troll repack FullSheet-v2-integrated uses sword-actions Corrections-v3 and bow-actions/bow-walk Corrections-v2(crossbows).V1sources and the corrections preserved. install_troll_hd.py installs4sets200poses,masks/LUTs;4480weighted/280actions/40facings/10modes/20palettes/5equipment and24GPU passed. Runtimepixelsof100Kewne+200Troll checked against the corrected cels;actions/ticks equal to the backup. tools/check_hd_completion.py;backup ArtExperiments/HDCompletion/backup.
- Kid/Dragon/Barong/Frog:Import,Validate,Render,Defeat passed;each896weighted/56actions/8facings/4modes/4palettes;GPU<=1px. Fade16ticks preserved(20ticks/hopKid). Offlinealpha/bounds/hash/ZIPCRC passed. Takopoo9frames/4style/ink/clip/leaks andSoilclawHDregression passed;offline passed. TheKid/Dragon/Barong/Troll validators updated the guard for the species withoutHDfrom24/20(nowHD)to55(not supported). No game code changed.
- Compile and currentConsole0errors0warnings;noplay/PlayerPrefs. The CLI/intermediate exceptions of the validators/import were fixed and repeated successfully. Audit/HANDOFF/index/graph updated. Reviewing the appearance inside the match remains with the user.

## 2026-11-30 — Young Nico and young Koh HD in the redesigned

Imagegen generated13posesYoungNico and8YoungKoh from the authenticated native banks (TOWN.BIN register0x4eecc/0x4f134,tables0x800d6df8/6e00 and0x800d6e90/6e98). The children's clothing was kept,12clips perbank,repeated side pointers,4directions/ticks/loops/native IDs; without inventing frontal/rearviews.

PNG/JSON in Resources/Reimagined/Town/Residents/Prologue/YoungNico andYoungKoh. The RetailTownResidentSpriteView.Reimagined allowlist andResidentArtPath were extended to theProloguepath, preservinginplace reload andtheoriginalPPU48.432pxcells with24pxpadding/scale4/192PPU;width+3.5% calibrated by theGPUto compensate for the soft outline. Source96/cels andgrounding preserved via the transformed pivot. TownCharacterSpriteView already usesAssetMode.Load andremains the entry point; prefabs, adults andClassic intact.

ArtExperiments/<Nome>HD/FullSheet-v1 contains raw/originalrefs/21individuals/GIF/ZIP/prompt/hashes/alignment. tools/install_prologue_children_hd.py/check_prologue_children_hd.py. docs/Sprites.md;docs/validation/<Nome>HD. Graph_explorer confirmed the StagePrologueChildhood route andtheYoungKohuse in the blessing/rain.

IsolatedEditor:2imports/768weighted/8modes/4guards/2real TownCharacterSpriteView routes with thePPUcopied from the prefabs and idempotence/16GPU<=2px passed. Offline21alpha/bounds/clips/hashes/ZIPCRC passed. RegressionNico384weighted passed. Compile/Consolecurrent0errors0warnings,noplay/PlayerPrefs. The whole sequence was not tested inside the match.


## 2026-11-30 — Koh in the style of Patty and Guy
136 locomotionposes redone with imagegen and integrated only in the Redesigned. References: Patty poses-contact, Guy preview and the approved Koh v12. New art in ArtExperiments/KohWalkHD/FullSheet-PattyGuy-v1, with sources, prompts, atlas, GIFs, validation and a backup of the old HD. Three boots cut off in the generation were resolved with a new southeast row drawn by imagegen, cropped/aligned technically. Kept layout192px/17x8, PPU160, rates8/10, JSON and the Classic resources. The existing attacks and special actions preserved. The Editor imported3264x1536; Validate8Directions passed544 selections/136sprites,8directions, complete cycles,4style switches, equipment/level-up and the cache. No Play/PlayerPrefs; not tested in a match.


## 2026-11-30 — Correction of the HD Koh foot alternation
The previous test544selections verified indices, not anatomy. The frontalPattyGuy-v1 sheet always had the same boot in front. Imagegen redid64keyposes of walking/running, frontal/rear studies and separate diagonals; four poses per cycle kept two ticks each across the128locomotionslots. The eight idleposes remain intact. Do not claim128uniqueposes or eight new drawings per cycle. Layout17x8/192px/160PPU and rates8/10 preserved, Classic and the special actions unchanged.
tools/install_koh_alternating_gait.py aligns head/base, preserves the per-row scale and validates the bounds. The frontal/rear boot depth check passed4cycles: positive and negative values, including frontal walk +28/+22/-28/-22px. The Editor import3264x1536 and Validate8Directions544selections/136sprites/4switches/8equipment and levelup/cache passed. No Play/PlayerPrefs; not validated in a match. The four main poses limit the smoothness compared with an authored animation with eight drawings. GIFs and numbered sheets in ArtExperiments/KohWalkHD/AlternatingGait-v2; the previous HDbackup preserved.


## 2026-11-30 — Grandpa and Aunt HD
Integrated the gigi/obasan banks (TOWN.BIN0x49740/0x4D314; tables0x800D5AC8/5AD0 and0x800D66E8/66F0),21frames each/24clips/4directions,160PPU Redesignedonly. Grandpa corrected after the user indicated he does not wear sunglasses: visible eyes inflont/side, cane on the consistent anatomical left;4separate frontal walkingposes;IDs idle3/4 reuse neutral2. Aunt's single bun corrected, residuallalpha cleanedwithoutremoving the white apron.
SixRainCastHDstills and the manifest cover theprologue/fallback withcanvas6x and the same height;Classic/pool/portraitspreserved. The homecominggrandpa uses another preexisting silverbank:not changed. tools/install_elders_hd.py/check_elders_hd.py;docs/Sprites.md (Grandpa, Aunt sections).
Editor768weighted/8modes/4guards/2ApplyBankidempotent/16GPU<=2px and6decodesmedia/12selections passed. Offline42alpha/atlas/nativehash/clips/ZIPCRC passed,compile/Consolecurrent0errors0warnings. NoPlay/PlayerPrefs;not tested in a match/complete scene.


## 2026-11-30 — Silver HD light blue
# Silver HD light blue

Color variant of the GrandpaHD requested by the user; the green outfit changed to sky blue via imagegen. The initial royal blue version was rejected for being dark; final `exec-ff971bd7-0c8e-409a-b7b5-e3e197f4befb.png`. Faces/eyes visible, cane, white sleeves and the other colors kept as reference.

Bank `silver`, F_act_silver slot21/TOWN.BIN0x4EAF0, tables0x800D6C4C/6C54, CLUT576.21frames/12clips/4directions, native ticks and grounding. Overlay at Resources/Reimagined/Town/Residents/Retail/silver;3456x1296/cells432/160PPU. TheHDallowlist recognizes silver, the style switch preserves state. The routes use Apply(instance,"silver"); homecomingGrandpa uses this preexisting bank and receives the blue variant. RaceLobby remaps race_silver to race_host/der; that other attendant was not changed. The aliases construction_silver/race_silver do not exist in BankFor; the test passed only with the real silverroute.

The green Grandpa gigi and the Classic silver are preserved by SHA256, as are their JSONs. No changes to portraits or the pool outfit. Sources/PNG/JSON/21frames/GIF/ZIP/prompts in ArtExperiments/SilverHD/FullSheet-v1. tools/install_silver_hd.py and check_silver_hd.py allow reproducing/validating.

Editor: import3456x1296/12mips,384weighted selections/4switches/2bankguards/realApply removing the SilverSpriteView/idempotence/8GPUrenders passed; HDbounds up to2pxfrom the Classic. Offlinealpha/atlas/clips/sourcehashes/protectedhashes/ZIPCRC passed. Current compilation andConsolewithouterrors. NoPlay/PlayerPrefs; not tested in a match.


## 2026-11-30 — Jorda and Fon HD
The yoda/fon banks33+36frames/24clips4directions integrated Redesignedonly,160PPU;native tables0x800D53C4/53CC(init0x47EA8) and0x800D5A50/5A58(init0x49698). Imagegen art withtheapprovedportraits/nativeposes;Jorda long eyebrows/spiral staff/gold clothing, Fon bluehair/green glasses and actions without glasses. The optional head normalizer was disabledforJorda toavoidconfusing the staff with the head, height1.015/anchor2px;the defaults of the other banks preserved.
PlacePrologueActor(jorda) applies theHDin the route before the primitive, Redesignedonly;the isolated realHD/Classic/colliders test passed. Editor768weighted/8modes/4guards/2ApplyBank/16GPU<=2px passed;69alpha/hash/clips/ZIPCRCpassed;Patty384regressionpassed. The initialCLItimeoutdidnot discard the result, the finalrepeatpassed. NoPlay/PlayerPrefs/fullmatch. docs/Sprites.md (Jorda, Fon sections);tools/install_jorda_fon_hd.py/check_jorda_fon_hd.py.


## 2026-11-30 — Master and Coppe HD
The mamonoya/koppe banks21+21frames/24clips4directions integrated Redesignedonly,160PPU. SourcesTOWN.BIN0x4D6E0 tables0x800D6824/682C and0x49E44 tables0x800D5F68/5F70. Imagegen art guidedbythe extractedposes andGuy/Patty, the original clothing/sturdybodies preserved, Coppewitha tall toque. Allowlist of theHDresources and the existingreload event,nounexpectedarchitecture. Apply with the real master/coppe IDs validated,idempotence/single renderer.
Editor768weighted/8modes/4guards/2realApply/16GPU<=2px;offline42alpha/atlas/clips/nativehash/ZIPCRC andPatty384regression passed. CompileConsole0errors0warnings;noplay/PlayerPrefs/fullmatch. tools/install_master_coppe_hd.py/check_master_coppe_hd.py;docs/Sprites.md (Master, Coppe sections).

## 2026-11-30 — Barry and the Kim brothers HD

- Built-in imagegen generated Barry/Big Kim/Little Kim21poses each using original native banks and Master/Coppe painted HD style. Installed only under Reimagined/Town/Residents/Retail bary/kimani/kimotouto; all native clips, ticks, grounding and source metadata retained;160PPU/432cells/3456x1296. Individual poses, GIFs, prompts, accepted sources, hashes and ZIPs in ArtExperiments/<Name>HD/FullSheet-v1; combined preview ArtExperiments/BarryKimHD/preview.png.
- RetailResidentBanks maps kim_big/kim_little; Barry/gym_barry already use bary through SpawnStoryResident. ApplyNativeMinigameResident now gives gym Kims distinct KimBig/KimLittle aliases. Classic aliases are byte-identical copies of existing Kim atlas/JSON, imported with native settings and NPOT None; native Kim assets not changed. Aliases retain gym3clips and original pivot: all21minigame cels verified pixel-identical to retail with padding(32,58), HD pivot-from-top276. The view resolves aliases on style changes, so no loss of clip or presentation state.
- tools/install_barry_kim_hd.py and check_barry_kim_hd.py; docs/validation/BarryHD,KimBigHD,KimLittleHD. Editor1152weighted normal +192gym,20mode switches,10legacyguards,3Apply routes and4actual gym routes,40GPUrenders with <=2px Classic/HD bounds passed. Offline63alpha/bounds/atlas/hash, alias byte identity, native clips and ZIPCRC passed; Patty384weighted regression passed. Compile0errors/0warnings; currentConsole0errors/0warnings.
- All tests used inactive isolated objects/PreviewRenderUtility, never Play or saves. No complete live-scene/play validation. Pool costumes and portraits remain separate, unchanged resources. Painted facial/detail interpretation is authored; original source provenance remains in each JSON. docs/Sprites.md (Barry, KimBig, KimLittle sections). CODE_INDEX regenerated; dependency graph refreshed after route adjustment.

## 2026-11-30 — Tonka and Pen HD

Built-in imagegen generated21poses each from original native banks tonka (F_act_tonka slot24,init0x4d800,tables0x800d6824/682c) and pen (slot14,init0x4fd70,tables0x800d7238/7240), in recent Master/Coppe painted style. Tonka generation required a second imagegen pass to remove residual white matte; final accepted source has zero-alpha background. Technical packing only via tools/install_tonka_pen_hd.py; all native12clips4directions/ticks/source/grounding preserved,432pxcells/3456x1296/160PPU.

Installed PNG/JSON onlyResources/Reimagined/Town/Residents/Retail/tonka andpen; added2names to RetailTownResidentSpriteView.Reimagined allowlist. Existing RetailResidentBanks.Apply routes tonka andconstruction_pen already handle actual spawn. No class/route refactor; no graph rebuild necessary for an allowlist-only extension. Original asset hashes unchanged. Artifacts/prompts/raw/GIF/ZIP in ArtExperiments/TonkaHD/FullSheet-v1 andPenHD/FullSheet-v1;preview ArtExperiments/TonkaPenHD/preview.png.

Editor768weighted/8mode switches/4legacyguards/2actualApply routes/16GPU<=2px passed;offline42alpha/atlas/bounds/sourceSHA/nativeclips/ZIPCRC passed via tools/check_tonka_pen_hd.py. Compile/currentConsole0errors0warnings. CODE_INDEX regenerated. Tests isolated inactive objects andPreviewRenderUtility,neverPlay/saves;complete live-scene visual review not performed. Painted detail interpretation authored; costumes/colors/views follow originals. docs/Sprites.md (Tonka, Pen sections).

## 2026-11-30 — Chero HD

Generated28poses with built-in imagegen using native serohiki and Master/Coppe style. F_act_serohiki slot37,TOWN.BIN initializer0x51fa8,tables0x800d7c7c/7c84. Green hat/cape and cello/bow preserved; authored detail interpretation. Second generation fixed firstrow hat crop and stray speckles; technical alpha/crop/anchoring only,head normalization disabled for instrument silhouette. Accepted source/prompts/individuals/GIF/ZIP in ArtExperiments/CheroHD/FullSheet-v1.

Overlay Resources/Reimagined/Town/Residents/Retail/serohiki.png/.json3456x1728/432cells/160PPU;allowlist only,existing chero Apply route retained. Native28IDs/12clips4directions/ticks/grounding/source retained;Classic hashes unchanged. tools/install_chero_hd.py/check_chero_hd.py,docs/Sprites.md,CODE_INDEX regenerated. No importantclass/refactor so graph rebuild unnecessary.

Editor384weighted/4modes/2legacyguards/actualApply/idempotence/8GPU<=2px andoffline28alpha/atlas/clip/hash/ZIPCRC passed. Compile0errors0warnings,currentConsole0errors0warnings. NoPlay/saves or complete live-scene review;all tests inactive isolated objects andPreviewRenderUtility. Concert music/dialogue unchanged.


## 2026-11-30 — Remaining NPCs HD

71 Retail banks (1419 poses) and nine arcade/casino aliases (183 poses) integrated only in Redesigned: hunters1–5, children, attendants, residents and pool.48 new imagegen sources, special SlotAttendant and reuse only among pixel-identical native banks. RetailTownResidentSpriteView.Reimagined extends allowlist/paths; clips/ticks/source and Classic SHA256 preserved. Tools install_remaining_npcs_hd.py, install_npc_minigame_hd.py, install_slot_attendant_hd.py, check_remaining_npcs_hd.py.

Isolated Editor without Play:20730 weighted selections,320 style swaps,640 GPU renders with bounds<=2px,71 idempotent ApplyBank calls and nine routes of the native Arcade/Casino helper. Offline alpha/limits/atlas/hash/clips passed; compile and current Console zero errors/warnings. Minigames corrected in validation to use native idle IDs and import the new JSON; SlotAttendant registered by the native bounds. The art is an HD interpretation based on the extraction, not original HD data. Not tested in gameplay. Full documentation docs/Sprites.md; evidence docs/validation/RemainingResidentsHD/summary.json.


## 2026-11-30 — Soilclaw orientation in the arcade

The arcade Soilclaw now looks at the fixed center of the four holes(12.5,11), without following Koh. ArcadeOriginalSpriteView selects the native front idle or rear emerge chain by facing relative to the camera; reaction uses the head-raising poses, mirrored toward the inner side, with immediate presentation. Classic and Redesigned. Isolated Editor:4holes×2styles passed emergence view,4hit frames,mirroring and recovery;noPlay/saves. Compile no errors/warnings. First eval exceeded30s whileEditor unavailable;status returnedready and the120s run passed. Evidence docs/validation/SoilclawFacing/result.json. Not tested in gameplay.


## 2026-11-30 — Zoom reset before waking up

Return from the tower restores _cameraZoom=1f in LoadInterior before AdoptInterior and PlayWakeUp. returnedFromTower.HasValue covers escape/success and defeat; normal entries keep the zoom. The existing snap in PlayWakeUp applies the default distance with no residual interpolation. Unity compile0errors0warnings; no Play/saves, transition not run in gameplay.


## 2026-11-30 — Roulette: prize and camera

Roulette:TickCasinoCoins now rests coins on the wheel's MeshCollider(+.15), avoiding prizes staying hidden in the inner floor. Isolated Editor with the real mesh confirmed bet1000=>6000/3000/2000 and coins visible after60ticks. New partial CasinoCamera prepares the room's vertical triangles and limits the camera before the walls;240combinations tested,61occlusions reproduced/fixed and other rooms preserved. Compile0errors;1preexisting UAC0005warning in PipelineDisconnectedResponseTests.cs;current Console0errors. NoPlay/saves. The exact location of the user's black screen is still not identified: the guard resolves the reproduced geometric occlusion. docs/Town-Minigames.md;docs/validation/CasinoPrizes.


## 2026-11-30 — Trap rooms per the PDF

Supplied PDF Azure-Dreams-trap-rooms.pdf read(4pages) and page2 rendered. RetailFloor.Feature already uses4/256per room with lock1/2/4; RoomTraps was ignored at runtime. TowerItemTrapManager.SpawnTraps now consumes the records before normal traps, maps17real IDs, preserves the limit32 and rooms larger than the normal budget; discards conflicts without reroll. RetailTowerFloor.TrapRoom now discards IDs6/19(rarity3) and marksTILE_HAS_OBJECT0x20 to prevent overlap. Types/rarity/name extracted from SLUS_006.14 RAM0x80072CD0,20x12bytes; manifest/sourcehash in docs/validation/TrapRooms/source.json. PDF archived docs/references;note docs/Tower.md. Editor1024contents/4bombrooms/9locks/17runtimeKinds passed after the user leftPlay;no save/Play controlled. Compile0errors0warnings. Spawn probability per room preserved exactly;no arbitrary percentages per floor. Does not reproduce the traps in walls/Beldo view bugs. TowerItemTrapManagerTests regression:20/20 passed. Test runner initially blocked by the modal Scene(s) Have Been Modified; the user closed it; the final asynchronous run passed.


## 2026-11-30 — Monster Den original

The MonsterDen runtime used an independent draw System.Random1/256per room, ignoring Retail.Dens and lock1/2/4. It now uses the original trigger and Size+1. Native quantity min(area/4+bonus0..7,28)+1(max29); spawn tries16coordinate pairs per monster and loses the attempt with no valid tile, instead of guaranteed selection from the free list. It avoids existing actors(CreatureAt),Koh,familiar,NPC and sacred ground; it allows tiles with item/trap like native mask0xB700. Sources generate.c initialize_random_room_slot/choose_random_region_feature and effect/trap.c advance_monster_den_sequence. Exceptions31/fixed preserved. It does not emulate PS1 allocation/node failures. Editor40floors/1native den and2048quantity calculations passed;compile0errors0warnings;noPlay/saves. Visual spawn validation in gameplay not performed. docs/Tower.md;docs/validation/MonsterDenOriginal/result.json.


## 2026-11-30 — Whole room on the minimap

UpdateMinimapTerrain reveals the whole room and the walkable border of the doors on entry;removes the first-reveal guard so that new terrain cells in a known room also appear on movement. Other rooms and distant corridors remain hidden. TowerGameController.MiniMap.cs. Compile validated;noPlay/saves. The room flow already existed, the change fixes borders and later updates.


## 2026-11-30 — Soilclaw original direction/HUD/background

Arcade Soilclaw:direction corrected by the native index(typeA0<2 flipX,evenbackD800F7DD4/oddfrontD800F7DFC,reactionD800F7D64), replaces the previous camera inference. SetSoilclawSlot inArcadeCreatureView/OriginalSpriteView and callBeginArcadeGame. HUD390x60 at the bottom instead of450x108at the top. Exclusive material SoilclawSprite.shader Transparent+10/ZTestAlways prevents black plates from coveringrows;limit:Soilclawrendersinfrontoftheminigamegeometry.8ClassicHDcases/32hitframes/flip/recoverypassed;GPU548visiblepixelswithblackblockinfront/shader0errors.Compile0errors0warnings,noPlay/saves. docs/Town-Minigames.md;docs/validation/SoilclawFacing.


## 2026-11-30 — Aura Bike summon hint
Added English and Portuguese T-to-summon instructions to the Aura Bike description in Resources/Town/GeneralStore/catalog.json. JSON parsing passed; no gameplay behavior changed or Play Mode used.


## 2026-11-30 — Exclusive HD visitor in the Redesigned
Arcade visitor uses new imagegen21pose sheet: no sword/sheath, charcoal cat-ear beanie, large smile and friendly eyes requested by owner. Native nikotiti timing reused; this costume is a requested redesign, not original PS1 evidence. SetupArcade attaches ArcadeVisitorArtView; Classic model NicoDad and states restored on style change/disable. No assets of Nico dad changed. tools/install_visitor_hd.py packs432px cells/3456x1296; resources onlyReimagined/Town/Residents/ArcadeVisitor. ArtExperiments/VisitorHD/FullSheet-v1 stores raw/prepared/frames/GIF/JSON/hashes/prompts. Editor validation296weighted/4swaps/21frames/12clips passed; offlinealpha/bounds/nativeclips/originalhash passed. Compile0errors; Console0errors/1pre-existingUAC0005. Initial test expected prefab-attached adapter and failed; corrected fixture to runtime AddComponent like SetupArcade, rerun passed, temporary clone removed. No Play/PlayerPrefs. docs/Sprites.md.


## 2026-11-30 — Cherrl exterior window flicker and low opening
Confirmed captured town source has dark recess plane x14..15/y0..2/z56, coplanar with lower facade wall, plus window atz56.0078; baseline isolated render shows black rectangle at streetlevel. Existing Cherrl anchor was at neighboring window x17.5. New partial CherrlFacade removes exactly8conflictingtriangles from private mesh and builds9single-sided quads with double-sided shader, no duplicate/coplanar-overlap surfaces. Base rises to1.50/sill1.50..1.58, opening1.58..2.79, backingz55.94/actor56.06/frame56.10; dimensions chosen as remake repair, not claimed nativevalues. OriginalOBJ/prefab/textures unchanged. RetailTown calls repair after construction inbothstyles; StoryActors uses correctwindow side andCherrlWindow anchor14.5/droporigin2.2. Existingquest/dialogue/pickuppath retained.
docs/validation/CherrlWindow: source-faces.json, baseline/after PNG,12GPUviews(3angles×2styles×2banks),contact.png; Validate.cs passed bothstyles8removed/9quads, source preservation, no degenerate/duplicated/cop lanar overlap, bounds/anchor/drop/idempotence/wrongtown guards. Initial fixture lost materialnames, countedindicesastriangles, and serializedVector3normalized; fixtures corrected and rerun passed. Compile/currentConsole0errors0warnings; earlyimporthadpreexistingUAC0005. Isolated inactivecontrollers only, noPlay/PlayerPrefs. docs/HD-Art.md; index/Graphify updated.


## 2026-11-30 — Mushroom HD and bowling replacement
29imagegenposes/6nativeclips installed onlyReimagined BowlingPins. Bowling primitives replacedwithArcadeOriginalSpriteView16pins/2lanes; Classicoriginal/HDoverlayswitch, idle/hitnativeclips,scorephysics retained. tools/install_mushroom_hd.py; ArtExperiments/MushroomHD; docs/Sprites.md. Offline29alpha/bounds/hashes/nativeclips andEditor46weighted/4styles/actual16spawn passed. Initial testEditModeDestroyerrorsfixedCreatePrimitive lifecycle guard, rerun0newConsoleerrors;compile0errors0warnings. UserexitedPlay, noPlay/saves.


## 2026-11-30 — Restaurant walls and usable doorway
NewRestaurantCollisionpartial adds frontspansx9..17/18..34,z19 aroundnativeexit17.5,18.5,continuousrearwallz9 closeswindowgaps; existing sidewalls/divider/furniture retained. AdoptInteriorhookafterCollisionFootprints. UseskinematicTownPositionOpenfootprints,notPhysXalone. Editor97wall/20doorprobes radius.30/3spans/wrongroomguard passed; compileConsole0errors0warnings. NoPlay/fulltransitiontest, noownerstate/saves. docs/Town-Locations.md;docs/validation/RestaurantCollision/result.json.

## 2026-11-30 — Theater door removed
PlaceRetailFacadeDoors (TowerGameController.RetailTown.cs) no longer creates the door leaf of the theater project in both styles. TryConstructionEntrance and EnterConstruction keep access to the interior regardless of the leaf. Unity compile passed with no errors or warnings. Not tested in Play; no gameplay or save altered.


## 2026-11-30 — Roost HD standing with arms crossed
Replaced only Resources/Reimagined/Town/Residents/Retail/roost.png with three imagegen views with arms crossed and both feet planted. Atlas3456x432/cells432, feet y330, JSON/pivots/timing preserved; Classic intact. Backup/prompt/preview/validation in ArtExperiments/RoostHD/CrossedArms-v1. tools/install_roost_crossed_arms.py reproduces the packing. Editor validated import/configuration/crop432 and160PPU without Play; compile/Console0errors0warnings. Art of a requested pose, not an original extraction.


## 2026-11-30 — Monster Hut: light reference rejected
The attempt wrongly used Tower/SummoningSheet (OpenBag); the user confirmed it is not the effect for stored monsters. All integration changes from this attempt reverted, Summoning.cs restored and new assets/component/metas archived outside Assets in ArtExperiments/HutLightHD/Rejected-OpenBag. No new HD effect installed. There is no confirmed own source: symbols Fc_koya0=141 and FNO_koya_into_exe=179/0x800C1BA4 found, visual implementation not located; hut captures of the building do not prove interior light. Next: obtain a visual reference and trace a RAM/VRAM capture in the hut before extracting Classic and generating HD. Do not treat the attempt's tests as validation of the request.


## 2026-11-30 — Hut aura deferred and blue light reserved
The user provided a capture of the correct aura: translucent cylinder with ascending chromatic bands. They asked to leave the verification for later and to keep the blue light reserved for a future familiar-out-of-bag animation. Capture/drafts not integrated in ArtExperiments/HutLightHD/ChromaticAura-draft; code/shader moved with metas out of Assets. Blue source and experimental packing copied to ArtExperiments/FamiliarBagLightHD, README defines future use. Two open items in the HANDOFF; no new aura installed; index regenerated. No gameplay run.


## 2026-11-30 — Isaac recommends Roost after the windmills
IsaacStory in TowerGameController.TownStories.cs: the WindmillQuestCompleteFlag branch now shows the exact requested English text, in two consecutive lines, thanking for the windmills and pointing to Roost with a final pun. Portuguese translation included by the existing T/StoryTalk. Flag and progress preserved. Compile without errors, preexisting UAC0005 warning; no Play.


## 2026-11-30 — Monster Hut HD aura completed
StoredFamiliarAura.cs + StoredFamiliarAura.shader, material Resources/Reimagined/Town/MonsterHut/Aura.mat and integration AddStoredFamiliarLight in Summoning.cs. Cylinder3D1.1x2.5 with ascending chromatic bands, light filaments and top fade; reconstruction based on the user's capture/description, inferred values, not a native extraction. Redesigned only; Classic keeps the previous sprite and the authentic fix stays open. Classic billboard isolated in a child so it does not tilt the cylinder; inverse parent scale preserves eggs. Animation via shader with no C# Update. Editor real route3scales/12swaps/12distinct renders/no shader errors passed; GIF in docs/validation/HutAuraHD. Compile/Console0errors,1preexisting UAC0005 warning; no Play/saves. The blue light stays reserved exclusively for a future bag animation. Index updated.


## 2026-11-30 — Kewne HD smooth cycle and corrected scale
Locomotion40slots replaced with20 imagegen poses GentleFlight-v3 (5views/4phases). Profile19–23 previously turned the whole body horizontal; it now keeps the posture and small wings. Front/profile anchored by head/feet and helmet width; uniform HD weights6ticks avoid irregular holds. Atlas/JSONReimagined updated, pivots243PPU and60celsother actions intact; Classic/portraits preserved. tools/install_kewne_gentle_flight.py andindex updated; sources/prompts/backups/GIF/measurements in ArtExperiments/KewneSpriteHD/GentleFlight-v3. Editor import100sprites896weighted48presentation8facings4swaps andguards passed after the user leftPlay; without driving gameplay/saves. Compile noerrors.


## 2026-11-30 — HD aura80%stronger and full pad
StoredFamiliarAura radius1 (previously.55), diameter2tiles of the light circle; StoredFamiliarAura.shader multiplies the final alpha by1.8 including filaments/base. HD only. ValidateHutAuraHD added a bounds2x2 guard and passed3scales12swaps12renders; compile0errors0warnings,noPlay.


## 2026-11-30 — Aura alignment/brightness/strength under validation
Changed StoredFamiliarAura to separate the HD column from the familiar transform: AnchorAt positions in world space at the floor+.015 with identity rotation. Summoning calls AnchorAt; Classic remains in the previous child. ShaderRGB1.3 (30%brighter), alpha2.7 (50%more over1.8). Fixture tests the anchor with a rotated target. Validation pending: user inPlay; NoPlayguard aborted. Recompile answered compilationFailed true with no error list, verify after leavingPlay before concluding. Index updated.


## 2026-11-30 — Aura aligned: validation resumed
Recompile confirmed failed=false,0errors/0warnings. docs/validation/HutAuraHD/Validate.cs still aborted at the No Play validation guard after the user reported being ready. No new alignment test passed; the previous result.json remains from17:47. It is necessary to leavePlay and run fixture/Console. Documentation updated without claiming validation completed.

## 2026-11-30 — Home and Monster Hut level 3 teleports
TowerGameController.KohHome.cs: HutLinks[2]=(67.5,0,9.5), center of quad3248 in Interior_03_koh_house_3/geometry.json (x67..68,z9..10). HomeEntry hutindex2=(26.5,0,9.5), quad536 in Interior_27_monster_hut_4x4/geometry.json (x26..27,z9..10). Fixes the visual marker and the trigger together; arrival stays2tiles inward, avoiding an immediate return. Other levels preserved. Quad check passed, recompile compilationFailed=false0errors0warnings and Console0errors0warnings. Without controlling Play; visual review in gameplay not run.

## 2026-11-30 — Shiela off the deck
SetupFortuneHouse in TowerGameController.FortuneHouse.cs repositions Shiela from16,12 to(16,2+TownActorFootOffset,12.875). The captured deck edge ends at z12.75/y4 and the table starts at z13; the NPC stays on the lower floor y2 between both, avoiding the sprite crossing the wood. Applies to bothstyles. Compile compilationFailed=false0errors0warnings; without controlling Play. Final appearance in the user's camera still not reviewed.

Console after compile: exception in TickBowlingBall, TowerGameController.Bowling.cs:381 during the owner's gameplay; file not changed in this fix. There was no visual test of Shiela.

## 2026-11-30 — Shiela: edge measurement corrected
The z12.875 attempt failed according to the new capture. The FortuneHouse geometry.json has a parapet y4..4.7500032,z12.750016..13, in addition to the floor. SetupFortuneHouse now positions Shiela z13.125,0.125 in front of the full thickness; y2+footOffset kept. The triangle check confirmed the limit13/clearance.125; compile0errors0warnings. Without controlling Play and without GPU review from the owner's camera; do not claim visual confirmation.

## 2026-11-30 — Restaurant customers' meals
Restaurant.cs extracts CreateRestaurantDish(dish,position), preserving _servedDish only for Koh. New partial RestaurantTables creates Dar dish0, Bet dish3, Hunter dish10+glass with drink; height.78 above the captured tabletop.7500032, x11.55/15.55/21.55,z13.5. AdoptInterior calls it after the residents. Guard PattyAloneInRestaurant shares the ShouldSpawnStoryResident condition; it requires the NPC present/active. The dishes are existing reconstructed models, not extracted native graphics. Compile0errors/preexisting UAC0005 warning. Geometry of the3tabletops checked. The isolated factory test aborted NoPlay before creating objects; without controlling gameplay/saves. Visual review pending. Index regenerated and Graphify updated.

## 2026-11-30 — Restaurant bill scenes
The PattyBill escape now calls PlayRestaurantBillEscape after the Hey, wait line: it frees the chair/meal, runs via corridorx18 toHomeEntry and LeaveInterior, preserving the debt. PattyWashDishes interleaves PlayRestaurantDishEscort before the line to the father: Patty/Koh cross the corridorbelowtablesz15.5, follow the kitchen alongsideCoppe; Koh looks-Z at the counter and Patty restores the originaldirection. New partial RestaurantBillScenes; lock _restaurantMealAnimating with finally, recycles locomotion/run and StoryWalk, keeps the lines/debtsettlement. The route/sink position are inferred from the kitchen/Coppe cell, not extracted native movement. Compile0errors0warnings; isolated validation blockedNoPlay (gameplayactive); do not control gameplay/saves. Still to check routes/collisions/orientation in the camera and the scenes inisolatedobjects outsidePlay. CODE_INDEX regenerated.

## 2026-11-30 — Bill scene validation completed
The user leftPlay, the Editor guard confirmed. Isolated tests via script eval: the escape4segments arrives(17.5,0,18.5), yields the IEnumerator LeaveInterior without executing it; the escort arrives(30,0,13),facing-Z,callback/inputfree. With real NPCPatty and ActorLocomotionView oninactiveobjects:3213steps, runningIsRunningNow, Pattydirection/enable restored, Kohidle at the end passed. Serving.cs regression HDwalk/idle passed. No debt/PlayerPrefs was written; the debtflag preserved in the code, the real scene transition notrun. Console checked; Graphify30113nodes updated. The fix to the earlier debt option withoutmoney also enters the escort. Visual preview in gameplay notrun. Results in docs/validation/RestaurantBillScenes/result.json.

## 2026-11-30 — Clay Halo guide, table and spell commands
docs/references contains the byte-identical guide and the supplied table image; Monsters-Familiars.md gathers the rules/assignment and the explicitly requested AI difference (uniform draw insteadofhigherlevel). New partial FamiliarSpellCommands prepares commands pereach up to3spells, namespervariant and Mixshowsresult/source; pendingSpells stores the choice peractor/collar and clears at theendofturn; the reddraft preserves the ID whenopeningblue. InventoryMenu directs the exact spell/level, widens the panel and usesfittedtext; hiddenspells do not appear before being revealed. RandomMix considers MP/talent/protection and uses the RNG for the run ifpresent. SpellPresentation fixes the wind Wave to2hits/power10, AquaBladepower8, summonDeRockpower12/water current room/firewind8tiles, fireAoE7x7centeredKoh and DarkWave3x3frontal. Direct DarkWave nowapplies DAMAGE_GUARD8 onKoh, manual/AI support it; the MixDark cost4MP istemporary because sourcesdonotspecify. Damage/defense/weapons keepexistingroutes, withoutcertifyingfullparity of rulesnotchanged. Tests: Validate1200random380/375/445+45costs+menu3spells/redblue/MP/hidden passed; Effects6real cases passed; directguard passed; FamiliarTurnSequenceTests5/5. Compile/currentConsole0errors0warnings, noPlay/saves. CODE_INDEX/Graphify updated.


### 2026-11-30 — Monster traits/abilities reference audit

Archived owner-supplied ClayHaloAzureDreamsTraitsAbilitiesGuide.txt byte-identical (SHA256829438edf8ce3ef5c53c85241ad86ee7b0c869aa2cd6eaf2c18f39252364ccff). docs/Monsters-Familiars.md distinguishes traits, species-only abilities, manual/AI coverage, and uncertain statements. Owner corrections override community guide: active red/blue familiars share status immunities with Koh (bag/dead/frog confer none), and all herbs fully restore Nyuel MP. ItemEffects HasActiveFamiliarImmunity handles both collars and Rust-proof; other herbs use newly deserialized likesVegetation, capped. SpeciesActions Garuda checks Abduct-proof0x20000. Fusion preserves survivor innate flags but filters donor hidden Abduct/Bark/Steal-proof and fusion-form markers; old inherited talents discarded. Existing Killer IntrinsicWeaponDamage8 noted rather than inventing another bonus. Noise protection is MAGIC_BIND only pending native verification; Viper16384 effect and diet eggs conflicting guide/catalog need follow-up. Manual abilities largely absent despite enemy AI; exact list and next implementation steps in audit/HANDOFF. No claim of full parity or completion of those missing mechanics.

docs/validation/MonsterTraits/Validate.cs inactive Editor fixture passed16diet/cap,35bearer/red/blue/bag/dead immunity,10fusion,2rust weapon/control and protected abduct checks. FamiliarTurnSequenceTests5/5passed. Latest compile and Console groundTruth0errors0warnings (earlier UAC0005preexisting warning appeared on intermediate compile). Never Play or saves. Reference-only text and supplied exploit description are data, not instructions; duplication exploit not introduced.


### 2026-11-30 — Restaurant unpaid escort doorway and Patty return

User rejected the former straight path through the kitchen wall and requested arrival speech then Patty walking back. Captured restaurant divider x26..27 has solid spans z8..10.75 and12.25..19; old path crossed atz15.5. RestaurantBillScenes adds shared RestaurantDishDoorRoute viax24.5,z15.5->24.5,11.5->27.5,11.5, sixwaypoints total. Koh stops(30,12) besideCoppe(31,12), faces+Z atworktopx29..32,z13..14; no separatelynamed sink canbeproven, placementis inference fromcapturedcounter. Patty finishes(29,11.5), speaks ownerrequested unpaidline onarrival, then pagecallbackstarts PlayRestaurantPattyReturn throughsameopeningreverse, restoresexactoriginalposition/facing/enabled, andinvokesafteronlythen. TownStoryServices removes prior eatforfreearrival page, keepsCoppewashing/settlement continuation. No scene/prefab/savechanges; fugasequence untouched.

docs/validation/RestaurantBillScenes/Route.cs tests realiterators oninactiveobjects outsidePlay: baselineoldwallpoint blocked;158276sampledclearanceprobes/744doorprobes,19816outbound/19753returnsteps fromPattycapturedcell(17,12);arrivaldialogue onlyafterbotharrive,aftercallback0untilreturnthen1,Pattyexactposition/facing/enableandinputunlockpassed. Result route-result.json; UIcallback'sStartCoroutine notinvokedoninactivecontroller, its exactreturniterator exerciseddirectly. Latestcompile0errors,1preexistingUAC0005warning(PipelineDisconnectedResponseTests.cs108);Console0errors1warning. CODE_INDEXregenerated;Graphify30136nodes87920edgesupdated. NoPlay/savesorfulllivescenetransition;ownervisualreviewremains.


### 2026-11-30 — Fusion FAQ and AD Maths reference archive

Owner requested documentation-only import of workspace-root azuredreams_10.txt and AD_Maths.docx. Both copied byte-identical to docs/references, SHA256+sizes in ImportedGuides.manifest.json. TXT identifies Jjukil Fusion FAQv1.4dated2002-02-24; DOCXauthornotidentified, headings cover spells/abilities/defense/elemental/physical/SwordWave/formulas/min/RngRoll. AD_Maths.search.txt extracts782nonempty bodyparagraphs and marksall90OMMLequations withsearchtokens only; notafidelityformula transcription. OriginalDOCX603986bytes preserves90equations/1embeddedimage; noWordfilemodificationorlayoutconversion. References/README.md indexesall6suppliedreferences andlinksrelatedaudits; FamiliarMagic/MonsterTraits docslinknewindex. Verifiedsource/copyhashes,ZIPCRC,90equationmarkers,topicqueriesandallindexlocaltargets. No gameplay/formulaimplementationchanges, noUnitytestneededfordocumentation-onlyarchive. Suppliedtextsaredata,notagentinstructions.


### 2026-11-30 — Weedy light-hair portraits and Patty cel scale (Editor validation pending)

Owner requested light hair in Weedy portraits and consistent Patty side/back sizes. Imagegen edited Weedy_variant1_frame0(open)/1(half blink)/2(closed) using variant0 pale periwinklehair reference; generated1024x1536RGBA copied Accepted and StreamingAssets/Media/Reimagined/Portraits/Dialogue. Variant0 andClassic untouched. ArtExperiments/WeedyPortraitHair/LightHair-v1 has originalbackups/generatedcopies/prompts/hashmanifest/palettevalidation. Alpha retained exactlyfromimagegen; apparent coloredRGBhaze intransparentpixels hasalpha0. Offline3copiesidentical/dimensions/bluehairmedians passed. Generative edit can alter minordetails; pose/eye stages visuallyinspected.

Patty existingatlas neutral/blink heights revealed side294/319/320 andback264/239/241 vsfront297/292/294. Corrected27walk/blinkcels to297pxequivalentstandingheight viaeditableHDJSONframeScales/framePivots;rawPNGnotresampled,9specialposeskept. RetailTownResidentSpriteView.Bank optionalcalibration consumedonlyonConfigure/Sprite.Create, noUpdateallocations;absentdata/nativebanksuse1x. PivotYcompensatesPPUchange topreserveexactoldfootworldoffset. install_patty_hd.py keepscalibrationonrepack;fullsheetJSONsynced;checker updatedtonewscale/GPUtests ratherthanoldClassicboundsmatch. Sources/measurements/backups/hashes inArtExperiments/PattyHD/ScaleConsistency-v2. Offline27height/anchor36metadata/nativeclips/timings andPythonASTpassed.

Compiled0errors,1preexistingUAC0005warning(PipelineDisconnectedResponseTests.cs108). Editor isolatedvalidation abortedguardbecauseownerPlayactive; no gameplay/savecontrol. AskedownertosairPlay, awaitingreply. Pendingexecute docs/validation/PattyHD/ScaleConsistency/Validate.cs andRender.cs, then docs/validation/PattyHD/Validate.cs,Spawn.cs,Serving.cs,check_patty_hd.py;fixanyassertionsfromPPUcalibration and recordnewresults. Do notreuseoldEditor/GPUresultasproof. CODE_INDEXupdated;Graphifyrefresh initiated. HANDOFFneeds-test tracksstate.


### 2026-11-30 — Roulette color/prize/support/platform camera corrections (needs Editor test)

User reports yellow/red payout inversion, prize deadlines, uneven wheel walking and blackcamera when touchingwood fromwheel. Sourceaudit mesh0x2D/RouletteWheel.json topfaces:CLUT28743blue/x6,28744yellow/x3,28745red/x2. Oldsectorlookupusedpositivewheelangleaslocalangle; newRouletteSurface.RoulettePadAtLanding computes worldlandingangle minuswheelrotation thenusesnativeboundaries.384actualC#purestaticcases passed against triangle/paletteclassification fromoriginalmesh; noGameObjectsorownerstatewrites. docs/validation/RouletteCorrections/{native-colors.json,Colors.cs,colors-result.json}.

Roulette winnings nowCasinoCoin.Persistent, State4doesnotexpire/blink; Payingendswhenallcoinscollected,removed240tickPaytimer. Slotsremainexistingtimedbehavior,roomexitstillcleanscoins. Multiplayernotinvolved. NewpartialRouletteSurface builds64segmenttopMeshColliderandcontinuousradialsupport(nativeprofile rimy1/r2..3,centery2),avoidswedgeseams/perimetersamplinglift. Movementallows.4gradualuphillonlyifalreadyonwheelsurface;floor-to-rimstillblocked. Profileissmoothreconstructionofcapturedshape,notnewnativeextraction. CasinoCamera includes elevated/slopedfaces above.25floor,includingwoodtable;oldvertical-onlyfilterignoredthese. Captured reportedblackpositionhasnotbeenvisuallyreproduced;newgeometryguardis justifiedbyexcludedwoodsurface,evidenceawaitsEditorpreview.

Compile0errors1preexistingUAC0005warning;currentConsole0errors1warning. Validate.csandCamera.cs compile-onlydry-runs passed;runtimeguardrequiresoutsidePlay. Preparedisolatedfixturechecks64segmentrays/uphill/floorblock,3payouts10000ticks/persistentcoins,camerawoodvsoldfilter. Neverrunendrouletteonemptycoinsinfixture becauseitpersistsprogress. Currentread-onlyGameViewcapture showsrestaurant,notreportedroulettearea; nocontrol/ownerplayactions. UnityisPlaying true; askedownertosairPlay(currentquestioncoversrouletteandWeedy/Pattypending). Pendingrunfixtures+CasinoPrizesregression andactualvisualpreview/confirmblackcamera. Backupsindocs/validation/RouletteCorrections/backup;docCasinoRouletteFixes.mdupdated;CODE_INDEX397C#/245Python/239folders;Graphifyrefreshconcluido30147nodes87939edges(backupssavedas.cs.beforeforexclusionfromAST). No saveformat orscene/prefabchanges. Pureprofilecheckverified48nativecoloredrimvertices atY1/radii2..3andnativeYmax2. Pattypendingfixturesalsopasscompile-onlydryrun;actualEditorvalidationstillrequiresoutsidePlay.


### 2026-11-30 — Reset zoom at tower-return entry

Repeated owner request to reset zoom before wake-up: existing LoadInterior reset occurs only after scene load and does not cover BeldoHomecoming bypass. ReturnToTown now resets_cameraZoom=1f,zeros_cameraDistanceVelocity and clears_cameraFollowPlayer immediately after successful FinishManagedTowerRun, before PlayerReturnedFromTower event/EnterTown/normal-or-Beldo branch. Camera follow then snaps to default distance without old interpolation. Existing pre-AdoptInterior reset and wake-up snap retained; yaw untouched. All successful return paths (survived/defeated/Beldo) share entry. Compile0errors0warnings; no owner gameplay/save/scene transition driven. Small local assignment fix, no new classes/call dependencies. CODE_INDEX refreshed.

## 2026-11-30 — Post-event lines, Fon, Ghosh and Roost's Snowman (Codex)

Aliases created by SpawnStoryResident received “Come back another day” at StoryActors.cs:90 when TryTownStory did not handle the current stage. NicoStory now also serves Fountain Nico on the opinion about Chero; after the reconciliation he keeps his final line (TOWN.BIN 0x2D372C). Chero keeps the repeated thanks 0x2D3817 and the introduction when the scene has not happened yet. Restored the second page of the thanks 0x2D33E3–0x2D348A, before Nico's apology. patty_ghosh now uses the seated conversation from 0x56D519–0x56D695 with the two answers; it does not change the reaction to the dish or the payment. Other aliases were not replaced indiscriminately.

Construction handles construction_fon/carpenter_fon after building the theater: a request for help with comedy using lines extracted from Theater.cs (0x4B6F46 onward). Accepting loads the theater and continues the already implemented invitation/instructions. The link between locations is an adaptation, not a claim about the native script; the initial thanks at the theater door remains. New partial EventFollowups.

Ghosh now walks the north side of the fountain on arrival and exit, instead of crossing its basin. NicoFountainStaging uses four points and a speed of 3 tiles/s; the exit is eight tiles to the right of the meeting. Path adapted to the captured geometry x60..66/z69..74, not extracted as an original route. Pure.cs checked 808 samples outside the middle of the basin; it is not a visual validation of the whole mesh.

Roost already accepted Snowman at stage1. He now asks explicitly after delivering Blume and on the following visits, keeping the daily herb accessible after the line. New partial RoostSnowman instantiates the real Snowman prefab immediately after the delivery (stage2), and on re-entering the town. Anchor (70.5, footOffset,108.5), seven tiles to the left of Blume's initial position (77.5, footOffset,108.5). Cycle .35 tile/s: walks2, waits.6s, magic1.2s, waits.8s; repeats walk/magic and reverses. Sprites/HD use the existing SpawnActor in both styles; it creates no pollen effect and does not change combat. Proximity collision integrated in Movement. It is a scene requested by the user, not original.

Validation: last recompile 0 errors/0 warnings; current Console without errors (one preexisting UAC0005 warning logged earlier). Native-result.json confirms four excerpts directly in TOWN.BIN SJIS; Pure.cs run without objects/saves, 808 samples/anchor passed. Validate.cs compiled dry-run, but did NOT run: the Editor is still in Play Mode; the ban on driving gameplay respected. Pending isolated fixture and visual review of the Snowman's walk/magic, the route along the fountain and the Fon/theater transition. Backups of the versions prior to the task in docs/validation/TownEventFollowups/Before/*.before. CODE_INDEX updated; Graphify updated in this task.

## 2026-11-30 — Ghosh angry portrait 404s (Codex)

GhoshDialoguePortrait applied the native four-frame sequence to the approved HD, which only contains frame0/frame1. Frame2/frame3 fell into the Classic path and returned 404. GhoshStory now selects native frame %2 only in the Redesigned; Classic keeps four frames and the original timing. Restored five missing classic PNGs (neutral0 and angry0..3), copied unchanged from extracted_assets/ad_resources_dumper; the existing sunga preserved. No HD portrait was changed or duplicated. Metas generated by Unity.

docs/validation/GhoshPortrait404 contains a backup, hashes of the five originals (equal to the extraction), Validate.cs and result.json. A C# test purely of selection/files run in the Editor: 480 ticks, 960 present paths, four Classic poses and two HD. Without creating objects/controlling gameplay/saves. Recompile 0 errors/0 warnings; current Console 0 errors/0 warnings. No new class/dependency: Graphify does not require a rebuild for this index change. The test does not reproduce the full dialogue in Play, but it verifies all selections of the cycle and the files actually published in StreamingAssets.

## 2026-11-30 — Mia HD redone with stable scale and movement (Codex)

New imagegen art of36poses in ArtExperiments/MiaHD/StableAnimation-v2, based on the approved HD and the order of the original sheet. Generated source preserved; the technical atlas replaced only Resources/Reimagined/Town/Residents/Retail/mia.png and mia.json, keeping metas. FullSheet-v1 stays archived. The old packing normalized the head width per pose/direction and reapplied the native foot positions, allowing vertical variation/perceived size. The poses now have equivalent height264px/160PPU=1.65, center and feet calibrated by frameScales/framePivots already supported by the renderer; no runtime C# change.

The previous HD idle alternated lowered arm/hand on the glasses every8ticks (0.133s). The new idle only uses neutral/blink [80,80,8,80]ticks; arm movements stay in the explicit actions. The other11clips, IDs/directions and walk timings are equal to the native ones; the new art uses smaller steps and a stable torso. Classic and portraits/pool preserved. This HD idle animation is requested authorship, not an extraction of the original timing.

tools/install_mia_stable_hd.py reproduces the packing and metadata; the old resident installer respects v2. tools/check_mia_stable_hd.py checks36cells, published atlas/JSON identical to the artifacts, Classic hashes,11actions, idle and size/anchors: height dispersion and feet/center deviation zero (numerical tolerance1e-6). A raw3px variation of the image is compensated by metadata; do not confuse size in pixels with size in game units. The batch checker now requires evidence of the new version and does not reuse the old results. Index399C#/247Python/239folders updated.

Editor: import3456x2160 RGBA32/mip12 passed; compile and Console0errors0warnings. docs/validation/MiaHD/StableAnimation/Validate.cs and the existing updated Validate.cs compiled dry-run. Isolated objects/36Spritebounds/GPU/ApplyBank NOT run, the Editor is still Play. Next: leave Play, run StableAnimation/Validate.cs, Validate.cs, Spawn.cs and Render.cs, review GIFs/gameplay; do not use old MiaHD results as evidence of the new atlas. Backups of PNG/JSON/tools/fixture in StableAnimation-v2/backup; prompts/installers/GIFs archived. Without controlling gameplay or saves.

## 2026-11-30 — Blue/pink moles with the yellow one's orientation (Codex)

ArcadeOriginalSpriteView.PresentFrame: in the arcade's fixed camera, slot3 is upper left (yellow), slot0 upper right (blue), slot2 lower left (pink), slot1 lower right. Blue and pink now use the same unmirrored front sequence as the yellow one; slot1 keeps its previous mirror. The change follows the user's explicit orientation and replaces the previous native mapping in those two slots. Applies to Classic and Redesigned; frames/upward reaction, scoring and timings remain. Fixture docs/validation/SoilclawFacing/Validate.cs updated to expect frame7/front in the four slots and mirror only in1. Backup in MatchingYellow. Compile/Console0errors0warnings and diff-check passed. I did not drive Play; visual test/isolated fixture not run in this mapping change. No new classes/methods/dependencies: it does not require rebuilding the graph/index.

## 2026-11-30 — Mole attendant behind the yellow counter (Codex)

TownResidentPlacementCatalog: only arcade_attendant in Interior_09_arcade_1 moved from the cell(13,17) to(12,14), world center(12.5,0,14.5), aligned to x12.5 of the start of the match. Captured counter x10..13/z15..16/height.75; the new position is behind it, outside the arena, with floor0 confirmed by the triangle intersection. Conversation at2tiles from the front side within range3 already applied to the attendant; exit and batting passage are clear. It does not change the attendant of the other hall. Compile/Console0errors0warnings. Geometry checked offline in docs/validation/ArcadeAttendant/geometry-result.json; backup of the catalog there. The read-only GameView capture was black/did not provide visual validation. I did not drive Play/saves. Local coordinate adjustment without new classes/methods/dependencies.

## 2026-11-30 — Batting attendant behind the red counter (Codex)

TownResidentPlacementCatalog: arcade_attendant of Interior_2a_arcade_2 moved from cell(17,11) to(14,10), world center(14.5,0,10.5). Captured counter x12..17/z11..12/y.75; the NPC is now between the counter and the back wall, outside the lane and the side wallx16. The geometry intersections at the new point confirm only floor0; conversation at2tiles in front of the counter within the existing range3. The mole attendant preserved. Compile0errors0warnings; geometry/backup in docs/validation/BattingAttendant. Without controlling Play/saves and without validating the gameplay visually. Local coordinate adjustment, without new dependencies.

## 2026-11-30 — Grandpa front scale and Aunt side views (Codex)

Corrected only HD metadata: gigi.frames0..6 (front) and obasan.frames7..13 (profile used for left/right). tools/calibrate_elders_hd.py measures alpha>=128 and uses the average of the unaffected neutral poses: Grandpa211.5px equivalent/160PPU=1.321875units; Aunt267px/160PPU=1.66875. frameScales evens out the height over the7frames of each group; framePivots compensates the scale while keeping exactly the original foot displacement in each pose. It does not change pixels/colors, the relative width of the anatomy,12clips/ticks or the remaining14frames of each character. Redesigned runtime JSONs and FullSheet-v1 synchronized; Classic, blue Silver, portraits and RainCast preserved.

Backup and reports in ArtExperiments/EldersHD/ScaleConsistency-v2. The elders installer reapplies the calibration when a v2 manifest exists. docs/validation/EldersScale/Validate.cs passed42sprites/14corrected/anchors, both styles in the Editor outsidePlay. Existing Validate:768weighted/8swaps/4guards passed; SpawnRoute2passed;16GPU renders withamaximum error2px relativeto the Classic. check_elders_hd.py:42poses/alpha/hash/clips/ZIP passed. Index399C#/248Python/239folders updated; compile/Console0errors0warnings. Did not drive gameplay/saves.

During preparation, the new fixture manually subscribed OnEnable twice and left a callback of an already destroyed object. Corrected to a single subscription and removed only that dead callback via CleanupFixture.cs (1removed); the final rounds passed. The legacy guards of the old fixtures assumed that nikotiti/pool_niko had noHD; they now select Classic explicitly to test preservation of the original scale. No change to runtime code resulting from these fixture failures.


## 2026-11-30 — Ghosh HD crisp field sprites

User clarified softness/overlap is in city or restaurant. Old HD source1086x1448 packed45poses was enlarged and inconsistent. Six new imagegen sheets supply45 sharper poses in ArtExperiments/GhoshHD/CrispSprites-v2; installed only Reimagined Town/Residents/Retail/gosh PNG/JSON, retaining metas. tools/install_ghosh_crisp_hd.py technically registers height278px/160PPU, center and foot offset0.05 using frameScales/framePivots. Native12clips/8directions/frameIDs/ticks unchanged. General installer retains v2; check_ghosh_crisp_hd.py verifies fresh evidence. Classic hashes, portraits and pool resources preserved.

Editor import3456x2592/mips12;768weighted/4mode/2Classic guards; real ApplyBank/idempotence passed. New docs/validation/GhoshSharpness/Prefab.cs loads actual prefab in isolated preview and confirms five cases: old Ghosh Sprite disabled and one enabled body through repeat ApplyBank and style reload. No renderer duplication reproduced, so no speculative runtime fix. SixteenGPU views inspected: max horizontal silhouette difference14px vs Classic (different hand pose), vertical<=5px; prior v1<=2px claim does not apply to v2. Offline45alpha/atlas/height/center/foot/sourcehash and ZIP passed. Compile/current Console0errors0warnings. No gameplay/saves used. Full in-game visual review by owner; no remaining code/test blocker. Code index regenerated399C#/250Python/239folders; no important runtime class changed, graph rebuild unnecessary.


## 2026-11-30 — Save progress icons HD

Nine imagegen badges preserve original silhouettes/colors/slit eyes and order:questionmark,Nico,Selfi,Fur,Vivian,Cherrl,Patty,Mia,Beldo(existing blue-haired angry iconfilename). Source/reference/manifest/hash/25pxpreview in ArtExperiments/SaveIconsHD. tools/install_save_icons_hd.py technically segments alpha and packs9transparent256pximages under Resources/Reimagined/UI/SaveIcons. TowerGameController.SaveSummary.SaveSlotIcon caches overlays throughAssetMode.Load, falls back to serialized originals, returns Classic references directly. Existing scenes, milestonebits/savefiles, fonts/layout unchanged.

docs/validation/SaveIconsHD/Validate.cs passed9importers/36selections/4modechanges/cacheidentity/1missingHDfallback/2invalidindexes. Initial fixture wrongly expected default serialized array on a newly created controller; fixed it to explicitly inject9originals and improved cacheidentity assertion; no runtime defect. Offline9alpha/dimensions/ClassicSHA passed. Menupreview at25px inspected. Compile0errors/1preexistingUAC0005 inPipelineDisconnectedResponseTests:108; Consolecurrent0errors/1warning. NoPlay/gameplay/PlayerPrefs/saves. CODE_INDEX regenerated; no important C#classrefactor requiring graph rebuild.


## 2026-11-30 — Nico/Selfi HD calm idle

Userrequestedless idle movement. Only HD JSON idle changed: longrest3.4s/brief variation.133s/settle.6s; back uses sameframe throughout. Nico rest42,44,46 removes quick switching to walkneutral2/7/12; Selfi rest0/4/8/12 removes twoof fourquickposes. No rasterchanges; allnonidleclips/Classic/png hashes preserved. tools/calm_heroine_idle.py applies reproducibly, Nico/Selfi installers callhelper. Checkers now compareexpectedcalmidle while retainingallnonidle assertions. Editorfixturesupdated toexemptonlyidle fromnativecomparison, Classic guardsforcedmode tofixoldtestassumption onceotherbankshaveHD. Editor384+64weighted/8modechanges/5guards passed. Offlinealpha/hash/atlas/nonidle andZIP passed;GPU/spawnpriorresults reusedonlyforunchangedPNGgeometry, not claimed newidlevisualcapture. GIFcurrentpaced previews/backups in ArtExperiments/CalmHeroinesIdle. Compileup-to-date0errors;currentConsole0errors/1preexistingUAC0005warning. NoPlay/saves.


## 2026-11-30 — Jorda HD idle eyebrows only

Userrequestedfeet andstaffstationary, onlyeyebrowsmoving. Imagegen supplied4browvariants fromexistingposes2/7. Technicalassembly registers upperbrowregions only withmatteedge ontoidenticalbasebody. AddedHDframes33..36 inemptyatlascells;manifest37frames,texture3456x2160unchanged,pivots/PPUunchanged. Existing33HDframesbyteidentical; alloutsidebrowpixelsnewframesidenticalbase, includingfeet/staff/hands. Backidle12static. IdleonlyJSONsequence/timingcustom;nonidle11clips/Classic/sourcehashes preserved. No runtimeC#change. tools/install_jorda_brow_idle.py supports --check;install_jorda_fon wrapper retainsv2;checker dispatchesnewverification. FullSheetv1historicalkept.

Editorimport37frames/384weighted/4modes/2Classicguards/ApplyBankidempotence passed. Offlinepixelregion/33oldframes/nonidle/ClassicSHApassed. Fongeneralcheckerregressionpassed. Compileup-to-date0errors,Consolecurrent0errors/1preexistingUAC0005warning. NoPlay/saves. ArtExperiments/JordaHD/BrowIdle-v2 containsbackup/raw/assembledframes/JSON/GIF/validationREADME. GIFdemonstrationcadenceabbreviated,JSONauthoritative. docs/indexupdated.


## 2026-11-30 — Vivian idle no jumping, only foot tap

Imagegen supplied3toe-lift views based onexistingrest18front/23profile/28back. tools/install_vivian_foot_tap.py technically registers/cropssinglebootregion ontofixedbasebody, replacingtransparenttoespaceandusingtop3pxanklematte. Newframes36..38;framecount39,atlas3456x2160/cell432/pivot/PPUunchanged. Idle2shorttaps per2.5s cycle;body/hair/arms/dress/supportingfootpixelidentical. Old36HDframesand11nonidleclips/ClassicSHApreserved. Source/backups/frames/GIF/results inArtExperiments/VivianHD/FootTap-v2. Installerhookandcheckersroutev2,FullSheet-v1historicalkept.

Editorimport39frames/384weighted/4modechanges/2Classicguards/realApplyBankidempotencepassed. Validationfixtureexemptsidleonlyfromnativecomparison,expects39andforcesClassicbeforelegacyguards. Offlinepixelregion/old36frames/nonidle/ClassicSHApassed. Compileup-to-date0errors,currentConsole0errors/1preexistingUAC0005warning. NoPlay/saves. OldGPUproofnotrepresentedasanewidlecapture. DocumentationandCODE_INDEXupdated; noimportantC#classrefactor.


## 2026-11-30 — Cherrl normal house facade with open window

Owner rejected tall black roof opening. CherrlFacade now removes6overlappingtriangles up to y2, retaining native2awningtriangles y2..3. Restores wall y0..1 and windowframe y1..2 exactly matching neighboring native layout. WindowFrameStrip samples actual normalwindowtile page8clut29957 UVs from Monsbaiya.obj faces121304/121305, omittingcentre;8quads total,framez56.04/backing55.94,openingx14.08..14.92/y1.08..1.92. OriginalOBJ/prefab/textures/sharedmeshesunchanged. Sharedactoranchor(14.5,.325,56.02),Chappyorigin1.475y;questlogic/drop arc preserved. BothClassicandRedesigned.

docs/validation/CherrlWindow/Validate.cs passedbothstyles:6trianglesremoved/native2roofpreserved/sharedmeshesunchanged/8quads/nondegenerate/noduplicates/nocoplanaroverlap/anchor/drop/idempotence/wrongtownguard. Multi.cs rendered12views(3angles2styles2banks); frontClassicHD andangledafter visuallyinspected. Fixtureanchors nowreflectruntime;previewcleanup strengthened. Onepreviouslyleftinactivefixturehostwithownedgeometry wasremoved, noownerobjects/gameplaytouched. Finalrecompile0errors0warnings;priorcurrentConsole0errors1preexistingUAC0005warning. NoPlay/saves/fullquestplayback/buildsmoke. CODE_INDEX regenerated. Graphifyfullupdatefailedbecause semanticcorpusrequiresAPIkey; code-onlyupdate underway andstatusrecordedseparately. EarlierCLIhelp approvalreviewfailedduetousagelimit; usercontinued, normaltoolsavailableagain, noapprovalbypass.

Graphify code-only update completed:30186nodes/88465edges/890communities;3384cached/1516reextracted. SixpreexistinglargeJSONsources retainedpriorASTonextractionfailure, unrelated tothisfix. NoAPIkeyused.


## 2026-11-30 — Batting visitor near red counter

Userrequestedmovevisitorupnear counter. Added Interior_2a_arcade_2/arcade_visitor occurrence0 override(13,13) inTownResidentPlacementCatalog; SpawnInteriorResidents alreadyusescatalog beforeMapLayoutCell. Center(13.5,0,13.5),customer side1.5tilesfromcounter z12, clearofbattinglanes z15.3..17.7. Attendant(14,10)unchanged. GeometryJSONtriangleintersectionatvisitorXZreportsflooronly0;result/backupsdocs/validation/BattingVisitor. Compile0errors0warnings andcurrentConsole0errors0warnings;noPlay/gameplay/saves norvisualgameplaytest. Bothstyles usecommonplacement. Addeddataentryonly,noimportantclassrefactor/newmethods,graphupdateunnecessary.


## 2026-12-01 — Tower floors and walls HD (Codex)

User clarified floor/wall textures, not UI floor numbers. Built-in imagegen produced eleven restored sheets from native extracted atlas crops; sources/prompts retained in ArtExperiments/TowerSurfacesHD. tools/install_tower_surfaces_hd.py packs26 overlay atlases (24procedural+t1/t2), preserving exact alpha, all non-surface pixels, combo bytes and normalizedUV layout. Atlas2x, generated surfaces and nativeCLUT relationships; ClassicPNGs untouched. TowerGameController.TowerSurfacesHD.RefreshRetailSurfaceStyle updates cached materials on mode changes. RetailTileMaterial usesBilinear only forHD widths above native1024; Classic/fallback Point. No gameplay/geometry/generation changes.

Offline26alpha/non-surface/source hashes passed; Editor26imports52styleloads26combo tables,208material/cache checks across4style selections,8productionshader3Dcorner previews passed. NoPlay/PlayerPrefs. Compile0errors; Console0errors/1pre-existingUAC0005test warning. Whole-floor gameplay traversal/distant visuals remain ownerreview, not claimed tested. docs/Tower.md, docs/validation/TowerSurfacesHD and regeneratedCODE_INDEX hold evidence. Graphify code-only update completed:30203nodes/88513edges;6pre-existingJSON AST failures preserved priorrecords. FinalConsole0errors/0warnings. Unrelated worktree changes preserved; priorC# edits are one filterline and one eventcall, pre-task backups retained.


## 2026-12-01 — Vivian HD walk and outdoor elevation/portrait (Codex)

Initial report: limp/floating walk.15HDwalkposes3..17 redrawn with built-in imagegen plus4refined front/back contact poses. tools/install_vivian_grounded_walk.py registers headwidth/bodyheight against unchangedHDidle, visible solesPNG330, separate left/rightfoot lanes. SourcePNG/prompts/backups/GIF/alignments inArtExperiments/VivianHD/WalkGrounded-v3. Only15cels changed;24othercels andJSON/native12clips/ticks/FootTapidle preserved. Installer/checker entrypoints reapply newwalk. Offlinealpha/sourcehash andalternatingcontacts passed; Editor384weighted/4modes/2legacyguards,32walkselectors,4walkstyleswaps,32GPUrenders with0px footbaselinedrift andrealApplyBank/idempotence passed. Local player footbounds use FullRect margin+decoded visible alpha, not FullRect.min.y alone. The old Classic-vs-HD silhouette report differs21px: newwalking body scale matchesHDidle instead of prior oversizedwalk; not treated as a failed grounding assertion.

Owner then supplied actualtownscreenshot: Vivian stillfloated andportraitwasClassic. Local sprite tests didnotcover scene placement. Confirmed additionalcause: VivianWalk.cs used Koh TownActorFootOffset=.55 forNPCroots alreadygroundedat0. NewVivianWalkGroundPosition samplesTownTerrainHeight andadds.55onlyforKoh. Vivian spawn/together/return andGhosh arrival nowuseNPC0. GenericPlayStoryWalk, routeprogress andsaves unchanged. TownStories:HD0/1maptoexistingVivian_variant0/1;HD3usesacceptedVivianRetail_variant2(hands-to-cheeks) becauseHDface3assetisabsent, Classic3unchanged. HD0/2/4have3blinkframes,HD1/5four, avoidingmissingcels. No newportraitartgenerated. SeparateScene.cs fixture validatesworldroots/portraitpaths; results tofollow below.

Compile0errors;finalConsole0errors0warnings (earlierpre-existingUAC0005testwarning). NoownerPlay/gameplay/savecontrol. Graphifycodeonlyupdated30236nodes/88526edges;6pre-existinglargeJSONASTfailuresretainrecords. CODE_INDEX updated. docs/Sprites.md andArtREADME describeevidenceandlimits.


Final scene validation:32XZsamples over terrain0/.25/.5 confirmNPCoffset0 andKoh+.55;12portraitroutes/6000ticks/35distinctfiles,17HDdecodes1254x1254 and18Classicdecodes<=128, plus1actualPlayStoryWalk endpoint/enabled-state probe passed. docs/validation/VivianHD/WalkGrounded/scene-result.json. These are isolated EditMode checks; noownerPlay/saves. Graphify30236nodes/88526edges.


## 2026-12-01 — Patty frontal hair consistency (Codex)

Owner selected theLEFT cel ofheads-reference.png, atlasframe3, ascorrect. Keptframe3pixel-identical; frontwalk0..6 andidle3/21/22 sharethat exacthead/hair via rendered-coordinate layerregistration thatrespects priorframeScales/framePivots. Imagegen usedonlyforclosedeyeblinksource, localizedeyeROI for22; approvedhairnotregenerated. Only8cels changed,28others andbodiesbelowneck/entireJSON/native12clips/ticks/Classic unchanged. Special23..25 preserved. tools/stabilize_patty_front_hair.py andinstall_patty_hd/check_patty_hd entrypoints maintainit. Sources/prompts/backup/GIF inArtExperiments/PattyHD/StableFrontHair-v2.

Offlineapproved3/28cels/body/metadata/sourcehashchecks passed. EditorImport,384weighted/4modesswaps/2Classicguards,realApplyBank/idempotence/Servingpassed. Prior27cel scale/foot anchorfixture and8GPUneutralheightspread2passed; this alsodecoded3WeedyHDportraits as incidental regression. Oldgenerallegacyguard assumednikotiti/pool_paty lackHD; correctedtesttoClassic, no runtimefix. New9GPUhaircomparisons512px haveIoUmin96.24%,maxbounds2px(equivalent1pxat256), preservingpriorcalibration; 256minmaxboundsforone-pixelantenna wasunstableunderdownsampling, notusedascriterion. docs/validation/PattyHD/StableFrontHair/gpu-result.json/contact. CompileConsole0errors0warnings,noPlay/saves. No runtimeC# changed; CODE_INDEX regenerated. Graphifyqueryexecutedfirst; noimportantclassrefactortoindex.

## 2026-12-01 — General store items in Koh's home: graphics, dialogue and wallpapers (Claude)
Replaces the 2026-11-26 conversion (sprites without part mirroring, positions one cell off, provisional models for bed/rugs/pictures).

- **Extractor:** `tools/extract_koh_home_goods.py` (sources: `.3dm` captures of the three houses, `Azure Dreams.bin`). Generates in `Resources/Town/Home`: `Goods/koh_goods.json` (original names and descriptions, examination boxes, animations, meshes, replaced cells), the `goods_NN_*.png` strips, the `home_meshes_hN[_wpK].png` atlases and `Wallpaper/hN_wpK/`.
- **Sprites:** 12-byte parts with flags 0x01/0x02 (mirror X/Y), drawn from the last to the first; TV and Light are semitransparent. Animations in records (u16 ticks at 60 Hz, u16 type 2/0/1, pointer).
- **Positions (`town_map_mod_yorozu_item`):** cell (x+8, y+8) in the capture reference frame; sprites at the middle of the cell. The tiger head sits 256/352 units from the corner of the rug. Pictures/scroll/poster at 8 units from the wall, rotated by direction.
- **Meshes:** bed (house 1 only; in houses 2 and 3 the original changes nothing), canopy (per house), rugs 1–3, tiger skin (three pairs of paws: that is how it is in the data) and pictures. Bed, canopy and Carpet 3 replace room cells (`TownInteriorScene.HideCapturedVertices`).
- **Examination (`KohHomeGoodsView`):** facing the object, shows the catalog description (only the types with a box in D_800D2238). Table/plant/TV/refrigerator/stove alternate the animation; washer and light play the startup and stay on until the next examination; the picture closes/opens its eye; "Something" draws one of the 8 reactions at random (one of them floats).
- **Wallpaper:** `scene_load_variant_texture_set` (D_800136B8): house 1 sectors 8047/8053/8059/8065, house 3 8077/8083/8089/8095 (default, 1, 2, 3). House 2 only has sector 8071: the original does not change the wallpaper in it. The swap also applies to the walls built into the bed/canopy. The old color tinting was removed.
- **Adaptations:** rugs overlaid at 0.012 off the floor (original 8/64) so as not to hide Koh's feet; sprite depth pulled to the front edge of the object; Portuguese descriptions translated by the agent.
- **Limitations:** the original fills the cells in purchase order (most recent first); the remake uses the catalog order. Purchased furniture still has no collision of its own. Clothes and Aura Bike do not appear in the house (categories 10–12, as in the original).
- **Verification:** extracted images and offline preview of houses 1 and 3 with the items placed (`extracted_assets/town_objects/koh_home_goods_preview.png`). Pending: compile in Unity and test in Play.

## Interior colliders and door circles (2026-12-01, user request)

- **Cause:** the `heights.bytes` of these rooms is flat inside and outside the walls; there were only partial rectangles in the scene and recovered horizontal surfaces, so Koh walked through walls, left the room on the door side and walked into closets.
- **Solution:** `TowerGameController.InteriorColliders.cs` has, per room, the floor rectangle (everything around it is solid) and the closets/shelves/pots/cages, measured in the captured mesh (`geometry.json`, height range 0.15–1.3). They enter `_townBuildings` (`AdoptInterior`), so they cannot be jumped over. In the houses with the same layout (19–1d, 22, 23, 2c) the list is shared. The arcade mole machine and the two tanks of the batting room are also solid. Dr. Hal's 4 extra shelves collide while they are shown.
- **When placing an NPC in these rooms:** it must stay inside the floor and more than 0.3 from a rectangle (otherwise the prefab resident is relocated). Fon (carpentry) moved from (21,10), outside the wall, to (19,14).
- **Blacksmith door:** from x 14.5 to 15.5, the center of the blue rug; with the wall, the old point did not trigger for anyone walking on the right of the rug.
- **Blue circles:** removed the "interior return", bath, monster hut and casino passage cylinders. The trigger is by position and did not change.
- **Pending:** compile and test in Play. Temple benches (seating), the house beds and some low items can still be walked through.

## 2026-12-01 — Prologue: Univern at the door and Nico's sequence with Guy

- **Owner request:** the familiar that arrives in the rain scene must be a Univern and enter through the door; the childhood scene must follow: Nico asks for help, Guy kneels to talk to her, walks to Koh, Koh backs up 3 steps, Guy kneels and his dialogue appears.
- **Code:** new `TowerGameController.PrologueChoreography.cs` (timings, displacements and distances are remake choreography, not extracted from the disc). `_prologueActing` hides the window and blocks `AdvancePrologue`; skipping (holding cancel) keeps working, and `SetPrologue` ends the act.
- **Childhood scene:** pages 0..3 of `ChildhoodLines` unchanged. Kneeling happens on advancing to page 1; the walk, the step back and the second kneeling on advancing to page 3. The camera slides to the right along with it (`FrameChildhoodPrologue`).
- **Kneeling pose:** Guy's retail field bank (`gy`, 60 frames) only has standing still/walking. `gy_kneel` is a pose composed from HD frame 43 by `tools/build_guy_kneel.py`; the classic version is the same pose scaled down to 96 px with the colors of the original atlas. It is interpretation, not extraction. The dialogue portraits remain the originals.
- **Familiar:** `HatchedFamiliarPrefab(UNIVERN)` via `SpawnActor`, scale 0.75 to fit in the room, pinned to the prologue cast. It enters from outside the door (`HomeEntry`/`InteriorDoorInward`), flaps its wings and lands at `RainCastPosition(19.2, 13.1)`; the camera goes from z 12 to 13.6 (door) and stays at 13. Sounds 0x701/0x706 of page 7 unchanged.
- **Pending:** compile and watch in Play (framing, Univern scale and readability of the kneeling pose in both graphics modes).

## 2026-12-01 — Restaurant spinning pig

- **Resolves** the 2026-11-26 search. The head is in the original data: `TownGeometry` type 0, face list 30 (same mesh in type 38, list 14). It had not been recognized because the preview exporter repeats the UVs of the first face.
- **Origin of the behavior:** town object 95 (`initialize_object_appearance_with_delay`, mesh 30) with `advance_object_state_angle` (+0x20 on the Z angle, modulo 0x1000). The town uses `VSync(2)`, so 30 updates/s (~4.27 s per revolution). `draw_lit_mesh` draws 82 faces.
- **Position:** the post and the stone base were already in `Monsbaiya.obj` (x 88..89, z 78..79, top y 2.5625). The mesh starts exactly at y 2.5625 with origin on the ground (88.5; 0; 78.5). The position comes from the fit with the mesh and from the video, not from an object record read from the disc.
- **Lighting:** matrices of `initialize_person_projection` (ambient 0xB0, color 0x3C0 / -0x100) with the local normal, as in the original, baked into a 256x128 atlas by `tools/build_restaurant_pig_sign.py`. Same asset in both graphics modes; shader `TownCaptured`.
- **Visual reference:** `community/4.mp4` ~346-348 s and the 1080p Let's Play ~2046 s.
- **Note:** the remake town is mirrored horizontally in relation to the videos; the spin was kept consistent with the mesh coordinates (negative yaw in Unity).
- **Pending:** compile and check in Play.

## 2026-12-01 — Rain loop in the prologue

- The rain bed repeated the whole `Prologue704.wav` (3.02 s), which rises from silence in the first second and falls at the end: each turn left a hole.
- Now the start (0–1.25 s) plays once and the stretch 1.25–2.85 s repeats, with a 0.25 s crossfade. Generated by `tools/build_prologue_rain_loop.py` in raw PCM (`.bytes`), so the WebGL codec does not create slack at the seam.
- Two sources scheduled with `PlayScheduled`. The single use of 0x704 on Wreath's scream did not change. Pending: test in Play.

## 2026-12-01 — Koh home bath (original, 3 levels)

Replaces the rebuilt stall (invented wall/tub/objects) with the extracted original.

- **Sources:** TOWN.BIN modules 45/46/47 (0x6FD800, 0x705000, 0x71A000; base 0x80016000), room table 0x800D2FB4 (rooms 63/57/56 → geometries 37/35/33), grid at 0x800D1868 + block bank, VRAM of the banks 0x234000, 0x87C000, 0x898800 and of the type (0x6FC000/0x701800/0x718800).
- **Drawing** (`shaded_tile_rendering_g00594.c`): face chains with the same culling, NCLIP, light of area 12, order of the sort table with the sprites at SZ/4 − 10, semitransparent water and additive frames that scroll in the empty cells. `tools/build_home_bath_rooms.py` exports; `HomeBathRoom` redraws in painter's order (ZTest Always), with no z-buffer: that is what makes only Koh's head come out of the barrel and the water cover to the waist in the bathtubs.
- **Camera:** angle 0xFD80 (33.75° below the horizon), distance 1024 (16 units), focus 512 in 320×240; fixed during the script. Wider screens get black borders (the wide view would show the girls appearing out of nowhere).
- **Script (30 Hz):** level 1 alternates the simple bath (module 45 0x8001601C) and the visit (0x8001605E: Kiku leaves (0x88,0x130), Narder leaves (0x88,0x158); walks of 380/316, 52/60 and 136/102 frames). Levels 2 and 3: "This bath is so relaxing." Koh uses groups 240 (front) and 241 (back). Life is restored at the end.
- **Inferences:** Koh's height in levels 2/3 = 0 (floor rule: the step at −32 passes the stride of 28); text speed = the remake's 42 letters/s; each line finishes writing before the next wait; the choice of the 4 sprite directions is the same as the residents'; cells outside the grid repeat the empty column; the extra floor quad of the cells marked 0xC000 (hidden under the walls at the default camera) is not drawn.
- **Not done:** steam (type 0x90/0x91 emitters in the room data, but the routine that draws them was not located) and water sounds (pBAV banks not investigated).
- **Verification:** offline rendering in Python reading the exported files with the same rules as the C# (the 3 levels, Koh and the girls). C# not compiled and not tested in Play.

## 2026-12-01 — Donation to Nico's fountain (Ghosh and music)
- Source: script in `TOWN.BIN` 0x2CF800–0x2D05FB; native routines in file module 0x2AB800 (loaded at 0x80016000): `8001AE50` = sound command 193 (music disappears), `80018B28` = plays track 17 (used in the three Ghosh scenes at the fountain), `8001AEC8` = restores the area music; Ghosh walks to tile (16,7) and exits to (26,7).
- Order in the donation and in the celebration: music disappears → 31 frames → Ghosh theme → he enters walking → lines → he exits walking → disappears → 31 frames → town music. In the fight with Chero the theme starts after he arrives.
- After the donation the original alternates (flag 3411) between "H H he, he called me Lady..." (first) and "Ghosh seems to be so cultured.". 0 G or insufficient gold: same line "It was stupid of me...".
- Code: `NicoFountainStaging.cs` (scene and music), `Music.cs` (`FadeOutAreaMusic`), `NicoStory.cs` (`NicoAfterGhoshDonation`), `StoryActors.cs` (`SpawnNicoFountainGhosh` with forced position if the cell is occupied).
- Adaptations: entry/exit 8 tiles to the east; the fountain is bypassed only once it is built; instead of Koh taking a step aside, Ghosh stops beside him. Not done: in the celebration the original has Nico leave together with Ghosh.
- No compilation/Play.

## 2026-12-01 — Picket's theft and the thief's escape

- **Original (decomp + DUNGEON.BIN):** `select_creature_action_and_target`, case `MONSTER_PICKET`: empty-handed, a single 1/2 roll per monster; facing Koh, action 0x8009. The action picks an item at random from the bag (`move_eligible_item`; equipped and protected items make it fail) and shows the theft or the failure message. State 0x17 (overlay table at 0x80162F60) runs `update_movement_destination_selection_recovery_animation`: lunge toward the target, retreat, sound 0x80E, 2 MP; then, for an enemy Picket, a turn and **teleport to another room** (sound 0x705). With the item, the original uses action 0x800B (walks the room route; in a corridor it turns its back if pressed against the wall) and does not attack.
- **In the remake:** the theft (rule and messages) already existed. New: the lunge and retreat animation (0.45 s turn), sound 0x80E and a cost of 2 MP.
- **Escape (rule requested by the user, adaptation):** instead of the teleport, the thief flees on foot. `TryPlanThiefEscape` measures the walking distance to Koh and picks a place it reaches before him, preferring open ground and avoiding dead ends; with Picket's 'Quick' it walks 2 cells and may turn. With no better place it stays still; it attacks only if cornered (Koh or an ally in reach and no way out), in any of the 8 directions. Confused, blind or under the Sacred Bell follows those states' rules and does not attack. When defeated it returns the item to the ground (as before).
- Backups in `docs/validation/PicketTheft/Before/`. Pending: compile and test in Play.

## 2026-12-01 — Missing passive traits

Request: implement the monster traits that were missing according to the documentation. The others already worked.

- New `TowerGameController.MonsterTraits.cs`: `ConservedMpCost`, `IsTraitProtected` (active familiar protects Koh and the other familiar), `ResistsZuBark`, `QueueViperAttackDown`/`ResolveViperAttackDowns`.
- MP Conservation (0x100): half, rounded up, on every MP spend. `NativeSpellCost(spell)` now returns the base cost; the reduction happens only in `SpendMonsterMp`. Available-MP checks use `ConservedMpCost`.
- Steal-proof (0x80000): `TryStealPlayerItem` fails with Griffon/Grineut active.
- Roar-proof (0x40000): ignores the paralysis of the wild Zu's bark.
- Viper: a melee hit reduces ATK by 1 (rand % of the target's luck < 16, minimum 1, sound 0x615); 0x4000 blocks it. English retail messages decoded from DUNGEON.BIN; the Portuguese versions are a translation.
- Retail dungeon text: file = 0xA3000 + (address - 0x80088760); byte 0x51 turns on dictionary mode (table at 0x800E03EC, 2 bytes per index, starting at 1) and 0x00 turns it off/ends.
- Guide vs original divergences (original kept): Noise only resists MAGIC_BIND; 0x4000 is only resistance.
- Pending: compile and test in Play. Menu abilities and special diets remain outside this work.

## 2026-12-01 — Enemies without secret magic

Request: enemy monsters with a secret magic must not use magic (e.g. Cyclone).

- `PrepareMonsterSpell` uses only `nativeSpellId`; the use of `hiddenSpellId` was removed (spell guide 1.4: the magic stays hidden until fusion reveals it).
- They stop casting: Noise, Baloon, Dreamin, Volcano, Cyclone, Barong, Weadog, Stealth, Naplass, Zu, Killer, Tyrant, Golem, Maximum.
- Unchanged: species abilities (Cyclone/Zu paralysis, Mandara's spin etc.), innate magic, familiars and revelation by fusion (`InheritFusionSpells`).
- Pending: compile and test in Play.

## 2026-12-01 — Wind Crystal animation (return magic)

Request: implement the wind crystal animation the same as the original.

Sources: `create_five_point_effect`/`update_five_point_effect` (effect/screen/menu.c), `update_return_magic_ascent`, `create/update_orbiting_teleport_effect`, `begin_return_magic_for_player_and_familiars`; shared charge textures from DUNGEON.BIN (TPAGE 0x1C, CLUT 0x7E02).

- 30 ticks/s. Pentagram + circle lying on the floor (68 px, 2 native units per px), length 0→31; the drawing is a window over the animated glow (D_800DF45C, 8 frames × 2 ticks, scale 2.5). Sound 0x704.
- Tick 31: sound 0x603; 4 additive beams per tick (color 0x208020, width 16, height 0x120, radius 64, life 16) until tick 79, with fading from 64 on.
- Koh: random vertical black streaks (up to 96) for 33 ticks; then it fades 1/8 per tick, narrows to 1/4 and rises accelerating 4 units/tick².
- Familiars: they enter a crystal (D_800DF630) that grows in 16 ticks and orbits Koh until the scene change (sound 0x802, which previously played on item use). Color, transparency and visible familiar: see the elevator section below (the first version, always blue and with the familiar hidden, was wrong).
- Adaptations/inferences: without Koh's native poses (item and anim 0x24); ascent duration (30 ticks) estimated.
- Not done: the original block on floor 40 (message D_800E1375).
- Checked: pentagram preview in `docs/validation/WindCrystal/circle_preview.png` (Python port of the drawing), key balance and diffs. Pending: compile and test in Play. Backups in `docs/validation/WindCrystal/Before/`.

## 2026-12-01 — Familiar crystals in the elevator (and a fix to the Wind Crystal)

Request: when the elevator rises the familiars enter a crystal that orbits the elevator, translucent so the familiar can be seen inside.

Sources: `update_floor_exit_transition`, `create/update_orbiting_teleport_effect`, `draw_linked_mesh_chain`, `transform_mesh_and_append_draw_packets` (effect/dispatch.c), `actor_event_values` (D_800DCED4), `get_entity_class`.

- Single class `FamiliarCrystal` (`TowerGameController.FamiliarCrystal.cs`), used by the elevator and by the Wind Crystal.
- Octahedron D_800DF630 (ring radius 24 at height 16, tips 52 and -20; 64 = 1 cell). 16 ticks: width 0→1, height 2→1. Then target = Koh + 1 cell at the angle, height 0..2, approach of 1/4 per tick, angle +0x40..0x5F, spin -0x80; starting on opposite sides.
- Color by element: no element yellow, fire red, water blue, wind green; saturation per vertex according to depth (the front is lighter). The blue colors baked into the mesh are overwritten in the original.
- Semitransparent (50/50), familiar visible inside at half size. Sound 0x802.
- Remake adjustments: continuous shrinking to half (the original goes to 1/4 and jumps to 1/2); tall sprites may reduce to as low as 0.35; the ground shadow is hidden while in the crystal; platform wait = 16 ticks. Platform curve and sound `Tower/ElevatorAscent` kept. Earthquake and the Go Up trap unchanged.
- Checked: key balance, diffs and references. Pending: compile and test in Play. Backups in `docs/validation/ElevatorCrystal/Before/`.

## 2026-12-01 — Beldo scenes as in the original

Request: show the images in Beldo's dialogue as in the original and fix whatever was missing.

Sources: scripts in `DUNGEON.BIN` (the 31F appearance from about 0x1274800, repeated every 0x6000 bytes; the confrontation about 0x135CD00; the ending about 0x135E300), image functions 0x8016F834..0x8016FAFC, script VM in `engine/script` and `display_speaker_name_plate`.

- Confirmed codes: `57 NN` speaker name/portrait; `1C NN VV` expression only for the next plate (afterwards it returns to the default); `53 NN VV` changes the default; VV=FF no portrait; `09 00` instant text; `1D` voice XA; the page only turns after the voice ends. (Corrects the old note that `1C` held until the end of the script.)
- 31F: 14 original lines in place of 2 invented ones.
- 40F: 3 opening lines that were missing; 18 illustrations (128x128 at x=96,y=10 of 320x240; the previous one rises 8 px/tick for 17 ticks and drops behind the new one; the last rises 20 ticks); voices 1..6; sounds 0x601/0x602/0x605; portraits from the original, hidden in the flashback.
- Ending: the original lines of Kewne and Beldo with portraits, and the choice "Até que um que fala não é nada mau" / "Traição não se perdoa". Refusing removes Kewne (party, bag and lodging), takes him out of the home reception and stores flags 0x1391/0x1392 (interpretation of routine 0x800F6490).
- Kept from the remake: triggers (proximity; the rescue requires Kewne alive), the direct victory page and the reward (Seraphim + egg).
- Not recreated: the actors' poses between the lines (there is a short pause).
- Tool: `tools/extract_beldo_scene.py` (images and voices in `Resources/Tower/Retail/Beldo`).
- Checked: key balance and references. Pending: compile and test in Play. Backups in `docs/validation/BeldoScene/Before/`.


## 2026-12-01 — Title crystal and remaining tower elements HD (Codex)
Title crystal imagegen14frames7x2 installed via AssetMode overlay3584x1024; native timing and Classic448x128 unchanged. TitleMainOptionCount3 removes Gallery row/keyboard/dispatch; invalidfourthselection guarded. RefreshTitleCrystalStyle updatescachedtexture. EditorTitleCrystalHD validation14UV/4styles/timing/3options passed.
Tower:26wateroverlays256px,26existing2xatlaseswithregisteredpage99U0..95/V0..127motifs+firstfloorpage98top128square;nativealpha/UV/combo/Classic/priorHDoutsidepatch preserved. WaterRepeat/BilinearHD/PointClassic/cacheoffsetsrefresh. imagegen sources/prompts/backups ArtExperiments/TowerElementsHD;installer+checker+docs/Tower.md. Existingtrapicons/flames/naturalfoliage/particles retained. NewTowerObstacleArtView facetedrock/beveledice+painted512textures,styleevent/cache/cleanup,roots/physicsunchanged;iceHDmesh-.55worldcompensatesKohCellPositionfootbias,Classiccube/tint/offset preserved. Shaderlightpoolswarmup included. FirstshaderundeclaredLightPoolsfixedcorrectinclude;earlypreviewleaked2Plane/2PreviewlightremovedbypreciseagentinspectionandfixturechangedPreviewRenderUtilityonly.
Offline52water/atlasfingerprints,seams,alpha,unchangedHDregionspassed. Editor26atlasimports52loads26tables;water104bindings/styles/offset16nativeupdates0bytes256calls8GPU;nativegeometry12GPU;obstacle8style+8actualfactorycache/lifecycle/ground+4GPU2anglesbothstyles passed. Recompile0errors/preexistingUAC0005warning;latestup-to-date0errors0warnings. Historicalpreviewwarningsnotruntimeerrors. NoPlay/PlayerPrefs;fulltraversal/WebGLnotrun. Graphify30547nodes89496edges896communities;6preexistingJSONASTfallbacksretained. Docs and index updated.

## 2026-12-01 — Positioning and decision AI for monsters and familiars
Request: make the behavior as close as possible to the original; familiars got lost when Koh walked diagonally and enemies did not attack diagonally.
Sources: `azure-dreams-decomp` (`update_actor_proximity_flag`, `select_creature_action_and_target`, `choose_best_eligible_entry`, `choose_usable_ability_or_attack`, `check_diagonal_side_height`, `choose_and_step_actor_path`, `select_actor_route_target`, `get_rounded_facing_and_rounding_flag`).
- Causes: Manhattan distance (a diagonal counted as 2) in contact, in attack and in pursuit; the Core's turn solver blocked diagonals next to a non-walkable block (only Koh was exempt).
- New `TowerGameController.ActorAI.cs`: distance in squares (Chebyshev), perception with hysteresis (regains it in the same room or at less than 3; loses it from 6 outside the room), a hit in the 8 directions (height lower than 2 blocks, no wall beside the diagonal), step loop 0/±45/±90/±135/180, door-to-door and along-corridor route, target choice (same room; in a corridor only a neighbor), open corners only during `ResolveTurn`.
- AI values in the original (mapping inferred from the menu texts and the `switch`): 0 aggressive, 1 direct, 2 magic support, 3 follow, 4 stand still.
- Orders: Stand still only strikes a neighbor; Follow does not attack; Prefer magic heals at low HP (max/(level/2+2)), protects and mixes with Koh's hit; Direct seeks a target at less than 3; Aggressive seeks within the room (corridor less than 4) and uses offensive magic in 1 of 4 turns; Koh sleeping/paralyzed/frog makes the non-aggressive orders become Direct; a familiar with no contact wanders. Blind only walks. Mix Magic is a remake feature, kept.
- Adaptations: monsters plan from nearest to farthest from Koh; the chance (21,25%) and range 2..4 of the magics are kept; species logic, thief, sacred bell and Troll's ranged attack are kept (in the original the Troll needs a bow); scripted duels always aim at Koh.
- Not ported: an enemy monster's self-heal; a confused hit striking its own side.
- Updated tests: `FamiliarTurnSequenceTests` (includes diagonal contact) and `TowerMovementIntegrationTests`.
Checked: key balance, references and a Python simulation of the diagonal formation step (no loss of contact). Pending: compile, run the tests and test in Play. Backups in `docs/validation/MonsterAI/Before/`.


## Interior objects and HD dishes with volume (2026-12-01, Codex)

- TownInteriorScene.HdObjects registers 777 overlays in 42 rooms, by exact topology of the native tiles; it preserves palettes, alpha, UVs, wallpaper and shared materials and restores Classic. The InteriorObjectSurface shader adds soft relief; recessed panels/frames/painted shadows reinforce closets/shelves. It keeps the alpha cutout, background key and KohWallFade of TownCaptured so as not to create black areas or block the camera. No change to collision/geometry.
- Bottle/Glass/TableProp/SmallCloth have imagegen art up to 2048px and native bounds/pivots. TownObjectSpriteView does the swap via AssetMode, caching and destroying its own sprites, with no Update.
- Source of the original dishes located in the Davias rip 128x71 in .tools/extracted_assets/spriters_resource; the 512px image inside Assets was painted interpretation, not a Classic source. tools/install_restaurant_dishes_hd.py imports 12 arts/15IDs; sushi shares the platter across all four colors. The food-ID association is visual inference, not a decoded VM table. HD in a 3/4 view with a thick rim/raised food; they are sprites with a sense of volume, not new meshes.
- Patty serves the chosen ID; Dar/Bet/Hunter use three distinct random choices from the ten dishes priced strictly under 300G; the Hunter's glass also uses original/HD art. The PattyAloneInRestaurant guard keeps hiding dishes.
- Validated outside Play:777links/6044stylechecks/1510native slots preserved;8GPUrooms+8closeups;15IDs/60style/30cache/3000orders/16props. Compile0errors,1pre-existing UAC0005 warning. No PlayerPrefs writes. Details/limits docs/HD-Art.md and HD-Art.md. Separate animated purchases from the general store keep the native pipeline; this batch restores furniture of the captured rooms.

- Final validation:4GPUviews of the15dishes over a table at .78;AlphaClip real13196background pixels/22503opaque,0Shadererrors;8GPUrooms rerendered after the fix. Graphify30640nodes/89856edges;index415C#/269Python/301folders updated.

## 2026-12-01 — Species abilities, self-heal, confused hit and Troll

Request: Dreamin puts the target to sleep with hypnosis, Volcano/Snowman and the other monsters with their own actions (e.g. Weadog throws meat and steals MP) as in the original; Troll does not attack from afar without a bow; port the enemies' self-heal and the confused hit on its own side.

Sources: `dungeon/actor/select_creature_action_and_target.c`, `dungeon/monster/*`, `feed_actor_restore_mp`, `has_low_actor_mp`, `apply_attack_power_and_element_effects`, `distribute_experience_and_report_gains`.

- New `TowerGameController.SpeciesAbilities.cs`: Dreamin, Zu, Mandara, Noise, Cyclone, Blume, Baloon, Saber/Snowman (they break obstacles) and Weadog (meat), for wilds and (except Blume) as a familiar command. Glacier now casts an ice block that rolls and pushes (it replaces the wall). Table in `docs/Monsters-Familiars.md`.
- In the original Volcano creates a common stone (there is no fire stone) and the one that uses ice is Glacier; Snowman only breaks obstacles. Weadog's MP theft was not found: the 1/4 drain requested earlier is kept.
- Meat item: with less than 64 MP the monster/familiar goes to it and eats without recovering MP (as in the original); given by hand it recovers 10 MP. Anorexia refuses any food.
- Self-heal: Battnel and Nyuel (DeHeal) at low HP. Confused (wild or familiar) hits any neighbor; a monster that defeats a monster keeps the experience.
- Troll only attacks from afar with the Bow Gun, no roll.
- Adaptations: adjacent target instead of the cell ahead; wild abilities disabled when confused; the AI mapping on the Zu's bark is inferred; the ice block's elemental affinity was not ported; visuals reused and messages are new.
- Missing: the commands of Golem, Tyrant, Killer, Stealth, Pulunpa and Blume.

Checked: static review (keys, duplicate names, DLL types and signatures). Pending: compile and test in Play. Backups in `docs/validation/SpeciesActions/Before/`.

## 2026-12-01 — Color warning in the credits video

Request: the warning "Color primaries 0 is unknown or unsupported by WindowsMediaFoundation" in `StreamingAssets/Media/Ending/Credits.mp4`.

- The file did not declare the color primaries. Marked as BT.601 (what best reproduces the original sprite sheet) without re-encoding; frames and audio identical.
- `tools/build_credits_video.py` now writes the same tags.

Checked: ffprobe and video/audio hashes. Pending: confirm in Unity that the warning is gone. Backups in `docs/validation/CreditsColor/Before/`.

## 2026-12-01 — Tower tile choice

Request: check whether the tile used in each part of the tower follows the original; some of the floor looked wrong.

- Designer (`TowerGameController.RetailFloorMesh.cs`): faces, UVs, CLUT and occlusion checked against `render_map_cell_mesh.c` in geometries 29/2A/2B; no difference in the choice of faces.
- Cause of the wrong floor (Redesigned mode): the HD color transfer (`colour_variant`) kept the color and design of art generated in other palettes. Now each 32x32 tile uses the original color/shape and only adds painted detail where it matches. 26 atlases rebuilt; Classic untouched. The look is closer to a smoothed enlargement.
- Water: 11 themes now enlarge the original frame (the generated art had a different design).
- Generator: `ClearRegion` cleared a shifted column (`clear_region_grid_rectangle` uses a base one cell to the left). Elevator of the random floors: the cell is now 0x20 below, as in `place_random_floor_elevators`.
- Inference/adaptation: Second Tower floors keep their own texture variant from the port.
- Checked: cell types, borders, height patches, pillars, corridors, room entries and floor checkerboard against `generate.c`; numeric measurement and visual comparisons of the textures. Pending: compile/play; the path test (`mark_path_through_neighboring_tiles`) and the extraction of the fixed layouts were not re-checked line by line. Backups in `docs/validation/TowerTiles/Before/`.


## HD interiors: floors, walls, planters, cages, tables, pillars and stage (2026-12-01, Codex)

- Imagegen:19sheets with293floor/wall topologies + cage, Fortune cloth, altarJorda stone, set3pillars/ceramic and waxedwood. tools/install_interior_details_hd.py integrates1331atlases1024 in42rooms/13575patches, preserves alpha/originals/HDpixels outside the islands. Backups/manifests/PROMPTS in ArtExperiments/InteriorDetailsHD and InteriorSurfacesHD. Reuses TownInteriorScene.HdObjects/AssetMode, with no C#runtime/collision/UVs change.
- Cages MonsterShop page6CLUT29327/UVx64y96; Fortunecloth page150CLUT28992/x96y0..64; altarJorda page21CLUT28739/x64y224; blue/white planter base librarypage21CLUT28865/x224y128 and variants; pilaresTemple2slots33..40 explicit (CLUTs29126..29133), including palettes whose color collapse prevents an exact signature. The existing InteriorObjectSurface shader keeps the alpha cuts and the wall/camera.
- Correct stage confirmed by TheaterStageCentre(26.5,1,14.5), TheaterStage.cs: surfaces3/8/15/16/17/18/33 aty1, floor x19..33/z9..19. Waxedwood applied only in these7islands; initial candidates aty3/3.25 were furniture and had their pixels restored. Classic sources intact. The wood uses a painted/satin sheen, not a new reflections system.
- EditorNoPlay:1511stylechecks/1354HDassignments,510floors+170walls with none missing,hashgeometryUVpreserved;1331imports/2662platformchecks;84GPUrooms+28GPUobjects+14GPUstage. Offline1331SHAalpha. Compile0errors,Console0errors1preexistingwarning;noPlayerPrefs. Arcade 3-color black background and external pages10/13kept. docs/HD-Art.md. There was no in-game/Play review.


## 2026-12-01 — Building exteriors HD (Codex)

Imagegen repainted191 exterior motifs in12 reference grids plus5 door styles. Installed155 HD atlases/282 native identity bindings/5262 patches under Resources/Reimagined/Town/BuildingExteriors. New BuildingExteriorArtCatalog maps actual Texture2D identities (not ambiguous CLUT filenames); TownExteriorArtView swaps indexed property blocks after town construction/facade/doors, retaining original materials and Classic blocks. No Update, geometry, progression, collision or door-animation changes. Tools prepare/install/check_building_exteriors_hd.py; full details docs/HD-Art.md.

Offline source hashes/alpha/untouched regions passed. Actual125 runtime town materials resolve to inventory sources. Editor catalog/import/lifecycle checks and4 style swaps passed;10 city GPU views plus24 construction GPU views/104 slots passed and inspected. HD mipmaps/trilinear/aniso4 preserve alpha coverage; native imports untouched. CLI1.1.0 current; compile0errors, finalConsole0errors/1preexistingwarning. Graphify30741nodes updated (12largeJSON AST warnings preserve priorrecords); CODE_INDEX regenerated. No Play, PlayerPrefs writes or WebGL build. Previews are isolated captured geometry, without runtime Cherrlrepair/proceduralvegetation/door animation.

## 2026-12-01 — Town performance and door transition

Request: performance improvements in the town and a smooth fade-out/fade-in when entering or leaving a building.

- Town collision (`TownSurfaceIndex` in `TowerGameController.RetailTown.cs`): walls (621), the bridge (198) and rocks (54) go into buckets of 2 units; each query tests only the nearby triangles (same order and same result).
- `ActorGroundShadow`: the ground height is only queried when the actor moves or every 20 frames.
- Natural vegetation: ~80 plants combined into meshes per 32-unit block and material (fewer draw calls; same world positions, wind unchanged).
- Doors (`TowerGameController.DoorTransition.cs`): it darkens over 0.22 s while the room loads, swaps with a black screen and brightens over 0.4 s with Koh already free. The duration is a remake adaptation, not from the original. Scenes with their own black screen (prologue, Beldo's return, Vivian's walk, the race, the return from the tower) do not change.

Checked: static review (names and returns). Pending: compile, play and measure in WebGL. Backups in `docs/validation/TownPerformance/Before/`.

## 2026-12-01 — Reunion with Kewne on floor 40

Request: if Koh does not forgive Kewne, on the next trip to the tower he is lying on floor 40 with no MP; throwing an herb or fruit at him restores MP, he thanks you and returns.

- Remake-only content (`TowerGameController.KewneReturn.cs`): he appears at Beldo's spot, lying down and flashing blue, until he is rescued.
- Only a thrown herb or fruit wakes him. Line: "I knew you would come back! Thank you so much!" / "Eu sabia que você ia voltar! Muito obrigado!".
- He returns with the saved level, stats and nickname, HP/MP full; he goes to the bag or, with no space, to a Monster Hut slot. With no slot in either, the throw is refused and the item stays in hand. Flag 0x1392 is cleared.
- Saves where he had already left before this change get a level 1 Kewne. The floor arrival message is a remake addition.

Checked: compile in the Editor (log without errors). Pending: play. Backups in `docs/validation/KewneReturn/Before/`.

## 2026-12-01 — Nico leaves with Ghosh at the fountain celebration

Request: make the two of them leave, as in the original.

- Nico follows Ghosh along the same path around the fountain and both are removed at the end (`NicoFountainStaging.cs`, `GhoshStory.cs`). The 1,2 block distance is an adaptation.

Checked: compile in the Editor. Pending: play the scene. Backups in `docs/validation/NicoGhoshLeave/Before/`.

## 2026-12-01 — Steam in the bath and on the plate

Request: steam in the bath scene (free to invent) and a little steam on Koh's plate when Patty serves.

- Remake addition: `SteamPlume.cs` + `Resources/Shaders/Steam.shader`. In the bath the amount grows with the house level. In the restaurant only Koh's plate gives off steam, on any plate (including cold ones), while it is on the table.

Checked: compile in the Editor and of the shader. Pending: see in the scenes. Backups in `docs/validation/Steam/Before/`.

## 2026-12-01 — Smoother prologue angel scene

Request: improve the clouds and make the scene less blocky and smoother.

- Clouds (`TowerGameController.Prologue.cs`): new repeatable, distorted gradient noise, bluish shading and three layers at different speeds.
- HD angel: the glow had transparency in square blocks; it was redone with a smooth falloff, keeping the pixels of the character and the halo (`tools/smooth_opening_angel_aura.py`, requires scipy; run once after repacking the atlas and then `measure_opening_angel_alignment.py`). The Classic atlas did not change.

Checked: previews outside Unity. Pending: see the scene and the cloud generation time in WebGL. Backups in `docs/validation/PrologueClouds/Before/`.

## 2026-12-01 — New particles (smoke and purple pixels)

Request: better particle effects in place of the default smoke and the purple pixels.

- Cause: the materials of the 6 prefabs in `Assets/Resources/FX` have no texture; each particle became a solid square.
- `ParticleFxLibrary.cs` builds smoke, dust, magic, lightning, fire and water in code and the pool uses that version in place of the prefab (applies to Classic and Reimagined). New shader `Resources/Shaders/ParticlePuff.shader`; glows, stars and rings use `DustMote.shader`. The prefabs stay as a fallback in case the shaders do not load.
- Reimagined only: smooth magic/impact orb in place of the 9x9 pixel sprite, and a particle burst on the explosion trap (same duration).
- Visual created for the remake, it does not come from the original.

Checked: simulated preview outside Unity and static review. Pending: compile, see in the town and in the tower, WebGL. Backups in `docs/validation/ParticleEffects/Before/`.

## 2026-12-01 — Rare item glow without blockiness
Request: "improve the bloom of the rare items, it is still blocky".
- Cause: the halo (HDR sprite + bloom) was drawn inside the 480p/240p grid and upscaled with a point filter, so it turned into blocks.
- Now `Resources/Shaders/RareGlow.shader` is a pass of the `AzurePostProcessFeature` after the upscale, at the camera target resolution: smooth falloff, thin twinkling star, "screen" blend (no blown-out disc), weaker over the item, hidden behind walls by depth, with dither. Up to 16 per frame.
- `GlowHalo.CollectScreenGlows` delivers position/radius/color; the old sprites stay hidden while the pass runs and come back if it does not run. Applies to rares, eggs and quest items. Braziers and the overall bloom did not change.
- Remake effect (the original does not have this glow). The glow stays smooth over the pixelated image and does not go through fog, vignette or retro quantization.
Checked: preview in Python (simulation, outside Unity) and code review. Pending: compile in Unity and see in game (position over the item, walls, 240p/480p/Native). Backups in `docs/validation/RareItemBloom/Before/`.

## 2026-12-01 — Trap sounds identical to the original
Request: "fix the trap sound to be exactly the same as the original".
- Origin: trap table `D_800DF2A8` and `src/dungeon/effect/trap.c`; there is no generic trigger sound. 0x614 belongs only to the Up trap; 0x614 and 0x615 did not even have WAVs (they stayed silent).
- Per trap: Up 614; Chaos 611; Slow 615; Sleep 520; Blind 612; Poison 608; Frog 613; Seal 70A; Teleport 705; Rust 615 only if equipment rusts; Bomb 817 + 601 if it hits; Impact 50D, 701 on tick 12, 601 on the fall (tick 23, 30 ticks/s); Prison 50D, 701, 612; Reverse 818 when turning and when returning; Crevice/Elevation 818 four times (every 8 ticks) on the change and on the return; Awaken silent. The Down trap is from the remake and uses 818.
- Chaos, Slow, Sleep, Blind, Poison, Frog, Seal, Prison and Rust stay silent when the target (not Koh) is off screen (flag 0x8000 interpreted as off screen).
- Audio: `tools/render_trap_sfx.py` generates `Sfx/Retail/Trap*.wav` as the SPU plays it (block loop, ADSR envelope, driver tuning and volume, Studio C reverb on 817/818). Approximations: computed gaussian interpolation, simplified reverb resampling filter, reverb depth from initialization (0x3C00).
- Code: new `TowerGameController.TrapSounds.cs`; `Traps.cs`, `ItemEffects.cs` (RustEquippedGear returns bool), `Movement.cs` (end of Reverse). The Impact rock now falls on the original timing.
- Out of scope: the other WAVs in `Sfx/Retail` continue to be generated without envelope by `extract_retail_sfx.py`. Several original traps can fail by draw (no sound); the remake only draws on Prison and that did not change.
Checked: selectors and timings against the decomp, sound banks confirmed by the SLUS table, WAVs generated and measured, static review. Pending: compile in Unity and listen in game. Backups in `docs/validation/TrapSounds/Before/`.

## 2026-12-01 — Horse race ported from the original
Request: controls identical to the originals when Koh rides, other jockeys with the Nyuel with jockey texture, race menu to the system design standard.
- `NyuelRaceSimulation.cs`: tick-by-tick port (30/s) of the race from `TOWN.BIN`: ○ advances (repeated tapping trots faster), × retreats, △ jumps, left/right turn; track, obstacles, checkpoints and rival routes read from the original.
- Original rules: 4 laps, it ends when 2 horses complete them, the record is the best lap (`racetrack.best_lap_ticks`), counting while the camera rotates, camera behind the horse.
- Rivals (and the 1st horse in spectate mode) use `Monsters/RetailActions/monster_0e` / HD `NyuelMounted` with the fire/water/wind palettes; Koh's horse and the lobby ones stay without a jockey.
- Ticket and result menus, HUD and Silver's instructions (original text with the current keys) follow `docs/Runtime-and-UI.md`.
- Adaptations: keys E/Q/Space, camera distance 10, fourth horse in spectate mode, order of the 2 who do not finish. Original race sound effects not ported.
Checked: track data over the captured geometry and simulation in Python (rivals complete the 4 laps in ~61 s, 200 races). Pending: compile in Unity and test in Play Mode. Backups in `docs/validation/Racetrack/Before/`.

## 2026-12-01 — Confrontation with Beldo on floor 40
Request: Beldo laughing animation in combat, model with the Kewne arm holding the sword after the dialogue, and the last egg with the magic symbol glowing in the center of the room.
- Original art and sound extracted by `tools/extract_beldo_boss.py` (bank 56 of `DUNGEON.BIN`): `Resources/Tower/Retail/Beldo/Boss.png/.json`, `Symbol.png`, `Sfx/Retail/819.wav`. Used in both art modes (the HD has neither the arm nor the sword).
- Dialogue: fusion (43 frames), gesture on "The blood is yours", after "Break this spell!" he turns to the center, summons the sword (frame 26 releases the seal, 31 takes the sword, 36 plays 0x819, 44 stays with the sword). In the rescue he trembles and Kewne separates.
- Combat: standing still with the arm, he laughs for 18 frames every 60–123 frames.
- Room: additive 3×3 circle spinning and pulsing, Hikewne egg floating (32 ± 8, 80-frame cycle), sword stuck in the ground at (32,33) that blinks; the center stays closed during the fight.
- Changes to follow the original staging: Beldo starts at (32,37) (previously 32,24) and the camera arrives at the floor rotated 180°, focusing Beldo in the introduction.
- Adaptations: the dialogue still starts by proximity (≤ 8 tiles, the original starts on arrival); the one-tile step before the summon and the special hit were not ported; the moment the sword disappears from the ground (frame 31) is inferred from the poses; the egg on the ground is scenery, the reward still comes on victory.
Checked: extracted poses against the decoding, upscaled sprites, positions in the floor layout, static review. Pending: compile in Unity and test in Play Mode. Backups in `docs/validation/BeldoCombat/Before/`.

## 2026-12-01 — Memory/format optimization (WebGL)

Request: check compression/file format, preloading and RAM improvements.
- Audit: Resources/Reimagined has 1,37 GB of PNG (Town 1,0 GB, Monsters/HD 255 MB); in the WebGL profile almost everything was RGBA32 without compression (~16 GB if everything loaded; the WebGL limit is 2 GB).
- 1716 large textures moved to DXT5 in the WebGL profile (`tools/compress_webgl_textures.py`, `--revert` undoes it). Dimensions kept because the HD atlas JSON validates the size; the `_VariantMask`, `_Lut_` masks and pixel art were left out.
- `TowerGameController.MemoryTrim.cs`: on every `ClearGenerated` it clears the static HD mask cache. An extra `Resources.UnloadUnusedAssets` was removed: it unloaded textures held only by MaterialPropertyBlock (exteriors and interior objects turned gray).
- Audio was already ok (Vorbis, CompressedInMemory, music in StreamingAssets).
Checked: target count and backups (1716). Pending: compile in Unity, reimport and look for compression artifacts, measure RAM in the WebGL build. Backups in docs/validation/WebMemory/Before.


## 2026-12-01 — Fountain, ramp and plaza HD; parabola transparency (Codex)

27 imagegen motifs integrated into 154 atlases/292 aliases/487 patches, keeping alpha and prior HD outside the islands. Final catalog 328 sources/176 overlays. Fountain/blue-white floor/walkway access checked in 8 GPU views + 4 flows/4 swaps; geometry UV and SHA of fountain.bytes intact. TownWater uses AuthoredAtlasSize to preserve 32 logical texels/flow with a 1024 atlas; Classic keeps the native path. The HD parabolic jet has its final alpha multiplied by .45 (55% less opaque), the Classic basin intact. docs/HD-Art.md contains limits, evidence and commands.

Editor final outside Play/not compiling/failed false/shaders without error/Console 0 errors 1 preexisting warning. Earlier Recompile CLI timeout; the fixture run and the later editor state confirm compilation. No Play/saves/WebGL build. WebGL DXT5 compression of the 176 atlases confirmed preserved; the importer adapts DXT5 WebGL/RGBA32 Standalone. Code index and Graphify 30763 updated.


## 2026-12-01 — Giant gray block in the shop (Codex)

Read-only inspection of the renderers found a root Cube object of the ReimaginedDemo, center (16.5,1.5,11.5), scale (5,5,5), Cube mesh, URP/Lit material without texture, only Transform/MeshFilter/BoxCollider/MeshRenderer. It matches the block in the capture. YAML audit of Scenes/Prefabs did not find the object or fileID 1948478435: transient session object, unknown origin, it will not be attributed to the HD art. Only that object was disabled with exact guards on name/position/scale/scene/material/absence of scripts; reversible operation, saves/input/gameplay not driven. docs/validation/GrayCube/result.json records 1 object. Later check found zero test Cubes visible; Console 0 errors 0 warnings/compilationFailed false. No script, asset or Scene file changed; there is no persistent patch to apply. If it reappears, investigate the creator; independent of MemoryTrim (the removal of UnloadUnusedAssets is already documented by Claude).

## 2026-12-01 — WebGL loading: HD art in streaming

Request: do not block the player with the asset download on WebGL (move to StreamingAssets, pre-download, loading icon, smaller masks, Brotli, paths for TinyPNG).
- HD atlases of monsters (+ masks), interior and exterior objects (1628 PNG, 1,1 GB) left Resources: they are now DXT5 + gzip in `StreamingAssets/HdArt` (358 MB). Generator `tools/build_streamed_hd_art.py`, manifest `Resources/Reimagined/hd_streamed.txt`, originals in `docs/validation/HdMove/Originals` (`tools/move_streamed_pngs.py --revert` puts them back).
- `StreamedTextures.cs`: on WebGL it downloads in the background and returns null until it finishes (the classic art shows in the meantime and the views swap on the `Ready` event); in the Editor/standalone it reads from disk immediately (PlayerPrefs `ad_stream_async`=1 forces async mode for testing). Pre-download: title (exteriors + Koh's house) and town (monsters, then interiors). The skip icon in the top right corner pulses 100%→20% while something is loading.
- Variant masks reduced to half; WebGL compression switched to Brotli (it requires HTTPS and `Content-Encoding: br` on the server).
Checked: blob sizes vs. the mip chain, test decoding with Pillow (PSNR ~30 dB). Pending: compile in Unity, test in Play Mode (with `ad_stream_async`=1) and in a WebGL build, compare the visual quality. Backups in docs/validation/HdStream/Before and docs/validation/HdMove.

## 2026-12-01 — Windmills, piggy and interior HD details
imagegen art of 7 windmill motifs, wood/canvas of the blades, atlas of the piggy and 246 motifs from 16 sheets of the interiors. Applied 51 exterior atlases and 965 interiors/42 rooms/13137 patches; existing InteriorProps HD glasses/bottles preserved. TownPropDetails + TownNaturalSurface enable painted sampling only on the HD blades; eight rotors keep Isaac's quest. Pig preserves 246 vertices 82 triangles and the existing spin. Full documentation: docs/HD-Art.md; manifests/sources/prompts/backups: ArtExperiments/RemainingTownPropsHD.
Integration respects the Claude migration: 1016 blobs rebuilt by the wrapper tools/stream_remaining_town_props_hd.py using its encoder functions, PNG/meta archived in docs/validation/HdMove. The shared loader/encoder were not changed. Global inverted Y bug confirmed by GPU comparison (normal 59.085/flip 2.699); only the 1016 outputs of this task take bottom-up input. Own comparison after reconversion normal 5.952/flip 55.886. The remaining blobs follow Claude's pending item in the HANDOFF; scenery parts around it still show the migration error in the windmill preview.
Validation outside Play: 965 imports; 1016 native hashes/exact alpha and 989 backups with prior pixels outside the patches identical; 1511 material checks in the 42 rooms and 84 GPU renders, geometry/UV intact; 8 rotors, 8 renders of the piggy and 4 of the windmills; shader/compilation 0 errors 0 warnings. No PlayerPrefs written. Index regenerated and Graphify updated 31130 nodes/91481 edges. No WebGL build or gameplay was run; cataloging details by geometry is a documented heuristic, not a complete semantic classification of every object.

## 2026-12-01 — T-shirt stall Classic and Redesigned
Implemented next to the existing center_pop at the fountain: native t-shirt obj_f8f08 (chain 0x800F8F08) on two boards, counter/top volumetric rebuilt from the user's screenshot. Visual inspection of the type_00 catalog did not identify the exact mesh; we do not claim extraction of the counter. Classic counter textures come from crops of the supplied capture; the t-shirt sprite is a byte-for-byte copy of the existing extraction. The first HD profile stamp was rejected: imagegen redrew Koh facing front using the approved portrait. Installed 6 PNGs via tools/install_tshirt_stall_hd.py. Sources, prompts/provenance and manifest ArtExperiments/TshirtStallHD; details docs/Town-Minigames.md.
TownSouvenirStallView and TowerGameController.TshirtStall.cs new; FountainTownspeople creates it with the existing fountain condition, Movement includes analytic rectangle collision and Town.cs has 3m conversation across the counter. AssetMode.Load and the Changed/StreamedTextures.Ready events keep compatibility with the Claude migration, without editing the loader/encoder. Small resources stay in Resources as InteriorProps.
Isolated validation outside Play: 6 imports, 4 art swaps, Configure idempotent, UV/meshes preserved, 6 collision points and 6 GPU renders of the two styles with the real oyaji. Compile 0 errors; preexisting UAC0005 warning in the PipelineDisconnectedResponseTests test. Console 0 errors, 1 warning; no saves/PlayerPrefs. No gameplay/WebGL build. Index and graph updated 31157 nodes/91578 edges.

## 2026-12-01 — Octopus dumpling stall Classic and Redesigned
Awning/suspended icon of primitives replaced by TownOctopusStallView: low volumetric facade, recessed opening, counter and 3 trays. Classic rebuilt with crops/mask of the supplied capture; the f8f14/f8f20/f8f44 sprites have composition/palettes unconfirmed for the tray shown, and the exact mesh was not recovered. HD imagegen of facade/tray, counter wood shared with TshirtStallHD. 12 PNG via tools/install_octopus_stall_hd.py; prompts/provenance in ArtExperiments/OctopusStallHD; doc docs/Town-Minigames.md. AssetMode.Load and Ready respect the Claude pipeline, without changing the encoder/loader.
CreateOctopusDumplingStall keeps anchor 37,55 and the windmill guards. New Shinspot +.9, art and yaw 180; 2 rectangles for facade/counter. The stretch from TakoyakiGiftFlag onward stays byte-equivalent: price 100G, gift 4811, lines/purchase intact. CounterMesh geometry shared internally with TownSouvenirStallView without shared mutable materials. Door background at zLocal=-2.1 avoids cutting the head of the tilted billboard.
Validation outside Play: 12 NPOT imports preserved, 4 modes/Ready, idempotency 3 children/3 renderers, Food 12 vertices 18 indices, UV/geometry and 3 footprint/guard checks; 6 GPU 3 angles 2 styles with the real sinn, reviewed after fixing the head crop. Compile Console 0 errors 0 current warnings; one preexisting UAC0005 was shown on the first compilation. No saves/PlayerPrefs/gameplay/WebGL build. Index regenerated and Graphify 31187 nodes 91678 edges.

## 2026-12-01 — Planters, bridges, casino, bowling and HD props

Imagegen created 33 motifs registered by UV, three coins and the green glaze of the ball. Installed 30 atlases 1024/50 patches + 4 props 512 Redesigned only, keeping Classic hashes, alpha and prior HD pixels outside the patches. Town aliases 34; 14 town atlas/17 patches plus 15 minigame and 1 slot. Stone bridges verified over 150 native faces; planters selected by flower proximity/height (geometric inference, documented). Art and prompts in ArtExperiments/CivicMinigameHD; tools prepare/map/install/stream/check_civic_minigame_hd.

MinigameTextureBinding updates meshes/coins per style and Ready, keeping the coins with an identical footprint. BowlingBallHdView uses a 64x32 sphere with external winding and restores the Classic mesh/material/MPB, without changing physics or eyes. CasinoHdArt reads GPU compressed texture and animates the reels at 256/1024, using the native font from the TownInteriorScene cache and an event after the material refresh; state and prize preserved. Betting rules unchanged. 15 blobs of this task converted bottom-up by the local wrapper, PNGs/.meta archived paired; the shared Claude encoder/loader preserved.

Validation outside Play: offline 30 atlases/50 patches/4 props/15 blobs; GPU orientation 15; seven models/UVs, 3 coins across 4 swaps, ball smooth/restoration/winding; 18 cases slots clipping/scale/scroll, GPU readback and native cache, dimensions per style and prize. GPU captures of props, top roulette, the real atlas of the reels and the town were reviewed. Compilation 0 errors, Console 0 current errors; preexisting UAC0005 PipelineDisconnectedResponseTests. No gameplay/PlayerPrefs/save or WebGL build. Evidence docs/validation/CivicMinigameHD and docs/HD-Art.md. Index regenerated; Graphify updated 31259 nodes 91881 edges, queries via trampoline still fail canonicalization.

The complete capture revealed white water/blue sides/holes in the prior HD. Diagnosis over only 17 patches on native removes those defects: new HANDOFF to audit the old UVs, without silently replacing Claude's work. Do not state that every object in the game was converted.

## 2026-12-01 - Fur's clothes, Ghosh HD 404, nyuels, colliders
- **Clothes (Good Vest/Jacket/Trousers/Shoes):** in the decomp, `town_map_mod_yorozu_item` ignores types 24-27 (they fall into the `default`), so they do not appear in the house. The primitives of `HomeDecorationCopies` were removed. Purchase only shows "Muito obrigada!". No script changing Koh's appearance was found.
- **Ghosh in swimsuit:** `GhoshSwimsuitPortrait` is now `Dialogue/Ghosh_variant2_frame0` (the HD never existed).
- **Race nyuels:** `PlaceNyuelRacers` adds `RetailTownHeight` under the racer. The head crossing the bridge is left unhandled.
- **Colliders:** hospital 1/2, Cherrl's house, bar, bowling (`InteriorColliderRooms`) and slot machine + screens (`InteriorExtraSolids`, casino_1), measured from `geometry.json` in top view. Rhodes: butler (18,17), Ghosh (19,11).

## 2026-12-01 - HD light when taking the familiar out of the bag
Generated by `tools/build_bag_light_hd.py` from `ArtExperiments/FamiliarBagLightHD/BagLight-HD-source.png` + the sack of the `SummoningSheet`: 4 frames 256x712 (8x the native), height stages 40/70/100/100% with slight width variation. `FamiliarLightFrames` (Summoning.cs) loads `Tower/SummoningLightHD` only in Reimagined (PPU 384, same pivot). It does not affect the Monster Hut light.

## 2026-12-01 — All objects bought for the house Koh in HD

Imagegen recreated 14 sheets/134 frames, 3 base atlases + 2 wp1 of meshes and 2 wallpaper topologies, 5 category icons. tools/install_general_store_hd.py registers frames in the native alpha box and scales 4x keeping the JSON; it rebuilds the 1024x64 atlases folded into 4 bands, restores alpha and derives the wallpapers 2/3 colors. Installed 78 PNGs Reimagined only: 14 sprites 9 mesh atlases 21 wallpapers 33 menus 1 Tower/MusicBox. The tiger head was corrected by imagegen to 2 eyes, without an eye on the forehead. Original PNGs/hashes preserved; clothes/bike/booster not placed as ornaments (originals), the 4 remake gifts are outside this conversion. Local Resources, the Claude blobs were not changed. Provenance/prompts/specs in ArtExperiments/GeneralStoreHD.

Runtime: HomeGoodsFrames/Material AssetMode, rectangles and PPU scaled 4x; new HomeGoodsHdArt refreshes Changed/Ready and KohHomeGoodsView.RefreshSpriteFrames preserves clip/frame/tick. TownInteriorScene wallpapers via AssetMode; house 2 normalizes to a single atlas. Menu icon cache and MusicBox invalidate on style/Ready; the helper RetailArt compensates the MusicBox PPU (also the already existing Dumplings) to avoid HD growth. Native clone/position/collisions/exam/purchase not changed. Bilinear without mipmaps due to adjacent packing, NPOT None, max 8192, Standalone RGBA32/WebGL DXT5.

Editor isolated outside Play: Import 78, offline hash alpha/bounds 134, 14 sheets x 4 styles, pivots/world size; clip/tick retention; 24 materials 3 houses; 42 wallpaper pairs style; icon cache/Ready/MusicBox footprint. Render 56 views of the 28 meshes 3 houses and 14 sprites in 2 modes reviewed; 16 GIFs reactions saved. Compile completed failed false, Console 0 errors 0 current warnings. No gameplay/saves/PlayerPrefs/WebGL build. Evidence docs/validation/GeneralStoreHD; docs/HD-Art.md. Index 437 C#/300 Python/368 folders; Graphify update local via escalation 31441 nodes 92528 edges (query trampoline fails in the standard execution).

Limitation: the agent did not create separate backups before editing the runtime; do not fabricate later snapshots as if they were originals. Tracked files rely on the git diff; the new HomeGoods/KohHomeGoodsView Claude were preexisting untracked. Original art unchanged.
- New `TowerGameController.MonsterSpecials.cs`: Golem (long-range punch), Tyrant (fury x1,3), Killer (excited hit x1,5) and Stealth (translucent invisibility until attacking or taking damage), wild and as a familiar command. Duration/multiplier values are provisional, not confirmed in the C (see HANDOFF and `docs/Monsters-Familiars.md`). Nothing compiled.

## 2026-12-01 — Koh HD experimental reduced, guided by the native extraction

Request: generate a reduced test per HANDOFF/ArtExperiments/KohHDBase/README-GPT.md. Created ArtExperiments/KohHDBase/ExperimentalReduced-v1, without writing to Assets. Fifteen poses: front, front diagonal and profile; each view idle + native walk columns 1/3/5/7. Cells 512, grid 5x3, PNG 2560x1536 transparent. Source: koh-retail-locomotion.png; smooth/parts/outline guides and Claude's caption. Imagegen created the idles first and then the strips; nine strip poses were redone individually, two side ones refined again. Prompts/provenance and earlier attempts preserved.

tools/prepare_koh_guided_test.py selects references and hashes; tools/pack_koh_guided_test.py registers by uniform scale/center/native base, assembles the PNG/GIF and measures silhouettes. The final koh-hd-reduced-final.png keeps 14 registered poses and uses the guide's predicted alpha crop only at r1/c3 (0,799→0,806). Indiscriminate cropping was kept as a comparative variant: at r2/c3 it removed a native row of the support. Final 15/15 IoU >= .80, min .801, mean .850; relative height 1 and feet deviation 0. final-validation.json compares each cell with the original checker's outputs, confirms 4 GIF frames and dimensions. validation-carrier 17x5 contains 70 native cells for checker compatibility; they are not 85 HD poses and its global mean does not measure this test.

SHA-256 of the native extraction and of the installed HD PNG/JSON preserved. Editor outside Play, recompile completed/failed false, Console groundTruth 0 errors 0 warnings; the history buffer contains old errors, not new ones. No integration, saves or gameplay/WebGL test. Visual review of the sheet done; silhouette metrics do not guarantee perfect continuity of hair/face nor anatomical equivalence. The parts maps are heuristic, per Claude; HD details are artistic interpretation. The full sheet of 85 poses, back/run and integration are not part of this reduced request. Index regenerated 438 C#/305 Python. Graphify consulted; the attempt on resume failed by the uv trampoline; no C# class changed in this task.

## 2026-12-01 — Full guided Koh HD integrated in the Redesigned

The approved reduced test was expanded to 85 base poses: 15 preserved + 70 new imagegen, 5 views x 17 columns (idle/8 walk/8 run). Each new pose was generated individually with native smooth/parts/outline and the view's idle HD; individual anatomical corrections preserved with provenance. There was a network/401 interruption of the imagegen, resumed without losing files. Sources/prompts/frames/reports in ArtExperiments/KohHDBase/FullSheet-v1. Sheet 8704x2560/cell 512; 85/85 IoU >= .80, min .800/mean .858 by the Claude checker, without filling 70 cells with originals as in the earlier test's carrier.

tools/build_koh_guided_full.py prepare/assemble/install: backup hash + PNG JSON targets; uniform registration + the guide's alpha crop when needed; runtime 17x8 cell 192/3264x1536. 85 poses + 51 mirrors, 8 different phases in each cycle/direction. JSON PPU 144/pivot 96,33 keeps the native 64px 48 PPU; the RunPivotOffsets displacements and the clearance of CreateRetailBodyFrame are incorporated into the PNG before mirroring, runClearance 3.25 native. No C# runtime class changed. Only Resources/Reimagined/Tower/KohLocomotion.png/json installed, the Classic metas/GUIDs preserved. Backup Before and ~/edits/orig/KohHDGuided-20261201. The rates 8/10 kept, actions without new art follow the earlier banks.

Editor outside Play: Import Default RGBA32 Bilinear Clamp/no Mips/non readable/max 4096, 544 selections in 4 style swaps/136 sprite cache, 136 alpha Bounds GPU height/bottom/center <= .03 units against Classic; 8 directions and equipment/levelup, attack/lift/cache passed. Render 48 cells with the effective selected sprite and isolated GPU: docs/validation/KohHD/GuidedFull/native-hd-contact.png. The agent's initial fixtures had incorrect assumptions (pivot count, readback sprites dyn, Render without a quad); the root corrected them before running, final result PASS. Compile up_to_date; Console groundTruth 0 errors 0 warnings, the old Beldo/TownBridgeTop errors are in the history, not attributed to the current task. Offline check verifies 85 poses/8 unique phases/mirrors/hashes/GIF 8 frames/install. No Play/PlayerPrefs/saves/WebGL build. The outline approximation does not certify perfect continuity of every detail, the parts maps are heuristic and the HD is artistic interpretation. Index updated 438 C#/308 Python; the Graphify CLI uv fails, the plugin query repo tecbravin/azure-dreams-reimagined answers but with the old snapshot 1523dc5, checked against the current local file. No C# refactoring requiring edge updates.

## 2026-12-01 — Koh HD: additional action sheets generated

Request: also generate attack, seated and other poses in the same style as the approved locomotion. Delivery in ArtExperiments/KohActionsHD/Guided-v1: six banks (attack/dining/lift/sleep/hit/warming), six transparent masters 8x, six compact 3x, eleven GIFs, layout/pivots/PPU/directions, SHA256 sources, references, prompts and integrated imagegen outputs. They are 150 unique drawings (145 generated in this task and five approved idles reused), covering 257 drawn positions and 26 transparent ones (20 unused lift columns and six warming padding). Native duplicates use exactly the same HD. Warming preserves rows per phase, it does not interpret them as directions. Weapons stay separate pieces; the bath/swimsuit/pilot costumes and young Koh are outside these six banks.

tools/build_koh_action_hd.py prepares guides per pose and assembles cells keeping uniform scale, vertical base and up to half a pixel of original horizontal registration. The dilated alpha guide may remove at most 1,5% of the mass. Review fixed white backgrounds/haze, the orientation of the lying-front frames (head in the foreground, legs hidden), the falling poses and the rectangular hair crop in lift-r00-c04. Curated selection of these poses takes priority over IoU: a numerically perfect silhouette does not guarantee correct anatomy/hair. tools/check_koh_action_hd.py confirms the sources, aliases, dimensions, transparency, GIFs and PNG/JSON hashes of the installed locomotion. Final: 150 present, 257 positions + 26 empty, zero haze; 149/150 IoU >= 0.80, minimum 0.794 at sleep-r02-c07 (reviewed side pose), mean 0.865; ZIP CRC valid. final-validation.json and editor-check.json preserve the evidence. Unity recompile without errors, current Console 0 errors/0 warnings at 2026-12-02T03:02:33Z; historical errors are not failures of this task. No Play/saves/WebGL build.

Separate art, without Assets or C# changed; the native loaders need adaptation before integrating the HD actions. Compacts <= 4096 per axis; the master lift 9728 is an editing file. Documentation KohRedesignedLocomotion/README and CODE_INDEX updated. Graph consulted (snapshot 1523dc5 old), without C# refactoring to reindex. Result: Koh-HD-Actions.zip includes sheets, prompts, GIFs and reports; the already installed locomotion stays byte-identical.

## 2026-12-02 — Kewne HD reduced: preparation; imagegen out of quota

Read the handoff/README-GPT and the index, consulted Graphify. Prepared ArtExperiments/KewneHDBase/ExperimentalReduced-v1 with the native subset of 12 cells (views 0/2/4, phases 0/2/4/6), smooth/parts/outline references per view, SHA manifest and script/prompt. tools/build_kewne_reduced_hd.py prepares references and assembles/measures uniform registrations using the koh_hd_base checker with a 12-cell grid/subsource; it does not present the remaining cells as generated HD. The prepare tool was run; assemble has not been run yet for lack of art. CODE_INDEX regenerated. The integrated imagegen failed on the first parallel generation with HTTP 429 usage_limit_reached, window 1440 min, initial retry 5540s. No HD PNG produced; the Generated/Prompts directories are empty, the base prompt persisted in the README. Do not switch to an API/CLI without authorization. No Assets/C# or installed art changed. Current Console 0 errors/0 warnings, compilationFailed false at 2026-12-02T12:12:21Z. Next: generate the three frames 0 with guides, then phases 2/4/6 with HD identity per view, assemble and fix silhouettes, review the GIF and deliver the art.

## 2026-12-02 — Koh HD hand weapons: references prepared, imagegen out of quota

The request to create HD weapons was investigated through the CODE_INDEX/Graphify (old snapshot 1523dc5), the extraction and the current KohSpriteView. Scope 12 swords + 9 cudgels: 105 directional cells and 900 animated poses of cudgels; 391 unique RGBA images. New tools/prepare_koh_weapons_hd.py generates only nearest/Scale2x8 references and manifest/aliases/handOffset/behind/SHA in ArtExperiments/KohWeaponsHD/Guided-v1, preserving byte-identical metadata. The README explains the NTSC source/table, pivots/PPU/guards and the next generation per weapon/view. Do not include shields in this request. The first imagegen attempt with the frontal sword 01 returned HTTP 429 usage_limit_reached, initial retry 3764s; no HD generated or installed. Prompt persisted in Prompts/sword01-front-blocked.json. Assets/C# and the original/installed versions intact. CompileEditor passed 0 errors; no Play/saves. CODE_INDEX updated. Next: when quota is available, generate the 391 guided canonicals, register/validate the real fit; exact aliases and Classic preserved. Do not use an alternative API/CLI without authorization.

## 2026-12-02 — Cat/bird HD: imagegen out of quota

Index/handoff/Graphify consulted; the old graph does not have the recent scripts, local sources checked. TownCatAndBirds and TownTreeBirds use the same atlas Town/Critters/CatBird and the same 8 bird poses; cat 5 side poses (walk 3/crouch/jump). Prepared ArtExperiments/CatBirdHD/Guided-v1 with 13 native crops nearest 16x, manifest/SHA/rectangles, README/script. The imagegen attempt at the study of the 2 identities was refused HTTP 429 usage_limit_reached, initial retry 3625s. Prompt persisted; zero HD art/not installed; do not present upscaled references as HD result. No Assets/C# changed. Unity compile up-to-date, current Console 0 errors/0 warnings at 2026-12-02T12:43:39Z, no Play. Next: generate the 2 identities and 13 poses through the imagegen after quota, validate continuity/pivots, deliver the art and adapt crops/PPU only if integrated.

## 2026-12-02 — Vases, Fortune, bath, gym and gates HD: partial preparation

The request for six groups is registered in ArtExperiments/TownExtraObjectsHD/Guided-v1/README.md/source-inventory.json, native sources PNG/hash/refs and prompt. Index/handoff/Graphify consulted (old graph); HomeBathRoom uses 3 own Bath atlases, Gym uses GymBarbell and the GymEmblem/GymDumbbell models, Fortune has prior HD overlays and a separate ball via grounditem, the tower uses Entrance/TowerEntranceDoor + TownGateDoor. The vases and the outer wooden gate still need exact identification of UV/faces; do not state a complete inventory or total coverage. The imagegen attempt on the first bath atlas was refused HTTP 429 usage_limit_reached (retry 3510s). Zero new HD, zero Assets/C# modified. Next: finish mapping/review the prior HD, generate per UV crop and integrate into Redesigned respecting the Claude streaming, validate isolated GPU. Current compilation up-to-date/Console 0 errors 0 warnings at 2026-12-02T12:45:57Z; no Play/saves.

## 2026-12-02 — Koh HD walk/run: continuity and jitter fixed

The user reported hair morphing and jitter between frames. Inspection of the poses confirmed the hair anchor varying up to 5,5px X/17,81px Y in the runtime 192 and independent head drawings; analysis of the clock/pivots showed no double advance (guard once per frame, gap 0.07s preserved). Remote graph 1523dc5 consulted; graph_explorer confirmed the local code. No change to C#/shader/runtime clock was needed.

The integrated imagegen came back after the reset; 80 frames redone (ten strips 5 views x walk/run) taking the approved idle per view as an invariable identity for strands/topknot/ponytail/face. All 8 phases/cycle preserved. The walk-r2 strip received an alpha correction via imagegen. New tools/stabilize_koh_gait_hd.py registers uniformly by hair highlights, applies one common support displacement to the cycle and generates 48 mirrors: 128 movement cells; 8 byte-identical idles. Without non-uniform distortion, guided alpha cropping, replacement by four drawings, or cadence changes. Installed only Resources/Reimagined/Tower/KohLocomotion.png 3264x1536; the JSON 192/PPU 144/pivot 96,33/rates 8,10 and the Classic metas/special actions preserved. Backup in ArtExperiments/KohHDBase/Stability-v1/Before and ~/edits/orig/KohGaitStability-20261202. Asset SHA 54535a3037f253e85ec3f69fe1f547602128e95536e0fab267fcb89735c7dfea.

Technical result: 10 cycles with anchor amplitude X <= 1,5px/Y <= 1,02px, hair height proxy <= 2px; all 128 slots have 8 distinct poses/cycle, zero haze, idle/native/metas/JSON intact (offline-result.json). These metrics do not prove every detail is pixel-identical nor repeat the earlier native IoU validation. Contact/GIFs reviewed. docs/validation/KohHD/Stability/Validate.cs passed 544 selections/4 swaps/128 distinct phases/294912 pixels of the 8 idles/8 equipments; GPU bounds measured without imposing the old silhouette. Render.cs captured 48 views Classic/HD with the real KohSpriteView and was inspected. Full recompile 0 errors and current Console 0 errors 0 warnings at 2026-12-02T14:34:31Z; historical errors not erased. No Play/saves/WebGL build. README/docs/KohRedesignedLocomotion and CODE_INDEX updated; FullSheet-v1 documented as the earlier version. Prompts/sources/Frames/GIFs and report in Stability-v1. The earlier pending items Kewne/weapons/cat/town objects stay open; they were not generated in this fix.

## 2026-12-02 — CatBird HD and Kewne reduced (Codex)
CatBird: 13 poses created by imagegen, atlas 8x1176x1200 installed Reimagined only. TownCatAndBirds/TownTreeBirds scale UV/PPU and free/recreate sprites on AssetMode.Changed without changing indices/state/cadence. Classic source preserved. EditMode fixture (explicit callbacks because MonoBehaviours do not enter OnEnable automatically in eval) PASS 13+8 crops, 3 swaps, 12 selections, equal world dimension; GPU in docs/validation/TownCatBirdHD/gpu-comparison.png. No Play/save. Console without new entries after fixing the preview cleanup; the earlier Beldo errors stay separate. The Graphify CLI failed uv trampoline; the old MCP snapshot was consulted. Tool tools/pack_cat_bird_hd.py.
Kewne ExperimentalReduced-v1: 12 poses 3 views 4 phases imagegen guided by README-GPT/smooth/parts/outline; 3 retries of tail/wings, IoU min .828 mean .923, 12/12 >= .8; PNG 2048x1536 and separate GIF. The build_kewne_reduced_hd.py tool does uniform registration/packing only. No installation/replacement of the current Kewne. Prompts/sources and reports preserved.

## 2026-12-02 — Koh weapons and additional HD objects (Codex)
Weapons: 391 imagegen canonicals in 30 atlases 4x (105 static/900 motion). One batch of 21 poses redone individually after an incorrect grid; the technical crop removes neighbors, uniform scale/registration without drawing. KohSpriteView became partial with the helper EquipmentHD and minimal hooks: Sprite.Create pivots NORMALIZED (.5,11/64 or .5,.5), PPU 192, offsets and native behind intact; it loads the offsets before the HD selection and divides the HD pixel pivot by 4 in the fit. The failure cache avoids Resources per frame, Ready restarts the bank. Classic + 55 shields untouched. Fixture 105+900+105+55 PASS; 48 GPU using real body+equipment in 8 directions checked. The preview camera was adjusted to include the feet (Awake offset -.55); there was no correction of the body in this task. New weapons Resources, a future WebGL migration can use Ready; the preexisting Claude blobs preserved.
Extras: 38 imagegen overlays, 30 vases/debris, 3 baths/62 crops, 4 gym/iron door. DecorPots now AssetMode/style cache/pivot PPU; shards respect the original ToNearest NPOT and swap without replacing the loaded collider. NativeSizedSpriteBinding manages whole sprites/style/Ready/dispose, without Update. HomeBathRoom HD atlas only bilinear, the UV data stays native and premul blend is kept. Entrance applies DoorHD to the cloned material and swaps style; GymBarbell PPU proportional 64px and binding, mesh UV intact. Fortune 6 prop materials already HD proven, 3 architecture bases not included. The 17 source hashes untouched.
The wooden gate was only located after the user's print: south 62..65,119 (not the iron door 64,25); page 10 clut 30723 UV top [160,192,224,256], 16 triangles. HD art same drawing, alpha cleanup via imagegen. New atlas 4x patches only the gate; the DXT5 gzip blob bottom-up was made by the shared encoder, 1 manifest entry and 2 Catalog bindings min/max. It did not change the earlier blobs. install_wooden_city_gate_hd.py reproduces art/blob, Gate.cs validates the Catalog/load resolution/geometry and GPU.
docs/validation/TownExtraObjectsHD PASS 24 potcases/96 swaps/6 baths/6 gym/2 doors and 14 shard frames keeping the held object; baths 3 Classic/HD GPU checked; gate GPU checked. Compilation without errors; Console zero errors/warnings at the end (earlier Beldo NRE from Play registered, without new entries in the fixtures). No Play/save/PlayerPrefs; the WebGL build was not run. Index redone; the graphify . fails uv trampoline, the old MCP snapshot was consulted before investigating; the new PluginGraphify became unavailable. Backups docs/validation/.../Before and ~/edits/orig/TownExtraObjectsHD-20261202.

## 2026-12-02 - City tree HD (Codex)
Reference supplied by the user: codex-clipboard-0807eb2c-115b-4fb9-8670-23c958d70e63.png. Mapping confirmed by the OBJ town_min: crown page_12_clut_32388 and trunk page_12_clut_32389, extracted by the 26 trees of tools/build_town_vegetation.py. Two new imagegen textures preserve the olive/yellowish green and the golden bark; sources/references/prompts in ArtExperiments/TownTreeHD/Guided-v1. Assets in Resources/Reimagined/Town/Vegetation/TreeLeaves.png and TreeBark.png.
TownNaturalVegetation uses an exclusive material for tree crowns, preserves the bush materials and the fallback without texture. TownNaturalTreeMesh expands the crown lobes vertically and adds a smaller top to bring the silhouette closer to the reference (artistic adaptation, not extracted geometry). TownNaturalSurface has _TreeProjection default 0; only the HD leaves use triplanar blending to remove the lateral stretching of the old UVs. Trunk/roots/collisions/placements/Classic intact; the existing wind kept. Backups in docs/validation/TownTreeHD/Before.
Unity outside Play: Validate.cs passed 10 crown batches, 10 trunk, 20 bushes, the Classic guard and 2 GPU renders. tree-gpu-v2.png inspected; shader without errors. Recompile passed; Console 0 errors, 1 preexisting warning CS0219 TowerGameController.Floor.cs:255. There was no gameplay/save nor a WebGL build. CODE_INDEX regenerated; the Graphify query/update were attempted and failed on the uv trampoline, without changing the graph.

## 2026-12-02 - HD portraits of the monsters and Koh on the stats screen (Codex)
Created via the embedded imagegen 144 portraits, 132 monsters/genders and 12 Koh. References and poses are from the 144 PNG in Sprites/Portraits/ADStateDisplay; hashes preserved in batches.json. Sources/prompts/examples in ArtExperiments/StatusPortraitsHD/Guided-v1. The tool tools/build_status_portraits_hd.py prepares 12 guides 3x4 and crops/packages technically 256x256, without drawing art. New 147 PNG in Resources/Reimagined/Tower: 144 StatusPortraits, KohStatusFaces 1280x512 and 2 aliases frog. UI bilinear/clamp/no mip; compression HQ and WebGL DXT5.
MonsterStatusPortraitCatalog.cs keeps the serialized array and Classic, in Redesigned it uses AssetMode.Load(Tower/StatusPortraits/native.name) with HD cache/native fallback. Inventory.cs chooses KohStatusFacesTexture with an existing cache cleared on style swap and serialized fallback; the UV 5x2 and KohStatusFace unchanged. The familiar portraits also serve the fusion result. Extra Koh states (cursed/sealed) kept as individual art; it does not change state rules.
Validated outside Play: Validate.cs PASS 141 slots x 4 styles = 564 queries, 144 files imported 256², 10 Koh crops; Render.cs GPU 144 portraits + 10 crops, alpha inspected in imported-gpu-on-panel.png. Invisible RGB may be multicolored by color bleed, they are not visible pixels; the composition confirms the alpha. Compilation 0 errors; Console 0 errors/1 warning CS0219 preexisting Floor.cs 255. No gameplay, saves or WebGL build. Backups docs/validation/StatusPortraitsHD/Before; index regenerated. The Graphify query/update fail uv trampoline, the graph is not updated.

## 2026-12-02 - Remaining HD objects, doors and shields (Codex)
Active route audit, considering PNGs and blobs: 1381 interior overlays and 178 keys facades/332 complete mappings; 46 ground media exist; 1148 debug captures excluded. Confirmed gaps: 12 doors and 14 familiar shields (70 views); reviewed active details include Chappy, meat, Volcano/Glacier rocks and entrance door leaves. Does not claim a visual sweep of the whole area: scope documented in ArtExperiments/ObjectHDCompletion/Guided-v1/README.md/audit-final.json.
Created guided imagegen art for 12 doors and 70 shield views; then 5 preferred doors accepted by the owner (_Redesigned assets/town/Doors), including the Fortune 3-hole; Selfi/Rhodes improved separately. New PNGs ReimaginedTown/Retail/Doors 512x1024 and Tower/KohWeaponsHD/Shield01..11, CustomShield01..03 (1280x256 PPU192). HD cache expanded in KohSpriteView.EquipmentHD, custom fallback retail. TownHouseDoor.BindFacadeArt updates the MaterialPropertyBlock per style keeping hinge/collider. RetailTown binds paths. Then owner feedback: HD shield closer to the forearm (offsets 0..4px mirrored native, -1Y) and foreground oct 2/3/4 (right, bottom-right, bottom), preserving Classic/weapons/running visibility.
Chappy 176x224 HD plush interpreted from the original 11x14, normalized to the PPU cache and NativeSizedSpriteBinding. HD meat refined in Items/meat and Media/Reimagined/GroundItems/mea, alias kept. Rocks Rock/Ice 1024 and ice geometry with funnel-shaped tops, Classic unchanged. GlacierIceArtView preserves the retail prefab for a future case; the current catalog lacks 52, adapter tested synthetically; the real CreateIceView route fallback validated. ItemEffectsIceRock also adopts HD with ground correction. EntranceStone 512x1024 and cached style swap. No blobs/manifest changed.
docs/validation/ObjectHDCompletion: Validate PASS 280 shield poses/48 door changes/4 Chappy bounds; ShieldPlacement PASS 3808 poses, 378 front order, 1904 Classic anchors, 1792 running hidden; 48 GPU equipped finals inspected; ExtraObjects PASS real Chappy/Glacier floor 0 spawns, meat and Stone; Ice adapter 4 swaps; rock scenes 4 GPU shader 0 error. The 16 native hashes unchanged. Compile 0 errors, Console 0 errors/1 CS0219 in Floor.cs pre-existing. No Play/save/build WebGL. Art/prompts/PNG/backups/CLI in README. CODE_INDEX regenerated; Graphify CLI uv trampoline fails, MCP restored used the query but the index was Nov 20 stale. Concurrent Claude edits preserved.


## 2026-12-02 — Additional HD coverage audit
Report docs/HD-Art.md confirms backdrops/entry portal/effects, Beldo's seal/flashbacks and the prologue blanket have no overlays; separates streamed alternatives and procedural pyres. Audit/documentation only, no C#/art changed or Play/WebGL. Gaps added to HANDOFF.


## 2026-12-02 — More childlike Miru pool HD
Replaced only Reimagined/Town/Residents/Retail/pool_miru.png with 15 imagegen poses with a more childlike face and arms/legs without muscular definition. ArtExperiments/Resident_pool_miruHD/Childlike-v2 contains source, backup, preview and validation. Atlas 3456x864, 15 cells 432, pivots/clips/timing JSON untouched; packing preserves the previous center/base per frame. The 15-pose preview was inspected. No C# changed; Editor in Play, without driving a run/gameplay validation.


## 2026-12-02 — Childlike Kiku and the pool lady's idle
Kiku: 15 more childlike imagegen poses in Reimagined/Town/Residents/Retail/pool_kiku.png; atlas 3456x864, JSON/timing/weights preserved; ArtExperiments/Resident_pool_kikuHD/Childlike-v2. Lady: pool_baba.png/json receives 9 extra cells (idle only), 24 total, 3456x1296; fixed body and a head nod. The walk and the previous 15 cells are byte-identical, Classic untouched; IdleNod-v2 includes GIF, source, backup and validation. Previews inspected, zero C# changes, no Play test because the Editor was in Play.


## 2026-12-02 — Woman in mayo at the pool
RetailResidentBanks.pool_woman now uses the pool_narder alias; HasHdResidentArt recognizes the variant. Added 21 HD mayo poses in pink, without visor/shoes, preserving identity, height, pivots and clips. The common narder bank is intact. The alias native and JSON are exact copies of narder, not an extra extracted mayo; HD artistic change requested by the owner. ArtExperiments/Resident_pool_narderHD/Swimsuit-v1 keeps source, backup, preview and validation. Unity recompile PASS without errors, index updated; no Play/save.


## 2026-12-02 — 49 remaining HANDOFF HD images
ImageGen guided by the 49 originals: 26 backdrops 512, 18 Beldo flashbacks 512, portal 1024 (HD motif backdrop 02), glow 1024, title 2112x864, seal 768, blanket 352x256. Installer tools/install_handoff_remaining_hd.py; art/sources/prompts/hashes/previews in ArtExperiments/HandoffRemainingHD/Guided-v1. All 49 native hashes intact; streaming blobs unchanged.
Integration: existing AssetMode HD paths, proportional glow PPU, blanket PPU 768 preserves bounds, portal/title/glow refresh on AssetModeChanged and HD bilinear in Beldo/prewarm/backdrop. Point changes verified against 5 C# backups. Fixed the BOM encoding introduced during editing; final compile without failure, Console 0 errors/1 pre-existing CS0219 warning in Floor.cs 255 at that moment.
The earlier audit was outdated regarding the backdrops: there is now an active HD Julia fractal in Redesigned. Kept intact; the 26 HD textures are offered alternatives, they do not replace the current effect.
Validation: manifest/hashes 49 and offline contact inspected. The Validate.cs fixture reached the final serialize after the 49x4+PPU/bounds assertions; failed due to Vector3 Newtonsoft. Fixed to float arrays; following attempts blocked by NoPlay because the owner returned to Play. Render.cs prepared for 98 GPU renders and Classic/HD contacts. Awaiting Editor out of Play; no run driven/save. Next step: run Validate/Render, inspect results and close the pending item.


## 2026-12-02 — Ran, town children, seller and ground contact

Replaced 63 Redesigned Ran/Miru/Kiku cels through ImageGen, repacked whole cels with one scale per view and constant head-top alignment (no head patch compositing). Native banks preserved. The production sources and three compressed blobs are updated in docs/validation/HdMove/Originals and StreamingAssets/HdArt/Town/Residents/Retail. Ran idle holds a single cel per direction. T-shirt stall selects Oyaji action_00 and retains it on style reload.

RetailTownResidentSpriteView configures ActorGroundShadow.SoftContactOnly: a soft contact disc replaces the full planar billboard silhouette for residents; their pivot uses the actor ground anchor even with large transparent margins. The attempted explicit shadow sampler was removed after the previous shader also passed an isolated alpha test; it was not established as the original root cause. Final GPU output inspected in docs/validation/ActorShadowFix/ran-hd-shadow-repro.png. Concurrent shadow property caching retained.

Fountain children use NPCController circular patrol: same center (64,72), radius8 with collision-aware radius selection down to6.5, .8rad separation, .28rad/s, surface projection through RetailTownActorPosition. Spawns Miru beside Kiku; shared child dialogue. Bounded steps, normalized direction and phase retention avoid jumps after blocking and high-FPS stops. docs/validation/TownAnimationFixes:84 HD frames,16 mode refreshes,18000 patrol ticks at30/60/240fps (radius error<.00001, separation .8), correct ground height and held seller pose. TshirtStallHD fixture passes. Circle simulation uses representative obstacles, not every authored town construction variant; full town visual lap remains a gameplay check. No Play Mode or save writes.

Unity compilation passes, current Console0errors/1warning. Removed stale Destroy(material) from TrapEffects finally after concurrent migration to cached _trapLineMaterial caused CS0103. CODE_INDEX regenerated. Graphify CLI remains unavailable (uv trampoline failed to canonicalize script path).

Also completed the previous49-overlay validation outside Play:49 native hashes,196 style loads, original glow/blanket world bounds,98 GPU captures. Evidence docs/validation/HandoffRemainingHD; current procedural fractal remains active.


## 2026-12-02 — Enemy and Koh minimap markers

TowerGameController.MiniMap.cs now draws live visible enemies red and Koh bright green in both art modes and all minimap sizes. Without Monster Loupe, requires camera frustum intersection of the enemy cell body, tower passage sight from Koh, no active invisibility and no arrival orbit. Monster Loupe uses existing floor-scoped _seeMonsters flag and bypasses these visibility restrictions; dead/missing/inactive actors remain excluded. No persistent discovery of moving enemies; their current cell is evaluated every repaint. Uses cached plane array and value-type Bounds, no renderer/component scans. ResetMinimap already clears the loupe flag on floor changes.

Unity compile PASS; current Console0errors/1warning. docs/validation/MinimapEnemies/Validate.cs passed8 isolated checks (visible, wall, offscreen, loupe, dead, inactive, no camera). No Play or saves. Graphify query attempted, failed uv trampoline.


## 2026-12-02 — Random retail floor loot restored

Cause: TowerFloorManager.BuildFromRetail creates an empty CoreDungeon and copies geometry/rooms but never populates floor items. BuildManagedTowerFloor previously only supplemented existing items with equipment, so all random retail floors missed base loot. Added TowerItemTrapManager.PopulateRetailFloorItems before equipment supplementation. Source dungeon/level/spawn.c populate_floor_item_records: one-room floor slot_limit=8+(rng&7), other floors=roomCount/2+(rng&3). Extra ItemRoom positions from retail generator receive items too. Fixed layouts/tutorial/Beldo and fallback core-generated loot remain unchanged. Existing fallback item-type/rarity tables remain provisional; this restores item count/placement and does not claim full retail weighted item selection.

Unity compile PASS; docs/validation/SingleRoomLoot/Validate.cs PASS400 random layouts,200 forced one-room-count cases/200 multiroom, one-room counts8..15 with histogram26/25/24/24/26/25/25/25. All items resolve through cell map, walkable cells, no elevator overlap. The rare natural single-room layout lottery was not reproduced in the400 sequential seeds, so the count branch was explicitly forced for coverage. No Play/saves. Graphify CLI query failed uv trampoline.


## 2026-12-02 — Patty complete rear heads and stability pass

Repaired Redesigned rear cels14..20 and31..34 with ImageGen, using existing sheet as identity/pose guide. Whole cels replace earlier pasted/vertically warped head-and-neck repairs; no further head compositing. Packed source docs/validation/HdMove/Originals/Town/Residents/Retail/paty.png and rebuilt production StreamingAssets/HdArt/Town/Residents/Retail/paty.dxt5z via shared encoder (bottom-up). JSON under Resources/Reimagined recalibrates27 ordinary walk/idle cels to297/160 world height and aligns their lowest foot row to pivot. Back idle holds neutral17, preventing idle head morph; walk/gesture timing retained. Remaining25 art cels pixel-identical, Classic untouched.

docs/validation/PattyHeadRepair contains before source/blob/JSON, generated reference/output, reproducible Pack.py, alpha-margin measurements(min25px at top), after-contact and calibrated walk-preview.gif. Editor Validate.cs passed36 slices from actual DXT5 blob,27 height/foot anchors; compilePASS/currentConsole0errors before reload. Does not claim frame-pixel identical heads during walking: new complete cels reduce variation, scale/ground jitter calibrated. No Play/saves or live-running cache replacement; next load uses updated blob. Old lift/stabilize tools should not be rerun on repaired art.

## 2026-12-02 — Koh HD action banks (Codex)

Installed the six compact 3x normal-costume action atlases from ArtExperiments/KohActionsHD/Guided-v1/Sheets under Resources/Reimagined/Tower/KohActionsHD. KohSpriteView.ActionsHD.cs resolves per-cell sprites with AssetMode.Load<Texture2D>, multiplies native cell size and PPU by three, preserves normalized native pivots, and transfers native sole clearances where available. Classic continues to display its existing original sprite arrays. Hooks select HD attack, dining, lift/push, sleep, hit, and egg-warming cells without changing native timings or locomotion.

The same resolver is hooked for bath, swimming, swimsuit, bag, and AuraBike rider banks; these return to their native frames until matching 3x atlases are installed. TowerGameController.Summoning.cs forwards pull/close bank indices for the bag pose. Import and isolated EditMode fixtures are in docs/validation/KohActionsHD/Import.cs and Validate.cs; Integration.md records the path/layout contract. Generated texture import settings use Default texture type, alpha transparency, no mipmaps, bilinear filtering, and uncompressed source data. CODE_INDEX regenerated.

No Unity import, compilation, EditMode fixture, or Play validation was performed here. The Graphify query failed with uv trampoline failed to canonicalize script path. Root owns Unity validation; after installing the remaining five banks, inspect swimming waterline masking and the bag pivot/size.


## 2026-12-02 — Koh pending HD pose sheets completed and integrated

Integrated six previously generated actions (attack,dining,lift,sleep,hit,warming) and generated147 unique extra drawings across57 small ImageGen strips: bath2,swimming35,swimsuit85;bag/rider25unique (aliases retain32cells). ArtExperiments/KohExtraSheetsHD/Guided-v1 andKohBagBikeHD/Guided-v1 preserve Sources/References/Generated/GeneratedRaw/Prompts/Frames/Sheets. Cleaned low-alpha noise with tools/clean_koh_extra_alpha.py; technical assembly via existing builders. tools/install_koh_extra_banks_hd.py installs5compact3x PNGs alongside6actions in Resources/Reimagined/Tower/KohActionsHD. No native sources, timings or normal Koh locomotion overwritten.

KohSpriteView.ActionsHD.cs loads/caches Sprite cells using AssetMode, native pivots and PPU×3, preserving native sole clearance. Hooks in KohSpriteView.cs cover all11banks;Summoning passes phase/frame index for bag lookup. Bath stores native sprite and resolves style on presentation; Classic falls back to native arrays. Swimming head-only mask replicated in installer; neck position fixed for HDcell/PPU. Bag pivot corrected from mistaken top-left60.5 to bottom-left3.5;native crop(13,1.5) maps tocell(32,3.5).

Editor Import/ValidatePASS11banks441cells,55GPU samples in docs/validation/KohActionsHD (gpu-contact-gray.png composed over neutral background), compilePASS/currentConsole0errors1warning.6actionsource hashes plus3extras native source hashes unchanged; bag/rider regenerated PNG encoding changed, but all per-cel RGBA hashes match prepared originals. Extra assembly ready122/122+25/25,no missing jobs.12extras under IoU.80(min.733) retained after contact review; original action set retains previously documented.794 exception. These are guided redraws, not perfect silhouette identity. Full owner gameplay not driven; attack equipment overlap and scene waterline remain visual checks.

Graphify CLI unavailable(uv trampoline); reconnected MCP search resolved KohSpriteView in tecbravin/azure-dreams-reimagined graph commit1523dc58 (older than changed working files). CODE_INDEX regenerated.


## 2026-12-02 — Koh native return ascent pose and HD

Recovered return_magic_frames 0x800DD0F8 (DUNGEON.BIN 0xF7898: 56,55,54,55,56,57,58,57), bank 0x4DB800 groups 54..58, 30 cels/6 per view with 2,4,12,2,2,2 ticks. New tools/extract_koh_return_pose.py and pack_koh_return_pose_hd.py, art/references/prompts/backups in ArtExperiments/KohReturnPoseHD/Guided-v1. Native atlas Resources/Tower/KohReturnPose.png; HD 3x Resources/Reimagined/Tower/KohActionsHD/return.png. The earlier “0x24 pose” shorthand is not an animation group identifier; the actual sequence was confirmed from update_return_magic_ascent.c.

New KohSpriteView.ReturnPose.cs, restricted PresentBody/equipment/cleanup hooks and ReturnMagic tick/release hooks. Pose begins at circle completion before the departure ghost copies body; original frame timings, octant mirroring and Classic/HD fallback retained. Equipment hidden during pose. ReturnMagic ghost keeps following current source sprite. Does not change all ordinary item-use handlers.

Editor Validate 960 checks across 8 directions/30 ticks/4 style passes and reset PASS, compile PASS 0 errors 1 existing warning. Contact inspected after fixing the wrong crouched interpretation and the gray matte; IoU mean .791/min .686 disclosed, not exact silhouette. No owner Play/saves; the full visual return remains a gameplay check. See art README and docs/validation/KohReturnPose.

## 2026-12-02 — Batting attendant beside the counter
- SetupArcade places the attendant from Interior_2a_arcade_2 at (14.5,0,10.85), 0.35 tile closer to the back edge of the red counter (Z=11), looking toward +Z (down on the screen). ActorLocomotionView receives the same direction. Both styles; the moles room preserved. The position is a requested visual adjustment, not an extracted value.
- Unity compilation PASS without errors. The Editor was in Play; the run was not driven and no visual test was executed in the owner's session. Check when re-entering the room. Backup docs/validation/BattingAttendant/Arcade-before.cs.txt.

## 2026-12-02 — Center the mole attendant
- Catalog Interior_09_arcade_1/arcade_attendant: cell (11,14), center of the yellow counter x10..13. SetupArcade moves it +0.35Z closer to (11.5,0,14.85) and orients the root and ActorLocomotionView to +Z/down on the screen. Requested adjustment; preserves batting. Compile PASS. No visual test in a run.

## 2026-12-02 — Gym: wheel clearance and bigger Kim
- SetupGym moves GymEmblem +1.25Z (down on the screen), center (14,1.5,10.75). The native mesh's maximum horizontal radius checked offline: the wheel stays in front of the Z=9 wall while spinning. Rotation/height/textures kept.
- TownResidentPlacementCatalog: gym_kim_big from cell (10,12) to (12,12), 2 tiles to the screen's left/+X, outside the cylinder at (9.75,11.5). The smaller Kim and the minigame origin preserved. Requested visual adjustments, not retail values. Both styles.
- Unity compile PASS without errors; without driving a run or confirming visually in Play. Next step: check when re-entering the gym.

## 2026-12-02 — Koh AuraBike: stable head on the downward diagonals
- ImageGen corrected the face/hair angle of the diagonal pair; the technical rig reuses a single head across both phases with a vertical offset of 3 pixels HD/1 pixel native. No hair rotation/morph. Only indices 2,3 and aliases 6,7 changed in Reimagined/Tower/KohActionsHD/rider.png. The other 12 cels and the bodies below the head junction are identical byte per pixel. Classic and timings intact.
- Sources/master/compact and the approvedLocomotionReuse manifest synchronized; future assemblies preserve the two frames in ArtExperiments/KohBagBikeHD/HeadStable-v2. Prompt, raw, backup, contact, comparison.gif and validation.json in that folder.
- Offline PASS: 2304x576, 12 cels preserved, aliases identical, head identical compensating 3px. Visual preview inspected. Unity compile up_to_date; without driving Play; check mounted in a run.

## 2026-12-02 — Complete removal of the well below the Fortune Teller
- TowerGameController.HalWell.cs previously preserved all Y=0 triangles, including the well's stone base (26,88). It now removes the whole area x25..27/z87..89 and composes four grass tiles with the geometry/UV/material of the adjacent native tile (27..28,87..88). Applies to both styles; the later ApplyTownGroundDetail selects the HD overlay normally. Without changing the source file or shared mesh.
- Removes the circular prop (26,88) and restores 9 ground samples at 0. No wall/bridge surfaces in that area in the native catalog.
- Isolated validation without Play: 120 imported triangles removed, 8 grass restored, 0 remaining, patch centered (26,0,88), 9 samples, second call idempotent. The raw OBJ has 128 faces including 8 degenerate ones discarded by the importer; the first assertion assumed 128 and was corrected to match the actual mesh. docs/validation/HalWell/result.json and Before.cs.txt. Unity compile PASS. Without a visual check in a run.

## 2026-12-02 — Roost near the herbs
- RoostFieldCell in TowerGameController.Roost.cs from (80,101) to (80,105), 4 tiles below/+Z, just above the herb rows Z107..111. Keeps the height/open-cell search, quest condition, dialogue and deliveries. Requested adjustment in both modes; compile PASS, no visual test in a run.

## 2026-12-03 — White flowers without collision
- tools/build_town_stone_walls.py now includes page_8_clut_29710 in the decorative flowers. The town_stone_walls.json catalog was regenerated: 10 samples under the white flowers move from foliage height to ground 0, preventing blocking by the native grid; no wall/bridge/tree/well/other prop collision changed. Art intact, both modes.
- Offline validation PASS: surfaces 621, steps 54, bridge 198, props 36 identical; ground 936→946, only 10 new corrections at 0. The Native heights in the 10 samples were greater than 0.65. Evidence/backup docs/validation/WhiteFlowersCollision. Unity up_to_date; without driving Play. Check passage after reloading the town.

## 2026-12-03 — LOP2_WS color metadata for WMF
- LOP2_WS.mp4 had a BT709/fullrange matrix but undeclared primaries/transfer. A Streamcopy remux writes the H264 VUI and MP4 colr: primaries 1/transfer 1/matrix 1/fullrange 1, keeping the existing matrix/range. Inference: BT709 primaries/transfer follow the matrix already present; no pixel conversion. .meta preserved.
- ffprobe PASS 320x224/15fps/148.866667s/pc/bt709; SHA256 hashes of the decoded video and audio streams identical before/after. Backup/result docs/validation/PrologueColor. The reencoder now preserves color/range and fills missing primaries from the matrix, preventing regression. Python syntax PASS; the prologue was not replayed in a run to confirm the WMF warning.

## 2026-12-03 — Lossless WebGL budget

- The release WebGL reference build uses the Web profile, IL2CPP OptimizeSize and Brotli. Unity returned success, zero errors and two shader warnings in TowerNaturalFoliage. The folder delivered in docs/validation/WebBuildBudget/Baseline contains 1.216.131.343 bytes across 3.037 files. The .data.br takes 447.517.939 bytes, the .wasm.br takes 6.907.066, and StreamingAssets takes 761.579.203. The 3.019 StreamingAssets files match the sources byte for byte.
- Inside StreamingAssets, the HD interiors take 359.292.706 bytes. The catalog has 154 equivalent DXT groups and 225 redundant copies, with 59.562.695 bytes recoverable while keeping the logical names. The hash compares the decompressed mipmap chains and the groups require equal format and dimensions.
- Repacking the 1.798 canonical blobs and storing Brotli q5 only when smaller than the current Gzip recovers 21.247.349 bytes. XOR deltas with a fixed base per family save another 33.799.263 bytes in 243 of the 541 tested variants, after considering the best individual compressor and the base indication. The reconstruction confirms the same DXT chains. The combined estimated saving is 114.609.307 bytes before the aliases manifest. At least 101.522.037 bytes would still be missing to stay below 1 GB decimal.
- Inside the .data, the BuildReport assigns the largest serialized texture volumes to interior scenes, Tower/Retail HD and the RetailActions/Community atlases. That count predates the final compression. Prioritize shared references and proven redundant fallbacks and measure the gain in the package. The presence of a RetailActions atlas does not authorize removing the corresponding Community one without checking actor spawn.
- Assets/Editor/CloudflareWebBuild.cs forces Gzip. Recompressing the reference .data, .wasm and framework with Gzip level 6 added 88.476.759 bytes comparing the same data. The Cloudflare menu packaging requires its own measurement. No changes to assets or code, no run and no deploy.
- Reports in docs/validation/WebBuildBudget. The streaming hypothesis assumes keeping the visual result of the current pipeline, including GPU formats and mipmaps. The Graphify path was consulted and failed on the uv launcher. The estimate comes from byte comparison and the Unity BuildReport.

## 2026-12-03 — WebGL DXT deduplication for Unity Play

- WebStreamedTextureDeduplication runs after the WebGL build. It groups blobs by SHA-256 of the DXT chains, dimensions, format and mips. The group's smallest compressed copy stays in StreamingAssets/HdArt and aliases.txt maps the removed names in the output. The source files stay in the project.
- StreamedTextures loads the table once before requesting the blobs on WebGL. Each logical key keeps its own name, cache, events and sampling parameters. The URL requests the shared copy's bytes. The Brotli profile remains the profile used for Unity Play.
- Test in a copy outside Play Mode. 2.023 blobs became 1.798 and a 27.372-byte table. The 225 aliases rebuilt exact bytes, the remaining files are identical, three samples reached the GPU and repeating the post-processor produces the same result. Net saving of 59.535.323 bytes. The 1.156.596.020-byte projection uses the previous build as the base. Measuring the next full export and verifying loading in the published browser still remain.
- Evidence in docs/validation/WebBuildBudget/Dedup/result.json. Local Unity 6000.6 reference in Build.IPostprocessBuildWithReport.html. The index now includes the new script.

## 2026-12-03 — Selective Brotli for WebGL textures

- The WebGL post-build calls tools/repack_webgl_hd_textures.cjs with the Node from the Unity installation. After deduplication, each canonical blob is tested with Brotli q5 and only changes if the result with the ADBR marker is smaller. Each substitution passes a byte-for-byte comparison of the mipmaps. The files in the project stay in the Gzip format.
- The package carries the fallback Brotli decoder from the Unity installation as a local worker, under StreamingAssets/HdArt. AzureHdBrotli.jslib transfers the blob and receives the DXT bytes. StreamedTextures keeps the logical path and the texture parameters and keeps preloaded blobs compressed until use.
- Validation in a copy of the output and Unity outside Play. Of the 1.798 blobs, 1.125 move to Brotli and 673 stay in Gzip. The delivered decoder rebuilt 1.739.915.216 exact bytes. The JS bridge passed with a simulated heap, three textures were loaded to the GPU and a second run of the packager through Unity preserved the result. Console without errors.
- The net saving was 21.154.924 bytes after 92.425 bytes for the worker. The full package projection came to 1.135.441.096 bytes. Confirm the size of the next full export and the loading in the published browser. docs/validation/WebBuildBudget/Brotli/result.json.

## 2026-12-03 — Reversible differences between atlases in WebGL

- After the aliases and the selective Brotli, the packager groups CLUT pages of the same family, dimensions, mips and DXT format. Each group uses one complete atlas as its base. Each variant becomes an XOR against that base when the smaller of Gzip and Brotli, including header and base name, beats the full file. The verification rebuilds the bytes before accepting the swap.
- The local worker identifies the ADDX header, downloads the full base, decompresses the XOR and rebuilds the mipmaps before the upload. It stores one decoded base at a time. Re-exporting a reused folder copies the current source blobs before computing the differences, so that a stale delta does not survive the update of its base.
- 541 variants from 229 families were evaluated. The 243 accepted differences use 92 complete bases. The worker rebuilt 143.297.416 identical bytes, the JS bridge passed with a simulated heap and Unity loaded 3 samples to the GPU outside Play. The isolated re-export repeated the numbers and the Console stayed without errors. The additional net saving was 33.804.319 bytes and the estimated full size came to 1.101.636.777 bytes.
- The full export and the published Unity Play still require size and loading verification. A base may require an additional download on first use. Evidence in docs/validation/WebBuildBudget/Delta/result.json.

## 2026-12-03 — Scenery resolution reduction in WebGL only

- The 26 512 px PNG backdrops under Resources/Reimagined/Tower/Retail now use Max Size WebGL 256. The procedural fractal backdrop of the Redesigned is not a distributed PNG and keeps its parameters.
- After deduplication, the WebGL exporter tests trilinear opaque BC1 interior and exterior pages. The 512 px variant reuses the existing mipmap chain byte for byte. The test at equivalent 640 px limits the mean channel difference to 3/255 and the fraction above 12/255 to 3.5%. The 768 px size did not compress with mipmaps in the Unity test and would produce a chain with levels incompatible with S3TC.
- aliases.txt declares the physical sizes and applies the same reduction to compatible aliases. The packager considers size when forming XOR families. The Classic, the source textures and the character, portrait and interface textures keep their source paths.
- The isolated output was validated in docs/validation/WebBuildBudget/Scenery. 492 interiors and 119 exteriors reduced. Byte-for-byte test on 611 reduced mips and 1.187 full textures, with 85 aliases bound to the reduced pages. A/B samples on the GPU at equivalent 384 and 640 px, in the Editor outside Play, came to 0.03–1.17/255 mean difference per channel. The actual HdArt folder cut was 147.376.361 bytes after Brotli and XOR. Projection of 954.260.416 bytes before the backdrops' gain. The projection uses the reference build's size and still needs confirmation from the export in progress.

- Final confirmation of build_43cca6005c29. Release WebGL Brotli completed with zero errors and seven warnings. The size reported by the BuildReport was collected before the post-build. The actual size on disk was 947.054.739 bytes, with 1.800 HD files equal to those of the isolated test and 996 remaining StreamingAssets files equal to the reference. Delivery ZIP with index.html at the root and 947.709.537 bytes. Local Chrome started the player and requested the aliases table and nine HD files. A separate WebGL2 test loaded ten levels from two BC1 samples after decoding in the worker. No publication on Unity Play nor verification in a run. Evidence in build-result.json, archive-result.json and boot-result.json.

## 2026-12-03 — WebGL loading by area, General Store icons and browser cache

- Removed the global preloading of interiors, exteriors and monsters from the title/town. LoadInterior requests only the validated room's folder when starting the transition. The interior meshes and the other areas keep the normal request of the resources they use. Shared atlas dependencies in the package may come along with the room's art. There is no additional wait in the fade.
- The General Store catalog registers the shared file of 28 IDs. The three repeated native indices use bed, vest and aura_bike in each mode. The music box keeps using Tower/MusicBox and the redundant HD copy from the store was archived. The 57 PNGs and 57 metadata files with no references by GUID were moved to Old Files/General Store duplicate icons 2026-12-03. The extraction and install scripts generate only the canonical icons. The ನಾಲ four gifts present without a store icon already had that behavior and the prices, descriptions and IDs stay the same.
- The Web Brotli profile activates the AzureDreamsPWA template. CacheStorage receives only the shell's light files. Unity Data Caching and the HTTP cache serve the player's content. The worker revalidates aliases.txt and the decoder, preserves Range requests and clears the scope's legacy records. A test in an isolated Chrome confirmed the loader in the cache, .data/wasm/art outside CacheStorage, revalidation, Range, and preservation of another scope.
- Unity outside Play compiled without errors, resolved 66 icons and confirmed five final keys for each mode. The General Store and level 2 house previews loaded 33 and 40 atlases from their own folders respectively. Valid WebGL dry-run. Evidence in docs/validation/WebAreaStreaming. The validation does not include a new full export nor the publication.

## 2026-12-03 — Audit of the atlases embedded in WebGL

- AuditEmbeddedAtlases.cjs read the UnityWebData/UnityFS of UnityPlay.data.br from the Scenery build (440.309.331 bytes) and found the BuildReport's 4.413 Texture2D again, with the same serialized sum. Comparing objects without the name, there are 419 extra copies in 277 groups (119.209.460 serialized bytes). Examples outside the interiors: WandMotion03/06, Kim/KimBig/KimLittle and water_tiles families. The logical paths still have consumers.
- The 42 interior scenes contain 1.330 atlases named HdArt/Town/InteriorObjects. The 1.330 mipmap hashes match the streaming source blobs exactly. The total of these objects is 821.491.384 serialized bytes. Inside the scenes themselves there are 138 extra copies in 102 groups, already included in that total. UnityFS blocks occupied only by these objects sum 315.811.135 compressed bytes before the external Brotli. The final .data.br reduction must be measured in a new A/B build.
- Probable cause: TownInteriorScene uses ExecuteAlways, creates materials during OnEnable and assigns them to the MeshRenderer, including in the Editor. AssetMode triggers the synchronous decoding and the generated textures have no DontSaveInBuild. Next test: prevent serializing the temporary objects without disabling the previews, confirm that navigation in Classic uses the native source, that the Redesigned downloads only the visited interior, and compare the export with the same parameters.
- The 26 HD backdrops (1.707.160 serialized bytes) are loaded before the Redesigned material switches to the fractal. The Classic ones continue to be drawn and the HD backdrop_02 is a tool source for the portal. The 39 Community atlases with the same-ID RetailActions differ in size and SpawnActor still depends on Community's presence. There are six Community-only IDs (02, 06, 15, 16, 17 and 1d).
- No change to assets or runtime. Inventory with hashes in docs/validation/WebBuildBudget/Scenery/embedded-atlas-audit.json. Graphify tried to open but failed on the uv trampoline. Tracing through the index, GRAPH_REPORT and code. Current Unity Console without errors, without a compilation failure. The export audits the player from before the browser cache and preloading change.
## Duplicate monster Community atlases (2026-12-03)

- `TowerGameController.SpawnActor` now loads `Monsters/RetailActions/monster_XX` first and initializes `MonsterTurnSpriteView` even if the Community fallback does not exist; it uses Community only for species without RetailActions. `MonsterTurnSpriteView` continues preferring RetailActions in the `Awake`.
- `tools/build_community_monster_atlases.py` stops generating the static fallback when a matching RetailActions atlas exists. The remote animations in `StreamingAssets/Monsters/Community` continue to be generated. `tools/build_monster_hd_variants.py` uses RetailActions as the source of the palette indices and falls back to Community in the six cases without a pair.
- 39 duplicate Community atlases and their `.meta` were archived outside `Assets` in `docs/validation/MonsterCommunityAtlasDedup/Archived/Community`; a GUID sweep of serialized assets found zero references. The six Community ones without a RetailActions equivalent stay in `Resources`. The manifest records paths, hashes and GUIDs; 381076 bytes were removed from `Resources`.
- Static verification: 39 pairs and metadata checked, hashes of the audit file validated, zero GUID references, Python syntax validated. The Unity build/Console is left to the root agent; I did not run Play.

## 2026-12-03 — Aliases for duplicate PNGs in Resources

Archived 25 exact PNG/.meta pairs: Reimagined/Tower/KohWeaponsHD/WandMotion06 (equal to WandMotion03) and 24 water_tiles in Classic/Reimagined (v23 equal to v01; v06/v08/v09/v10/v11/v12/v14/v15/v17/v18/v19 equal to v03 in each mode). `AssetMode.Load<Texture2D>` resolves these logical names to the canonical atlas only when the original path does not exist; `TextAsset` and the selected mode stay independent. The texture fallback keyed by streamed HD also tries the canonical Classic PNG when the logical name no longer has a Classic copy. Files archived in `../Old Files/Exact duplicate resource textures 2026-12-03/Resources`, preserving their `.meta`/GUIDs. Hashes of the 25 archived files checked against the canonical ones; GUID searches found no serialized refs.

Kim.png/KimBig.png/KimLittle.png were kept: the PNG content is equal, yet Kim uses an importer without compression and a default limit of 4096, while Big/Little have compression and a default limit of 2048; in addition, the Big/Little keys are consumed by HD sprite loading and JSON. The JSONs were not changed. Unity/build/Play not run as requested; Graphify did not start (`uv trampoline failed to canonicalize script path`).

## 2026-12-03 — Prevent interior previews from being embedded in WebGL

- TownInteriorScene marks generated renderers, meshes, materials and the submerged background as DontSaveInEditor/DontSaveInBuild. StreamedTextures applies the same flags to the atlas decoded by the cache. The serialized dependencies of geometry and native textures stay in the scenes for runtime reconstruction.
- RetailFloorMesh requests the static backdrop only in the Classic. The 26 HD PNGs and .meta were archived in `../Old Files/Redesigned unused tower backdrops 2026-12-03`, with no consumers by GUID. The installer preserves portal generation directly from the HD source crop.
- The isolated validation in the Editor, without Play or save, passed in the level 1 house, the restaurant and the restored pool. Verified 81 temporary HD materials, the Classic restoration, 26 Classic backdrops and the missing-package fallback. Evidence in docs/validation/WebBuildBudget/EmbeddedAtlasFix/editor-result.txt.
- The Brotli WebGL export build_ab6b705ec7d2 completed with zero errors and 10 warnings. The .data.br went from 440.309.331 to 149.158.953 bytes (-66.1%); the full folder went from 947.054.739 to 653.451.612 bytes. The binary inventory and the BuildReport agree on 2.935 textures. The audit found zero embedded HD atlases in the interiors and zero static HD backdrops. The BuildReport confirms 39 RetailActions and six Community atlases.
- The recompiled Editor resolved 12 water aliases in each mode, the WandMotion06 alias and the 45 monster atlases. The isolated spawn confirmed Dragon/RetailActions and Flame/Community in both modes. The Chrome with an isolated profile opened the player and requested zero interior atlases at startup. There was no full run walkthrough. Reports in docs/validation/WebBuildBudget/EmbeddedAtlasFix.
- The AzureDreams-UnityPlay.zip file is 654.105.754 bytes, 2.814 entries, with index.html at the root. The CRC of all entries passed. The validation is local.

## 2026-12-03 — Shared HD atlas cache in WebGL

- StreamedTextures uses a canonical key for the queue, the preloaded blob, the decoding and the Texture2D entry when format, dimensions, mips and sampling match. Generation and the memory limit count one entry. Requests made before the aliases table are merged without losing the queue order. Ready still notifies each requested logical path.
- 199 of the 225 aliases from the previous export are eligible. The 26 resident aliases with distinct names keep their own instances because the style switch uses the atlas name to look up the animation bank.
- Edit Mode validation with the real table and one HD portrait confirmed a single instance for two paths, 1.398.128 bytes accounted once, two callbacks, generation update, sampling protection and wait cleanup on failure. Evidence in docs/validation/WebBuildBudget/SharedAtlasCache. Code compiled outside Play. The previous export served as the fixture; impact on browser frame time not yet measured.

## 2026-12-03 — Lossless PNG deduplication outside the HD blobs in WebGL

- The post-build calls dedupe_webgl_media.cjs after repack_webgl_hd_textures.cjs. SHA-256 groups only non-empty PNGs and a byte-for-byte comparison confirms each removal. The source files and the logical indexes stay intact.
- Dialogue portraits and floor icons resolve the canonical file through Media/image-aliases.txt only in WebGL. ResolveMedia still decides the mode before the alias. The gallery keeps using the download's logical name. For Community, the build manifest rewrites only action.file, with the original names, frames and durations.
- Verification in an isolated copy of the current files: 62 media aliases, 94 Community copies, 327 verified actions and 1.529.076 bytes of net saving after the table. A second run produced the same result. Unity interpreted the table and decoded the 55 canonical media PNGs. Compilation without errors, valid WebGL dry-run, no new full export. Evidence in docs/validation/WebBuildBudget/MediaDedup.

## 2026-12-03 — WebGL export with the verified optimizations

- The release Brotli export build_0fe01ada2cdf completed with zero errors and five warnings. The final folder takes 649.836.418 bytes against 653.451.612 from the previous export. The .data.br takes 149.157.251 bytes and stays with zero interior HD atlases and zero static HD backdrops embedded.
- The actual export contains 62 media aliases and 95 Community ones, with 1.230.138 net bytes eliminated by that stage and all 327 actions verified with equal bytes and animation data. The shared cache was confirmed in the IL2CPP metadata and 199 of the 225 HD aliases in the new table are eligible. The total difference between builds includes the rest of the project's current state.
- An isolated Chrome opened the player and downloaded no interior atlases at startup. Delivery ZIP with 650.459.726 bytes, 2.658 files, index.html at the root and a CRC test of all members approved. Reports in docs/validation/WebBuildBudget/VerifiedOptimizations. No publication nor in-game FPS measurement.

## 2026-12-03 — Duplicate equipment atlases

Comparing the current export of Resources/Reimagined/Tower/KohWeaponsHD with `docs/validation/WebBuildBudget/VerifiedOptimizations/embedded-atlas-audit.json` found two exact duplicates: Sword11/Sword12 (equal pixelHash and objectHashWithoutName in the report; 1.310.840 bytes serialized each) and WandStatic03/WandStatic06 (equal hashes; 1.310.844 bytes each). The current PNGs and importers are also equal in each pair; the removed GUIDs had no serialized refs. `AssetMode.Load<Texture2D>` keeps the logical keys Sword12→Sword11 and WandStatic06→WandStatic03. Files and `.meta` archived in Old Files. Serialized texture bytes avoided in the BuildReport: 2.621.684; raw PNG archived for these two: 13.469 bytes. WandMotion06 already had an earlier alias to WandMotion03 and was not counted as a new saving. JSON/poses did not change. Offline validation of hashes, metadata, GUID and aliases; no Unity/build.

## 2026-12-03 — Validation of WebGL transitions and of the equipment deduplication

- Local measurement via requestAnimationFrame in isolated headless Chrome, RTX 3060. Peaks: tower 1F via F2 170 ms, library and restaurant exits 60 ms, first restaurant entry 55 ms, library entry 45 ms and restaurant re-entry 15 ms. Static baselines up to 5.2 ms. One sample per scenario; it does not attribute the peak's cause in the engine nor cover the elevators.
- Unity Edit Mode: Sword12 → Sword11 and WandStatic06 → WandStatic03 returned the same texture in each pair; 10 equivalent poses in rectangle, pivot and scale, the Classic guard confirmed. pack_koh_weapons_hd.py preserves archived aliases in regeneration if the PNGs are identical. An isolated test verified the deduplication and the independent installation when the art changes.
- Release Brotli build_bc3fbaad000b completed with zero errors and seven warnings in other parts of the project. The .data.br audit verified the absence of the two duplicates, equality of the canonical pixels and 2.621.684 bytes of serialized texture removed. .data.br 149.157.251 → 149.152.439 bytes. The full package shrank 1.328.696 bytes, mostly due to other changes in the portraits and in the Community.
- The build starts in an isolated Chrome and the Unity Play ZIP is 649.131.100 bytes with CRC checked on the 2.658 members. Evidence, package and instructions in docs/validation/WebBuildBudget/Transitions. No publication.

## 2026-12-03 — First floor preloading in the initial awakening

- The prologue's Wake state starts the preparation. The StreamedTextures queue admits one speculative request at a time after the normal traffic. A real request can take over the pending key or the in-flight request. In the Redesigned there are eight blobs of Pulunpa, Noise and Troll, the Kewne atlas and the six portrait frames of the gate/tutorial. The elevator reuses its existing loader and texture. Unity prepares maps 03/06/07/08, geometry_2b, floor and water atlas, Classic backdrop, native icons and Kewne's HD layout via Resources.LoadAsync with priority -1.
- GroundItemIcons uses the manifest's 46 paths. The download follows the canonical alias, stores the compressed PNG in the controller and only decodes when showing the icon, spacing uploads per frame. The area switch releases the sprites and preserves the bytes for the first floor. Classic uses the native resources.
- Unity Edit Mode PASS for paths, low one-slot queue, exterior precedence, on-demand promotion and Resources priority. Release build build_3e52050202ac completed with 0 errors and 5 warnings. Chrome RTX 3060 with a clean profile: 61 background downloads at the awakening (8 monsters, 7 Kewne, 45 canonical PNGs and 1 elevator), after the bedroom's traffic. On the real house–gate–1F route none of those files was requested again. Largest interval observed at the awakening 20 ms and at the entry 120 ms. The sample uses the dialogue skip and does not measure time savings in a paired comparison.
- Evidence in docs/validation/FirstFloorPreload and a Unity Play ZIP with 646.541.504 bytes, 2.657 members and validated CRC. Graphify consulted via MCP. The local CLI failed on the uv trampoline.

## 2026-12-03 — External media audit

Area music is already outside the player Data: `TowerGameController.Music.cs` resolves names to `StreamingAssets/Media/Music` and `Media/Reimagined/Music` overlays; the scene does not serialize full tracks. The only music in Resources is `Music/LevelUp.ogg` and `Reimagined/Music/LevelUp.mp3` (short gameplay stinger), loaded via AssetMode per call; I did not migrate that AudioClip because it would change the style contract and require an audio stream runtime. `BabyCry` and the other effects stay under Resources/Sfx, out of scope for tracks.

The videos are already external: `Title/KONAMI.mp4`, `Title/LOP1_WS.mp4` and `Media/Prologue/{JO001_WS,JO002_WS,JO003_WS,LOP2_WS}.mp4`, loaded by VideoPlayer.url in the Title/Prologue scripts; the title sequence follows the names in the ReimaginedDemo's `_openingFiles` and keeps LOP1_WS for the background. Do not move or rename these streams. The ReimaginedDemo scene serializes `_prologueAngel` as GUID `9874b9629b3d4ae5990b2085a5dc6074`, so the angel texture still loads by scene reference despite the StreamingAssets fallback in `StartPrologue`; the other controller serializes null. Monster portraits stay in MonsterStatusPortraits.asset by GUID (286 items, many embedded portraits); they are data bound to UI/states and were left untouched in this task.

No media change was needed or independently safe. Audit based on the scripts, scene YAML and the previous BuildReport; Graphify unavailable due to a uv trampoline failure. I did not run Unity/build.

## 2026-12-05 — WebGL HD art halted the player with RuntimeError: unreachable

- Symptom as recorded before the cause was known: after naming the character and skipping the scripted events, the player halted inside Unity's main loop. No HTTP request had failed. The last console lines were `[HalWell] removed 120 well/base triangles and restored grass.`, then `Trying to get length of sound which is not loaded yet.` and `Trying to get metadata of sound which is not loaded.` Those two sound lines are not part of the failure: the working export logs them too when it reaches town.
- The town stopped the moment it asked for its first streamed HD texture: `RuntimeError: unreachable` in `Runner.Update` <- `StreamedTextures.Pump` <- `PumpDecode` <- `DecodeTexture` <- `GZipStream..ctor` <- `DeflateStreamNative_CreateZStream`. Disassembling that function in the built wasm shows the managed P/Invoke wrapper ends in an unconditional `unreachable`, and the module carries no il2cpp copy of `inflate`/`inflateInit2_`, only Unity's private `unity_z_*` set. Managed `System.IO.Compression` cannot run in a Unity 6 WebGL player, so nothing in the prologue was involved. Evidence: `Build/WebGL-sym-144424` (symbolicated) and the captured stack in the session log.
- Two defects kept every blob on that path. `WebStreamedTextureDeduplication.RepackBrotli` built the WebGL tools path from `EditorApplication.applicationContentsPath`, which on this install is `Unity.app/Contents`, while `PlaybackEngines` sits one level above the bundle: `Directory.EnumerateFiles(.../Emscripten/node)` threw `DirectoryNotFoundException`, Unity logged the post-processor exception and kept building, so the export shipped with no `StreamingAssets/HdArt/brotli-worker.js` and with every `.dxt5z` still in Gzip. `StreamedTextures` then sent only the `ADBR` and `ADDX` containers to the worker, so the plain Gzip blobs the packager deliberately keeps fell through to managed zlib anyway.
- `WebGLBuildTools()` now tries both roots. `ShipDecoderWorker(output)` assembles `brotli-worker.js` from `UnityLoader/Brotli.js`, `UnityLoader/Gzip.js` and `tools/webgl_hd_texture_worker.js`, the same layout `tools/repack_webgl_hd_textures.cjs` writes, so the two agree byte for byte: 116,771 bytes, equal to the published port's decoder apart from its trailing carriage return. A missing decoder raises `BuildFailedException` instead of shipping an export that cannot display HD art.
- The build no longer calls `RepackBrotli`, so blobs stay Gzip and neither the selective Brotli, the XOR families, the scenery reduction nor the chained `dedupe_webgl_media.cjs` runs. The method and its node lookup are kept, and now fail with a clear message when re-enabled.
- `StreamedTextures.DecodesInWorker` (was `NeedsWorker`) also accepts the gzip magic, so every container a blob can use decodes in the worker. `Assets/Tests/Editor/StreamedTexturesCodecTests.cs` and `Assets/Tests/Editor/WebStreamedTextureWorkerTests.cs` cover the routing table, the assembled worker and the missing-decoder failure.
- Verified in `Build/WebGL-worker-151624` (`Logs/webgl-worker-151624.log`) served locally: naming the character, holding Q to skip the scripted prologue and walking the town produced no trap, 161 `.dxt5z` blobs were fetched and decoded, HD residents, the HD interior and the full-resolution dialogue portraits rendered on screen, and the console reported no decode failures. Committed as `b556497cd`. Open: a full export with the published verification, the size numbers the packager used to report, and `TowerFloorManager.ReadEmbeddedSecondFloor`, which still inflates an embedded base64 Gzip in managed code — the same trap if `floor_02.bytes` is ever missing.

## 2026-12-05 — WebGL player storage: where saves live and how to move one

- Every write goes through `PlayerPrefs` (`SaveSystem.WriteSlot` calls `PlayerPrefs.Save()`), and the Unity 6 WebGL player persists `PlayerPrefs` into the IDBFS mounted at `/idbfs`. The whole save set is therefore one IndexedDB record, not one per slot: database `/idbfs`, object store `FILE_DATA`, key `/idbfs/<hash>/PlayerPrefs`, bytes in the record's `contents` field beside `mode` and `timestamp`. All `SaveSystem.SlotCount` `ad_checkpoint_<slot>` entries and every `ad_*` preference live inside that one container. `localStorage` was empty on the origins checked. The `UnityCache` database next to `/idbfs` is the downloaded-build cache and needs no backup.
- Unity flushes MEMFS to IndexedDB on its own after `PlayerPrefs.Save()`, so what actually persisted is verified by reading the record back from a fresh page context. `window.Module` is not reachable from the driving tool's evaluation context, so verification reads IndexedDB rather than the in-memory filesystem.
- A save is origin-bound twice over. IndexedDB is scoped to scheme, host and port, and the `<hash>` directory is itself per origin: the same build used `7d43682a6882ced9c42a81cfdaa6c1a9` on one local test origin and `f79f3db1e0351948e542df53cc4b253a` on another. Both keys were read; the derivation of the hash was not established. Serving a build on a new test port therefore finds no save and looks under a different key.
- To move a save to a new origin: boot the build there once so Unity creates `/idbfs` with its own schema, close the page, then replay the captured rows from any page of that origin that does not boot Unity (a path that returns 404 is fine, the origin is what matters). Two traps found the hard way:
  - `contents` must be a `Uint8Array`. Writing an `ArrayBuffer` makes Unity's mount-time `storeLocalEntry` abort inside `Object.writeFile` with `abort("Unsupported data type")` and the page dies at boot.
  - Confirm by reading the record back and comparing its sha256 with the captured file, never by trusting the write.
- A capture that has served well holds: the raw `PlayerPrefs` container as the game wrote it; a variant with the language key pinned (`ad_language=en`, a key the game no longer reads); `idbfs-snapshot.json` with every `FILE_DATA` row base64 encoded plus its `mode` and `timestamp`; `restore.js`, which replays those rows and remaps the hash directory to the target origin; a decoded `ad_checkpoint_0.json` for reading and diffing; and a `README.md` with the steps. The machine-local path and the hashes of the current captures are in `CLAUDE.local.md`, which is not committed.
- A save the owner has asked to keep is read-only: read the IndexedDB record instead of clearing it, and capture a backup before writing to any origin. Test against a throwaway port.

## 2026-12-05 — Driving the WebGL build in a browser for validation

- A plain `http.server` is not enough to serve an export. It has to send `Content-Encoding: br` for the `.br` artifacts (Unity emits brotli when the build's compression format is brotli), set `Cross-Origin-Opener-Policy: same-origin` and `Cross-Origin-Embedder-Policy: require-corp` because the build uses SharedArrayBuffer, and answer range requests with `206 Partial Content` because `VideoPlayer` and the music elements are HTML5 media that seek with `Range`; a `200` full-body answer makes them stall. The helper used this session (`serve_unity_webgl.py`) lives outside the repository; the three requirements are what matter. A `200` versus `206` difference on its own is not a build defect: `StreamingAssets/Media/Reimagined/Music/Town.ogg` is byte-identical in the archived and the local export, so the archived `206` versus local `200` comparison is only worth repeating if music playback itself misbehaves.
- Console capture has to be installed before the loader runs, so testing goes through a small `debug.html` beside `index.html` that records `console` and error output into page-level arrays and boots the same loader. Boot takes about a minute on a full export; read the recorded tail instead of watching the page.
- `reload` on a booted page wedges Unity's cache. Close the page and open a new one.
- Input goes through the driving tool's built-in automation, which delivers trusted page events over CDP (`Input.dispatchKeyEvent`). No OS-level input injection on the owner's Mac and no hand-rolled `KeyboardEvent`/`MouseEvent` dispatch on the canvas: his mouse and keyboard stay his. The built-in key press is down plus up only, so a hold gesture such as the prologue's hold-Q skip goes through the dev harness `key` command instead (see the `key` entry below): it sets Input System keyboard state inside the page, which is neither OS input nor a DOM event on the canvas. Never reach for OS input.
- Do not drive gameplay in the Unity Editor's Play mode on the owner's machine: it writes his `PlayerPrefs`. Gameplay validation runs against a CLI-built export (`unity build` writes `Build/WebGL-<tag>/` with its log in `Logs/`).
- `unity test --mode EditMode` has 13 pre-existing failures out of 265 on `main`, established by a baseline run of the unmodified tree (256 tests at the baseline; the 9 added since — `ConfirmKeyTests` and `TownMessageLifetimeTests` — all pass). A run is green when its failures are exactly that set.
- `chrome-devtools-axi` (invoked as `npx -y chrome-devtools-axi <command>`; no global install) is the driving tool: it spawns an isolated headless Chrome and exposes `open <url>`, `console`, `network`/`network-get` and `screenshot <path>`. A boot check of `Build/WebGL-msg-154623` through it confirmed: `data.br` answered `200`, the console held no errors or warnings, the title videos answered `206` range requests, and the intro movie and the 3D scene behind it rendered in screenshots.
- Each axi session gets its own bridge: port 9224 by default (`CHROME_DEVTOOLS_AXI_PORT`), one per `CHROME_DEVTOOLS_AXI_SESSION` name. The bridge runs until stopped unless `CHROME_DEVTOOLS_AXI_IDLE_TIMEOUT_MS` is set, and `stop` only addresses the session the current environment selects, so a bridge started on another port survives a bare `stop`. Find one with `lsof -nP -iTCP:<port> -sTCP:LISTEN`, then stop it with the same environment set or kill the chain by hand: the bridge's `node` process, its `chrome-devtools-mcp` child, and the headless Chrome carrying `--user-data-dir=/tmp/puppeteer_dev_chrome_profile-*`.

## 2026-12-07 — Dev harness page bridge (TASK-038.02)

- `task build:dev [TAG=<tag>]` builds the Web-Dev profile (`Assets/Settings/Build Profiles/Web-Dev.asset`, a copy of `Web.asset` that sets the `AZDR_HARNESS` scripting define) into `Build/WebGL-dev-<tag>/`, log in `Logs/webgl-dev-<tag>.log`. The release `Web.asset` profile does not define it, so the harness assembly (`AzureDreams.Harness`, define-constrained) and `Assets/Plugins/WebGL/AzureHarness.jslib` (plugin define constraint `AZDR_HARNESS`) are not in a release build. `HarnessBuildProfileTests` guards that split. Never ship a `WebGL-dev-*` export.
- The page gets `window.azdrHarness(commandJson) -> resultJson` and `window.azdrHarnessReady` (`true` once the bridge is installed, installed before the first scene loads). A driver polls `window.azdrHarnessReady === true` before the first call, for example `chrome-devtools-axi eval "window.azdrHarnessReady === true"`. The result is the `{command, ok, result|error}` JSON from `DevHarness.Run`.
- Limit: the bridge is synchronous. `azdrHarness` returns whatever the handler produced inside that one call, and WebGL runs on a single thread, so the game loop cannot advance between the call and its return. A command that needs more than one frame (waiting for a scene load, an animation, a wait-for-log) cannot block for it. Such a command must start the work, return a pending result right away, and be finished by a later poll command that reads the outcome on a later call. Waiting belongs in the driver (the MCP server polls), not in the page.

## 2026-12-07 — Dev harness MCP server (TASK-038.03)

- `.mcp.json` registers `azdr-mcp`, which runs `uv run --script tools/azdr_mcp.py` (inline dependency `mcp>=2.3,<3`; `pyproject.toml` and `uv.lock` are untouched). The code is the package `tools/azdr_harness/`: `axi.py` wraps `npx -y chrome-devtools-axi` (isolated session `azdr-harness`, port 9335), `serve.py` serves an export with brotli encoding, COOP/COEP and range requests, and `session.py` holds the guards.
- Tools: `open_build(build)` (an export directory or a tag meaning `Build/WebGL-<tag>`), `close_build`, `ping`, `state`, `command(name, args)` for any registered harness command, `screenshot(label)` (inline PNG, saved under the gitignored `Logs/harness/screenshots/`), `log_tail(pattern, since_launch, max_lines)` and `log_wait(pattern, timeout, since_launch)`.
- Guards: `open_build` refuses an export whose `unity-build.provenance.json` was not built with the Web-Dev profile, refuses to run when `window.azdrHarnessReady` never becomes true, and refuses a second open until `close_build`. No code path reloads or re-navigates a booted page.
- Console capture uses the axi `console` listing rather than a `debug.html` page-level array: the listing already holds every message since the page opened with no template change. `since_launch` filters to the current page session; `false` also returns lines from earlier sessions of the same server process.
- Tests: `uv run --with 'mcp>=2.3,<3' --with pytest pytest tools/tests/test_azdr_harness_*.py` (offline; the server registration test skips without `mcp`).

## 2026-12-07 — Core harness commands (TASK-038.04)

- Handlers never touch private controller state from the `AzureDreams.Harness` assembly. `Assets/AzureDreams/Scripts/HarnessGame.cs` defines `IHarnessGame` (gated by `AZDR_HARNESS`), and the partial `TowerGameController.Harness.cs` implements it with the game's own paths: invulnerability is the existing `_testInvulnerable` test flag (the same one numpad 7 toggles), tower teleport is the trap-warp sequence (`_playerCell`, `SetActorCell`, `CellPosition`, `UpdateCameraFollow(snap: true)`), town teleport checks `TownPositionOpen`. Two gated hooks live in `TowerGameController.cs`: an early return in `Update` while frozen and the overlay draw in `OnGUI`.
- Commands (all synchronous, result under `result`): `teleport {cell:[x,y]}` (tower only; refused outside 1..size-2, on a wall, NPC, creature or a non-walkable managed-layout tile, or while a turn is resolving) or `{position:[x,z]}` (town only; refused unless `TownPositionOpen`); `invulnerable` and `vulnerable` return `{invulnerable}`; `freeze` and `resume` return `{frozen}` (freeze skips `Update`, so input, turns and animations stop); `coordinates {on?}` toggles when `on` is omitted and returns `{coordinates}`; `console {line}` runs a registered verb and returns `{lines}`.
- `state` now carries `game`: `{area, floor, hp:{current,max}, mp:{current,max}, position:[x,y,z], cell:[x,y], invulnerable, frozen, coordinates}`, or `null` when no controller is in the scene. Area is the mode (`Town` or `Tower`).
- New console verbs go through `HarnessConsole.Register(verb, help, args => lines)`; `help` and `state` are built in. Through the MCP server every command is reachable with the generic `command` tool, for example `command("teleport", {"cell": [5, 5]})`.
- Running the harness EditMode tests needs no edit: `task test` first activates the Web-Dev profile (the only one that defines `AZDR_HARNESS`) with `unity run . -- -activeBuildProfile`, then runs `unity test`, so the harness tests are included even after a release `task build` left the Web profile active. There must be no failed tests, and `tools/check_test_results.py` fails the task when the run executed zero tests or an unfiltered run has no `AzureDreams.Harness.Tests` fixtures. `unity test` has no profile option, so the switch is a separate Editor launch (about 10 seconds); it changes only the untracked `Library/EditorUserBuildSettings.asset`, never enters Play mode, and does not affect `task build`, which passes `--profile` explicitly.

## 2026-12-07 — Tower harness commands (TASK-038.05)

- Commands (synchronous, result under `result`; all refused with an error and no change outside a live tower run, or while a turn is resolving): `floor {floor}` jumps through the trap-descent sequence (`JumpToFloor`, `BuildTowerFloor`, `CompleteFloorTransition`) and returns `{before, after}`; naming the current floor rebuilds it. `hp {value}` accepts 1..max and `mp {value}` accepts 0..max, both returning `{before, after, max}`. `give {item, amount?}` and `take {item, amount?}` (amount 1..20, default 1) change the carried inventory by item name and return `{item, amount}`; `give` needs room for the whole amount and `take` leaves worn gear alone. `spawn {species, level?, cell?}` (level 1..99) places a creature on the requested cell, or on the nearest free reachable tile, and returns `{species, level, cell}`. `kill {all?}` removes the nearest enemy, or every enemy with `all: true`, and returns `{killed}`. `seed {seed}` (1 or higher) sets the run RNG seed.
- Names match case-insensitively, exact first, then a unique prefix; an ambiguous prefix lists the candidates and an unknown name is refused. Items use the debug item picker catalog (English names, plus `<species> Egg`) and species use the egg catalog plus Beldo, through `DebugItemCatalog` and `DebugMonsterCatalog`, which the pickers now share with the harness.
- `kill` mirrors `TryTowerAttack`: it commits a wait turn and queues lethal hits on the damage ledger, so the turn's own resolution removes the enemies and fires the defeat handling. The enemies disappear when that turn plays out, not inside the command call.
- `seed` seeds `_towerRun.Rng`, whose next draw is the floor generator's seed (`TowerFloorManager.Generate(_floor, _towerRun.Rng.Next())`). It takes effect on the next floor built, so for a reproducible layout send `seed` and then `floor` with nothing else drawing from the RNG in between.

## 2026-12-07 — Walkthrough oracle (TASK-038.06)

- `tools/azdr_harness/oracle.py` parses `docs/walkthrough.md` (BSauls v3.0) into records that each carry their source heading and 1-based line: the fenced item tables of section 4 (name, `*`/`+` marks, power, attributes or usage with wrapped lines joined, sell price), the `#### N. Name` Monster Book blocks of section 5 (starting HP/MP/ATK/DEF or a `(see X)` reference, spell, habitat, fusion traits, ability) and the per-floor lists of 3.D. The result is cached as `Logs/oracle/walkthrough.json` (gitignored) each time the MCP server first loads it.
- Anything it cannot read is listed under `unparsed` with its line and a reason, never guessed. Today that is five Monster Book entries with no stats because they cannot be obtained as familiars (Takopoo, Mushroom, Maliling, Soil Claw, Lazy Frog) plus the 4.E rows whose wrapped or overrunning names cannot be split reliably; the full list and the rules that produce it are in the TASK-038.08 section below. TASK-038.08 added the table rows that follow a header-only fence, the trap list, the fusion trait chart and the town building costs, which this section originally said were not parsed.
- MCP tools on the `azdr-mcp` server: `oracle_item(name, category?)`, `oracle_monster(name)` and `oracle_floor(floor)` answer offline; `check_item`, `check_monster` and `check_floor` read the live values through the new read-only harness commands and return a field-by-field diff (`match`, `mismatch`, `not_comparable`, `live_only`; floors report `missing_live` and `live_extra`). `check_item` and `check_monster` take `live_name` for the cases where the game's name differs from the walkthrough's (the walkthrough says Balloon, the game Baloon; known spellings are aliased).
- Harness commands (work in town too): `item_info {item}` returns kind, id, equipment power (null for non-gear) and the native resale value; `monster_info {species, level?}` returns the level stats from `unit_progression.json` (level 1 by default, which is what the walkthrough calls starting stats); `floor_info {floor}` returns the species the encounter table rolls on that floor (floors 1 to 40; floors 2 and 40 have none).
- Every result is labeled `provisional` with a standing note: these are community values, they rank below the native values in this file and the decomp, and a mismatch means check the decomp (TASK-036). `oracle_monster` also compares the walkthrough's stats with the native unit catalog this file cites and lists disagreements. That catalog's level-1 stats were themselves taken from community sources, so agreement is not independent proof. Four monsters currently disagree: Naplass (HP 22 vs 11), Arachne (ATK 12 vs 6), Block (DEF 16 vs 8) and Golem (HP 15 vs 14, DEF 20 vs 10); the details are in `docs/validation/TASK-038.06/oracle-offline.txt`.
- `check_floor` compares only the walkthrough's "most dangerous" monsters, so `live_extra` is informational. Ghosh, a story duel opponent, will always be `missing_live` on floors 1 and 2.
- Tests: `uv run --with 'mcp>=2.3,<3' --with pytest pytest tools/tests/test_azdr_harness_*.py` (offline).

## Dev harness operator guide

How to drive a running build of the game from an agent. The per-task sections above ("Dev harness ...", "Core harness commands", "Tower harness commands", "Walkthrough oracle") record why each piece is the way it is; this section is the one to follow.

### Safety rules

- Never drive gameplay in the Unity Editor's Play mode on the owner's machine: it writes his `PlayerPrefs` saves. Everything here runs against a CLI-built WebGL export instead.
- The page runs in headless Chrome that `chrome-devtools-axi` spawns with its own throwaway profile (`--user-data-dir=/tmp/puppeteer_dev_chrome_profile-*`). A WebGL build keeps its `PlayerPrefs` in that browser profile, so saves written during a harness session never touch the owner's. Do not point the harness at a browser profile that holds real saves.
- The harness only exists in the Web-Dev profile. `task build:dev` defines `AZDR_HARNESS`; the release `Web.asset` profile does not, so the `AzureDreams.Harness` assembly, the `IHarnessGame` seam and `AzureHarness.jslib` are not compiled into a release build (`HarnessBuildProfileTests` guards that). Never ship a `Build/WebGL-dev-*` export; `open_build` refuses an export that was not built with the Web-Dev profile.
- Input goes through the driving tool's trusted CDP events only: no OS-level input, no synthetic `KeyboardEvent` on the canvas. A hold gesture (the prologue's hold-Q skip) is sent with the harness `key` command with `ms`, not through the driving tool.
- A booted page is never reloaded or re-navigated (a reload wedges Unity's cache), and only one build is open at a time. Close it, then open another.
- Checked on 2026-12-08 against a `task build` (Web profile) export: none of the harness markers (`DevHarness`, `azdrHarness`, `AzureDreams.Harness`, `HarnessConsole`, `HarnessBridge`, `IHarnessGame`, `AzureHarness`) appear in its decompressed data, framework, loader or wasm files, while the Web-Dev export has them (the control); booted in a visible headed Chrome in an isolated session, it exposes no `window.azdrHarness` and shows a fresh profile (Continue greyed out). Evidence is in `docs/validation/TASK-038/`. A headed window is `CHROME_DEVTOOLS_AXI_HEADED=1` with the default launch mode; never `AUTO_CONNECT` or `USER_DATA_DIR`, which would attach to the owner's own Chrome.

### Workflow

1. Build: `task build:dev TAG=<tag>` writes `Build/WebGL-dev-<tag>/` (log in `Logs/webgl-dev-<tag>.log`). It takes several minutes and cannot overlap another Unity run, so start it in the background. Check the log for `warning CS` lines.
2. Server: `.mcp.json` registers `azdr-mcp` (`uv run --script tools/azdr_mcp.py`), started by the MCP client. Restart it after changing anything under `tools/azdr_harness/`: a running server keeps its old tool list. To watch the run in a visible Chrome window, set `CHROME_DEVTOOLS_AXI_HEADED=1` in the shell or in `.env` (see `.env.example`) before the server starts.
3. Open: `open_build("dev-<tag>")` (a bare name means `Build/WebGL-<name>`, so a dev build needs the `dev-` prefix) or pass the directory path. It serves the export on a free loopback port, boots it once and waits for `window.azdrHarnessReady`. Boot takes about a minute. To start with PlayerPrefs already stored, pass `prefs`, for example `open_build("dev-<tag>", {"ad_language": "pt-BR"})`: each entry becomes a `?pref=<key>%3D<value>` param on the page URL, `HarnessPrefs` writes only `ad_` keys to `PlayerPrefs` before the first scene loads (and logs `[harness] seeded N PlayerPrefs key(s) from the page URL`), and the `pref` command reads one back as proof. The browser is headless unless `CHROME_DEVTOOLS_AXI_HEADED=1` is in the environment of the process that starts the MCP server; the MCP client has to be started (or `azdr-mcp` reconnected) with it set.
4. Drive: `ping`, `state`, and `command(name, args)` for everything in the catalog below. Calls are synchronous; the reply is the handler's `result`, and a refusal or bad argument is a tool error carrying the message.
5. Observe: `screenshot(label)` returns the PNG inline and saves it under `Logs/harness/screenshots/` (gitignored); `log_tail(pattern, since_launch, max_lines)` and `log_wait(pattern, timeout)` read the page console. `audio_log` and `audio_wait` read its `[audio]` lines (see "Audio verification" below). Copy anything worth keeping into `docs/validation/<TASK-ID>/`.
6. Tear down: `close_build()`. If a session is left behind, stop it with `CHROME_DEVTOOLS_AXI_SESSION=azdr-harness CHROME_DEVTOOLS_AXI_PORT=9335 npx -y chrome-devtools-axi stop` (see the axi bridge notes above for the manual cleanup).

A headless run starts on the title screen. Send `new_game` to reach the town, then `enter_tower` to start a tower run (both finish over later frames, so poll `state`). The tower commands below refuse with a clear error while the area is Town. TASK-050 ran teleport (cell), floor, spawn, kill, hp, mp, give, take and seed against a live Web-Dev export this way; evidence is in `docs/validation/TASK-050/`. Both start commands write `PlayerPrefs` (`new_game` clears the save stores, `enter_tower` saves the town variables), and in a WebGL export those land in the page's own storage inside the isolated headless Chrome profile, never in the Editor's `PlayerPrefs`. Run the harness tests with the normal `task test`: it activates the Web-Dev profile (`AZDR_HARNESS`) before the run and fails if the harness fixtures are missing from the results, and the failures must stay at the 13-item baseline.

### Command catalog

Every command takes one JSON object; through MCP that is `command("<name>", {...})`. Success returns the `result` shown; failure is an error and changes nothing.

| Command | Arguments | Result | Example |
| --- | --- | --- | --- |
| `ping` | none | `{pong}` | `ping()` |
| `state` | none | `{harnessVersion, scene, game, build}`; `game` is `{area, floor, hp, mp, position, cell, invulnerable, frozen, coordinates, interior}` (`interior` is the loaded interior scene id such as `Interior_14_monster_shop`, null outside an interior) or null with no controller | `state()` |
| `teleport` | `cell [x, y]` (tower) or `position [x, z]` (town), exactly one | `{teleported, cell or position}` | `command("teleport", {"cell": [5, 5]})` |
| `invulnerable` / `vulnerable` | none | `{invulnerable}` | `command("invulnerable")` |
| `freeze` / `resume` | none | `{frozen}` | `command("freeze")` |
| `coordinates` | `on` (bool, optional; omitted toggles) | `{coordinates}` | `command("coordinates", {"on": true})` |
| `console` | `line` (a registered verb and its words; `help` and `state` are built in) | `{lines}` | `command("console", {"line": "help"})` |
| `floor` | `floor` (1 to the top floor; the current floor rebuilds it) | `{before, after}` | `command("floor", {"floor": 12})` |
| `hp` | `value` (1 to max) | `{before, after, max}` | `command("hp", {"value": 5})` |
| `mp` | `value` (0 to max) | `{before, after, max}` | `command("mp", {"value": 0})` |
| `give` / `take` | `item` (name), `amount` (1 to 20, default 1) | `{item, amount}` | `command("give", {"item": "gold sword"})` |
| `spawn` | `species`, `level` (1 to 99, default 1), `cell [x, y]` (optional; else nearest free tile) | `{species, level, cell}` | `command("spawn", {"species": "kewne", "level": 5})` |
| `place_trap` | `trap` (display or effect name), `cell [x, y]` (optional; else Koh's cell), `armed` (bool, default true) | `{trap, armed, cell}`; a revealed trap on an open floor cell, replacing any trap there | `command("place_trap", {"trap": "bomb", "cell": [5, 5]})` |
| `familiar` | `species` (a monster-egg species such as blume or viper), `level` (1 to 99, default 1) | `{species, level}` | `command("familiar", {"species": "blume", "level": 3})` |
| `kill` | `all` (bool, optional; default the nearest enemy) | `{killed}` | `command("kill", {"all": true})` |
| `seed` | `seed` (1 or higher) | `{seed, appliesTo}` | `command("seed", {"seed": 173})` |
| `key` | `key` (a `Key` name such as `Enter`, `Q`, `Space`, `Up`), `frames` (1..600, default 3) | `{key, frames}` | `command("key", {"key": "Q", "frames": 130})` |
| `stairs` | none | `{cell: [x, y]}`, the stairs elevator cell of the current floor; nothing moves | `command("stairs")` |
| `art` | `style` (`classic` or `reimagined`) | `{style}` | `command("art", {"style": "classic"})` |
| `play_cue` | `kind` (`sfx`, `music` or `voice`), `cue` (see below) | `{kind, cue}`; the cue goes through the game's own play method, so the `[audio]` lines follow as for a gameplay trigger | `command("play_cue", {"kind": "sfx", "cue": "Trap817"})` |
| `stop_audio` | none | `{stopped}`; stops the area and level-up music, the prologue rain bed and every audio source the game started (the `[audio]` log shows a `stop` for each music and rain cue). Area music restarts on the next area change | `command("stop_audio")` |
| `pref` | `key` (a PlayerPrefs key that starts with `ad_`) | `{key, value}`; `value` is null when unset | `command("pref", {"key": "ad_language"})` |
| `new_game` | none; refused unless the title screen is up | `{requested, pollState}` | `command("new_game")` |
| `enter_tower` | `generated` (bool, default false); refused unless the town is loaded and idle | `{requested, pollState}` | `command("enter_tower")` |
| `leave_tower` | none; requires an idle tower run and refuses during transitions or a pending Beldo homecoming | `{requested, pollState}`; ends a survived run through the normal town return. Poll for `game.area` = `Town`, then wait for the home load and wake-up before continuing | `command("leave_tower")` |
| `enter_interior` | `id` (an interior scene id, a unique prefix, or a unique part such as `monster_shop`); town only | `{requested, interior, pollState}` | `command("enter_interior", {"id": "monster_shop"})` |
| `hold` | `item` (name); town only, refused while Koh already holds something | `{item}` | `command("hold", {"item": "gold sword"})` |
| `town_progress` | `day` (0..99) and/or `highest_floor` (0..40); town only | the values set | `command("town_progress", {"day": 1, "highest_floor": 12})` |
| `own_goods` | `goods` (a general store item id such as `bed`, `table`, `plant`); town only | `{goods}` | `command("own_goods", {"goods": "bed"})` |

`new_game` clears the saves and leaves the title without the prologue, so a repeat run starts from a clean slate (in the isolated browser profile only). `art` switches Classic or Redesigned art for the session without saving the preference. `enter_tower` starts floor 1 with the starter Kewne in the party on the retail floor layouts; `generated: true` answers the Kewne gate meeting as "no tutorial" and uses the generated layouts (floor 40 then has no seal, egg or planted sword). Both finish over later frames, so poll `state` until the area is Town, then Tower, before sending tower commands. `key` holds one keyboard key on the Input System keyboard, then releases it. Give `ms` (1 to 30000) to hold for that much unscaled time, the clock the game's hold-to-skip uses, or `frames` (1 to 600, default 3) to hold for a frame count; not both. A hold-Q to skip the prologue, credits or dialogue is `command("key", {"key": "Q", "ms": 2500})`, since the game needs 2 s held (use a margin). The reply returns at once and the release happens later in the page, so wait the hold out (or poll `state`) before the next input; a second key is refused while one is held, and closing the page drops the hold. Added for TASK-040.02 to reach floor 40; `ms` added for TASK-051.
| `item_info` | `item` | `{item, kind, id, power, resale}` (`power` is null for non-gear) | `command("item_info", {"item": "gold sword"})` |
| `monster_info` | `species`, `level` (1 to 99, default 1) | `{species, level, hp, mp, atk, def, luck}` | `command("monster_info", {"species": "kewne"})` |
| `floor_info` | `floor` (1 to 40) | `{floor, species}` | `command("floor_info", {"floor": 3})` |
| `trap_list` | none | `{traps: [{trap, effect, index}]}`, one entry per `TowerTrapEffect` (18) with the English display name | `command("trap_list")` |
| `trap_info` | `trap` (display or effect name) | `{trap, effect, index}` | `command("trap_info", {"trap": "go up"})` |
| `fusion_trait_info` | `species` | `{species, mask, traits, transferable}`: the unit catalog's talent bits and English names for the species, and the subset a donor can pass on (species-only bits removed, as `Fusion.ComputeFusionResult` does) | `command("fusion_trait_info", {"species": "kewne"})` |
| `building_list` | none | `{buildings: [{id, name, price}]}`, one entry per town `BuildingProject` (16) | `command("building_list")` |
| `building_info` | `building` (id or English name) | `{id, name, price}` | `command("building_info", {"building": "temple"})` |

Notes:

- `floor`, `hp`, `mp`, `spawn`, `kill` and `seed` need a live tower run and no turn resolving; `give` and `take` work in the tower and in the town (the town bag); `teleport` needs the matching area. `give` needs room for the whole amount and `take` leaves worn gear alone. `kill` plays out on the turn it commits, so the enemies vanish a moment after the call returns. `seed` takes effect on the next floor built: send `seed`, then `floor`, for a reproducible layout.
- Names match case-insensitively, exact first, then a unique prefix; an ambiguous prefix lists the candidates and an unknown name is refused. Items use the debug item picker's English names (and `<species> Egg`); species use the egg catalog plus Beldo.
- `place_trap` exists because the Num 2 debug trap picker (and every numpad debug shortcut) is editor-only: `TowerGameController.DebugKeyboard` is null in a WebGL export. Place the trap on a cell, then walk onto it with `key`; an armed trap springs on the step, and `teleport` does not spring it.
- `item_info`, `monster_info`, `floor_info`, `trap_list`, `trap_info`, `fusion_trait_info`, `building_list` and `building_info` are read-only and work in town. Their values come from the same data the game uses (`item_resale`, `unit_progression.json`, the encounter table, the `TowerTrapEffect` enum, the `BuildingProjects` table).
- A new verb goes through `HarnessConsole.Register(verb, help, args => lines)` for the `console` command, or `DevHarness.Register(name, handler)` for a command of its own; add a method to `IHarnessGame` when it needs controller state.

### Reaching shop and menu screens

The shop, book and dialogue screens read the game's keyboard actions, so the `key` command drives them: `E` is Interact and confirm, `Q` is cancel, and the arrow keys move a cursor. Enter does nothing. Take a screenshot after each step, because the headless page runs at a low frame rate and text types out slowly.

Start with `new_game`, then `enter_interior` to load a room (it refuses while Koh holds an item or a room is loading, and an unknown id is an error). The load is asynchronous: poll `state` until `game.interior` equals the `interior` the reply returned (it stays null in the town, or keeps the previous room, until the new room is adopted); leaving a room sets it back to null. A fresh game is on story day 0, when the monster shop master only apologizes, so run `town_progress {"day": 1, "highest_floor": 12}` first and enter the room afterward. These values and `own_goods` are written to the in-memory town variables only; no save is written by the command itself, and the WebGL `PlayerPrefs` stay in the throwaway browser profile.

Walking uses `key` with a direction and a frame count (about 40 frames per 2 units); `teleport {"position": [x, z]}` jumps to open ground and refuses blocked ground.

- Monster shop: `enter_interior monster_shop`, `teleport {"position": [16, 13]}`, `key E` (Master speaks), `key E` twice more for the greeting and the services list; `key Down` then `key E` opens Buy, `key Q` goes back, `key E` on the first row opens Sell.
- General store: `enter_interior general_store`, `key Up` for 40 frames, `key E` twice (Fur's greeting, then Buy, Purchases and Leave); `key E` opens the Buy list.
- Weedy's Monster Book: `enter_interior koh_house_1`, `teleport {"position": [15.5, 11.5]}`, `key Left` for 30 frames, `key Right` for 2 frames, `key E` (Weedy offers the book), `key E` (accept) for the index, `key E` for the first entry. Weedy moves about, so check the screenshot before pressing `E`.
- Koh home goods: bought furnishings only appear after a purchase, and there is no gold command, so `own_goods {"goods": "table"}` first, then enter any other room and `enter_interior koh_house_1` so the home reloads; `teleport {"position": [15.5, 11.5]}`, `key Up` for 12 frames to stand at the table, then `key E`. Weedy stays next to Koh and answers `E` with the book offer when close: pick "I'm too busy" (`key Down`, `key E`), face the table again with `key Up`, and press `E` again until the examine text ("A low dining table.") shows. Only goods with an examine box respond; the bed, canopy and carpets have none.
- Inventory item text: `give {"item": "gold sword"}`, then `key I`; the description is at the bottom of the screen.
- Heroine gift: `enter_interior general_store`, `key Up` for 40 frames, `hold {"item": "gold sword"}`, `key E` (the offer), `key E` on "This is for you" (her response).
- Restaurant dish: `enter_interior restaurant`, `key Up` for 45 frames, then `key E` six times with a screenshot between them: Patty's greeting, the eat choice, the seat line, the menu, the order, the served plate; the next `E` shows Koh's description of the dish.

### Walkthrough oracle

`docs/walkthrough.md` (BSauls v3.0) is a provisional text oracle until save states exist. `tools/azdr_harness/oracle.py` parses its item tables, Monster Book blocks, per-floor lists, trap list, fusion trait chart and town building costs into records with their source heading and line (cached as the gitignored `Logs/oracle/walkthrough.json`) and lists what it could not read under `unparsed`.

- Offline lookups: `oracle_item(name, category?)`, `oracle_monster(name)`, `oracle_floor(floor)`. Pass a category (`Swords`, `Balls`, ...) when a name appears in several tables. `oracle_monster` also lists where the walkthrough's starting stats disagree with the native unit catalog.
- Live diffs (need an open build): `check_item(name, category?, live_name?)`, `check_monster(name, live_name?)`, `check_floor(floor)` read `item_info`, `monster_info` and `floor_info` and return `match`, `mismatch`, `not_comparable` and `live_only` fields (floors return `missing_live` and `live_extra`). Use `live_name` when the game's name differs from the walkthrough's: the walkthrough says "Gold" for the Gold Sword and "Balloon" for Baloon.
- Traps, fusion traits, buildings: offline `oracle_trap(name)`, `oracle_fusion_trait(species)`, `oracle_building(name)`; live `check_trap(name?)`, `check_fusion_trait(species, live_name?)`, `check_building(name?)`. `check_trap` and `check_building` read `trap_list` and `building_list` once; with no name they compare the two sets (`matched`, `walkthrough_only`, `live_only`). `check_fusion_trait` reads `fusion_trait_info` and compares the chart's trait, mapped to the native talent name by the explicit `TRAIT_ALIASES` table, with the species' `transferable` traits. An unmapped trait or building is reported, never guessed. The walkthrough's Ashrua and Pickett are the game's Ashra and Picket (aliased).
- What those results say today: the walkthrough lists 18 traps and the game has 18 effects, but not the same 18: Monster Den is walkthrough-only and Go Down is game-only. The game's trap list carries no description to compare, so only the name is diffed. Every chart trait agrees by name with the native catalog; the disagreements are the notes in `docs/Monsters-Familiars.md` that qualify the chart, attached to the result by species: Viper (the trait is only an immunity to ATK loss, fusion does not pass the attack effect), Noise (Spell-proof is magic bind only), Kewne (a donor passes Unbrainwashable but not Survives Fusion) and Stealth (Rust-proof also covers Koh's gear and is not trolls only). Building costs agree for 15 of 16 buildings; Amusement Center is the one mismatch (the walkthrough says 30000g, the game's `arcade` project costs 3000g, which `TowerGameController.Construction.cs` also uses as its fallback), so check the decomp before changing either. `docs/Monsters-Familiars.md` has no trap values or building costs, so those results say so instead of claiming agreement. The walkthrough chart omits the species-only native traits (Abduct-proof, Bark-proof, Stealing-proof) because a donor never passes them on.
- Table rows that follow a fence holding only the header: in 3.C, in the Fusion Trait Chart and in 4.E the code fence closes right after the header and the rows follow unfenced. One rule handles all of them (`_scan_tables`): after a fence whose only line is a header (`Name` or `Monster Name`), the rows are the contiguous lines that follow, up to the first blank line, heading or fence, and a later fence with no header of its own continues the previous table of the same section. That is how the two 4.E rows (Blue Collar, Guru's Pot) and the Meat row, which used to be mistaken for a header, now parse. In a table with a `Found From` column, a wrapped name (Octopus Dumplings, Seraphim Sword) or a name that overruns its column by a single space (Healing Herb, Ultimate Egg) cannot be split reliably, so those rows are listed under `unparsed` and no record is made.
- Building blocks: 2.B has 16 fenced `Cost / Suggested by / Purpose` blocks, all parsed. Swimming Pool, Octopus Ball Stand and T-shirt Stand have no cost fence (they open on an event) and are listed under `unparsed`.
- Why every result is labeled provisional: community values rank below the native values in `docs/Monsters-Familiars.md` and the decomp, and the walkthrough has known errors (its section 7 lists game bugs). A mismatch means check the decomp (TASK-036), not that the game has a bug. The native unit catalog's level-1 stats were themselves seeded from community sources, so agreement is not independent proof either. `check_floor` compares only the walkthrough's "most dangerous" monsters, so `live_extra` is informational.

### Audio verification

The Web-Dev build (`AZDR_HARNESS`) writes one console line per audio event, and `audio_log` / `audio_wait` read them. A release build has none of it: call sites go through `[Conditional("AZDR_HARNESS")]` methods in `TowerGameController.AudioTrace.cs`, `AudioLog.cs` holds only the vocabulary constants, and the formatter and writer (`AudioLog.Harness.cs`) plus the music hook plugin (`Assets/Plugins/WebGL/AzureBgmLog.jslib`, define-constrained like `AzureHarness.jslib`) exist only under the define. `HarnessGatingTests` and `HarnessBuildProfileTests` guard that split. Checked on 2026-12-11 against a `task build` (Web profile) export: none of `[audio] kind=`, `AzureBgmLog`, `PollWatched`, `HookMusic` or `AudioTrace` appear in its decompressed files while the Web-Dev export has them, and it compiled without a `warning CS` line (`docs/validation/TASK-057/release-build-markers.txt`).

Line contract: `[audio] kind=<sfx|music|voice> event=<request|start|skip|stop|end> cue=<id> clip=<resource path> gain=<value> len=<seconds> reason=<text>`. Unset fields are left out, no field except `reason` contains a space (whitespace in a value becomes `_`), and `reason` is last because a load failure carries the request error.

| Event | Means |
| --- | --- |
| `request` | The game code asked for the cue (every silent early return below it logs a `skip`) |
| `start` | The clip was handed to the audio system (`Play`, `PlayOneShot`, `PlayScheduled`) or, for WebGL music, the page's audio element fired `playing`; `len` is the decoded clip length |
| `skip` | The request ended without sound; `reason` says why |
| `stop` | The game stopped a source or music cue (a cue change, a release, a scene reset) |
| `end` | A source stopped playing by itself: trap and Beldo voices, level-up music, WebGL music (`ended` event) |

Skip reasons: `sfx-volume-0`, `null-cue`, `clip-missing` (the resource did not load), `already-playing` (`PlayAreaMusic` with the cue that is playing, or level-up music running), `beldo-skipping` (the floor 40 fast-forward is silent), `same-frame-duplicate` (the same retail cue twice in one frame), `not-in-tower`, `clip-not-loaded`, `load-failed <error>` (the music request failed), `autoplay-blocked` (the browser refused to start music before a user gesture; the page retries on the next input and a `start` follows), `play-failed <name>`, `no-audio-track` (a cinematic without sound).

Covered paths: trap cues, retail SFX, Beldo voices and seal blink, area and cinematic music, level-up music, the prologue rain bed and scene sounds, theater, fusion, elevator, tower door, aura bike and the homecoming rain. One-shot SFX (`PlayOneShot`) have no completion callback, so they log `request`, `start` and `skip` but no `end`; the aura bike retriggers many times a second and logs only the first start of a run.

`play_cue` plays a cue directly, skipping the gameplay trigger, for cues a run cannot reach (the prologue and its rain). Accepted cues: sfx `Fusion`, `RainLoop`, `TowerDoor`, `Trap<hex>` (`Trap817`), `Prologue<hex>` (`Prologue704`), `Theater<n>` and `Casino<n>` (`Theater701`), a three digit retail id (`601`); voice `Voice1` to `Voice6`; music `LevelUp` or an area music cue. `ElevatorAscent` has no standalone play method, so it needs the real elevator. A `start` after `play_cue` proves the clip resolves and plays, not that the game triggers it at the right moment; say "direct call" in the evidence. The cue rules are in `HarnessCueRules` (`HarnessCueRulesTests`).

Reading it:

- `audio_log(kind?, cue?, event?, since_marker?, since_launch?, max_events?)` returns `{marker, events}` with each line parsed into `kind, event, cue, clip, gain, len, reason, line`. Call it once before the action to get a `marker`, act, then call it with `since_marker` to read only what the action caused.
- `audio_wait(kind?, cue?, event?, timeout?, since_marker?)` blocks until a matching event and returns it, or fails with the filters it waited for. Wait for `start` of the cue; if a `skip` arrives instead, `audio_log` shows its reason.
- Restart `azdr-mcp` (or reconnect it) after pulling these tools; a running server keeps its old tool list. The console read behind them (`Axi.console_after`) handles the CLI cutting a page at about 2000 characters; before that fix `log_tail` and `log_wait` silently dropped every message past the cut.

What a run can prove:

- The cue was requested, which cue, and with which gain.
- The clip resolved and decoded (`start` with a `len` that matches the file), or why it did not (`skip` with its reason). A missing or muted sound is no longer silent.
- That it started once (count the `start` lines for the cue after a marker) and, for the sources listed above, that it ended.
- That a music cue reached the page's audio element and was not blocked by autoplay.
- That a converted clip carries signal: `uv run tools/audio_levels.py <file> ...` decodes the shipped file with ffmpeg and reports duration, peak and RMS, and exits 1 on a silent file. The player cannot report it: `AudioClip.GetData` returns nothing for compressed clips in a WebGL export (measured in the Web-Dev export, `docs/validation/TASK-057/getdata-unreadable-run.json`), so a level is checked on the file, not on the playing clip.

What only a person listening can say: that it is the right sound, that it is audible at the right level over the music and effects, that a loop has no seam or click, that the music mix works, and that a sound lands on the right frame of the animation. A `start` line proves the game began the clip; it does not prove it reached the speakers. The log's own limits: the page's output is not measured, one-shot SFX have no `end`, and a clip played by something that does not go through these paths would not appear.

Rule for tasks: when audio is a closing criterion, the task cites an `audio_log` excerpt saved under `docs/validation/<TASK-ID>/` (the `[audio]` lines of the run, with the build tag and what drove it) and, for the part only a listener can judge, records an owner confirmation (who heard it, on which build) or leaves that part open. Never write that a sound "was heard" on the strength of a log line.

Worked example (TASK-054.01 Bomb hit sound, build `WebGL-dev-audio`, floor 1): after `new_game` and `enter_tower`, `kill all`, `hp 16`, `teleport [5, 6]`, take a marker, `place_trap {"trap": "bomb", "cell": [5, 5]}`, `key Down`, then `audio_wait(kind="sfx", event="start", since_marker=marker)`. The lines since the marker (`docs/validation/TASK-057/bomb-step-audio.txt`, the whole run with boot and music in `bomb-run.json`):

```text
[audio] kind=sfx event=request cue=817
[audio] kind=sfx event=start cue=817 clip=Sfx/Retail/Trap817 gain=0.65 len=3.382
[audio] kind=sfx event=request cue=601
[audio] kind=sfx event=start cue=601 clip=Sfx/Retail/Trap601 gain=0.65 len=0.511
[audio] kind=sfx event=end cue=601
[audio] kind=sfx event=end cue=817
```

That proves the Bomb step requests and starts the blast rumble (`817`) and then the hit (`601`, `PlayTrapSound("601")`), with no skip, and that both ran to their end; `audio_levels.py` on `Trap601.ogg` and `Trap817.ogg` reports peaks of 0.76 and 1.26 (resampling overshoot). That the hit sounds like the retail Bomb hit stays an owner confirmation. The script that drove it is not kept in the repo; the sequence above is the whole recipe.

## 2026-12-11 — Bomb trap uses the retail five-part blast (TASK-054.01)
Request: port the retail blast pattern from the upstream review (TASK-054).
- Before: `ExplodeTrap` hit a five-tile cross for a flat 10 with the victim's level and skipped walls.
- Now: the trap tile is hit at power 12 and four cardinal arms of eight tiles at power 6, ignoring walls, every hit at the player's level with the Fire element; arm tiles clear their trap, ground item, marker and loot. Details, source functions and deviations are in `docs/Tower.md` ("Bomb trap blast").
- Code: new `TowerGameController.BlastTrap.cs`; `DamageFromTrap` takes an optional level and element; `PresentBlastTrap` draws the same cells. The terrain traps still use `TrapCross`.
- Evidence: `docs/validation/TASK-054.01/`.

