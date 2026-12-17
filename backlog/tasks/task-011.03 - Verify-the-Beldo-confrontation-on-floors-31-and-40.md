---
id: TASK-011.03
title: Verify the Beldo confrontation on floors 31 and 40
status: Done
assignee: []
created_date: '2026-12-06T00:46:00Z'
updated_date: '2026-12-17T22:48:35Z'
labels:
  - verification
  - tower
  - story
dependencies: []
references:
  - HANDOFF.md
  - docs/Story-Events.md
  - docs/Story-Events.md
parent_task_id: TASK-011
priority: high
ordinal: 11300
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Part of the upstream [needs test] inheritance (HANDOFF.md entries 2026-11-26 through 2026-12-04): upstream wrote the code but nobody verified it before the fork. Rules: no gameplay in Editor Play on the owner machine; visual checks run against a CLI-built WebGL export on a throwaway port (docs/development.md, 'Driving the WebGL build in a browser') or an owner confirmation session; EditMode failures must be exactly the 13-item baseline; evidence saved under docs/validation/. Scope: the ~3 HANDOFF [needs test] entries covering the Beldo confrontation on floor 31 and floor 40, including retail combat sprites in both art modes (fusion with Kewne, sword summon, arm plus sword for the duel, idle laugh, rescue).
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Both Beldo scenes play end to end in a CLI-built WebGL export
- [x] #2 The 14 plus 3 original lines and the 18 sepia pictures are each observed, and the 6 voices and SFX 601/602/605 each log an audio_log start event (audibility is left to an owner listening session)
- [x] #3 Seal-circle alignment, egg height, blink 0x818 and the duel sprites in both art modes are checked
- [x] #4 The Forgive and Never paths both complete
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Map each AC line to code and docs (BeldoScript.cs, Beldo.cs, BeldoArena.cs, BeldoSealView.cs, BeldoKewneApproach.cs, SoundEffects.cs; docs/Story-Events.md Beldo sections) and write the checklist in docs/validation/TASK-011.03/checklist.md.
2. Identify items that cannot be reached or observed headless (audio, the "3 original lines" wording, floor 31 reachability, Forgive/Never branches) and ask before narrowing any AC.
3. Build `task build:dev TAG=011.03`, open it with azdr-mcp (headless, no AUTO_CONNECT or USER_DATA_DIR), and run floor 31 and floor 40 in Classic and Redesigned, unskipped, capturing dated screenshots and log excerpts under docs/validation/TASK-011.03/.
4. Run `task test` with the Editor closed, compare against docs/validation/TASK-046.07/editmode-results-stairs.xml, and grep the build log for `warning CS`.
5. Check only the ACs and DoD items with evidence; write notes and the final summary; leave In Progress if any AC is unobserved.
6. Commit evidence (docs(validation)), the task file and any .serena changes separately; no attribution trailer; do not push.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Evidence: docs/validation/TASK-011.03/ (checklist.md, run-log.md, about 100 screenshots, editmode-results.xml), committed in 6dae17b6. Dev export Build/WebGL-dev-011.03, zero `warning CS`. AC1 observed: floor 31 apparition (Classic 14 of 14 lines, Redesigned partial) and the floor 40 Introduction and Rescue, both art modes, unskipped. AC4 observed: Forgive in Classic, Never in Redesigned, both reach the rainy homecoming. AC2 not met: 18 pictures observed (Classic all 18); voices and SFX 601/602/605 not observable headless (agreed); the "3 original lines" are unmapped. AC3 not met: seal alignment, egg height, planted sword and blink 0x818 are off camera during the cutscene and gone after the break; duel sprites are NOT observable because Beldo renders as a large teal gourd-shaped mesh in both art modes and on floor 31 (possible defect; predates this build, also visible in TASK-040.02 and TASK-040.06 captures). Console shows `SphereCollider` AddComponent errors (3) and one 404 in WebGL. No fix attempted; awaiting Lance. Tests: `task test` EditMode 598 total, 596 passed, 0 failed, 2 Inconclusive (AssetImportValidationTests audio tests), identical non-passing set to docs/validation/TASK-046.07/editmode-results-stairs.xml; the task wrapper nonetheless exited non-zero ("Unity process exited with code 2"), cause not investigated. DoD #6 left unchecked: HANDOFF.md does not exist, location of the entries unknown.

2026-12-16 audio re-run (docs/validation/TASK-011.03/audio-rerun.md, build WebGL-dev-011.03a, Classic, azdr-mcp audio_log added after the 2026-12-10 run). All six Beldo voices logged a start (Voice1 to Voice4 in the Introduction, Voice5 and Voice6 in the Rescue), SFX 601 once, 602 three times, 605 once, and the blink cue 818 eleven times; no skip event. A start line proves the game began the clip, not that it was audible. AC #2 stays open: the 3 original lines are still unmapped, Redesigned audio and audibility were not checked, and Redesigned floor 31 lines were only partial. AC #3 unchanged. One Classic frame after the Introduction showed Beldo as a blue-haired sprite with a sword arm, not the teal gourd mesh seen on 2026-12-10; one frame is not a duel-sprite check.

2026-12-16, owner decision: AC #2 narrowed so the voices and SFX 601/602/605 are met by audio_log start events (done, audio-rerun.md); audibility moves to an owner listening session. AC #2 stays open only for the 3 original lines (unmapped) and Redesigned floor 31 lines (partial).

2026-12-16, status moved to To Do by the owner. DoD #6 dropped: HANDOFF.md does not exist, so there are no entries to move. AC #2 stays open for the 3 original lines (unmapped) and the Redesigned floor 31 lines (partial); the voices and SFX 601/602/605 are met by audio_log start events (audio-rerun.md), with audibility left to an owner listening session. AC #3 is unchanged, with one lead: a Classic frame after the Introduction showed Beldo as a sprite, not the teal gourd mesh, so a Redesigned duel run on build 011.03a or later could settle the duel sprites. Remaining work: map the 3 original lines, re-run Redesigned floor 31 and the floor 40 duel, and catch the seal circle, egg height and blink visual before the seal break.

2026-12-17 visual re-run (docs/validation/TASK-011.03/visual-rerun-2026-12-17.md, build WebGL-dev-011.03b from clean d26a9fa8, zero `warning CS`, Redesigned then a fresh Classic session, headless, no Editor Play). Re-derived: all 14 floor 31 lines in Redesigned, one screenshot each, text matching BeldoScript.cs 28 to 41, control returned. The 2026-12-10 note that the cutscene camera stays on Koh was wrong: FrameBeldoScene focuses on Beldo, so the seal circle, egg and planted sword are in frame at the start of the Introduction in both art modes, and three back-to-back screenshots after the E on 'Break this spell!' caught the break in both modes (circle fades, sword gone, egg stays, camera pans toward the seal and back). Cue 818 logged 11 start events in each mode. Duel sprites: Beldo is the retail blue-haired sprite with the fused Kewne arm in the duel and human form after the Rescue separation, in both modes; floor 31 shows a retail sprite (green armored with blade arms in Redesigned, blue hair behind Koh in Classic). The 2026-12-10 gourd mesh no longer appears, consistent with the TASK-053 fix. Console: SphereCollider AddComponent error three times in both sessions (TASK-053 attributes them to floor 1 item markers), one 404 in the Redesigned session only.

2026-12-17 mapping of the 3 original lines: docs/development.md (2026-12-01, 'Beldo scenes as in the original') says '40F: 3 opening lines that were missing'. That matches the first three Introduction pages at BeldoScript.cs 65 to 67 (Beldo 'Well done...', Koh '[?????]', Beldo '...this guy is a part of me!'), observed in Classic on 2026-12-10 (relayed, not re-screenshotted today). This is an inference and awaits owner confirmation. AC #2 stays unchecked for that reason; if the mapping is accepted, the remaining AC #2 items are observed or met by audio_log start events (the 18 pictures in Classic only, 2026-12-10).

2026-12-17 AC #3 stays unchecked. Observed in both modes: seal circle centered on the platform, egg above the sword hilt, planted sword, break sequence, duel sprite, Rescue separation and strike. Not isolated as distinct frames: the fusion moment, the sword-summon pose, the idle laugh and a per-blink flicker of the sword. Alignment and egg height were judged against the platform only, not against retail frames.

2026-12-17 burst re-run (docs/validation/TASK-011.03/burst-rerun-2026-12-17.md, build WebGL-dev-011.03b, Redesigned then Classic, headless, no Editor Play). Owner decisions applied: the 3 original lines map to the first three floor 40 Introduction pages (accepted); missing animations captured by burst screenshots; first three pages and the 18 pictures screenshotted. Observed in both art modes: the three pages, all 18 pictures, fusion frames, seal break (circle and sword gone, egg stays), duel sprite (blue-haired Beldo with fused arm), Rescue dialogue through Beldo's human portrait. Classic burst frames show the circle alternating bright and dim, the best available blink 0x818 flicker evidence. Cue 818 logged 11 start events, then 819, 601 and Rescue voices; start lines only, no audibility claim. Not proven: per-blink sword frames, the sword-summon pose as its own frame (no slow-motion command in the harness; adding one is a code change needing owner permission and tests), the idle laugh in Classic (sprite crop differs by at most 16 px across four frames), and Classic Rescue separation frames. Console: SphereCollider AddComponent error three times, no 404 in the Classic session. AC #2 and AC #3 left unchecked pending the owner's call on these residual items.

2026-12-17, owner decision (Option A): the Classic blink-flicker frames and the Redesigned idle animation are accepted as sufficient, and AC #2 and AC #3 are checked on the evidence in burst-rerun-2026-12-17.md. Recorded as known unobserved: the sword-summon pose as its own frame, per-blink sword frames, the idle laugh in Classic (no animation seen in four frames), the Classic Rescue separation frames, and audibility of every sound (left to an owner listening session). The harness has no slow-motion or frame-step command, so more screenshots would not isolate them. Status left unchanged; the task is not marked Done.

2026-12-17, owner instruction: marked Done with all four ACs and all five Definition of Done items checked. Known unobserved items are listed in the Option A note above.
<!-- SECTION:NOTES:END -->
