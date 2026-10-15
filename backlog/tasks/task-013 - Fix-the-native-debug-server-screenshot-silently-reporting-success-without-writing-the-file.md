---
id: TASK-013
title: >-
  Fix the native debug server screenshot silently reporting success without
  writing the file
status: To Do
assignee: []
created_date: '2026-10-15 07:25'
updated_date: '2026-10-15 07:33'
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
- [ ] #1 The conditions under which `screenshot` returns ok:true without producing a file are identified and stated, rather than worked around by retrying or by polling for the file
- [ ] #2 A regression test written before the fix reproduces the silent failure (requesting captures the way the TASK-006 polling script did: repeated captures to distinct paths across a running session, including the first capture after launch), fails before the change and passes after
- [ ] #3 `screenshot` and `screenshot_file` return ok:true only once the PNG is on disk, and return an error naming the reason otherwise; no success response can precede a completed write
- [ ] #4 Native's `ping` returns the current frame number as docs/TCP_COMMANDS.md line 51 documents, matching psx-beetle's ping, so a single cycle/frame polling path works against both ports
- [ ] #5 docs/TCP_COMMANDS.md is corrected if any documented behaviour for `ping`, `screenshot` or `screenshot_file` still does not match the implementation after the fix
<!-- AC:END -->
