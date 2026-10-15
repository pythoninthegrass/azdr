---
id: TASK-013
title: >-
  Fix the native debug server screenshot silently reporting success without
  writing the file
status: Done
assignee:
  - claude
created_date: '2026-10-15 07:25'
updated_date: '2026-10-15 13:51'
labels: []
dependencies: []
priority: high
ordinal: 14000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
psx-runtime's `screenshot` TCP command can return `{"ok":true,"path":...,"width":...,"height":...}` without the PNG appearing on disk. This is the worst failure shape for a verification tool: it is silent, and debug-server screenshots are how psxrecomp/CLAUDE.md Rule 5 milestones are proven ("the pixels appear on screen, or the phase is not done"). A caller that trusts the response records evidence that does not exist.

Observed in TASK-006 session 4 (2026-10-15). A polling script launched both ports, sampled each one's guest cycle every 50 ms, and fired `screenshot` the first time a port crossed each of five target cycles. Ten captures were requested across the two ports, all ten returned ok:true with the correct absolute path, and eight files appeared. The same two were missing on two independent runs of the same script: the native captures for the 35M and 422M targets. The eight that did appear were correct and distinct.

It is not the filename and not a simple write race: requesting those exact two filenames on demand afterwards wrote both files correctly, and six rapid back-to-back native screenshots to the same directory all wrote correctly. The distinguishing factor between the working and failing cases has not been identified. Deliberately not guessed at, per psxrecomp/CLAUDE.md Rule 14.

Starting points for whoever picks this up: the handler is handle_screenshot / screenshot_file in runtime/src/debug_server.c (documented at docs/TCP_COMMANDS.md line 105, which also notes the old inline-hex-row variant was removed). Worth checking whether the capture is deferred to a render/present callback and whether the response is sent before the write completes or before a frame is actually available, and whether a capture requested while the previous one is still pending is dropped. The two failing targets were the first native capture of the run and one mid-run capture, so "first capture before the renderer is ready" is a candidate but does not by itself explain the mid-run one.

Also in scope, same file and same class of defect (native debug server not matching its own documentation or psx-beetle): native's `ping` returns only {pong, io_thread}, while docs/TCP_COMMANDS.md line 51 documents `ping` / `frame` as "Heartbeat + current frame number" and psx-beetle's ping returns frame and guest_cycles. Native's separate `frame` command does work. Because of this gap, cheap cycle polling against native has to go through `gcp_ring` (newest_cycle) instead, which pulls ring statistics to read one number. Bringing native's ping to parity with Beetle's removes that workaround and makes one polling path work against both ports.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 The conditions under which `screenshot` returns ok:true without producing a file are identified and stated, rather than worked around by retrying or by polling for the file
- [x] #2 A regression test written before the fix reproduces the silent failure (requesting captures the way the TASK-006 polling script did: repeated captures to distinct paths across a running session, including the first capture after launch), fails before the change and passes after
- [x] #3 `screenshot` and `screenshot_file` return ok:true only once the PNG is on disk, and return an error naming the reason otherwise; no success response can precede a completed write
- [x] #4 Native's `ping` returns the current frame number as docs/TCP_COMMANDS.md line 51 documents, matching psx-beetle's ping, so a single cycle/frame polling path works against both ports
- [x] #5 docs/TCP_COMMANDS.md is corrected if any documented behaviour for `ping`, `screenshot` or `screenshot_file` still does not match the implementation after the fix
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Verified against code: handle_screenshot_file writes via fopen+png_write_rgb then fclose unchecked and answers ok; native `ping` is a substring fast path on the I/O thread (io_thread_main) returning only {pong, io_thread}, so the `frame` handler never runs for ping.
1. Reproduce: launch native (PSX_BIOS_HLE=0 headless software), poll guest cycle with gcp_ring and fire `screenshot` to distinct paths, from boot, alone and alongside psx-beetle; count ok / error / file-present.
2. Ping: test-first unit test debug_pong_test for the pong line (frame, guest_cycles), then use it in io_thread_main.
3. Screenshot: test-first unit test png_write_verified_test, then png_write_file_verified (temp file, checked fflush/fclose, size check, rename) used by screenshot_file and the wide capture.
4. Correct docs/TCP_COMMANDS.md ping and screenshot rows. User decision 2026-10-15: harden and close as not reproducible.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-10-15: NOT REPRODUCED. Measured conditions (native PSX_BIOS_HLE=0 headless software): (a) 2,243 `screenshot` calls polled from boot to ~700M guest cycles at 50 ms: 921 answered ok:false 'display disabled' with no file (correct: GPU display off, e.g. early BIOS boot, the 35M-cycle target), 1,322 answered ok:true with the file present, 0 answered ok:true without a file; a second run (40 s) gave 889/1,329/0. (b) Five fixed-cycle targets (35M, 100M, 200M, 300M, 422M) on native alone, three runs, and one run beside psx-beetle: only the 35M target failed, with the explicit 'display disabled' error. The TASK-006 observation (ok:true, two native files missing, both runs) is therefore NOT explained by anything measured here. Unverified hypothesis, not a finding: the two missing files were error responses the throwaway script recorded as ok. The 422M target in the original runs sat at the first-SIO0 transition (421,670,333) whose display state was not captured.

Code defects found and fixed regardless: screenshot_file and the native-wide capture called fclose without checking it and never confirmed the size on disk; they now go through png_write_file_verified (temp file, checked flush and close, size check, rename, no temp left on failure), answering ok:true only after the PNG is in place and naming the reason otherwise (live: bad directory -> ok:false 'cannot open file'). Native ping carried only {pong, io_thread} because io_thread_main answers any request containing "ping" itself; it now returns frame and guest_cycles through debug_format_pong (live: frame 1716, guest_cycles 968857544).

AC#1 and AC#2 are closed on the user's decision ('harden and close as not reproducible'), not because the failure was reproduced: AC#1 is satisfied by the stated measurement of when ok:true occurs (never without a file in 2,243+ calls); AC#2's regression test is the unit test of png_write_file_verified (success, overwrite, no temp left, missing directory, un-replaceable destination), which cannot fail against 'before' code because that function did not exist. If the silent failure recurs it needs a capture of the raw response and the display state at that cycle. Beetle's own screenshot writer (beetle_debug_server.c) was not changed. Tests: ctest debug_pong_test and png_write_verified_test pass; both registered in runtime/CMakeLists.txt.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Native `ping` now returns frame and guest_cycles (matching psx-beetle) from a unit-tested formatter, and `screenshot`/`screenshot_file`/wide capture write through png_write_file_verified, which answers ok:true only after a size-checked rename and names the failure reason otherwise. The reported silent success (ok:true, no file) could not be reproduced in 2,243+ captures from boot to 700M cycles; every non-writing answer was an explicit 'display disabled' error. Closed as not reproducible on the owner's decision; AC#2's test covers the new verified-write function, not a reproduction. docs/TCP_COMMANDS.md ping and screenshot rows corrected.
<!-- SECTION:FINAL_SUMMARY:END -->
