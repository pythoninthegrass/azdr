---
id: TASK-008
title: Re-derive town.low-bank-candidate's code/data boundary
status: Done
assignee:
  - claude
created_date: '2026-10-14 20:25'
updated_date: '2026-10-15 14:48'
labels: []
milestone: m-0
dependencies:
  - TASK-005
priority: low
ordinal: 18000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
task-005 declared town.low-bank-candidate (TOWN.BIN sectors 1367-1385, file 0x2AB800-0x2B5000, load address 0x80016000) in azure_dreams/aot/overlays.json's deferred_regions, not images[], because it could not be natively compiled. Seeding static discovery from its r2-identified entry 0x80016748 (AD-003.15.03's jal-sweep-corroborated candidate) walks into 28 unsupported-instruction decodes starting at 0x8001DE04 through 0x8001F260+. This means either the real code/data boundary inside this candidate's declared extent is narrower than the full 0x9800-byte region, or the static discovery walk crosses into an adjacent, differently-based region it should not reach. Re-investigate using the same radare2 + jal-sweep cross-check method used for the original candidate (see ~/git/azure-dreams-remake/tools/r2/overlays.json's town.low-bank-candidate entry and its annotation script under tools/r2/overlays/) to establish where code actually ends and data begins, then update that r2 overlays.json entry and move the region from deferred_regions into images[] in azure_dreams/aot/overlays.json with a corrected extent (or excluded_ranges) and re-run tools/aot_overlay_pipeline.py static to confirm it compiles clean.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 The real code/data boundary (or correct base address) for town.low-bank-candidate is established with cited evidence, not guessed
- [x] #2 azure_dreams/aot/overlays.json's deferred_regions entry for town.low-bank-candidate is replaced with a working images[] entry, and tools/aot_overlay_pipeline.py static runs clean including it
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Bytes: density/jr-ra scan of TOWN.BIN 0x2AB800+0x9800 at 0x80016000; disassemble around the last returns and the first static-discovery failure (0x8001DE04) with radare2.
2. Cross-check: boot descriptor, absolute-address references from code into the bank, and whether the old and new extents compile (scratch profile, tools/aot_overlay_pipeline.py static).
3. Move the region from deferred_regions to images[] with the corrected size, bump expected_records, regenerate generated/overlays_static*.c and AOT_STATIC_AUDIT.json, rebuild and confirm static dispatch still hits with zero misses.
4. Update the azure-dreams-remake r2 manifest entry on a local branch (that remote is another account's).
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-10-15 RESULT. Boundary: code = 0x80016000-0x8001DDCC (TOWN.BIN file 0x2AB800-0x2B35CC, size 0x7DCC), data table from 0x8001DDCC. Evidence (radare2 + byte scans): 234 jr ra in the old 0x9800 extent, the last at 0x8001DDC4 with its nop delay slot at 0x8001DDC8; 0x8001DDCC onward decodes as junk (0x8001DDDC invalid; 0x8001DDF4 decodes as a jal to 0x85DD0400, outside RAM); the last three functions (0x8001DD74, 0x8001DDA0 and the one ending 0x8001DD6C) use lui/addiu string-table addresses; the code's lui/addiu pairs form 33 addresses inside the tail (some may be non-pointer constants); 0x8001B800-0x8001D7FF is almost entirely zero words. The boot descriptor at 0x800812F8 = {19 sectors, LBA 4444 = TOWN sector 1367, dest 0x80016000} fixes the load itself (LBA = file start + sector + 1, as for MAIN/DUNGEON). Static discovery's 28 unsupported decodes from 0x8001DE04 were therefore data reached by fall-through, not an adjacent differently-based region.

Pipeline: scratch profile with the old 0x9800 extent fails in compile_overlays (CalledProcessError), reproducing the deferral; the 0x7DCC extent builds 1,049 audited variants alone. Real change in aot/overlays.json: new images[] entry town.low-bank (confidence static-corroborated, not runtime-confirmed), town.low-bank-candidate removed from deferred_regions, expected_records 6 -> 7. Full `aot_overlay_pipeline.py static` run clean: 7 images / 7 recipes, 33,921 audited static variants (was 32,872, +1,049) in 9 files; generated/overlays_static.c, _0005.c, new _0006.c and _0007.c and AOT_STATIC_AUDIT.json regenerated (shard layout reshuffled, so the diff is large). Rebuilt build-verify; native boot to the memory-card screen: static_checks 38,237, static_hits 38,237, variant and CRC misses 0, screenshot shows the Slot 1/Slot 2 screen.

NOT runtime-confirmed: in a fresh new-game house scene (frame 57916) RAM 0x80016800-0x8001E800 was byte-identical to TOWN.BIN file 0x3E5800-0x3ED800 (sectors 1995 onward), not to this candidate, so the slot holds a different TOWN.BIN image there (first sector differs only in runtime-written header bytes). That second image is not in the AOT profile and explains the interpreted PCs with occ_crc 0 seen in the 0x80016000-0x8002D000 range during TASK-010; whether it has a boot descriptor was not determined (the descriptor table at 0x800812C8-0x800812F8 lists the 0x80016000 loads; its other LBAs were not decoded). That is outside this task's ACs and is recorded here only.

azure-dreams-remake r2 manifest updated on LOCAL branch recomp-task-008-town-low-bank (5897630, not pushed; remote git@github.com:zookinheimer/azure-dreams-remake.git): analysis_size 0x7DCC and the boundary evidence. Separate local branch from the TASK-007 one.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
town.low-bank-candidate's code ends at 0x8001DDCC (last jr ra 0x8001DDC4); the rest of the 0x9800 extent is a data table, which is what made static discovery hit 28 unsupported decodes. The region is now images[] entry town.low-bank (size 0x7DCC, entry 0x80016748, static-corroborated) in aot/overlays.json and no longer deferred; the full static pipeline runs clean with 33,921 audited variants, generated files and the audit were regenerated, and the rebuilt runtime reaches the memory-card screen with 38,237 static hits and 0 misses. The candidate is still not runtime-confirmed: the town house scene had a different TOWN.BIN image resident at 0x80016000.
<!-- SECTION:FINAL_SUMMARY:END -->
