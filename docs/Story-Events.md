# Story events

This document records how the town and tower story scenes are staged in the Unity port: what was extracted from the NTSC-U disc, what is an adaptation, and what remains unverified. It is grouped by story arc: prologue and birth, Nico, Cherrl and Nadia, Beldo, Okami, restaurant, gifts and staging. Offsets without a file name refer to `TOWN.BIN`; `SLUS` offsets refer to `SLUS_006.14`.

## Prologue and birth

### Birth scene: quilt and infant cry

Wreath's resting sprite carries a foreground quilt layer on the same billboard, covering chest to feet and leaving her face visible. The newborn sprite is separate and unchanged. The quilt is the first-house bed texture (page 22 / CLUT 29056) cropped at x20..64/y64..96 to omit the pillow, reproduced by `tools/extract_birth_blanket.py`. It adapts the original bed cloth to the sprite renderer; a native blanket object has not been established.

`tools/extract_prologue_baby_cry.py` reads the authenticated disc's `TOWN.BIN` and exports `Resources/Sfx/Prologue/BabyCry.wav` (2.806 s, mono, 44.1 kHz source PCM). The birth dialogue has bytecode `1E 00 07` at 0x42782E: `script_sound_command` calls `SD_Call(0x700)` immediately before "Whaaaa, whaaaa." Opening bank 13 (header/body 0x3D6000/0x3D7000) holds tone/sample 0x700 with two consecutive harmonic vocal cries. The descriptor-to-bank mapping is established, but an explicit bank-13 load in the birth script was not recovered, so bank choice also rests on listening to candidate samples. Playback uses the existing SFX decoder (ADPCM, note/pitch, VAB volume) with a short release, not full SPU ADSR. Extraction provenance is in `.tools/extracted_assets/reimagined_pipeline/PrologueChildren/BabyCry-source.json`.

The existing `_prologueBabyCry` field resolves the clip through AssetMode when unassigned. `EnterPrologueHome` preloads it; `SetPrologue(Birth)` plays it once through `PlayRetailClip` at gain 0.85, respecting effects volume.

Open: live audio playback was not verified (the Editor keeps reference SFX in Loading outside Play mode).

### Young Nico and Young Koh

The prologue children use field sprites assembled from the disc by `tools/extract_prologue_children.py --install`, which reads the executable descriptor table, rebuilds resource 06 and 03 VRAM writes, and decodes the native `TOWN.BIN` command chains, CLUTs, texture coordinates, offsets, timing and loop controls.

| Character | register_person call offset | State tables | Unique frames |
|---|---|---|---|
| Young Nico, slot 11 | 0x4EECC | 0x800D6DF8 / 0x800D6E00 | 13 |
| Young Koh, slot 1 | 0x4F134 | 0x800D6E90 / 0x800D6E98 | 8 |

Each bank keeps twelve native clips, including an eight-entry timed walk cycle. Repeated side-view direction pointers stay repeated; front/back poses are not invented. Per-frame source commands and package hashes are in each JSON; full extraction and cycle previews are in `.tools/extracted_assets/reimagined_pipeline/PrologueChildren`.

`TownCharacterSpriteView` selects the native bank before checking the old community sheet dimensions and rectangles, and wires `RetailTownResidentSpriteView` into the existing locomotion path. The arcade's child banks remain separate. Prologue scaling measures opaque body height so atlas padding does not shrink a child. Both art modes load the extraction through the existing AssetMode loader. Textures use Unity's TextureImporter API (native size, point filtering, uncompressed RGBA, transparency, no mipmaps).

### Prologue presentation fixes

- Opening angel: the source sheet has nonzero glow alpha at cell edges (up to 147/255 at the top), so the rectangular aura cut was in the asset. A cached GPU pass using `Resources/Shaders/OpeningAngelAura` feathers translucent light near each of the ten frame boundaries and keeps opaque body, feather and halo pixels. Classic bypasses the pass. The render target is restored after the blit, reused across frames, rebuilt after a source change or device loss, and released with the presentation. ImageGen padding experiments were rejected after alpha inspection.
- Sky: the former 36 rectangles are now a bilinear 512-sample gradient; procedural clouds go from 128 to 512 px. Both textures are generated once per angel presentation and released on exit.
- Naming row: explicit font metrics, vertically centered text, padding, minimum height 42 px (45 px with the current font). The right-aligned Confirm button measures its translated text and reserves at least 140 px; the input stays separate. Text styles are cached.
- Aunt portrait: during prologue Aunt lines Reimagined requests `Portraits/Dialogue/Aunt_variant2_frame0.png`; Classic uses the original route. Outside the prologue nothing changes.

Validation found all four edges of all ten angel frames at alpha zero and 308,999 opaque artwork pixels preserved.

## Nico

### Story route

The route follows the day-by-day order from the town-event reference and keeps the original completion flag `Ft_niko_love` (5230).

| Day | Trigger | Result |
| --- | --- | --- |
| 0 | Talk to Nico's father at her house | Nico enters, walks forward, introduces her culture theme. |
| 1 | Donate 1,000 G at the town lake | First fountain donation. |
| 2 | Nico's wake-up visit, then donate again | Fountain funded and built. |
| 3 | Talk to Nico at the fountain | Fountain conversation. |
| 7-12 | After Selfi gives the egg, speak to Nico at home | Step 6 and all five Step 7 conversations. |
| 13 | Speak to Chero at the fountain | Ask Chero to play, choose **Help him** with Ghosh, then **The music was beautiful**. |
| 14 | Nico's wake-up visit and Ghosh at her door | Nico invites Koh inside. |
| 15-16 | Speak to Nico at home | Steps 10 and 11. |
| 17 | Enter Nico's house | Final conversation and route completion. |

Nico's eight original portrait variants are in `StreamingAssets/Media/Portraits/Dialogue`; their four-frame expressions animate during Nico story dialogue.

Dialogue is decoded directly from the US `TOWN.BIN` Shift-JIS script data, not paraphrased. English keeps retail wording and page breaks.

| Retail offset | Route use |
| --- | --- |
| 0x418DE3 | Culture speech and the recurring "step above" line. |
| 0x418F7D-0x41915B | Selfi conversation and follow-ups. |
| 0x4191B9-0x41960B | Donation, ambition and collecting-donations pages. |
| 0x419B6C-0x419BE7 | Nico's offer to help. |
| 0x4189C5-0x418D6C | Cello and culture pages before the final scene. |
| 0x41AF13-0x41AFF0 | Final confession. |

### Fountain donation rules and staging

Staging source: 0x2CF800-0x2D05FB. Talk to Nico in the central square, answer **Sure, I will**, then choose 0, 1, 100 or 1,000 G. Collection stays available during both donation stages, including repeat conversations on the same day.

- A positive donation debits Koh's gold and adds `2 * donation + 1` to the collection (Koh plus Ghosh's competing contribution). The fountain needs a total of 3,000; reaching it schedules construction while Koh is away.
- Insufficient funds reopen the amount choice without charging gold. Zero uses the existing refusal ("stupid to expect better"). Invalid amounts are rejected.
- After a paid donation the town music fades (31 frames), Ghosh's theme starts, Ghosh walks in, matches the donation plus 1 G, walks away, and town music returns. Nico's reaction alternates between "he called me Lady" and "so cultured". Dialogue and rules cite 0x2CFB8A and 0x2D220D.
- Ghosh's donation and completed-fountain appearances wait for `PlayStoryWalk` before opening dialogue. His theme starts with the dialogue, stays through the exchange (including departure), and Town music returns after he leaves. Cancellation dismisses the temporary guest. Selfi's proximity music does not override the exchange; Chero's proximity updater runs only outside Ghosh's override.
- Ghosh walks the north side of the fountain on arrival and exit rather than crossing the basin. `NicoFountainStaging` uses four points at 3 tiles/s; exit is eight tiles right of the meeting point. The path is adapted to captured geometry x60..66/z69..74, not an extracted route. `Pure.cs` checked 808 samples outside the basin core; this is not a visual check of the whole mesh.
- Chero keeps the original progression after Nico's culture talks. At the introduction stage on a new day, approaching the square starts his entrance walk and travelling-cellist introduction. A saved arrival marker prevents replaying the entrance; ordinary interaction can resume the dialogue. The Ghosh confrontation uses the same sequencing and restores town music when Ghosh leaves. Chero's original `serohiki` bank is used.
- Robustness: outdoor donation routing accepts both `nico` and `nico_fountain`. Waiting-stage saves without a built or pending fountain can contribute again if unfunded; funded saves restore the pending construction flag. Ghosh departure is guarded against duplicate starts, collision cells refresh after arrival, and a scene version stops a completed walk from opening stale dialogue after a scene change.

The street approach offsets and travel duration are presentation choices.

### Fountain construction and residents

The extracted Monsbaiya mesh `Town/Retail/Construction/fountain.bytes` supplies the raised floor, fountain, benches and obstacles. It has a MeshCollider, and the same faces feed Koh's controller collision. Faces are indexed by cell; surfaces up to 1.01 units define floor, higher ones define obstacles. This replaced the solid rectangle that blocked part of the square. Collisions are released when the town is rebuilt or the mesh unloads.

Reaching the 3,000 G target writes `town.construction.fountain.pending`. On return from the tower, `ApplyPendingConstruction` sets `town.construction.fountain` and the town builds the original project. Nico, Ghosh and Chero appear at their story stages with vertical position following the raised floor. Wookie keeps its existing spot beside the square, unscaled, above the captured geometry.

`FountainResidentTalk` connects seven square residents to normal dialogue windows, without inheriting the restaurant customer's line. Source: 0x2CE000-0x2CF218. Commands `57 <speaker>` identify narder (61), kiku (60), obasan (45), oyaji (62), der (44), nouhuko (31) and ran (64); earlier provisional three-alias banks were corrected to these IDs, and existing instance IDs were kept. Content: children's songs, controls explained with current bindings instead of PSX symbols, farming, T-shirts, comments about the tamer, and the resident's lines on floors 10, 15 and 20. English comes from the disc with width and apostrophe normalization.

Open: the three-fan group staging in the same script block is not implemented. Full main-scene appearance of the fountain was not inspected.

### Follow-ups tied to Nico, Chero and Fon

`SpawnStoryResident` aliases used to answer "come back another day" (`StoryActors.cs:90`) whenever `TryTownStory` did not handle the stage.

- `NicoStory` now serves the fountain Nico for the opinion on Chero and, after reconciliation, keeps her final line (0x2D372C).
- Chero keeps the repeated thanks (0x2D3817) and the introduction if the scene has not happened. The second thanks page (0x2D33E3-0x2D348A, before Nico's apology) is restored.
- `patty_ghosh` uses the seated conversation 0x56D519-0x56D695 with two replies; meal reaction and payment are unchanged. Other aliases were not replaced wholesale.
- `Construction` handles `construction_fon`/`carpenter_fon` after the theater is built: a request for help with comedy, with lines from `Theater.cs` (0x4B6F46 onward). Accepting loads the theater and continues the existing invitation and instructions. The link between locations is an adaptation, not a native script claim; the initial thanks at the theater door stays. Lives in a new partial `EventFollowups`.

## Cherrl and Nadia

### Cherrl walk before the Healing Herb

Source: `TOWN.BIN` NTSC-U, full-width Shift-JIS normalized to Unicode; no new English dialogue.

- 0x660FBF-0x661226: invitation to hold hands and walk, acceptance and refusal.
- 0x67B000-0x67B54B: outdoor walk. Koh and Cherrl walk together; Cherrl uses portrait 2 at the boyfriends-or-siblings choice, and Ghosh approaches before speaking. Cherrl uses portrait 1 defending Koh, receives actor command 0D:16 and faints. Ghosh says "I didn't do anything!", leaves, and Koh carries her to the clinic.
- Script destinations (divided by 32): Koh (108,42.75) to (104,42.75); Cherrl (107.5,43.5) to (104.5,43.5); Ghosh (101.75,43), exit (90,43); Koh's carry (32,42.75) to (32,39).
- 0x5A078E: Hush's evaluation line after arrival. Herb delivery is unavailable until this event is done.
- 0x66122A-0x6615FD: Cherrl's apology and Nadia's explanation on the later house visit.
- Sprite banks, already extracted from native Cherrl records: `cheril_window` for the walk, `cheril_recovery` for fall and recovery. High-resolution portraits are unchanged.

The adapter keeps the extracted route, cast, text and expressions. Interpolation durations are not PS1 measurements. Ghosh's approach reuses the exit position recorded in the script; his actor-creation start point was not resolved separately.

Progress: `town.story.cherrl.walkHospital` is saved only after arriving at the clinic. Old saves at phase 5 without the event and without the herb delivered return to phase 4; saves with the cure already delivered do not. Herb confirmation also checks phase and walk completion to block early delivery.

Open: the house to town to clinic transitions need visual confirmation in the main project. The carry reuses native Koh frames for holding an actor; their exact match to the script's special commands is unconfirmed.

### Nadia in Cherrl's house

Nadia uses the native `nerdia` bank: F_act_nerdia 88 maps to actor/interlocutor 26 (0x1A); the extracted bank includes directions and the original walk. The house creates one Nadia with her own interaction. The mother's lines in Cherrl events select the Nadia instance rather than renaming the daughter's sprite; the old fallback remains for contexts without the mother loaded. The `nadia` identifier and catalog avoid random position search.

Lines: welcome 0x65F0D2; request to look after Cherrl 0x65FFFF-0x66048C (uses the existing sequence when the stage is available); comment after the walk/faint 0x66157E. Nadia has no original portrait in the portrait table and does not inherit Cherrl's. Placement is cell (20,16), floor zero, clear of furniture and the entrance; this is not confirmed as the PS1 event coordinate.

## Beldo

### Homecoming

After the tower-return flow transfers Beldo's victory rewards, the ordinary wake-up scene is replaced by a rainy homecoming: Koh's house in the rain, the guests waiting inside, Koh walking in, a reunion dialogue, then the full-screen credits movie before control returns in the house. Interact or the on-screen prompt advances dialogue; gameplay and menus are blocked throughout.

Cast (14): Wreath, Weedy, Nico, Fur, Selfi, Patty, Vivian, Mia, Cherrl, Ghosh, Jorda, Aunt, Grandpa, Kewne, using existing prefabs and resident sprite banks. The dialogue is written for this implementation, not a recovered retail script. All seven heroines attend regardless of romance progress; quest states are unchanged. The cast uses each of the three home upgrades' real floor and furniture data, stays in the living area away from the bedroom and walls, and leaves an aisle for Koh's entrance. Ordinary residents are hidden and restored afterward. Rain ambience respects SFX volume and is removed with the temporary cast on completion or controller disable.

State: `tower.beldo_defeated` without `tower.beldo_homecoming_seen` marks the scene pending. New victories start it immediately. Loading a town save with Beldo defeated resumes it from the start without regranting rewards. Completion (credits finished or skipped) sets `tower.beldo_homecoming_seen` and saves the home state. Interrupted sequences stay pending. The Beldo duel, Kewne rescue strike and rewards are unchanged.

Validation: six EditMode tests passed (all 14 actors fit each home with a clear aisle; dialogue waits for fades; saved victory/seen states gate resumption; cleanup restores residents and Koh). A full playthrough from combat victory to saved completion has not been run.

### Credits playback

`TowerGameController.BeldoCredits.cs` plays `StreamingAssets/Media/Ending/Credits.mp4` with the existing cinematic audio routing, music-volume preference and aspect-preserving presentation. Hold Cancel (Q by default) for two seconds or click **Skip credits** to finish; a Cancel held on entry must be released first. Gameplay stays blocked while preparing and playing. Completion, skip, preparation timeout and decoder errors release the video and texture and return through the same completion path; controller disable also stops playback.

The recovered `STAFROLL.STR` contains XA audio only. `tools/build_credits_video.py` builds a 640x480 H.264/AAC movie (252.267 s) from that audio, the recovered credits text, the original Koh/Kewne animation and the seven heroine portraits. Layout and timing are a reconstruction, not a frame-accurate retail recording. Rebuild with `--ffmpeg` and `--ffprobe` paths; no extra Python packages.

Open: three credits tests were added to the homecoming suite but have not run (connected Editor unavailable; a batch launch exited with `No valid Unity Editor license found`). The six-test result above predates them.

### Video and cutscene input

Upstream commit d180f0f9 added `TowerGameController.VideoInput.cs`: a double tap (touch) or double click (mouse) within 0.35 s skips the title opening clip, the current prologue film (a new `_prologueFilmSkipRequested` flag ends only that film and continues to the next phase), the credits, and the title ascent. AZDR differs by design:

| Path | Keyboard (AZDR) | Controller | Touch / mouse |
| --- | --- | --- | --- |
| Title opening clip | Enter, Interact (E) or Cancel (Q) skips the clip; a second Enter or Interact skips the ascent | none: Interact and Cancel are keyboard-only bindings | not applicable |
| Prologue films | hold Cancel (Q) 2 s skips the whole prologue (`SkipPrologue`, which releases the film); other keys are ignored | none | not applicable |
| Credits | hold Cancel (Q) 2 s or click **Skip credits**; a Cancel held on entry must be released first | none | the button takes a mouse click or a tap |
| Floor 40 Beldo scenes (Introduction, Rescue, Victory) | hold Cancel (Q) 2 s fast-forwards to the next choice or the end; the choice is never skipped; a Cancel held on entry must be released first | none | not applicable |

Dispositions: touch double-tap and the mobile-overlay hit test are not applicable because AZDR has no touch layer (TASK-040.01, TASK-041). Mouse double-click skip and per-film skip are not ported: they would add a second skip model next to the hold-Cancel one. Controller input does not exist in AZDR, so there is nothing to reconcile.

WebGL evidence (dev export built from 4edb236b, TASK-040.03 screenshots under `docs/validation/TASK-040.03`): Enter during the opening clip jumps to the title ascent; a second Enter shows the menu; New Game starts the prologue; movement and Enter during BirthFilm leave the film playing; holding Q for about 2 s ends the film and prologue, and a second hold finishes the wake-up scene, after which S moves Koh through town (z 57.0 to 61.3). Credits were reached with a throwaway harness command (not committed) that runs the real `PlayBeldoCredits` coroutine from town: S during playback left Koh at cell 64,43, holding Q for about 2 s ended the credits, and S then moved Koh (z 43.0 to 47.3). The Reunion-to-credits transition was not driven, and the **Skip credits** button label is clipped ("kip credit") in the narrow headless viewport; the button itself was not clicked.

### Confrontation staging (floor 40)

Kewne's approach (`TowerGameController.BeldoKewneApproach.cs`) follows the retail confrontation script at DUNGEON.BIN file 0x135CDC0. Before the first page the script calls `create_scripted_encounter_object` (0x80173140), which spawns a scripted Kewne one tile left of and seven tiles behind Koh, then waits until its action reaches 4 (`is_beldo_large_mode`). After "...a part of me!" it calls `advance_beldo_large_mode` (0x8016F3C4) and starts Beldo's fusion pose. Kewne's motion is `advance_linked_actor_motion_script` (callback 0x80171D74), phases 0 to 7: wait 31 frames, fly 7 tiles forward in 56, pause 31, look at Koh and back (30), fly 2 more tiles in 16 (during the first page), then on the fusion change pose, dart a quarter tile for 8 frames, spawn the absorption effects on Beldo at frame 3 and vanish at frame 8. Kewne has no text page here. Approximations: his phase 6 pose (frame table 0x80173DAC) uses the attack pose, and the retail rotating and pulsing sprites on Beldo use the magic effect.

Once absorbed, Kewne cannot be summoned, stored or sent home until the fight ends; a summoned Kewne goes into the bag. The planted sword uses `Resources/Reimagined/Tower/Retail/Beldo/SwordPlanted.png` in Redesigned mode (retail pose 647 in Classic), at the retail world height and buried pivot. Koh's lines after the duel and in the homecoming show the Redesigned `Koh_variant0` portrait; Classic has none. The floor egg binds the same ground icon as every floor egg.

Origin: ported from upstream d180f0f9 (GitHub issue #9, TASK-040.02), including its hold-Cancel fast-forward (TASK-040.06).

Hold-Cancel fast-forward: holding Cancel (Q by default) for 2 s (`KewneSkipHoldSeconds`) during the Introduction, Rescue or Victory scene sets `_beldoSkipping`. The floor 31 apparition and the Kewne reunion are not skippable. While it is set, `BeldoWait` returns at once, pages advance without a press or the voice finishing, picture changes are instant, voices and sound effects are muted, and the time-based loops (player approach, sword strike, Kewne flight and absorption) end on the next frame. Every script step still runs, so the seal, the absorbed-Kewne lock, music, flags, the rewards and the Forgive and Never outcomes go through the same code as watching. The choice always waits: reaching it clears the skip, and a Cancel held when the choice opens does nothing; the ending after the choice needs a new hold. A Cancel already held when a scene opens must be released first (`BeldoSkipHold`, `Assets/AzureDreams/Scripts/BeldoSkipHold.cs`). The shared skip prompt shows during skippable scenes and fills as the hold progresses.

### Beldo portraits

`tools/extract_beldo_portraits.py` writes `Assets/StreamingAssets/Media/Portraits/Dialogue/Beldo_variant0_frame0.png`, `Beldo_variant1_frame0.png`, `Beldo_variant2_frame0.png`. NTSC-U provenance:

- Interlocutor 0x11, table index 13 at `SLUS` 0x8006B1EC.
- Variant table 0x8006B0C8: three 8-byte records, before Guy's table at 0x8006B0E0.
- Animations 0x80074050, 0x80074060, 0x80074040: one two-tick frame each, with a final control pointing to itself.
- Package 0x80080EF8, LBA 0x2BCD, three sectors; `TOWN.BIN` offset 0xFE4000. Two compressed images load into the original VRAM regions; palettes come from shared original resources.
- Beldo's names and frames were not in AdResourcesDumper's fixed list of 15 interlocutors, though he is in the original table.

The extractor verifies the authenticated `TOWN.BIN` and `SLUS` hashes, validates every VRAM access, and builds the montage with original palettes, flips and part order. Metadata: `Assets/AzureDreams/Data/Extracted/BeldoPortraits/manifest.json`. Reimagined files are untouched. Open: dialogue was not changed, and no rule picks a variant per line yet.

## Okami: Blue Cape, mourning and bar reopening

Requested progression:

1. Handing over the Blue Cape consumes it, marks the original objective and starts `Silent`. Okami says only `...`, including on repeat talks the same visit or day. The original delivery lines about the warrior's death are not shown.
2. On the next effective tower return, `Silent` becomes `Closed`. Only Okami is staged in the bar; serialized residents and the ambient bartender are filtered out. Vivian does not appear.
3. The sad conversation uses 0x6A6BE8-0x6A74C9: a call to lift her head, adventurer/loneliness look, choices about the closed bar or her sadness, her reaction, and the decision to reopen. Afterward she repeats only "I've got some work to do. I've got to get this bar open for business, right?" The conversation does not advance the phase.
4. On the following tower return, `Closed` becomes `Reopened`, the Vivian route moves to step 3 and the normal cast returns. Vivian can be introduced that same day.
5. Okami's reopening welcome (0x6A7620-0x6A7760: welcome, time off, the bar's look, business) shows once, then the normal "Looking cute, as always" greeting returns.

Keys: `town.story.vivian.capeBarPhase` (1 silent, 2 closed, 3 reopened), `town.story.vivian.closedBarTalk`, `town.story.vivian.reopenedThanks`. Old saves at step 2 infer silent/closed from the saved day without restarting the route; later steps never regress. Advancement hooks `FinishManagedTowerRun`, before the day increment, not merely leaving or entering the bar.

Validation passed in an isolated Unity test (receipt `docs/validation/NpcRestaurant/okami-bar-passed.txt`). Full scene art was not rendered.

## Restaurant

### Unpaid-meal escort

The earlier dishwashing escort in `TowerGameController.RestaurantBillScenes.cs` walked x18,z15.5 straight to x30,z15.5 then x30,z13, crossing the captured divider (solid upper span x26..27,z12.25..19; doorway z10.75..12.25). `RestaurantDishDoorRoute` now takes Koh around the dining table via x24.5,z15.5, turns to z11.5, crosses the doorway center to x27.5,z11.5, then approaches Coppe. Patty follows the same corridor; her final point (29,11.5) stays separate from Koh (30,12) and Coppe (31,12). Koh faces +Z toward the worktop x29..32,z13..14. No separate sink fixture exists in the scene, so the standing point is inferred from the counter, not native choreography.

On arrival Patty says "Father. He hasn't got enough money to pay.". Dismissing the page starts `PlayRestaurantPattyReturn`, which reverses the route and restores Patty's exact start position and direction; only then does Coppe's dishwashing dialogue appear. Both failed payment and the explicit insufficient-money choice use this sequence. Debt settlement still happens at the end of the washing dialogue; running away stays a separate exit sequence. Input is locked by `_restaurantMealAnimating`, released in `finally`. No scene, prefab, collision or save-format changes. Validation (`docs/validation/RestaurantBillScenes/Route.cs` and its result file) used inactive isolated objects: trajectory collision probes, arrival-before-dialogue and return-before-continuation.

### Ghosh at the restaurant

The ordinary meal encounter has four recovered reactions:

| Meal | Reaction |
| --- | --- |
| Rice, natto, tofu (20-40 G) | Insults the meal; Koh can offer a taste or complain to Patty. |
| Other meals below 300 G | Says the meal suits Koh; both original reply branches available. |
| Special (300 G) | Approves of Koh ordering something decent. |
| Sushi (500 G) | Insults Koh's ability to appreciate its taste, then leaves angrily. |

English text is from NTSC-U `TOWN.BIN`: greeting 0x56CE2D, cheap response 0x56CEBD-0x56D0E2, intermediate 0x56D0EE-0x56D2CE, Special 0x56D337, sushi 0x56D3A1. The table-sharing exchange (0x56D519-0x56D624) is available when Ghosh is already present. Repeated orders can draw reactions while he stays; leaving blocks re-entry until the next visit. Open: the exact native event-flag eligibility and meal-index comparisons were not reconstructed.

Ghosh's theme starts when his restaurant actor appears and continues through the conversation, including intervening Patty lines; the Patty theme resumes when it ends or is cancelled, and restaurant cleanup releases the music state. After his story order of the Special, Ghosh sits in the vacant middle chair of the left table at `(13.5, 0, 12.6)` facing +Z, with Dar and Bet adjacent; Koh keeps `(19.5, 0, 12.6)` at the right table. This reuses the seated resident sprite/depth presentation, and `Resources/Town/Interiors/Interior_0e_restaurant/geometry.json` confirms matching seat/back geometry at both tables.

## Gifts and staging

### Held-item gifts

Interact with Nico, Selfi, Fur, Mia, Patty, Vivian or Cherrl while holding an inventory item. The shared offer shows "This is for you." and "Well... Nothing." in the dialogue window. Choosing nothing, cancelling or a refusal keeps the item; acceptance removes it only after the response, with an identity check against stale callbacks.

Original evidence:

- `azure-dreams-decomp/src/town/event/item_query_checks_g01145.c`: `get_group_record_table_entry`, `filter_entry_by_kind`, `classify_listed_entry_type`, `classify_item_check_result`, and the clamped counter increment.
- TOWN overlay RAM 0x800D1038: seven response-matrix pointers, each a matrix of 16 script pointers starting at 0x800D0E78.
- 0x800D1054: recipient group IDs 11, 7, 9, 10, 8, 12, 13 (Nico, Selfi, Fur, Mia, Patty, Vivian, Cherrl).
- 0x800D1064: their love flags; quarrel flags 4602/4603 and Mia flags 1274/1275 also affect selection.
- 0x800D1074: item kinds whose sell prices are classified; thresholds at 0x800D1080 are 100 and 5000 G; unlisted kinds use column 3.
- `SLUS` 0x8006B32C-0x8006C894: 47 responses with original English, page breaks, acceptance callback and counter increment.
- `SLUS` 0x8006C894: shared offer choices. 0x8006BC7A: Fur's repeat dumplings response after flag 4811; her first dumplings conversation is 0x410E6E-0x4111D5.

The native counter increments only where the script calls 0x800A9C18, clamped at three. No invented affection bonus is added and no romance quest completes. Quest kind 13 allows only dumplings (3) and music box (4); other quest objects keep dedicated handovers. Kind 1 / subtype 8 is excluded by the original filter.

Regenerate `Resources/Town/Retail/heroine-gifts.json` with `python tools/extract_heroine_gifts.py` (rejects unknown instructions rather than guessing side effects). `TownHeroineGiftTests` covers catalog completeness, thresholds, relationship flags and item filters.

### Comedy staging

Koh and Fon use the captured theater stage (X19-33/Z9-19, Y1); the old point (25,24) was in the stands. They stand at (25.15,1.55,17) and (26.85,1,17) facing the audience, with two spotlights aimed at them; the UI light cutout follows the same center. Kewne is hidden during Comedy/Results and returns through the normal flow afterward.

Six temporary extras use native banks narder, oyaji, obasan, hunter1, nouhuko and hunter2. With existing spectators they fill the three stand rows (Z23-26, heights 0.5/1/1.5) and do not patrol during the show. At the end, existing residents recover position, orientation and state; extras and spotlights are removed. Extra placement is a presentation choice. Validation (Play Mode, isolated) covered Kewne hidden, separated pair, six native sprites, directed lights, restoration, and a second show without duplicates. The full scene with all materials was not captured.

### Roost and Snowman

Roost already accepted Snowman at step 1; he now asks explicitly after Blume is delivered and on later visits, keeping the daily herb available after his line. New partial `RoostSnowman` instantiates the real Snowman prefab right after delivery (step 2) and on re-entering town. Anchor (70.5, footOffset, 108.5), seven tiles left of Blume's start (77.5, footOffset, 108.5). Cycle at 0.35 tile/s: walk, wait 0.6 s, magic 1.2 s, wait 0.8 s; repeat walk and magic, then reverse. Sprites/HD use existing `SpawnActor` in both styles; no pollen effect, no combat change. Proximity collision is integrated in `Movement`. This is a user-requested scene, not original.

Open: `Validate.cs` compiled in dry run but did not execute (Editor was in Play Mode). Still pending: an isolated fixture and visual review of the Snowman walk/magic, the path beside the fountain, and the Fon/theater transition. Pre-change backups are in `docs/validation/TownEventFollowups/Before/*.before`; native results are in `Native-result.json` (four `TOWN.BIN` Shift-JIS excerpts confirmed).

### Confirmed scene visual replacement

ReimaginedDemo references `Prefabs/Koh.prefab` instead of the authored Wanderer prefab (the Wanderer asset is kept). Koh inherits the same ActorView/gameplay configuration; placeholder mesh renderers are hidden and `KohSpriteView` shows the supplied Koh walk sheet: eight 96x96 cells in a 768x96 RGB image. The material removes the solid background by comparing a corner sample; source pixels and importer metadata are preserved. Runtime `Sprite.Create` supplies frame rectangles (no importer slicing or guessed directional rows). The single supplied direction is used for all movement directions. 8 FPS playback and a 48-pixel unit scale are presentation settings, not retail timing. The sprite faces the main camera.

No identity was inferred for provisional demo names (Inn, Market, Town Residence, Mira, Rowan); their visuals stay. Captured building models remain available once retail identities and layout are established. Native Unity graphics-enabled validation passed 48/48 cases (`Logs/ConfirmedVisualPlayMode.xml`; screenshot `Logs/Movement/demo-town-smoke.png`). Apply or reproduce with `AzureDreamsReimagined.Editor.ConfirmedSceneVisuals.Apply`.
