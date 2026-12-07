# Town Minigames and Stalls

This document covers the playable town attractions (arcade, racetrack, casino roulette) and the two street stalls (octopus dumpling and T-shirt). For each it records the current behavior, the original-data sources and constants needed to reproduce the work, reconstruction limits and open items.

## Arcade

The constructed amusement center (`arcade`) enters the captured `Interior_09_arcade_1` scene (Hit the Mole). Its side mat leads by touch to the captured `Interior_2a_arcade_2` batting center. The second room's mat returns to the first room, where the blue doorway returns to town. Arrival positions are clear of the triggers. Door mats: mole room left door (15.5, 16.5), batting room return (9.5, 20.5). Original scene textures and geometry are retained, and both rooms use the existing Playroom music.

Each room has an attendant, Bet, a visitor, a boy and a girl, all using the existing town dialogue window (white font/frame). The attendant offers the local game and optional instructions (control instructions substitute the player's configured actions). Bet reacts to the last score and to a new personal record. The visitor comments on the children; in the batting room the visitor can reveal Bet's secret practice. The room prefabs hold references to all five NPCs.

### Construction unlock

Pen waits in Tonka's carpenter shop while the arcade is unbuilt. After three building improvements his staged request unlocks retail flag 4809. The choice labels direct Koh to arrange the 3,000 G project with Tonka. Paying Tonka queues construction; the existing Tower-trip progression completes it.

### Playable rules

- Hit the Mole: 30 Soilclaw appearances across four holes. Move, run, jump and attack use the normal configured actions. A target scores once and each swing hits at most one target. The round ends after all 30 targets resolve. The captured game-board navigation mask is closed during ordinary town movement; the minigame uses its raised one- and two-unit platforms while active.
- Batting center: ten three-ball volleys. Up/down moves Koh along the batting line and the attack action swings. Ordinary contacts score 1; well-timed contacts return the ball and score 2. Each Takopoo darkens with returned ink, and ten returns to one Takopoo blacken it and add a 10-point bonus. Returning all 30 balls scores 90, including the three bonuses. Missed balls count as misses.
- Neither game charges money or awards gold.
- Both games show a countdown, score, personal best, results and replay/return choices. Cancel asks before abandoning an active round; an abandoned round does not replace the saved last result. A completed round settles once. Scene changes and controller disable release generated objects/materials and reset the temporary presentation. Returning restores Koh's previous position and facing.
- Save keys (existing `TownSaveVariables` capture/restore path): `arcade.moles.best`, `.last`, `.played`, `.new_record`, and `arcade.batting.best`, `.last`, `.played`, `.new_record`.

### Original sources and reconstruction limits

English text was decoded from the local NTSC-U `TOWN/TOWN.BIN`:

| Content | File offsets |
| --- | --- |
| Mole-room residents, invitation and instructions | `0x4B2059–0x4B2712` |
| Batting-room residents, invitation and instructions | `0x4B4011–0x4B4907` |

Portuguese text is translated. Resident placement and result-dependent branch conditions are reconstructed rather than a confirmed port of the original scene scripts. The attendant is the original speaker 0x2B (person slot 43, retail bank `setumeiin`); Bet uses its retail bank; the visitor reuses an existing visual. The children reuse the original young Koh/Nico directional sheets under separate arcade NPC IDs; they are generic visitors, not additional story appearances. Runtime copies keep the sheets' native dimensions and remove the magenta color key, because the original import settings otherwise resample the sheets and invalidate the directional rectangles. Regenerate them with `tools/build_arcade_children.py` (Pillow). No high-resolution portrait images were changed.

Gameplay references in `../azure-dreams-decomp/src/town/minigame/`:

- `initialize_mogura_minigame.c`: initial count 30 and a four-entry pattern.
- `object/advance_object_spawning_displays_high.c`: rotating spawn pattern, `max(16, 42 - presented / 6)` frame spawn interval, and record comparison.
- `initialize_tako_minigame.c` / `update_tako_minigame.c`: three Takopoos and ten table-selected volleys.
- `object/update_object_movement_proximity_reactions.c`: 1-point ordinary hits, 2-point returns and a 10-point bonus on the tenth return to a target.

Mole exposure times, ink speeds, the hit window and camera framing are reconstructed gameplay tuning. The original batting sound selectors are used when their clips exist; otherwise existing retail hit/confirmation sounds provide feedback.

### Extracted sprites and Takopoo timing

The arcade creatures use extracted original sprites and native animation ticks: Soilclaw has 10 frames/3 clips; Takopoo has 9 frames/2 clips. `AssetMode.Load` allows redesigned overlays. Generated models remain only as a missing-resource fallback (this supersedes the earlier statement that the creature models and timing table were unresolved). `ArcadeOriginalSpriteView` owns its Sprite objects and caches the camera.

Takopoo volleys read the original two schedules, ten rounds each. Source: TOWN.BIN descriptor 0x800D4740, disc LBA 0x1B31, minigame overlay at 0x80020000, table 0x80026F80 (800 bytes). Each 40-byte round holds its interval and three 12-byte records of initial velocity, acceleration and firing delay. Native fixed-point motion is scaled to the playable lane. Projectiles time out after eight seconds so a missed reversing shot cannot stall results. The 30 ink objects and shared material are prepared before play and reused.

Reproduce extraction with `tools/extract_bowling_pins.py` (Pillow) and `tools/extract_arcade_timing.py` (standard library), using the local retail disc and captured scene VRAM. Manifests keep source hashes, palette/UV data and timing.

### Soilclaw facing and visibility

Direction comes from the original `src/town/minigame/update_actor_movement_animation_collision.c`, state 0: type A0 < 2 sets flag 1 (X mirror); an even type selects D_800F7DD4 (back), an odd type keeps D_800F7DFC (front); reaction table D_800F7D64. Slots 0/1 are mirrored and 2/3 normal, in both asset versions. `BeginArcadeGame` passes the index through `ArcadeCreatureView.SetSoilclawSlot`. This replaces the earlier camera-inferred direction.

Override of the native mapping: in `ArcadeOriginalSpriteView.PresentFrame`, with the fixed arcade camera, slot 3 is upper left (yellow), slot 0 upper right (blue), slot 2 lower left (pink) and slot 1 lower right. At the owner's explicit direction, blue and pink use the same unmirrored front sequence as yellow; slot 1 keeps its previous mirror. It applies to Classic and Redesigned; up-reaction frames, scoring and timing are unchanged. The fixture `Validation/SoilclawFacing/Validate.cs` expects frame 7/front in all four slots and a mirror only on slot 1. Not yet verified visually or in an isolated fixture run.

The Soilclaw-only material `SoilclawSprite` uses render queue Transparent+10 and ZTestAlways so billboards are not clipped by the scene's black plates, following the intent of the original's explicit depth bias. It includes alpha and the SpriteRenderer flip. Takopoo and Tower monsters are unaffected. Limitation: Soilclaw draws in front of scene geometry during the minigame, with the HUD kept on top.

The active HUD shrank from 450x108 to 390x60 and sits in the lower corner, since instructions are given before the round. It keeps title, score, best and progress; results are unchanged.

### Validation and open items

- Runtime scripts compile against Unity 6000.6.7f1. A focused isolated Play Mode probe (2026-11-18) loaded both real scenes and verified the NPC conversations and instructions, movement/jump input, 30 mole hits and 30 misses, best-score preservation, cancellation, touch travel both ways, a 90-point perfect batting result, replay, cleanup, no gold changes and return to Koh's prior position. An isolated preview scene later covered countdowns, spawning, ink returns, projectile reuse and replay with no save data written. Reports and previews are under `../Validation/Arcade/`; the log is `../Validation/NpcRestaurant/UnityProbe/arcade-playmode.log`.
- This is focused feature validation, not a full test-suite run or WebGL build.
- Compilation exposed unrelated blockers, corrected only on the blocking lines: an extra parenthesis in the gym dialogue, a duplicate theater method, a missing core namespace in fusion presentation and an obsolete Unity object-ID call.

## Racetrack

The constructed `circuit` building enters `Interior_0a_racetrack_entrance`; the existing Silver construction quest remains the unlock path. The lobby has a ticket clerk, Silver, Bet, the frightened husband and four named Nyuel. All use the normal town conversation path; Silver's choices and instructions stay inside the main dialogue window with the existing Grandpa portrait. Silver offers racing, spectating, instructions and leaving. Races run in `Interior_37_racetrack_course`; after the results the game returns to the lobby.

### Original sources

English dialogue was decoded from the local NTSC-U `TOWN/TOWN.BIN`:

| Resident/content | File offsets |
| --- | --- |
| Bet | `0x4E1814–0x4E1F15` |
| Frightened husband | `0x4E1F3D–0x4E2244` |
| Ticket clerk | `0x4E2284–0x4E2740` |
| Silver | `0x4E276A–0x4E28EE` |
| Riding instructions | `0x4E29A6–0x4E2BD6` |
| Four Nyuel names | `0x4E2C0B–0x4E2CC6` |
| New-record response | `0x4E2CF8–0x4E2DB9` |

Portuguese text is translated. Riding instructions follow the original wording and name the player's current bindings. The latest race result selects Bet's response and the personal-best flag selects Silver's record response; these branch conditions are reconstructed rather than a confirmed port of the event script.

### Scene geometry and residents

- The captured scenes supply the lobby and track geometry and textures.
- Lobby exit: blue door cell `(22.5, 17.5)`; arrival two units inside at `(22.5, 15.5)`.
- Race start `(64, 15.5–18.5)`; line-up near `(58, 15.5–18.5)`.
- The two captured bridges are 2.5 tiles high, with ramps between Z=21–25 and Z=29–33.
- The clerk and Silver reuse original Aunt/Grandpa directional cels. Bet and the husband reuse the reconstructed Bet/NicoDad models. Native mesh identities and placement scripts for the minor race residents are unconfirmed. Jockey and Koh riding poses use the reconstructed seated animation.
- `tools/build_racetrack_nyuel.ps1` rebuilds the five original idle/walk directions of the bare Nyuel from the `DUNGEON.BIN` bank and the extracted indexed atlas and chain metadata, verifying the bank header first. CLUT 1's embedded rider is omitted so Koh and the other jockeys are separate visuals. The generated Resources atlas is scoped to the racetrack (the community monster catalog is unchanged); only its idle/walk columns are intended for use. Run from the project root: `./tools/build_racetrack_nyuel.ps1`.

### Tickets

- Tickets cost 100 G each, 1 to 10, on the **winner** (one of the four Nyuel, each with odds rolled x3–x9 when the lobby loads). The original clerk asks for a combination ("Which combination do you wish to bet on?"); the winner bet is the owner's choice and replaces the old pair bet.
- Purchase deducts gold once and stores the runner's number and displayed multiplier. Settlement, after either the ridden race (Koh is jockey #1) or a spectated race, pays `tickets × 100 G × odds` once when the chosen Nyuel finishes first, caps gold at `int.MaxValue`, then clears the tickets.
- Saves holding an old pair ticket still settle it as a first-two combination.
- Save keys: `racetrack.ticket_winner`, `racetrack.ticket_count`, `racetrack.ticket_odds`; `racetrack.ticket_pair` remains only for compatibility. Price and odds are project conventions, not a decoding of the PS1 simulation.
- Returning restores Koh and the lobby NPCs clear of the exit trigger. Scene changes clear mounted poses and race state.

### Race rules (port of the original)

`NyuelRaceSimulation.cs` ports the retail town minigame tick by tick in the original units (16.16 fixed point, 64 units per tile, 30 ticks per second): `update_player_minigame_motion`, `update_path_following_actor`, `update_keima_minigame`, `resolve_actor_zone_collisions` and `advance_bounded_entry_index`. Tables are read from `TOWN.BIN` (file `0x8D3000`, loaded at `0x80020000`): 16 track zones `0x80024020`, 2 hurdle boxes `0x800240E0`, 14 checkpoints `0x800240F0`, 3 computer routes `0x800242D8`. Unity tile `(x, z)` equals the original `(x, y) / 64`. This port replaced the earlier lane-based controls and the earlier total-time record.

| Original button | Key (current binding) | Effect |
| --- | --- | --- |
| Circle | Interact (E) | Each press +8.0 speed; holding settles at a slow trot |
| Cross | Cancel (Q) | Same, backwards (also the brake) |
| Triangle | Wait (Space) | Jump; a jump above 32 units clears a hurdle |
| Left / right | Move (A/D, arrows) | Turn 32/4096 of a circle per tick |

- Start: 45 ticks facing the riders, 32 ticks of camera orbit, 16 ticks of the run to the line. Computer riders leave at speed 12; Koh can build speed during the countdown.
- 4 laps. The race ends when two riders finish; the other two are listed by progress. The record is the best **lap** (initial 600 ticks = 20.00 s), saved in `racetrack.best_lap_ticks`; the old total-time save is no longer read.
- Walls, corner diagonals and hurdles stop the horse; touching riders push each other. Only zones 2 and 6 are bridges; the rest passes underneath.
- The camera follows behind Koh's horse with the original lag. The captured course is mirrored relative to the original screen, so only left/right input is swapped.
- Koh rides the bare Nyuel (`Town/Racetrack/NyuelIndexed`). The other riders use the retail mounted cels (`Monsters/RetailActions/monster_0e`, HD `NyuelMounted`) in the Fire, Water and Wind color rows.
- The course scene creates no generic walk-out marker and `TryExitInterior` ignores the course: Koh arrives on that spot for the start, and touching it previously sent him back to the lobby during the countdown. The course is left only from the results screen (`ReturnFromRace`).

Adaptations (not original): keyboard bindings, camera distance 10, watch mode (the original has three computer riders, so a watched race gives the fourth horse one of the three routes and follows the leader; the camera keeps the winner after the finish), HUD layout, a 1.2 s input guard on the results window, and the ordering of the two unfinished riders.

Windows follow the UI design system (see Runtime-and-UI.md): ticket and results menus use the panel-menu form with a separate speaker window and page corner; the race HUD shows lap, place, best lap and the four lap times.

### Validation and open items

- A focused isolated Play Mode probe (2026-11-18, before the race port) verified menus, ticket purchase, spectator and player races, unique finish places, single settlement, safe lobby arrival, both bridge elevations, underpasses, crossing order and scene cleanup. A later isolated run (2026-11-23) completed four races (controlled and automatic, each with a winning and a losing bet) and verified real Input System input, purchase/deduction, duplicate purchase, insufficient gold, finish order, an 800 G prize for 2 tickets at x4, single payout and old-ticket compatibility. Neither run exercises the ported race simulation.
- Artifacts: `../Validation/NpcRestaurant/` (`race-passed.txt`, `race-play-passed.txt`, `UnityProbe/race-playmode.log`, `racetrack-lobby-npcs.png`, `racetrack-riders-bridge.png`). Full scene loading and model appearance were not exercised in the isolated simulation; no WebGL build was run.
- Open: original race sound effects are not ported; native identities of the minor residents are unconfirmed.

## Casino roulette

Applies to the roulette room `Interior_06_casino_2`. Win chances, multipliers (x6 blue, x3 yellow, x2 red) and the requirement to collect the coins are unchanged. Slot-machine payouts keep their previous behavior.

- Coin height: prize coins used only `TownTerrainHeight`, while Koh walks on the wheel's MeshCollider, so coins on the raised roulette fell through the surface and hid inside the model. `TickCasinoCoins` now uses `RouletteObstacleTop + 0.15` for physics and resting.
- Color detection: the old calculation used the wheel's positive angle as the local texture angle. `RoulettePadAtLanding` now subtracts the wheel rotation from Koh's world angle. Reference: `RouletteWheel.json` mesh 0x2D, CLUT 28743 blue/x6, 28744 yellow/x3, 28745 red/x2. 384 cases of the real C# method were compared against the native faces/UVs and passed (pure calculation, no objects or gameplay).
- Collection: roulette prizes set `CasinoCoin.Persistent`, so the resting state does not progress to blinking/disappearing and `Paying` persists until every coin is collected. The 240-tick round timer was removed. Coins are still collected by touch; leaving the room keeps the earlier cleanup.
- Wheel surface: the wheel gets a 64-segment upper MeshCollider with rim y 1, r 2..3 and center y 2. Continuous radial support uses this profile to avoid gaps/seams and anticipates height from rim samples. `TownPlayerPositionOpen` allows gradual climbs of up to 0.4 only while Koh is already on the surface, so he cannot walk from the floor up to the rim. The smoothed profile is a reconstruction from native dimensions, not extracted geometry. No allocations in Update.
- Camera: the default camera could cross the high walls of `Interior_06_casino_2`. `CasinoCamera` intersects its segment with vertical triangles of the captured geometry and stops 0.35 units before the first wall; the list is prepared in `SetupRouletteRoom` and queried without per-frame allocation. It now also includes raised and sloped surfaces (previously excluded by the vertical-normal test), which covers the wooden platform; ground-level floors are still ignored. Other interiors are unchanged. No scene or material was edited.

Open items:

- The black-screen point the user reported is not identified. Wall obstruction is a reproducible cause, not a confirmation of every case; check near the wheel/platform junction. Geometric tests do not replace visual review.
- Pending: run `Validation/RouletteCorrections/{Validate,Camera}.cs` (10,000 ticks per prize, collider/ramps, old-versus-new camera comparison) and a visual review. Earlier results in `Validation/CasinoPrizes` (three payouts for a 1,000 bet: 6,000/3,000/2,000; coins above the real wheel collider after 60 ticks) do not count as evidence for the current camera and surface.
- The Weedy/Patty corrections have separate validation pending, still pending.

## Octopus dumpling stall

`TowerGameController.OctopusDumplingStall.cs` builds `TownOctopusStallView`: a low volumetric facade, a recessed opening behind Shin, a counter and three trays. It replaces the primitive awning and floating icon. It appears in both modes once the windmill quest is complete, at the existing position (37, 55).

- Classic is a reconstruction from the owner-supplied capture: facade, wood and tray cutouts with a documented mask. The exact retail mesh is unidentified. The old sprites f8f14/f8f20/f8f44 had no confirmed composition/palette for the green-yellow trays and are not presented as a validated extraction of this object.
- Redesigned uses matching Imagegen art with painted wood and three dumplings per tray. Sources and prompts: `ArtExperiments/OctopusStallHD/PROMPTS.md`.
- Twelve PNGs live in `Resources/Town/Retail/OctopusStall` and the same path under `Reimagined`, installed by `tools/install_octopus_stall_hd.py`. `AssetMode.Load`, Changed and StreamedTextures.Ready update the materials. Small assets stay in Resources like InteriorProps; the blob system is unchanged. The counter shares geometry with the T-shirt stall but not its mutable materials.
- Layout: the facade covers 4.1 x 1.85 tiles behind the vendor and the counter 2.4 x 0.7. Two rectangles in `_townBuildings` block passage. Shin stands 0.9 tile from center facing the counter, with the same TownObject interaction and 1.65 m radius. The assembly is rotated 180 degrees. The opening's back is recessed to local z = -2.1 so it does not cover the head of the billboard-tilted sprite.
- Commerce: price 100 G, gift flag 4811, availability, dialogue and purchase logic are byte-equivalent to the code before `TakoyakiGiftFlag`. No dialogue, prices or entry services were created.

Validation (outside Play): 12 imports with NPOT dimensions preserved, 4 style/Ready swaps, 3 idempotent children, 3 trays (12 vertices/18 indices), stable geometry/UVs, counter/facade footprints and the quest guard; 6 GPU previews with `sinn` at 3 angles x 2 modes in `Validation/OctopusStallHD`. Compile and Console checked; no PlayerPrefs writes. No play session or WebGL build was run.

## T-shirt stall

The vendor `center_pop` (native bank `oyaji`, TOWN.BIN dialogue 0x2CEE5A) already stood by the constructed fountain. `SpawnFountainTownspeople` now creates the counter in both modes. It keeps the vendor's current cell and orients the counter on the cardinal axis toward the plaza. The original's exact position is unidentified.

- `TowerGameController.TshirtStall.cs` creates and registers the stall in `_generated`. `TownSouvenirStallView` builds a volumetric mesh of counter, top and two upright shirts. Assets load via `AssetMode.Load` from `Town/Retail/TshirtStall/{Shirt,CounterFront,CounterTimber}`; art-swap/streaming events update only materials, so meshes and collision stay the same.
- Classic uses the native shirt from chain 0x800F8F08. The counter is reconstructed from the owner's capture, and its Classic texture uses cutouts from that reference; no matching retail model was found. HD has painted wood and a front-facing Koh print (corrected after a rejected first attempt). Sources, prompts, manifest and installer: `ArtExperiments/TshirtStallHD` and `tools/install_tshirt_stall_hd.py`.
- Analytic rectangular collision in `TownPositionOpen`, transformed into the counter's local space, blocks crossing the top without per-frame allocations. `TryTownConversation` allows talking to `center_pop` up to 3 m away while the counter exists, like other attendants. No purchase, price or dialogue was invented; the existing dialogue is kept.

Validation: `Validation/TshirtStallHD/Validate.cs` imports 6 PNGs (ClassicPoint/RGBA32, HDTrilinear/mips/WebGLDXT5), checks 4 style swaps, idempotent Configure, invariant geometry/UVs and 6 collision points. `Render.cs` produces 6 GPU previews with the real vendor at 3 angles x 2 modes, outside Play and without writing preferences. No play session or WebGL build was run.
