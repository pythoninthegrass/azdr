---
id: TASK-018
title: Reachable game-state anchors for scripted verification
status: In Progress
assignee:
  - '@claude'
created_date: '2026-10-15 23:13'
updated_date: '2026-10-16 03:49'
labels: []
milestone: m-1
dependencies:
  - TASK-017
documentation:
  - docs/walkthrough.md
  - >-
    backlog/tasks/task-010 -
    Verify-AOT-static-overlay-coverage-reaches-town-dungeon-in-game.md
  - >-
    backlog/tasks/task-017 -
    Survey-azure-dreams-remakes-recapture-navigation-findings-for-adoption-here.md
priority: high
type: task
ordinal: 21000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-010 spent seven sessions hand-steering the hero through town with the debug server's press/set_input commands and position-table probing, and never reached the Monster Tower or a dungeon floor. That blind-walking approach does not scale: every later verification task (overlay coverage, memory-card save/load, audio, interpreter-fallback attribution, cycle accuracy in combat) needs the ability to reliably reach a named game state from a cold boot, not a fresh multi-hour navigation effort each time.

Build a committed, scripted tool that drives the native debug server from boot to a fixed set of named savestate anchors, using the walkthrough's critical-path beats (docs/walkthrough.md) instead of undirected exploration. Known findings to build on, all from TASK-010's and TASK-017's notes: the title-screen input recipe (DOWN then CROSS = New Game; START opens a card-manager trap; CROSS confirms, CIRCLE cancels; press masks are active-low, frames>=6); the hero position field at 0x80083218 (s16 X/Z, relocates at scene transitions); a house/street doorway stall that TASK-017 showed is a scene-transition boundary condition, not an input-plumbing bug (ruled out clear_input as a fix) and needs a real resolution here (e.g. a room/map-ID read or wtrace on scene-transition writes, instead of blind retries); and TASK-017's recommended settle guard (re-read a small RAM range until two consecutive reads agree before stepping after a savestate load).

Required anchors, each as a debug-server savestate plus the committed script step that reaches it from the previous anchor (or from boot for the first): street (post-intro, outside the house), Monster Tower floor 1 immediately after recruiting Kewne, a mid-tower floor, the first boss encounter, and a Gym-built town (the Gym is a 30000g structure suggested later by Barry the Blacksmith -- needed because town.sn-gym-tasklet-candidate cannot be exercised on a fresh save). Each anchor must be reproducible from a cold boot by re-running the script, not just left as a live-process savestate slot.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A committed PEP 723 script under ./scripts/ drives the native debug server from a cold boot to each of the five named anchors (street, tower floor 1 post-Kewne, a mid-tower floor, the first boss, Gym-built town), saving a debug-server savestate at each and verified by a Rule-5 screenshot at each anchor
- [ ] #2 The script follows this repo's PEP 723 script convention: uv run --script shebang, a requires-python and bounded-dependency script block with an exclude-newer cutoff, python-decouple for config (ports, BIOS/disc paths), sh for subprocesses, and a Usage/Args/Note docstring with match-based subcommand dispatch, matching ~/git/hello_pep_723/hello's shape
- [ ] #3 The script talks to the debug server through a small TCP client owned in ./scripts/, not through psxrecomp/tools/debug_client.py
- [ ] #4 The house/street doorway stall (TASK-017 session 7) is root-caused and resolved (not merely avoided) using a structural signal such as a room/map-ID variable or wtrace on scene-transition writes, and the fix is documented
- [ ] #5 Each anchor's savestate load is followed by the settle-guard pattern (re-read a small RAM range until two consecutive reads agree) before any further input is sent, and this is documented as the reusable pattern for anchor consumers
- [ ] #6 Running the script twice from a cold boot reaches the same five anchors both times (determinism check), or any non-determinism found is documented with its cause
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Phase 0 - scaffold (AC#2, AC#3):
- Build scripts/debug_tcp.py: minimal JSON-over-newline TCP client for the native debug server (port from config, python-decouple), exposing read_ram/write_ram/press/set_input/clear_input/savestate/savestate_status/screenshot_file/wtrace_range/wtrace_dump/overlay_loader_status/overlay_static_entries/ping as typed methods. Not psxrecomp/tools/debug_client.py -- a new, small client owned here.
- Build scripts/anchors.py: PEP 723 script (uv run --script shebang, requires-python + bounded deps with exclude-newer, python-decouple for BIOS/disc/port config, sh for subprocess launch of build-verify/Azure_Dreams, match-based subcommand dispatch) matching ~/git/hello_pep_723/hello's shape. Subcommands: launch (cold boot), goto <anchor> (replay from nearest prior anchor or boot), verify <anchor> (load savestate + settle-guard + screenshot), run-all (cold boot through all 5, twice for determinism check).
- settle-guard helper: re-read a fixed small RAM range (position-table bytes, e.g. 0x80083218 len 8) after every savestate load or scene transition until two consecutive reads agree, before sending further input. Documented in scripts/anchors.py docstring as the reusable pattern (AC#5).

Phase 1 - root-cause the doorway stall (AC#4), blocks every anchor past "street":
- Reuse existing savestate slot 0 (house, frame 769708, X=942 Z=607) from TASK-010/017 as the live test bed rather than re-walking from boot, since this is diagnosis, not a committed-script replay yet.
- wtrace_range around the position-table/scene-state area, then press DOWN repeatedly through the known stall point (Z=876) and wtrace_dump filtered to the write window to find what, if anything, SHOULD write at the threshold but doesn't -- or what a successful transition writes elsewhere (candidate: a room/map-ID byte near 0x80083218, or a trigger-volume/flag table). Cross-reference against overlay_loader_status while straddling the threshold in case a scene-local overlay swap is involved.
- Once a structural signal is identified (room-ID write, trigger flag, or required X-alignment window), encode the real fix into the script's house->street step (e.g. wait for the room-ID write, or approach the doorway at the required alignment) and confirm the street scene is reached deterministically, not by retrying blindly.
- Document the root cause and fix in task notes and as a comment in anchors.py at the transition step (AC#4).

Phase 2 - street anchor from cold boot (AC#1 anchor 1):
- Encode title-screen recipe (DOWN, CROSS; never START) -> intro/dialogue skip -> house -> street using the Phase 1 fix, from a cold-launched process (not the reused slot 0), savestate + Rule-5 screenshot.

Phase 3 - tower floor 1 post-Kewne (AC#1 anchor 2):
- From street, navigate to the Monster Tower entrance per walkthrough.md's "Begining"/"The Monster Tower" sections, trigger the Kewne recruitment dialogue, enter floor 1. Use the same structural-signal approach (not blind walking) for any further doorway-like transitions found en route; if a new stall of the same class appears, resolve it the same way rather than retrying.

Phase 4 - mid-tower floor (AC#1 anchor 3):
- From tower floor 1, descend/ascend to a representative mid floor (walkthrough.md 3.A/3.D); exact floor number is an implementation detail, document which floor and why it's representative (distinct monster set or trap type per 3.D).

Phase 5 - first boss (AC#1 anchor 4):
- From a tower anchor, reach the first boss encounter per walkthrough.md's tower section.

Phase 6 - Gym-built town (AC#1 anchor 5):
- From street/town, earn or force 30000g (write_ram to the gold field if a legitimate grind is impractical within this task's scope -- document which approach was used and why) and trigger Barry's Gym-build offer and completion.

Phase 7 - determinism check (AC#6):
- Run anchors.py run-all twice from cold boot; diff which anchors/savestates are reached and any RNG-sensitive divergence; document non-determinism if found rather than hiding it.

Checkpoints: report progress and flag early if any phase threatens to repeat TASK-010's multi-session stall pattern, rather than grinding silently. Phase 1 is the highest-risk/highest-value phase -- if it doesn't resolve this session, stop there and hand off with the same rigor as TASK-010's session notes (frame, slot, exact state) rather than leaving a partial undocumented attempt.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-10-16 SESSION 1 (Phase 0 + Phase 1, not complete). Built scripts/debug_tcp.py (TASK-018 AC#3: owned TCP client, not psxrecomp/tools/debug_client.py) and scripts/anchors.py (AC#2: PEP 723, decouple config, sh subprocess, match-dispatch, settle_guard() per AC#5). Fixed param-format bugs against the real debug server while building: read_ram/write_ram/wtrace_range/wtrace_dump/overlay_static_entries all need addr fields as hex STRINGS ("0x..."), not JSON ints (debug_server.c's json_get_str+hex_to_u32 path); read_ram's payload key is "hex", not "data"; set_input's buttons field is also a hex string, but press's buttons field is a plain int (json_get_int) -- these two commands are inconsistent with each other in the real server, not just undocumented.\n\nDiscovered and worked around a debug-server bug: `savestate op=load` frequently drops the TCP connection with a zero-byte response -- sometimes on the load request itself, sometimes on the very next request after it -- even though the load silently succeeds server-side (confirmed via savestate_status on a fresh connection: generation increments, last_ok=1, last_slot matches). debug_tcp.py's DebugClient.call() now catches this (ConnectionDropped) and retries once on a fresh connection. This is a real runtime defect (TCP server, not guest code) worth its own fix upstream per psxrecomp/CLAUDE.md Rule 15, but out of this task's scope; documented in scripts/debug_tcp.py's ConnectionDropped docstring so the next consumer doesn't re-debug it. Also found savestate slots are range 0..11 (not unbounded); TASK-018's anchors use slots 3-7, leaving TASK-010's 0-2 (house/street/garden) untouched.

2026-10-16 SESSION 1 continued: AC#4 doorway stall investigation, PARTIAL, corrects a false premise in TASK-010/017's prior notes. Loaded TASK-010's slot 0 (house, X=942 Z=607) and slot 1 (labeled 'street' in TASK-010 SESSION 3) side by side: slot 1 is NOT the street. Its position-table reading (942, 876) and its screenshot are BYTE-IDENTICAL to the stuck frame reached by pressing DOWN from slot 0 to the Z=876 wall. TASK-010 SESSION 3's 'the table froze after a house->street transition' theory is wrong -- there was no transition; the hero simply never left the house, and the saved 'street' checkpoint is actually still the house's entry room, at the exact spot movement stops.\n\nMapped the room's real collision shape by testing all 4 directions from multiple positions (not just DOWN, which is all TASK-010/017 tried): from spawn (942,607), RIGHT is blocked immediately (a wall divides the hero's half of the room from the family-NPC half visible on screen -- they are not in the same walkable area), DOWN reaches the Z=876 wall, and that wall is solid for every X from 607 to 942 (scanned by walking LEFT along it) -- not a single stuck point, a whole room edge. LEFT and UP are the only directions that move the hero off the Z=876 wall. CROSS (interact) and TRIANGLE (jump) at the wall do nothing. SQUARE opens the item/command menu (0G, no items) confirming this is genuinely the game's opening moments, not a desynced save.\n\nFound a real, working transition: there is a dark doorway sprite in the top-left corner of the room, obstructed by a plant-pot prop that blocks direct frontal approach. Routing around it (from spawn: DOWN x1, LEFT x4, UP x1, then RIGHT+UP x2, then UP x1) reaches it and triggers an actual scene load -- a NOW LOADING spinner screen, confirmed by screenshot, and the position table discontinuously jumps (785,605)->(1632,608) then resets to (800,608) in the new scene, which is the real signature of a scene transition TASK-017 predicted but never observed. However the destination room is visually near-identical to the entry room (same furniture style, same gray-stone-path backdrop at the bottom) and its south side also hard-caps at Z=876 -- so this doorway leads to another interior room, not yet to the exterior street.\n\nTried to isolate a room/scene-ID variable by diffing the full 2 MB RAM image between the pre-transition baseline and the post-transition state: too noisy to read by inspection (21,624 byte diffs, ~6,700 of them in runs of 1-2 bytes) because the two snapshots are also separated by real elapsed game time (animation, timers, RNG), not just the transition itself. This approach needs narrowing (wtrace scoped to the exact transition frame only, or two snapshots taken at the same elapsed-frame-count in a controlled A/B) rather than a blind whole-RAM diff -- not completed this session.\n\nAC#4 status: corrected a false premise and found a genuine second transition (progress), but the exterior street exit and a clean structural signal (room-ID byte) are still not identified. Did not yet touch Ghidra/static analysis of the collision or door-trigger code, which per this repo's source-of-truth priority (psxrecomp/CLAUDE.md Rule 2: disasm/Ghidra before runtime guessing) is probably a faster path to the real signal than further live trial-and-error movement, which is the exact anti-pattern this task exists to replace. Native process left running on port 4370 (pid 8734) for session continuity; savestate slots 0-2 untouched (still TASK-010's house/street/garden, the 'street' label on slot 1 should be treated as wrong going forward); no new anchor slots (3-7) populated yet.

2026-10-16 SESSION 1 continued: static-analysis pivot. Ghidra MCP is not connected in this session's environment (ToolSearch found nothing); psxrecomp/tools/overlay_xref.py (a MIPS disassembler over captured overlay bodies, build-verify/overlay_captures.json.d) IS available and the right tool in principle, but `word`/`func` on 0x80083218 returned NOT COVERED -- no captured overlay's load range spans that address. Cross-checked against town.low-window's range (0x80081F60-0x80084F60, which does span it): TASK-010 SESSION 3 already established that during house/town play this region holds live gameplay data, not the low-window code image, so there is no swappable-overlay body to disassemble here -- the code touching this address during house play is part of the always-resident main program, which overlay_xref's capture set does not index (it only tracks swapped overlay bodies). imm-searching for the boundary constants (876 / 0x36C and its low-address-word form 0x3218 / 12824) across all 351 captures found zero sites either way. Static analysis via the tools actually available this session is a dead end for this specific address without Ghidra.\n\nFell back to one precise (non-blind) live instrumentation instead of resuming trial movement: wtrace_range scoped tightly to 0x80083210-0x80083230 (not the earlier broad 0x80080000-0x80090000 sweep), captured while repeatedly pressing DOWN at the Z=876 wall. Clean, non-noisy result: every 2 frames, a copy routine at pc 0x8004D0AC/0x8004D0B8/0x8004D0C4 (ra=0x8004D6C8, interpreted/dirty-ram path -- cpu_pc=0, func id 0x00000F40, not a statically-recompiled address) rewrites 0x8008321C/0x8008321E/0x80083220 with the SAME unchanging values (0x03AE=942, 0x036C=876, 0) every single frame, copying from a source pointer that advances in lockstep (a1/s1=0x80083270, destination s0=0x8008322C, i.e. a 16-byte-stride struct copy). This confirms TASK-010 SESSION 3's standing theory that 0x80083218 is a downstream MIRROR of the hero's real position, refreshed from 0x80083270 every frame, not the authoritative value itself or anything collision-related. The actual movement/collision decision happens further upstream of 0x80083270, not found this session.\n\nStatus: AC#4 still open. Concrete, reusable findings for whoever continues: (1) the mirror-copy call site (ra=0x8004D6C8) and its source pointer (0x80083270) are the next trace target -- wtrace_range scoped to 0x80083270 (not 0x80083218) during the same blocked-DOWN press should reach one layer closer to the real collision check; (2) Ghidra MCP needs to be connected for a real static answer, since overlay_xref.py's capture-based search cannot see always-resident main-program code; (3) the room topology/exit findings from the first half of this session (false 'street' label on slot 1, the obstructed top-left doorway that DOES trigger a real transition) stand independent of this address-chasing and are not invalidated by it.\n\nStopping live investigation here for this session per the task's own checkpoint plan, rather than continuing an open-ended chase matching TASK-010's historical pattern. Native process left running on port 4370 (pid 8734); scripts/debug_tcp.py and scripts/anchors.py scaffold are committed-ready (AC#2/#3 met) but anchors.py's goto/run-all subcommands are still stubs pending AC#4's resolution.
<!-- SECTION:NOTES:END -->
