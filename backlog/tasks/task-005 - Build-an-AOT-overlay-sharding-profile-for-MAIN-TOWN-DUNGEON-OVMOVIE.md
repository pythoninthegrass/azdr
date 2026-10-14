---
id: TASK-005
title: Build an AOT overlay-sharding profile for MAIN/TOWN/DUNGEON/OVMOVIE
status: To Do
assignee: []
created_date: '2026-10-14 18:27'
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
- [ ] #1 aot/overlays.json validates against the AOT methods v1 schema and lists all 7 overlay regions carved in tools/r2/overlays.json (main.shared-bank, town.core, town.low-window, town.shared-copy, dungeon.core, the shared 0x80016000 low banks, and the two KUSEG tasklets), each with its confirmed/candidate confidence noted
- [ ] #2 tools/aot_overlay_pipeline.py static runs clean against the profile and produces generated/overlays_static.c
- [ ] #3 psx-runtime linked against the static overlay output no longer falls back to the interpreter for the regions covered (verified via tools/stall_report.py or overlay_loader_status once the boot stall is fixed)
<!-- AC:END -->
