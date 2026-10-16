# Development reference

Expanded conventions and lookup recipes for this repo. [`AGENTS.md`](../AGENTS.md) carries the short rules and links here.

## Community walkthrough

[`docs/walkthrough.md`](walkthrough.md) is the BSauls GameFAQs FAQ (v3.0, updated 1999-06-23), reformatted into headed markdown so one section can be loaded without the rest. It covers item effects, per-floor monster threats, familiar raising and fusing, town build order, girlfriends, quest items, weapon and shield progression, and known game bugs. Imported from the sister `azure-dreams-remake` repo.

It is player-facing community knowledge, not a verified source of disc or executable facts. Treat a figure from it as a lead, and confirm anything load-bearing against the running game through the [TCP debug servers](#tcp-debug-servers-native-and-beetle) or against the Beetle oracle.

### Looking things up

The file is about 128 KB, so don't `Read` it whole. Search first, then read a slice.

1. List every heading with its line number: `rg -n '^#{2,5} ' docs/walkthrough.md`.
2. Or grep a specific item, monster, or keyword: `rg -n -i 'barong' docs/walkthrough.md`.
3. `Read` with `offset` and `limit` around the matched line.
4. For common lookups, the file's own Topic Index (lines 21-45) maps a topic straight to a heading anchor: controls, saving, town builds, girlfriends, tower navigation, traps, the most dangerous monster per floor, edibles, weapons, usables, balls and eggs, quest items, rare items and Barong, familiar raising and fusing, monster stats by element, familiar magic, weapon and shield progression, keeping the party alive, and programming bugs.

Item tables and monster stat blocks sit in fenced code blocks and keep the source's fixed-width column alignment. Grep the item or monster name, then read just that fence rather than the surrounding section.

The source's ASCII logo, font notice, and revision-history changelog were stripped on import; a diff-audit note at the bottom of the file records what was removed and why. Gameplay content is otherwise verbatim.

The file's original cross-references pointed at the sister repo's RetroArch tooling and `docs/reverse-engineering.md`, which do not exist here. The equivalent verification path in this repo is the TCP debug servers below.

## TCP debug servers (native and Beetle)

Live introspection goes through the two TCP debug servers in the `psxrecomp` submodule. Both speak newline-delimited JSON and share a core command set with parallel field names, so a tool written against one works on the other by changing the port.

- Request: `{"id": N, "cmd": "<command>", ...params}`
- Success: `{"id": N, "ok": true, ...data}`
- Failure: `{"id": N, "ok": false, "error": "<msg>"}`

| Server | Default port | Source |
| --- | --- | --- |
| Native (recompiled runtime) | `4370`, set with `--debug-port` | `psxrecomp/runtime/src/debug_server.c` |
| Beetle PSX (hardware oracle) | `4380`, set with `--port` | `psxrecomp/runtime/src/beetle_debug_server.c` |

Ports are per-run, not fixed. Tasks in this repo run Beetle on `4382` and the cycle test ROM on `4600`, and paired comparison runs use other ports (see task-016), so take the port from the task notes or the process you launched.

DuckStation (`4371`) was retired as the oracle on 2026-05-05. Ignore the `--ds` flag, the `D` column, and the `pc_*` breakpoint rows in the curated inventory; they are historical. Neither live server has a mid-function PC breakpoint, because the native runtime dispatches whole recompiled functions.

### MCP server (preferred)

`scripts/debug_mcp.py` (TASK-037) wraps `scripts/debug_tcp.py`'s `DebugClient` as MCP tools (`.mcp.json.example`'s `psxdebug` entry — copy it into `.mcp.json`), so an agent can call typed tools (`ping`, `read_ram`, `write_ram`, `press`/`set_input`/`clear_input`, `input_route_*`, `savestate_*`, `wtrace_*`, `screenshot`, `overlay_*`, `launch`) plus a generic `call` pass-through and a `list_commands` discovery tool, instead of shelling out per command. Each tool takes `target` (`"native"` or `"beetle"`); the connection per target is lazy and persists across calls, preserving `DebugClient`'s `ConnectionDropped` retry-once behavior. Ports are per-run (see above), so set `DEBUG_MCP_NATIVE_PORT`/`DEBUG_MCP_BEETLE_PORT` (and `_HOST` variants) in `.mcp.json`'s `env` block or the environment before starting a session. `launch` (native only) cold-boots `build-verify/Azure_Dreams` and waits for its debug server, logging stdout/stderr to `<repo>/native_debug.log` instead of discarding them. Every tool returns `{"ok": false, "error", "error_type"}` on failure instead of raising, so a dead process or a dropped connection is visible to the caller rather than surfacing as a contentless tool-call failure. The raw `debug_client.py`/`debug_tcp.py` route below remains a fallback — e.g. for shell scripting outside an agent session, or commands the MCP server's pass-through doesn't cover.

### Client (fallback)

```bash
python psxrecomp/tools/debug_client.py <cmd> [key=value ...]        # native, 4370
python psxrecomp/tools/debug_client.py --port 4382 <cmd>            # Beetle on the port you launched it with
python psxrecomp/tools/debug_client.py compare <cmd>                # run on both and diff
```

Commands with no bespoke CLI mapping take `key=value` arguments, which become JSON fields (integers when numeric, else strings). Every server command is reachable this way, e.g. `gpu_frame_dump frame=14528 count=65536`.

### Reference document

[`psxrecomp/docs/TCP_COMMANDS.md`](../psxrecomp/docs/TCP_COMMANDS.md) is the reference (upstream: [RetroPortingToolKit/psxrecomp](https://github.com/RetroPortingToolKit/psxrecomp/blob/master/docs/TCP_COMMANDS.md#command-inventory)). It is about 880 lines, so search it rather than reading it whole.

- Sections: `rg -n '^#{2,3} ' psxrecomp/docs/TCP_COMMANDS.md`
- One command's row: ``rg -n '^\| `<cmd>' psxrecomp/docs/TCP_COMMANDS.md``
- Coverage: the generated "Complete command index" at the bottom is the authoritative native-vs-Beetle list. The curated inventory table is hand-written and incomplete.

### Command groups

- **State:** `ping`, `get_registers`, `gpu_state`, `irq_state`, `dma_state`, `sio_state` (richer on native), `history`, `get_frame`, `frame_range` and `frame_timeseries` (max 200 frames per call).
- **Memory:** `read_ram` (up to 2 MB per response, alias `dump_ram`), `write_ram` (one byte per call, parameter `val`), `read_frame_ram` (RAM as of a past frame), `watch` and `unwatch`, `vram_peek` and `read_vram` (max 128x128).
- **Trace rings:** `wtrace_range`, `wtrace_dump`, `wtrace_clear`, `mmio_dump`, `gp1_dump` (display history), `gcp_ring` (guest-cycle profile), `devtrace_dump` (both servers), `frame_fingerprint`. Always pass `addr_lo` and `addr_hi` to `wtrace_dump`: the filter runs server-side over the full ring, and without it you see only the oldest entries of the whole ring. The MMIO ring rolls over in under a minute of gameplay, so use `gp1_dump` for display history.
- **Input:** `set_input` (PS1 inverted bitmask, 0 = pressed; holds until `clear_input`; `frames=N` auto-releases on Beetle), `press`, `clear_input`, and `input_route_*` for frame-exact replay.
- **Capture:** `screenshot` (native 15-bit VRAM, blind to effects that exist only in the hi-res mirror), `screenshot_hires` (the surface the player sees), `present_shot` (composed present surface; poll `present_shot_seq`), and `savestate` with `savestate_status` (native only).
- **Native only:** `read_scratch`, `overlay_state`, `overlay_static_entries` (which static overlay images ran), `hle_dump`, `callret_watch`, `s3_smear_watch`, `dirty_ram_stats`, `render_pass_*`, the live renderer toggles (`pgxp`, `bloom`, `scanline`, `dithering`), and `quit`.
- **Removed, still registered, always erroring:** `pause`, `continue`, `step`, `run_to_frame`. Query a ring buffer over the window of interest instead.

### Divergence hunts

1. Sync the two servers on PC and registers, not frame number. Frames drift after a single timing glitch.
2. Dump both sides over the same regions and compare `get_frame`, `gpu_state`, `irq_state`, and `read_ram`. `debug_client.py compare <cmd>` diffs automatically.
3. Find the earliest mismatch, not a later symptom. `frame_range` and `read_frame_ram` locate which frame went wrong.
4. Trace the divergent store with `watch` or `wtrace_dump`.
5. Classify it: codegen, runtime (MMIO or kernel simulation), timing (IRQ cadence), or BIOS (a hardware quirk not modeled).
6. Fix it in the correct subsystem. Beetle is the arbiter of real hardware behavior; two backends agreeing with each other proves nothing.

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

`task re:overlays` (a dependency of `task re:import`) decodes `overlay_captures.json` (gitignored, written by the native/Beetle debug servers — see [`docs/development.md#tcp-debug-servers-native-and-beetle`](docs/development.md#tcp-debug-servers-native-and-beetle)) via `scripts/ghidra_overlays.py` (tested by `task re:test`) into `analysis/ghidra/overlays/`: one raw `.bin` per capture plus a `manifest.csv` of `block_name,load_addr,size,bin_path,seeds`. If `overlay_captures.json` doesn't exist yet (nothing captured this session), the manifest is empty and `re:import` proceeds with resident code only.

`ImportOverlays.java` (the third pre-script in `re:import`) turns each manifest row into its own Ghidra **overlay memory block** — which Ghidra implements as its own address space, not a second block at the same address — and seeds a function at each of that capture's `seeds` addresses, the same disassemble-then-createFunction step `ApplyLabels.java` does for resident code. One space per *capture* (not per `load_addr`) is deliberate: `psxrecomp/tools/overlay_xref.py`'s own capture history shows different overlay bodies can land at the same `load_addr` across runs (e.g. two distinct bodies at one VA in Tomba 2's capture set), and a shared space would let the second import silently overwrite the first's bytes and analysis. Block names are `ovl_<load_addr>_<capture_index>` (e.g. `ovl_80002000_0`), so a `load_addr` collision just gets two differently-numbered blocks instead of one clobbering the other.

Because overlay code lives in its own address space, it isn't addressable as a bare hex VA from `task re:disasm`/`task re:decompile` — use the overlay-qualified form `<block_name>::<hex va>` instead (e.g. `task re:disasm -- ovl_80002000_0::800027b4`); see `analysis/ghidra/overlays/manifest.csv` for the block name a given `load_addr` maps to. `ExportDecompiled.java` prefixes exported filenames and `index.tsv` entries with the block name for overlay functions to avoid filename collisions with resident code or another overlay at the same offset.

**Limits:** this only covers what a capture session actually executed and recorded — the same "a lead, not a complete map" caveat `overlay_xref.py`'s own docs carry. An overlay body nobody has triggered yet during a capture run has no entry in `overlay_captures.json` and will not appear in the Ghidra project until it's captured and `re:import` is rerun.

### When the servers can't answer

Don't fall back to `printf` or log files. `psxrecomp/CLAUDE.md` forbids `fprintf(stderr, ...)` in source outright. Instead:

1. Add a handler in `psxrecomp/runtime/src/debug_server.c`.
2. Add the matching handler in `beetle_debug_server.c` when the question needs a hardware cross-check.
3. Keep field names parallel between the two.
4. From `psxrecomp`, run `python tools/gen_tcp_commands.py` to refresh the generated index, and add a curated-inventory row if the command needs explaining.

### TASK-018: room-loaded signal

`0x8008333C` is a room-loaded gate: zero while a room's data is streaming in from CD, set to a nonzero pointer once the room's overlay has finished loading and its entity table is ready. `FUN_80040cbc` (the CD room loader, indexed by a room number into a table at `0x8006CE80`, stride 12) clears it before issuing `make_cd_read_descriptor`/`cd_command_enqueue` reads; room-init code running out of dynamically-loaded overlay memory (outside the static EXE image, so invisible to the Ghidra project and to `overlay_xref.py`'s capture-based search) sets it once loading completes. `FUN_800400b8` gates per-frame room/entity processing on it being nonzero.

Found 2026-10-16 (TASK-018 session 2) via Ghidra decompilation of `FUN_80040cbc`/`FUN_800400b8` plus a `wtrace_range` scoped to `0x80083270-0x80083400` across a confirmed working house-interior doorway transition (from the TASK-010 slot-0 house savestate: DOWN, LEFT x3, UP, RIGHT+UP x2). This corrects TASK-010 SESSION 3's theory that the hero position freezing at `0x80083218` meant a stuck scene transition — the hero was never moving because it was blocked by room geometry (a wall spanning the full width of the room), not because of a transition bug; the real doorway is in the room's top-left corner and requires a specific route. Full investigation notes: TASK-018's Backlog task record.

Anchor/script consumers (`scripts/anchors.py`) should wait on this flag transitioning (clear, then nonzero again) after triggering a transition, instead of a blind frame count, the same way `settle_guard()` already waits on the position table after a savestate load.

Session 3 found an earlier, better signal: `0x80082E68`/`0x80082E6E` (destination room id / transition-pending flag) are written synchronously the instant the player's position overlaps a door's trigger volume, well before `0x8008333C` flips (that only happens once the CD read for the new room finishes). Found via `wtrace_range` scoped to `0x80082E60-0x80082E80` across the same doorway crossing. Full notes: TASK-018's Backlog task record.

Driving the approach itself needs `input_route_*` (`debug_tcp.py`'s `input_route_append`/`input_route_start(at_frame=...)`), not `press()`: `press()` times its hold in wall-clock seconds, so the exact guest frame the route starts on drifts run to run and the doorway crossing became non-deterministic. Pinning `input_route_start`'s `at_frame` to a fixed offset from the post-savestate-load frame count makes the approach itself reproducible (confirmed: the same route lands at the identical pre-trigger position (785, 605) across repeated runs), but actually crossing the trigger from that exact, pinned alignment has not reproduced yet -- it did cross intermittently under `press()`'s wall-clock jitter, which suggests either a second input-timing variable not yet pinned, or the trigger box requires an approach angle this route doesn't hit when fully deterministic. Open for the next session.

Session 4 (2026-10-16) found and fixed the real cause: the diagonal hold `BTN_RIGHT & BTN_UP` does not reliably produce diagonal movement at all -- confirmed live, one run moved only X, another only Z, independent of timing precision. Replacing the diagonal hold with discrete cardinal presses (`DOWN, LEFT x3, UP, RIGHT x2, UP` from slot 0's spawn, each a `press()`/`input_route` step of its own) crosses the doorway deterministically; reproduced twice from a fresh slot-0 load with identical screenshots both times. `step_through_house_doorway()` in `scripts/anchors.py` now uses this route.

Important scope correction: the room this doorway leads to is **not** the exterior street. It is the game's opening flashback sequence (walkthrough.md's "Begining": an angel scene, then a childhood-home scene with the hero's family, before the father disappears and the hero sets out to the tower) rendered as free-roam rooms rather than a scripted cutscene. Topology mapped this session, all via the same cardinal-only input style: spawn room (TASK-010 slot 0) -> [DOWN, LEFT x3, UP, RIGHT x2 (caps at wall), UP] -> a pentagram-floor "heaven/angel" room -> [UP] -> a bedroom with the hero's family visible behind an uncrossable wall (no reachable path or `CROSS`-interact trigger found from the walkable side this session). `DOOR_PENDING_FLAG_ADDR`/`ROOM_LOADED_ADDR` both fire correctly across these transitions, confirming they are real engine-level room loads, not animation. The exterior street anchor still requires finding this flashback sequence's actual exit (likely gated by a dialogue/cutscene advance near the family group, not a walkable corridor) -- not yet found.
