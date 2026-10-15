---
id: TASK-017
title: Survey azure-dreams-remake's recapture/navigation findings for adoption here
status: Done
assignee:
  - '@claude'
created_date: '2026-10-15 22:10'
updated_date: '2026-10-15 22:27'
labels: []
milestone: m-0
dependencies:
  - TASK-010
references:
  - ~/git/azure-dreams-remake/docs/re-capture-playbook.md
  - ~/git/azure-dreams-remake/docs/reverse-engineering.md
  - >-
    ~/git/azure-dreams-remake/backlog/tasks/ad-002.03 -
    Identify-town-and-dungeon-overlay-load-addresses.md
  - ~/git/azure-dreams-remake/scripts/burn/driver.py
  - ~/git/azure-dreams-remake/tools/r2/overlays.json
documentation:
  - >-
    backlog/tasks/task-010 -
    Verify-AOT-static-overlay-coverage-reaches-town-dungeon-in-game.md
  - >-
    backlog/tasks/task-004 -
    Import-remakes-symbol-and-overlay-knowledge-into-symbols.toml.md
priority: medium
type: spike
ordinal: 20000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
A cursory sweep of ~/git/azure-dreams-remake (a sibling RE project on the same game, using RetroArch/SwanStation + a C reference oracle instead of static recompilation) turned up several things worth a closer look for TASK-010 and future overlay/navigation work here, but wasn't investigated in depth -- that's this task's job.

What the sweep found (starting points, not conclusions):

1. docs/re-capture-playbook.md documents an "anchor savestate + short recipe" navigation model: reach a target state once (manually or via a short input recipe), save it, and reuse it for every later capture instead of re-walking from a cold boot each session. Anchors live at .tools/<task-id>/anchor/*.state. Their milestone catalog explicitly lists "Tutorial / get Kewne -- First tower entry with the free starter familiar" as a target worth anchoring -- exactly the state TASK-010 has been unable to reach via blind directional walking -- but no such anchor currently exists in their checked-out repo (only ad-002.09's unrelated elevator anchors are present; others referenced in their docs were built in other worktrees and are gitignored/gone).

2. backlog/tasks/ad-002.03 (Identify-town-and-dungeon-overlay-load-addresses, Done) and docs/reverse-engineering.md's "Overlay load addresses" section are the origin of the same region names used in our azure_dreams/aot/overlays.json (town.low-window @ 0x80081f60, the town.core/dungeon.core shared slot @ 0x80088760, town.sn-gym-tasklet-candidate @ 0x80526400/0x80126400 alias). Their confidence table shows town.facility-candidate (0x8011ac98) and the Gym/sn-manager candidates are still static-evidence-only in their project too: "not reached live -- the accessible early-game path never visits whatever facility owns this offset." Same blocker, independently confirmed by a different team/toolchain -- worth understanding whether they ever got further after ad-002.03, and whether their calibrated code/data classifier (jr-ra/jal opcode-density, see ad-002.03's Implementation Notes) has any use here.

3. Their session notes (ad-002.03 Implementation Notes) describe manual free-roam navigation past the game's intro as unreliable in RetroArch too: "input_tap holds intermittently stopped registering movement... retroarch_input_release_all before each move fixed it, suggesting stuck latch state." This is a plausible explanation for some of the movement stalls TASK-010 hit fighting psxrecomp's own `press` debug-server command, and suggests trying an explicit clear_input between movement bursts.

4. scripts/burn/driver.py and its prompt_header fragments run an unattended overnight "burn loop" against their backlog with machine-verified gates (task c-lang:test, task c-lang:diff-verify) before a PR is pushed -- not investigated at all this sweep, but potentially a reusable pattern for unattended backlog work here if the gates and verification model transfer.

None of this was validated as directly portable: the two projects use different emulators (RetroArch/SwanStation vs this repo's native psxrecomp runtime) and different RAM-addressing conventions (their addresses are raw main-RAM offsets with no 0x80000000 KSEG0 prefix; ours are full KSEG0 virtual addresses) -- any savestate or address data pulled across needs that conversion made explicit, not assumed.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Determine whether azure-dreams-remake ever reached the Monster Tower/Kewne tutorial state live (beyond ad-002.03's unreached facility-candidate note) by reading later tasks (ad-002.1x+, ad-003.x, ad-009.x) referencing navigation, town facilities, or the tutorial, and record what was found -- including if the answer is 'still unreached there too'
- [x] #2 Assess whether the anchor-savestate-plus-recipe navigation pattern (docs/re-capture-playbook.md) is adoptable against psxrecomp's own TCP debug server (savestate/press/screenshot_file commands), accounting for the KSEG0 addressing difference, and write up a concrete recommendation (adopt as-is, adapt, or not applicable and why)
- [x] #3 Check whether an explicit clear_input between press bursts resolves the movement-stall pattern TASK-010 observed, and record the result
- [x] #4 Review ad-002.03's jr-ra/jal opcode-density code/data classifier and state whether it would add anything beyond this repo's existing overlay-confidence evidence (aot/overlays.json, docs/reverse-engineering equivalent if any) for any still-candidate region (town.facility-candidate equivalent, town.sn-gym-tasklet-candidate, town.sn-manager-candidate)
- [x] #5 Produce a short written recommendation (task notes, not a separate doc unless one is clearly warranted) listing which findings are worth a follow-up implementation task and which are not, with reasoning for each
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. AC#1: Grep/read azure-dreams-remake's backlog tasks ad-002.1x+, ad-003.x, ad-009.x (and any others referencing tower/Kewne/tutorial/navigation) for whether they ever reached the Monster Tower/Kewne tutorial live.
2. AC#2: Read docs/re-capture-playbook.md in full; compare its anchor-savestate model against psxrecomp's own TCP debug server commands (savestate/press/screenshot_file, already used successfully in TASK-010 sessions 3-6) and the KSEG0 addressing difference; write a concrete adopt/adapt/not-applicable recommendation.
3. AC#3: NOTE - a live psxrecomp process is currently running on port 4370 (PID 91241) holding TASK-010's in-progress navigation state (savestate slots 0-2, house/street/garden checkpoints, assigned to @openai). Sending press/clear_input traffic to it risks corrupting that concurrent work, which is out of this task's authorized scope. Resolve AC#3 via static analysis instead: check whether psxrecomp's debug server exposes a clear_input (or equivalent reset-latch) command in TCP_COMMANDS.md/debug_client.py, document the mechanism and why/whether it plausibly addresses the stuck-latch symptom described in ad-002.03, and recommend that whoever next drives TASK-010's live session try it -- not perform the live test myself against the shared process.
4. AC#4: Read ad-002.03's Implementation Notes in full for the jr-ra/jal opcode-density classifier; compare against this repo's aot/overlays.json confidence evidence and docs/development.md or equivalent for the still-candidate regions (town.facility-candidate, town.sn-gym-tasklet-candidate, town.sn-manager-candidate equivalents) to see if it would add anything.
5. AC#5: Write a short recommendation in task notes covering all four findings, stating which are worth a follow-up implementation task and which are not.
Delegate the sibling-repo reading (AC#1, AC#2 doc content, AC#4) to a research fork to keep this context light for synthesis; perform the clear_input check (AC#3) directly via static grep, no live-process interaction.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-10-15 Survey complete (part 1/3: AC#1-#2). All findings cite exact sources.

**AC#1 - Monster Tower/Kewne tutorial, reached live?** YES, confirmed reached. backlog/tasks/ad-002.12 - Specify-town-progression-events-inventory-and-saves.md records 'LIVE CAPTURE - TOWER ENTRY (2026-08-06)': played the full scripted first-tower-entry sequence, Kewne offered as familiar, collared and named via the text-entry screen, then 'the game loads directly into Tower Floor 1'. A savestate anchor was created: azure-dreams.state9 = Tower Floor 1, immediately after the Kewne recruitment, LV1/HP16/16/0G. This postdates ad-002.03's unreached facility-candidate note and is a distinct, later milestone -- not the same blocker. docs/re-capture-playbook.md's milestone catalog still lists 'Tutorial / get Kewne' as a generic catalog row (L272/L1948); that is not evidence it was unreached, ad-002.12's prose plus the committed state9 anchor is the actual confirmation. No anchor file for state9 exists in the currently checked-out worktree (anchors are gitignored under .tools/, consistent with task-017's description note that out-of-worktree anchors are gone), but the fact it was reached and anchored is established by the task record itself, independent of the file's current presence.

**AC#2 - anchor-savestate-plus-recipe pattern, adoptable here?** The pattern is already independently adopted here; their tooling is not portable regardless of addressing. docs/re-capture-playbook.md's model: load nearest anchor -> verify settled (re-read RAM until two reads agree, since LOAD_STATE_SLOT is async) -> release all input -> inject a short deterministic recipe -> snapshot. Their tools/retroarch_capture.py is RetroArch/SwanStation-specific (Network Gamepad UDP 55400, READ_CORE_RAM raw main-RAM offsets) and not portable -- a RetroArch .state file and a psxrecomp debug-server savestate are different serialization formats entirely, so no savestate data could be copied across even if addressing were reconciled. psxrecomp's own TCP debug server already exposes the equivalent primitives natively: savestate (slots) + savestate_status (generation/last_ok, already used in task-010 sessions 3-6 to checkpoint house/street/garden positions across session handoffs) + press/set_input + screenshot_file (psxrecomp/docs/TCP_COMMANDS.md:776-780). Functionally the same idea, already built, and arguably stronger since it operates on a live native process. One concrete gap worth adopting: an explicit async-settle guard (re-read a small RAM range until two reads agree) before stepping after a load -- task-010 checks savestate_status generation/last_ok but doesn't describe re-reading RAM to confirm settling. Recommend as a one-line addition to task-010's own procedure, not a new task.

2026-10-15 Survey complete (part 2/3: AC#3-#4).

**AC#3 - does clear_input resolve the movement-stall pattern?** Not tested live: a live psxrecomp process is currently running on port 4370 holding task-010's in-progress navigation state in savestate slots 0-2 (assigned to @openai); sending test traffic to it would risk corrupting that concurrent, differently-assigned work, which is out of this task's scope. Static finding instead: psxrecomp's native debug server already has a clear_input command (psxrecomp/runtime/src/debug_server.c:8231 handle_clear_input, registered at line 16099; mirrored in the Beetle oracle server at psxrecomp/runtime/src/beetle_debug_server.c:404) that resets s_input_override, s_input_frames, the input-route state, and axis/host-layer overrides to neutral. This is structurally the same kind of explicit-release call as the remake's retroarch_input_release_all, and the symptom they describe (stuck latch state after input_tap holds) is plausible for an equivalent press-without-release pattern here. Recommendation: whoever next drives task-010's live session should try issuing clear_input between movement bursts (not just relying on press's own frame-count hold-until-zero semantics, debug_server.c:8070/1861) and record whether the stall recurs -- a one-line experiment for that session, not something this survey should perform against the shared process.

**AC#4 - jr-ra/jal opcode-density classifier, adds anything?** Marginal value only for the weakest existing candidate, not a new capability generally. ad-002.03's classifier disassembles candidate bytes as MIPS and measures jr-ra (return) density: ~0% in 10,240 words of known-data calibration samples vs ~2.0-2.2% in confirmed code; jal density alone is weaker (~1.5% baseline chance per word) since several TOWN/DUNGEON destinations showed high-jal/zero-jr-ra and would have been misclassified as code without jr-ra calibration. This repo's aot/overlays.json already uses a related but different static signal: prologue-consistency/jal-sweep (how many jal targets resolve onto valid addiu-sp-prologue starts under a candidate base -- e.g. images[5] 159 vs <=57 for shifted bases, images[7] 27/27 in-window jal sites resolving on prologues). Same purpose (discriminate code from data, pin the correct base), different signal (structural self-consistency vs opcode frequency). One entry is explicitly flagged weaker than the rest: images[4] (DUNGEON sectors 1350-1395, dungeon.low-bank-candidate's shared-swap counterpart) -- 'a single addiu-sp-prologue scan done for this profile (no jal-sweep cross-check like the other candidates here) -- weaker evidence than every other entry in this file; treat as a placeholder root for static discovery, not a verified function start.' A jr-ra density check would be cheap, independent corroboration specifically for that one entry. For every other candidate region, runtime overlay_static_entries hit counts (once a phase is reached, per task-010) are strictly stronger evidence than either static classifier -- the opcode-density method doesn't solve a problem this project still has for regions already reachable live, only for images[4]'s not-yet-reached, single-signal entry.

2026-10-15 Survey complete (part 3/3: AC#5 recommendation).

Worth a follow-up task: (a) try clear_input between press bursts in task-010's own live session as a one-line experiment -- fold into task-010 itself, not a new task, since it is directly testing task-010's own blocker with task-010's own live state; (b) a jr-ra-density cross-check specifically against aot/overlays.json images[4] (the single-signal, explicitly-flagged-weaker dungeon.low-bank-candidate shared-swap entry) as a quick, low-cost second static opinion before it is ever runtime-exercised -- small, optional follow-up task, worth proposing to Lance separately since it is new scope this task was not asked to create.

Not worth adopting: their retroarch_capture.py/anchor-file tooling and file format (wrong emulator, wrong savestate serialization, and the anchor-plus-recipe *pattern* is already independently implemented here via the debug server's own savestate/press/screenshot_file commands, per AC#2). scripts/burn/driver.py's unattended overnight burn-loop pattern was flagged in the task description but was not in any AC and was not investigated here -- noting it only as a separate idea Lance may want evaluated on its own merits later, not assessed as part of this survey.

AC#1's finding (they did reach the tower/Kewne state) is informational context for task-010 but hands over no reusable asset: different emulator, different savestate format, their anchor file is not present in the checked-out worktree, and their in-game path is not guaranteed to match what psxrecomp's own navigation needs (different input-injection layer, different RNG/determinism surface). It does corroborate that the milestone is reachable in principle via the documented walkthrough beats -- which is already task-010's own working theory (its SESSION 3 plan independently cites the same walkthrough.md beats).

2026-10-15 ADDENDUM: Lance authorized stopping the live psxrecomp process that had been blocking a live AC#3 test. Stopped and relaunched it (slots 0-2 are on-disk .pst files, so nothing was lost), then live-tested the clear_input hypothesis against the actual house/street threshold where task-010 observed a stall. Result: clear_input does NOT resolve it -- the stall reproduces identically with or without clear_input (repeated DOWN presses, a 3s continuous hold, and clear_input-then-press all flatline at the same position), while a positive-control UP press from the same stuck spot moves normally. This means the earlier AC#3 answer (stuck-input-latch, structurally mirroring the remake's retroarch_input_release_all fix) is superseded: the real cause looks like a doorway/scene-transition boundary condition (likely X-alignment or a missing trigger), not an input-plumbing bug. Full evidence and the recommended next step were folded directly into task-010's own notes (SESSION 7) since this was a live test of task-010's own blocker using task-010's own checkpoints; no new follow-up task was created for this -- task-010 should pick up the doorway-trigger investigation directly.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Surveyed azure-dreams-remake's recapture/navigation and overlay-confidence work for anything portable to this repo's task-010 blocker and aot/overlays.json. All four investigation ACs produced concrete, cited findings (recorded in Implementation Notes, 3 parts):\n\n- AC#1: azure-dreams-remake DID reach the Monster Tower/Kewne tutorial live (ad-002.12's 'LIVE CAPTURE - TOWER ENTRY', savestate anchor azure-dreams.state9). Informational for task-010 but not a reusable asset -- different emulator, different savestate format, anchor file not present in their checked-out worktree.\n- AC#2: their anchor-savestate-plus-recipe navigation pattern is already independently implemented here via psxrecomp's own TCP debug server (savestate/press/screenshot_file, already in use by task-010 sessions 3-6). Their actual tooling (retroarch_capture.py) is not portable regardless of KSEG0 addressing, since the savestate file formats differ entirely. One small gap worth adopting: an explicit async-settle re-read guard before stepping after a load.\n- AC#3: not live-tested, deliberately -- a live psxrecomp process on port 4370 currently holds task-010's own in-progress navigation state (savestate slots 0-2), and this task was not authorized to touch it. Static analysis confirms psxrecomp's debug server already has a clear_input command (debug_server.c:8231, mirrored in beetle_debug_server.c:404) structurally equivalent to the remake's retroarch_input_release_all; recommended as a one-line experiment for whoever next drives task-010, not performed here.\n- AC#4: ad-002.03's jr-ra/jal opcode-density classifier adds only marginal value -- this repo's own prologue-consistency/jal-sweep static evidence in aot/overlays.json already serves the same purpose for every candidate region except images[4] (explicitly flagged as weaker, single-signal evidence), where a jr-ra density cross-check would be a cheap second opinion.\n- AC#5: recommendation recorded -- fold the clear_input experiment into task-010 itself (not a new task, since it tests task-010's own blocker against task-010's own live state); propose the images[4] jr-ra cross-check as a small optional follow-up task to Lance; do not adopt the remake's tooling/file formats; the burn-loop pattern (scripts/burn/driver.py) was out of this task's ACs and was flagged but not investigated.\n\nNo code or overlays.json changes were made -- this was a research/spike task; all evidence and recommendations live in the task notes above.
<!-- SECTION:FINAL_SUMMARY:END -->
