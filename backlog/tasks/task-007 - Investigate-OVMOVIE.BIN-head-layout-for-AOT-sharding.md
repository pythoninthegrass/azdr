---
id: TASK-007
title: Investigate OVMOVIE.BIN head layout for AOT sharding
status: To Do
assignee: []
created_date: '2026-10-14 20:11'
updated_date: '2026-10-15 07:33'
labels: []
milestone: m-0
dependencies:
  - TASK-005
priority: low
ordinal: 17000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
task-005 built an AOT overlay-sharding profile for MAIN/TOWN/DUNGEON's 7 r2-identified regions, but OVMOVIE (named in task-005's title) has no supporting evidence anywhere in that task or in ~/git/azure-dreams-remake/tools/r2/overlays.json -- it was never analyzed. OVMOVIE.BIN (3,145,728 bytes, at disc root) is Azure Dreams' FMV/movie overlay. Before it can get a fixed_address_extents or fixed_address_files entry in aot/overlays.json, someone needs to determine: its load address(es), whether it's a single fixed-address "head" (per task-005's own phrasing) plus streamed video data, what boot descriptor or loader call triggers it, and whether psxrecomp's MDEC/STR playback path even needs a code overlay here versus pure data streaming. Use the same radare2 + splat cross-check method task-005 used for MAIN/TOWN/DUNGEON (see ~/git/azure-dreams-remake/tools/r2/overlays.json and its annotation scripts under tools/r2/overlays/ for the pattern), and extend that overlays.json with an OVMOVIE entry once the load layout is established. This is a prerequisite for a future task to actually add OVMOVIE to azure_dreams/aot/overlays.json.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 ~/git/azure-dreams-remake/tools/r2/overlays.json gains an OVMOVIE entry (or an explicit documented finding that OVMOVIE needs no code overlay, only data streaming) with cited evidence for its load address(es) and trigger
- [ ] #2 Findings are cross-checked against splat configs/boot descriptors, not asserted from a single tool
<!-- AC:END -->
