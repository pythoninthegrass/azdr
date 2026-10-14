---
id: TASK-003
title: Build the psx-beetle (Beetle PSX / mednafen-psx) oracle on macOS
status: To Do
assignee: []
created_date: '2026-10-14 18:27'
labels: []
milestone: m-0
dependencies: []
references:
  - psxrecomp/docs/beetle-macos.md
  - psxrecomp/tools/parity_diff.py
  - psxrecomp/tools/devtrace_diff.py
  - psxrecomp/CLAUDE.md
priority: medium
ordinal: 3000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
psxrecomp/CLAUDE.md Rule 2 and Rule 16 require cross-checking the recompiled runtime against a real-hardware-accurate oracle, not guessing. Build psx-beetle per psxrecomp/docs/beetle-macos.md: clone beetle-psx-libretro, checkout 5759277b, apply the 7 docs/beetle_*_hook.patch files in order, then 'make platform=osx STATIC_LINKING=1 HAVE_LIGHTREC=0', copy the resulting .dylib to libmednafen_psx.a and symlink it at psxrecomp/beetle-psx. Configure with cmake -S runtime -B runtime/build-beetle -DPSX_RECOMP_UI=OFF -DPSX_DEBUG_TOOLS=ON -DPSXRECOMP_ALLOW_NO_BIOS=ON and build the psx-beetle target; the configure log must print 'found ...libmednafen_psx.a' or the target silently gets skipped. Run headless: SDL_VIDEODRIVER=dummy SDL_RENDER_DRIVER=software runtime/build-beetle/psx-beetle <bios> --port 4382 --disc <cue>; verify with tools/debug_client.py --port 4382 ping reporting backend=beetle. Caveat: beetle picks scph5500/5501/5502.bin by disc region from the directory of the BIOS path given; we only have SCPH1001.BIN on this machine (~/Documents/RetroArch/system/), so without sourcing a matching NTSC-U retail dump (scph5501/5500) beetle falls back to its own embedded OpenBIOS -- note this explicitly when comparing BIOS-level boot behavior, since the two LLE BIOS images differ. Two independent processes, never one with both backends (psxrecomp/CLAUDE.md Rule 16) -- compare by querying both ports from a tool.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 runtime/build-beetle/psx-beetle builds and its configure log confirms libmednafen_psx.a was found
- [ ] #2 psx-beetle boots headless and tools/debug_client.py --port 4382 ping returns backend=beetle
- [ ] #3 tools/parity_diff.py and tools/devtrace_diff.py can be pointed at both psx-runtime (4370) and psx-beetle (4382) and produce a comparison, even if it just confirms both reach the same early state
- [ ] #4 Which BIOS image psx-beetle actually ran (embedded OpenBIOS vs a sourced retail dump) is documented in the task notes
<!-- AC:END -->
