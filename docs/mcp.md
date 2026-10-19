# MCP debug server reference

The `psxdebug` MCP server and the TCP debug protocol it wraps. [`AGENTS.md`](../AGENTS.md) carries the short rule and links here; [`docs/development.md`](development.md) covers everything else (community walkthrough, Ghidra).

## Wire protocol (native and Beetle)

Live introspection goes through two TCP debug servers in the `psxrecomp` submodule. Both speak newline-delimited JSON and share a core command set with parallel field names, so a tool written against one works on the other by changing the port.

- Request: `{"id": N, "cmd": "<command>", ...params}`
- Success: `{"id": N, "ok": true, ...data}`
- Failure: `{"id": N, "ok": false, "error": "<msg>"}`

| Server | Default port | Source |
| --- | --- | --- |
| Native (recompiled runtime) | `4370`, set with `--debug-port` | `psxrecomp/runtime/src/debug_server.c` |
| Beetle PSX (hardware oracle) | `4380`, set with `--port` | `psxrecomp/runtime/src/beetle_debug_server.c` |

Ports are per-run, not fixed. Tasks in this repo run Beetle on `4382` and the cycle test ROM on `4600`, and paired comparison runs use other ports (see task-016), so take the port from the task notes or the process you launched.

DuckStation (`4371`) was retired as the oracle on 2026-05-05. Ignore the `--ds` flag, the `D` column, and the `pc_*` breakpoint rows in the curated inventory; they are historical. Neither live server has a mid-function PC breakpoint, because the native runtime dispatches whole recompiled functions.

## MCP server (preferred)

`scripts/debug_mcp.py` (TASK-037) wraps `scripts/debug_tcp.py`'s `DebugClient` as MCP tools (`.mcp.json.example`'s `psxdebug` entry — copy it into `.mcp.json`), so an agent can call typed tools (`ping`, `read_ram`, `write_ram`, `press`/`set_input`/`clear_input`, `input_route_*`, `savestate_*`, `wtrace_*`, `screenshot`, `overlay_*`, `launch`) plus a generic `call` pass-through and a `list_commands` discovery tool, instead of shelling out per command. Each tool takes `target` (`"native"` or `"beetle"`); the connection per target is lazy and persists across calls, preserving `DebugClient`'s `ConnectionDropped` retry-once behavior. Ports are per-run (see above), so set `DEBUG_MCP_NATIVE_PORT`/`DEBUG_MCP_BEETLE_PORT` (and `_HOST` variants) in `.mcp.json`'s `env` block or the environment before starting a session. `launch` (native only) cold-boots `build-verify/Azure_Dreams` and waits for its debug server, logging stdout/stderr to `<repo>/native_debug.log` instead of discarding them. Every tool returns `{"ok": false, "error", "error_type"}` on failure instead of raising, so a dead process or a dropped connection is visible to the caller rather than surfacing as a contentless tool-call failure. The raw `debug_client.py`/`debug_tcp.py` route below remains a fallback — e.g. for shell scripting outside an agent session, or commands the MCP server's pass-through doesn't cover.

### opencode config schema: not the same as `.mcp.json`

`.mcp.json` and `opencode.jsonc` describe the same servers in **different schemas**. Copying a `.mcp.json` entry verbatim into `opencode.jsonc` produces a server that opencode silently drops — no error, just an absent tool list, which reads as "opencode didn't load the file".

| field | `.mcp.json` (Claude) | `opencode.jsonc` |
| --- | --- | --- |
| server map | `mcpServers` | `mcp.servers` |
| `type` | absent | required, `"local"` — **omitting it drops the server** |
| `command` | string + separate `args` | one flat array (`["uv", "run", "scripts/debug_mcp.py"]`) |
| env vars | `env` | `environment` |

A string `command` plus a separate `args` array is not the OpenCode command format. Use `environment`, not Claude's `env`. OpenCode V2 timeouts are objects with positive integer millisecond fields: `startup`, `catalog`, and `execution`. Startup and catalog default to 30000; execution defaults to 12 hours. Servers connect by default; use `disabled: true` to disable one.

`opencode.jsonc` also does not expand shell-style `${VAR:-default}` in values — that string arrives literally. OpenCode's `{env:VAR}` syntax reads the service environment, replacing unset variables with empty strings; it is not a portable dotenv loader.

Current registrations: `ghidra` (persistent `AzureDreams` Ghidra project at `ghidra/projects`) and `psxdebug` (this server). `ghidra` needs `GHIDRA_INSTALL_DIR` and `GHIDRA_MCP_EXTENSION_JAR`; `psxdebug` needs the port vars below.

### Shared Ghidra `.env` settings

Copy `.env.example` to `.env` and `.mcp.json.example` to `.mcp.json` for Claude. OpenCode uses the checked-in `opencode.jsonc`. Both Ghidra entries run `scripts/ghidra_mcp_env.py` before the server command, so neither client needs to load `.env` or interpolate its values. `.env` and `.mcp.json` are gitignored.

The launcher reuses `scripts/ghidra_install_dir.py`: shell environment overrides `.env`, which overrides platform defaults (Homebrew on macOS, `~/.local/opt/ghidra/ghidra_12.1.4_PUBLIC` on Linux). The extension defaults to `ghidra/mcp-extension/GhidraMCP/lib/GhidraMCP.jar`. Values are literal strings: use absolute install paths, not `$HOME` or `~`. This `.env` configures Ghidra only; psxdebug ports remain in each client's MCP config. Do not add client-side Ghidra `env`/`environment` values unless you intend to override `.env`.

The launcher does not install Ghidra, import the project, or build the extension. Run `task re:mcp:setup` once to prepare prerequisites without starting a server. This also fixes an "Extension jar not found" startup error. Reconnect the Ghidra server after changing `.env`. Do not connect both clients simultaneously: Ghidra holds an exclusive project lock.

The short rule for which debug path to prefer is in [`AGENTS.md`](../AGENTS.md#tcp-debug-servers-native-and-beetle); the Ghidra project and its locking caveats are in [`AGENTS.md`](../AGENTS.md#ghidra) and [`docs/development.md`](development.md#ghidra).

### Recovering a failed Ghidra connection in OpenCode

OpenCode V2's shared background service can retain a failed MCP connection after its underlying cause is fixed. Starting a new chat session does not necessarily restart the server or retry that connection. In particular, an "Extension jar not found" error can remain visible after `task re:mcp:setup` has successfully built the JAR.

1. Fix the actual prerequisite failure first: run `task re:mcp:setup` with Ghidra disconnected, and confirm `ghidra/mcp-extension/GhidraMCP/lib/GhidraMCP.jar` exists.
2. In `/mcps`, select `ghidra` and reconnect it (disconnect first if necessary). This retries the process in the existing service; a new chat alone is not sufficient.
3. Alternatively, explicitly reconnect through the API from this repository's root:

   ```sh
   opencode api post "/api/experimental/mcp/ghidra/connect?location%5Bdirectory%5D=$PWD"
   opencode mcp list
   ```

   The query parameter is `location[directory]`, with brackets URL-encoded. Include the project directory: omitting it can target a different location and return `McpServerNotFoundError` even though this project's `ghidra` entry exists. URL-encode the directory value too if the checkout path contains spaces or other URL-special characters.
4. Confirm `ghidra` reports `connected`, then call `get_program_info` to verify the target is `SLUS_006.14`. A successful standalone launcher test only proves that process works; it does not repair the shared service's failed connection.

The API reconnect above recovered the stale missing-JAR failure on this project without restarting the whole service. Use `opencode service restart` only if targeted reconnection fails and broader service recovery is needed; it affects other sessions and MCP connections too.

### Output encoding: compact tabular JSON, not TOON

Every `psxdebug` tool returns compact JSON **text**, not a Python dict (`encode_result` in `scripts/debug_mcp.py`). A list of uniform dicts (`wtrace_dump` entries, `list_commands` rows) is rewritten `tabularize`-side into `{"cols": [...], "rows": [[...]]}` so field names appear once instead of once per entry, then serialized with `json.dumps(..., separators=(",", ":"))`.

This exists because the MCP SDK (`mcp/server/mcpserver/utilities/func_metadata.py:_convert_to_content`) pretty-prints (`indent=2`) any non-`str` tool return, and a `list` return is split into one pretty-printed block per item — `list_commands` used to emit one indented JSON object per command row. `wtrace_dump` is the worst case: each entry has 26 fields (`psxrecomp/runtime/src/debug_server.c:handle_wtrace_dump`), up to 2048 per call, so the per-entry field names dominate the response.

**TOON (toon-format/toon-python) was evaluated and rejected (2026-10-16) — don't relitigate without new data.** Measured with tiktoken's `o200k_base` as a stand-in for Claude's tokenizer, on 256 synthetic `wtrace_dump` entries and the real `list_commands` index:

| payload | pretty JSON (old default) | compact JSON | compact JSON, tabular (`cols`/`rows`) | TOON |
| --- | --- | --- | --- | --- |
| wtrace_dump (256 entries) | 77,895 tok | 57,141 tok | 39,550 tok | 40,044 tok |
| list_commands | 11,586 tok | 7,867 tok | 3,419 tok | 3,009 tok |
| ping | 25 tok | 16 tok | n/a | 16 tok |

The savings come from stating field names once (the tabular layout), not from TOON's syntax — compact JSON's `{"cols":[...],"rows":[...]}` matches TOON within 1-13%. TOON-python was also v0.9 beta at evaluation time, with its README recommending an install from source (a git dependency), against one more thing for a PEP 723 script to pin. Small payloads (`ping`, savestate ops, `read_ram`'s hex string) gain nothing from either encoding — there's no list of uniform records to tabularize.

Net choice: tabularize uniform lists, compact-serialize everything, skip TOON. `wtrace_dump` additionally takes a `fields` parameter to project down to just the columns a call needs (most calls want 3-4 of the 26), which saves more than any encoding change.

## Client (fallback)

```bash
python psxrecomp/tools/debug_client.py <cmd> [key=value ...]        # native, 4370
python psxrecomp/tools/debug_client.py --port 4382 <cmd>            # Beetle on the port you launched it with
python psxrecomp/tools/debug_client.py compare <cmd>                # run on both and diff
```

Commands with no bespoke CLI mapping take `key=value` arguments, which become JSON fields (integers when numeric, else strings). Every server command is reachable this way, e.g. `gpu_frame_dump frame=14528 count=65536`.

## Reference document

[`psxrecomp/docs/TCP_COMMANDS.md`](../psxrecomp/docs/TCP_COMMANDS.md) is the reference (upstream: [RetroPortingToolKit/psxrecomp](https://github.com/RetroPortingToolKit/psxrecomp/blob/master/docs/TCP_COMMANDS.md#command-inventory)). It is about 880 lines, so search it rather than reading it whole.

- Sections: `rg -n '^#{2,3} ' psxrecomp/docs/TCP_COMMANDS.md`
- One command's row: ``rg -n '^\| `<cmd>' psxrecomp/docs/TCP_COMMANDS.md``
- Coverage: the generated "Complete command index" at the bottom is the authoritative native-vs-Beetle list. The curated inventory table is hand-written and incomplete.

## Command groups

- **State:** `ping`, `get_registers`, `gpu_state`, `irq_state`, `dma_state`, `sio_state` (richer on native), `history`, `get_frame`, `frame_range` and `frame_timeseries` (max 200 frames per call).
- **Memory:** `read_ram` (up to 2 MB per response, alias `dump_ram`), `write_ram` (one byte per call, parameter `val`), `read_frame_ram` (RAM as of a past frame), `watch` and `unwatch`, `vram_peek` and `read_vram` (max 128x128).
- **Trace rings:** `wtrace_range`, `wtrace_dump`, `wtrace_clear`, `mmio_dump`, `gp1_dump` (display history), `gcp_ring` (guest-cycle profile), `devtrace_dump` (both servers), `frame_fingerprint`. Always pass `addr_lo` and `addr_hi` to `wtrace_dump`: the filter runs server-side over the full ring, and without it you see only the oldest entries of the whole ring. The MMIO ring rolls over in under a minute of gameplay, so use `gp1_dump` for display history.
- **Input:** `set_input` (PS1 inverted bitmask, 0 = pressed; holds until `clear_input`; `frames=N` auto-releases on Beetle), `press`, `clear_input`, and `input_route_*` for frame-exact replay.
- **Capture:** `screenshot` (native 15-bit VRAM, blind to effects that exist only in the hi-res mirror), `screenshot_hires` (the surface the player sees), `present_shot` (composed present surface; poll `present_shot_seq`), and `savestate` with `savestate_status` (native only).
- **Native only:** `read_scratch`, `overlay_state`, `overlay_static_entries` (which static overlay images ran), `hle_dump`, `callret_watch`, `s3_smear_watch`, `dirty_ram_stats`, `render_pass_*`, the live renderer toggles (`pgxp`, `bloom`, `scanline`, `dithering`), and `quit`.
- **Removed, still registered, always erroring:** `pause`, `continue`, `step`, `run_to_frame`. Query a ring buffer over the window of interest instead.

## Divergence hunts

1. Sync the two servers on PC and registers, not frame number. Frames drift after a single timing glitch.
2. Dump both sides over the same regions and compare `get_frame`, `gpu_state`, `irq_state`, and `read_ram`. `debug_client.py compare <cmd>` diffs automatically.
3. Find the earliest mismatch, not a later symptom. `frame_range` and `read_frame_ram` locate which frame went wrong.
4. Trace the divergent store with `watch` or `wtrace_dump`.
5. Classify it: codegen, runtime (MMIO or kernel simulation), timing (IRQ cadence), or BIOS (a hardware quirk not modeled).
6. Fix it in the correct subsystem. Beetle is the arbiter of real hardware behavior; two backends agreeing with each other proves nothing.

## When the servers can't answer

Don't fall back to `printf` or log files. `psxrecomp/CLAUDE.md` forbids `fprintf(stderr, ...)` in source outright. Instead:

1. Add a handler in `psxrecomp/runtime/src/debug_server.c`.
2. Add the matching handler in `beetle_debug_server.c` when the question needs a hardware cross-check.
3. Keep field names parallel between the two.
4. From `psxrecomp`, run `python tools/gen_tcp_commands.py` to refresh the generated index, and add a curated-inventory row if the command needs explaining.
