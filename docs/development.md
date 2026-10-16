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
|---|---|---|
| Native (recompiled runtime) | `4370`, set with `--debug-port` | `psxrecomp/runtime/src/debug_server.c` |
| Beetle PSX (hardware oracle) | `4380`, set with `--port` | `psxrecomp/runtime/src/beetle_debug_server.c` |

Ports are per-run, not fixed. Tasks in this repo run Beetle on `4382` and the cycle test ROM on `4600`, and paired comparison runs use other ports (see task-016), so take the port from the task notes or the process you launched.

DuckStation (`4371`) was retired as the oracle on 2026-05-05. Ignore the `--ds` flag, the `D` column, and the `pc_*` breakpoint rows in the curated inventory; they are historical. Neither live server has a mid-function PC breakpoint, because the native runtime dispatches whole recompiled functions.

### Client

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
- `task re:import` creates `ghidra/projects/AzureDreams.gpr` by importing `disc/SLUS_006.14` with Ghidra's generic `BinaryLoader` (Ghidra has no PS-X EXE loader) at the EXE's declared load address, processor `MIPS:LE:32:default`, then runs two pre-scripts before auto-analysis: `SetupPsxMemory.java` (renames the loaded block, adds uninitialized RAM blocks for the rest of the 2 MB window plus the scratchpad at `0x1F800000`, and recovers `$gp` — see below) and `ApplyLabels.java` (applies `labels.csv`). Only the boot EXE and the RAM map are imported; overlay bodies are not (see `overlay_captures.json` / TASK-020 inventory for a future pass).
- `task re:relabel` re-runs `ApplyLabels.java` as a post-script against the existing project after a `symbols.toml` edit, re-triggering auto-analysis.
- `task re:disasm -- <va>[,<va>...]` and `task re:decompile -- [<va>[,<va>...]]` (no args decompiles every function) query the project read-only, with `-noanalysis` so they don't re-run auto-analysis.
- The project is also a normal Ghidra GUI project — open `ghidra/projects/AzureDreams.gpr` directly, or point a Ghidra MCP server at it. `re:disasm`/`re:decompile` run `-readOnly` and work fine alongside an open GUI (verified: two concurrent headless `-readOnly` runs don't contend). `re:import`/`re:relabel` write to the project, so they take an exclusive lock; if the GUI already holds it, Ghidra refuses with `ghidra.framework.store.LockException: Unable to lock project!` and a non-zero exit — close the GUI first.
- `$gp`: the EXE header's `gp0` field is 0 in this image, so `SetupPsxMemory.java` recovers it by scanning from the entry point for the one-time `lui $gp,hi` / `addiu $gp,$gp,lo` (or `ori`) pair (`0x800339AC` in this build, `$gp = 0x80080994`) and sets it as a program-wide register value. Without this, the 1184+ gp-relative loads/stores in the image (base register 28) decompile as `gp + offset` instead of the real global addresses.
- Ghidra and its pinned JDK (`.tool-versions`: `java temurin-21.0.12+101.0.LTS`) install via `task re:_install-ghidra`/`_install-java` (Homebrew on macOS, a checksum-pinned upstream zip on Linux), both pulled in automatically as task dependencies.

### When the servers can't answer

Don't fall back to `printf` or log files. `psxrecomp/CLAUDE.md` forbids `fprintf(stderr, ...)` in source outright. Instead:

1. Add a handler in `psxrecomp/runtime/src/debug_server.c`.
2. Add the matching handler in `beetle_debug_server.c` when the question needs a hardware cross-check.
3. Keep field names parallel between the two.
4. From `psxrecomp`, run `python tools/gen_tcp_commands.py` to refresh the generated index, and add a curated-inventory row if the command needs explaining.
