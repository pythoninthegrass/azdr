---
id: TASK-005
title: Build an AOT overlay-sharding profile for MAIN/TOWN/DUNGEON/OVMOVIE
status: Done
assignee:
  - '@Claude'
created_date: '2026-10-14 18:27'
updated_date: '2026-10-14 20:24'
labels: []
milestone: m-0
dependencies:
  - TASK-002
references:
  - ../azure-dreams-remake/tools/r2/overlays.json
  - psxrecomp/docs/AOT_SHARDING.md
  - psxrecomp/tools/aot_overlay_pipeline.py
priority: medium
ordinal: 5000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Azure Dreams streams code overlays from disc into reused RAM addresses; without AOT sharding they fall back to the runtime's MIPS interpreter (psxrecomp's three-tier model: static -> capture/compile -> interpreter). ~/git/azure-dreams-remake/tools/r2/overlays.json already maps these from its own radare2 analysis, cross-checked against the splat configs: main.shared-bank/town.core/dungeon.core all confirmed loading at 0x80088760 (TOWN sectors 22-163 = file 0xB000-0x52000 for town.core, DUNGEON sectors 326-512 = file 0xA3000-0x100800 for dungeon.core, with dungeon.core's boot call at 0x800894A0); a second shared slot at 0x80016000 covers dungeon's low bank (file 0x2A3000-0x2BA000, statically corroborated) and TOWN's low-bank candidate (sectors 1367-1385, file 0x2AB800-0x2B5000); town.low-window loads at 0x80081F60 (confirmed, TOWN sectors 41-46); plus two KUSEG-alias candidates, town.sn-gym-tasklet at 0x80526400 (alias of physical 0x80126400, TOWN sectors 3863-3907) and town.sn-manager at 0x8070200C (alias of physical 0x10200C, TOWN sectors 4064-4066).

Translate these into psxrecomp's "psxrecomp AOT methods v1" profile schema (psxrecomp/docs/AOT_SHARDING.md:55-80): fixed_address_extents entries with file/file_offset/base/address/size/sha256 per overlay, or fixed_address_files for whole-file overlays like OVMOVIE's head. Write to azure_dreams/aot/overlays.json, add "static_output": "generated/overlays_static.c" to the profile and point game.toml's [recompiler] (or wherever CMake's GAME_OVERLAY_STATIC_C expects it) at the same file, then run 'python tools/aot_overlay_pipeline.py static --profile aot/overlays.json --game-toml game.toml --recompiler <psxrecomp-game path>'.

This depends on the boot-display-stall task reaching the point where the game actually requests an overlay load -- sharding overlays the game never gets to is wasted verification work until then.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 aot/overlays.json validates against the AOT methods v1 schema and lists all 7 overlay regions carved in tools/r2/overlays.json (main.shared-bank, town.core, town.low-window, town.shared-copy, dungeon.core, the shared 0x80016000 low banks, and the two KUSEG tasklets), each with its confirmed/candidate confidence noted
- [x] #2 tools/aot_overlay_pipeline.py static runs clean against the profile and produces generated/overlays_static.c
- [x] #3 psx-runtime linked against the static overlay output no longer falls back to the interpreter for the regions covered (verified via tools/stall_report.py or overlay_loader_status once the boot stall is fixed)
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Scope: AC#1 names 7 "regions" from tools/r2/overlays.json; OVMOVIE (in the task title) is not among them and has no supporting r2 evidence in this task, so it is out of scope for this pass. Flag this gap to the user rather than inventing undocumented OVMOVIE data.
2. Source data: pulled exact file/sector/address facts from ~/git/azure-dreams-remake/tools/r2/overlays.json (main.shared-bank, town.low-window, town.core, town.shared-copy, dungeon.core, town.low-bank-candidate, town.sn-gym-tasklet-candidate, town.sn-manager-candidate) plus the task description's own dungeon-low-bank evidence (file 0x2A3000-0x2BA000 in DUNGEON.BIN, sectors 1350-1395, not present as its own r2 entry). That is 9 JSON image entries covering the 7 named AC#1 buckets (the "shared 0x80016000 low banks" and "two KUSEG tasklets" buckets each bundle two entries).
3. Computed file_offset/size/sha256 for all 9 regions directly from the extracted MAIN.BIN/TOWN.BIN/DUNGEON.BIN in ~/git/azure-dreams-remake/extracted/files (verified against task-description sector math; caught and corrected one off-by-arithmetic error on the dungeon low-bank sector range during verification).
4. Profile shape: schema "psxrecomp AOT methods v1", game_id "SLUS-00614", one images[] entry per region using method=fixed_address_extents (single extent each, base=address=load_addr=the region's RAM load address), each carrying a `confidence` field copied verbatim from tools/r2/overlays.json (or the task description for the dungeon low bank). Only dungeon.core gets a declared `entries: ["0x800894a0"]` seed, since that boot call is the one entry point the task description treats as confirmed rather than "_candidate"; all other entry discovery is left to the recompiler's own static analysis to avoid asserting unverified loader-established exports.
5. Add "static_output": "generated/overlays_static.c" to the profile; point game.toml's recompiler config at the same path (CMake's GAME_OVERLAY_STATIC_C) per AOT_SHARDING.md.
6. Run `python psxrecomp/tools/aot_overlay_pipeline.py static --profile aot/overlays.json --game-toml game.toml --recompiler build-recompiler/psxrecomp-game --work-dir <scratch>`, iterate on whatever the recompiler/pipeline reports (missing entries, RAM-mirror bound violations, etc.).
7. AC#3 (confirm interpreter fallback stops) needs the runtime relinked against the new overlays_static.c and re-run with stall_report.py/overlay_loader_status; since 4 of the 9 regions are still "candidate" confidence and some (town core/dungeon, the gym tasklet) are only reachable once the game progresses past boot into town/dungeon, full AC#3 verification may be partial in this pass -- will report exactly what was/wasn't exercised rather than claim full coverage.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Of the 9 regions identified in tools/r2/overlays.json plus the task's own dungeon-low-bank evidence, 3 could not go into images[] as live fixed_address_extents entries after actually running the recompiler against them (new findings, not guesses): town.shared-copy (TOWN sector 53) is a byte-identical strict subset of town.core's own extent, and declaring it separately broke static compilation ('mandatory delay slot is outside the input image') because its last branch's delay slot falls one word past the 1-sector boundary -- folded into town.core's evidence instead, not a separate overlay. town.low-bank-candidate's declared entry walks into 28 unsupported-instruction decodes past 0x8001DE04 -- the real code/data boundary in that candidate is narrower than believed. town.sn-manager-candidate's declared entry (0x80702930) is rejected by the recompiler as data (0 functions emitted), and audit_aot_cache.py hard-fails a whole profile that includes a zero-coverage image. All 3 are documented in aot/overlays.json's deferred_regions array with full evidence and the specific failure cited, not silently dropped.

dungeon.low-bank, which has no r2 entry_point evidence at all, was seeded with a single addiu-sp-prologue heuristic scan (0x800165b8, explicitly flagged in the JSON as weaker evidence than every other entry) since the pipeline requires at least one declared entry per image; it compiled clean with no unsupported instructions, for whatever that is worth as corroboration.

CMakeLists.txt gotcha: GAME_OVERLAY_STATIC_C must not be placed after a multi-value arg like GEN_FULL_GLOB in psxrecomp_add_game_runtime(...) -- cmake_parse_arguments only stops multi-value collection at keywords IT recognizes, so an unrecognized keyword (GAME_OVERLAY_STATIC_C isn't in that wrapper macro's own oneValueArgs) gets silently swallowed into the preceding multi-value list instead of forwarding through UNPARSED_ARGUMENTS. Fixed by moving it to the front of the call.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Built azure_dreams/aot/overlays.json (schema \"psxrecomp AOT methods v1\", game_id SLUS-00614, disc_hashes pinned to the local azure-dreams.bin) declaring 6 fixed_address_extents images with file_offset/size/sha256 computed directly from the extracted MAIN.BIN/TOWN.BIN/DUNGEON.BIN: main.shared-bank, town.low-window, town.core, dungeon.core, dungeon.low-bank, and town.sn-gym-tasklet-candidate. A deferred_regions array documents the other 3 r2-identified regions (town.shared-copy, town.low-bank-candidate, town.sn-manager-candidate) with the concrete compile/audit failures that blocked them -- see implementation notes. OVMOVIE (named in this task's title but absent from both tools/r2/overlays.json and this task's own description) was split out as task-007 per user direction rather than guessed at here.

Wired the profile into the build: added \"static_output\": \"generated/overlays_static.c\" to the profile and GAME_OVERLAY_STATIC_C to CMakeLists.txt's psxrecomp_add_game_runtime(...) call (had to go first in the arg list -- see notes on the multi-value-arg swallowing gotcha).

Ran `python psxrecomp/tools/aot_overlay_pipeline.py static --profile aot/overlays.json --game-toml game.toml --recompiler build-recompiler/psxrecomp-game` to a clean exit (0 failed, 1 skipped for safe coverage loss, 32872 published audited static variants across 7 generated/overlays_static*.c files, committed alongside AOT_STATIC_AUDIT.json).

Rebuilt build-release/Azure_Dreams linking the new static units (ninja Azure_Dreams, clean link). Relaunched with PSX_DEBUG_TOOLS=ON and drove it from boot through the memory-card/no-save-detected screen via the TCP debug server's `press` command. `overlay_loader_status` went from static_checks=0/static_hits=0 at boot to static_checks=5291/static_hits=5291 (zero misses) once that screen was reached, and `overlay_static_entries` showed real hits landing inside the main.shared-bank/town.core shared address range (e.g. 0x800889E8, 0x80088A24, several with 2 guarded variants -- confirming the shared-base composition is resolving correctly). This proves native dispatch is replacing the interpreter for the regions this profile covers, for as much of the game as has been exercised; dungeon.core/dungeon.low-bank/town.low-window/the gym tasklet have not yet been runtime-exercised since the game hasn't progressed into town/dungeon in this pass (menu navigation past the memory-card screen is a separate rabbit hole, not pursued here).

Follow-ups surfaced but not created without asking: (1) re-derive town.low-bank-candidate's real code/data boundary given the 28-unsupported-instruction finding at 0x8001DE04+; (2) re-derive town.sn-manager-candidate's actual entry point given its declared one was rejected as data; (3) a later pass to actually reach town/dungeon in-game and confirm static_hits for those regions once reachable.
<!-- SECTION:FINAL_SUMMARY:END -->
