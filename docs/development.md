# Development reference

Expanded conventions and lookup recipes for this repo. [`AGENTS.md`](../AGENTS.md) carries the short rules and links here.

## Community walkthrough

[`docs/walkthrough.md`](walkthrough.md) is the BSauls GameFAQs FAQ (v3.0, updated 1999-06-23), reformatted into headed markdown so one section can be loaded without the rest. It covers item effects, per-floor monster threats, familiar raising and fusing, town build order, girlfriends, quest items, weapon and shield progression, and known game bugs. Imported from the sister `azure-dreams-remake` repo.

It is player-facing community knowledge, not a verified source of disc or executable facts. Treat a figure from it as a lead, and confirm anything load-bearing against the running game through the [TCP debug servers](mcp.md) or against the Beetle oracle.

### Looking things up

The file is about 128 KB, so don't `Read` it whole. Search first, then read a slice.

1. List every heading with its line number: `rg -n '^#{2,5} ' docs/walkthrough.md`.
2. Or grep a specific item, monster, or keyword: `rg -n -i 'barong' docs/walkthrough.md`.
3. `Read` with `offset` and `limit` around the matched line.
4. For common lookups, the file's own Topic Index (lines 21-45) maps a topic straight to a heading anchor: controls, saving, town builds, girlfriends, tower navigation, traps, the most dangerous monster per floor, edibles, weapons, usables, balls and eggs, quest items, rare items and Barong, familiar raising and fusing, monster stats by element, familiar magic, weapon and shield progression, keeping the party alive, and programming bugs.

Item tables and monster stat blocks sit in fenced code blocks and keep the source's fixed-width column alignment. Grep the item or monster name, then read just that fence rather than the surrounding section.

The source's ASCII logo, font notice, and revision-history changelog were stripped on import; a diff-audit note at the bottom of the file records what was removed and why. Gameplay content is otherwise verbatim.

The file's original cross-references pointed at the sister repo's RetroArch tooling and `docs/reverse-engineering.md`, which do not exist here. The equivalent verification path in this repo is the TCP debug servers below.

## MCP debug server and TCP protocol

See [`docs/mcp.md`](mcp.md): the native/Beetle TCP wire protocol, the `psxdebug` MCP server (`scripts/debug_mcp.py`) including its compact-tabular-JSON-vs-TOON output-encoding decision, the `debug_client.py` fallback, `TCP_COMMANDS.md`, command groups, divergence hunts, and how to extend a server when it can't answer a question.

## Running the native runtime

`task run` launches `build-verify/Azure_Dreams` windowed with the debug server on `:4370` and logs to `native_debug.log` (gitignored, overwritten each launch). The `psxdebug` MCP's `launch` tool and `scripts/anchors.py` start it headless instead.

`taskfile.yml` loads `.env` with `dotenv`, and the `run` task sets `PSX_BIOS_HLE` (default `0`: recompiled BIOS and the real boot intro) and `PSX_DEV_INPUT` (default `1`: the keyboard and every connected gamepad drive P1) through a task-level `env` with template fallbacks. Precedence is the shell, then `.env`, then the default. The `env` must be task-level: a root-level `env` or `vars` entry is evaluated before `.env` loads and ignores it.

`PSX_DEV_INPUT` is needed because this build does not define `PSX_DEBUG_TOOLS`, so P1 defaults to the keyboard alone with exclusive per-port routing, and `--no-launcher` skips the launcher step that would otherwise assign a gamepad. Without it a paired controller does nothing. It is a runtime env var, so no rebuild is needed. Do not set `[controller] p1_device = "auto"` in `game.toml`: that makes routing controller-only for every user.

## Ghidra

Static analysis for resident main-program code that `psxrecomp/tools/overlay_xref.py` can't reach — it only indexes captured overlay bodies, so a question about always-resident code (the common case) is a dead end there. `taskfiles/re.yml` (included from `taskfile.yml` as `re`) drives headless Ghidra against a persistent, gitignored project.

- `task re:labels` regenerates `analysis/ghidra/labels.csv` from `symbols.toml` and `seeds/ghidra_funcs.txt` (`scripts/ghidra_labels.py`, tested by `task re:test`). A `symbols.toml` entry inside the boot EXE's text range becomes a `func` row (labeled, disassembled, turned into a function) unless it carries `kind = "data"`; an entry outside that range, or marked `kind = "data"`, becomes a label-only `data` row. Seeds (`seeds/ghidra_funcs.txt`) become unnamed `func` rows.
- `task re:import` creates `ghidra/projects/AzureDreams.gpr` by importing `disc/SLUS_006.14` with Ghidra's generic `BinaryLoader` (Ghidra has no PS-X EXE loader) at the EXE's declared load address, processor `MIPS:LE:32:default`, then runs three pre-scripts before auto-analysis: `SetupPsxMemory.java` (renames the loaded block, adds uninitialized RAM blocks for the rest of the 2 MB window plus the scratchpad at `0x1F800000`, and recovers `$gp` — see below), `ApplyLabels.java` (applies `labels.csv`), and `ImportOverlays.java` (loads captured overlay bodies — see below).
- `task re:relabel` re-runs `ApplyLabels.java` as a post-script against the existing project after a `symbols.toml` edit, re-triggering auto-analysis.
- `task re:disasm -- <va>[,<va>...]` and `task re:decompile -- [<va>[,<va>...]]` (no args decompiles every function) query the project read-only, with `-noanalysis` so they don't re-run auto-analysis. A `<va>` is a bare hex VA (`80033930`) for resident code, or `<overlay_block_name>::<hex va>` (e.g. `ovl_80002000_0::800027b4`) for overlay code; see below for block names.
- The project is also a normal Ghidra GUI project — open `ghidra/projects/AzureDreams.gpr` directly, or query it from an agent session via the `ghidra` MCP server (`.mcp.json`, gitignored — copy `.mcp.json.example`; headless `ghidra-mcp` from [LaurieWired/GhidraMCP](https://github.com/LaurieWired/GhidraMCP), pinned to tag `2.0`) instead of running one-shot `re:disasm`/`re:decompile` commands. It exposes `decompile_function_by_address`, `get_xrefs_to`, `list_functions`, etc. over MCP, backed by the same `AzureDreams` project — a probe against `0x800339ac` returned the already-labeled `psx_startup` function, confirming it reads real project state (labels, overlays) rather than a fresh re-analysis. `re:disasm`/`re:decompile` run `-readOnly` and work fine alongside an open GUI (verified: two concurrent headless `-readOnly` runs don't contend). `re:import`/`re:relabel` write to the project, so they take an exclusive lock; if the GUI already holds it, Ghidra refuses with `ghidra.framework.store.LockException: Unable to lock project!` and a non-zero exit — close the GUI first. **The `ghidra` MCP server also takes an exclusive project lock for as long as it's connected** (verified: `task re:disasm` fails with the same `LockException` while it's running), unlike the GUI/`-readOnly` case above — disconnect the MCP server (end the Claude Code session, or stop a manually-run `task re:mcp`) before running `re:import`/`re:relabel`/`re:disasm`/`re:decompile`, or before opening the GUI.
  - Setup: `task re:mcp` builds the `GhidraMCP.jar` extension (gitignored, under `ghidra/mcp-extension/`, pinned to the same `2.0` tag via `GHIDRA_MCP_REF` in `taskfiles/re.yml`) and runs the server in the foreground for ad hoc testing outside Claude Code. `.mcp.json`'s `ghidra` entry runs the same `uvx --from "ghidra-mcp[headless] @ git+https://github.com/LaurieWired/GhidraMCP@2.0" ghidra-mcp --headless ...` command over stdio so Claude Code starts/stops it per session — no persistent port to manage. `ghidra-mcp` reads two env vars directly instead of needing `--ghidra-install-dir`/`--extension-jar` flags: `GHIDRA_INSTALL_DIR` (consulted by `pyghidra` itself) and `GHIDRA_MCP_EXTENSION_JAR` (`src/ghidra_mcp/headless.py`). `.mcp.json`'s `env` block sets both — `GHIDRA_INSTALL_DIR` as `${GHIDRA_INSTALL_DIR:-/opt/homebrew/opt/ghidra/libexec}`, which Claude Code expands at launch (falling back to the macOS Homebrew path only if the shell that started Claude Code didn't already export one, e.g. on Linux). `scripts/ghidra_install_dir.py` resolves the same var (python-decouple: `.env` or the environment overrides its OS-based default) for Taskfile/script use, so both layers share the one name and the Homebrew-vs-Linux branch lives in one place.
  - Headless `ghidra-mcp` runs Ghidra in-process via PyGhidra and additionally starts the GhidraMCP HTTP backend plugin on an OS-assigned loopback port per run (visible in its startup log, e.g. `Serving SLUS_006.14 on http://127.0.0.1:63503/`) — there's no fixed port to pick or collide with `--ghidra-server`'s GUI-mode default of 8080.
- `$gp`: the EXE header's `gp0` field is 0 in this image, so `SetupPsxMemory.java` recovers it by scanning from the entry point for the one-time `lui $gp,hi` / `addiu $gp,$gp,lo` (or `ori`) pair (`0x800339AC` in this build, `$gp = 0x80080994`) and sets it as a program-wide register value. Without this, the 1184+ gp-relative loads/stores in the image (base register 28) decompile as `gp + offset` instead of the real global addresses.
- Ghidra and its pinned JDK (`.tool-versions`: `java temurin-21.0.12+101.0.LTS`) install via `task re:_install-ghidra`/`_install-java` (Homebrew on macOS, a checksum-pinned upstream zip on Linux), both pulled in automatically as task dependencies.

### PsyQ signature matching (ghidra_psx_ldr)

TASK-036 evaluated [`lab313ru/ghidra_psx_ldr`](https://github.com/lab313ru/ghidra_psx_ldr) as a way to auto-identify statically-linked PsyQ SDK/BIOS functions instead of hand-guessing them into `symbols.toml`. It found ~400 plausible matches in the boot EXE alone (vs. 16 identified by hand at the time), with 16/16 agreement against the existing hand-identified set — worth re-running whenever overlay coverage grows. It is **not** wired into `task re:import`: it requires its own loader and a custom `PSX:LE:32:default` Sleigh language, a different import path from the `BinaryLoader` + `MIPS:LE:32:default` project above, so running it means a disposable scratch project, not the committed `AzureDreams.gpr`.

To reproduce:

1. Find the release asset matching the installed Ghidra version (`ghidra --version` or `brew list --versions ghidra`) from the [releases page](https://github.com/lab313ru/ghidra_psx_ldr/releases) — e.g. `ghidra_12.1.4_PUBLIC_<date>_ghidra_psx_ldr.zip` for Ghidra 12.1.4. Download it and unzip the single top-level `ghidra_psx_ldr/` folder straight into the Ghidra install's `Ghidra/Extensions/` directory (`$(brew --prefix ghidra)/libexec/Ghidra/Extensions/` on a Homebrew install). No restart/registration step needed beyond that.
2. Build a scratch project directory *outside* `ghidra/projects/` (anywhere under your scratchpad is fine) and import the boot EXE **without** specifying `-loader` explicitly — the extension's `PsxLoader` auto-registers and wins the match on the `PS-X EXE` magic, so an explicit `-loader "PSX Executables Loader"` string can fail with `Invalid loader name specified` depending on class-search timing; letting `analyzeHeadless` auto-select avoids that:
   ```
   analyzeHeadless <scratch-project-dir> <project-name> \
     -import disc/SLUS_006.14 -overwrite
   ```
   Auto-analysis runs the extension's own "PsyQ Signatures" analyzer alongside the standard ones (~60s for this binary) and auto-detects the PsyQ version from a byte signature in the binary's startup code (found `4.0.0` for this game — consistent with AD-009.04/AD-010's independent bracketing of the SDK to "~Q1 1997, pre-4.5" in the sibling azure-dreams-remake project).
3. Pull the result out with a short post-script against the same project (`-process <project-name> -noanalysis -scriptPath <dir> -postScript DumpNamedFuncs.java`) that iterates `currentProgram.getFunctionManager().getFunctions(true)` and prints any name not prefixed `FUN_`/`LAB_`/`SUB_`. Two categories of noise to filter out before trusting a count: generic `*_OBJ_<offset>` placeholders (a module matched but the specific function inside it didn't), and a synthetic `0x2000xxxx`-range GTE-macro pseudo-segment the loader injects for coprocessor instructions — neither is a real resident-code address.
4. Diff the filtered name/address list against `symbols.toml`'s existing PsyQ-attributed `[[func]]` entries (`rg -n -B3 'name = "PsyQ' symbols.toml` to get their `pc` values) to measure overlap before merging anything in. Treat new hits the same confidence tier as the existing `identified-local-sdk`/`external-candidate` entries (static signature evidence, not auto-upgraded to `confirmed`) — same rule the sibling azure-dreams-remake project's `tools/psyq_signature_scan.py` pass (AD-009.04) follows.

Stock Ghidra ships zero PSX/MIPS FID (`.fidb`) databases (only MSVC ones under `Ghidra/Features/FunctionID/data/`), so this JSON-signature extension is the only usable off-the-shelf path currently known for this SDK version range.

### Overlay import

`task re:overlays` (a dependency of `task re:import`) decodes `overlay_captures.json` (gitignored, written by the native/Beetle debug servers — see [`docs/mcp.md`](mcp.md)) via `scripts/ghidra_overlays.py` (tested by `task re:test`) into `analysis/ghidra/overlays/`: one raw `.bin` per capture plus a `manifest.csv` of `block_name,load_addr,size,bin_path,seeds`. If `overlay_captures.json` doesn't exist yet (nothing captured this session), the manifest is empty and `re:import` proceeds with resident code only.

`ImportOverlays.java` (the third pre-script in `re:import`) turns each manifest row into its own Ghidra **overlay memory block** — which Ghidra implements as its own address space, not a second block at the same address — and seeds a function at each of that capture's `seeds` addresses, the same disassemble-then-createFunction step `ApplyLabels.java` does for resident code. One space per *capture* (not per `load_addr`) is deliberate: `psxrecomp/tools/overlay_xref.py`'s own capture history shows different overlay bodies can land at the same `load_addr` across runs (e.g. two distinct bodies at one VA in Tomba 2's capture set), and a shared space would let the second import silently overwrite the first's bytes and analysis. Block names are `ovl_<load_addr>_<capture_index>` (e.g. `ovl_80002000_0`), so a `load_addr` collision just gets two differently-numbered blocks instead of one clobbering the other.

Because overlay code lives in its own address space, it isn't addressable as a bare hex VA from `task re:disasm`/`task re:decompile` — use the overlay-qualified form `<block_name>::<hex va>` instead (e.g. `task re:disasm -- ovl_80002000_0::800027b4`); see `analysis/ghidra/overlays/manifest.csv` for the block name a given `load_addr` maps to. `ExportDecompiled.java` prefixes exported filenames and `index.tsv` entries with the block name for overlay functions to avoid filename collisions with resident code or another overlay at the same offset.

**Limits:** this only covers what a capture session actually executed and recorded — the same "a lead, not a complete map" caveat `overlay_xref.py`'s own docs carry. An overlay body nobody has triggered yet during a capture run has no entry in `overlay_captures.json` and will not appear in the Ghidra project until it's captured and `re:import` is rerun.

### TASK-018: room-loaded signal

`0x8008333C` is a room-loaded gate: zero while a room's data is streaming in from CD, set to a nonzero pointer once the room's overlay has finished loading and its entity table is ready. `FUN_80040cbc` (the CD room loader, indexed by a room number into a table at `0x8006CE80`, stride 12) clears it before issuing `make_cd_read_descriptor`/`cd_command_enqueue` reads; room-init code running out of dynamically-loaded overlay memory (outside the static EXE image, so invisible to the Ghidra project and to `overlay_xref.py`'s capture-based search) sets it once loading completes. `FUN_800400b8` gates per-frame room/entity processing on it being nonzero.

Found 2026-10-16 (TASK-018 session 2) via Ghidra decompilation of `FUN_80040cbc`/`FUN_800400b8` plus a `wtrace_range` scoped to `0x80083270-0x80083400` across a confirmed working house-interior doorway transition (from the TASK-010 slot-0 house savestate: DOWN, LEFT x3, UP, RIGHT+UP x2). This corrects TASK-010 SESSION 3's theory that the hero position freezing at `0x80083218` meant a stuck scene transition — the hero was never moving because it was blocked by room geometry (a wall spanning the full width of the room), not because of a transition bug; the real doorway is in the room's top-left corner and requires a specific route. Full investigation notes: TASK-018's Backlog task record.

Anchor/script consumers (`scripts/anchors.py`) should wait on this flag transitioning (clear, then nonzero again) after triggering a transition, instead of a blind frame count, the same way `settle_guard()` already waits on the position table after a savestate load.

Session 3 found an earlier, better signal: `0x80082E68`/`0x80082E6E` (destination room id / transition-pending flag) are written synchronously the instant the player's position overlaps a door's trigger volume, well before `0x8008333C` flips (that only happens once the CD read for the new room finishes). Found via `wtrace_range` scoped to `0x80082E60-0x80082E80` across the same doorway crossing. Full notes: TASK-018's Backlog task record.

Driving the approach itself needs `input_route_*` (`debug_tcp.py`'s `input_route_append`/`input_route_start(at_frame=...)`), not `press()`: `press()` times its hold in wall-clock seconds, so the exact guest frame the route starts on drifts run to run and the doorway crossing became non-deterministic. Pinning `input_route_start`'s `at_frame` to a fixed offset from the post-savestate-load frame count makes the approach itself reproducible (confirmed: the same route lands at the identical pre-trigger position (785, 605) across repeated runs), but actually crossing the trigger from that exact, pinned alignment has not reproduced yet -- it did cross intermittently under `press()`'s wall-clock jitter, which suggests either a second input-timing variable not yet pinned, or the trigger box requires an approach angle this route doesn't hit when fully deterministic. Open for the next session.

Session 4 (2026-10-16) found and fixed the real cause: the diagonal hold `BTN_RIGHT & BTN_UP` does not reliably produce diagonal movement at all -- confirmed live, one run moved only X, another only Z, independent of timing precision. Replacing the diagonal hold with discrete cardinal presses (`DOWN, LEFT x3, UP, RIGHT x2, UP` from slot 0's spawn, each a `press()`/`input_route` step of its own) crosses the doorway deterministically; reproduced twice from a fresh slot-0 load with identical screenshots both times. `step_through_house_doorway()` in `scripts/anchors.py` now uses this route.

Important scope correction: the room this doorway leads to is **not** the exterior street. It is the game's opening flashback sequence (walkthrough.md's "Begining": an angel scene, then a childhood-home scene with the hero's family, before the father disappears and the hero sets out to the tower) rendered as free-roam rooms rather than a scripted cutscene. Topology mapped this session, all via the same cardinal-only input style: spawn room (TASK-010 slot 0) -> [DOWN, LEFT x3, UP, RIGHT x2 (caps at wall), UP] -> a pentagram-floor "heaven/angel" room -> [UP] -> a bedroom with the hero's family visible behind an uncrossable wall (no reachable path or `CROSS`-interact trigger found from the walkable side this session). `DOOR_PENDING_FLAG_ADDR`/`ROOM_LOADED_ADDR` both fire correctly across these transitions, confirming they are real engine-level room loads, not animation. The exterior street anchor still requires finding this flashback sequence's actual exit (likely gated by a dialogue/cutscene advance near the family group, not a walkable corridor) -- not yet found.

### TASK-018: room-warp staging

Found 2026-10-19 (TASK-018 session 6) via Ghidra decompilation of the room-change chain plus `wtrace_range`/`fntrace_arm` on the native server. The engine's "go to room" entry is `FUN_80041094(room, a, b, c, d)`: it calls `FUN_80040aa0(room)` (stages `0x80082E68` = room and sets `0x80082E6E` = 1, plus music/bank side effects) and stores `a`/`b`/`c`/`d` at `0x80082E70`/`72`/`74`/`76`. `FUN_8003baf8` (the door-descriptor processor) calls it with `a` and `b` as X and Z (descriptor offsets plus a table entry in streamed RAM), `c` = 0, and `d` = `DAT_80082E76 ^ 1`, so the first three slots are X, Z, height. `0x80082E76` is not a plain facing field: `FUN_8003b470` reads its bits (0x4000, 0x8000, 4, 2) to choose the new-game/load start path, so a warp must leave it alone.

The per-frame state handler `FUN_80041be4` polls `0x80082E6E`; when set it installs `FUN_80041c64`, which calls `FUN_80040b88` then the consumer `FUN_80040bb4`. The consumer copies the room id to `0x80082E6B`, runs the CD room loader `FUN_80040cbc` (which clears `0x8008333C`, the signal `wait_for_room_load` waits on), then clears `0x80082E6E`, `0x80082E68` and the staging slots at `0x8008322C`/`0x80083270`/`0x800832B4`/`0x800832F8`. A raw write of coords, then room, then the flag (last) therefore enters the real load path; `anchors.warp_to_room()` does exactly that. `FUN_80040aa0` also refuses to stage while `0x80082E68` == 3, and room 5/6 have extra side effects that a raw write skips.

Live results from the TASK-010 slot 0 house state (last room `0x17`, hero at (942, 607)): a warp to room `0x0C` completes a full room reload (fade in, NPCs gone) but the staged coords have no effect. The hero lands at (656, 736) for every coord input tried, because the room's own entry code immediately calls a resident helper at `0x800B946C` that issues `FUN_80041094(0x17, 0, 0, 0, ...)` (confirmed by `fntrace_arm` on `0x80041094`: `ra` = `0x800B9498`, `a0` = 0x17), which overwrites the staged coords with zeros and loads room 0x17 again. So at least some rooms redirect on entry and the hero position comes from that room's own spawn data, not from the staged coords.

Warping to room ids 1, 2 and 3 from slot 0 never completes (`0x8008333C` does not cycle within 5 s), and warping to room 4 killed the native process. Do not sweep room ids blindly: ids 1 and `0x1A`-`0x1D` are bank 4 entries (the dungeon path in `FUN_80040cbc`) and others need descriptor state that only `FUN_8003baf8` sets (`0x8006ADF0`-`0x8006AE18`). The room table is at `0x8006CE80`, stride 12, first u16 = bank type (0 none, 1/2 normal, 3, 4 dungeon).

### TASK-018: tower 2F anchor

`scripts/anchors.py goto tower2f` reaches tower 2F from a cold headless boot by continuing a memory card, not by walking the opening. It is a natural game load of a real in-game elevator save, not a warp or a staged state.

- Card: `scripts/fixtures/card1_tower2f.mcd`, copied fresh to `saves/anchors/card/card1.mcd` on every run and passed with `--memcard-dir`. The runtime also puts savestates under `saves/anchors/card/scph1001/`, so anchor slots never collide with the exploration slots in `saves/scph1001/`.
- A Continue rewrites the card (bytes at `0x2200`, `0x2204` and `0x2208` of the image), and a Continue from the rewritten card lands in the opening house (room `0x17`, bank `0x01`, Nico saying "Get up!"). Never reuse a card after a boot, and never refresh the fixture from `saves/card1.mcd` after a Continue.
- Route: one `input_route` pinned with `at_frame=TITLE_SKIP_FRAME` (frame 2000 from boot), built by `continue_from_card_route()`. Headless runs far faster than real time (about 350 frames per second), so every wait is counted in frames. Measured screens, in boot frames: Konami logo until about 1600, intro cutscene from about 1650 (a CROSS during the logo does nothing), title logo about 2360, menu fully drawn about 2600, slot picker about 130 frames after Continue (black until then), save list about 120 frames after the slot confirm (card read "Please wait"), then "Loading..." and NOW LOADING, tower up at about frame 4170.
- Ready signal: staging room byte `0x80082E6B` is `0x11`, `0x8008333C` is nonzero, and the hero position mirror at `0x80083218` is nonzero. The first two go ready before the hero is placed, and `settle_guard` passes on a stable all-zero mirror, so a savestate taken on them restores a half-loaded room. `wait_for_hero_placed()` closes that gap.
- Resulting state (identical across cold boots): staging region `0x80082E60` = `...0211...05` (bank `0x02`, room `0x11`, shell `0x05`), `0x8008333C` = `0x800EA000`, position mirror bytes `2006e008`, the Kewne record at `0x800E3E78` populated, LV 1, HP 8/16, money 0, floor 2F.
- Determinism: the staging region, loaded flag, position mirror, Kewne record and visible map matched across repeated cold boots (3 runs on the clean card, plus a slot reload after each of two `goto` runs). The saved frame is not identical across boots, because readiness is polled on wall-clock time, so the "The Monster Tower 2F" banner is at a different point in its animation. Anchor consumers should compare state words, not screenshot bytes.
- Consumers relaunch with `--memcard-dir saves/anchors/card`, load slot 4 through `load_savestate()` (which waits for the savestate generation counter), then run `settle_guard()`.

### TASK-018: street warp

`anchors.warp_to_street()` reaches the street (shell `0x0B`, real room `0x16`, hero at (`0xE00`, `0xE20`)) from a state whose room module is running, by writing the descriptor state `FUN_8003baf8` would have set and then staging the shell-room warp. It replaces the earlier 64-byte copy from a street dump.

`FUN_8003baf8(descriptor)` records the door it is processing in a small block at `0x8006ADE0`. Of the 16 words there, 9 differ between the house and the natural street. A bisect (load the house, copy a subset from the street state, stage the same warp, judge by the hero landing at (`0xE00`, `0xE20`) in room `0x16`) shows only three words matter, and the minimal set was confirmed on a second run:

| Address | Value | Meaning |
| --- | --- | --- |
| `0x8006ADF0` | `0x800812F8` | Callback pointer; the function sets this default for any shell other than `0x0C` |
| `0x8006ADFC` | `0x800D2670` | Pointer to this door's entry in the per-room door table (`0x800D2650 + index * 0x20` for shell `0x0B`, so index 1); the table base is `0x800D2FC0` for other shells |
| `0x8006AE00` | `0x03200180` | Descriptor X/Z offsets, s16 `0x0180` and `0x0320` |

With none of the three, room `0x16` loads and `0x8008333C` cycles, but the hero stays at the old position (the NOW LOADING stall). Each value matters, not only being nonzero: zeroing any word stalls, and pointing `0x8006ADFC` at table index 0 (`0x800D2650`) stalls. Why index 1 and the exact offsets matter is not understood.

Verified live (`warp_to_street`, state words compared with the natural street in exploration slot 7, same staging region, loaded flag `0x80162004` and position mirror): from the post-angel-scene house states (slots 5 and 6, slot 6 twice). The loaded screen matches the natural street.

Limits:

- It needs a running room module. From the name-entry state (slot 3) the hero position and room byte read as success, but the screen is corrupted video garbage. Location alone is not proof, so check the screen too.
- It is a staged state. Story and party flag parity with the natural street is not established. Slot 6 comes from after the scripted exit, so the warp inherits that story state.
- Savestate slot 4 (exploration) never applied in repeated attempts (`pending` stayed set past 5 s); this is a load issue, not a warp issue.
- It is only part of a cold-boot anchor; `anchors.py goto street` supplies the rest, below.

### TASK-018: street anchor

`anchors.py goto street` cold-boots headless on `saves/anchors/card` (the tower fixture card is copied in, which the route tolerates), plays the opening with one frame-pinned `input_route` started at boot frame 2000, then runs `warp_to_street()` and saves slot 3 plus `saves/anchors/street.png`. It is a staged state: the story state is whatever the opening cutscenes leave, then a warp, not a walk out of the front door.

Route, built by `new_game_route()` (frames relative to the first CROSS, which skips the intro cutscene):

- CROSS skips the cutscene; the menu is fully drawn about 600 frames later; DOWN then CROSS selects New Game (the same menu timing as the Continue route).
- NOW LOADING lasts about 470 frames, then the angel scene opens ("Oh, you're awake.").
- Nine CROSS presses 90 frames apart carry the angel dialogue to "Have you decided on a name?", and a name panel (ABC / 123 / DIC / CLR / END) opens with the default name "Koh" and its cursor on ABC. END is four DOWN presses and a CROSS, then CROSS answers "Is that okay? [Yes.] [No.]" with Yes (the default). The route keeps the default name on purpose: the ABC grid's cursor behaviour could not be modelled reliably (after a letter is typed the ring appears to snap to the left of its row, and the name field lags), and the hero name does not affect the warp or the anchor state.
- The angel scene, the birth scene with Wreath ("His name is Koh"), an outdoor scene with Nico and Guy, and scenes in the house with Wreath and Jorda all advance on CROSS. Control returns in the opening house about 13,100 frames after the first CROSS (room `0x17`, bank `0x01`, hero near (`0x0280`, `0x0300`)). CROSS presses in the free room do nothing visible, so the route keeps pressing for a 1,500 frame margin.
- The route is cold-boot deterministic only because every press is frame-pinned: headless frames are exact, so the same press lands on the same dialogue state every boot.

Verified live: two cold boots, then a relaunch on the same dir and a load of slot 3 after each. Both restored the natural street values: staging region `...0116...0b` (bank `0x01`, room `0x16`, shell `0x0B`), `0x8008333C` = `0x80162004`, position mirror bytes `000e200e`. The screen matches the natural street (exploration slot 7).
