# Decompilation Reference (upstream source of truth)

Actionable reference for the C reconstruction of the original game that this project treats as the authority for "original" behavior. It exists because AGENTS.md and docs/development.md make `../azure-dreams-decomp/` the first lookup for anything original.

## What and where

- Upstream repository: <https://github.com/thingstuffs/azure-dreams-decomp>
- No local clone? Get one with: `git clone https://github.com/thingstuffs/azure-dreams-decomp.git ~/git/azure-dreams-decomp`
- Local checkout: `~/git/azure-dreams-decomp`, which is `../azure-dreams-decomp` relative to this repo's root.
- The folder name `azure-dreams-decomp-master` that older notes cite no longer exists; every citation in this repo was updated to `../azure-dreams-decomp` on 2026-12-06. Paths inside the tree (`src/...`, `include/...`, `docs/...`) are unchanged, only the top folder was renamed.
- Local HEAD at the time of writing: `07134436a` (2026-12-05). The repo's own `STATUS.md` is generated from its ledger by `tools/status.py`; read it there for live numbers instead of trusting this doc.

## What it is

A readable C reconstruction of *Azure Dreams* for PlayStation, NTSC-U (`SLUS_006.14`), checked byte-for-byte against a user-supplied disc. Independent community research, unaffiliated with Konami. As of the local HEAD: 21,692 registered function and data rows covering 8,285,440 bytes, 97.3% of rows byte-identical to retail, and 99.4% of classified code bytes reconstructed as C. The remaining open work is typing, declarations and naming, not missing code.

## Why this project uses it

The golden rule in AGENTS.md: "original" means extracted from the source, never invented, and the decomp is the first lookup. It is the authority for original logic — combat formulas, leveling, familiars, items, dungeon and floor generation, monster behavior and spawn tables, town events, trap rooms, text codings. Standing caveats:

- Function and data names are evidence-backed reconstructions, not recovered original identifiers. Cite them as "the decomp names this X", never as the retail symbol.
- Values this repo marked provisional (TASK-006: invisibility duration, berserk x1.3, psyched-up x1.5, rocket punch formula, Killer forced crit) are exactly what the decomp can resolve: find the code, read the value, cite the file and function, then update the doc and the task.
- Upstream renames functions and moves files as its accuracy passes land (r121 renamed `create_default_state_object` to `create_circular_segment_object` and moved `depth_strip_projection_g00337.c` up to `src/dungeon/actor/`). When a citation stops resolving, look the old name up in the upstream `config/names.tsv`, which records every rename with its evidence.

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

The full decomp build requires Linux x86_64 and your own NTSC-U BIN/CUE in `bin/` as `Azure Dreams.bin` and `Azure Dreams.cue`. From the decomp root: `bash tools/setup.sh`, then `make configure`, `make -j4`, and `make check`.

### Extracting retail disc containers on macOS

Build the patched `dumpsxiso` on macOS with CMake, Ninja, and the Xcode command-line tools. From the decomp root, build the revision in `tools/toolchain.lock.json` once:

```sh
lock=tools/toolchain.lock.json
src="$PWD/toolchain/src/mkpsxiso-macos"
git clone "$(jq -r .mkpsxiso.repo "$lock")" "$src"
git -C "$src" checkout --detach "$(jq -r .mkpsxiso.commit "$lock")"
git -C "$src" submodule update --init --recursive
git -C "$src" apply "$PWD/$(jq -r .mkpsxiso.patch "$lock")"
cmake -S "$src" -B "$src/build" -G Ninja -DCMAKE_BUILD_TYPE=Release
cmake --build "$src/build" --target dumpsxiso
mkdir -p toolchain/bin
install -m 755 "$src/build/dumpsxiso" toolchain/bin/dumpsxiso
```

If Git stalls fetching a pinned submodule, use the exact revision from `git -C "$src" ls-tree HEAD <submodule>` and the repository URL in `.gitmodules`. Export the pinned mkpsxiso checkout with `git archive HEAD` to a fresh directory under `toolchain/src/`, then populate its submodule directories with archives of the pinned revisions. For a GitHub submodule, use `https://codeload.github.com/<owner>/<repo>/tar.gz/<commit>` and strip the archive's top-level directory. Apply the same decomp patch and build `dumpsxiso` from that source directory. Both routes produced identical extracted files on Apple silicon.

Pass the path to your retail BIN directly. `extract` checks the image SHA-1 and regenerates the decomp checkout's gitignored `work/disc/extract/`, `work/disc/containers/`, and `baserom/slus_006.14`. Compare all five reported container hashes with the lock before copying: `SLUS_006.14`, `MAIN_MAIN.BIN`, `TOWN_TOWN.BIN`, `DUNGEON_DUNGEON.BIN`, and `OVMOVIE.BIN`.

```sh
disc="$HOME/Downloads/azure_dreams/Azure Dreams (USA).bin"
"$(mise which python)" tools/disc.py extract --disc "$disc"
```

Place the five verified files from `work/disc/extract/` in the Reimagined checkout under `.tools/disc/`, preserving the disc-relative paths: `SLUS_006.14`, `MAIN/MAIN.BIN`, `TOWN/TOWN.BIN`, `DUNGEON/DUNGEON.BIN`, and `OVMOVIE.BIN`. If a destination exists, compare its hash before making any changes. Maintained scripts live in `tools/`; `.tools/disc/.gitkeep` is the only tracked file under the local disc directory. Extractors with a container default use the repo-local file first and can fall back to the historical path. Explicit source arguments still take precedence. The raw BIN can stay at its original location; tools that read the entire image use their own disc path or `--disc` argument.

To verify that a Reimagined extractor finds and authenticates the local `TOWN.BIN`, run this from the Reimagined root. It writes the report to stdout.

```sh
"$(mise which python)" tools/extract_town_selection_table.py
```

## Legal boundaries

The decomp project distributes no disc images, extracted game files, retail dumps or compiled objects, and its license (The Unlicense for project-original work) does not grant rights in Konami's material; initialized game tables remain game material (see its `NOTICE` and `LICENSE`). In this repo the established practice is to cite decomp file and function paths as evidence, which existing topic docs already do. Do not copy disc-derived data or binaries from the decomp repo into this repo.

## Current work that leans on it

- TASK-002 — native manual commands, costs and targets per species.
- TASK-005 — original combat log texts: dictionary coding around 0xFB63E in DUNGEON.BIN, symbols D_800E0D92 through D_800E0DEA.
- TASK-006 — the unconfirmed monster special values listed above.
- docs/TrapRoomProbabilities.md — already checked against `src/dungeon/level/generate.c` (`choose_random_region_feature`, `place_room_trap_records`).
