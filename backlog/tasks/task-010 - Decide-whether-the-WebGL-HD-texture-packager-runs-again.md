---
id: TASK-010
title: Decide whether the WebGL HD texture packager runs again
status: To Do
assignee: []
created_date: '2026-12-05 21:30'
labels:
  - webgl
  - hd-art
  - build
dependencies:
  - TASK-008
priority: low
ordinal: 10000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-008 took tools/repack_webgl_hd_textures.cjs out of the build: blobs stay gzip and the selective Brotli, ADDX XOR families, scenery mip reduction and the chained dedupe_webgl_media.cjs no longer run. docs/development.md 2026-12-03 reports they saved roughly 150 MB. The node lookup in WebStreamedTextureDeduplication.RepackBrotli is fixed, so it can be run on a copy of a build output and compared for size, load time and visuals before it becomes the default again.
<!-- SECTION:DESCRIPTION:END -->
