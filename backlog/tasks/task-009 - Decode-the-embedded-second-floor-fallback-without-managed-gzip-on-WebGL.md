---
id: TASK-009
title: Decode the embedded second-floor fallback without managed gzip on WebGL
status: To Do
assignee: []
created_date: '2026-12-05 21:30'
updated_date: '2026-12-06 00:45'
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

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Prefer shipping floor_02.bytes through StreamingAssets or Resources so the fallback never runs on WebGL, or precompute the bytes as a plain base64 array. Confirm which, then cover it with an EditMode test that the fallback path does not call System.IO.Compression on WebGL.
<!-- SECTION:PLAN:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 TowerFloorManager.ReadEmbeddedSecondFloor never calls System.IO.Compression on WebGL (ship floor_02.bytes through StreamingAssets or Resources, or precompute plain base64, per the plan)
- [ ] #2 An EditMode test covers that the fallback path does not reach System.IO.Compression on WebGL
- [ ] #3 The fallback still produces a valid second floor when floor_02.bytes is missing on a platform where the decode path works, or the WebGL behavior is documented as unreachable by design
<!-- AC:END -->
