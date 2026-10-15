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

### When the servers can't answer

Don't fall back to `printf` or log files. `psxrecomp/CLAUDE.md` forbids `fprintf(stderr, ...)` in source outright. Instead:

1. Add a handler in `psxrecomp/runtime/src/debug_server.c`.
2. Add the matching handler in `beetle_debug_server.c` when the question needs a hardware cross-check.
3. Keep field names parallel between the two.
4. From `psxrecomp`, run `python tools/gen_tcp_commands.py` to refresh the generated index, and add a curated-inventory row if the command needs explaining.
