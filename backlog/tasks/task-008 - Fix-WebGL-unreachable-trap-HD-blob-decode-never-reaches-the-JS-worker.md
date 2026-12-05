---
id: TASK-008
title: 'Fix WebGL unreachable trap: HD blob decode never reaches the JS worker'
status: In Progress
assignee: []
created_date: '2026-12-05 21:11'
updated_date: '2026-12-05 21:30'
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

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Resolve WebGLSupport/BuildTools against both Unity.app/Contents and the version root, and fail the build loudly if node or the decoders are missing instead of shipping an artifact with no worker.
Route gzip blobs to the worker in StreamedTextures (codec detection extracted so it is unit-testable), so ADBR, ADDX and gzip all decode in JS and managed zlib is never called on WebGL.
Rebuild WebGL, confirm the town loads HD art with no unreachable trap, and confirm brotli-worker.js is in the build output.
<!-- SECTION:PLAN:END -->
