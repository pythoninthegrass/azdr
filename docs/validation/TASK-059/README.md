# TASK-059: Return to town from the harness

## Automated checks

- Red: `task test TAG=task-059-red -- --filter LeaveTower` ran 12 cases. The command tests reported `unknown harness command: leave_tower`; the controller tests reported a missing harness entry point.
- Green: `task test TAG=task-059` ran 674 cases: 672 passed, zero failed, and the two expected audio-import cases were inconclusive. `uv run python tools/check_test_results.py Logs/editmode-task-059.xml` passed.
- `uv run pytest tools/tests`: 216 passed.

## Live WebGL run

On December 12, 2026, `task build:dev TAG=task-059` built `Build/WebGL-dev-task-059` from the implementation in `8cd43e62`. `Logs/webgl-dev-task-059.log` shows a successful build and no `warning CS` lines. The WebGL linker emitted the same Firefox/WebGPU and `$stackTrace` warnings as `audio-014b`. The run used `azdr-mcp` at `127.0.0.1:62596` in its own Chrome profile (`--headless=new`); the page was opened once and `close_build` returned `{"closed":true}` at the end.

| Action | Reply or observed state |
|---|---|
| `new_game`, then `leave_tower` in Town | `{"requested":true,"pollState":"area becomes Town"}` from `new_game`; `leave_tower` refused: `this command needs the tower; the area is Town` |
| `enter_tower` | `{"requested":true,"pollState":"area becomes Tower"}`; `state.game` reported `area: Tower`, `floor: 1`, `interior: null` |
| `leave_tower` from floor 1 | `{"requested":true,"pollState":"game.area becomes Town"}`; `state.game` reported `area: Town`, `floor: 0`, `interior: Interior_01_koh_house_1` |
| Exit the house and run `enter_tower` again | Dismissed wake-up dialogue with `Q`, used `teleport` to `[12.5,13.75]` near the exit, then held Down for seven frames to walk through the normal exit. `state.game` reported `area: Town`, `interior: null`, then `area: Tower`, `floor: 1` after `enter_tower`. |
| `floor 2`, then `leave_tower` | `{"before":1,"after":2}`, then the same successful return reply and home state. Exited the home and reentered the tower in the same session again. |
| `leave_tower` during the third tower arrival | Refused: `the tower arrival is in progress; try again` |
| `floor 40` after arrival, then `leave_tower` | `{"before":1,"after":40}`, then the same successful return reply and home state. [Screenshot](home-after-floor-40.png): Koh in bed during Nico's wake-up visit. |

### Music log excerpts

Floor 1 return (marker `124`), through the home load:

```text
[log] [audio] kind=music event=request cue=Town
[log] [audio] kind=music event=request cue=KohHouseTheme.mp3
[log] [audio] kind=music event=start cue=KohHouseTheme clip=StreamingAssets/Media/Reimagined/Music/KohHouseTheme.ogg gain=0.32 len=207.636
```

The same marker after walking out the door shows the next two lines. There was no Town `start` between the initial request and the home theme.

```text
[log] [audio] kind=music event=request cue=Town
[log] [audio] kind=music event=start cue=Town clip=StreamingAssets/Media/Reimagined/Music/Town.ogg gain=0.32 len=148.803
```

Floor 2 return (marker `142`), through the home load:

```text
[log] [audio] kind=music event=request cue=Town
[log] [audio] kind=music event=start cue=Town clip=StreamingAssets/Media/Reimagined/Music/Town.ogg gain=0.32 len=148.803
[log] [audio] kind=music event=request cue=KohHouseTheme.mp3
[log] [audio] kind=music event=start cue=KohHouseTheme clip=StreamingAssets/Media/Reimagined/Music/KohHouseTheme.ogg gain=0.32 len=207.636
```

Floor 40 return (marker `159`). The console showed the Town start; the corresponding request was absent even in the unfiltered session music history.

```text
[log] [audio] kind=music event=start cue=Town clip=StreamingAssets/Media/Reimagined/Music/Town.ogg gain=0.32 len=148.803
[log] [audio] kind=music event=request cue=KohHouseTheme.mp3
[log] [audio] kind=music event=start cue=KohHouseTheme clip=StreamingAssets/Media/Reimagined/Music/KohHouseTheme.ogg gain=0.32 len=207.636
```

### Verification limits

EditMode exercised the resolving-turn, quake/elevator ascent, return-magic, Beldo fast-forward, and floor-transition refusals. The live run reproduced the Town and tower-arrival refusals. It did not reproduce the other transient refusals or pending Beldo homecoming, inspect the resulting save keys independently, or build a fresh release export. Owner confirmation of audible music and how the transition looks remains open.
