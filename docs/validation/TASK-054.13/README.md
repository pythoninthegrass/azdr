# TASK-054.13 — Casino roulette rim walkability

## Before the fix

Reproduced in the existing `Build/WebGL-dev-054.12` export from the preceding task, using the isolated headless harness on `127.0.0.1:64916`.

1. Open the build, send `new_game`, and wait for Town.
2. Send `enter_interior {"id":"06_casino"}` and wait for `Interior_06_casino_2`. Enable `coordinates {"on":true}`.
3. Send `teleport {"position":[13.4,9.5]}` to start on the upper ramp at `(13.4, 4.55, 9.5)`.
4. Send `key {"key":"Down","frames":45}`. After it releases, Koh is at `(13.4, 4.55, 10.9975958)`, cell `(13, 11)`. Repeat the same hold: his position is unchanged. See [blocked ramp edge](before-blocked-rim.png).

## Movement trace

`LoadInterior` assigns the room's extracted `heights.bytes` to `_townHeights`. `RetailTownHeight` rounds X/Z to grid cells and reads signed little-endian heights in units of 1/256. The casino sample at `(13, 11)` is `-128`. The ramp supports Koh up to `z=11`; just beyond that edge, `(13.4, 11.1)` still rounds to `(13, 11)` and is within the wheel's three-unit support radius.

`MoveInTown` checks each substep via `TownPlayerPositionOpen` → `TownPositionOpen`. `RetailTownGroundOpen` rejects heights below `-0.75` before checking obstacles. `_townWallIndex` indexes the outdoor wall triangles used by `TownWallTop`, which returns negative infinity inside an interior; it does not determine the casino height-grid result.

The [upstream comparison](https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77) uses `RouletteWalkSurface` to admit positions with wheel support before the raw height rejection. AZDR already has this support calculation. The later obstacle-height check still prevents stepping onto the raised wheel at floor level.

## EditMode

The regression exercises `MoveInTown` from the ramp with the extracted casino grid and active wheel support. It checks that `(12.9, 10.54)` remains solid even though it rounds to the same `(13, 11)` sample as the crossing, because that point lies outside the wheel radius. It also checks the adjacent solid cell `(12, 10)` and verifies that floor-level feet still cannot step onto the rim.

See [test results](editmode.txt) for the deliberately failing run and the full suite after the fix.

## After the fix

Built a fresh export with `task build:dev TAG=054.13` and opened `dev-054.13` in the isolated headless harness on `127.0.0.1:63164`. Repeating the baseline route put Koh on the wheel at `(13.4, 2.424414, 13.2695932)` after the first 45-frame Down hold. The second hold took him across the wheel and onto the opposite floor at `(13.4, 0.55, 18.7960129)`. A separate 40-frame hold from the same ramp start captured [Koh standing on the wheel](after-wheel.png).

- From `(11.8, 11)`, a 40-frame Up hold stopped at `z=10.5200014`, still in cell `(12, 11)`, just before the solid cell `(12, 10)`. See the [solid-cell check](solid-neighbor.png).
- Teleport to the off-wheel point `(12.9, 10.54)` was refused as blocked. From floor level at `(12, 10.84)`, a 40-frame Down hold stopped at `z=10.8912`, short of the raised wheel.

See the [console and position excerpts](console.txt). The harness was closed after the run. No Editor Play mode was used.
