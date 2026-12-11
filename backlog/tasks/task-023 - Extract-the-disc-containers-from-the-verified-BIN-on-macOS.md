---
id: TASK-023
title: Extract the disc containers from the verified BIN on macOS
status: Done
assignee:
  - Assistant
created_date: '2026-12-06 20:40'
updated_date: '2026-12-06 21:15'
labels:
  - tooling
  - extraction
dependencies: []
references:
  - docs/Decomp-and-Rendering.md
  - docs/development.md
priority: high
ordinal: 30100
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Tier 1. Put SLUS_006.14, TOWN/TOWN.BIN, DUNGEON/DUNGEON.BIN, MAIN/MAIN.BIN, and OVMOVIE.BIN in this checkout's gitignored `.tools/disc/`, and track `.tools/disc/.gitkeep` for the local directory structure. Path: the decomp repo's tools/disc.py extract (stdlib Python) drives toolchain/bin/dumpsxiso and lays the disc into work/disc/extract/ (SLUS_006.14, MAIN/MAIN.BIN, TOWN/TOWN.BIN, DUNGEON/DUNGEON.BIN, OVMOVIE.BIN) plus flat containers and baserom/. Full setup.sh is Linux-only (static 32-bit x86 GCC drops + mipsel-linux-gnu-as), so build only mkpsxiso/dumpsxiso on macOS: clone mkpsxiso at the commit pinned in the decomp's tools/toolchain.lock.json (key mkpsxiso), apply tools/patches/mkpsxiso-abstract-bibliographic.patch, cmake+ninja build (homebrew, both installed) into the decomp's toolchain/bin/. Point disc.py at the image via bin/ with the locked filenames or --disc / AZURE_CLEAN_DISC. Verify every container SHA-1 against toolchain.lock.json (SLUS_006.14 e6bfbb95ff6676899e077481221d73ddd4d3bf52, MAIN_MAIN.BIN 69f63236b7ab2260e2e9aa2048ce7aa540bdbe6d, TOWN_TOWN.BIN b946a57aa5fc8cec29db3ecabad6e6b76df418b7, DUNGEON_DUNGEON.BIN 27f9fcc384a570a991e349b920881e7070c0e13c, OVMOVIE.BIN 4f6f2cb2b4a74a601137b7dc0ed5168493b2c7bb) and the tools' SHA-256 asserts for the EXE (ae19d8d4bdd2db9a933b1e44d70dd61be670781e441d7cb37da85250a7aed31f) and TOWN.BIN (907725012d8d9e1deab18c28b62f4d304057e86a6415df605b9ffb87cfb2fe18). Build and extraction scratch output stays in the decomp repo's ignored toolchain/, work/, and baserom/ paths; nothing disc-derived is committed to either repo.
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 dumpsxiso builds on macOS from the pinned mkpsxiso commit with the repo's patch applied
- [x] #2 All five containers in `.tools/disc/` match their toolchain.lock.json SHA-1 values
- [x] #3 `.tools/disc/SLUS_006.14` and `.tools/disc/TOWN/TOWN.BIN` match the SHA-256 values the extraction tools assert
- [x] #4 `.tools/disc/.gitkeep` preserves the directory and no disc-derived bytes are committed to either repo
- [x] #5 docs/Decomp-and-Rendering.md records the macOS dumpsxiso-only extraction path and where its outputs land
- [x] #6 Tier 1 tool defaults resolve the repo-local inputs while preserving supported explicit paths and legacy sibling layouts; a read-only extraction runs against the new layout
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Approved by Lance. Use repo-local ignored assets.

1. Keep maintained source in `tools/`. Put the five verified Tier 1 containers under `.tools/disc/` at their original disc-relative paths. Ignore the local tree by default and track only `.tools/disc/.gitkeep` to preserve the destination in a fresh checkout. Do not create copies or symlinks under `~/git`.
2. Verify the input BIN against the decomp lock, build the pinned and patched `dumpsxiso` on macOS, and use the decomp extraction driver. Keep its scratch files ignored and preserve any preexisting files at the destination. Verify all five SHA-1 digests and the EXE and TOWN.BIN SHA-256 digests before and after placing the outputs.
3. Inventory and migrate Tier 1 tool defaults to the repo-local destination, preserving explicit CLI paths and existing sibling-layout callers where supported. Cover the path change with a focused regression test and run a read-only extractor through its normal entry point against the new layout. Later-tier data migration is outside this task.
4. Document the tested macOS commands and repo-local paths in `docs/Decomp-and-Rendering.md`. Record verification under `docs/validation/` and confirm that only the directory marker, no disc bytes, is eligible for tracking.

When Git stalled fetching the shallow submodules, used a source snapshot of the same pinned mkpsxiso commit and exact submodule revisions; only the source acquisition method changed.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Read TASK-022 and TASK-023 and started Tier 1. The implementation plan is pending approval under the Backlog execution workflow.

Lance corrected the storage requirement: local assets belong inside the Reimagined checkout, following the `.tools/` versus `tools/` distinction in azure-dreams-remake and megabonk_mods. The proposed repo-local path replaces the original sibling output plan.

Lance approved the revised repo-local plan.

Built the pinned and patched dumpsxiso as arm64 via an exact source snapshot; Git stalled fetching shallow submodules, so the three affected gitlink revisions were populated from their pinned upstream archives. Verified the source BIN, all five container SHA-1 values, and both SHA-256 values before and after copying into `.tools/disc/`. Python regression tests and a read-only town selection extraction through the default CLI path passed; explicit `--source` was also verified. See `docs/validation/DiscContainersMacOS/checks.md`.

The EditMode XML has 265 results: 250 passed, 13 failed, and two inconclusive. The failed test names exactly match `Logs/editmode-verify-20261206.xml`. The CLI reported a license access-token message but wrote the complete report. WebGL build requested for the project checklist.

The normal Git checkout later finished fetching all pinned submodules. It built successfully and produced five byte-identical extracted files, confirming the documented primary route. Default sound extraction also rendered theater cue 700 and tower cue 806 to a temporary directory.

Checked the Unity editor log for compiler warnings; none appeared. Git sees only the `.tools/disc/.gitkeep` marker and ignores all five installed containers. The decomp worktree has no tracked changes.

The implementation was committed as `bf8474481` with only `.tools/disc/.gitkeep` tracked under the local tools tree. The WebGL build succeeded and the isolated Chrome smoke test rendered the intro with no browser console errors. Compressed Wasm and data returned HTTP 200 and the title videos returned HTTP 206. Stopped both isolated services after the check.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Restored the five verified NTSC-U containers into the Reimagined checkout's gitignored `.tools/disc/` and kept `.tools/disc/.gitkeep` as the only tracked file there. Built pinned and patched arm64 dumpsxiso on macOS. All five container SHA-1 values and both required SHA-256 values matched. Updated the extractor defaults to prefer repo-local containers while keeping explicit path arguments and historical sources usable. Documented the build and extraction steps in `docs/Decomp-and-Rendering.md` and recorded evidence in `docs/validation/DiscContainersMacOS/checks.md`.

Two Python regression tests passed; the town selection report and sound renders worked through their default CLI paths. Unity EditMode matched the exact 13-test baseline, and the CLI-built WebGL export rendered the intro in an isolated browser smoke test without browser console errors.
<!-- SECTION:FINAL_SUMMARY:END -->
