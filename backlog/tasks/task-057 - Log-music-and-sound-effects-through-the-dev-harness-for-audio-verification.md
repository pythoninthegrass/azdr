---
id: TASK-057
title: Log music and sound effects through the dev harness for audio verification
status: To Do
assignee: []
created_date: '2026-12-12 00:33'
labels:
  - harness
  - audio
  - verification
  - tooling
dependencies: []
references:
  - TASK-054.01
  - TASK-014.01
  - tools/azdr_mcp.py
  - tools/azdr_harness/server.py
priority: medium
ordinal: 104600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Nothing the game does with audio reaches the page console, so a harness session cannot tell whether a cue was requested, loaded, skipped or played. TASK-054.01 hit this: the Bomb trap hit sound (PlayTrapSound("601")) could not be observed, and PlayTrapSound returns silently when _sfxVolume is 0, the cue is null or the clip is missing (TowerGameController.TrapSounds.cs:48-54). The same silent exits exist in PlayRetailSound and PlayRetailClip (SoundEffects.cs:94,108), PlayAreaMusic and LoadAreaMusic (Music.cs:64,82; WebGL music goes through the AzureBgmPlay jslib call) and the level-up music. Add structured audio logging in the AZDR_HARNESS build only, expose it through the azdr-mcp server (tools/azdr_mcp.py is only the launcher; the tools live in tools/azdr_harness/server.py and session.py), and write down which audio claims a harness run can prove and which still need a person listening. A log line proves the game asked for and started a clip, not that it is audible, so the contract must keep those two kinds of evidence apart.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Every audio entry point (trap cues, retail SFX, voices, area music, level-up music, rain loop) writes one console line per event in the Web-Dev build, shaped like [audio] kind=sfx|music|voice event=request|start|skip|stop|end cue=<id> clip=<resource path> gain=<value> reason=<text on skip>
- [ ] #2 Every silent early return (sfx volume 0, null cue, clip not found, load failure, music already playing) logs a skip with its reason, so a missing or muted sound is distinguishable from one that played
- [ ] #3 The lines exist only under AZDR_HARNESS, and the release Web profile still has none of the harness code (HarnessBuildProfileTests passes)
- [ ] #4 azdr-mcp has an audio_log tool (filter by kind, cue and event, since a marker) and an audio_wait tool (block until a matching event, with a timeout), both built on the page console and unit tested in tools/ without a browser
- [ ] #5 docs/development.md has an audio verification section: the log contract, which claims a run can prove (cue requested, clip resolved, started, ended, no skip) and which only a listener can (right sound, level, loop seam, music mix), plus a rule that a task whose audio is a closing criterion cites an audio_log excerpt in docs/validation/<TASK-ID>/ and marks the listening part as an owner confirmation unless a person heard it
- [ ] #6 A worked example replays the TASK-054.01 Bomb hit sound with place_trap and a Bomb step and saves the matching [audio] lines under docs/validation/
- [ ] #7 EditMode tests cover the formatting, the skip reasons and the harness-only guard
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Define the [audio] line format and a small AudioLog helper under AZDR_HARNESS with a failing EditMode test per skip reason. 2. Route PlayTrapSound, PlayRetailSound/PlayRetailClip, the area and level-up music paths and the rain loop through it. 3. Add parse helpers plus audio_log and audio_wait to tools/azdr_harness (session.log_tail based) with Python tests. 4. Write the docs section and the worked TASK-054.01 example against a task build:dev export. 5. Run the full suite, recompile for warnings and the release-profile guard test.
<!-- SECTION:PLAN:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
