# Decompilation Reference (upstream source of truth)

Actionable reference for the C reconstruction of the original game that this project treats as the authority for "original" behavior. It exists because AGENTS.md and docs/development.md make `../azure-dreams-decomp-master/` the first lookup for anything original, and older notes still cite that name.

## What and where

- Upstream repository: <https://github.com/thingstuffs/azure-dreams-decomp>
- Local checkout: `~/git/azure-dreams-decomp`, which is `../azure-dreams-decomp` relative to this repo's root.
- The folder name `azure-dreams-decomp-master` cited in AGENTS.md, docs/development.md and several topic docs no longer exists on this machine. Treat `../azure-dreams-decomp` as the canonical path; the paths inside the tree (`src/...`, `include/...`, `docs/...`) are unchanged, only the top folder was renamed.
- Local HEAD at the time of writing: `07134436a` (2026-12-05). The repo's own `STATUS.md` is generated from its ledger by `tools/status.py`; read it there for live numbers instead of trusting this doc.

## What it is

A readable C reconstruction of *Azure Dreams* for PlayStation, NTSC-U (`SLUS_006.14`), checked byte-for-byte against a user-supplied disc. Independent community research, unaffiliated with Konami. As of the local HEAD: 21,692 registered function and data rows covering 8,285,440 bytes, 97.3% of rows byte-identical to retail, and 99.4% of classified code bytes reconstructed as C. The remaining open work is typing, declarations and naming, not missing code.

## Why this project uses it

The golden rule in AGENTS.md: "original" means extracted from the source, never invented, and the decomp is the first lookup. It is the authority for original logic — combat formulas, leveling, familiars, items, dungeon and floor generation, monster behavior and spawn tables, town events, trap rooms, text codings. Two standing caveats:

- Function and data names are evidence-backed reconstructions, not recovered original identifiers. Cite them as "the decomp names this X", never as the retail symbol.
- Values this repo marked provisional (TASK-006: invisibility duration, berserk x1.3, psyched-up x1.5, rocket punch formula, Killer forced crit) are exactly what the decomp can resolve: find the code, read the value, cite the file and function, then update the doc and the task.

## How to navigate it

Start with the mechanics guide for gameplay questions; it is written from the code with links to each function:

- `docs/guide/mechanics/README.md` — combat, leveling, familiars, items, dungeon generation, monsters, town.
- `docs/LAYOUT.md` — tree map of the whole reconstruction.
- `docs/guide/README.md` — reader guides per source folder.

| Source folder | Covers | Guide |
| --- | --- | --- |
| `src/slus/` | Executable and resident services | `docs/guide/slus.md` |
| `src/engine/` | Shared game systems | `docs/guide/engine.md` |
| `src/main/` | MAIN and the card server | `docs/guide/main.md` |
| `src/frontend/` | Card menus and settings | `docs/guide/frontend.md` |
| `src/town/` | Town scenes, people and shops | `docs/guide/town.md` |
| `src/dungeon/` | Floors, actors and monsters | `docs/guide/dungeon.md` |
| `src/movie/`, `src/ovmovie/` | Movie playback | `docs/guide/movie.md` |

To find the editable translation unit for a known address without the disc (stable row IDs retain disc-container and address identity):

```sh
python3 tools/source_layout.py path town/func_8008D54C
```

Other useful entry points: `docs/BUGS.md` (known game bugs mapped to code), `docs/PLAN.md` (readability levels L0–L5), `docs/FIDELITY.md` (what scaffolding means), `docs/BUILD.md` (build proof), `docs/README.md` (documentation index).

## Building it

Linux x86_64 only, and it needs your own NTSC-U BIN/CUE placed in `bin/` as `Azure Dreams.bin` / `Azure Dreams.cue` (bring your own disc; nothing disc-derived is distributed). From the repo root: `bash tools/setup.sh`, then `make configure`, `make -j4`, `make check`. On this macOS machine, reading, grepping and citing the C works anywhere; only the build itself requires a Linux host.

## Legal boundaries

The decomp project distributes no disc images, extracted game files, retail dumps or compiled objects, and its license (The Unlicense for project-original work) does not grant rights in Konami's material; initialized game tables remain game material (see its `NOTICE` and `LICENSE`). In this repo the established practice is to cite decomp file and function paths as evidence, which existing topic docs already do. Do not copy disc-derived data or binaries from the decomp repo into this repo.

## Current work that leans on it

- TASK-002 — native manual commands, costs and targets per species.
- TASK-005 — original combat log texts: dictionary coding around 0xFB63E in DUNGEON.BIN, symbols D_800E0D92 through D_800E0DEA.
- TASK-006 — the unconfirmed monster special values listed above.
- docs/TrapRoomProbabilities.md — already checked against `src/dungeon/level/generate.c` (`choose_random_region_feature`, `place_room_trap_records`).
