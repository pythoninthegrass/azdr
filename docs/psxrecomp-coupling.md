# psxrecomp coupling inventory and removal order

This repo was scaffolded from the psxrecomp New Project Layout and still carries
that framework's abstractions. This document inventories every touchpoint between
this repo and the `psxrecomp` submodule, classifies each one, names the CI
blocker in `.gitmodules`, and proposes a removal order.

It began as an inventory and a plan (TASK-020), not a set of removals. Status as of 2026-10-20: Orders 1-4 in section 3 have been carried out (TASK-028, TASK-029, TASK-030, TASK-031) and Order 5 (TASK-032) is still open. The inventory and reasoning below describe the repo as TASK-020 found it; rows and orders carry a status note wherever the repo has since changed.

Classification key:

- **(a) core-until-1.0** — the recompiler, runtime, `psxrecomp_add_game_runtime`,
  and the committed recompiled C. Keep until a 1.0.0 release; removing or
  reimplementing these is the whole point of depending on psxrecomp.
- **(b) tooling-we-could-own** — scripts this repo invokes out of
  `psxrecomp/tools/` that it could instead vendor into `./scripts/` (or `./tools/`,
  where it already keeps one). Cheap to own, but not free: owning a copy means
  maintaining it against upstream drift.
- **(c) scaffold-removable-now** — branding and scaffold left over from the
  project generator that the runtime does not read. Removable without touching
  the build or the game.

---

## 1. Inventory and classification

### 1a. Build integration

| Touchpoint | Where | Class | Reasoning |
| --- | --- | --- | --- |
| `PSXRECOMP_ROOT` + `runtime/runtime.cmake` include | `CMakeLists.txt` (11 references) | **(a)** | `runtime.cmake` defines the entire build: targets, runtime library, mod staging. The `FATAL_ERROR` guard and `include()` are the spine of the project. Core until 1.0. |
| `psxrecomp_add_game_runtime(psx-runtime ...)` | `CMakeLists.txt` | **(a)** | The function that produces the one shipped target `psx-runtime`, defined in `psxrecomp/runtime/`. Named explicitly in the task as core. |
| `generated/` (42 files: `overlays_static_*.c`, dispatch/full C, `AOT_STATIC_AUDIT.json`) | repo root, committed | **(a)** | The committed recompiled game C. Releases are compiled from this tree by CI. Core — this *is* the port. |
| `aot/overlays.json` (`"schema": "psxrecomp AOT methods v1"`) | `aot/` | **(a)** | AOT sharding profile consumed to produce `generated/overlays_static.c`. Part of the recompile pipeline, not scaffold. Core. |
| `codegen_setup.c` / `codegen_setup.h` | repo root | **(a)**, latent | Title config for `psxrecomp/host/psxrecomp_codegen_host` (the first-run setup-wizard host). Wired only under `-DPSX_SETUP_WIZARD=ON`, which is OFF and has no `CODEGEN_SETUP_SOURCES` entry in `CMakeLists.txt`. Load-bearing *if* the wizard is ever enabled; dead as currently configured. Keep with the runtime — it is part of the setup-host abstraction, which is a 1.0 question, not a scaffold one. Flag for review but do not group with class (c). |
| `mods/preloaded/` catalog (`PSX_PRELOADED_MODS`) | `mods/` | **(a)** | Staged by the framework into `<exe-dir>/mods/bundled`. `CMakeLists.txt` warns that hand-copying it broke five other titles. Runtime-coupled; core. |
| `game.toml`, `game_options.toml` staging | `CMakeLists.txt` POST_BUILD | **(a)** | Runtime config consumed by the runtime (`game_options.toml` cites "psxrecomp GameOptions / runtime game_options.c"). Core. |

### 1b. Tooling this repo could own

| Touchpoint | Where | Class | Reasoning |
| --- | --- | --- | --- |
| `debug_client.py` | invoked from `psxrecomp/tools/` by `docs/development.md` (lines 46-48, 74) and `AGENTS.md` | **(b)** | The TCP debug-server client. Referenced by relative path into the submodule in this repo's own docs. Could be vendored to `./scripts/`, but it tracks the server command set in `psxrecomp/runtime/src/*debug_server.c`; owning a copy means re-syncing it when commands are added. The AGENTS.md rule "add a command instead of using printf" means the server and client co-evolve — a strong reason to keep calling the submodule copy rather than fork it. Low-value to own now. |
| `devtrace_anchor.py` | `psxrecomp/tools/devtrace_anchor.py` (added by TASK-014) | **(b)** | The committed anchored two-port devtrace comparison. It imports `query/pull/SRC/KNOWN_DIVERGENCES/by_source` from `psxrecomp/tools/devtrace_diff.py` — vendoring it would mean vendoring that dependency too, or breaking the no-duplication design TASK-014 chose. Owning it is more expensive than it looks. Keep in-submodule for now. |
| `cycle_compare.py` | `psxrecomp/tools/cycle_compare.py` | **(b)** | The cyc_watch region-mode comparison tool (TASK-015/016). Coupled to the `cyc_watch_region.h` state machine shared by `debug_server.c` and `beetle_libretro.cpp` in the submodule. Same drift argument as `debug_client.py`: it only means anything paired with the exact server build. Keep. |
| `sync_symbols.py` | **already owned** at `tools/sync_symbols.py`; **no** copy in `psxrecomp/tools/` | **(b), done** | The symbols pipeline (`symbols.toml` → `tools/sync_symbols.py` → `psx_symbols.h`), invoked by README and `psxrecomp/docs/SYMBOLS.md`. This repo already owns it in `./tools/`, and the submodule no longer ships one. The "already duplicated once" note in the task is accurate: this is the pattern the other three could follow. No action needed — it is the precedent, not a target. |

Note: the task description lists these under `./scripts/`, but this repo's one
owned tool lives in `./tools/` (`sync_symbols.py`). Any vendoring should follow
that existing location, or consolidate `./tools/` and `./scripts/` first.

### 1c. Scaffold / branding removable now

| Touchpoint | Where | Class | Reasoning |
| --- | --- | --- | --- |
| `retcomm` README marker blocks | `README.md` lines 3-7 (`retcomm-readme-metrics`), 25-46 (`retcomm-readme-launcher`), 94-104 (`retcomm-readme-raid`) | **(c), removed (TASK-029)** | HTML-comment-delimited scaffold blocks: download-count badges pointing at `RetroPortingToolKit/azure_dreams` (not this repo's actual release home), a Retro Launcher promo with two remote screenshot embeds, and a R.A.I.D. Discord footer. Pure presentation; the runtime reads none of it. The badges point at a repo slug that may not match where this ships. Removable now. |
| `assets/psxrecomp.ico` / `.png` / `.svg` | `assets/` | **(c), with one wire; still present, `APP_ICON` still wired in `CMakeLists.txt` (TASK-032 open)** | The default app icon. The `.svg` is literally labelled `aria-label="PSXRecomp"` — it is the framework's controller mark, not an Azure Dreams icon. `CMakeLists.txt` wires `APP_ICON "${...}/assets/psxrecomp.ico"` into Windows builds, so removal is not zero-touch: it needs either a replacement icon or dropping the `APP_ICON` line. Branding, not runtime; removable once the `APP_ICON` reference is repointed or dropped. |
| `catalog_identity.json` | repo root | **(c), removed (TASK-030)** | Scaffold catalog manifest (disc fingerprint, EXE header, marketing blurb). Not `include()`d or referenced by `CMakeLists.txt`. Its disc-identity facts are duplicated in `disc_probe.json` and `.recomp.json`. Appears to be generator output consumed by the external Retro catalog, not the local build — but confirm nothing in `psxrecomp/runtime/` reads it at configure time before removal. Likely removable. |
| `.recomp.json` | repo root | **(c), removed (TASK-030)** | `recomp.fyi` catalog descriptor (`"toolchain": "psxrecomp"`, `"status": "exploring"`). External catalog metadata, not a build input. Likely removable; confirm no tooling reads it. |
| `framework_pins.txt` | repo root | **(c), removed (TASK-028)** | "Optional scaffold snapshot" per README — release CI logs real SHAs with `record_pins.sh` and builds whatever the gitlinks resolve to. Already stale: it pins `psxrecomp=54abcb70` while the actual gitlink is `c443bb9f`, and lists `recomp-ui=<missing>` and a `retcomm-rbengine` the repo does not use. A snapshot that disagrees with the authoritative gitlinks is worse than none. Removable now. |
| `recomp-ui` dependency | `CMakeLists.txt` (`PSX_RECOMP_UI OFF ... FORCE`), `README.md`, `framework_pins.txt` (`recomp-ui=<missing>`) | **(c), not load-bearing; README prose trimmed (TASK-031), the forced-OFF `PSX_RECOMP_UI` flag and its comments remain in `CMakeLists.txt`** | There is no `recomp-ui` submodule (not in `.gitmodules`, `framework_pins` says `<missing>`), and `PSX_RECOMP_UI` is forced OFF. The runtime builds without it. The coupling is vestigial: a forced-OFF flag, a commented netplay block, and README prose/screenshots advertising it. Not load-bearing for the runtime — the README claim can be trimmed and the dead flag left or removed. Removable now (prose + stale pin line); the commented CMake blocks are harmless but can go with it. |
| `.github/raid-discord.png` | `.github/` | **(c), removed (TASK-029)** | The R.A.I.D. Discord badge image, used only by the `retcomm-readme-raid` README block. Removable with that block. |
| `launcher_assets/` | **does not exist (still true; the commented `LAUNCHER_BOXART` line in `CMakeLists.txt` and the optional box art paragraph in `README.md` remain)** | n/a | Named in the task and README (`launcher_assets/img/boxart.tga`, commented `LAUNCHER_BOXART`), but there is no such directory in the repo. Nothing to remove; the commented `LAUNCHER_BOXART` line in `CMakeLists.txt` and the README's optional-boxart paragraph are the only residue, both inert. |

---

### 1d. Local divergences inside the submodule working tree

Edits this repo carries directly in `psxrecomp/` rather than upstream. `git submodule update` discards them, so each row names its recovery.

| File | Change | Reason | Recovery |
| --- | --- | --- | --- |
| `psxrecomp/CONTRIBUTING.md` ("No copyrighted assets") | Replaced the blanket `Decompiled copyrighted game source` bullet and the "Small factual references" sentence with a binary-content-versus-descriptive-fact rule that names the committed categories: addresses, symbols and function names, enum and field meanings, struct and table layouts, offsets, lengths, hashes, encodings, decompiler output quoted as documentation evidence. | Upstream's wording bars facts its own docs already commit — `docs/OVERLAY_XREF.md`, `docs/RECURSION_BUG.md`, `docs/AOT_OVERLAY_PLAN.md` all carry Ghidra pseudocode (`D_801…`, `sVar`, `DAT_`). Left as written it also contradicts the game repo's commit boundary, which commits exactly those facts. The prohibition on BIOS dumps, disc images and extracted assets is unchanged. | `git -C psxrecomp checkout -- CONTRIBUTING.md` to reset, then reapply. Check for it after any submodule rewind. |

---

## 2. CI blocker — `.gitmodules` local filesystem path

Separate from the dependency-reduction classification above, one touchpoint is a
hard CI blocker regardless of what gets shed.

Status as of 2026-10-20: the local path is gone. Commit `071155c` repointed `url` to `git@github.com:pythoninthegrass/psxrecomp.git`, an SSH URL for the fork. The block below is the URL as TASK-020 found it. Whether a CI runner can clone an SSH URL (it needs a deploy key or an HTTPS override) is still open under TASK-025 AC#1, which is unticked.

```
[submodule "psxrecomp"]
 path = psxrecomp
 url = /Users/lance/git/psxrecomp
 branch = master
```

The submodule `url` is a **local filesystem path** (`/Users/lance/git/psxrecomp`).
No CI runner — and no second developer — can clone it; `git submodule update
--init` resolves it against a path that exists only on Lance's machine. Because
the runtime, the build (`runtime.cmake`), and the class-(b) tooling all live
inside this submodule, a runner that cannot clone it cannot build or test
anything.

This is tracked as **TASK-025 AC#1** ("The psxrecomp submodule's `.gitmodules`
URL points to a remote a CI runner can clone, not a local filesystem path").
TASK-025 is the cross-platform CI build-and-release task and is the correct home
for the fix. It is named here as a blocker, not fixed here — TASK-020 is
inventory-only, and this touchpoint is class (a) (the submodule is core), so the
fix is a URL change, not a removal.

Cross-reference: `backlog/tasks/task-025 - Cross-platform-CI-build-and-release-zip-smoke-test.md`.

### Working clone on another machine (until TASK-025)

Status as of 2026-10-20: `.gitmodules` now holds the SSH URL (see above), so the override below is only needed on a machine without an SSH key for GitHub, and `git submodule sync` now resets the URL to the SSH remote, not a local path. The gitlink is now `571f129`, which the local remote-tracking ref shows on `origin/task-006-devtrace-edge`, not the `c443bb9` named below.

Until TASK-025 lands, a clone on another machine (for example the Linux host `mf`) can initialize the submodule without touching `.gitmodules`, by overriding the URL in that clone's local git config: `git config submodule.psxrecomp.url https://github.com/pythoninthegrass/psxrecomp.git`, then `git submodule update --init psxrecomp`. The pinned commit `c443bb9` was only on `mini`'s unpushed `task-006-devtrace-edge` branch until 2026-10-16, when that branch was pushed to the public repo (12 commits on top of `master` at `aaf9db0`), so the public URL now works. Do not run `git submodule sync` afterwards: it resets the URL from `.gitmodules` back to the local path (set it again with `git -C psxrecomp remote set-url origin <url>` if that happens).

The gitignored files (`disc/`, `overlays/`, `saves/`, the BIOS and generated files) are not in git and have to be copied from `mini`: run `git ls-files -z --others --ignored --exclude-standard` on `mini` once in the repo root and once inside `psxrecomp/`, and use each list with `rsync -a --from0 --files-from=<list>`. Skip the macOS build output (`build-verify/`, `build-release/`, `build-recompiler/`, `psxrecomp/runtime/build-beetle/`, `psxrecomp/recompiler/build/`, `psxrecomp/tools/cycle_testrom/build/`, `__pycache__/`): rsync preserves mtimes, so a CMake build on Linux would treat the Mach-O objects as current and fail at link. Initialize the submodule before copying into it, because `git submodule update --init` refuses a non-empty `psxrecomp/`.

---

## 3. Proposed removal order

Ordered cheapest/lowest-risk first. Each item is a follow-up task sketch with
what changes and how it is verified. **No removal is performed in TASK-020.**
Verification baseline for every item is a boot-to-title-screen check (a Rule-5
screenshot, or the native debug server's screenshot/state check) before and
after; the T-A reachable-state anchors from TASK-018 are added to the replay
once they exist. Pure-docs/metadata items that the build never reads need only a
clean `cmake` configure + build to prove nothing regressed.

**Order 1 — `framework_pins.txt` (class c).** Delete the stale snapshot file.
It already disagrees with the authoritative gitlinks (`psxrecomp=54abcb70` vs the
real `c443bb9f`) and references a `recomp-ui` and `retcomm-rbengine` the repo
does not carry. The README already states the gitlinks are authoritative and
this file is optional. Change: remove the file; trim the README "Framework pins"
paragraph's reference to it. Verify: `cmake` configure + build succeeds (the
build never reads it); no screenshot needed since nothing runtime-facing changes.

Status: done in TASK-028 (`a2e707d`, #3).

**Order 2 — `retcomm` README marker blocks + `.github/raid-discord.png` (class
c).** Remove the three HTML-comment-delimited scaffold blocks (metrics badges,
Retro Launcher promo, R.A.I.D. footer) and the Discord badge image they use.
Replace with a short, accurate project description and real links if any. Change:
edit `README.md`, delete `.github/raid-discord.png`. Verify: README renders;
`cmake` build unaffected. Docs-only, no screenshot required.

Status: done in TASK-029 (`9f0d781`). `d705573` and `990a7df` then removed further scaffold and CI text from the README.

**Order 3 — `.recomp.json` + `catalog_identity.json` (class c, verify-first).**
A grep of the submodule during this inventory found both filenames referenced
**only** under `psxrecomp/tools/new_project_layout/` (the scaffold generator that
wrote them) and **not** anywhere under `psxrecomp/runtime/` — so the build and
runtime do not read them. Re-confirm that grep at removal time in case the
submodule has moved, then remove them; their disc-identity facts survive in
`disc_probe.json`. Change: delete both files after
the grep. Verify: full `cmake` configure + build, then a boot-to-title screenshot
to confirm the runtime still identifies the disc (disc identity is the one thing
these files touch, so a successful boot is the meaningful check).

Status: done in TASK-030 (`119da21`). The grep was re-run against the submodule at `571f129`: neither name is referenced under `psxrecomp/runtime/`, `psxrecomp/cmake/`, `CMakeLists.txt`, the task files, or any tooling outside `tools/new_project_layout/`; the only other hits are prose in `psxrecomp/docs/` and a `.gitignore` template. A clean configure and build succeeded, and a boot reached the title screen. The matching `.gitignore` allowlist lines were dropped afterward.

**Order 4 — `recomp-ui` vestige + README claim (class c).** Trim the README's
"built on … recomp-ui" line and the Retro-Launcher recomp-ui screenshot alt-text
to match reality (no recomp-ui here), and remove the stale `recomp-ui=<missing>`
line (folded into Order 1 if `framework_pins.txt` is already gone). Optionally
delete the commented netplay/`PSX_RECOMP_UI` blocks in `CMakeLists.txt`. Change:
`README.md`, optionally `CMakeLists.txt` comments. Verify: `cmake` configure +
build (PSX_RECOMP_UI is already forced OFF, so behaviour is unchanged); boot-to-
title screenshot as a safety net since `CMakeLists.txt` is touched.

Status: README done in TASK-031 (`6cc6e7d`, #4). The forced-OFF `PSX_RECOMP_UI` flag and the recomp-ui comments are still in `CMakeLists.txt` (the optional deletion above was not taken).

**Order 5 — `assets/psxrecomp.*` icon rename/replace (class c, one wire).** This
is last because it is the only class-(c) item the build reads. Either (a) replace
the three `psxrecomp.{ico,png,svg}` with an Azure Dreams icon under a new name and
repoint `APP_ICON` in `CMakeLists.txt`, or (b) drop the `APP_ICON` line and let
the runtime use its default. Change: `assets/`, `CMakeLists.txt` `APP_ICON`.
Verify: a **Windows** build (the only target that embeds `APP_ICON`) plus a boot-
to-title screenshot on at least one platform; confirm the window/app icon is the
new asset and the build does not error on a missing icon path. T-A anchor replay
once available, to confirm no runtime regression from the asset swap.

Status: open (TASK-032, To Do). `assets/psxrecomp.{ico,png,svg}` still exist and `APP_ICON` is still set in `CMakeLists.txt`.

**Class-(b) items — not scheduled.** `debug_client.py`, `devtrace_anchor.py`,
and `cycle_compare.py` are left calling into `psxrecomp/tools/` deliberately:
each is tightly coupled to the exact debug-server build in the submodule and
re-syncs with it (the AGENTS.md "add a command, don't printf" rule depends on
that co-evolution). Owning a copy trades a submodule path for a maintenance
burden with no boot-facing payoff. `sync_symbols.py` is already owned in
`./tools/` and needs nothing. Revisit class (b) only if the submodule is ever
pinned far enough back that the tools and server diverge, or at the 1.0 cut.

**`codegen_setup.{c,h}` — not scheduled (class a, latent).** The setup-wizard
host config is dead as configured (`PSX_SETUP_WIZARD` OFF, no
`CODEGEN_SETUP_SOURCES`) but belongs to the runtime/setup-host abstraction, which
is a 1.0 decision, not scaffold. Leave until the wizard's fate is decided.

---

## 4. Status and approval gate

This document satisfies TASK-020 AC#1 (inventory + classification), AC#2 (the
`.gitmodules` blocker, cross-referenced to TASK-025), and AC#3 (removal order
with per-item verification). Per AC#4, no removal task was to be created until Lance approved which class-(c) items to schedule.

Status as of 2026-10-20: the follow-up tasks were created (TASK-028 through TASK-032). Orders 1-4 are done (TASK-028, TASK-029, TASK-030, TASK-031). Order 5 (TASK-032, the `APP_ICON` and `assets/psxrecomp.*` icon) is open. The class-(b) tooling and `codegen_setup.*` remain unscheduled, as recommended below.

Recommended for approval as cheap and safe: Orders 1-4 (pure docs/metadata +
stale-pin cleanup, each verified by a configure/build and, where a runtime file
is touched, a boot screenshot). Order 5 (icon) is also cheap but is the only one
that changes a build input, so it warrants the explicit Windows-build + screenshot
check before it is scheduled. Class-(b) tooling and `codegen_setup.*` are
recommended to stay until 1.0.
