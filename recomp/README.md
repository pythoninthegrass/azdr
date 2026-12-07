# Azure Dreams

Static recompilation of **Azure Dreams** built on
[psxrecomp](https://github.com/mstan/psxrecomp).

A native PC port of the 1998 PlayStation roguelike, built by static recompilation.

| | |
|---|---|
| Players | 1 |
| Region | USA |
| Publisher | Konami |
| Year | 1998 |

## Legal

You must own the original game. Disc images under `disc/` are gitignored and
must never be committed. Retail BIOS dumps are not redistributed and no C
derived from one may be committed; releases run on the bundled MIT OpenBIOS.

`generated/` (the recompiled game C) **is committed**: releases ship the
compiled game, built from that tree. Regenerate and commit it whenever
seeds or the framework pin change.

App icon: none shipped (`APP_ICON NONE`), so the Windows executable and the window use the toolkit default instead of the psxrecomp controller mark.

Optional box art under `launcher_assets/img/` may come from
[libretro-thumbnails](https://github.com/libretro-thumbnails/libretro-thumbnails)
(`Named_Boxarts`); see `BOXART_SOURCE.txt` when present.

## Quick start (dev)

From the azdr repository root, initialize the framework:

```bash
git submodule update --init --recursive -- recomp/psxrecomp
```

Run the remaining commands from `recomp/`:

```bash
./psxrecomp/tools/ci/build_emitters.sh
python3 psxrecomp/psxrecomp_cli.py generate \
  --config game.toml --project-root . --disc disc/<your>.cue
git add generated && git commit -m "Regenerate game C"
cmake -S . -B build-release -G Ninja -DCMAKE_BUILD_TYPE=Release
cmake --build build-release --target psx-runtime
```

Package a release zip locally with `scripts/package_release.sh build-release linux-x64`.

## Debug build (`task build`)

`task run` launches `build-verify/Azure_Dreams` with `--debug-port 4370`, but
that binary is not produced by the Quick start above (which builds the lean
`build-release`/Release binary with no TCP server). Run this once to build the
debug server in:

```bash
task build
```

It configures and builds `psx-runtime` into `build-verify/` with
`-DPSX_DEBUG_TOOLS=ON` (compiles in the TCP debug server + heartbeat + per-block
recording that `task run` and the psxdebug MCP tools talk to) and
`-DPSX_REWIND=OFF`. Rewind defaults ON in the framework and needs a
retcomm-rbengine snap-ring backend; the verify build does not use rewind, so it
is pinned OFF. The task is fingerprinted (`sources` + `generates`, checksum
method): it skips when `build-verify/Azure_Dreams` is up to date, and
`task build --status` reports whether a rebuild is needed. Tracking a tracked
build input (CMakeLists.txt, game config, `generated/` C, `psxrecomp/` sources,
bios) forces the next `task build` to rebuild.

Note: the debug server compiles in with `PSX_DEBUG_TOOLS=ON`, but the runtime's
P1 pad routing still defaults to keyboard-only (see `PSX_DEV_INPUT` in `.env`).
`task run` sets `PSX_DEV_INPUT=1` to merge controllers into P1.

## Symbols

Progressive map: `symbols.toml` → `python3 tools/sync_symbols.py` →
`psx_symbols.h` (`PSX_FN_*`). See `psxrecomp/docs/SYMBOLS.md`.

## Framework pins

Submodule gitlinks (`psxrecomp` and its nested `recomp-net` and `retcomm-rbengine`) are authoritative. Bump submodules deliberately — do not float on `main`/`master`.
