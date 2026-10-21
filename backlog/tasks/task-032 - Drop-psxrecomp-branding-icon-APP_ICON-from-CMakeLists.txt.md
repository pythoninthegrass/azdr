---
id: TASK-032
title: Drop psxrecomp branding icon (APP_ICON) from CMakeLists.txt
status: In Progress
assignee: []
created_date: '2026-10-16 03:21'
updated_date: '2026-10-21 02:10'
labels: []
milestone: m-1
dependencies:
  - TASK-020
documentation:
  - docs/psxrecomp-coupling.md
priority: low
ordinal: 35000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-020's psxrecomp coupling inventory (docs/psxrecomp-coupling.md, Removal Order 5) found `assets/psxrecomp.ico/.png/.svg` is the framework's own controller-branding icon (the .svg is literally labelled `aria-label="PSXRecomp"`), not an Azure Dreams asset, and it is the only class-(c) scaffold item the build actually reads (`CMakeLists.txt` wires `APP_ICON "${...}/assets/psxrecomp.ico"` for Windows builds).

The inventory offered two options: replace with a real Azure Dreams icon, or drop the APP_ICON wiring and let the runtime use its default. As of this task's creation there is no Azure Dreams icon asset anywhere in this repo, so this task scopes to the drop-APP_ICON path only -- it does not block on producing new art. Swapping in a real icon later, if one is made, is a separate trivial follow-up.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 The APP_ICON line referencing assets/psxrecomp.ico is removed from CMakeLists.txt
- [x] #2 assets/psxrecomp.ico, assets/psxrecomp.png, and assets/psxrecomp.svg are deleted
- [ ] #3 A Windows build (the only target that embeds APP_ICON) completes without error on the missing icon path
- [x] #4 A boot-to-title-screen screenshot is taken on at least one platform to confirm no runtime regression from the asset removal
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Commit 2df14fe removed the files and the APP_ICON line but did not remove the branding: `psxrecomp/runtime/runtime.cmake` falls back to `${PSXRECOMP_ROOT}/assets/psxrecomp.ico` when APP_ICON is unset, and stages `psxrecomp.png` as the window icon on every platform, not only Windows. The fix is an `APP_ICON NONE` opt-out in the fork (branch `app-icon-none`, helper `runtime/psx_app_icon.cmake`, test `runtime/tests/test_app_icon_resolve.py`) plus `APP_ICON NONE` in CMakeLists.txt.

Verified 2026-10-20 on macOS in a worktree build (`build-032`, PSX_DEBUG_TOOLS=ON, PSX_REWIND=OFF): configure prints no `APP_ICON=` line, `build-032/assets/` is not created, and the binary boots through the intro FMV into the attract-mode demo (screenshots via the debug server on :4371). AC#3 stays open: no mingw-w64 on this host, so no Windows cross-build has been run.
<!-- SECTION:NOTES:END -->
