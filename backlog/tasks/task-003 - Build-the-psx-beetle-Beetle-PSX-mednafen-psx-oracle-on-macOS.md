---
id: TASK-003
title: Build the psx-beetle (Beetle PSX / mednafen-psx) oracle on macOS
status: Done
assignee:
  - pythoninthegrass
created_date: '2026-10-14 18:27'
updated_date: '2026-10-14 19:53'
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
- [x] #1 runtime/build-beetle/psx-beetle builds and its configure log confirms libmednafen_psx.a was found
- [x] #2 psx-beetle boots headless and tools/debug_client.py --port 4382 ping returns backend=beetle
- [x] #3 tools/parity_diff.py and tools/devtrace_diff.py can be pointed at both psx-runtime (4370) and psx-beetle (4382) and produce a comparison, even if it just confirms both reach the same early state
- [x] #4 Which BIOS image psx-beetle actually ran (embedded OpenBIOS vs a sourced retail dump) is documented in the task notes
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Follow psxrecomp/docs/beetle-macos.md verbatim:
1. Clone beetle-psx-libretro to ~/dev/beetle-psx, checkout 5759277b, apply the 7 docs/beetle_*_hook.patch files in order (wtrace, sio_trace, cdcmd_trace, rtrace_irq, guest_cycles, cdc_dma_peek, spu_event).
2. make platform=osx STATIC_LINKING=1 HAVE_LIGHTREC=0 -j$(sysctl -n hw.ncpu); cp mednafen_psx_libretro.dylib libmednafen_psx.a; symlink ~/dev/beetle-psx at psxrecomp/beetle-psx.
3. git submodule update --init lib/recomp-net lib/retcomm-rbengine; cmake -S runtime -B runtime/build-beetle -G Ninja -DCMAKE_BUILD_TYPE=Release -DPSX_RECOMP_UI=OFF -DPSX_DEBUG_TOOLS=ON -DPSXRECOMP_ALLOW_NO_BIOS=ON; confirm configure log prints "found .../beetle-psx/libmednafen_psx.a"; ninja -C runtime/build-beetle psx-beetle.
4. BIOS: we only have bios/SCPH1001.BIN (retail) and bios/openbios.bin on this machine, no scph5500/01/02 retail dumps. Per docs, copy bios/openbios.bin to ~/psx-oracle/bios/{scph5500,scph5501,scph5502}.bin so Beetle finds a BIOS under the retail name instead of falling back to its own embedded OpenBIOS; create dummy.bin/dummy.cue for no-disc shell boot.
5. Run headless: cd ~/psx-oracle; SDL_VIDEODRIVER=dummy SDL_RENDER_DRIVER=software runtime/build-beetle/psx-beetle ~/psx-oracle/bios/scph5501.bin --port 4382. Verify tools/debug_client.py --port 4382 ping returns backend=beetle.
6. Document in task notes exactly which BIOS image psx-beetle loaded (SHA-1 via read_ram of 0x1FC00000 len 0x80000, compare to bios/openbios.bin SHA-1) per AC#4.
7. Start psx-runtime separately on port 4370 (if not already buildable/running — check current build-release for psx-runtime binary) and run tools/parity_diff.py / tools/devtrace_diff.py pointed at both 4370 and 4382 per AC#3, even if it only confirms both reach the same early state. Two independent processes per CLAUDE.md Rule 16 — never one process with both backends.
8. Record final BIOS note + AC verification evidence, mark ACs complete, finalize per task-finalization guide.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
AC#1 psx-beetle build: Cloned libretro/beetle-psx-libretro to ~/dev/beetle-psx, checked out 5759277b. Applied all 7 docs/beetle_*_hook.patch files cleanly (wtrace, sio_trace, cdcmd_trace, rtrace_irq, guest_cycles, cdc_dma_peek, spu_event). `make platform=osx STATIC_LINKING=1 HAVE_LIGHTREC=0` built mednafen_psx_libretro.dylib (confirmed ar archive via `file`); copied to libmednafen_psx.a; symlinked ~/dev/beetle-psx at psxrecomp/beetle-psx.

Found and fixed a pre-existing, unrelated blocker: recompiler/CMakeLists.txt's new tests/test_bios_emitter_stamp.py (landed in commit 52ffe5bd, singular filename) had no add_test() registration, tripping runtime/check_test_registration.cmake and failing EVERY cmake configure in the tree. Registered it as test name `bios_emitter_stamp`, same pattern as the existing `disc_inventory` entry. Verified this was not a naming collision with the separate, already-correctly-registered recompiler/tests/test_bios_emitter_stamps.py (plural) -- confirmed by diffing the two files, which have unrelated content.

cmake -S runtime -B runtime/build-beetle -G Ninja -DCMAKE_BUILD_TYPE=Release -DPSX_RECOMP_UI=OFF -DPSX_DEBUG_TOOLS=ON -DPSXRECOMP_ALLOW_NO_BIOS=ON configure log prints: 'psx-beetle: found /Users/lance/git/azure_dreams/psxrecomp/runtime/../beetle-psx/libmednafen_psx.a' -- confirmed, not silently skipped. `ninja -C runtime/build-beetle psx-beetle` built clean.

AC#2 headless boot: staged bios/openbios.bin under ~/psx-oracle/bios/{scph5500,scph5501,scph5502}.bin plus dummy.bin/dummy.cue per the doc workaround (no scph550x retail dumps on this machine). Ran `SDL_VIDEODRIVER=dummy SDL_RENDER_DRIVER=software runtime/build-beetle/psx-beetle ~/psx-oracle/bios/scph5501.bin --port 4382` headless; log shows 'Firmware found but has invalid SHA1 ... Obtained SHA1: 95419841B5104D552B14810B1ECBE6C1358BCDF1' (matches psxrecomp's openbios.bin, used anyway with a warning, per docs/beetle-macos.md step 4). `python3 tools/debug_client.py --port 4382 ping` returned backend=beetle.

AC#4 BIOS verification: queried read_ram addr=0x1FC00000 len=0x80000 over the debug protocol and SHA-1'd the returned bytes: 95419841b5104d552b14810b1ecbe6c1358bcdf1, exactly matching bios/openbios.bin's own SHA-1. Confirms psx-beetle ran psxrecomp's OpenBIOS image (the LLE image the native runtime also runs), NOT Beetle's own embedded OpenBIOS fallback (which would hash to bfd08f9d5c3def7b5b3662f9ec44af316f95aada per the doc). No retail BIOS dump was available or used.

AC#3 cross-backend comparison: also built the companion psx-runtime target in the same build-beetle tree (`ninja -C runtime/build-beetle psx-runtime`, binary name PSXRecomp, recompiled SCPH1001/OpenBIOS LLE BIOS). Ran it headless on port 4370 with `--headless --renderer software` (the opengl default renderer fails SDL_CreateWindow under the dummy driver; the software renderer flag is required, the SDL env-var trick that works for psx-beetle does not apply to psx-runtime). Both processes run independently per CLAUDE.md Rule 16 (two ports, no shared-process backend). Armed both rings (`parity_ctl arm=1`, `devtrace_ctl arm=1`) and let them idle a few seconds: `tools/parity_diff.py --native 4370 --beetle 4382` aligns both on the identical repeating OpenBIOS shell idle-loop PC sequence (0x80032798/0x8003168C/0x80031DAC/0x80030DB0/0x80030E78/0x80031DBC) -- same early state, phase-offset only. `tools/devtrace_diff.py --native 4370 --beetle 4382` reports vblank event counts from both and one already-documented KNOWN divergence (cdrom: SCPH-1001 CD controller version vs Beetle's hardcoded version causes Beetle's spurious boot ReadTOC -- pre-existing known/documented difference, not a new defect).
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Built and verified the psx-beetle (Beetle PSX / mednafen-psx) oracle on this macOS machine, following psxrecomp/docs/beetle-macos.md end to end.

**What changed**
- Cloned beetle-psx-libretro @ 5759277b to ~/dev/beetle-psx, applied all 7 docs/beetle_*_hook.patch files, built libmednafen_psx.a (platform=osx STATIC_LINKING=1 HAVE_LIGHTREC=0), symlinked into psxrecomp/beetle-psx.
- Configured and built runtime/build-beetle's `psx-beetle` target; configure log confirms the static lib was found, not silently skipped.
- Fixed an unrelated pre-existing bug blocking ALL cmake configures in the tree: recompiler/tests/test_bios_emitter_stamp.py (added in 52ffe5bd) had no add_test() registration and tripped check_test_registration.cmake. Added the missing add_test() entry in recompiler/CMakeLists.txt (one-line fix, same pattern as the existing disc_inventory registration).
- Staged psxrecomp's OpenBIOS under the scph5500/5501/5502 retail names (no retail BIOS dump available on this machine) plus a dummy disc, per the doc's workaround.
- Ran psx-beetle headless on port 4382; confirmed via debug_client.py ping (backend=beetle) and via a read_ram+SHA-1 of the loaded BIOS image that it ran psxrecomp's own openbios.bin (95419841...), not Beetle's embedded fallback OpenBIOS.
- Also built and ran the companion psx-runtime (recompiled OpenBIOS) headless on port 4370 (required --renderer software; the opengl default fails under the dummy SDL driver). Two independent processes, per CLAUDE.md Rule 16.
- Armed and ran tools/parity_diff.py and tools/devtrace_diff.py against both ports: both backends align on the same repeating OpenBIOS shell idle loop; the only flagged event-count difference (cdrom) is a pre-existing documented divergence (SCPH-1001 vs Beetle CD controller version), not a new defect.

**Tests/verification**
- Objective evidence for all 4 ACs gathered via configure log, debug_client.py ping, read_ram SHA-1 comparison, and parity_diff.py/devtrace_diff.py output — see Implementation Notes for exact commands and output.

**Risks / follow-ups**
- No retail scph5501.bin dump exists on this machine; any future BIOS-level LLE-vs-LLE retail comparison needs one sourced separately.
- The cmake registration fix (recompiler/CMakeLists.txt) is a small, separate, in-scope fix for a tooling break discovered while doing this task (CLAUDE.md Rule 15); not committed yet — flagging for the user to review before committing.
- Left psx-beetle (port 4382) and psx-runtime (port 4370) running headless in the background for any immediate follow-up comparison work; kill them when done (PIDs in /tmp/psx-beetle.log and /tmp/psx-runtime.log working directories, or by port with lsof -tiTCP:4382/4370).
<!-- SECTION:FINAL_SUMMARY:END -->
