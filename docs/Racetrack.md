# Racetrack and residents

The constructed `circuit` building enters `Interior_0a_racetrack_entrance`.
The existing Silver construction quest remains the unlock path. The lobby now
has a ticket clerk, Silver, Bet, the frightened husband and four named Nyuel.
All use the normal town conversation path; Silver's choices and instructions
stay inside the main dialogue window, with the existing Grandpa portrait.

## Original sources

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

Portuguese text is a translation. Riding instructions follow the original wording and name
the player's current bindings. The latest race result selects Bet's response, and the
personal-best flag selects Silver's record response; these branch conditions
are reconstructed rather than a confirmed port of the original event script.

The two captured scenes supply the lobby and track geometry and textures.
The lobby exit is the blue door cell `(22.5, 17.5)`; arrival is two units
inside it at `(22.5, 15.5)`. The race starts at `(64, 15.5–18.5)` and lines up
near `(58, 15.5–18.5)`. The two captured bridges are 2.5 tiles high, with ramps
between Z=21–25 and Z=29–33.

`tools/build_racetrack_nyuel.ps1` rebuilds the five original idle/walk
directions from the Nyuel bank in `DUNGEON.BIN` and the extracted indexed atlas
and chain metadata. It verifies the bank header before rendering. CLUT 1's
embedded rider is omitted so Koh and the other jockeys are separate visuals.
The generated Resources atlas is scoped to the racetrack; the community
monster catalog is unchanged. Only its idle/walk columns are intended for
use. Regenerate with PowerShell from the project root:

```powershell
./tools/build_racetrack_nyuel.ps1
```

The clerk and Silver reuse original Aunt/Grandpa directional cels. Bet and the
husband reuse the existing reconstructed Bet/NicoDad models. The exact native
mesh identities and placement scripts for the minor race residents have not
been confirmed. Jockey poses use the reconstructed seated animation.

## Playable behavior

- Silver offers racing, spectating, instructions and leaving.
- Tickets cost 100 G, up to 10, on the **winner** (one of the four Nyuel, each with
  odds rolled ×3–×9 when the lobby loads). Purchase deducts gold once; settlement,
  after either the ridden race (Koh is jockey #1) or a spectated race, pays
  tickets × 100 G × odds once when the chosen Nyuel wins, then clears the tickets.
  The original clerk asks for a *combination* ("Which combination do you wish to
  bet on?"); the winner bet is the owner's choice. Saves holding an old pair
  ticket still settle it as a first-two combination.
- Returning restores Koh and the lobby NPCs clear of the exit trigger. Scene
  changes clear mounted poses and race state.

## Race rules — port of the original (2026-12-01)

`NyuelRaceSimulation.cs` ports the retail town minigame tick by tick, in the
original units (16.16 fixed point, 64 units per tile, 30 ticks per second):
`update_player_minigame_motion`, `update_path_following_actor`,
`update_keima_minigame`, `resolve_actor_zone_collisions` and
`advance_bounded_entry_index`. Tables are read from `TOWN.BIN` (file `0x8D3000`
loads at `0x80020000`): 16 track zones `0x80024020`, 2 hurdle boxes
`0x800240E0`, 14 checkpoints `0x800240F0`, 3 computer routes `0x800242D8`.
Unity tile `(x, z)` equals the original `(x, y) / 64`.

| Original button | Key (current binding) | Effect |
| --- | --- | --- |
| Circle | Interact (E) | Each press +8.0 speed; holding settles at a slow trot |
| Cross | Cancel (Q) | Same, backwards (also the brake) |
| Triangle | Wait (Space) | Jump; a jump above 32 units clears a hurdle |
| Left / right | Move (A/D, arrows) | Turn 32/4096 of a circle per tick |

- Start: 45 ticks facing the riders, 32 ticks of camera orbit, 16 ticks of the
  run to the line. Computer riders leave at speed 12; Koh can build speed during
  the countdown.
- 4 laps. The race ends when two riders finish; the other two are listed by
  progress. The record is the best **lap** (initial 600 ticks = 20.00 s),
  saved in `racetrack.best_lap_ticks`; the old total-time save is no longer read.
- Walls, corner diagonals and hurdles stop the horse; touching riders push each
  other. Only zones 2 and 6 are bridges; the rest passes underneath.
- The camera follows behind Koh's horse with the original lag. The captured course
  is mirrored relative to the original screen, so only left/right input is swapped.
- Koh rides the bare Nyuel (`Town/Racetrack/NyuelIndexed`). The other riders use
  the retail mounted cels (`Monsters/RetailActions/monster_0e`, HD
  `NyuelMounted`) in the Fire, Water and Wind color rows.

Adaptations (not original): keyboard bindings, camera distance 10, watch mode
(the original has three computer riders, so a watched race gives the fourth
horse one of the three routes and follows the leader), HUD layout, the 1.2 s
input guard on the results window, and the ordering of the two unfinished
riders. Original race sound effects are not ported yet.

Windows follow `docs/UI_DESIGN_SYSTEM.md`: ticket and results menus use the
panel-menu form with a separate speaker window and page corner; the race HUD
shows lap, place, best lap and the four lap times.

`tools/build_racetrack_nyuel.ps1` rebuilds the five original idle/walk
directions of the bare Nyuel from the bank in `DUNGEON.BIN` (CLUT 1's embedded
rider omitted). Only its idle/walk columns are intended for use:

```powershell
./tools/build_racetrack_nyuel.ps1
```

The clerk and Silver reuse original Aunt/Grandpa directional cels. Bet and the
husband reuse the existing reconstructed Bet/NicoDad models. The exact native
mesh identities and placement scripts for the minor race residents have not
been confirmed. Koh's riding pose is the reconstructed seated animation.

## Validation — 2026-11-18

Runtime scripts compile against Unity 6000.6.7f1. An isolated Unity Play Mode
probe loads the actual captured scenes and prefab/texture dependencies, opens
Silver's menu and instructions, purchases two tickets, completes spectator and
player races with injected acceleration input, verifies unique finish places,
single settlement, safe lobby arrival, both bridge elevations, underpasses,
same-frame crossing order and scene cleanup. Lobby and mounted-rider renders
were inspected. The user's open Editor was not interrupted.

Artifacts are in `../Validation/NpcRestaurant/`: `race-passed.txt`,
`UnityProbe/race-playmode.log`, `racetrack-lobby-npcs.png` and
`racetrack-riders-bridge.png`. This is focused feature validation, not a full
project test run or a WebGL build.

## Fix — 2026-11-26

The course scene no longer creates the generic walk-out marker and `TryExitInterior` ignores the course: Koh
arrives on that spot for the start, and touching it sent him back to the lobby during the countdown, so a race
never began. The course is left only from the results screen (`ReturnFromRace`).


The 2026-11-18 validation above predates the 2026-12-01 race port.

## Winner bets and watch mode — 2026-11-23

Translated from the former Portuguese note `docs/Racetrack.md`. It predates the 2026-12-01 race port, which replaces the race controls described here.

Talk to Silver at the front desk: "I'll race" opens the controlled mode; "I'll just watch" opens the automatic race. The existing sequence loads `Interior_37_racetrack_course`, prepares four Nyuels/jockeys, runs the countdown and returns to the front desk after the results. Commands use the current mapping: run/accelerate (hold or press repeatedly), directions to change lanes/back up, jump for the barriers. In automatic mode all four competitors use AI and the camera follows the leader, keeping the winner after the finish.

At the user's request, the new tickets pick **one winner**, replacing the old pair bet. Each ticket costs 100 G, from one to ten tickets. The purchase stores the runner's number and the displayed multiplier. The payout is `tickets × 100 × multiplier` when that runner finishes first, in both modes. All tickets are consumed when the result is settled. The result is settled only once and gold is capped at int.MaxValue. Old pair tickets keep their previous condition until they are consumed.

Keys: `racetrack.ticket_winner`, `racetrack.ticket_count`, `racetrack.ticket_odds`; `racetrack.ticket_pair` remains only for compatibility. Price/odds and the course adaptation remain the ones already used in the project; they are not presented as a new complete decoding of the PS1 simulation.

Validation: the runtime compile passed. An isolated Play Mode test completed four races: controlled and automatic, with a winning and a losing bet in each. Real Input System inputs were verified for accelerating, changing lanes and jumping. Checked: purchase/deduction, duplicate purchase, insufficient gold, finish order, an 800 G prize for 2 tickets of 100 G at ×4, ticket consumption, inability to pay again, camera and compatibility of old tickets. Receipt: `Validation/NpcRestaurant/race-play-passed.txt`. Full scene loading and model appearance were not exercised in this isolated simulation.
