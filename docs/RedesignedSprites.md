# Redesigned sprites

Per-character notes for the HD (Redesigned/Reimagined) sprite sheets, one section per monster or resident, in alphabetical order. Each section was a separate `docs/<Name>RedesignedSprites.md` note before 2026-12-05.

## Arachne HD — Redesigned

Species12 now resolves through `MonsterTurnSpriteView.Reimagined.cs`; new assets are exclusively `Resources/Reimagined/Monsters/HD/Arachne*`. Classic art, original prefab/collider, lift behavior and spawn renderer are retained. Actual Classic retail atlas is128px cells/16px pivot/64PPU; original local extraction uses96px cells. HD uses288PPU/384px cells,3840x3456/90sprites,5source views plus3mirrors.

Art is generated with imagegen based on `.tools/extracted_assets/rom_monster_sprites/12_Arachne.png/.json`, native bank21284864. This is an HD interpretation, not original HD extraction. `ArtExperiments/ArachneHD/FullSheet-v1/` contains references, four raw generations,90individual512px poses, atlas/JSON/GIF/ZIP/prompts and validation. `source-map.json` records all native ticks and curated frame aliases.

Idle0–4 and attack15–19 follow native commands. Walk5–9 is curated from8to5keyposes per view while retaining source ticks. Casting uses complete-body native35–39 as reference intent; detached/shared pieces are replaced by complete anatomy with technical rotated idle references(-60/0/60/180degrees) and newly generated volume. Sleep25–29 is represented by one complete curled pose per view. Hit50–54 has partial source captures, so complete original view references guide generated recoil. These reconstructions and curated clips are authored HD presentation, not claimed exact native animation recovery.

The HD defeated action stages four existing poses(recoil/roll left/roll right/curl). The unchanged `MonsterDefeatPresenter` species12 AnimateFade route plays the0.5s HD clip before16ticks of additive fade. No generic instant disappearance replaces it. This collapse is authored HD; the existing community defeat is itself a fallback from partial source poses.

Batch2 imagegen grouped21sprites(5attack+4roll phases for4views) instead of requested25. Installer explicitly maps these measured positions, padding unused column only for alpha-run segmentation; generated raw is preserved. Batch3 supplies the final rear roll plus sleep/hit. Temporary padding is never a runtime pose. Rear views keep the shell facing appropriately; native artwork remains authority.

Palette regions come from species12 catalog: jade legs3–7, olive shell8–15, violet sockets19–23. Neutral eye highlights stay fixed. One3region mask and4LUTs use existing shader. Atlas/mask importRGBA32/max4096/mips/Trilinear, mask linear; LUTs sRGB/no mips/Bilinear. Packing normalizes opaque bounds to reference dimensions; roll/curl/recoil use complete body anchors because raw parts cannot define a whole-body bounding box.

Reproduction: `tools/prepare_arachne_hd.py`, `tools/install_arachne_hd.py`, `tools/check_arachne_hd.py`. Technical Python crops/transforms references, resizes/packs generated art and derives masks; it does not paint anatomy. Evidence/scripts are in `Validation/ArachneHD/`, guarded against Play. In-game visual review remains with the owner; personal saves were untouched.

## Ashra HD

Implemented only in Reimagined/Redesigned via the existing `AssetMode` loader and species11 entry in `MonsterTurnSpriteView.Reimagined.cs`. Classic source atlas, prefab, AI, colliders, action durations, status effects and defeat presenter are unchanged.

### Source and authored content

Extracted `.tools/extracted_assets/rom_monster_sprites/11_Ashra.json/.png` identifies species11, bank `0x1437000`, cells128, origin `(33,99)`. The extraction omits964 shared parts/callbacks. `tools/build_retail_monster_actions.py` specifies idle0, walk5, attack15, magic45/body30 and sleep35. HD is an artistic reconstruction from this source, not a new extraction.

75 poses were generated with the built-in imagegen tool, three25cel sheets. Five authored views plus three mirrors cover eight directions. The idle and walk sequences preserve all eight native command weights; attack, magic, sleeping, recoil and collapse use authored poses. Existing gameplay continues to determine attack/cast durations. Stock species11 defeat remains its16tick fade; the manifest collapse poses are available to direct animation preview, without changing that gameplay route.

### Assets and reproduction

`Resources/Reimagined/Monsters/HD/Ashra.png/.json` contains a3840x3072 atlas,75unique poses plus five padding rectangles,384px cells and288PPU. Neutral size is registered against Classic. All cels share a measured cap diameter within each view and contact baseline440 before packing; poses retain uniform aspect ratio.

The RGB mask separates native CLUT families: red/ivory1–5, gold/brown6–9, violet10–12. Four LUTs use the original enemy/fire/water/wind palettes. This avoids treating contiguous but differently colored regions as one ramp.

Art, references, individual frames, GIF, prompts and ZIP: `ArtExperiments/AshraHD/FullSheet-v1/`. Run `python tools/install_ashra_hd.py`, then `Validation/AshraHD/Import.cs` through Unity script eval. Run `Validate.cs`, `Render.cs`, `Defeat.cs` outside Play and `python tools/check_ashra_hd.py`. Regenerate CODE_INDEX when adding tools.

### Validation

Unity import3840x3072,12mips,uncompressed,not readable and shader support passed. Outside Play:896weighted samples,56action/direction selections,8LateUpdate facings,4mode transitions,4palettes, frog/species isolation and native anchor passed. Six GPU renders passed for Classic/HD, four palettes and damage flash; neutral bounds differ by at most1px. Stock16tick defeat fade retains HD. Offline75alpha/bounds checks,80rectangles,256sequence entries, native locomotion tick equality, palette masks/LUTs, source SHA256 and ZIP CRC passed. Compilation and current Console checked. The owner still performs the final visual review in their game.

## Aunt HD no Redesigned

Banco original `obasan`, TOWN.BIN inicializador `0x4D314`, tabelas `0x800D66E8/0x800D66F0`. 21 IDs de quadro,12 clips/4direcoes com ticks nativos preservados. AtlasHD3456x1296/celulas432 com24px margem, escala6/160PPU. Recursos em `Resources/Reimagined/Town/Residents/Retail/obasan`; Classic preservado.

Arte imagegen guiada pela extracao nativa e estilo Patty/Guy, com recorte/limpeza alpha e ancoragem tecnica pelo banco original. Fontes, prompts,21PNGs,atlas,JSON,GIF,ZIP e validacao em `ArtExperiments/AuntHD/FullSheet-v1`. Grandpa corrigido apos usuario identificar oculos escuros indevidos; olhos visiveis na versao final.

Tres overlays adicionais `StreamingAssets/Media/Reimagined/Title/RainCast/AuntFront/Side/Back.png` cobrem prologo e fallback; canvas/limites do original ampliados6x, altura mundial mantida pelo loader existente. Manifesto atualizado. Roupa de piscina e retratos separados preservados. A cena de homecoming existente usa banco `silver` para o personagem com IDgrandpa; esse banco de outro morador nao foi alterado nesta tarefa.

Validacao sem Play/PlayerPrefs:384selecoes ponderadas/4trocas de estilo/2guardas de banco/ApplyBank real idempotente/8rendersGPU passaram por personagem (erro maximoGrandpa2px,Aunt0px);6stills/12selecoes de estilo passaram. Compilacao e Console atuais0erros0warnings. Nao foi conduzida uma partida ou cena completa.

### 2026-11-30 — Escala frontal do Grandpa e laterais da Aunt (Codex)

Corrigidos somente metadados HD: gigi.frames0..6 (frente) e obasan.frames7..13 (perfil usado em esquerda/direita). tools/calibrate_elders_hd.py mede alpha>=128 e usa média das poses neutras não afetadas: Grandpa211.5px equivalentes/160PPU=1.321875unidades; Aunt267px/160PPU=1.66875. frameScales uniformiza altura nos7frames de cada grupo; framePivots compensa escala mantendo exatamente o deslocamento original dos pés em cada pose. Não altera pixels/cores, largura relativa da anatomia,12clips/ticks ou os14quadros restantes de cada personagem. JSONs runtime Redesigned e FullSheet-v1 sincronizados; Classic, Silver azul, retratos e RainCast preservados.

Backup e relatórios em ArtExperiments/EldersHD/ScaleConsistency-v2. Instalador elders reaplica calibração quando houver manifesto v2. Validation/EldersScale/Validate.cs passou42sprites/14corrigidos/âncoras, ambos estilos no Editor foraPlay. Validate existentes:768weighted/8trocas/4guardas passaram; SpawnRoute2passaram;16GPU renders comerro máximo2px emrelação ao Classic. check_elders_hd.py:42poses/alpha/hash/clips/ZIP passaram. Índice399C#/248Python/239pastas atualizado; compilação/Console0erros0avisos. Não dirigiu partida/saves.

Na preparação, fixture nova assinou manualmente OnEnable duas vezes e deixou callback de objeto já destruído. Corrigido para assinatura única e removido somente esse callback morto via CleanupFixture.cs (1removido); rodadas finais passaram. As guardas legadas das fixtures antigas pressupunham que nikotiti/pool_niko não tinhamHD; agora selecionam Classic explicitamente para testar preservação da escala original. Nenhuma alteração em código runtime decorrente dessas falhas das fixtures.

## Baloon HD — Redesigned

Generated with imagegen from `.tools/extracted_assets/rom_monster_sprites/25_Baloon.png/.json` (species25, source bank22429696). Native body/balloon silhouette and enemy colors retained as an HD interpretation, not newly extracted HD art.

`ArtExperiments/BaloonHD/FullSheet-v1/` contains four raw generation grids, references, source-map,85 individual512px poses, complete3840x3456 atlas/JSON, animation preview and ZIP. Five trailing duplicate cells pad the compact10x9 atlas (90runtime sprites),384px cells,288PPU. Five source directions plus three mirrored views give eight gameplay directions.

Seven states use original weighted commands: idle0–4, walk5–9, attack45–49, magic55–59, sleep65–69, hit60–64. Attack/magic intermediates are curated onto the nearest of four generated keyposes per direction; exact mapping and original ticks are in `source-map.json`. Partial hit captures120/123 are reconstructed as complete side/back poses. Side-on sleep uses matching-direction idle cels because generated sleep faces drifted toward the front; rear sleep uses correctly facing spare cels from batch3. Defeated holds a hit pose while the existing special presenter performs spin/drop/fade. Shared source-bank effects and detached parts are not invented as additional gameplay states.

Runtime assets are only `Assets/AzureDreams/Resources/Reimagined/Monsters/HD/Baloon*`. The existing `MonsterTurnSpriteView.Reimagined.cs` lookup now includes25. No prefab/Classic asset or defeat presenter was replaced. Retail Classic uses128px cells/16px pivot/64PPU; HD scale and per-view anchor follow its opaque silhouette, including the original gap below the floating creature.

Native CLUT gold indices2–7 and red sac8–13 are distinct ramps; neutral eyes/teeth stay neutral. `Baloon_VariantMask` and four enemy/fire/water/wind LUTs use the shared shader. A spatial dome mask prevents orange reflections on the red sac from being mistaken for the gold rim. Texture import is uncompressedRGBA32, max4096, mips/Trilinear; mask linear, LUTs sRGB/no mips/Bilinear.

Reproduce technical packing: `python tools/prepare_baloon_hd.py` (references), then `python tools/install_baloon_hd.py` (requires generated raw grids). Python crops/scales/packs generated art; it does not draw anatomy. Editor scripts/evidence are in `Validation/BaloonHD/`, guarded against Play. In-game visual review is left to the owner because Play writes personal saves.

## Barong HD — Redesigned

Species31 (0x1F). Native `.tools/extracted_assets/rom_monster_sprites/31_Barong.png/.json`:96px cells,origin36/52,bank22958080,316 omitted shared parts. Classic `Monsters/RetailActions/monster_1f.png` preserved. Retaildefinition idle0/walk5/attack15/magic40/sleep20. Native idle4poses and walk4phases retained with full weighted sequences. Attack2/2/6/2 native timing retained in three regenerated complete bodies. Source-map records every pose/timing.

100 atlas poses:25idle(includes5unusedneutrals),25walk(includes5unusedneutrals),15attack,10authoredcasting,15authoredsleep,10authoredrecoil.5nativeviews+3mirrors,8directions/7actions. Sleep/casting/recoil are artistic reconstructions based on original body, not newly extracted ROM animations. Generated sleep rows2/3 reopened eyes; replaced with the matching first closed-eye row. Strong recoil added extra forelimbs and uses matching first recoil pose. Those curated repeats are explicit;100atlasposes are not100unique drawings.

Goldornatelionmask/greeneyes/redmuzzlecrestpaws/purplelayeredmane/darkhiddenbody retained. Maskregions:purple11..15,gold2..6,red7..10; greeneyes andivoryfangs kept. Deep torso shadows belowbrightness55 retained to avoid lifted red blocks.4nativeLUTs fromoneenemy sheet. Atlas3840x3840/100rectangles/384pxcells/288PPU. Originalboundingboxes/retailpivots drive registration. Only `Resources/Reimagined/Monsters/HD/Barong` and species31 lookup in `MonsterTurnSpriteView.Reimagined.cs` enable viaAssetMode. Classic/prefab/collider/AI/itemexchange/status/default16tickfade unchanged.

Built-in imagegen creates anatomy; Python slices/aligns/resizes/packs and makes masks/LUTs. Tools `prepare_barong_hd.py`, `install_barong_hd.py`, `check_barong_hd.py`; references/raws/exactprompts/100individuals/GIF/atlasJSON/ZIP in `ArtExperiments/BarongHD/FullSheet-v1/`. Editor evidence `Validation/BarongHD/`. No gameplayPlay or persistedsettings used; owner visual review in game remains.

### Atualização2026-11-30

Pendência concluída: importação, testes isolados de runtime/modos/quadros e verificações offline passaram. Ver evidências finais em Validation/BarongHD; testes semPlay/PlayerPrefs. Compilação eConsoleatual0erros0warnings. Esta atualização substitui as notas antigas de validação/integração pendente.

## Barry HD

21 native poses,12 clips and4directions from `bary`. Original provenance: {"slot": 16, "act_symbol": "F_act_bary", "initializer_file_offset": "0x47e60", "tables": ["0x800d5328", "0x800d5330"], "clut_offset": 0, "packages": [6, 1]}.

Generated with built-in imagegen using original pose sheet and Master/Coppe HD style reference. Native identity, costume colors and views retained; painted interpretation of details is authored. Original resources are preserved.

Runtime overlay: `Assets/AzureDreams/Resources/Reimagined/Town/Residents/Retail/bary.png/.json`,3456x1296,432px cells,6x original PPU (160). Native clips/weights/grounding preserved. `RetailTownResidentSpriteView.Reimagined.cs` resolves art on style changes.

Art, individual poses, GIF, prompt specification, original source hashes and validation: `ArtExperiments/BarryHD/FullSheet-v1`. Installation: `tools/install_barry_kim_hd.py`; checks: `tools/check_barry_kim_hd.py`; Editor evidence: `Validation/BarryHD`.

Gym Kims use distinct `Town/Residents/KimBig` and `KimLittle` aliases. Their Classic PNG/JSON are byte-identical copies of the existing `Kim` minigame resource; HD overlays reuse the corresponding painted21poses with the native gym's3clips, original scale and foot anchor. `ApplyNativeMinigameResident` chooses the alias by NPC ID. No original Kim asset is changed. Barry's gym spawn already passes through RetailResidentBanks; the existing bench/height arrangement remains.

Pool costumes, portraits and dialogue are separate resources, outside this normal-costume sprite replacement. Validation uses inactive isolated objects and GPU previews, never Play or saved gameplay. Whole-scene visual review remains with owner.

Classic alias import must copy native Kim TextureImporter settings and keep NPOT scale None (1024x384), via `Validation/BarryHD/ImportGymClassic.cs`. All21 Kim cels match retail pixels exactly with offset(32,58); this proves the HD pivot conversion.

Validation passed:384 weighted selections/4mode changes/2legacy guards and8GPU previews per normal bank, <=2px Classic/HD bounds, actual Apply routes, original hashes/alpha/ZIPCRC. Additional Kim gym96weighted/4modes/8GPU each,4actual helper routes across Classic/HD, byte-identical Classic aliases. Compile/currentConsole0errors/0warnings; Patty regression384weighted passed. No Play.

## Battnel HD — redesigned

100 generated body poses, five source views and three mirrored views. 7 states: idle, walk, attack, magic, sleep, hit, defeated. Atlas3840x3840, cells384px,288PPU. Individual512px PNGs, all-actions GIF and ZIP here.

Source: extracted_assets/rom_monster_sprites/13_Battnel.png/.json, species13, ROM bank0x1462000. Native six-phase idle and static walk timings retained. Attack40 and magic45 timing retained, but partial native command sprites are reconstructed as complete HD body poses. Hit and collapse are authored; they are not claimed original art. Sleep uses native command durations and authored complete poses; rear-threequarter first pose curated to the closed-eye seated cel. Native AnimateVanish defeat route preserved.

Blue CLUT2..7, orange8..11, magenta12..14, silver1 fixed. Mask and four LUTs installed beside runtime atlas. Original sprites and gameplay untouched. Only Reimagined lookup selects this sheet.

Generation: builtin imagegen; exact prompts in PROMPTS.md, untouched generation outputs in raw/. Technical packer tools/install_battnel_hd.py. Validation scripts Validation/BattnelHD/; offline checker tools/check_battnel_hd.py. Editor validation status is recorded in docs/RedesignedSprites.md.

Editor: import3840x3840 RGBA32, 896weighted samples,56action/directions,8LateUpdate facings,4mode switches,4palettes,frog/species guards passed. Native anchor identical0.109375;Classic/HD GPU bounds differ at most1pixel. Six GPU renders and16defeat ticks/4collapse stages passed. Compile0errors and current Console0errors/0warnings. No Play or saves driven. 100alpha/bounds checks,280weighted sequence entries,ZIPCRC and originalSHA passed. Visual in-game review remains with owner.

## Beldo HD — Redesigned

The native final-event body bank is `DUNGEON.BIN+0x904800`, CLUT at bank+0x2F000. `tools/extract_monster_sprites.py` exports species56 to `ArtExperiments/BeldoHD/FullSheet-v1/56_Beldo.png/.json`:648 local poses,159 animation records,96px cells and origin47,57. Shared parts/callbacks omitted by the extractor remain recorded, not invented as extracted art. The original20×5 RGB `Sprites/Monsters/Community/BeldoActions.png` is the Classic reference. `build_retail_monster_actions.py --beldo` uses idle/walk96, attack104 and magic112.

### Art and integration

75 generated gameplay cels, seven states and eight view directions (five authored plus three mirrored),3840x3072 atlas/80rectangles including padding,384px cells,288PPU. Original body silhouette guides scale and pivot; the existing approved Beldo portrait guides face, voluminous cyan hair, white scarf/gloves, charcoal outfit and purple/gold cape. Anatomy, action and directional interpolation are artistic HD reconstructions, not extracted originals. Native command weights `[2,2,2,4,8,8,6,4]` are retained in idle/walk/attack/magic; existing gameplay owns playback/action duration.

`MonsterTurnSpriteView.Reimagined.cs` maps56 to `Beldo`. `TowerGameController.SpawnActor` explicitly calls `InitializeReimaginedPresentation` for56: `MonsterPalettes.Apply` otherwise returns early because the genus palette catalog has no Beldo entry. Both the31F vision and40F boss use this route. The RGB colors remain fixed; no invented elemental LUTs. Classic retains its original atlas and prefab. Combat, dialogue, rescue-strike removal and original16tick fade are unchanged. Existing dialogue portraits are a separate already-HD path and were not replaced.

### Files and reproduction

`tools/install_beldo_hd.py` slices/aligns/packs imagegen art and installs only `Resources/Reimagined/Monsters/HD/Beldo.png/.json`. `ArtExperiments/BeldoHD/FullSheet-v1` contains sources, original references,individual frames,manifest,GIF,ZIP and prompts. `tools/check_beldo_hd.py` verifies alpha,rectangles,weights,source hashes and delivery integrity. Editor scripts in `Validation/BeldoHD`:Import,Validate,Render,Defeat,Prefab,Spawn. Run scene-object validations outside Play; no saves or persisted art-style settings should be touched.


The explicit initialization loads only the overlay and is safe before the inactive sprite prefab has run Awake. It does not force a palette rebuild against uninitialized Classic frame columns. Spawn validation keeps the controller host inactive and never executes its save-loading Start; only the isolated sprite lifecycle is simulated.

### Validation — 2026-11-29

Import3840x3072/12mips/uncompressed/non-readable and shader support passed. Editor896weighted samples,56action-direction selections,8LateUpdate facings,4mode transitions,4palette-enum checks (RGB color stays identical),native anchor and species/frog guards passed. Six GPU renders passed; Classic/HD bounds differ by at most1px; damage flash works. Stock16tickfade retainsHD. Two actual prefabs pass6mode checks, and the real `SpawnActor` passes4checks for boss/vision in Classic/Reimagined without activating the controller or touching saves. The first spawn test caught an early palette/frame initialization error; the dedicated overlay initialization fixes it, and the repeat passed.

Offline75alpha/bounds checks,80rectangles,312sequence entries,native weights,sourceSHA256 and ZIP CRC passed. Compilation/currentConsole show0errors; one pre-existingUAC0005 warning remains in `PipelineDisconnectedResponseTests.cs:108`. Final visual review in a normal player session remains the owner's review, not an unperformed implementation step.

## Block HD — Redesigned

Species20 (0x14). Seventy complete body poses generated with imagegen from extracted `20_Block.png/.json`; five native views plus three mirrors give eight directions. Seven actions retain the native weighted ticks: idle, walk, attack, guard/casting, sleep, recoil, defeat. The original captures for sleep/recoil are partial: complete lowered sleeping and recoil bodies are artistic reconstructions, not newly extracted frames. Batch2 generation grouped phases in rows, corrected explicitly in the packer.

Installed only under `Assets/AzureDreams/Resources/Reimagined/Monsters/HD/Block`: 3840x2688 atlas,70 trimmed rectangles,288PPU, mask and four native CLUT LUTs. Body uses indices2..12; pink-red eye uses13..15. `MonsterTurnSpriteView.Reimagined.cs` species lookup selects these through AssetMode. No prefab/collider/gameplay edits. Classic source files retained. Existing sixteen-tick fade presentation remains unchanged.

Tools: `tools/prepare_block_hd.py`, `install_block_hd.py`, `check_block_hd.py`. Source references, raw generations, individual frames, JSON, GIF, prompts and delivery ZIP in `ArtExperiments/BlockHD/FullSheet-v1/`.

Validation in Editor without Play or saved settings:70sprites,896 weighted samples,56 action/direction presentations,8 LateUpdate facings,4 mode switches,4palettes, frog/species guards;16 fade ticks;6GPU renders. Classic/HD bounds agree within1pixel. Compilation zero errors/warnings. Technical alpha/bounds/ZIP CRC checks recorded in validation.json. Visual review during gameplay remains with owner.

Console check: groundTruth reports zero current errors/warnings. Historical UnityConnect token-exchange errors7420/7421 are Editor service authentication failures, unrelated to Block rendering. No Play test was performed.

## Blume HD no Reimagined

Espécie27 seleciona Monsters/HD/Blume pelo loaderHD existente.80poses384px em atlas3840×3072RGBA,240PPU,JSON7ações/8direções. OrigemROM42,66 e base71 do quadro0; instalador tools/install_blume_hd.py converte a âncora artística sem redesenhar a folha aprovada. Arquivos em Resources/Reimagined/Monsters/HD/Blume.*. Classic usa os próprios assets; forma de sapo ignoraHD. O Blume do Roost usa SpawnActor comspecies27 e recebe o mesmo loader.

MáscaraR/G e4LUTs:corpoverde índices2–8,florcoral10–15 daCLUT nativa. O gerador separa essas rampas em build_monster_hd_variants.py. Uma única folha serve enemy/fire/water/wind. ImportaçãoHD/máscara/LUTs segue docs/MonsterHDColorVariants.md.

Fonte e limitesartísticos em ArtExperiments/BlumeHD/FullSheet-v1/README.md; reações com partes nativas parciais foram reconstruídas. Nenhum sprite original substituído. ValidaçãoEditor semPlay em Validation/BlumeHD, sem acessar saves.

## Chero HD

28poses/12nativeclips/4directions, bank serohiki for NPC chero. Source: {"slot": 37, "act_symbol": "F_act_serohiki", "initializer_file_offset": "0x51fa8", "tables": ["0x800d7c7c", "0x800d7c84"], "clut_offset": 0, "packages": [6, 1]}.

Built-in imagegen faithful painted interpretation using original poses and Master/Coppe style. Original clothing colors, cello/bow and native view order retained. Authored detail reconstruction; not an original extraction.

Overlay only Assets/AzureDreams/Resources/Reimagined/Town/Residents/Retail/serohiki.png/.json,3456x1728/432cells/160PPU. Native clips/timing/source/grounding preserved. Existing RetailResidentBanks.Apply routes chero; allowlist added to RetailTownResidentSpriteView.Reimagined. Concert music/dialogue remain unchanged. No class refactor, graph rebuild unnecessary for allowlist addition.

Art/prompts/raw/individuals/GIF/ZIP: ArtExperiments/CheroHD/FullSheet-v1. tools/install_chero_hd.py andcheck_chero_hd.py; Editor evidence Validation/CheroHD. Validation uses inactive objects/GPUpreview,neverPlay/saves. Whole-scene visual review remains with owner.

Passed:384weighted/4mode switches/2legacy guards/actualApply/idempotence/8GPU<=2px;28alpha/atlas/nativeclips/originalSHA/ZIPCRC;compile/currentConsole0errors0warnings. NoPlay.

## Cherrl Redesigned sprites

HD field art uses `cheril` through AssetMode.Load and the existing retail resident player, only in Reimagined. Classic PNG/JSON are unchanged.

Source: `{'slot': 13, 'act_symbol': 'F_act_cheril', 'initializer_file_offset': '0x48b6c', 'tables': ['0x800d56fc', '0x800d5704'], 'clut_offset': 0, 'packages': [6, 1]}`. 39 authored poses, 12 native clips, 4 directions. Native frame IDs/ticks/loops preserved. 432px padded cells, 6x pixels-per-unit and transformed pivot maintain the original foot anchor.

Art, raw sources, individual frames, alignment, hashes and previews: `ArtExperiments/CherrlHD/FullSheet-v1`. Isolated Editor checks: `Validation/CherrlHD`. No gameplay/PlayerPrefs used. Final validation results are recorded there. Swimming costumes and portraits use their existing separate resources.

### Validation — 2026-11-30

Import passed; 384 weighted selections,4 mode switches,2 legacy guards, actual ApplyBank/idempotence, 8 GPU renders (max bounds error 2px), alpha/atlas/source hashes/ZIP passed. Nico/Selfi/Patty regression passed. Compile and current Console:0errors/0warnings. No Play Mode or saved game validation.

### Cherrl with shawl / Chappy / recovery — 2026-11-30

Completed the previously omitted alternate banks: cheril_window21poses (shawl), cheril_bed21poses (holding gray Chappy rabbit plush), cheril_recovery25poses. Native TOWN.BIN initializers0x48964/0x489ac/0x489fc and tables0x800d55a0/55a8,55e8/55f0,5624/562c retained in the JSON source metadata. Authored HD artwork from native references, same identity as the approved hat version.

Each bank is loaded only via the Reimagined retail allowlist. Existing CherrlWindow and CherrlWalk scene bank switches are unchanged.67poses/36nativeclips/4directions;432pxcells/6xPPU/native ground anchors. Sources, frames, PNG/JSON/GIF/ZIP, provenance and validation: ArtExperiments/CherrlShawlHD, CherrlChappyHD, CherrlRecoveryHD. Native reference grids: ArtExperiments/CherrlHD/Variants-v1. tools/install_cherrl_hd_variants.py and check_cherrl_hd_variants.py reproduce packing/checks.

Validation:3imports,1152weighted selections,12style switches,6legacy guards,3actualApplyBank/idempotence,24GPUrenders(max2px Classic/HD bounds),14cross-bank transitions in both styles without duplicate renderers; alpha/nativehash/ZIPCRC passed. Compilation0errors0warnings,currentConsole0errors0warnings. Historical UnityConnect token exchange service exceptions occurred outside this code; no new game errors. No Play Mode/saved game test.

## Clown HD — Redesigned

Species16 is selected through `MonsterTurnSpriteView.Reimagined.cs`. New assets live exclusively at `Resources/Reimagined/Monsters/HD/Clown*`. The original collider, lift behavior, spawn path, Classic graphics and16tick defeat fade are unchanged.

70imagegen poses,3840x2688 atlas,10x7cells384px,288PPU;5original direction views plus3mirrors. Art, references, generated raws, individual512px poses, PNG/JSON/GIF/ZIP/prompts are in `ArtExperiments/ClownHD/FullSheet-v1/`.

Source authority is `.tools/extracted_assets/rom_monster_sprites/16_Clown.png/.json` and the existing `tools/build_retail_monster_actions.py` species16 definition. Idle/walk use native0–4 as in the existing builder; attack30–34 and magic35–39 are curated onto3keyposes each per view, retaining native ticks in `source-map.json`; sleep20–24 uses5authored complete relaxed poses. Reactions reconstruct complete bodies where native135–144 contain detached parts. Front casting110/112/114 were regenerated in batch2 to replace incomplete torso-only generation in batch1. These are generated interpretations, not extracted original HD frames.

Raw attack banks have solid pink CLUT1 staging squares. Reference preparation uses the established marker-filtered retail composition for attack/magic/sleep, then full native direction references for incomplete hit captures. No pink marker squares are treated as anatomy. Original clean body reference IDs and curated aliases are recorded in source-map. Missing anatomy is reconstructed by imagegen; technical Python only crops/scales/packs and derives masks.

Current Classic retail atlas uses128px cells/16px pivot/64PPU, while extracted local pose sheet uses96px cells. Registration follows Classic idle opaque bounds per view; action metrics use cleaned retail compositions with partial casting/recoil bounds replaced by complete direction anchors. The floating gap below the tail is preserved; no extra flight offset was introduced.

Catalog species16 palette regions: green2–8, blue9–15, pink17–27/30/31. One3region mask and four LUTs use the existing shader. Neutral/pale details remain unmasked. Atlas/mask importRGBA32 max4096+mips/Trilinear; mask linear, LUTs sRGB/no mips/Bilinear. `tools/prepare_clown_hd.py`, `install_clown_hd.py`, `check_clown_hd.py` reproduce references, packing and checks.

Editor evidence is in `Validation/ClownHD/`, guarded against Play. Tests cover weighted playback/7states/8directions/modes/palettes/status/frog guards, GPU renders and the existing fade. Owner in-game visual review remains; no Play mode or personal saves were touched.

## Coppe HD no Redesigned

Banco original `koppe`, F_act_koppe, TOWN.BIN inicializador0x49E44, tabelas0x800D5F68/5F70.21quadros/12clips/4direcoes. Atlas3456x1296/celulas432/escala6/160PPU,24px margem. Frames/tempos/grounding/fontes originais preservados. Arte imagegen baseada no banco extraido e estilo aprovado Guy/Patty; recorte, limpeza alpha, alinhamento e normalizacao tecnica. Fontes/prompts/PNG/JSON/21quadros/GIF/ZIP/validacao em ArtExperiments/CoppeHD/FullSheet-v1.

Overlay em Resources/Reimagined/Town/Residents/Retail/koppe; allowlist RetailTownResidentSpriteView.Reimagined reconhece banco e recarrega preservando estado/renderer. BankFor("coppe") usa banco correto; teste Apply comID real passou removendo apresentacao antiga, chamada repetida nao duplica renderer. Loja de monstros/restaurante usam a rota normal; nenhuma rota especial adicional encontrada. Classic/retratos/dialogos/quests preservados.

Editor semPlay:384selecoes ponderadas/4trocas estilo/2guardas bancos/Applyreal idempotente/8rendersGPU passaram porpersonagem, limitesHD ate2px doClassic. Offline42quadrosalpha/atlas/clips/nativehash/ZIPCRC passaram; regressaoPatty384passed. Compilacao/Consoleatuais0erros0warnings. Nao testado em partida/cena completa, nao usadoPlayerPrefs. tools/install_master_coppe_hd.py e check_master_coppe_hd.py.

## Cyclone HD — installed Reimagined-only

80generated base poses, eight native views (no mirrored substitutes), seven action sequences. Built-in imagegen based on extracted29_Cyclone.png/json and captured Classic CycloneActions.png. Art interpretation, not extracted original art. Four raw generation batches and exact prompts in raw/,PROMPTS.md; source-map.json records native pose IDs/ticks. 512px individual frames,3840x3072runtime/art atlas,384px cells at288PPU,base440. Missing native body pieces reconstructed as full connected shells. Compact authored dormant poses maintain shell identity; shared eye/heart effects are not newly generated states.

Idle groups0–7, walk8–15, reverse-spin attack24–31, casting40–47, dormant63–70 and hit80–87 retain source ticks. Actual defeat uses unchanged12tick stretch/fade instead of the held defeated clip. Native rotation bank order is mapped into camera-relative octants explicitly; no mirroring. Existing dash and SFX preserved. Body now spins in HD too; wind copies reuse source sprites with transform pivot compensation, avoiding sprite allocations during LateUpdate. Wind renderers prepared at Start.

Resources/Reimagined/Monsters/HD/Cyclone.png/json/mask/fourLUTs, load via AssetMode. Body palette ramp indices2–15 from native species29, mint teeth/cobalt eye excluded. Four genus palettes via existing mask/LUT shader. Classic/prefab/source assets untouched. tools/install_cyclone_hd.py reproduces packing and installation (run from project root).

Unity validation without Play/PlayerPrefs writes:80sprites,896weighted samples,56action/facing selections,8LateUpdate facings,4mode switches,4palettes/status/frog/species guards,48dash spin+wind checks,retail stretch duration/scale.6GPUrenders(Classic,HD,fire,water,wind,flash); normal Classic bounds[82,64,173,183],HD[83,65,172,182],within1px. Compile0errors0warnings. Evidence Validation/CycloneHD/. No gameplay was driven; owner visual review remains. GIF Cyclone-all-actions.gif and ZIP available here.

## Death HD — Redesigned

Species15 (0x0F). Authority: extracted `15_Death.png/.json`,112pxsourcecells,bank21549056; retail definition `tools/build_retail_monster_actions.py` ActionSet Death0/0/(20,25)/40/10. Original capture omits416shared parts. HD uses75complete bodyposes (80runtime rectangles including5unusedpadding),8directions from5views+3mirrors,7actions. Idle retains native weightedticks. Locomotion,scythe attack,casting,sleep,recoil are authored reconstructions guided by the complete original idle silhouette; they are not newly extracted complete native frames. Original retail walk reuses idle; HD uses two restrained leg poses. Durations recorded in source-map.json.

Imagegen rawbatches grouped views incolumns; packer transposes them explicitly. Batch0rear-left erroneously faced forward; correctly oriented windup/recovery frombatch1 replace its idle/walk cels. Narrow redarmored figure,curvedhelmet,goldenorbs,silvercrescent scythe retained. Body width calibrated+3%, horizontal-.2nativepixel to match rendered Classic silhouette.

Reimagined-only atlas3840x3072/384cells/288PPU under `Resources/Reimagined/Monsters/HD/Death`, selected via species15lookup in `MonsterTurnSpriteView.Reimagined.cs`. Three palette regions: redCLUT2..6, bronze7..10,gold23..26; neutralsilver stays. Enemy/fire/water/wind LUTs use extracted palette data. Classic assets/prefab/collider/AI/gameplay remain unchanged. Default16tickfade preserved.

Tools: `prepare_death_hd.py`, `install_death_hd.py`, `check_death_hd.py`. Rawart/reference/prompts/75individuals/GIF/atlasJSON/ZIP in `ArtExperiments/DeathHD/FullSheet-v1`. Runtime/GPU/fade evidence in `Validation/DeathHD`. Editor-only; noPlay or persistent setting changes. Owner visualreview during gameplay remains.

Validation completed:75alpha/bounds,80rectangles,144sequence entries,896weighted/56action-directions/8LateUpdate/4modes/4palettes/frog-species guards,16fade ticks,6GPUrenders passed. Final Classic/HD bounds [93,65,164,224]/[93,66,164,224], within1pixel. Final calibration width+3%,height+1%,x-.2nativepixel,baseline+.4nativepixel. Compile0errors/warnings; noPlay. Codeindex andGraphify updated29324nodes/86407edges; six preexistingJSON extraction failures retained.

## Dragon HD — Redesigned

Species3 (0x03). Native `.tools/extracted_assets/rom_monster_sprites/03_Dragon.png/.json`:96px cells,origin35/65,bank20492288,534 omitted/shared parts. Original `Monsters/RetailActions/monster_03.png` preserved. Retail action definition:idle0,walk5,attack50,magic40 (body50),sleep25.

100 complete HD poses:15 native idle,30 native walk,5 unused neutral poses,10 reconstructed attack,15 authored casting,15 authored sleep,10 authored recoil. Native idle8/10/16/10 and complete six-phase walking8/10/8/6/8/10/8/6 with neutral interleaves retained. Attack native100/101,105/106,etc2/6ticks reconstructed into complete bodies because source commands omit shared parts. Casting6/12/18 andsleep14tick breathing are artistic complete-body reconstructions; not newly extracted ROM animations. Five source views plus3 mirrors,8directions/7actions. Generated rear-left attack116 and charge211 faced sideways; curated back-view counterparts121/214 replace them rather than displaying a face toward camera.

Adult silhouette with longneck/smallangularhead,ivory horns,darkpurple scaledskin,orange platedbelly/throat,black foldedbatwings and thicktail retained. Atlas3840x3840/100rectangles/384pxcells/288PPU. One enemy-color sheet, skin1..6 and belly7..11 masks plus native4LUTs; neutral details kept when outside colored ramps. Only `Resources/Reimagined/Monsters/HD/Dragon` and species3 lookup in `MonsterTurnSpriteView.Reimagined.cs` enable it via AssetMode. Original prefab/collider/AI/status remain unchanged; native16tick defaultfade retained.

Built-in imagegen created anatomy; Python only slices/aligns/resizes/packs and creates masks/LUTs. Tools `prepare_dragon_hd.py`, `install_dragon_hd.py`, `check_dragon_hd.py`; raws/references/exactprompts/100individuals/GIF/atlasJSON/ZIP in `ArtExperiments/DragonHD/FullSheet-v1/`. Editor evidence `Validation/DragonHD/`. No gameplay Play mode or persisted settings used. Owner visual review in game remains.

### Atualização2026-11-30

Pendência concluída: importação, testes isolados de runtime/modos/quadros e verificações offline passaram. Ver evidências finais em Validation/DragonHD; testes semPlay/PlayerPrefs. Compilação eConsoleatual0erros0warnings. Esta atualização substitui as notas antigas de validação/integração pendente.

## Dreamin HD — redesigned

75generated body poses,5source views and3mirrored views,7states (idle/walk/attack/magic/sleep/hit/defeated). Atlas3840x3072,80rectangles,384pxcells,288PPU. Art generated with builtin imagegen from extracted original species26 bank0x1579800 (26_Dreamin.png/.json). Native3phase idle/4entry walk timings retained. Attack25/magic30 durations retained while partial body/effect command entries map to reconstructed complete HD poses. Sleep/recoil/collapse are authored; not claimed extracted art. Fire-orb graphics from native commands are not painted into the HD body sheet. Gameplay/sleep abilities/AI/SFX/colliders and original16tick fade unchanged.

Enemy orange/gold cap and feet use CLUT8..13 mask and4nativeLUTs. Teal body/ivoryface/dark line eyes remain fixed. Classic original sprite/prefab assets preserved. MonsterTurnSpriteView.Reimagined.cs adds lookup26, loaded only through AssetMode in Reimagined.

Art raw/source-map/individual512PNG/GIF/ZIP/prompts here: ArtExperiments/DreaminHD/FullSheet-v1/. Packer tools/install_dreamin_hd.py; checker tools/check_dreamin_hd.py; Editor evidence Validation/DreaminHD/. Final validation: compilation0errors/0warnings; currentConsole0errors/0warnings. Editor896weighted/56action-directions/8LateUpdate facings/4mode switches/4palettes/frogandother-species guards passed. Original16tick fade passed,6GPUrenders passed; Classic/HD bounds differ by at most1pixel, nativeopaqueanchor0.109375 identical.75alpha/bounds,80rectangles,272sequence entries,originalSHA andZIPCRC passed. Owner visual review in-game remains. No Play or owner saves driven.

## Flame HD — Reimagined-only integration

60generated body poses, five painted views plus three mirrors, seven runtime actions. Art generated with built-in imagegen from native06_Flame.png/json (species6). Original Flame is an armored sword/shield monster, not a body made of fire. Dark metal armor,redscarf/shield,bluegauntlets/rim preserved. Sources/raw/prompts/model guide/individual512PNGs/GIF/ZIP in ArtExperiments/FlameHD/FullSheet-v1/.

tools/install_flame_hd.py installs3840x2304RGBAatlas/JSON,mask and4LUTs under Resources/Reimagined/Monsters/HD/Flame; MonsterTurnSpriteView HD lookup adds6. Classic/originalprefab/transform/source atlas untouched. Runtime384pxcells at288PPU(64native x6art x.75packing), pivots measured against indexed community96pxClassicbounds, opaque feet at96. Sprite bounds trim padding but keep anchor. Artwork is generated interpretation, not extracted original sprites.

Nativewalkgroups0–4,attack10–14,guard/cast30–34 retain originalticks. Selectedposes0–44,137–151. Idle holds sourcepose2+5*view. Sleep/defeat currently hold that idlebody; hit reuses attack recovery. These last mappings are explicit fallback presentations, not newly extracted sleep/hit/defeat art. Native separatefire/slash/spellcircle banks are not additional bodyposes and remain outside this replacement. Actual gameplay defeat keeps existing16tickfade. No Flame-specific renderer or weapon-equipment system changed.

Original species6 palette regions:blueaccents2–5,redcloth/shield6–9. Two separate masks/LUTramps keep metal neutral. Existing elementalpalettes and commonstatus/sapohiding retained. Future color customizations use sameatlas+LUT pattern.

Validation Unity6000.6.7f1,noPlay/PlayerPrefs:60sprites,896weighted samples,56action/facing selections,8actualLateUpdates,4modechanges,4palettes,status/frog/species guards.6GPUrenders Classic/HD/enemy/fire/water/wind/flash: normalClassicbounds[75,64,177,169],HD[76,65,177,169],within1px. Compile0errors0warnings.60alpha bounds/sourcehash/sequencechecks andZIPCRCpassed. Atlas/mask4096limit,RGBA32,mips/Trilinear/Clamp/nonreadable,Standalone/WebGL;LUTnoMips/Bilinear/sRGB. Evidence Validation/FlameHD/. No gameplay driven; owner in-gamevisualreview remains.

## Fon HD no Redesigned

Banco original `fon`, F_act_fon, TOWN.BIN inicializador0x49698, tabelas0x800D5A50/5A58. 36quadros/12clips/4direcoes. Atlas3456x2160/celulas432/escala6/160PPU. Clips/ticks/grounding/fontes originais preservados. Overlay em Resources/Reimagined/Town/Residents/Retail/fon; selecao/troca de estilo pelo RetailTownResidentSpriteView.

Arte imagegen guiada pelo banco extraido, retrato aprovado e estilo Patty/Guy. Fontes/prompts/atlas/PNGs/GIF/ZIP/validacao em ArtExperiments/FonHD/FullSheet-v1. Ferramentas tools/install_jorda_fon_hd.py e check_jorda_fon_hd.py. Jorda usa escala por vista sem normalizador de cabeca porque o topo da silhueta e o cajado, calibracao de altura1.015/ancora+2px. Fon conserva variantes de acao semoculos nosquadros21-30.

PlacePrologueActor aplica o banco yoda somente quando Jorda e criado no Redesigned; testeisolado da rota real confirmou bancoHD, ocultacao de primitivas, colliders desligados e prefabClassic preservado. A troca paraClassic numJorda iniciadoemHD restaura banco nativo. Rotas normais de cidade/construcao/homecoming ja usam Apply/ApplyBank. Fon aceita IDsfon ou terminados_em_fon viaBankFor. SemnovosRainCaststills, retratos/dialogos/questsinalterados.

Editor semPlay:384selecoes ponderadas/4trocas/2guardas/ApplyBankidempotente/8GPU porpersonagem passaram,erro limitesJorda1px/Fon2px. PrologueRouteJorda passou; regressaoPatty384passed.69quadrosalpha/atlas/hash/fontes/clips/ZIPCRC passaram. Compilacao eConsole atuais semerros. TesteinicialCLI excedeutimeout masresultado foi gravado; aposEditor estabilizar teste foi repetido comsucesso. Nao dirigimos partida/cena completa nemPlayerPrefs.

## Frog HD — redesigned

25imagegenbodyposes (20nativepose references plus5authored closed-eye rests),5views+3mirrors,7player states. Atlas1920x1920/25rectangles/384pxcells/288PPU. Native source species46 bank0x1727800, 46_Frog.png/.json; Classic reference is specialized RGB Sprites/Monsters/Community/FrogActions.png, retained in prefab. Green/ivory/red fixed RGB; no genus recoloring. IdentityLUTs/blackmask preserve colors even when a transformed actor has another species/palette.

Native idle and hop-cycle2/4/6/4/2 weights retained. Walk retains existing .16hop and run retains no positionalhop. Attack/cast have idle fallback because transformed units cannot use them; no new attack/magic capability. Sleep/defeat use authored closed-eye pose, hit reuses crouch. Existing16tick fade retained.

Integration: MonsterTurnSpriteView.Reimagined normalizes actual FrogActions to46 and selects FrogHD, while foreign fake frog flags keep the existing HD exclusion. No prefab/status/AI/collision change. PresentFrogForm continues to instantiate the same Frog prefab for Koh/Kewne/otherunits and restores original renderers after status ends. Owner saves/Play never driven.

tools/install_frog_hd.py,tools/check_frog_hd.py;ArtExperiments/FrogHD/FullSheet-v1 raw/frames/PNG/JSON/GIF/ZIP/prompts;Validation/FrogHD. Current status: compile/runtime/GPU validation pending.

### Atualização2026-11-30

Pendência concluída: importação, testes isolados de runtime/modos/quadros e verificações offline passaram. Ver evidências finais em Validation/FrogHD; testes semPlay/PlayerPrefs. Compilação eConsoleatual0erros0warnings. Esta atualização substitui as notas antigas de validação/integração pendente.

## Fur Redesigned sprites

HD field art uses `far` through AssetMode.Load and the existing retail resident player, only in Reimagined. Classic PNG/JSON are unchanged.

Source: `{'slot': 9, 'act_symbol': 'F_act_far', 'initializer_file_offset': '0x48db0', 'tables': ['0x800d5958', '0x800d5960'], 'clut_offset': 0, 'packages': [6, 1]}`. 30 authored poses, 12 native clips, 4 directions. Native frame IDs/ticks/loops preserved. 432px padded cells, 6x pixels-per-unit and transformed pivot maintain the original foot anchor.

Art, raw sources, individual frames, alignment, hashes and previews: `ArtExperiments/FurHD/FullSheet-v1`. Isolated Editor checks: `Validation/FurHD`. No gameplay/PlayerPrefs used. Final validation results are recorded there. Swimming costumes and portraits use their existing separate resources.

### Validation — 2026-11-30

Import passed; 384 weighted selections,4 mode switches,2 legacy guards, actual ApplyBank/idempotence, 8 GPU renders (max bounds error 2px), alpha/atlas/source hashes/ZIP passed. Nico/Selfi/Patty regression passed. Compile and current Console:0errors/0warnings. No Play Mode or saved game validation.

## Garuda HD — Redesigned

Species41 (0x29). Original `.tools/extracted_assets/rom_monster_sprites/41_Garuda.png/.json`,112pxsourcecells,bank23838720,389omittedsharedparts. Retail action definition `tools/build_retail_monster_actions.py`: Garuda0/5/(15)/55/35,magic_body45.75complete HDbodyposes:25idle/wingflap,15attack/guard,10authoredcast,15native sleep-body poses156..178withchain,10authoredrecoil. Idle/walk/sleep nativeweightedtimingretained; attackaddsinitialguard25etc before27/28. Cast/recoil are completebody artistic reconstructions,not newlyextractednativeframes.

5sourceviews+3mirrors=>8directions,7states. Batch0directionrows,otherbatches transposedcolumns. Misfacingrear-leftattack uses correctlyoriented castingrearview cels; rear-leftsleepphase172usesfirstcomplete rearrestpose. This rearattackcuration retains pinktip; otherattackviews usegreentip. Sleepincludes chain/greenanchor fromoriginalcapture. Greenattack/anchor is fixedartaccent (native26..31 not separatelymapped), while three masks mapbody2..7,wings/beak12..14,pinktip8..11. Pinkmaskreserved forlower20% to avoid recoloringpurplebodyhighlights. Four nativeenemy/fire/water/windLUTs; this shared greenaccent limitation is explicit.

Runtimeatlas3840x3072/384cells/288PPU,80rectangles(75poses+5unusedpadding),only `Resources/Reimagined/Monsters/HD/Garuda`, species41lookup `MonsterTurnSpriteView.Reimagined.cs` through AssetMode. Classic retailatlas2560x640/128cells,bottom16pxpivot preserved; native112cellsareseparateextractiongeometry. AIabduction/liftability/collider/prefab/default16tickfade unchanged.

Tools `prepare_garuda_hd.py`, `install_garuda_hd.py`, `check_garuda_hd.py`; raw/reference/prompts/75individualPNGs/GIF/atlasJSON/ZIPin `ArtExperiments/GarudaHD/FullSheet-v1`. Editor evidence `Validation/GarudaHD`:896weighted/56action-directions/8LateUpdate/4modes/4palettes/frog-speciesguards,16fade ticks,6GPUrenderspassed. Classic/HD bounds[71,60,187,186]/[71,60,186,186],within1pixel. Compile0errors/warnings. NoPlay orpersistedsettings; owner visualreviewingame remains.

Import recovery: initial asynchronous Editor refresh overlapped mask regeneration and logged two transient read/import errors. Final `Validation/GarudaHD/Recovery.cs` force-reimported and decoded all6textures; GPU6renders rerunpassed afterwards. Console historical entries were notcleared; no newerror aftercursor7425. This supersedes any inference that currentConsolecount alone is zero. Graphifyupdated29380nodes/86527edges, sixpreexistingJSONASTfailuresretained.

## Ghosh Redesigned sprites

HD field art uses `gosh` through AssetMode.Load and the existing retail resident player, only in Reimagined. Classic PNG/JSON are unchanged.

Source: `{'slot': 6, 'act_symbol': 'F_act_gosh', 'initializer_file_offset': '0x497f0', 'tables': ['0x800d5bd8', '0x800d5be0'], 'clut_offset': 0, 'packages': [6, 1]}`. 45 authored poses, 12 native clips, 8 directions. Native frame IDs/ticks/loops preserved. 432px padded cells and 6x pixels-per-unit.

Art, raw sources, individual frames, alignment, hashes and previews: `ArtExperiments/GhoshHD/FullSheet-v1`. Isolated Editor checks: `Validation/GhoshHD`. No gameplay/PlayerPrefs used. Final validation results are recorded there. Swimming costumes and portraits use their existing separate resources.

### Historical v1 validation — 2026-11-30

Import passed; 768 weighted selections,4 mode switches,2 legacy guards, actual ApplyBank/idempotence, 16 GPU renders (max bounds error 2px), alpha/atlas/source hashes/ZIP passed. Nico/Selfi/Patty regression passed. Compile and current Console:0errors/0warnings. No Play Mode or saved game validation.

### Crisp redraw v2 — 2026-11-30

Replaced the soft, enlarged source art with six imagegen sheets: five directional locomotion sheets and one gesture sheet. Current sources, packed atlas, 45 individual frames, GIFs and backup live in `ArtExperiments/GhoshHD/CrispSprites-v2`. `tools/install_ghosh_crisp_hd.py` registers all bodies to278px equivalent height (1.7375world units), centers and a constant foot offset0.05. Frame scales/pivots compensate fractional rounding. Cadence, native frame IDs and all12clips are unchanged. Classic, portraits and pool resources are untouched. The general resident installer delegates to this version.

Offline45alpha/atlas/height/center/foot/hash checks passed. Editor768weighted selections,4mode swaps,2Classic guards and ApplyBank route passed. `Validation/GhoshSharpness/Prefab.cs` loads actual `NPC_Ghosh.prefab` in isolation: five checks confirm one enabled body renderer, old child disabled, repeat application and mode swaps safe. No duplicate renderer was reproduced; the confirmed defects were soft art and inconsistent pose registration. No runtime C# change was necessary.

Sixteen GPU views were inspected. Bounds differ from Classic by up to14px horizontally because the authored silhouette/hand poses differ; this is not the old v1<=2px bound guarantee. Height and floor framing remain comparable (vertical edges differ at most5px). Compile/current Console0errors0warnings. No gameplay or saves used; full city/restaurant visual review remains with the owner.

## Glacier HD — Redesigned

Species42 (0x2A). Original source `.tools/extracted_assets/rom_monster_sprites/42_Glacier.png/.json`, bank23926784; retail action definition `tools/build_retail_monster_actions.py` ActionSet Glacier0/5/15/20/35.75 imagegen body poses, five source directions plus three mirrors. Native walk/idle/sleep commands and weighted ticks retained. The source omits61shared parts; attack and casting command captures contain missing/partial bodies, so these HD full-body claw poses are authored reconstructions guided by the native idle silhouette. Hit recoil is authored; defeat combines recoil/lowered sleep while the actual presenter retains default16tickfade.

Atlas3840x3072,384cells,80rectangles (75poses+5unusedpadding),288PPU. Generation batches1/2 grouped directions into columns; packer explicitly transposes phases to map native sequence IDs. GIF, individual512PNGs, raw images, references, prompts, JSON and ZIP in this folder. Tools `prepare_glacier_hd.py`, `install_glacier_hd.py`, `check_glacier_hd.py` reproduce technical packing/checks.

Installed through species42 lookup in `MonsterTurnSpriteView.Reimagined.cs`, assets under `Resources/Reimagined/Monsters/HD/Glacier`. Body/ice mask follows native CLUT5..15, orange belly1..4, neutral highlights retained; four LUTs enemy/fire/water/wind. Classic atlas/prefab/collider/AI/ice-wall spawning preserved. Casting animates the monster; the spawned ice wall is a separate object and unchanged.

Validation: see `Validation/GlacierHD` runtime/GPU/fade results. Editor-only, no Play and no persistent AssetMode settings. Gameplay visual review remains with owner.

Validation completed:896weighted/56action-directions/8LateUpdate/4mode switches/4palettes/frog-species guards,16fade ticks and6GPU renders passed.75alpha/bounds,80rectangles,208sequence entries andZIPCRC passed. Classic/HD rendered bounds within1pixel after2.4%height/2.4%width/0.4nativepixel horizontal calibration; original files preserved. Compilation and current Console zero errors/warnings. Graphify updated29310nodes/86377edges; six existing JSON extraction failures retained. No Play test.

## Golem HD — Redesigned

Species44, source `.tools/extracted_assets/rom_monster_sprites/44_Golem.png/.json`, native bank0x16FC800,96px cells,origin33,68;229shared parts/callbacks omitted by extraction. `tools/build_retail_monster_actions.py` maps idle0,walk5,attack15,magic50/body30,sleep10. The original indexed `Monsters/RetailActions/monster_2c.png` and prefab are preserved.

75generated HD cels across five views plus three mirrors cover eight directions and seven states. Neutral scale/pivot is registered against Classic; head/shoulder width registers the remaining poses. Body construction, motion interpolation, complete magic/sleep/recoil poses are authored HD reconstructions rather than newly extracted original frames. The manifest retains native command weights for idle,walk,attack,magic,sleep. Gameplay owns movement,attack/cast durations and punch effects; none of those systems are replaced.

Atlas3840x3072,384px cells,75poses plus5padding rectangles,288PPU, installed only as `Resources/Reimagined/Monsters/HD/Golem.png/.json`. The generic AssetMode HD loader maps species44. Bronze uses the original CLUT1–6 plus12 as a combined value ramp; four native enemy/fire/water/wind LUTs recolor it. Mapping index12 into the shared bronze shading is an artistic approximation because the generated bronze cannot identify individual original texel indices. Neutral black joints/fists remain outside the recolor mask. Existing original16tickfade and gameplay/prefab/collider/Classic routes are unchanged.

Art, native reference, raw imagegen sheets,75individual PNGs,manifest,alignment,GIF,ZIP,prompts and validation are in `ArtExperiments/GolemHD/FullSheet-v1/`. Built-in imagegen creates the artwork; `tools/install_golem_hd.py` only slices/registers/scales/packs it and makes masks/LUTs. `tools/check_golem_hd.py` validates source integrity,bounds,weights and Editor evidence. Editor scripts: `Validation/GolemHD/Import.cs`, `Validate.cs`, `Render.cs`, `Defeat.cs`; run scene-object checks outside Play, with no PlayerPrefs persistence.


### Validation � 2026-11-29

Import3840x3072/12mips,896weighted frame samples,56action-direction selections,8LateUpdate facings,4mode transitions,4palettes,status/species/frog guards andnativeanchor passed outsidePlay. Six GPU renders passed;Classic-HD bounds differ by at most1px anddamageflash works. Original16tickfade retainsHD. Offline75alpha/bounds,80rectangles,400sequenceentries,nativeweights,sourceSHA256 andZIPCRC passed. Compilation andcurrentConsole0errors0warnings. LUT endpoints extend toblack/white outside the originalbrightnessrange,retainingHDshadow/highlightvolume whileinteriorknots use nativecolors.

The existing C# combat uses the generic attack/cast route for Golem. Its damage/MP/SFX/controller logic is unchanged; the separate extended punch selector seen in decomp is not newly implemented by this visual task. Owner visual review remains in the normal player session.

## Grandpa HD no Redesigned

Banco original `gigi`, TOWN.BIN inicializador `0x49740`, tabelas `0x800D5AC8/0x800D5AD0`. 21 IDs de quadro,12 clips/4direcoes com ticks nativos preservados. AtlasHD3456x1296/celulas432 com24px margem, escala6/160PPU. Recursos em `Resources/Reimagined/Town/Residents/Retail/gigi`; Classic preservado.

Arte imagegen guiada pela extracao nativa e estilo Patty/Guy, com recorte/limpeza alpha e ancoragem tecnica pelo banco original. Fontes, prompts,21PNGs,atlas,JSON,GIF,ZIP e validacao em `ArtExperiments/GrandpaHD/FullSheet-v1`. Grandpa corrigido apos usuario identificar oculos escuros indevidos; olhos visiveis na versao final.

Tres overlays adicionais `StreamingAssets/Media/Reimagined/Title/RainCast/GrandpaFront/Side/Back.png` cobrem prologo e fallback; canvas/limites do original ampliados6x, altura mundial mantida pelo loader existente. Manifesto atualizado. Roupa de piscina e retratos separados preservados. A cena de homecoming existente usa banco `silver` para o personagem com IDgrandpa; esse banco de outro morador nao foi alterado nesta tarefa.

Validacao sem Play/PlayerPrefs:384selecoes ponderadas/4trocas de estilo/2guardas de banco/ApplyBank real idempotente/8rendersGPU passaram por personagem (erro maximoGrandpa2px,Aunt0px);6stills/12selecoes de estilo passaram. Compilacao e Console atuais0erros0warnings. Nao foi conduzida uma partida ou cena completa.

### 2026-11-30 — Escala frontal do Grandpa e laterais da Aunt (Codex)

Corrigidos somente metadados HD: gigi.frames0..6 (frente) e obasan.frames7..13 (perfil usado em esquerda/direita). tools/calibrate_elders_hd.py mede alpha>=128 e usa média das poses neutras não afetadas: Grandpa211.5px equivalentes/160PPU=1.321875unidades; Aunt267px/160PPU=1.66875. frameScales uniformiza altura nos7frames de cada grupo; framePivots compensa escala mantendo exatamente o deslocamento original dos pés em cada pose. Não altera pixels/cores, largura relativa da anatomia,12clips/ticks ou os14quadros restantes de cada personagem. JSONs runtime Redesigned e FullSheet-v1 sincronizados; Classic, Silver azul, retratos e RainCast preservados.

Backup e relatórios em ArtExperiments/EldersHD/ScaleConsistency-v2. Instalador elders reaplica calibração quando houver manifesto v2. Validation/EldersScale/Validate.cs passou42sprites/14corrigidos/âncoras, ambos estilos no Editor foraPlay. Validate existentes:768weighted/8trocas/4guardas passaram; SpawnRoute2passaram;16GPU renders comerro máximo2px emrelação ao Classic. check_elders_hd.py:42poses/alpha/hash/clips/ZIP passaram. Índice399C#/248Python/239pastas atualizado; compilação/Console0erros0avisos. Não dirigiu partida/saves.

Na preparação, fixture nova assinou manualmente OnEnable duas vezes e deixou callback de objeto já destruído. Corrigido para assinatura única e removido somente esse callback morto via CleanupFixture.cs (1removido); rodadas finais passaram. As guardas legadas das fixtures antigas pressupunham que nikotiti/pool_niko não tinhamHD; agora selecionam Classic explicitamente para testar preservação da escala original. Nenhuma alteração em código runtime decorrente dessas falhas das fixtures.

## Griffon HD — Redesigned

Species8 now resolves through the existing HD lookup in `MonsterTurnSpriteView.Reimagined.cs`. Assets live exclusively in `Resources/Reimagined/Monsters/HD/Griffon*`. The existing spawn renderer, collider/prefab, Classic art and default16tick defeat fade are retained. No flight offset was added.

Imagegen art is an HD interpretation of `.tools/extracted_assets/rom_monster_sprites/08_Griffon.png/.json`.60poses in3840x2304 atlas,384px cells,288PPU,5native viewing angles+3mirrors. `ArtExperiments/GriffonHD/FullSheet-v1/` includes generated raw grids, cropped references, individual512px poses, PNG/JSON/GIF/ZIP and prompts. `source-map.json` records all weighted command frames/ticks.

States: idle0–4/walk5–9/attack20–24 follow native commands. Magic uses full-body guard15–19: original magic50–54 includes detached/shared effects and the current retail builder overlays idle body. Those effects are not presented as new HD anatomical frames. Sleep30–34 has no local body pixels; five generated crouches follow the existing retail builder's compressed-idle fallback, not a newly extracted native sleep. Hit60–64 uses135–144; defeated is available in the shared loader, while actual defeat uses the unchanged fade presenter.

Native CLUT regions: body1–6, red crest/wings10–14, muted legs7–9. One mask and four LUTs preserve separate color families. Broad automatic hue bands merged red/olive, so the installer uses explicit hue/saturation families; neutral ivory eyes/fangs/claws are left unmasked. Atlas/mask importRGBA32 max4096 with mips/Trilinear; mask linear, LUTs sRGB/no mips/Bilinear. Technical Python only crops/scales/packs generated art and derives masks; it does not paint anatomy.

Classic uses the actual retail128px cells/16px pivot/64PPU (the raw pose extraction uses96px). Registration follows each Classic view's opaque idle bounds. Editor checks in `Validation/GriffonHD/` cover weighted playback, eight directions, seven states, mode/palette changes, status/frog guards, GPU palette/flash renders and original fade. No Play mode or personal saves were touched; owner in-game visual review remains.

## Grineut HD — Redesigned

Species7 (0x07). Native reference `.tools/extracted_assets/rom_monster_sprites/07_Grineut.png/.json`,96pxsourcecells,bank20844544. Retail action definition `tools/build_retail_monster_actions.py`: Grineut0/5/(15)/50/30, magic_body0. The extracted bank omits511sharedparts. HD75complete poses follow25nativewalkposes and15attack/guardposes; firsttwo attack phases follow55/56 etc plus curated third57 etc. Idle/walk preserve native frames and ticks. Casting/sleep/recoil are authored complete-body poses guided by the original, not newly extracted frames. Attack uses a frontleg kick witharmscrossed. Five nativeviews plus3mirrors yield8directions. Batch1/2 explicitly transpose directioncolumns into poseIDs; no framefragment runtime.

Installed atlas3840x3072/384cells/288PPU,80rectangles (75poses+5unusedpadding) at `Resources/Reimagined/Monsters/HD/Grineut`, selected by species7lookup in `MonsterTurnSpriteView.Reimagined.cs`. Three native CLUTregions: tan torso17..22, burgundymane10..14, greenhindquarters23..25. Mask excludes low-saturationclaws and protects torso from overlapping red/greenhighlightclassification. Four LUTs enemy/fire/water/wind follow extracted palette data. Classic/prefab/collider/AI/movement/default16tickfade preserved.

Tools `prepare_grineut_hd.py`, `install_grineut_hd.py`, `check_grineut_hd.py`. Rawart/reference/prompts/75individualPNGs/GIF/atlasJSON/ZIP in `ArtExperiments/GrineutHD/FullSheet-v1`. Editor-only validation evidence in `Validation/GrineutHD`:896weighted/56action-directions/8LateUpdate/4mode switches/4palettes/frog-species guards,16fade ticks,6GPUrenders passed. Classic/HD bounds[103,55,154,181]/[104,56,153,180],within1pixel. Compilation zeroerrors/warnings. No Play or persistentsettings changed; owner visualreview in game remains.

## Guy Redesigned sprites

Authored imagegen HD field art based on original bank `gy` and Accepted portrait; original proportions, facings, costume and identity retained. Original source: `{'slot': 3, 'registration_call_file_offset': '0x49940', 'state_tables': ['0x800d5d18', '0x800d5d20']}`.

60frames /12nativeclips /8directions. Native frame IDs, weighted ticks and loops unchanged.432px padded cells,scale4x and transformed native pivot/ground anchor. AssetMode.Load selects HD only under Reimagined/Town/Residents/Retail. Classic files and portraits unchanged. This covers the retail field bank; separate pre-rendered prologue stills are outside this sheet.

Art/raw sources/individual frames/GIF/ZIP and alignment: ArtExperiments/GuyHD/FullSheet-v1. Reproduce tools/install_family_hd.py and check_family_hd.py. Isolated Editor scripts Validation/GuyHD (noPlay/PlayerPrefs).

### Validation2026-11-30

Import passed; 768weighted selections/4mode changes/2legacy guards/actualApplyBank andidempotence;16GPU renders,maxbounds error2px. Offlinealpha/atlas/hash/ZIPCRC passed. Compile/currentConsole0errors0warnings. NoPlay/PlayerPrefs.

## Hikewne HD — Redesigned

Species1, native bank0x1360000. Source `.tools/extracted_assets/rom_monster_sprites/01_Hikewne.png/.json`:240local poses,67animation records,96px cells,origin43,60,754shared parts/callbacks omitted. The source ActionSet uses idle0,walk5,attack15,magic40/body15,sleep10. Idle weights4/2/6/8 and walk2/4/6/8 are complete; attack and magic contain only one drawable2tick pose per direction. HD action continuity is therefore authored, not claimed as a new original extraction.

75generated cels cover seven states and eight directions (five views plus three mirrors). Narrow violet-blue head/long ears,bright green torso/arms,dark lower body,tail and small dark olive wings follow the native reference. Idle cycles low/mid/raised/return wing poses without changing head registration. Scale/opaque baseline is calibrated against the original128px retail atlas. The packed atlas is3840x3072,80rectangles including5padding,384px cells,288PPU.

`MonsterTurnSpriteView.Reimagined.cs` maps1 to `Hikewne` through the existing AssetMode loader. Original `Monsters/RetailActions/monster_01.png`,prefab,AI,combat/casting/MP/SFX,status,colliders and16tick defeat fade remain unchanged. All four64entry source palettes are identical,asserted by the installer. HD therefore preserves its approved RGB colors in every palette mode without invented recolor masks/LUTs; this is a source-backed exception to normal monster color variants.

Art/references/raws/frames/GIF/ZIP/prompts/JSON live in `ArtExperiments/HikewneHD/FullSheet-v1`. Built-in imagegen creates anatomy; Python only slices,registers,resizes and packs. Reproduce via `tools/install_hikewne_hd.py`, then `Validation/HikewneHD/Import.cs`, `Validate.cs`, `Render.cs`, `Defeat.cs` outsidePlay, and `tools/check_hikewne_hd.py`. No gameplay or persisted PlayerPrefs settings are driven by validation.


### Validation completed 2026-11-29

Import3840x3072/12mips/uncompressed/nonreadable passed. OutsidePlay896weighted samples,56action-direction selections,8LateUpdate facings,4mode transitions,4identical palette outputs,status/species/frog guards,native anchor,6GPUrenders andoriginal16tickfade passed. NeutralClassic-HD bounds differ by at most1px after2%widthcalibration. Offline75alpha/80rectangles/184sequenceentries/nativeidle-walk-sleepweights/sourceSHA/ZIPCRC passed. Compile/currentConsole0errors0warnings. Final normal-game visual review byowner remains.

## Ifrit HD � Redesigned

Species5,bank0x13b6000,source.tools/extracted_assets/rom_monster_sprites/05_Ifrit.png/.json,96pxcells/origin48,59. Nativebaker idle0/walk5/sleep10/attack15+20/magic45. HD75cels/7states8directions,3840x3072/80rects/288PPU. Nativeidle/walk/sleep/magicweights retained;partialattack/fullbodyreconstructionis authoredHD,notextractedoriginal. OriginalRetailActions/monster_05,Prefab/AI/combat/SFX/collider/16tickfade preserved. GenericHDlookup5onlyReimagined. RGBmask separatesredbody10..15andgold8,9,10,4 withfixedneutralarmor/cloth;overlapping10isartisticmaterialapproximation. LUTendpointsblack/whitepreservevolumeoutsideoriginalbrightnessrange. tools/install_ifrit_hd.py/check_ifrit_hd.py;ArtExperiments/IfritHD/FullSheet-v1;Validation/IfritHD.


Validation2026-11-29:import3840x3072/12mips;896weighted/56actions/8LateUpdate/4modes/4palettes/status-species-frog guards/nativeanchor/6GPU/16tickfade passed outsidePlay. Classic-HD bounds within1px. Offline75alpha/80rects/259entries/nativeweights/sourceSHA/ZIPCRC passed;compile/currentConsole0errors0warnings. Alpha0background confirmed by compositing; RGBoftransparentpixelsmaycontainbrownbutisnotrendered. Finalgamevisualreviewbyowner.

## Jorda HD no Redesigned

Banco original `yoda`, F_act_yoda, TOWN.BIN inicializador0x47EA8, tabelas0x800D53C4/53CC. 33quadros/12clips/4direcoes. Atlas3456x2160/celulas432/escala6/160PPU. Clips/ticks/grounding/fontes originais preservados. Overlay em Resources/Reimagined/Town/Residents/Retail/yoda; selecao/troca de estilo pelo RetailTownResidentSpriteView.

Arte imagegen guiada pelo banco extraido, retrato aprovado e estilo Patty/Guy. Fontes/prompts/atlas/PNGs/GIF/ZIP/validacao em ArtExperiments/JordaHD/FullSheet-v1. Ferramentas tools/install_jorda_fon_hd.py e check_jorda_fon_hd.py. Jorda usa escala por vista sem normalizador de cabeca porque o topo da silhueta e o cajado, calibracao de altura1.015/ancora+2px. Fon conserva variantes de acao semoculos nosquadros21-30.

PlacePrologueActor aplica o banco yoda somente quando Jorda e criado no Redesigned; testeisolado da rota real confirmou bancoHD, ocultacao de primitivas, colliders desligados e prefabClassic preservado. A troca paraClassic numJorda iniciadoemHD restaura banco nativo. Rotas normais de cidade/construcao/homecoming ja usam Apply/ApplyBank. Fon aceita IDsfon ou terminados_em_fon viaBankFor. SemnovosRainCaststills, retratos/dialogos/questsinalterados.

Editor semPlay:384selecoes ponderadas/4trocas/2guardas/ApplyBankidempotente/8GPU porpersonagem passaram,erro limitesJorda1px/Fon2px. PrologueRouteJorda passou; regressaoPatty384passed.69quadrosalpha/atlas/hash/fontes/clips/ZIPCRC passaram. Compilacao eConsole atuais semerros. TesteinicialCLI excedeutimeout masresultado foi gravado; aposEditor estabilizar teste foi repetido comsucesso. Nao dirigimos partida/cena completa nemPlayerPrefs.


### Idle somente sobrancelhas — 2026-11-30
RevisaoHD BrowIdle-v2: corpo/pes/cajado sao a mesma pose2frente/7perfil; apenas regiao superior das sobrancelhas usa4variantesimagegen em novosframes33..36. Costas usam12fixo. Atlasdimensoes/pivo/PPU mantidos;33quadrosHDanteriores eClassic byteidenticos. Idle tem repouso2s e arco/retorno breves, demais11clips inalterados. tools/install_jorda_brow_idle.py e --check reproduzem/verificam; wrapperinstall_jorda_fon_hd preserva ajuste. Offlinezeroalteracoesforaregiao/33originais/hashClassic;Editor37frames/384weighted/4modos/2guards/ApplyBankidempotente passaram. Compile0erros;Console0erros/1warningpreexistente. SemPlay/saves. Fontes/backups/GIF emArtExperiments/JordaHD/BrowIdle-v2.

## Kewne HD gameplay sprites

The approved `ArtExperiments/KewneSpriteHD/FullSheet-v1/` art is installed only in
`Resources/Reimagined/Monsters/HD/Kewne.png` and `Kewne.json`. Classic atlases,
the prefab and dialogue portraits are unchanged.

`tools/install_kewne_hd.py` stores the 100 distinct poses once in a 3840×3840 atlas
(384px cells), with seven action sequences in eight directions. Source pose IDs
are sparse, so the JSON maps them to compact atlas indices. Sprite rectangles
retain the body/floor anchor while trimming empty padding. Runtime scale is
243PPU: existing Kewne54PPU × source enlargement6 × packing reduction0.75.
Direction anchors match the original locomotion atlas's body center and feet.

`KewneSpriteView.Reimagined.cs` extends Kewne's dedicated renderer. It selects
flight/walk, attack, cast, sleep and hit sequences with their source tick weights.
Town flight, carried pose, landing, hit offsets, height lunge and status tints
continue through the existing view. Stationary HD flight cycles the wings at
8cels/s; moving flight retains the existing distance/town cadence. Height attacks
reuse the approved standard attack art while retaining the old vertical lunge.
This is a presentation fallback, not newly extracted height-attack art.

The seventh sheet sequence (defeated) is retained in the layout but has no new
callback: Kewne's existing controller owns disappearance. Sleep/cast poses whose
native bank had detached parts are the approved full-body reconstructions; they
are generated art, not extracted original sprites.

`AssetMode.Changed` reloads/restores HD or Classic without prefab changes.
Species other than2 keep the existing presentation. Frog form's existing hiding
of the renderer is respected (this view never reenables it). Runtime camera and
locomotion references are cached at Start; frame selection allocates nothing.

### Color variants

Exception to mask/LUT installation: the source catalog
`Resources/Town/Retail/monster_palettes.json`, species2, contains four **identical
64-entry palettes**. The installer asserts equality for enemy/fire/water/wind.
Consequently the approved HD colors are unchanged for all four; generating a
LUT would unnecessarily recolor the artwork. Other HD species still follow
`MonsterHDColorVariants.md`.

### Validation (2026-11-26)

- Unity6000.6.7f1: compile succeeded, zero errors/warnings on final compile.
- Editor-only validation, no Play/PlayerPrefs writes: 100 decoded sprites,
  896 weighted-frame samples, 48 action/direction selections, eight actual
  LateUpdate facings, four mode switches, four palettes, three height attacks,
  carried/status/town-flight/hidden-renderer guards and non-Kewne species guard.
- Atlas imported RGBA32, 4096 limit, mipmaps/Trilinear/Clamp, non-readable;
  WebGL and Standalone overrides preserve all3840px.
- `Validation/KewneHD/Import.cs`, `Validate.cs`, `runtime-result.json` reproduce
  checks without driving the owner's game. Visual in-game review remains with
  the owner. Existing unrelated RoostBlume coroutine exception appeared in
  Console before these checks; Console ground-truth at completion has0errors.

### Atualização2026-11-30

Pendência concluída: importação, testes isolados de runtime/modos/quadros e verificações offline passaram. Kewne agora usa FullSheet-v2-aligned normalizado;896weighted e48GPU passaram. Compilação eConsoleatual0erros0warnings. Esta atualização substitui as notas antigas de validação/integração pendente.

### Gentle flight correction (2026-11-30)
GentleFlight-v3 replaces40locomotion slots with20new imagegen cels (five views, four small wing phases repeated twice). Profile no longer switches into horizontal poses; head center and helmet width registered per view, display weights evenly6ticks. World pivots/PPU unchanged; all60other action cels and Classic preserved. Offline head registration/size checks passed; Editor100sprites/896weighted/48presentations/8LateUpdates/4mode swaps passed. Preview and backups in ArtExperiments/KewneSpriteHD/GentleFlight-v3. Use tools/install_kewne_gentle_flight.py for this correction after older installer; old install_kewne_hd.py alone restores v2. No Play/saves.

## Kid HD — Redesigned

Species4 (0x04), source `.tools/extracted_assets/rom_monster_sprites/04_Kid.png/.json`,96px cells, origin28/43, bank20580352,129 omitted shared parts. Original retail atlas `Monsters/RetailActions/monster_04.png` preserved. Native action definition: idle0,walk5,attack50,sleep10; no native casting action.

75 complete imagegen poses:25idle/walk,15attack,10authoredcasting,15sleep,10authoredrecoil. Five source directions plus3 mirrors give8 facings and7 actions. Native idle/walk and attack/sleep ticks preserved; directional neutral walk poses4/10/16/22 alias the first idle pose, matching silhouette. Attack145..159 uses native2/4/6 timing. Sleep source28..51 is partial: complete crouched bodies are artistic reconstructions, not new complete ROM extractions. Cast and recoil are authored. Rear views curated through direction references. A compact darkpurple baby dragon, orange belly, ivory horns/claws and black winglets retained.

Atlas3840x3072,384px cells,288PPU;80 rectangles including5 unused padding. Source-map records all native aliases. Skin1..6 and belly7..11 native CLUT ramps are separate masks; neutral horns/claws/wings are kept. Four native variant LUTs from one enemy sheet. Only `Resources/Reimagined/Monsters/HD/Kid` and species4 lookup use this art via AssetMode. No original prefab/collider/AI/gameplay changes.

Native Hop defeat remains:14tick parabola and facing drift, HD four-stage clip.5s, then5 fade ticks with Kid-specific sinking. Total20ticks with HD clip; Classic uses its existing animation duration. No presenter changes. Validation in `Validation/KidHD/` checks hop offsets, timing, fade and sprite continuity. No gameplay Play mode or persisted settings. Actual in-game visual review remains with the owner.

Tools `prepare_kid_hd.py`, `install_kid_hd.py`, `check_kid_hd.py`. Raw outputs/reference/prompts/75individualPNGs/GIF/atlasJSON/ZIP in `ArtExperiments/KidHD/FullSheet-v1/`. Built-in imagegen created anatomy; Python only slices/resizes/aligns/packs and creates masks/LUTs.

### Atualização2026-11-30

Pendência concluída: importação, testes isolados de runtime/modos/quadros e verificações offline passaram. Ver evidências finais em Validation/KidHD; testes semPlay/PlayerPrefs. Compilação eConsoleatual0erros0warnings. Esta atualização substitui as notas antigas de validação/integração pendente.

## Killer HD — Redesigned

Species40 (0x28). Native `.tools/extracted_assets/rom_monster_sprites/40_Killer.png/.json`:96px cells,origin47/74,bank23750656,339 omitted shared parts. Classic atlas `Monsters/RetailActions/monster_28.png` preserved. Retail definition idle0/walk5/attack15/magic40(body45)/sleep10.

75 complete HD poses:25idle/walk,15attack,10casting,15sleep,10recoil. Five source views plus3 mirrors give8directions and7actions. Idle1/30 etc alias directionneutral0/2/4/6/8 while preserving native weighted ticks; four native walkphases retained. Attacks31/32 etc retain2/8ticks and authored2tick recovery. Native profileextra2tick duplicate retained as an extra recovery entry. Casting two authored11tick stages, sleep14tick breathing and recoil4tick stages reconstruct complete bodies from partially extracted shared commands. These are artistic reconstructions, not new ROM extractions. Original silhouette: green broadcarapace/helmet,2thin green armsending silvercrescentblades,bluevioletpleatedskirt,brownwaistband/orangegoldbuckle,greenjointedlegs.

One enemy sheet with three nativeCLUT maskregions:green2..6,skirt7..10,buckle18..22;neutral silverblades kept. Four native LUTs. Atlas3840x3072/80rectangles(75poses+5unusedpadding),384pxcells/288PPU. Nativeboundingboxes/retailpivots control registration. Assets only under `Resources/Reimagined/Monsters/HD/Killer`; lookup40 in `MonsterTurnSpriteView.Reimagined.cs` enables through AssetMode. Classic/prefab/collider/AI/status/default16tickfade retained.

Tools `prepare_killer_hd.py`, `install_killer_hd.py`, `check_killer_hd.py`; originalreferences/raws/exactprompts/75individualPNGs/GIF/atlasJSON/ZIP in `ArtExperiments/KillerHD/FullSheet-v1/`. Built-in imagegen created anatomy; Python only slices/aligns/resizes/packs and makes masks/LUTs. Editor evidence `Validation/KillerHD/`. No gameplay Play mode or persisted settings. Owner visual review in game remains.


### Validation completed 2026-11-29

Import3840x3072/12mips/uncompressed/nonreadable passed. OutsidePlay896weighted/56action-directions/8LateUpdate/4mode transitions/4palettes/species-frog guards/grounded passed. Six GPU renders passed,Classic-HD bounds differ by at most1px; original16tickfade retainsHD. Offline75poses/80rectangles/194sequence entries/ZIPCRC passed; compile/currentConsole0errors0warnings. Prior Play-blocked import and validation are resolved.

## KimBig HD

21 native poses,12 clips and4directions from `kimani`. Original provenance: {"slot": 41, "act_symbol": "F_act_kimani", "initializer_file_offset": "0x49db4", "tables": ["0x800d5ef4", "0x800d5efc"], "clut_offset": 0, "packages": [6, 1]}.

Generated with built-in imagegen using original pose sheet and Master/Coppe HD style reference. Native identity, costume colors and views retained; painted interpretation of details is authored. Original resources are preserved.

Runtime overlay: `Assets/AzureDreams/Resources/Reimagined/Town/Residents/Retail/kimani.png/.json`,3456x1296,432px cells,6x original PPU (160). Native clips/weights/grounding preserved. `RetailTownResidentSpriteView.Reimagined.cs` resolves art on style changes.

Art, individual poses, GIF, prompt specification, original source hashes and validation: `ArtExperiments/KimBigHD/FullSheet-v1`. Installation: `tools/install_barry_kim_hd.py`; checks: `tools/check_barry_kim_hd.py`; Editor evidence: `Validation/KimBigHD`.

Gym Kims use distinct `Town/Residents/KimBig` and `KimLittle` aliases. Their Classic PNG/JSON are byte-identical copies of the existing `Kim` minigame resource; HD overlays reuse the corresponding painted21poses with the native gym's3clips, original scale and foot anchor. `ApplyNativeMinigameResident` chooses the alias by NPC ID. No original Kim asset is changed. Barry's gym spawn already passes through RetailResidentBanks; the existing bench/height arrangement remains.

Pool costumes, portraits and dialogue are separate resources, outside this normal-costume sprite replacement. Validation uses inactive isolated objects and GPU previews, never Play or saved gameplay. Whole-scene visual review remains with owner.

Classic alias import must copy native Kim TextureImporter settings and keep NPOT scale None (1024x384), via `Validation/BarryHD/ImportGymClassic.cs`. All21 Kim cels match retail pixels exactly with offset(32,58); this proves the HD pivot conversion.

Validation passed:384 weighted selections/4mode changes/2legacy guards and8GPU previews per normal bank, <=2px Classic/HD bounds, actual Apply routes, original hashes/alpha/ZIPCRC. Additional Kim gym96weighted/4modes/8GPU each,4actual helper routes across Classic/HD, byte-identical Classic aliases. Compile/currentConsole0errors/0warnings; Patty regression384weighted passed. No Play.

## KimLittle HD

21 native poses,12 clips and4directions from `kimotouto`. Original provenance: {"slot": 42, "act_symbol": "F_act_kimotouto", "initializer_file_offset": "0x49dfc", "tables": ["0x800d5ef4", "0x800d5efc"], "clut_offset": 0, "packages": [6, 1]}.

Generated with built-in imagegen using original pose sheet and Master/Coppe HD style reference. Native identity, costume colors and views retained; painted interpretation of details is authored. Original resources are preserved.

Runtime overlay: `Assets/AzureDreams/Resources/Reimagined/Town/Residents/Retail/kimotouto.png/.json`,3456x1296,432px cells,6x original PPU (160). Native clips/weights/grounding preserved. `RetailTownResidentSpriteView.Reimagined.cs` resolves art on style changes.

Art, individual poses, GIF, prompt specification, original source hashes and validation: `ArtExperiments/KimLittleHD/FullSheet-v1`. Installation: `tools/install_barry_kim_hd.py`; checks: `tools/check_barry_kim_hd.py`; Editor evidence: `Validation/KimLittleHD`.

Gym Kims use distinct `Town/Residents/KimBig` and `KimLittle` aliases. Their Classic PNG/JSON are byte-identical copies of the existing `Kim` minigame resource; HD overlays reuse the corresponding painted21poses with the native gym's3clips, original scale and foot anchor. `ApplyNativeMinigameResident` chooses the alias by NPC ID. No original Kim asset is changed. Barry's gym spawn already passes through RetailResidentBanks; the existing bench/height arrangement remains.

Pool costumes, portraits and dialogue are separate resources, outside this normal-costume sprite replacement. Validation uses inactive isolated objects and GPU previews, never Play or saved gameplay. Whole-scene visual review remains with owner.

Classic alias import must copy native Kim TextureImporter settings and keep NPOT scale None (1024x384), via `Validation/BarryHD/ImportGymClassic.cs`. All21 Kim cels match retail pixels exactly with offset(32,58); this proves the HD pivot conversion.

Validation passed:384 weighted selections/4mode changes/2legacy guards and8GPU previews per normal bank, <=2px Classic/HD bounds, actual Apply routes, original hashes/alpha/ZIPCRC. Additional Kim gym96weighted/4modes/8GPU each,4actual helper routes across Classic/HD, byte-identical Classic aliases. Compile/currentConsole0errors/0warnings; Patty regression384weighted passed. No Play.

## Kraken HD � Redesigned

Species33, native bank0x1610000. Source: extracted_assets/rom_monster_sprites/33_Kraken.png/json; native96px cells and origin30,54. HD generated with imagegen using those five views.

Assets: Resources/Reimagined/Monsters/HD/Kraken.png/json, RGB mask and four native genus LUTs. Runtime lookup MonsterTurnSpriteView.Reimagined.cs maps33 to Kraken only through existing Reimagined selection. Classic atlas and gameplay unchanged.75poses/80rectangles/7states/8directions.

Sources, registration report, GIF and source hashes: ArtExperiments/KrakenHD/FullSheet-v1. Packer tools/install_kraken_hd.py; checks tools/check_kraken_hd.py. Palette approximation and authored special poses are described in its README. Defeat uses existing Kraken Hop route, never the generic fade route.

Editor checks: Validation/KrakenHD/{Import,Validate,Render,Defeat}.cs. Results are written next to scripts.

Completed2026-11-30: import3840x3072/12mips;896weighted frame checks,56action-directions,8actual LateUpdate facings,4mode cycles,4palette checks,6GPU renders and20native Hop ticks passed outside Play. Classic/HD opaque bounds differ at most1px after2% horizontal calibration.75alpha crops/80rectangles/224sequence entries/native timing totals/original SHA256/ZIPCRC passed. Recompile and current Console:0errors,0warnings. In-game visual review remains for the owner.

## Mandara HD — Redesigned

Requested as Madara; original species39 (0x27) is Mandara. Source `.tools/extracted_assets/rom_monster_sprites/39_Mandara.png/.json`,96pxsourcecells,bank23662592; retail definition `tools/build_retail_monster_actions.py` Mandara0/5/(15)/35/25,magic_body30. Sourcecapture omits468sharedparts.75complete HDbodyposes:25idle/walk,15attack/guard,10cast,15sleep,10recoil. Nativewalk timingretained; nativeidle1/2aliascompleteidle0, neutralwalk15/20/25/30/35aliasdirectionidle. Attackaddsinitialguard pose40/43/etc before native41/42. Cast/sleep/recoil are fullbody artisticreconstructions guided byoriginal,not newnativeextractions.

5nativeviews+3mirrors,8directions,7states. Batch0directionrows; otherbatches transposecolumns. Rearcast/rest generation swapped equipmenthands: packer reuses correctlyoriented approvedrearbody cels instead, restscaledlower. Sphericalred/goldbody,hookstaff/right,blue/goldshield/left preserved. Runtimeatlas3840x3072/384cells/288PPU,80rectangles(75poses+5unusedpadding),installedonlyunder `Resources/Reimagined/Monsters/HD/Mandara`. Species39lookup `MonsterTurnSpriteView.Reimagined.cs`,AssetMode. Maskregions nativeCLUTred10..14,gold2..8,blue18..24. Shieldcenter sharesgoldramp asHDcolorfamily approximation; nativealternative tan26..30 not separatelymasked. Four nativevariantLUTs fromoneenemyart.

Classic/prefab/collider/AI/confusionspin unchanged. Native `MonsterDefeatPresenter` FlashFade6flash+8fade ticks retained; noBeginDefeat during nativeFlashFade, so authoreddefeatedsequence is available butnotplayedbythatpresenter. Validationassertsexactbrightness for14ticks and correctspecies39. Tools `prepare_mandara_hd.py`, `install_mandara_hd.py`, `check_mandara_hd.py`; raw/reference/prompts/individuals/GIF/atlasJSON/ZIPin `ArtExperiments/MandaraHD/FullSheet-v1`; Editorevidencein `Validation/MandaraHD`. NoPlay/persistedsettings; ownervisualreviewingame remains.

Validationpassed:75alpha/bounds,80rectangles,896weighted/56action-directions/8LateUpdate/4modes/4palettes/frog-speciesguards,14FlashFadeticks(6flash+8fade),6GPUrenders. Classic/HD bounds[76,58,184,194]/[76,58,184,193],within1pixel. Compile0errors/warnings; currentConsolecheckedseparately. NoPlay. Codeindex/Graphifyupdated; sixexistingJSONASTfailuresretained.

## Manoeva HD — complete art and Reimagined integration

`ArtExperiments/ManoevaHD/FullSheet-v1/` holds85base poses: nine approved idle
cels reused and76additional generated cels. Five painted views plus three mirrors
cover eight facings. The expanded art sheet has208cells; the runtime sheet stores
85poses plus five padding duplicates in3840×3456RGBA,90cells of384px,288PPU.
`tools/install_manoeva_hd.py` installs only
`Resources/Reimagined/Monsters/HD/Manoeva` (PNG/JSON/mask/fourLUTs).
`MonsterTurnSpriteView.Reimagined.cs` now includes species30. Classic uses the
unchanged original atlas/prefab.

### Pose provenance

Native reference: `.tools/extracted_assets/rom_monster_sprites/30_Manoeva.png/.json`.
Idle groups0–4, walk5–9, sleep/puddle25–29 retain their source tick sequences.
Attack combines the native body component groups10–24 (four unique poses per
view), reproducing the elongated/compressed body and offsets. Magic uses those
body groups as an explicit presentation fallback, without shared VRAM effects.
Native hit groups44–48 contain sparse detached pieces; HD supplies reconstructed
full-body reactions instead. The optional HD defeat sequence is authored hit →
emerging-head puddle → half-head → flat puddle. None of this generated artwork is
claimed as original extraction. `source-map.json` records the selected commands.

Actual Manoeva gameplay defeat still uses the existing default fade and alternate
retail SFX cue, species30. Its existing disguise/copy state is unchanged: current
code stores state/messages but has no visual target replacement. HD integration
does not add or change that separate mechanic. Frog/status hiding continues on
the existing renderer; there is no added actor hierarchy.

### Registration and palette

Art is positioned at6×native scale with a common512px anchor(256,440), then
packed to384px. The installer derives per-view pivot corrections from the current
Classic128px atlas's opaque bounds and16px pivot. This matters for Manoeva:
opaque feet sit7–10native pixels above that pivot. Native attack vertical offsets
and puddle flattening remain intentional; normal idle matches Classic placement.

Native CLUT species30 has three anatomical regions: gold body indices1–8,
eye structures9–13, tongue/pupils14–15. A customRGB mask selects three LUT rows.
The shared HD shader and preview recolor helper now accept maskB as a third ramp;
existing masks have B=0. Neutral/background pixels remain outside all regions.
See `Validation/ManoevaHD/variants-preview.png`.

### Validation — 2026-11-27

-Unity6000.6.7f1 compilation:0errors/0warnings when compiled.
-Editor without Play or PlayerPrefs writes:90sprites,896weighted samples,
  56action/facing presentations,eightLateUpdate facings,fourmode switches,
  fourpalettes,status/defeat and frog/species guards passed.
-Six GPU renders: Classic,HD enemy/fire/water/wind,damageflash. Final normal
  Classic/HD opaque bounds are both[92,98,167,199] in the controlled256px render.
-24Troll GPU regression renders: pixel difference0 versus pre-change reference.
-85individual alpha bounds,288runtime sequence entries,source SHA256 and ZIP CRC
  passed. Runtime atlas/mask imports retain full4096limit,RGBA32,non-readable,
  mipmaps/Trilinear/Clamp; LUTs use sRGB,no mipmaps,Bilinear/Clamp.

Reproduce with `Validation/ManoevaHD/Import.cs`, `Validate.cs`, `Render.cs`.
Evidence is saved beside them. No gameplay was driven; the owner's visual review
in a normal game remains outstanding.

## Master HD no Redesigned

Banco original `mamonoya`, F_act_mamonoya, TOWN.BIN inicializador0x4D6E0, tabelas0x800D6824/682C.21quadros/12clips/4direcoes. Atlas3456x1296/celulas432/escala6/160PPU,24px margem. Frames/tempos/grounding/fontes originais preservados. Arte imagegen baseada no banco extraido e estilo aprovado Guy/Patty; recorte, limpeza alpha, alinhamento e normalizacao tecnica. Fontes/prompts/PNG/JSON/21quadros/GIF/ZIP/validacao em ArtExperiments/MasterHD/FullSheet-v1.

Overlay em Resources/Reimagined/Town/Residents/Retail/mamonoya; allowlist RetailTownResidentSpriteView.Reimagined reconhece banco e recarrega preservando estado/renderer. BankFor("master") usa banco correto; teste Apply comID real passou removendo apresentacao antiga, chamada repetida nao duplica renderer. Loja de monstros/restaurante usam a rota normal; nenhuma rota especial adicional encontrada. Classic/retratos/dialogos/quests preservados.

Editor semPlay:384selecoes ponderadas/4trocas estilo/2guardas bancos/Applyreal idempotente/8rendersGPU passaram porpersonagem, limitesHD ate2px doClassic. Offline42quadrosalpha/atlas/clips/nativehash/ZIPCRC passaram; regressaoPatty384passed. Compilacao/Consoleatuais0erros0warnings. Nao testado em partida/cena completa, nao usadoPlayerPrefs. tools/install_master_coppe_hd.py e check_master_coppe_hd.py.

## Maximum HD — Redesigned

Species45, native bank0x1712000, extracted_assets/rom_monster_sprites/45_Maximum.png/json,112px cells/origin45,81. Imagegen HD reconstruction preserving original crimson spiked shell, blue limbs/tail and pale belly.

Only Resources/Reimagined/Monsters/HD/Maximum.png/json, anatomical RGB mask and four genus LUTs. Existing MonsterTurnSpriteView.Reimagined lookup45 selects it through AssetMode.75poses/80rectangles/7states/8directions. Classic/gameplay untouched.

Art and source hashes: ArtExperiments/MaximumHD/FullSheet-v1. Tool: tools/install_maximum_hd.py; checks: tools/check_maximum_hd.py; Editor scripts Validation/MaximumHD/{Import,Validate,Render,Defeat}.cs. See art README for authored special poses and palette approximation.

Completed2026-11-30: Import3840x3072/12mips,896weighted frame checks/56action-directions/8LateUpdate facings/4mode cycles/4palettes/6GPU renders/16native fade ticks passed in Editor outside Play. Opaque Classic/HD bounds differ at most1px; pivot matches native. Offline75alpha/80rectangles/256sequence entries/native command weights/SHA256/ZIPCRC passed. Recompile/current Console0errors0warnings. Owner visual review in game remains.

## Metal HD — Redesigned

Species19 (0x13). Original reference `.tools/extracted_assets/rom_monster_sprites/19_Metal.png/.json`,112pxsourcecells,bank21901312; retail action definition `tools/build_retail_monster_actions.py` Metal0/5/(15)/40/10. Sourcecapture omits386sharedparts.75complete HDbodyposes use25idle/walkposes,15nativeattackposes plus10casting/15sleep/10recoil reconstructions. Native walk/attack weightedticks retained. Native idle frames1/2 (and equivalentotherdirections) alias the fullidlepose0 while preserving native timing. Casting/sleep/recoil are artistic complete-body reconstructions guided by original silhouette, not newROMextractions.

Five originalviews plus3mirrors give8directions,7states. Batch0followssource directionrows; batches1/2 are explicitlytransposed fromdirectioncolumns. Atlas3840x3072/384cells/288PPU with80rectangles(75poses+5unusedpadding). Heightcalibrated+1.2% to match opaqueClassicrender; defaultbottompivot registration retained. Paddingusespose0.

Installed only under `Resources/Reimagined/Monsters/HD/Metal`, species19lookup `MonsterTurnSpriteView.Reimagined.cs`, AssetMode loader. Native bodyCLUT2..12 pluscyanface15, neutralhighlight1; oneenemy sheet,mask,fourCLUTLUTs. Classic/prefab/collider/AI/metaliteminteractions/default16tickfade preserved. Unsupported-species diagnostic now uses18 because19is supported.

Tools `prepare_metal_hd.py`, `install_metal_hd.py`, `check_metal_hd.py`. Rawart/references/prompts/75individualPNGs/GIF/atlasJSON/ZIP in `ArtExperiments/MetalHD/FullSheet-v1`; Editor evidence `Validation/MetalHD`.896weighted/56action-directions/8LateUpdate/4modes/4palettes/frog-speciesguards,16fade ticks,6GPUrenderspassed. Classic/HD bounds[88,60,169,201]/[89,61,168,200],within1pixel. Compilation0errors/warnings. NoPlay orpersistedsettings; owner visualreviewin game remains.

## Mia Redesigned sprites

HD field art uses `mia` through AssetMode.Load and the existing retail resident player, only in Reimagined. Classic PNG/JSON are unchanged.

Source: `{'slot': 10, 'act_symbol': 'F_act_mia', 'initializer_file_offset': '0x4ac64', 'tables': ['0x800d62d8', '0x800d62e0'], 'clut_offset': 0, 'packages': [6, 1]}`. 36 authored poses, 12 native clips, 4 directions. Native frame IDs/ticks/loops preserved. 432px padded cells, 6x pixels-per-unit and transformed pivot maintain the original foot anchor.

Art, raw sources, individual frames, alignment, hashes and previews: `ArtExperiments/MiaHD/FullSheet-v1`. Isolated Editor checks: `Validation/MiaHD`. No gameplay/PlayerPrefs used. Final validation results are recorded there. Swimming costumes and portraits use their existing separate resources.

### Validation — 2026-11-30

Import passed; 384 weighted selections,4 mode switches,2 legacy guards, actual ApplyBank/idempotence, 8 GPU renders (max bounds error 1px), alpha/atlas/source hashes/ZIP passed. Nico/Selfi/Patty regression passed. Compile and current Console:0errors/0warnings. No Play Mode or saved game validation.

### 2026-11-30 — Mia HD refeita com escala e movimento estáveis (Codex)

Nova arte imagegen de36poses em ArtExperiments/MiaHD/StableAnimation-v2, baseada no HD aprovado e na ordem da folha original. Fonte gerada preservada; atlas técnico substituiu apenas Resources/Reimagined/Town/Residents/Retail/mia.png e mia.json, mantendo metas. FullSheet-v1 permanece arquivado. O empacotamento antigo normalizava a largura da cabeça por pose/direção e reaplicava as posições dos pés nativos, permitindo variação vertical/tamanho percebido. Agora as poses têm altura equivalente264px/160PPU=1.65, centro e pés calibrados por frameScales/framePivots já suportados pelo renderer; nenhuma mudança C# runtime.

Idle HD anterior alternava braço abaixado/mão nos óculos a cada8ticks (0.133s). Novo idle só usa neutro/piscada [80,80,8,80]ticks; movimentos de braços ficam nas ações explícitas. Os outros11clips, IDs/direções e tempos de caminhada são iguais aos nativos; a arte nova usa passos menores e tronco estável. Classic e retratos/piscina preservados. Esta animação idle HD é autoria solicitada, não extração da cadência original.

tools/install_mia_stable_hd.py reproduz empacotamento e metadados; instalador antigo de moradores respeita v2. tools/check_mia_stable_hd.py confere36células, atlas/JSON publicados idênticos aos artefatos, hashes Classic,11ações, idle e tamanho/âncoras: dispersão de altura e desvio dos pés/centro zero (tolerância numérica1e-6). Variação bruta de3px da imagem é compensada por metadados; não confundir tamanho em pixels com tamanho em unidades do jogo. Checker batch agora exige evidência da nova versão e não reutiliza os resultados antigos. Índice399C#/247Python/239pastas atualizado.

Editor: importação3456x2160 RGBA32/mip12 passou; compilação e Console0erros0avisos. Validation/MiaHD/StableAnimation/Validate.cs e Validate.cs existente atualizado compilaram dry-run. Objetos isolados/36Spritebounds/GPU/ApplyBank NÃO executados, Editor ainda Play. Próximo: sair Play, executar StableAnimation/Validate.cs, Validate.cs, Spawn.cs e Render.cs, revisar GIFs/partida; não usar resultados antigos de MiaHD como evidência do novo atlas. Backups de PNG/JSON/ferramentas/fixture em StableAnimation-v2/backup; prompts/instaladores/GIFs arquivados. Sem controlar partida ou saves.

## Mushroom (Mushrom) HD and bowling pins

Source: extracted TOWN.BIN bowling chains (idle0x800F29B4,settle0x800F2A34/2A5C,hit0x800F2AC4,reactions0x800F2B04/2B2C), captured alley VRAM; original manifest retained. Built-in imagegen generated29poses from original-reference.png; transparent artifacts prompted second background cleanup. Technical alpha threshold and connected-component crop,8xoriginal bounds/anchors. Atlas4096x2048/512cells/192PPU and six native clips installed at Resources/Reimagined/Town/Minigames/BowlingPins.

TowerGameController.Bowling replaces primitive pin models with ArcadeOriginalSpriteView for16pins/2lanes at0.55scale; Classic extracted atlas and RedesignedHD chosen byAssetMode.Load. Idle reset on rack and hit on knock; scoring, collision trajectories and patterns retained. Native non-loop clip behavior is retained. Original sprite/JSON hashes unchanged. No tower-monster catalog entry was added: this is the bowling creature.

Validation/MushroomHD/Validate.cs passed46weighted selections/6clips/29frames/4style switches,RGBA32+mips import andactualSetupBowling16sprites/noPrimitiveParts. Offline29alpha/bounds/nativeclips/hash passed. Initial validation generated EditMode Destroy errors from generic CreatePrimitive; corrected helper toDestroyImmediate onlyoutsidePlay and rerun had0newConsoleerrors,compile0errors0warnings. NoPlay/saves; user leftPlaybeforetests. ArtExperiments/MushroomHD contains raw,prepared,atlas,individuals,GIFs,prompts,validation.

## Naplass HD — Redesigned

Species37 bank0x1666000; extracted_assets/rom_monster_sprites/37_Naplass.png/json,112px cells/origin45,76. Imagegen reconstruction of original design.75poses/80rectangles/7states/8directions, three anatomical masks and four native palettes.

Resources/Reimagined/Monsters/HD/Naplass.png/json, VariantMask and LUTs. Existing AssetMode HD lookup37 selects it only in redesigned. Classic assets, narcolepsy logic, statuses, gameplay and original16tick fade untouched.

Art/source hashes/GIF/ZIP: ArtExperiments/NaplassHD/FullSheet-v1; packing tools/install_naplass_hd.py; checks tools/check_naplass_hd.py. Reconstruction and palette approximations described in art README. Validation/NaplassHD/{Import,Validate,Render,Defeat}.cs exercise Editor outside Play.

Completed2026-11-30: Import3840x3072/12mips,896weighted frame checks/56action-directions/8LateUpdate facings/4mode cycles/4palettes/6GPU renders/16native fade ticks passed outside Play after user exited. Classic/HD bounds within1px following1.5% vertical calibration; native opaque anchor retained. Offline75alpha/80rects/200entries/nativeweights/SHA256/ZIPCRC passed. Recompile0errors0warnings; currentConsole0errors with3existing warnings. No gameplay or saves driven; owner visual review in game remains.

## Nico HD no Redesigned
Nico da cidade usaRetailResidentBanks/niko, não oNicoSpriteView modular antigo. Fonte:TOWN.BIN F_act_niko slot11,initializer0x4c07c,tabelas0x800d6568/6570,packages6/1;manifesto extraídoTown/Residents/Retail/niko.json48cels.
OverlayReimagined mesmo caminho/48frames/12clips4direções,ticks/loops originais preservados. Nova arteimagegen:3vistas+espelho direito,3072x2304/cells384/160PPU,pivotfracionáriooriginal/grounding24. Gestos reconstruídos guiados pelasposesextraídas. Cabelo verde original e roupa do retratoHD guiaram detalhes. Não é retrato novo.
RetailTownResidentSpriteView parcial adiciona pixelsPerUnitScale opcional(default1),recargaAssetMode.Changed sóniko,reutilizando renderer e preservandoclip/ticks/facing/moving/seated/material/propertyblock. Configure/OnDestroycleanupseguro noEditor. RetailResidentBanks preservaTrilinearHDsóniko. Nenhuma alocação nova emUpdate/LateUpdate.
Fontes/ferramentas:ArtExperiments/NicoHD/FullSheet-v1,tools/install_nico_hd.py/check_nico_hd.py;Validation/NicoHD/Import.cs,Validate.cs,Render.cs,SpawnRoute.cs. Nicojovem/piscina/retratos/quests/IA/collisores não substituídos. Validação concluída2026-11-30:import3072x2304/12mips/160PPU;384seleções ponderadas dos12clips/4direções;4trocas deestilo preservando estado/renderer;2guardslegacy(NicoDad/piscina);rotaApplyBankreal/idempotência/remoçãoNicoSpriteViewantigo;8GPUrenders≤2px deClassic. Offline48alpha/atlas/nativeclipsticks/hashes/ZIPCRC passaram. Compilação eConsole atuais0erros0warnings. SemPlay/saves.
Primeira importação excedeu timeout daCLI;Editorficouready e reexecução confirmouimport+testes. Graphifycódigoatualizado. Revisão visual em partida pelo usuário.


### Idle discreto — 2026-11-30
Somente o idle HD foi alterado a pedido do usuario: repouso3.4s, variacao curta0.133s e retorno0.6s (ciclo4.133s); costas ficam na mesma pose. Nico usa42/43frente,44/45perfil e46costas; Selfi usa0/2perfil,4/6frente,8/10espelho e12costas. Caminhada,demais gestos,PNG,pivos,Classic preservados. tools/calm_heroine_idle.py e instaladores retem ajuste; backups/GIFs em ArtExperiments/CalmHeroinesIdle. EditorNico384/Selfi64selecoes e8trocas/5guards passaram. Offlinehash/clips preservados/checkersZIP passaram. GPUhistorico continua valido apenaspara geometria PNG inalterada, nao como revisao visualdo novo ritmo. SemPlay/saves.

## Noise HD integrado ao Reimagined

Runtime em Resources/Reimagined/Monsters/HD/Noise.png/.json:55poses384px mais uma célula de preenchimento,3072×2688,288PPU. tools/install_noise_hd.py recorta bordas vazias e fixa o apoio dos pés pela base59 do quadroROM0, origem36,54; não modifica as fontes aprovadas.

MonsterTurnSpriteView.Reimagined generalizado por HdSpeciesName:Pulunpa21 eNoise23. Caminhos por espécie, validador de dimensões variável, descarte de sprites ao trocar espécie, guardas de Classic e sapo. As7ações/8direções usam os ticks e IDs de origem, com3direções espelhadas.

Uma máscara R/G e4LUTs acompanham a folha:roxo6–11 eouro2–5 no bancoNoise23. tools/build_monster_hd_variants.py separa explicitamente essas duas rampas contíguas. Sem isso a interpolação misturaria roxo/dourado. Mesma folha base para as quatro paletas.

Validação Editor semPlay em Validation/NoiseHD:896seleções ponderadas,56ações/direções,8LateUpdate,4trocasmodo,4paletas, guardas sapo/outras espécies e regressão de troca Pulunpa/Noise.6rendersGPU verificam original/HD/4paletas eflashdano; resultado epreview registrados. Importação RGBA32, sRGB,alpha,mipmaps,Trilinear/Clamp,semcópiaCPU; máscara linear,LUTs semmips. Compilação0erros; nenhum save ou PlayerPrefs acessado. Revisão visual na partida ainda depende do usuário.

Limitação herdada da folha aprovada:poses de impacto com partes ausentes na extração foram reconstruídas artisticamente, documentadas no FullSheet-v1/README.md.

## Nyuel HD — com e sem joquei

Two separate HD sheets: Nyuel (bare) and NyuelMounted (embedded original-style jockey),75bodyposes each,80rectangles/3840x3072/288PPU,7states and8facings. Artwork generated with builtin imagegen from native species14 extracted sprites, bank0x1477000. Original local frames0..4 are mounted,5..9 bare; walk pairs10..15 mounted/16..21 bare per direction. Directional HD idle avoids mixing native directional idle cels as phases. Walk/attack/magic durations retained; sleep/hit/collapse are authored complete body poses, not claimed original art.

Runtime: MonsterTurnSpriteView.Reimagined.cs selects bare Nyuel for both the tower monster atlas and the original Town/Racetrack/NyuelIndexed atlas. The separate NyuelMounted artwork remains available but is not selected for tower monsters. Racing retains separate Koh and jockey models, with the HD bare body underneath. Classic source assets, gameplay, colliders, AI and16tick defeat fade unchanged.

Color: blue CLUT2..6, purple8..12, gray1/13..15 with3region mask and4native LUTs. Rider browns/skin kept; coarse fixed rider region excludes cap/shirt from body recoloring. Edge separation is artistically approximate. Final requested eye design is black lines only, no white; black stays outside recoloring.

Art source/raw, individual512px cels, two sheets/JSON, GIFs, ZIPs and prompts: ArtExperiments/NyuelHD/FullSheet-v1/. Build tools/install_nyuel_hd.py; checks tools/check_nyuel_hd.py; Editor scripts/evidence Validation/NyuelHD/. Five views plus3mirrors.

Final status: installed Reimagined-only. Requested black-line eyes (NO WHITE) generated in all6source sheets; sleeping/collapsed poses have curved black eyelids. Both forms passed Editor import,896weighted samples,56action-direction presentations,8LateUpdate facings,4mode switches,4palettes,frog/species guards each. Four explicit form switches passed. Both native opaque anchors0.09375 preserved;12GPU renders show Classic/HD bounds within1pixel. Both original16tick fades passed.150alpha/bounds,160rectangles,384sequence entries,originalSHA and bothZIPCRC passed. Compilation and currentConsole0errors/0warnings. No Play mode or saves driven. Owner visual review in-game remains.

2026-11-30: corrected tower default to bare Nyuel at user request. Removed source-atlas-dependent mounted selection; race separate rider handling remains unchanged. Forms/Validate/Defeat validation expectations updated.

## Patty HD no Redesigned
NativaF_act_paty slot8,TOWN.BINinitializer0x4d95c,tabelas0x800d6988/6990,packages6/1. BancoTown/Residents/Retail/paty36cels/12clips4direções/60ticks. OverlayReimagined mantémIDs/sequências/ticks/loops.
Arteimagegen36poses,3vistas+espelhodireito,3456x2160/cells432/160PPU(scale6),pivô ajustado pela margem24px eground30,âncora original preservada. Cabelo/roupaguiadospelasposesextraídas e retratoAccepted. EspeciaisHDreconstruídos,nãoarteHDextraída.
HasHdResidentArt adicionanomeexatopaty;AssetMode.Load/reloadcompartilhado comNico/Selfi preservaclip/ticks/facing/moving/seated/material/MPB/renderer. Semnovasalocaçõesnosloops. Nãoalteraretratos/quests/serviço/IA/música/colisores/piscina.
ArtExperiments/PattyHD/FullSheet-v1,tools/install_patty_hd.py/check_patty_hd.py,Validation/PattyHD. Validação concluída2026-11-30:import3456x2160/12mips/160PPU;384seleções ponderadas dos12clips4direções;4trocasmodo/estado/renderer;2guardslegacy;ApplyBankreal/idempotência/remoçãolegadopassaram.8GPUrendersClassic-HD<=1px. Servir selecionawalk evoltaidle comHD. RegressõesNico384weighted/4modos eSelfi64weighted/4modos passaram. Offline36alpha/atlas/clips/ticks/hashes/ZIPCRC;compile/Console atuais0erros0warnings. Graphifyatualizado. SemPlay/saves;usuáriorevisarna partida.
Margem técnica24px porlado mantém pontasfinas docabelo dentrodocel:conteúdo384nominalem432,PPUscale6continua160,pivôrecalculadopelamargem. Alturafrontal+1%calibradapeloGPU.


### 2026-11-30 — Consistência de tamanho

O usuário reportou diferenças nas laterais e na vista para cima. O atlas tinha alturas distintas entre poses neutras e de piscar: laterais294/319/320px, costas264/239/241px, frente297/292/294px. O manifest HD agora calibra27poses de caminhada/piscar para297px de altura equivalente com `frameScales` e `framePivots`;9gestos/agachamentos/saltos permanecem intactos. A correção é feita ao criar os sprites a partir da folha, sem redesenhar/resamplear o PNG ou alocar por frame. Âncora vertical dos pés e animações/tempos nativos preservados; bancos sem calibração continuam1x. `install_patty_hd.py` conserva a calibração ao reempacotar. Fonte/backup/medições em ArtExperiments/PattyHD/ScaleConsistency-v2.

Offline:27alturas/âncoras e36entradas/metadados passaram. Validação Editor desta revisão pendente por Play Mode ativo; não usar resultados antigos como evidência desta alteração. Snippets em Validation/PattyHD/ScaleConsistency e Validate.cs atualizado para PPU por cel.


### Stable frontal hair — 2026-12-01
Owner selected left cel/frame3 as correct. Frame3 is untouched. Frontwalk0..6 and idle3/21/22 now share that exact head/hair, registered using existing scale/pivot metadata. Built-in imagegen supplied only a closed-eye blink patch for22; no new hairstyle replaces the approved reference. Eight frontcels changed,28other cels and bodiesbelowneck preserved; entireJSON,calibration,clips/ticks/Classic unchanged. Specialactions23..25 and all side/back poses preserved. tools/stabilize_patty_front_hair.py +install/checkentrypoints retain update. Sources/prompts/backups/preview inArtExperiments/PattyHD/StableFrontHair-v2.

Import/general384weighted/4modes/2Classicguards,actual ApplyBank/idempotence/serving,old27cel scale/foot calibration and8GPUheightspread2px passed. The general test's legacyguard was stale because nikotiti/pool_paty now alsohaveHD; it now explicitly checks their original scale inClassic. No runtimeC# change. Front-hair GPU evidence recorded separately under Validation/PattyHD/StableFrontHair.


Final GPU check:9frontcels rendered at512px with productionActorSpriteDepth; hairmaskIoU minimum0.9624 vsapproved3, maximumsilhouettebounddifference2px(1px equivalent at256preview). Remainingdifferencecomesfromper-cel resampling/mips againstpreservedPPUcalibration; nohairstylevariation. Rawapproved3unchanged,28othercels/bodies/JSON/Classicpassed. Compile/currentConsole0errors0warnings; noPlay/saves.

## Pen HD

21 poses /12 native clips /4 directions. Native source: {"slot": 14, "act_symbol": "F_act_pen", "initializer_file_offset": "0x4fd70", "tables": ["0x800d7238", "0x800d7240"], "clut_offset": 0, "packages": [6, 1]}.

Built-in imagegen redraw from original pose sheet in Master/Coppe HD painted style, retaining costume/colors/views. Facial details are an authored interpretation. Runtime overlay only `Assets/AzureDreams/Resources/Reimagined/Town/Residents/Retail/pen.png/.json`; original resources remain untouched. Native timing/grounding/source metadata preserved,432pxcells/3456x1296/160PPU.

Installation: tools/install_tonka_pen_hd.py. Offline checks: tools/check_tonka_pen_hd.py. Editor evidence: Validation/PenHD. Art, prompts, sources, hashes, GIF, individual PNGs and ZIP: ArtExperiments/PenHD/FullSheet-v1.

Existing actual spawn maps construction_pen through RetailResidentBanks.Apply; asset mode reload preserves renderer/state. No gameplay, dialogue or saved progress changes. Validation uses isolated inactive objects and GPU preview, never Play. Whole-scene review remains with owner.

Validation passed:384weighted frame selections,4mode switches,2legacybank guards, actual Apply/idempotent route,8GPUrenders with Classic/HD bounds <=2px. Offline21alpha/atlas/bounds/nativeclips/sourceSHA/ZIPCRC passed. Compile/currentConsole0errors/0warnings. No Play.

## Picket HD — Redesigned

Species32 now resolves in `MonsterTurnSpriteView.Reimagined.cs`; assets live only at `Resources/Reimagined/Monsters/HD/Picket*`. Original Classic atlas, prefab/collider, theft AI/MP/item state and movement are unchanged. Theft triggers the existing regular attack presentation; it does not attach a stolen-item renderer. The original item-drop-on-death path remains unchanged.

75imagegen body poses,8directions(5source views+3mirrors),7states. Atlas3840x3072/384cells/288PPU,80runtime sprites including5valid duplicate padding cells. Art/raws/references/individual512pxPNG/GIF/JSON/ZIP/prompts are in `ArtExperiments/PicketHD/FullSheet-v1/`.

Reference authority: extracted `.tools/extracted_assets/rom_monster_sprites/32_Picket.png/.json`, native bank23046144, plus current species32 action definition in `tools/build_retail_monster_actions.py`. This is generated HD interpretation, not original HD extraction. Source-map records native ticks and curated aliases.

Idle0–4 follows native commands; walk5–9 is curated5of7local poses/view. Attack combines native15–19 and40–44, as current retail builder does. Shared/partial theft callbacks40–44 are represented by2complete generated reach poses/view using original idle anatomy as reference; those poses also supply HD casting body in place of detached45–49 effects. Sleep30–34 is a complete curled/lying pose/view. Partial hit50–54 is reconstructed as complete recoil/view. These fallback/reconstructed poses are authored HD presentation, not exact native animation recovery.

Defeated action stages recoil/attack stance/collapse/lying pose over0.5s, then the unchanged species32 AnimateFade presenter performs16tick additive fade. Stolen item state/drop behavior is separate and retained. Classic128px retail cells/16px pivot/64PPU define registration (raw local sheet96px). Reconstructed body poses use complete per-direction anchors so isolated bulbs cannot define body scale.

Native catalog palette families: green1–7, coral8–12, gold24–28/30/31. One3region mask+4LUTs use the existing shader. Warm lip highlights overlapping bulb hue are assigned to coral in the face band; gold antenna bulbs/toes remain separate. Neutral eye/teeth highlights unmasked. Atlas/mask importRGBA32/max4096/mips/Trilinear, mask linear; LUTs sRGB/no mips/Bilinear.

Reproduce technical work using `tools/prepare_picket_hd.py`, `tools/install_picket_hd.py`, `tools/check_picket_hd.py`. Python crops/scales/packs generated art and derives masks; anatomy is generated by imagegen. Evidence is in `Validation/PicketHD/`, guarded against Play. Owner in-game visual review remains; no Play mode or personal saves touched.

## Pulunpa HD no redesigned

A arte aprovada em `ArtExperiments/PulunpaHD/FullSheet-v1/` está integrada apenas ao Reimagined. `MonsterTurnSpriteView.Reimagined.cs` carrega `Monsters/HD/Pulunpa` por `AssetMode.Load`, quando a espécie é 21 e a unidade não está usando a apresentação de sapo. O caminho clássico e os sprites originais foram preservados.

### Assets e escala

- Runtime: `Assets/AzureDreams/Resources/Reimagined/Monsters/HD/Pulunpa.png` e `.json`.
- O atlas compacto tem 3840 × 2304: 60 poses de 384 pixels, guardadas uma única vez. As sete ações e oito direções referenciam essas poses; três direções usam o mesmo espelhamento do jogo. A definição das células é a mesma da folha aprovada de 8064 × 3072.
- Importação pelo Editor: cor sRGB, alpha, mipmaps, Trilinear/Clamp, limite 4096, RGBA32 sem compressão, sem cópia CPU legível. A textura é compartilhada entre os Pulunpas; cada view cria e libera seus 60 sprites.
- 324 PPU correspondem ao renderer existente de monstros, que usa 64 PPU na fonte. O export artístico usava uma estimativa de 48 PPU; a integração corrige a escala sem alterar os pixels da arte aprovada.
- O chão usa a linha 63 da fonte. Recortes por pose removem padding vazio e preservam uma âncora comum, para que os bounds usados por profundidade e sombra não avancem sob os pés. Pulos e alongamentos mantêm seus deslocamentos relativos.

Instalação reproduzível: `python tools/install_pulunpa_hd.py`. A configuração de importação fica em `Validation/PulunpaHD/ImportRuntime.cs`, executada pelo Unity CLI; os arquivos `.meta` foram gerados pelo Editor.

### Animação, cores e troca de modo

O novo partial usa os índices e pesos de ticks exportados. Movimento, ataque e dano acompanham o progresso da ação controlado pelo jogo. Idle, sono e derrota mantêm a cadência anterior de oito cels por segundo, com os pesos relativos da sequência; a derrota mantém o limite de espera existente. O fallback antigo continua disponível.

`AssetMode.Changed` atualiza atores existentes. O modo clássico libera os sprites HD e restaura os sprites antigos, inclusive a paleta já atribuída. O `Start` preserva essa paleta em vez de substituí-la por Enemy.

O shader de profundidade ganhou duas propriedades opt-in, ambas desativadas por padrão: `_HdSprite` usa a filtragem normal para a pintura HD, e `_HdBodyHueShift` ajusta apenas a região verde para as famílias rosa, azul/violeta e âmbar dos familiares. É um ajuste artístico de matiz, não uma conversão exata da paleta indexada. Partes claras, luz, cor do renderer, status, flash de dano, recorte de água e profundidade continuam funcionando. Outros atores e o clássico mantêm os defaults anteriores.

### Validação

Sem Play e sem escrever PlayerPrefs, com objetos temporários inativos:

- 896 verificações de seleção de quadro por peso de ticks; 56 combinações de ação e direção; oito direções pelo `LateUpdate` real.
- Quatro trocas entre Classic e Reimagined, quatro paletas, preservação da paleta no Start, guardas para outras espécies e sapo, efeitos de exaustão e paralisia.
- Seis renders de GPU: clássico, HD verde, Fire, Water, Wind e flash de dano. O clássico ocupou as linhas 64–189 e o HD 65–189 no mesmo enquadramento, confirmando escala e apoio dos pés.
- Compilação e Console sem erros novos. SHA256 da fonte original preservado. O Graphify foi atualizado em modo code-only; seis JSONs grandes preexistentes continuam com AST incompleto, sem substituir seus registros salvos.

Relatórios e scripts em `Validation/PulunpaHD/`; comparação renderizada em `runtime-palette-render.png`. Não houve teste em uma partida na máquina do proprietário.

## NPCs restantes HD — Redesigned

71 bancos Retail (1419 poses) e nove bancos de arcade/cassino (183 poses) receberam overlays HD. Inclui hunter1–5, crianças, atendentes, moradores e variantes da piscina.

### Arte e integração

48 fontes novas de imagegen mais a fonte especial SlotAttendant; aliases reutilizam arte somente quando os pixels dos bancos nativos são idênticos. Configuração e proveniência: `ArtExperiments/RemainingResidentsHD/config.json`, referências/gerações/frames em `ArtExperiments/Resident_<bank>HD/FullSheet-v1`. As poses HD são interpretações desenhadas a partir das folhas extraídas; não são extrações HD do original.

A integração amplia a allowlist e o resolvedor de caminhos de `RetailTownResidentSpriteView.Reimagined.cs`. Overlays em `Resources/Reimagined/Town/Residents/`. Frame IDs, clips, direções, pesos e source metadata nativos preservados. Células432px e densidade6x mantêm escala e contato com o chão. O Classic permanece nos assets originais, verificados por SHA256.

Kim.json e Vivian.json da raiz Residents são bancos legados sem referências literais atuais nos scripts; os personagens ativos já usam KimBig/KimLittle e Retail/vivian HD. Todos os bancos Retail agora têm overlay.

### Validação

Objetos isolados e PreviewRenderUtility no Editor; sem Play Mode, PlayerPrefs ou saves.
- 20730 seleções ponderadas, 320 trocas de estilo e 640 renders GPU; erro de bounds máximo2px.
- 71 chamadas ApplyBank idempotentes e nove rotas reais do helper Arcade/Casino.
- Import RGBA32, mipmaps, Trilinear, não legível, overrides Standalone/WebGL.
- Alpha, limites, atlas/frame, hashes e clips verificados offline.
- Compilação e Console atuais: zero erros e zero warnings.

Evidências: `Validation/RemainingResidentsHD/summary.json`, relatórios por banco e `Minigames/minigames-result.json`. Ferramentas: `tools/install_remaining_npcs_hd.py`, `install_npc_minigame_hd.py`, `install_slot_attendant_hd.py`, `check_remaining_npcs_hd.py`. Revisão visual dentro da partida não executada.

### Bancos incluídos

| Banco | Poses | Fonte HD |
|---|---:|---|
| aniki | 21 | tonka |
| ayasii | 21 | tonka |
| baba | 21 | baba |
| bet | 21 | bet |
| brten | 21 | brten |
| dai | 21 | dai |
| der | 21 | der |
| ethrk | 21 | tonka |
| ett | 21 | ett |
| hal | 21 | hal |
| hunter1 | 21 | hunter1 |
| hunter2 | 21 | bet |
| hunter3 | 21 | hunter1 |
| hunter4 | 21 | bet |
| hunter5 | 21 | hunter1 |
| hush | 21 | hush |
| kei | 33 | kei |
| kicca | 21 | kicca |
| kiku | 21 | kiku |
| kyaku | 21 | dai |
| mie | 33 | mie |
| min | 21 | min |
| miru | 21 | miru |
| nako | 21 | nako |
| narder | 21 | narder |
| neko | 9 | neko |
| nerdia | 21 | nerdia |
| nikotiti | 21 | nikotiti |
| nouhuko | 21 | miru |
| obasan2 | 21 | obasan2 |
| odori1 | 33 | odori1 |
| odori2 | 33 | odori1 |
| odori3 | 33 | odori1 |
| odori4 | 33 | odori1 |
| okami | 21 | okami |
| otouto | 21 | pen |
| oyaji | 21 | tonka |
| ozisan | 21 | tonka |
| pool_aniki | 15 | pool_aniki |
| pool_baba | 15 | pool_baba |
| pool_bary | 15 | pool_bary |
| pool_cheril | 21 | pool_cheril |
| pool_far | 15 | pool_far |
| pool_gigi | 15 | pool_gigi |
| pool_gosh | 15 | pool_gosh |
| pool_hunter1 | 15 | pool_hunter1 |
| pool_kiku | 15 | pool_kiku |
| pool_kimani | 15 | pool_kimani |
| pool_kimotouto | 15 | pool_kimani |
| pool_mia | 15 | pool_mia |
| pool_miru | 15 | pool_miru |
| pool_niko | 15 | pool_niko |
| pool_obasan | 15 | pool_obasan |
| pool_otouto | 15 | pool_otouto |
| pool_oyaji | 15 | pool_aniki |
| pool_paty | 15 | pool_paty |
| pool_selfy | 15 | pool_selfy |
| pool_slot83 | 15 | pool_slot83 |
| pool_slot84 | 15 | pool_slot83 |
| pool_vivian | 15 | pool_vivian |
| ran | 21 | ran |
| romi | 21 | romi |
| roost | 3 | roost |
| selfy | 33 | selfy |
| setumeiin | 21 | pen |
| sinn | 21 | pen |
| slot79 | 21 | slot79 |
| slot80 | 21 | pen |
| slot82 | 21 | miru |
| sun | 21 | sun |
| wata | 21 | pen |

## Saber HD — Redesigned

Species9, bank0x140c000; extracted_assets/rom_monster_sprites/09_Saber.png/json,96px cells/origin34,55. Imagegen HD recreation preserving original design.75poses/80rectangles/7states/8directions, two anatomical mask channels/four native genus LUTs.

Resources/Reimagined/Monsters/HD/Saber.png/json, VariantMask, LUTs selected by lookup9 in MonsterTurnSpriteView.Reimagined.cs. Classic art and gameplay unchanged. Native command weights and default16tickfade retained; reconstructed special poses described in art README.

Art/reference/raw/frames/GIF/ZIP/hashes: ArtExperiments/SaberHD/FullSheet-v1. tools/install_saber_hd.py/check_saber_hd.py; Validation/SaberHD/{Import,Validate,Render,Defeat}.cs exercises Editor outside Play.

Completed2026-11-30: import3840x3072/12mips,896weighted/56action-directions/8LateUpdate facings/4mode cycles/4palettes/6GPU renders/16native fade ticks passed outside Play. Classic/HD bounds within1px after2.5%height calibration. Largest connected teal head/shoulder mask excludes raised wrist bands from scale registration. Native anchor preserved. Offline75alpha/80rects/216entries/nativeweights/SHA256/ZIPCRC passed. In-game visual review remains for owner.

## Selfi HD no Redesigned
Selfi da cidade e torre usaRetailResidentBanks/selfy_equipped. FonteDUNGEONresource50/bank0x177d800,tools/build_selfi_equipped.py,clipesidle33/walk18. Civilselfy e piscina pool_selfy são bancos distintos.
Nova arteimagegen mantém versãoequipada dechapéu/cajado;rosto/roupaguiadospelo retratoAccepted.48IDs/36posesúnicas/2clips4direções,ticks/loops originais30Hz preservados. Atlas3072x2304/cells384/PPU106.6667,scale4(96→384),ground16,pivotoriginal. Hatmasknormalizaescala,apoio/bouncenativo preservados. ArteHD autoral,nãodadosHDextraídos.
PartialRetailTownResidentSpriteView.Reimagined agora suporta nomesexatosniko/selfy_equipped,AssetMode.Load e reloaddeestilo preservamclip/ticks/facing/moving/seated/material/MPB/renderer. PPUopcionaljáexistente;filtragemTrilinearsóHDdessasduas. Semalocaçõesnovas emloops. Nico/legacyguards incluídos. Semalterarquests/IA/diálogos/música/colisores/retratos/piscina.
ArtExperiments/SelfiHD/FullSheet-v1;tools/install_selfi_hd.py/check_selfi_hd.py;Validation/SelfiHD. Validação concluída2026-11-30:import3072x2304/12mips/106.6667PPU;64seleções ponderadas/2clips4direções;4trocasmodo preservandoestado/renderer;3guardslegacy(NicoDad,piscinaSelfi,civilSelfi);ApplyBankreal/idempotência/remoçãolegadopassaram.8GPUrenderscomClassic-HD<=1px;48alpha/atlas/clips/ticks/hashes/ZIPCRC passaram. Nico regressão384weighted/4modos/2guards passou. Compile eConsole atuais0erros0warnings. Graphifyatualizado. SemPlay/saves;usuário revisar na partida.
Perfil da caminhada gerado separadamente em8poses a partir doidle corrigido paraevitar esferaextra no cajado;empacotamento técnico combina essasposes com frente/costas.


### Idle discreto — 2026-11-30
Somente o idle HD foi alterado a pedido do usuario: repouso3.4s, variacao curta0.133s e retorno0.6s (ciclo4.133s); costas ficam na mesma pose. Nico usa42/43frente,44/45perfil e46costas; Selfi usa0/2perfil,4/6frente,8/10espelho e12costas. Caminhada,demais gestos,PNG,pivos,Classic preservados. tools/calm_heroine_idle.py e instaladores retem ajuste; backups/GIFs em ArtExperiments/CalmHeroinesIdle. EditorNico384/Selfi64selecoes e8trocas/5guards passaram. Offlinehash/clips preservados/checkersZIP passaram. GPUhistorico continua valido apenaspara geometria PNG inalterada, nao como revisao visualdo novo ritmo. SemPlay/saves.

## Silver HD azul-claro

Variante de cor do GrandpaHD solicitada pelo usuario; roupa verde trocada por azul-celeste via imagegen. Versao azul-royal inicial rejeitada por ser escura; final `exec-ff971bd7-0c8e-409a-b7b5-e3e197f4befb.png`. Rostos/olhos visiveis, bengala, mangas brancas e demais cores mantidos como referencia.

Banco `silver`, F_act_silver slot21/TOWN.BIN0x4EAF0, tabelas0x800D6C4C/6C54, CLUT576.21quadros/12clips/4direcoes, ticks e grounding nativos. Overlay em Resources/Reimagined/Town/Residents/Retail/silver;3456x1296/celulas432/160PPU. AllowlistHD reconhece silver, troca de estilo preserva estado. Rotas usam Apply(instance,"silver"); homecomingGrandpa usa esse banco preexistente e recebe a variante azul. RaceLobby remapeia race_silver para race_host/der; esse outro atendente nao foi alterado. Nao existem aliases construction_silver/race_silver em BankFor; teste passou apenas com a rota silver real.

Grandpa verde gigi e Classic silver preservados por SHA256, assim como seus JSONs. Sem alteracoes em retratos ou roupa de piscina. Fontes/PNG/JSON/21quadros/GIF/ZIP/prompts em ArtExperiments/SilverHD/FullSheet-v1. tools/install_silver_hd.py e check_silver_hd.py permitem reproduzir/validar.

Editor: import3456x1296/12mips,384selecoes ponderadas/4trocas/2guardas de bancos/Apply real removendo SilverSpriteView/idempotencia/8rendersGPU passaram; limitesHD ate2px do Classic. Offlinealpha/atlas/clips/sourcehashes/protectedhashes/ZIPCRC passaram. Compilacao eConsole atuais semerros. SemPlay/PlayerPrefs; nao testado em partida.

## Snowman HD — Redesigned

Species10 bank0x1421800; extracted_assets/rom_monster_sprites/10_Snowman.png/json,96px cells/origin36,41. Imagegen HD recreation of native round teal horned creature.75poses/80rects/7states/8directions; two masks and four native palettes.

Only Resources/Reimagined/Monsters/HD/Snowman.png/json,VariantMask and LUTs. Existing AssetMode HD lookup10 selects it in redesigned. Classic assets/gameplay/wall-break/status/collision/default16fade preserved. Native command weights retained; authored special poses described in art README.

Art/raw/reference/frames/GIF/ZIP/source hashes: ArtExperiments/SnowmanHD/FullSheet-v1. tools/install_snowman_hd.py/check_snowman_hd.py; Editor Validation/SnowmanHD/{Import,Validate,Render,Defeat}.cs.

Completed2026-11-30: import3840x3072/12mips,896weighted/56action-directions/8LateUpdate facings/4mode cycles/4palettes/6GPU renders/16native fade ticks passed outside Play. Classic/HD opaque bounds within1px and native anchor retained. Offline75alpha/80rects/200sequence entries/nativeweights/sourceSHA256/ZIPCRC passed. Recompile/currentConsole0errors0warnings. Owner visual review in game remains.

## Soilclaw HD —2026-11-30

Ten authored imagegen poses from extracted Town/Minigames/SoilclawOriginal; native TOWN.BIN idle0x800f7dfc/reaction0x800f7d64/emerge0x800f7dd4. HD only underReimagined, loaded by existing ArcadeOriginalSpriteView/AssetMode; no gameplay code change. Atlas1536x2048,3columns,512cells/192PPU,origin256/384. Native timings/IDs/Classic preserved.

Editorimport,10frames/4modechanges/ink+clip+time/visualreuse passed;6GPUrenders max1px error Classic/HD. Offlinealpha/nativeanchors/hash/ZIPCRC passed. Validation/SoilclawHD,ArtExperiments/SoilclawHD,tools/install_soilclaw_hd.py/check_soilclaw_hd.py. NoPlay or saves touched.

## Stealth HD — Redesigned

Species35 bank0x163b000; extracted_assets/rom_monster_sprites/35_Stealth.png/json,96px cells/origin46,61. Imagegen recreation preserving native helmet-like domed shell and pincers.75poses/80rectangles/7states/8directions; two anatomical mask channels/four native palettes.

Resources/Reimagined/Monsters/HD/Stealth.png/json, VariantMask and LUTs loaded by existing AssetMode lookup35 only in redesigned. Native command weights retained. Existing blindness ability/status/AI/gameplay/collision/default16fade and Classic art unchanged. Authored poses and RGB mask approximation described in art README.

Art/reference/raw/frames/GIF/ZIP/hashes: ArtExperiments/StealthHD/FullSheet-v1; tools/install_stealth_hd.py/check_stealth_hd.py; Editor Validation/StealthHD/{Import,Validate,Render,Defeat}.cs.

### Validação concluída (2026-11-30)
Editor896weighted/56actions/8facings/4modos/4paletas/6GPU/16fade e offline75alpha/160entries/hash/ZIPCRC passaram. Classic<=1px. SemPlay.

## Takopoo HD — redesigned

Nine imagegen poses matched to extracted originals in Town/Minigames/TakopooOriginal. Crimson round body/yellow tentacles/trumpetmouth/black eye retained. Original TOWN.BIN animation addresses idle0x800F7968,reaction0x800F79E8 retained in Animations.json; native clips and60tick timing unchanged.

Runtime overlay Resources/Reimagined/Town/Minigames/TakopooOriginal/{Sprites.png,Animations.json}. Atlas1536x1536,3x3cells512px,192PPU (8x original24PPU),origin256/384; silhouette bounds and native offsets preserved exactly. Classic source files unchanged by SHA256. Original source hashes/individualPNG/GIF/prompt/raw/ZIP in ArtExperiments/TakopooHD.

ArcadeOriginalSpriteView supports optional pixelsPerUnit (legacy fallback24), listens to AssetMode changes, reuses its visual and releases old sprites. Reload retains reaction name,time and ink. Re-enable refreshes selected art. Soilclaw now has its own HD overlay (2026-11-30). No gameplay timing/inkscore/colliders changed. tools/install_takopoo_hd.py/check_takopoo_hd.py;Validation/TakopooHD/Import.cs andValidate.cs.

Offline9alpha/frame bounds/native origins/clip timing/ZIPCRC/sourceSHA passed. Compilation0errors. Editor runtime validation pending outside owner Play;Validate.cs guards gameplay and touches no saves. Asset import is separate and only modifies texture settings. Next: runValidate.cs outsidePlay, inspect rendered art and Console.

### Atualização2026-11-30

Pendência concluída: importação, testes isolados de runtime/modos/quadros e verificações offline passaram. Ver evidências finais em Validation/TakopooHD; testes semPlay/PlayerPrefs. Compilação eConsoleatual0erros0warnings. Esta atualização substitui as notas antigas de validação/integração pendente.

## Tonka HD

21 poses /12 native clips /4 directions. Native source: {"slot": 24, "act_symbol": "F_act_tonka", "initializer_file_offset": "0x4d800", "tables": ["0x800d6824", "0x800d682c"], "clut_offset": 0, "packages": [6, 1]}.

Built-in imagegen redraw from original pose sheet in Master/Coppe HD painted style, retaining costume/colors/views. Facial details are an authored interpretation. Runtime overlay only `Assets/AzureDreams/Resources/Reimagined/Town/Residents/Retail/tonka.png/.json`; original resources remain untouched. Native timing/grounding/source metadata preserved,432pxcells/3456x1296/160PPU.

Installation: tools/install_tonka_pen_hd.py. Offline checks: tools/check_tonka_pen_hd.py. Editor evidence: Validation/TonkaHD. Art, prompts, sources, hashes, GIF, individual PNGs and ZIP: ArtExperiments/TonkaHD/FullSheet-v1.

Existing actual spawn maps tonka through RetailResidentBanks.Apply; asset mode reload preserves renderer/state. No gameplay, dialogue or saved progress changes. Validation uses isolated inactive objects and GPU preview, never Play. Whole-scene review remains with owner.

Validation passed:384weighted frame selections,4mode switches,2legacybank guards, actual Apply/idempotent route,8GPUrenders with Classic/HD bounds <=2px. Offline21alpha/atlas/bounds/nativeclips/sourceSHA/ZIPCRC passed. Compile/currentConsole0errors/0warnings. No Play.

## Troll HD — Reimagined runtime integration

Approved art: `ArtExperiments/TrollHD/FullSheet-v1/`.
Installer: `tools/install_troll_hd.py`. Runtime files under
`Resources/Reimagined/Monsters/HD/TrollUnarmed|TrollSword|TrollHammer|TrollBow`.
Each equipment has a3840×1920RGBA atlas with50distinct384px poses, JSON layout,
matching variant mask and four256×4LUTs. Original action atlases and prefab stay
at their existing paths; Classic uses those originals.

### Equipment and animation

`MonsterTurnSpriteView.UseEquipmentAtlas` retains the original source atlas and
refreshes the HD overlay. `HdPresentationName` maps that source atlas's identity
to the equipment HD name. All original entry paths therefore work: unarmed
Awake, enemy spawn action atlas, familiar/ally `TrollEquipmentView` equipment
changes. Weapon subtype13 is sword,14 hammer,15 bow (existing original mapping
in `TrollEquipmentView`). Asset-mode changes restore the same equipment without
changing the actor's inventory or genus.

The shared HD renderer uses `_hdAssetName` as well as species to invalidate its
sprite cache. Color changes retain the same50sprites; equipment changes reload
the corresponding sheet. Eight facings use five source views plus three mirrors.
Seven actions follow the approved authored sequences: idle, walk, attack, magic,
sleep, hit, defeated. These are generated HD poses and authored cycles, not
newly extracted command tables. Turn/action progress still owns playback duration.
Status tint, defeat callback and frog hiding/guard remain in the existing view.

Pivots register the approved512px cells at(256,440); compact384px cells use
384PPU (existing64PPU ×8source enlargement ×.75packing). Empty padding is trimmed
while retaining the floor anchor; weapons keep their complete silhouettes.

### Palette regions

Source: `Resources/Town/Retail/monster_palettes.json`, species22decimal (0x16).
Body ramp uses indices8,10,11,7,12; orange details use4,5,9. The installer uses
the established variant tool's LUT interpolation with these explicit separate
ramps. A Troll-specific two-region hue/saturation mask excludes neutral silver,
white and the red mouth instead of merging adjacent palette entries. Masks use
linear import; LUT/color atlas imports follow the project's Gamma convention.
Preview: `Validation/TrollHD/variants-preview.png`.

### Validation — 2026-11-27

- Unity6000.6.7f1 compilation completed with0errors; existing UAC0005 warning in
  `PipelineDisconnectedResponseTests` is unrelated.
- Editor-only, no Play/PlayerPrefs writes: five equipment transitions (including
  return to unarmed),4480weighted samples,280action/facing selections,40actual
  LateUpdates,10mode changes,20palette bindings; status, defeat, frog guards and
  Pulunpa/Noise/Blume regression checks passed.
-24GPU renders: Classic, HD enemy/fire/water/wind and damage flash for all four
  equipment sets. Neutral weapons stay visible and colored variants differ.
-24textures imported uncompressedRGBA32, non-readable, Clamp,4096maximum;
  Standalone/WebGL overrides preserve full resolution. Atlas/mask use mipmaps
  and Trilinear; LUTs have no mipmaps and use Bilinear.
-No new Console errors during these validations. No gameplay was driven; the
  owner's visual review inside a normal game remains outstanding.

Reproduce with `Validation/TrollHD/Import.cs`, `Validate.cs`, `Render.cs` through
Unity CLI script eval. Evidence: `import-result.json`, `runtime-result.json`,
`gpu-result.json`, `runtime-palette-render.png`. Reinstall with the Python tool,
then rerun import settings via the Editor (do not hand-edit `.meta`).

### Atualização2026-11-30

Pendência concluída: importação, testes isolados de runtime/modos/quadros e verificações offline passaram. Troll agora usa FullSheet-v2-integrated com espada v3 e bestas v2;4480weighted e24GPU passaram. Compilação eConsoleatual0erros0warnings. Esta atualização substitui as notas antigas de validação/integração pendente.

## Tyrant HD — Redesigned

Species43 (0x2B). Native `.tools/extracted_assets/rom_monster_sprites/43_Tyrant.png/.json`:96px cells,origin33/51,bank24014848,814 omitted shared parts. Classic retail `Monsters/RetailActions/monster_2b.png` preserved. Retail actions idle0/walk5/attack15/magic45(body20)/sleep25.

75 complete HD poses:25idle/walk,15attack,10casting,15sleep,10recoil. Five source views plus3mirrors give8directions/7actions. Native idle0/1/2 etc alias neutral0/3/6/9/12 with weighted ticks8/10/12/8 retained; allfour walkphases and8entrywalktiming retained. Attack36/37/38 etc native2/2/6/2 ticks retained. Casting two22tickstages, sleep14tickbreathing and recoil4tickstages are authored completebody reconstructions, not newly extracted ROM animations. Generated frontal recoil701 facedbackwards and uses correct frontalneutral0. Original squat redquadruped/hugegoldhorns/olivesegmentedscorpiontail retained.

One enemy sheet,3 masks and4 nativeCLUT LUTs: redbody10..14,goldhorn2..5,olivefeet/tail6..9. Atlas3840x3072,384pxcells,288PPU,80rectangles(75poses+5unusedpadding). Nativeboundingboxes and retailpivots drive registration. Art only under `Resources/Reimagined/Monsters/HD/Tyrant`; species43 lookup in `MonsterTurnSpriteView.Reimagined.cs` enables via AssetMode. Original prefab/collider/AI/status/default16tickfade unchanged.

Built-in imagegen created anatomy; Python slices/aligns/resizes/packs and produces masks/LUTs. Tools `prepare_tyrant_hd.py`, `install_tyrant_hd.py`, `check_tyrant_hd.py`; reference/raw/exactprompts/75individuals/GIF/atlasJSON/ZIP in `ArtExperiments/TyrantHD/FullSheet-v1/`. Editor evidence `Validation/TyrantHD/`. No gameplay Play mode or persisted settings used. Owner visual review in game remains.

### Completed2026-11-30

Import3840x3072/12mips,896weighted samples/56action-directions/8LateUpdate facings/4mode switches/4palettes/native anchor/6GPU renders/16fade passed outside Play. Classic/HD bounds within1px. Offline75alpha/80rectangles/200entries/ZIPCRC passed.

Fixed MonsterPalettes.Recolor stale Unity-object cache: destroyed textures are regenerated and replaced via dictionary indexer; valid cached textures remain reused. Explicit PaletteCache.cs destroys a cached texture and confirms reconstruction/reuse without Play. This resolves missing Classic frames that prevented LateUpdate routing after leaving Play with domain reload disabled. Updated validation native-anchor comparison and diagnostics. Compilation0errors0warnings.

## U-Boat HD Redesigned
Fonte:espécie24,banco0x154e800,96px/origem48,62. tools/build_retail_monster_actions.py ActionSet0/0/35/65/70,magic_body0.
Arte imagegen75poses/80rects/7estados8direções;atlas3840x3072/288PPU,5vistas+3espelhos. Pesos nativos preservados;especiaisHD reconstruídos,não extraídos. Máscarasamarelo2..7/azul8..15,4LUTs nativas eextremos luminânciaHD;segmentaçãoRGB artística. Classic/IA/perseguiçãoSelfi/combate/colisores/SFX/fade16preservados.
Lookup24 MonsterTurnSpriteView.Reimagined.cs;tools/install_uboat_hd.py/check_uboat_hd.py;Resources/Reimagined/Monsters/HD/UBoat*;ArtExperiments/UBoatHD/FullSheet-v1;Validation/UBoatHD. Validação concluída2026-11-30:import3840x3072/12mips;896weighted/56actions/8LateUpdate/4modos/4paletas/6GPU/16fade passaram. Classic-HD<=1px/âncora nativa preservada. Offline75alpha/80rects/400entries/pesos/hashes/ZIPCRC passaram;compile/Console atuais0erros0warnings. SemPlay/saves.
Medição técnica da silhueta central por erosão21px remove nadadeiras/periscópio apenas do cálculo;arte não é erodida. Diâmetro ecentro normalizados por vista. Guarda de espécie semHD usaKewne2,que temview dedicado;UBoat24agora possuiHD. Revisão visual na partida pelo usuário.

## Unicorn HD — Redesigned

Species18 (0x12), original `.tools/extracted_assets/rom_monster_sprites/18_Unicorn.png/.json`,96px source cells, origin35/49, bank21813248,473 omitted/shared parts. Classic `Monsters/RetailActions/monster_12.png` retained. This species is the small green segmented imp with tall conical horn, blue brim/wing arms/boots and curved tail; no horse redesign.

75 complete HD poses:25 idle/walk,15 attack,10 casting,15 sleep and10 recoil. Five source views plus three mirrored views give8 directions and7 action sequences. Native idle/walk and attack timing retained, repeated neutral poses alias direction idle. Cast/sleep/recoil are artistic complete-body reconstructions based on the native silhouette, not newly extracted ROM animations. Source-map records every pose and weighted sequence; batch0 uses direction rows, batches1/2 use direction columns. Sleep height80% of standing, anchored to the same baseline. Atlas3840x3072,384px cells,288PPU,80 rectangles including5 unused padding cells. Retail silhouette bounding boxes drive registration.

One enemy sheet plus three anatomical hue masks and four native CLUT LUTs: blue24..31 (brim/wings/boots), gold-orange2..7 and green8..15 (cone/body/tail). Near-neutral highlights are kept. Blue, gold and green regions use brightness shading and native variant ramps. LUTs are shared through the existing HD cache, not generated per frame.

Only lookup18 in `MonsterTurnSpriteView.Reimagined.cs` enables the new art through AssetMode. No original atlas, prefab, collider, AI, movement, status or gameplay changes. Existing Unicorn FlashFade remains4 flash ticks then8 fade ticks at30Hz. The optional authored defeated sequence is available to the generic view but the native FlashFade presenter does not invoke it.

Tools: `prepare_unicorn_hd.py`, `install_unicorn_hd.py`, `check_unicorn_hd.py`. Raw generated sheets, source references, exact prompts,75 individual PNGs, transparent atlas/JSON, all-actions GIF and ZIP are in `ArtExperiments/UnicornHD/FullSheet-v1/`. Generated through built-in imagegen; Python only slices, aligns, resizes, packs and makes masks/LUTs.

Editor evidence is in `Validation/UnicornHD/`:896 weighted selections,56 action-directions,8 LateUpdate facings,4 mode switches,4 palettes and frog/species guards passed. Native12tick FlashFade and6 GPU renders passed.75 alpha/bounds,80 rectangles,200 sequence entries, source hashes and ZIP CRC passed. GPU bounds Classic[83,60,174,169] versus HD[82,60,175,169], within1pixel after width1.034/height1.045 registration and fractional center adjustment. Compilation and current Console have0errors/warnings. Code index and Graphify updated;6 pre-existing JSON AST failures retained saved records. No gameplay Play mode or persisted settings are used. Visual review during an actual game remains with the owner.

## Univern HD — Redesigned

Species17 (0x11). Native sources `.tools/extracted_assets/rom_monster_sprites/17_Univern.png/.json`:96px cells, origin40/56, bank21725184,643 omitted/shared parts. Classic atlas `Monsters/RetailActions/monster_11.png` retained. Retail action definition in `tools/build_retail_monster_actions.py`: idle0,walk5,attack15,magic45,sleep10.

100 HD poses:25 idle,25 locomotion,15 attack,10 casting,15 sleep and10 recoil. Five source views plus three mirrored directions. Native idle and locomotion frame order/ticks retained. Attacks reconstruct complete bodies: native windup50/52/54/56/58 at4ticks and follow-through51/53/55/57/59 at2ticks plus authored4tick recovery500..504. Casting, sleep and recoil are artistic reconstructions informed by the native body; they are not newly extracted complete ROM animations. Generated rear-left lunge57 was side-on and replaced with the correctly oriented rear-left recovery503. No body parts are drawn with Python.

The compact wyvern retains a long pointed green face and thin swept horn, blue bat wing arms/feet, gold-orange bands and green segmented curved tail. One enemy-color atlas with three anatomical hue masks: blue24..31, gold2..7 and green8..15. Four LUTs use native species17 CLUTs. Near-neutral highlights kept. No separate elemental sheets.

Atlas3840x3840,100 rectangles,384px cells,288PPU. Every complete sprite is aligned using native bounding boxes and retail registration. Source map stores native/authored IDs and weighted sequences. Batch0/1 have direction rows; batch2/3 have direction columns. Sleep height80% at the same anchor. Assets live only under `Resources/Reimagined/Monsters/HD/Univern`; lookup17 in `MonsterTurnSpriteView.Reimagined.cs` enables them through AssetMode. No original atlas, prefab, collider, AI or status changes.

Existing AnimateFade plays four authored collapse stages [recoil0,recoil1,sleep0,sleep2] for.5s, then16 native fade ticks. Classic defeat route remains unchanged. Tools `prepare_univern_hd.py`, `install_univern_hd.py`, `check_univern_hd.py`; source references/raw imagegen outputs/prompts/individuals/GIF/atlas/JSON/ZIP in `ArtExperiments/UnivernHD/FullSheet-v1/`. Validation scripts/results are in `Validation/UnivernHD/`. No gameplay Play mode or persisted settings are used; owner visual review in game remains.

Editor checks passed:896 weighted selections,56 action-directions,8 actual LateUpdate facings,4 mode switches,4 palettes, frog/species guards,31 defeat ticks and6 GPU renders.100 alpha/bounds and100 frame rectangles verified. Classic/HD GPU bounds[71,70,187,151]/[71,70,186,151],within1pixel after height1.025 calibration. Native visible alpha bottom100 vs retail pivot112 means.1875world units of hover: validation reads actual opaque pixels, because the HD rectangle includes transparent space down to pivot and its bounds.min.y therefore0 is correct. Compilation passed0errors. Import initially stopped at NoPlay guard while owner was playing; resumed after owner replied, without controlling gameplay/saves. Code index/Graphify updated;6 pre-existing JSON AST failures retain saved records.

## Viper HD — Redesigned

Species36 resolves through `MonsterTurnSpriteView.Reimagined.cs`; new assets live exclusively at `Resources/Reimagined/Monsters/HD/Viper*`. Original prefab/collider, Classic graphics, poison logic and exact egg pickup/drop state are retained. Egg carrying is gameplay state without a separate carried-item renderer; this change does not add one.

75imagegen body poses,8directions(5source angles+3mirrors),7states. Atlas3840x3072/384cells/288PPU,80runtime sprites with5valid duplicate padding cels. Art/references/raws/individual512pxPNG/JSON/GIF/ZIP/prompts are in `ArtExperiments/ViperHD/FullSheet-v1/`.

Reference authority is `.tools/extracted_assets/rom_monster_sprites/36_Viper.png/.json`, source bank23398400, and the existing species36 retail action definition. This is generated HD interpretation, not original HD extraction. Idle0–4/walk5–9/attack15–19 retain native weighted commands. Shared/partial coil36–40 and hold41–45 are reconstructed as complete charge/sleep poses, guided by complete per-direction idle anatomy and native local coil pose50. The technical reference is compressed vertically to express crouch intent; imagegen reconstructs anatomy and volume. This differs from current retail casting25's attack body: HD casting visibly coils, while gameplay poison/spell effects remain unchanged. Hit71–75 is reconstructed as complete recoil/view, replacing partial raw pieces. Source-map records exact source ticks/aliases.

HD defeated action stages recoil/attack stance/fold/coil over0.5s, then unchanged species36 AnimateFade performs16tick additive fade. The collapse is authored HD presentation, not an asserted exact original death clip. No premature renderer removal or inventory change was added.

Registration uses actual Classic retail128px cells/16px pivot/64PPU (raw local sheet96px). Complete anchors define recoil and reconstructed coils; coil height phases70/62/55/60percent and final width115percent keep the folded body grounded. Packing normalizes opaque bounds to reference dimensions.

Native palette families: emerald body9–14, red crest/fins5–8, cream/brown belly2–4; neutral whites unmasked. One3region mask and4LUTs use existing shader. Atlas/mask importRGBA32/max4096/mips/Trilinear, mask linear; LUTs sRGB/no mips/Bilinear. Technical tools: `tools/prepare_viper_hd.py`, `tools/install_viper_hd.py`, `tools/check_viper_hd.py`; Python crops/resizes/packs generated art and derives masks, no anatomy painted by Python.

Editor evidence in `Validation/ViperHD/` covers weighted playback,7states/8directions,modes/palettes/status/frog guards, animated defeat then fade and GPU renders. No Play mode or personal saves touched; owner in-game visual review remains.

## Visitante do arcade HD

See ArtExperiments/VisitorHD/FullSheet-v1/README.md for art and source evidence. SetupArcade attaches ArcadeVisitorArtView to arcade_visitor in both arcade rooms. It loads Town/Residents/ArcadeVisitor through AssetMode.Load only for Reimagined, retains the prefab model and restores renderer and humanoid states on Classic/disable. Locomotion follows the HD bank while selected. Original NPC ID, transform, interactions and colliders are retained.

21 poses, native nikotiti idle/walk sequences and timing. New owner-requested cat-ear cap and cheerful expression; no sword. No changes to the nikotiti assets used by Nico dad. Validation/VisitorHD/Validate.cs checks the isolated inactive prefab without Play/PlayerPrefs.

Validation passed: 296 weighted frame selections, four mode swaps, 21 frames/12 clips/four directions, RGBA32+mips, pivots/locomotion/idempotence and original renderer restoration. Offline 21 alpha/bounds and native clip/hash preservation passed. Compile zero errors; Console zero errors with one unrelated pre-existing UAC0005 warning in PipelineDisconnectedResponseTests.cs. Isolated inactive prefab only; no gameplay/Play/saves.

## Vivian Redesigned sprites

HD field art uses `vivian` through AssetMode.Load and the existing retail resident player, only in Reimagined. Classic PNG/JSON are unchanged.

Source: `{'slot': 12, 'act_symbol': 'F_act_vivian', 'initializer_file_offset': '0x4f334', 'tables': ['0x800d6f74', '0x800d6f7c'], 'clut_offset': 0, 'packages': [6, 1]}`. 36 authored poses, 12 native clips, 4 directions. Native frame IDs/ticks/loops preserved. 432px padded cells, 6x pixels-per-unit and transformed pivot maintain the original foot anchor.

Art, raw sources, individual frames, alignment, hashes and previews: `ArtExperiments/VivianHD/FullSheet-v1`. Isolated Editor checks: `Validation/VivianHD`. No gameplay/PlayerPrefs used. Final validation results are recorded there. Swimming costumes and portraits use their existing separate resources.

### Validation — 2026-11-30

Import passed; 384 weighted selections,4 mode switches,2 legacy guards, actual ApplyBank/idempotence, 8 GPU renders (max bounds error 2px), alpha/atlas/source hashes/ZIP passed. Nico/Selfi/Patty regression passed. Compile and current Console:0errors/0warnings. No Play Mode or saved game validation.


### Idle FootTap-v2 — 2026-11-30
Only one boot moves; upperbody/hair/arms/dress/supportingfoot are identical pixels. Newframes36..38 use imagegen boot source on rest18/front23/profile28/back; original36HDframes remain unchanged.39framecount/atlas3456x2160/pivot/PPU; idle now two short toe taps in2.5s cycle. Other11clips/Classic unchanged. tools/install_vivian_foot_tap.py (--check), raw/backups/GIF/validation inArtExperiments/VivianHD/FootTap-v2. Installer/checkers retainv2. Editor39frames/384weighted/4modes/2guards/ApplyBank passed; offline36oldframes andnochangesoutsideboot/ClassicSHApassed. Compile0errors,currentConsole0errors/1preexistingwarning; noPlay/saves. Previousv1GPUboundsresults describeunchangedoldframes only, notv2idle.


### Grounded walking and outdoor scene — 2026-12-01

Supersedes the original walking cels in FullSheet-v1. Fifteen poses3..17 redrawn with built-in imagegen and registered at a fixed visible sole/consistent size. Four front/back contacts refined to alternate feet clearly. Other24cels, FootTap idle, clips/ticks and Classic preserved. Sources/prompts/backups/GIF in ArtExperiments/VivianHD/WalkGrounded-v3; installer tools/install_vivian_grounded_walk.py. Editor32walk selections/4style swaps/32GPU phases have0px sole drift; general384weighted/actual ApplyBank checks also passed. The old Classic-vs-HD silhouette report now differs up to21px because the new walk body scale matches the existing HD idle, rather than the previously oversized walking poses; it is not the acceptance criterion for this correction.

Owner screenshot then exposed a separate world placement error: PlayVivianWalkScene/VivianWalkTogether/Ghosh arrival/return used the player's TownActorFootOffset(.55) for NPCs. VivianWalkGroundPosition uses TownTerrainHeight, NPCoffset0, Koh offset.55. Existing interpolation and scene progression remain unchanged. TownStories selects existing HD Vivian_variant0/1 and maps expression3 to accepted HD VivianRetail_variant2; Classic original expression3 remains intact. HD blink durations match the available3/4files. Validation/VivianHD/WalkGrounded/Scene.cs covers this placement and portrait selection independently of the sprite-local tests.


Final scene validation:32XZsamples over terrain0/.25/.5 confirmNPCoffset0 andKoh+.55;12portraitroutes/6000ticks/35distinctfiles,17HDdecodes1254x1254 and18Classicdecodes<=128, plus1actualPlayStoryWalk endpoint/enabled-state probe passed. Validation/VivianHD/WalkGrounded/scene-result.json. These are isolated EditMode checks; noownerPlay/saves. Graphify30236nodes/88526edges.

## Volcano HD Redesigned
Fonte: banco0x15a4800,espécie28,96px/origem37,53;tools/build_retail_monster_actions.py ActionSet0/5/30/50/25,magic_body15.
Arte autoral imagegen guiada pela extração:75poses/80retângulos/7estados8direções,atlas3840x3072/288PPU. Cinco vistas+3espelhos,escala/âncora nativa preservadas. Idle e sono estáticos como original;walk8intervalos4ticks;pesos ataque/magia preservados. EspeciaisHD reconstruídos.
Casco laranja1..6 e azul12..15 em máscaras separadas/4LUTs nativas. Placas neutras8..11 econtorno preto preservados;segmentaçãoRGB artística em highlights. Classic/IA/obstáculos/colisores/combate/SFX/fade16ticks mantidos.
Lookup28 MonsterTurnSpriteView.Reimagined.cs;Resources/Reimagined/Monsters/HD/Volcano*;tools/install_volcano_hd.py/check_volcano_hd.py;ArtExperiments/VolcanoHD/FullSheet-v1;Validation/VolcanoHD. Validação concluída2026-11-30:import3840x3072/12mips,896weighted/56actions/8LateUpdate/4modos/4paletas/6GPU/16fade passaram. Classic-HD<=1px eâncora idêntica. Offline75alpha/80rects/272entries/pesos/hashes/ZIPCRC passaram;compile eConsole atuais0erros0warnings. SemPlay/saves. Revisão visual em partida pelo usuário.
Normalização usa maior componente laranja lateral para excluir bico/olhos;calibração de altura+2%pelo GPU.

## Weadog HD no Redesigned
Fonte extraída: espécie34, banco0x1625800,96px/origem45,68;tools/build_retail_monster_actions.py ActionSet Weadog0/5/15/40/10.
Arte imagegen autoral guiada pelos sprites originais;75poses/7estados/8direções (5vistas+3espelhos),atlas3840x3072/80retângulos/288PPU. Banco original traseira→frente remapeado4-d para folhaHD frente→traseira. Pesos positivos nativos preservados;comandos de duração0atualizam partes sem intervalo visível.
Caminhada,ataque,magia,sono,recuo e derrota HD;poses especiais reconstruídas. Uma máscara mauve/4LUTs nativas (enemy/fire/water/wind);dentes/garras neutros preservados. MáscaraRGB aproximação artística;sem nova paleta inventada. Ataque físico+drenoMP,IA,colisores,Classic e fade16ticks preservados.
Arquivos: tools/install_weadog_hd.py,tools/check_weadog_hd.py;MonsterTurnSpriteView.Reimagined.cs lookup34;Resources/Reimagined/Monsters/HD/Weadog*;ArtExperiments/WeadogHD/FullSheet-v1;Validation/WeadogHD.
Validação concluída2026-11-30:import3840x3072/12mips;896seleções ponderadas,56ações/direções,8LateUpdate,4modos,4paletas,6GPU e16fade passaram. Classic-HD<=1pixel;âncora original preservada. Offline75alpha/80rects/256entradas/pesos/hashes/ZIPCRC passaram. Compilação eConsole atuais0erros/0warnings. Sem controlar Play nem gravar saves;revisão visual na partida pelo usuário.
Normalização mede30%superior da cabeça para excluir braços estendidos;largura+1,5%calibrada por GPU.

## Weedy Redesigned sprites

Authored imagegen HD field art based on original bank `wedy` and Accepted portrait; original proportions, facings, costume and identity retained. Original source: `{'slot': 5, 'act_symbol': 'F_act_wedy', 'initializer_file_offset': '0x4fed8', 'tables': ['0x800d72fc', '0x800d7304']}`.

45frames /12nativeclips /4directions. Native frame IDs, weighted ticks and loops unchanged.432px padded cells,scale6x and transformed native pivot/ground anchor. AssetMode.Load selects HD only under Reimagined/Town/Residents/Retail. Classic files and portraits unchanged. This covers the retail field bank; separate pre-rendered prologue stills are outside this sheet.

Art/raw sources/individual frames/GIF/ZIP and alignment: ArtExperiments/WeedyHD/FullSheet-v1. Reproduce tools/install_family_hd.py and check_family_hd.py. Isolated Editor scripts Validation/WeedyHD (noPlay/PlayerPrefs).

### Validation2026-11-30

Import passed; 384weighted selections/4mode changes/2legacy guards/actualApplyBank andidempotence;8GPU renders,maxbounds error2px. Offlinealpha/atlas/hash/ZIPCRC passed. Compile/currentConsole0errors0warnings. NoPlay/PlayerPrefs.

## Wreath Redesigned sprites

Authored imagegen HD field art based on original bank `rees` and Accepted portrait; original proportions, facings, costume and identity retained. Original source: `{'slot': 4, 'act_symbol': 'F_act_rees', 'initializer_file_offset': '0x49e8c', 'tables': ['0x800d600c', '0x800d6014']}`.

24frames /12nativeclips /8directions. Native frame IDs, weighted ticks and loops unchanged.432px padded cells,scale6x and transformed native pivot/ground anchor. AssetMode.Load selects HD only under Reimagined/Town/Residents/Retail. Classic files and portraits unchanged. This covers the retail field bank; separate pre-rendered prologue stills are outside this sheet.

Art/raw sources/individual frames/GIF/ZIP and alignment: ArtExperiments/WreathHD/FullSheet-v1. Reproduce tools/install_family_hd.py and check_family_hd.py. Isolated Editor scripts Validation/WreathHD (noPlay/PlayerPrefs).

### Validation2026-11-30

Import passed; 768weighted selections/4mode changes/2legacy guards/actualApplyBank andidempotence;16GPU renders,maxbounds error2px. Offlinealpha/atlas/hash/ZIPCRC passed. Compile/currentConsole0errors0warnings. NoPlay/PlayerPrefs.

## YoungKoh HD

8authored poses based on the extracted TOWN.BIN prologue bank (register/tables:0x4f134;0x800d6e90/6e98). Native96px cels, repeated side-facing pointers preserved;12clips/4directions/ticks/loops unchanged. No front/back art invented.

Resources/Reimagined/Town/Residents/Prologue/YoungKoh.png/json loaded through TownCharacterSpriteView.TryCreateRetailPrologueChild and AssetMode.Load. RetailTownResidentSpriteView special-cases this path for mode reload while retaining renderer/clip/time/material/PPU.432px padded cells,4x PPU multiplier (192PPU when original48), transformed pivot and grounding preserve native placement. Classic and adult Koh/Nico untouched.

Art/raw/frames/GIF/ZIP/hashes:ArtExperiments/YoungKohHD/FullSheet-v1. Install/check tools/install_prologue_children_hd.py/check_prologue_children_hd.py. Editor-only validation:Validation/YoungKohHD, including actual TownCharacterSpriteView route and prefab PPU; noPlay/PlayerPrefs.

### Validation2026-11-30

Import/384weighted/4modechanges/2legacyguards/actualTownCharacterroute+prefabPPU+idempotence passed.8GPUrenders,maxbounds error2px. Offlinealpha/atlas/nativeclips/hash/ZIPCRC passed. Nico regression passed. Compile/currentConsole0errors0warnings. NoPlay/PlayerPrefs; full prologue gameplay not driven.

## YoungNico HD

13authored poses based on the extracted TOWN.BIN prologue bank (register/tables:0x4eecc;0x800d6df8/6e00). Native96px cels, repeated side-facing pointers preserved;12clips/4directions/ticks/loops unchanged. No front/back art invented.

Resources/Reimagined/Town/Residents/Prologue/YoungNico.png/json loaded through TownCharacterSpriteView.TryCreateRetailPrologueChild and AssetMode.Load. RetailTownResidentSpriteView special-cases this path for mode reload while retaining renderer/clip/time/material/PPU.432px padded cells,4x PPU multiplier (192PPU when original48), transformed pivot and grounding preserve native placement. Classic and adult Koh/Nico untouched.

Art/raw/frames/GIF/ZIP/hashes:ArtExperiments/YoungNicoHD/FullSheet-v1. Install/check tools/install_prologue_children_hd.py/check_prologue_children_hd.py. Editor-only validation:Validation/YoungNicoHD, including actual TownCharacterSpriteView route and prefab PPU; noPlay/PlayerPrefs.

### Validation2026-11-30

Import/384weighted/4modechanges/2legacyguards/actualTownCharacterroute+prefabPPU+idempotence passed.8GPUrenders,maxbounds error1px. Offlinealpha/atlas/nativeclips/hash/ZIPCRC passed. Nico regression passed. Compile/currentConsole0errors0warnings. NoPlay/PlayerPrefs; full prologue gameplay not driven.

## Zu HD — Redesigned

Species38 (0x26). Original `.tools/extracted_assets/rom_monster_sprites/38_Zu.png/.json`,96pxsourcecells,origin26/40,bank23574528,121omittedsharedparts. Retaildefinition `tools/build_retail_monster_actions.py`: Zu0/5/(15)/30/10.75complete HDposes:25idle/hover,15attack,10authoredcasting,15authoredsleep/slump,10authoredrecoil. Idle/walk retainnative timing; nativeattack25/29/etc aliases directionidle, otherthreeattackposes preserveframes/ticks. Cast/sleep/recoil reconstructcompletebody because sourcecommands include missing/sharedparts. These are artistic reconstructions,not newcompleteROMextractions.

5sourceviews+3mirrors,8directions,7actions. Batch0directionrows; otherbatches transposecolumns. Rear-leftattackface incorrectly generated side-on: curatedcorrectrearcastingposes replace38/39/40. Bluehead,goldmane,redtinyeyes,creamwingtips andthinblue/goldtufttail retained. Nativepaletteramps blue11..15,gold8..10,eyes6..7,neutralcream1..5. Mask+fourLUTs fromoneenemyart. Atlas3840x3072/384cells/288PPU,80rectangles(75poses+5unusedpadding),only `Resources/Reimagined/Monsters/HD/Zu`, selectedvia species38 in `MonsterTurnSpriteView.Reimagined.cs`/AssetMode.

Existing AnimateFade calls BeginDefeat, so HDdefeatedsequence has4distinctcuratedstages [recoil0,recoil1,slump0,slump2],.5seconds,then16nativefade ticks.31tickEditorvalidation assertsall4frames,HDthroughout,noearlyfade,brightness.25. Classic/prefab/collider/paralysisAI/movement/status unchanged.

Editor validation `Validation/ZuHD`:896weighted/56action-directions/8LateUpdate/4modes/4palettes/frog-speciesguards,31defeatticks,6GPUrenderspassed. Native anchorvalidation readsClassicfirstcell alpha bottom113 vs pivot112; floatingtail extends1nativepixelbelowpivot. Genericground-foot assertion was inappropriate and replacedbyactualnativeanchorcomparison. Classic/HD bounds[91,38,167,121]/[92,39,166,120],within1pixel. Compile0errors/warnings. NoPlay/persistedsettings; ownervisualreviewingameremains.

Tools `prepare_zu_hd.py`, `install_zu_hd.py`, `check_zu_hd.py`; raw/reference/prompts/75individualPNGs/GIF/atlasJSON/ZIPin `ArtExperiments/ZuHD/FullSheet-v1`. Codeindex/Graphifyupdated; sixexistingJSONASTfailuresretained.
