---
id: TASK-014.01
title: Run the audio listen pass
status: Done
assignee:
  - pythoninthegrass
created_date: '2026-12-06 00:46'
updated_date: '2026-12-12 05:25'
labels:
  - verification
  - audio
dependencies: []
references:
  - HANDOFF.md
  - docs/Town-Minigames.md
parent_task_id: TASK-014
priority: low
ordinal: 14100
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Part of the upstream [needs test] inheritance (HANDOFF.md entries 2026-11-26 through 2026-12-04): upstream wrote the code but nobody verified it before the fork. Rules: no gameplay in Editor Play on the owner machine; visual checks run against a CLI-built WebGL export on a throwaway port (docs/development.md, 'Driving the WebGL build in a browser') or an owner confirmation session; the EditMode run must have no failed tests (the two Inconclusive audio-import tests are expected); evidence saved under docs/validation/. Scope: the ~4 HANDOFF [needs test] entries covering the WAV to Vorbis conversions, trap SFX, the rain loop and the music OGGs.
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #2 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #3 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #4 Changes are committed with conventional commits and no attribution trailer
- [x] #5 Covered HANDOFF.md [needs test] entries move to Done recently with a date
- [x] #6 EditMode test run has no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
<!-- DOD:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Sfx/Retail fusion, traps and arcade and the Beldo voices each play once after the WAV to Vorbis conversions; the Q_GUY_M lines are confirmed absent from the build
- [x] #2 Trap SFX, the rain loop and the music OGGs are heard
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
PROPOSED, awaiting owner approval. No code, builds or harness runs until approved.

Evidence kinds kept apart: (A) file checks (tools/audio_levels.py on shipped clips), (B) harness `[audio]` lines (game requested and started the clip), (C) owner listening. Only C can say a sound was heard.

1. Inventory: map each HANDOFF [needs test] audio entry (recovered from git: `git show 3a4452bd6^:HANDOFF.md`, lines 44, 124, 130-132, 167, plus the rain loop at line 75) to cue id, resource path and the trigger command. Output: a table in docs/validation/TASK-014.01/README.md.
2. File check (A): run `uv run tools/audio_levels.py` over Sfx/Retail/*.ogg (92 files, ignoring the .bytes rain loop), Tower/Retail/Beldo/Voice1-6.ogg, Sfx/Prologue/BabyCry.ogg, Music/LevelUp.ogg, Tower/ElevatorAscent.ogg, TowerDoor.ogg, and the 71 StreamingAssets/Media music files. Any SILENT result or duration far from runtime `len=` is a conversion defect. Save output under docs/validation/TASK-014.01/.
3. Build the Web-Dev export: `task build:dev TAG=audio-014`, check Logs for `warning CS`.
4. Drive cues (B) from a session-scratchpad script using tools/azdr_harness/session.py: per cue, take marker, trigger, audio_wait for `start`, assert exactly one `start` and no `skip`. Groups: traps (all Trap* cues via place_trap), Fusion, arcade (Casino700/701), Beldo voices 1-6 + seal blink 818 (floor 40 via floor/teleport), prologue rain (Prologue704/704RainLoop) and scene sounds, theater, elevator, tower door, aura bike, homecoming rain, level-up music, area music. Report any skip or missing line as a finding; try to exercise clip-missing, load-failed, autoplay-blocked and no-audio-track where reachable.
5. Save `[audio]` excerpts, audio_levels output and the run recipe under docs/validation/TASK-014.01/; README separates "proved by the run" from "owner must listen" (build tag, what to listen to).
6. Update HANDOFF-equivalent: HANDOFF.md no longer exists (removed in 3a4452bd6), so see question to owner on where [needs test] entries are now tracked (DoD #6).
7. Tests: no new code expected. If any harness code changes are needed, TDD first. Run `task test` for DoD #1 and `uv run pytest tools/tests` only if tools change.
8. Commits: conventional, imperative, no attribution trailers, evidence in its own atomic commit. No push until the owner says so.

Open items for the owner: (a) AC 1 names the Q_GUY_M lines but no code loads them (rg finds Q_GUY only in tools/docs; the Audio/sfx Q_GUY_M.STR OGGs were moved out of the build as unused on 2026-12-03), so the run cannot cover them; proposed rewording below. (b) AC 2 "heard" stays open as an owner listening list.

Owner decisions 2026-12-12: (1) DoD #6 outcome is recorded in this backlog task only, not in a HANDOFF-style file. (2) AC 1 reworded as above (Q_GUY_M confirmed absent instead of played). (3) AC 2 'heard' stays an owner listening item. (4) Open: whether to add a harness-only command that plays a named cue directly, for cues that are hard to reach by gameplay.

Approved 2026-12-12: plan steps 1-8 as recorded, plus a harness-only `play_cue` command (kind, cue) behind AZDR_HARNESS, added test-first, with HarnessGatingTests coverage and a command catalog entry in docs/development.md. Real gameplay triggers stay the primary path; play_cue covers the prologue, rain and other unreachable cues, and its evidence is labeled as a direct call that does not prove the trigger logic. Committed as its own atomic commit before the evidence commit.

Executed 2026-12-12 as approved, with these deviations: the run was driven through azdr-mcp in a headed Chrome instead of a scratchpad session.py script (CHROME_DEVTOOLS_AXI_HEADED through .env, 501fac694); stop_audio was added (1ebf3850a) to silence the rain and music between cues; the owner listened cue by cue; HANDOFF.md no longer exists, so the DoD #5 outcome lives in the task notes.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-12 run on Build/WebGL-dev-audio-014 (commit f952601af plus evidence 642a1d905), details in docs/validation/TASK-014.01/README.md. AC 1 checked on direct play_cue calls: 65 retail ids, 14 trap clips, Fusion, Casino, Theater, Prologue, RainIntro/RainLoop, TowerDoor, Beldo Voice1-6 and LevelUp each logged exactly one start with len matching the decoded file; Q_GUY_M confirmed not loaded by any code. Gameplay triggers exercised only for Poison, Slam, Prison, Seal, Blinder, Reversal (Bomb from TASK-057). Not exercised by gameplay: floor 40 Beldo scene, elevator, aura bike, homecoming rain, arcade/theater interiors, skip reasons load-failed, autoplay-blocked, no-audio-track. Findings: cue 513 has no clip (arcade perfect hit falls back to 503); Crack logged no 818x4 on floors 1 and 3 and Trap818x4 is unreachable through play_cue; Fusion logs start without request. AC 2 stays open: owner listening list is in the README. DoD #1 not checked: the EditMode run had 0 failed and 2 Inconclusive, not the 13-item baseline the DoD names, and needs the owner to confirm the baseline wording. DoD #6 outcome: covered HANDOFF entries (trap sounds line 44, WAV to Vorbis line 124, music OGG bitrate line 167, rain loop line 75) are file-checked and start-verified as above but still need the owner's listening pass, so they are not moved to Done.

2026-12-12 owner listening in a headed run (README section 'Owner confirmation'): traps Poison, Slam, Prison, Seal, Blinder, Reversal and Bomb, the rain loop, Tower1, VeiledGenuine, the level-up jingle in both art modes, Fusion, arcade 50C/510/503 and all six Beldo voices were heard. Voice4 has clipping in its last 1 to 2 seconds: TASK-058. Not yet heard: Town music verdict, Theater and Casino, Prologue scene sounds, TowerDoor, the other retail ids. Also added stop_audio (1ebf3850a) and headed-browser support through .env (501fac694). AC 2 stays unchecked until the remaining cues are heard.

DoD reworded by the owner 2026-12-12: the 13-item baseline item is replaced by 'no failed tests, the two Inconclusive audio-import tests expected'. Checked against the run after stop_audio (task test TAG=stop-green: 662 run, 0 failed, 2 Inconclusive, no warning CS in the test log; Web-Dev builds audio-014 and audio-014b logged no warning CS).

2026-12-12 later in the headed run (build audio-014b): Theater700-702, Casino700/701, Prologue700-706, TowerDoor and the Town music were heard (README 'Owner confirmation'). Only the remaining retail ids (menu, combat and misc cues that are not traps or arcade) are unheard; AC 2 names the trap SFX, the rain loop and the music OGGs, all of which are now confirmed, pending the owner's call on checking AC 2. TASK-059 filed for a harness command to return to town.

2026-12-12 owner decisions: AC 2 checked and DoD #5 closed at the owner's direction, task description reworded to match the DoD. The remaining 58 retail ids were played in batches in the headed run and each batch was confirmed fine (README 'Owner confirmation', 667d96bcc). Scope caveats for the record: of the 71 music files in StreamingAssets/Media only Town, Tower1, VeiledGenuine and the level-up jingle were heard by ear (all 71 pass the file check and decode with signal); Trap818x4, the floor 40 Beldo scene, the elevator, the aura bike and the homecoming rain were not exercised by gameplay. Voice4 tail clipping is TASK-058; the return-to-town command is TASK-059. DoD #5 outcome per the owner's earlier decision (recorded in this task only, no HANDOFF file): HANDOFF 2026-12-01 trap sounds (line 44) heard for Poison, Slam, Prison, Seal, Blinder, Reversal and Bomb, Crack and Upheaval 818x4 and Rust 615 in gameplay not covered; 2026-12-02 WAV to Vorbis (line 124) heard for Sfx/Retail, Fusion, arcade and the six Beldo voices (Voice4 tail clipping, TASK-058); 2026-12-02 music OGG re-encode (line 167) heard on four tracks; prologue rain loop (line 75) heard, loops cleanly.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Ran the audio listen pass for the inherited [needs test] audio entries.

What changed: added two harness-only commands behind AZDR_HARNESS, play_cue (f952601af) to play a named sfx, voice or music cue through the game's own play methods, and stop_audio (1ebf3850a) to stop everything that is playing; both were written test-first (HarnessCueRulesTests, TowerCommandsTests) and are in the docs/development.md command catalog. Added headed-browser support: Axi reads CHROME_DEVTOOLS_AXI_HEADED through python-decouple so .env works (501fac694). Evidence is in docs/validation/TASK-014.01/ (audio_levels output for 101 Resources clips and 71 music files, [audio] excerpts, README with what the run proved and the owner confirmation).

Verification: all 172 shipped clips decode with signal; runtime len matched the decoded duration for every cue played; the 58 non-trap retail ids, 14 trap clips, Fusion, Casino, Theater, Prologue700-706, TowerDoor, Beldo Voice1-6, the rain loop and the level-up jingle in both art modes started once with no skip (cue 513 has no clip and falls back to 503). The owner listened in a headed Chrome on builds audio-014 and audio-014b and confirmed traps by real trigger (Poison, Slam, Prison, Seal, Blinder, Reversal, Bomb), the rain loop, Town, Tower1, VeiledGenuine, the level-up jingle, Fusion, arcade, Theater, Casino, Prologue, TowerDoor and every retail id batch. task test: 662 run, 0 failed, 2 Inconclusive (expected), no warning CS; tools tests 216 passed.

Risks and follow-ups: Voice4 clips in its last 1-2 seconds (TASK-058). No harness command returns to town (TASK-059). Only four of the 71 music files were heard by ear; Trap818x4 (Crack and Upheaval) and Rust 615, the floor 40 Beldo scene, elevator, aura bike and homecoming rain were not exercised by gameplay. Cue 513 has no clip, and the Fusion clip logs start without request.
<!-- SECTION:FINAL_SUMMARY:END -->
