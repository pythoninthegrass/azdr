---
id: TASK-008
title: 'Fix WebGL unreachable trap: HD blob decode never reaches the JS worker'
status: Done
assignee: []
created_date: '2026-12-05 21:11'
updated_date: '2026-12-06 00:45'
labels:
  - webgl
  - hd-art
  - streaming
dependencies: []
references:
  - Assets/Editor/WebStreamedTextureDeduplication.cs
  - Assets/AzureDreams/Scripts/StreamedTextures.cs
  - tools/repack_webgl_hd_textures.cjs
  - tools/webgl_hd_texture_worker.js
priority: high
ordinal: 8000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
RuntimeError: unreachable halts the player the first time the town asks for streamed HD art (right after the prologue skip).

Root cause, two independent defects:

1. Assets/Editor/WebStreamedTextureDeduplication.cs:40 resolves the WebGL BuildTools folder under EditorApplication.applicationContentsPath. On this Unity 6000.6.7f1 install that is Unity.app/Contents, while PlaybackEngines sits at the version root, so Directory.EnumerateFiles(.../Emscripten/node) throws DirectoryNotFoundException (Logs/webgl-sym-144424.log:13458). Unity logs post-processor exceptions and continues, so the build ships with no brotli repack and no StreamingAssets/HdArt/brotli-worker.js, and every .dxt5z stays plain gzip.

2. StreamedTextures.NeedsWorker (Assets/AzureDreams/Scripts/StreamedTextures.cs:536) only routes the ADBR and ADDX containers to AzureHdBrotli. Plain gzip blobs fall through to the managed GZipStream at line 612. On Unity 6 WebGL that path is a hard trap: DeflateStreamNative_CreateZStream is compiled to metadata-init + PlatformInvoke::MarshalDelegate + unreachable (verified in the wasm disassembly), and the module has no il2cpp_z_inflateInit2_/inflate. So the gzip remainder that repack intentionally keeps (docs/development.md:3607) also has to go to the worker, which already decodes 0x1f 0x8b (tools/webgl_hd_texture_worker.js decodeBlob).

Verified with the symbolicated build Build/WebGL-sym-144424: stack is DeflateStreamNative_CreateZStream <- DeflateStreamNative_Create <- DeflateStream..ctor <- GZipStream..ctor <- StreamedTextures.DecodeTexture <- PumpDecode <- Pump <- Runner.Update.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 The WebGL build ships StreamingAssets/HdArt/brotli-worker.js assembled from UnityLoader/Brotli.js, UnityLoader/Gzip.js and tools/webgl_hd_texture_worker.js, and the build fails loudly when a decoder or node is missing
- [x] #2 StreamedTextures routes ADBR, ADDX and gzip blobs to the JS worker; managed System.IO.Compression is never reached on WebGL
- [x] #3 A rebuilt WebGL export loads town HD art with no RuntimeError: unreachable (verified in Build/WebGL-worker-151624 and Build/WebGL-msg-154623)
- [x] #4 EditMode tests cover the codec routing table, the assembled worker and the missing-decoder failure
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Resolve WebGLSupport/BuildTools against both Unity.app/Contents and the version root, and fail the build loudly if node or the decoders are missing instead of shipping an artifact with no worker.
Route gzip blobs to the worker in StreamedTextures (codec detection extracted so it is unit-testable), so ADBR, ADDX and gzip all decode in JS and managed zlib is never called on WebGL.
Rebuild WebGL, confirm the town loads HD art with no unreachable trap, and confirm brotli-worker.js is in the build output.
<!-- SECTION:PLAN:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Fixed both defects behind the RuntimeError: unreachable in commit b556497cd. WebStreamedTextureDeduplication.WebGLBuildTools now probes both EditorApplication.applicationContentsPath and the version root above the app bundle (where PlaybackEngines actually sits on this Unity 6000.6.7f1 install), and ShipDecoderWorker assembles StreamingAssets/HdArt/brotli-worker.js from UnityLoader/Brotli.js, UnityLoader/Gzip.js and tools/webgl_hd_texture_worker.js, raising BuildFailedException when a decoder is missing instead of shipping a silent broken artifact. StreamedTextures.DecodesInWorker (renamed from NeedsWorker) also accepts the gzip magic, so ADBR, ADDX and gzip blobs all decode in the JS worker and managed System.IO.Compression is never reached on WebGL. The post-build step now ships the worker instead of calling RepackBrotli, so the selective Brotli repack, XOR families, scenery mip reduction and media dedupe stay off pending the TASK-010 decision; the packager and its fixed node lookup remain for that run. EditMode coverage: Assets/Tests/Editor/StreamedTexturesCodecTests.cs (routing table), WebStreamedTextureWorkerTests.cs (assembled worker, missing-decoder failure). Verified in a real browser on Build/WebGL-worker-151624 (data.br 200, clean console, 206 video ranges, rendered screenshots) and re-verified on Build/WebGL-msg-154623. Follow-ups: TASK-009 (the same zlib trap is latent in TowerFloorManager.ReadEmbeddedSecondFloor), TASK-010 (whether the HD texture packager runs again).
<!-- SECTION:FINAL_SUMMARY:END -->
