---
id: TASK-019
title: Attribute interpreter fallback during normal play
status: In Progress
assignee:
  - claude
created_date: '2026-10-15 23:13'
updated_date: '2026-10-21 03:10'
labels: []
milestone: m-1
dependencies:
  - TASK-018
documentation:
  - docs/timing.md
  - >-
    backlog/tasks/task-010 -
    Verify-AOT-static-overlay-coverage-reaches-town-dungeon-in-game.md
  - >-
    backlog/tasks/task-007 -
    Investigate-OVMOVIE.BIN-head-layout-for-AOT-sharding.md
priority: high
ordinal: 22000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-010's session notes recorded a finding that was never investigated: during ordinary town play (frame 272599), overall dispatch_interp_fallback (218.5M) dwarfs static_hits (61.7M), and static_address_misses is 545M -- all outside the four named AOT image ranges that TASK-010 checks one at a time. For a static recompilation, how much of ordinary play still falls back to the interpreter, and why, is a more fundamental faithfulness/performance question than confirming four specific regions have hits.

A second known gap feeding this: TASK-007 found that OVMOVIE.BIN's head (0x80176800, 0x0-0x19AC, PsyQ libpress MDEC code) runs 425M interpreted instructions during the intro FMV and was never added to the AOT static profile (aot/overlays.json has no OVMOVIE entry; task-005's description named OVMOVIE but task-005 split it out, and no task since has picked it up for AOT coverage).

Using the anchors from the reachable-state-anchors task (T-A), break down the interpreter-fallback and address-miss counters by PC range at each anchor phase (street, tower 2F, mid-tower, boss, Gym-built town, and the intro FMV; see Implementation Notes for which of these exist today). For each distinct PC range with meaningful fallback volume, classify it as: (a) already covered by an existing aot/overlays.json image but not hitting static dispatch for a reason worth finding, (b) a missing overlay image that should be added to the AOT profile, or (c) genuinely self-modifying or data-driven code that cannot be statically covered. Feed confirmed gaps back into aot/overlays.json, including the OVMOVIE head.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 For the anchors that exist today (street, tower 2F) and the intro FMV, dispatch_interp_fallback and static_address_misses are broken down by PC range using the native debug server's existing counters (overlay_loader_status, dirty_ram_stats per_pc, overlay_static_entries), measured as a counter delta over a fixed frame window after the anchor is loaded and settled, and the top contiguous ranges accounting for the bulk of fallback volume are identified
- [ ] #2 Each identified range is classified as (a) existing-image-but-not-hitting, (b) missing-overlay-candidate, or (c) self-modifying/data-driven, with the evidence for the classification stated
- [x] #3 The OVMOVIE head (0x80176800, TASK-007's 0x0-0x19AC code region) is added to aot/overlays.json as a new image and the static pipeline (psxrecomp/tools/aot_overlay_pipeline.py) runs clean with it included. Added `ovmovie.head` (fixed_address_extents, confidence `confirmed-static-runtime`, expected_records 8→9); pipeline verified 9 images / 9 recipes, all guards match, 34,351 published variants. Live on the title screen: `overlay_static_entries(0x80176800, 0x80178800)` shows 31,672 native entries and 23M+ total static_hits, including all three expected entries (0x801768AC, 0x80177844, 0x80176F2C) plus the interpreter-fallback entries at 0x80176F58/0x80176F68. Boot-to-title screenshot captured (see commit dc701f3).
- [ ] #4 Every other confirmed missing-overlay-candidate from this task is either added to aot/overlays.json with a passing static pipeline run, or recorded as deferred with a named blocker if adding it is not safe within this task's scope
- [ ] #5 A committed PEP 723 script under ./scripts/ (not a scratchpad script) performs the per-anchor counter breakdown for every anchor name scripts/anchors.py knows, and can be re-run against a future build, including for towermid, boss1 and the Gym-built town once those anchors exist
- [ ] #6 docs/timing.md (this repo) gains a section recording the interpreted-vs-static share found at each measured anchor, replacing its current 'Interpreter fallback and timing' placeholder figures, and lists mid-tower, first boss and Gym-built town as pending with the task that unblocks each, so the table is measurable progress over time rather than a one-off report
- [ ] #7 PENDING, blocked on TASK-018 building the towermid and boss1 anchors: the same breakdown and classification (#1, #2) for mid-tower and first boss. Leave unchecked; do not close this task without it or an explicit decision from Lance to descope
- [ ] #8 PENDING, blocked on TASK-040 (Gym-built town anchor): the same breakdown and classification (#1, #2) for the Gym-built town. Leave unchecked; do not close this task without it or an explicit decision from Lance to descope
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-10-20 honest-state rewrite (nothing in this task has been started; no code or counter data exists yet).

WHAT IS UNBLOCKED NOW (#1-#6). TASK-018 is still In Progress with 2 of 4 anchors built, and this task's dependency is satisfied only for those two:
- street: `uv run --script scripts/anchors.py goto street` (savestate slot 3). Staged, not natural: New Game with the default name Koh, a frame-pinned opening, then warp_to_street(). Reproduced on 2 cold boots with a reload check each. TASK-018 AC#4 is open because story/party flag parity with a natural street is not established, so fallback numbers here may differ from real play. State this caveat next to the street numbers in the doc.
- tower 2F (not "tower floor 1" as this task originally said): `goto tower2f` (slot 4). Natural Continue from scripts/fixtures/card1_tower2f.mcd. Reproduced on 3 cold boots.
- intro FMV: no anchor needed; cold boot and measure during the intro. TASK-007 already measured 425M interpreted instructions in OVMOVIE's head (0x80176800, 0x0-0x19AC, PsyQ libpress MDEC code).
- OVMOVIE AOT entry (#3) does not depend on any anchor and can be done first.
The anchors' savestates are gitignored and only exist where the goto commands were run (saves/anchors/card/scph1001/). Re-create them on your machine with the commands above; they need disc/ and a BIOS, boot headless on --memcard-dir saves/anchors/card,. Never reuse a memory card after a boot (a Continue rewrites it), see docs/playtests.md.

WHAT IS STILL BLOCKED (#7, #8). mid-tower and first boss need Lance to play to an elevator and card-save (TASK-018 next steps, docs/playtests.md#anchor-status-and-next-playtest); Gym-built town is TASK-040. Do not fake these by warping; do not mark #7/#8 done from the existing two anchors.

MEASUREMENT RECIPE (design intent, not yet exercised):
1. Launch via scripts/anchors.py helpers (launch_process, load_savestate using the generation counter, then settle_guard AND wait for a nonzero hero position mirror; see TASK-018 session 8 gotchas: room-ready flags go ready before the hero is placed).
2. Counters are cumulative since process start and a savestate load does not obviously reset them, so take overlay_loader_status and dirty_ram_stats per_pc snapshots before and after a fixed frame window (count frames, headless runs about 350 fps) and report the delta. Verify against the debug server docs whether a reset exists before relying on absolute values.
3. dirty_ram_stats per_pc rows carry pc, hits, insns, entries, occ_crc/occ_ok and ext_ra (psxrecomp/docs/TCP_COMMANDS.md, section dirty_ram_stats per_pc). occ_ok=1 with a CRC is an interior gap in live native code; occ_ok=0 with a CRC is a band whose compiled occupant is resident but CRC-missing; CRC 0x00000000 means nothing compiled spans this PC (BIOS/kernel/boot EXE). These map directly onto classes (a), (c) and (b) respectively, but confirm per range. overlay_static_entries(addr_lo, addr_hi) splits static_hits per entry address.
4. A static anchor (standing still) may under-represent ordinary play. Also record a short scripted-input window if one is cheap, and say which you measured.
5. scripts/debug_tcp.py already has overlay_loader_status and overlay_static_entries wrappers; check whether dirty_ram_stats needs one added (tests first, per this repo's TDD rule). Follow the PEP 723 convention in scripts/anchors.py (uv run --script shebang, decouple config, sh subprocesses, match-based dispatch, Usage/Args/Note docstring).

AOT EDIT PATH (#3, #4). aot/overlays.json is the profile ("psxrecomp AOT methods v1", images[] with id, method, confidence, evidence, extents[]). The pipeline is psxrecomp/tools/aot_overlay_pipeline.py and regenerates generated/overlays_static*.c, which is committed, so a profile change means a regenerate, a build, and a boot-to-title screenshot before commit. Read an existing images[] entry for the exact extent fields before writing the OVMOVIE one, and cite TASK-007's findings as the evidence string.

DOC TARGET (#6). Decided: docs/timing.md in this repo, not psxrecomp/docs/internal/FAITHFUL_TIMING_PLAN.md (that plan is Tomba 2-centric and lives in the submodule). Update its 'Interpreter fallback and timing' section with the per-anchor table, move the entries from 'Not measured' as they get measured, and keep every figure sourced. Do not edit the fork's plan for this task.

ENVIRONMENT NOTES. Use a git worktree if another agent is active in the main checkout; `task build` fails in a fresh worktree unless disc/ is present (untracked; symlink the main checkout's). Pick a debug port other than 4370 when another instance may be running. Task state: leave this task In Progress until #7 and #8 are done or descoped by Lance.
<!-- SECTION:NOTES:END -->
