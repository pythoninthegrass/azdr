---
id: TASK-009
title: Re-derive town.sn-manager-candidate's entry point
status: Done
assignee:
  - claude
created_date: '2026-10-14 20:25'
updated_date: '2026-10-15 14:52'
labels: []
milestone: m-0
dependencies:
  - TASK-005
priority: low
ordinal: 19000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
task-005 declared town.sn-manager-candidate (TOWN.BIN sectors 4064-4066, file 0x7F0000-0x7F1800, KUSEG-mirror load address 0x8070200C, alias of physical 0x10200C) in azure_dreams/aot/overlays.json's deferred_regions, not images[], because it could not be natively compiled. Its only r2-identified entry (0x80702930, AD-003.15.05's sn_command_dispatch_register_candidate, described as loading a command byte and indexing a handler table at 0x80702BA8) was rejected by psxrecomp-game's static discovery as data -- 0 function definitions, 0 exact identities emitted -- and audit_aot_cache.py then hard-fails the whole profile when an image produces zero native coverage ('No guarded native entries for input image'). Re-investigate using the same radare2 + jal-sweep cross-check method used for the original candidate (see ~/git/azure-dreams-remake/tools/r2/overlays.json's town.sn-manager-candidate entry) to find the actual function entry (0x80702930 may be a jump-table/vtable-pointer read rather than a function start), update that r2 overlays.json entry, then move the region from deferred_regions into images[] in azure_dreams/aot/overlays.json with a corrected entry and re-run tools/aot_overlay_pipeline.py static to confirm it compiles clean.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 town.sn-manager-candidate's actual function entry point is established with cited evidence (not the rejected-as-data 0x80702930), or a documented finding that this region needs no native entry
- [x] #2 azure_dreams/aot/overlays.json's deferred_regions entry for town.sn-manager-candidate is replaced with a working images[] entry, and tools/aot_overlay_pipeline.py static runs clean including it
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Inspect the bytes at the manifest's file 0x7F0000 / base 0x8070200C with radare2: look for jr ra, prologues, strings.
2. Locate the real module by the SENGEInn.BIN / sn_main / tobjs strings in TOWN.BIN and pin the base from the pointer table at 0x80702BA8; verify with jal targets on prologues.
3. Find the real function around 0x80702930; test the corrected extent and entries in a scratch profile with tools/aot_overlay_pipeline.py static.
4. Replace the deferred entry in aot/overlays.json with an images[] entry, bump expected_records, regenerate generated/, rebuild and check static dispatch.
5. Fix the azure-dreams-remake r2 manifest entry on a local branch (that remote is another account's).
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-10-15 RESULT. The deferred region pointed at the wrong bytes. TOWN.BIN file 0x7F0000-0x7F1800 (sectors 4064-4066, base 0x8070200C) contains no jr ra and no stack prologue and is 37% Shift-JIS lead bytes: script text, which is why discovery rejected 0x80702930 as data. The module is TOWN.BIN sector 4080 (file 0x7F8000), linked at 0x80702000. Evidence: the 11 '\vx035\data\sn\SENGEInn.BIN' strings start at file 0x7F877C + 0x1C*k (k=0..10); the pointer table at 0x80702BA8 holds 0x80702894, 0x80702878, 0x8070285C, 0x80702840 ..., exactly the string starts for base 0x80702000, and no other base in 0x80701FE0-0x8070202C matches (a brute-force jal-target-on-prologue test also peaks at 0x80702000: 12 of 35 in-window jal targets, next best 6). Old base 0x8070200C / 0x80701FFC makes the table miss every string.

The old entry 0x80702930 is 12 bytes into a function: it starts at 0x80702924 (addiu sp,sp,-0x18 after the 'tobjs.c' string; jal target of exactly one call), then loads a command byte via 0x80702C00, indexes the 8-byte table at 0x80702BA8 and calls library vtable [0x807030B8]->0x64(6, entry, 0) (the vtable word is zero in the file, runtime-filled). Leaf entries without prologues exist too: 0x80702670, 0x807026C0 and 0x80702714 take 6, 5 and 9 calls. Cross-checks: radare2 disassembly, byte scans, the manifest's own pointer table; there is no splat config for this module, so none could be compared.

aot/overlays.json: deferred_regions entry town.sn-manager-candidate removed; images[] entry town.sn-manager (file_offset 0x7f8000, base 0x80702000, size 0x1800, entries 0x80702924 and 0x8070207c, static-corroborated, not runtime-confirmed); expected_records 7 -> 8. Static pipeline on a scratch profile built 122 audited variants; the full profile runs clean: 8 images / 8 recipes, 34,043 audited variants (was 33,921) in 10 files, generated/overlays_static*.c (new _0008.c) and AOT_STATIC_AUDIT.json regenerated. Rebuilt build-verify: boot to the title with static_checks 36,300, static_hits 36,300, variant and CRC misses 0, the 122 entries registered in 0x80702000-0x80703800, and the title screen renders (screenshot). The SN scene manager itself was not reached in play (range_hits 0), so it is not runtime-confirmed.

azure-dreams-remake r2 manifest corrected on LOCAL branch recomp-task-009-sn-manager (4af367d, not pushed; remote git@github.com:zookinheimer/azure-dreams-remake.git): source_sector 4080, load_address 0x80702000, entries 0x80702924 and 0x8070207c, rewritten .r2 script. tests/test_carve_overlays.py passes. Note: the same wrong-by-16-sectors question was not checked for the other AD-003.15.05 candidate (town.sn-gym-tasklet-candidate); its strings and self-pointers were not re-verified here.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
town.sn-manager-candidate was declared at the wrong bytes: TOWN.BIN sectors 4064-4066 are Shift-JIS script text. The module is TOWN.BIN sector 4080 linked at 0x80702000 (its pointer table at 0x80702BA8 points exactly at the SENGEInn.BIN string starts under that base), and the real function starts at 0x80702924, not 0x80702930. aot/overlays.json now carries images[] entry town.sn-manager (entries 0x80702924 and 0x8070207c, static-corroborated); the full static pipeline runs clean with 34,043 audited variants, the generated files and audit are regenerated, and the rebuilt runtime boots with 36,300 static hits and 0 misses. Not runtime-confirmed. The azure-dreams-remake r2 manifest fix is on a local, unpushed branch.
<!-- SECTION:FINAL_SUMMARY:END -->
