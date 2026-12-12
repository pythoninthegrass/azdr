---
id: TASK-009
title: Decode the embedded second-floor fallback without managed gzip on WebGL
status: Done
assignee:
  - pythoninthegrass
created_date: '2026-12-05 21:30'
updated_date: '2026-12-12 07:08'
labels:
  - webgl
  - tower
  - zlib
dependencies: []
priority: medium
ordinal: 9000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TowerFloorManager.ReadEmbeddedSecondFloor (Assets/AzureDreams/Scripts/TowerFloorManager.cs:218) inflates an embedded base64 GZip blob with System.IO.Compression.GZipStream. Unity 6 WebGL compiles DeflateStreamNative_CreateZStream to an unconditional unreachable, so the fallback at TowerFloorManager.cs:69 would halt the player whenever floor_02.bytes is missing. Same root cause as TASK-008, still latent because the asset is present.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 TowerFloorManager.ReadEmbeddedSecondFloor never calls System.IO.Compression on WebGL (ship floor_02.bytes through StreamingAssets or Resources, or precompute plain base64, per the plan)
- [x] #2 An EditMode test covers that the fallback path does not reach System.IO.Compression on WebGL
- [x] #3 The fallback still produces a valid second floor when floor_02.bytes is missing on a platform where the decode path works, or the WebGL behavior is documented as unreachable by design
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Use the offline decode approach proposed in triage. Decode the existing embedded GZip payload once outside Unity and re-encode the exact terrain bytes as plain base64. In Assets/AzureDreams/Scripts/TowerFloorManager.cs, have ReadEmbeddedSecondFloor decode the plain base64 on every platform; keep the current asset lookup and fixed terrain load order. Test-first in Assets/Tests/Editor/TowerFloorManagerTests.cs: exercise the missing-asset fallback, verify it preserves the original terrain and produces a valid second floor, and guard against managed compression in the fallback code shared with WebGL. Confirm the regression test fails against the old implementation, then run the existing EditMode gate with the Web-Dev profile and inspect its results. Run in a dedicated gnhf worktree, with the Unity asset bundle restored before invoking Unity. Commit locally only.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
TDD: added MissingFloorAssetFallsBackToTheEmbeddedTerrainAndBuildsAValidSecondFloor and SecondFloorFallbackNeverTouchesManagedCompression to Assets/Tests/Editor/TowerFloorManagerTests.cs first; the no-compression guard failed against the old GZipStream implementation (Logs/editmode-t009-red.xml, 1 failed of 2 filtered), proving the regression coverage before the production change. Offline decode: the embedded base64 GZip blob was decompressed outside Unity (Python gzip) and the exact 24576 terrain bytes re-encoded as plain base64; verified byte-identical to the old decompressed payload (sha256 54ea1ae54d5669dc8042a7616b77d455e773a9cb3e094a4914c03fe7f552ac17) and identical to the shipped Assets/AzureDreams/Resources/Town/Retail/floor_02.bytes. ReadEmbeddedSecondFloor now returns Convert.FromBase64String on every platform, so WebGL runs the same compression-free path EditMode tests; the asset lookup and fixed terrain load order are unchanged. Verification: task bundle:restore before Unity; filtered TowerFloorManagerTests run 22/22 passed (Logs/editmode-t009-green-filtered2.xml); full task test gate 676 tests, 674 passed, 0 failed, 2 expected Inconclusive audio-import tests, tools/check_test_results.py exit 0 (Logs/editmode-t009-full.xml). No Play mode, no owner saves, no gating tooling touched.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Replaced the embedded GZip fallback in TowerFloorManager.ReadEmbeddedSecondFloor with plain base64 of the exact terrain bytes, decoded offline from the previous GZip blob and verified byte-identical to it (and to floor_02.bytes). System.IO.Compression is no longer referenced anywhere in TowerFloorManager, so the missing-floor_02 fallback no longer hits Unity 6 WebGL's unconditional unreachable in DeflateStreamNative_CreateZStream (the TASK-008 trap) and runs the same compression-free path on every platform, including WebGL. Asset lookup order and fixed terrain loading are unchanged. EditMode coverage in TowerFloorManagerTests: the fallback preserves the shipped terrain bytes and builds a valid second floor (stairs at (31,56)/(55,9), reachable exit), and a source guard fails if the fallback regains GZipStream or System.IO.Compression; the guard was proven red against the old implementation. Full EditMode gate: 676 tests, 0 failed, 2 expected Inconclusive, results checker green.
<!-- SECTION:FINAL_SUMMARY:END -->
