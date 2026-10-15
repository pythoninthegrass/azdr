---
id: TASK-007
title: Investigate OVMOVIE.BIN head layout for AOT sharding
status: Done
assignee:
  - claude
created_date: '2026-10-14 20:11'
updated_date: '2026-10-15 14:34'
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
- [x] #1 ~/git/azure-dreams-remake/tools/r2/overlays.json gains an OVMOVIE entry (or an explicit documented finding that OVMOVIE needs no code overlay, only data streaming) with cited evidence for its load address(es) and trigger
- [x] #2 Findings are cross-checked against splat configs/boot descriptors, not asserted from a single tool
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Locate OVMOVIE.BIN on the disc (ISO9660 root record) and its head bytes.
2. Find the boot CD-read descriptor that names it (decode the 8-byte descriptors at 0x80080C38-0x80080C50 using make_cd_read_descriptor/execute_cd_read_descriptor in SLUS_006.14), and the code that triggers it.
3. Cross-check against runtime RAM (native read_ram at the title screen), against tools/splat/ovmovie_head.yaml, and against a jr-ra scan of the whole file.
4. Check whether the interpreter runs the head (dirty_ram_stats per_pc) to answer whether a code overlay is needed.
5. Add an ovmovie.head entry, bundle and r2 script to ~/git/azure-dreams-remake/tools/r2/overlays.json (that repo is someone else's GitHub remote: commit on a local branch only, no push).
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-10-15 RESULT. OVMOVIE.BIN: ISO9660 root record LBA 280, 3,145,728 bytes (1,536 sectors). Boot CD descriptor at SLUS 0x80080C50 = {0x42976800, 0x118}: count 133 (word0>>23), destination 0x80176800 (low 23 bits), first LBA 280 (OVMOVIE sector 0). Encoding decoded from make_cd_read_descriptor (0x8003F6D4: word0 = (a0<<23)|(a1&0x7FFFFF), word1 = a3) and verified on the MAIN/TOWN/DUNGEON descriptors at 0x80080C38-0x80080C48 (e.g. 0x7088760/0x75C = 14 sectors at 0x80088760, LBA 1884 = MAIN 1816+68). Loader: 0x800418B4 (once-flag 0x80080A89; cd_command_enqueue(6, 0x80080C50) then 0x8003F320), called from the boot init at 0x8003B3E4 and from the movie-start path at 0x80040E50.

Cross-checks: (1) live RAM at the title (native PSX_BIOS_HLE=0, frame 4582): 0x80176800.. is byte-identical to the file over 0x0-0x19D0, covering all rodata and code; 49 of 133 sectors fully identical, 84 differ in part (runtime-written library data; not classified). (2) tools/splat/ovmovie_head.yaml agrees on base 0x80176800 and code 0xAC-0x19AC but called the address 'NOT runtime-confirmed' and the head 0x0-0x2000; the descriptor loads 133 sectors (0x42800 bytes). That comment is corrected. (3) jr-ra scan of all 1,536 sectors: none past the head except the two-word blip at 0x12510 that the splat config already calls data noise. (4) interpreter: 50 distinct PCs executed in 0x80176800-0x80178800 during the intro FMV, hottest 0x80176F58 with 4,772,636 dispatches / 425,074,594 instructions (function 0x80176F2C), so the head is live MDEC decode code that today runs interpreted, and a fixed_address_extents image at file 0, base 0x80176800, size 0x2000 would cover it.

Finding for the future AOT task: SLUS calls head address 0x801768AC at 0x8003AFC0, 0x8003B014 and 0x8004184C; the other head entries (DecDCTin 0x80177844 and the rest) are reached through the library's own calls or pointers. Unknown, not guessed: whether anything reads OVMOVIE.BIN past sector 133 at runtime (no static descriptor names LBA 413-1815; the retained sector history showed none), and what the 84 partly-differing sectors hold.

Deliverable lives in ~/git/azure-dreams-remake, whose remote is git@github.com:zookinheimer/azure-dreams-remake.git (not this user's account). Committed on LOCAL branch recomp-task-007-ovmovie-head (5c52a6d) and NOT pushed: tools/r2/overlays.json (new 'ovmovie' bundle and 'ovmovie.head' overlay, confidence confirmed-static-runtime), tools/r2/overlays/ovmovie-head.r2, tools/splat/ovmovie_head.yaml (comment). tests/test_carve_overlays.py passes (7). radare2 6.2.4 was installed with Homebrew for this (approved).
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
OVMOVIE.BIN's head is a fixed-address code overlay: boot CD descriptor 0x80080C50 loads 133 sectors from OVMOVIE sector 0 (LBA 280) to 0x80176800, triggered by 0x800418B4 from the boot init; live RAM is byte-identical to file 0x0-0x19D0 and the interpreter runs 425M instructions in it during the intro FMV. Only 0x0-0x19AC is code (PsyQ libpress MDEC); the rest of the 3 MB file has no code and no static loader. An ovmovie.head entry, bundle and r2 script were added to azure-dreams-remake tools/r2 on a local branch (not pushed, remote belongs to another account), and the stale 'not runtime-confirmed' note in the splat config was corrected. Open: any runtime read of OVMOVIE past sector 133, and the contents of the 84 partly-differing sectors.
<!-- SECTION:FINAL_SUMMARY:END -->
