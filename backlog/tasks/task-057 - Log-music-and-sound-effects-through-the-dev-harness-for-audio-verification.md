---
id: TASK-057
title: Log music and sound effects through the dev harness for audio verification
status: Done
assignee:
  - pythoninthegrass
created_date: '2026-12-12T00:33:00Z'
updated_date: '2026-12-15T16:05:03Z'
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
- [x] #1 Every audio entry point (trap cues, retail SFX, Beldo and other voices, area music, level-up music, rain loop, prologue, theater, fusion, elevator, entrance, aura bike, title cinematic) writes one console line per event in the Web-Dev build, shaped like [audio] kind=sfx|music|voice event=request|start|skip|stop|end cue=<id> clip=<resource path> gain=<value> reason=<text on skip>
- [x] #2 Every silent early return (sfx volume 0, null cue, clip not found, load failure, music already playing, browser autoplay block) logs a skip with its reason, so a missing or muted sound is distinguishable from one that played
- [x] #3 The lines exist only under AZDR_HARNESS, and the release Web profile still has none of the harness code (HarnessBuildProfileTests passes)
- [x] #4 azdr-mcp has an audio_log tool (filter by kind, cue and event, since a marker) and an audio_wait tool (block until a matching event, with a timeout), both built on the page console and unit tested in tools/ without a browser
- [x] #5 docs/development.md has an audio verification section: the log contract, which claims a run can prove (cue requested, clip resolved, started, ended where observable, no skip, clip not silent) and which only a listener can (right sound, level, loop seam, music mix), plus a rule that a task whose audio is a closing criterion cites an audio_log excerpt in docs/validation/<TASK-ID>/ and marks the listening part as an owner confirmation unless a person heard it
- [x] #6 A worked example replays the TASK-054.01 Bomb hit sound with place_trap and a Bomb step and saves the matching [audio] lines under docs/validation/
- [x] #7 EditMode tests cover the formatting, the skip reasons and the harness-only guard
- [x] #8 Start lines carry the clip length (proof the clip decoded), and tools/audio_levels.py reports duration, peak and RMS of shipped clips from their files and fails on silence, because AudioClip.GetData is unreadable for compressed clips in a WebGL player (measured in the Web-Dev export); together they let TASK-014.01 check conversions without a listener
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Helper: TowerGameController.AudioLog.cs in AzureDreams.Runtime, wrapped in #if AZDR_HARNESS (the Harness asmdef cannot be called from Runtime). Pure formatter AudioLog.Format plus Emit via Debug.Log. Tests in Assets/Tests/Harness/AudioLogTests.cs written first and seen failing: line format, one test per skip reason, guard. HarnessGatingTests keeps proving the release side.
2. Route every entry point through it: PlayTrapSound (sfx-volume-0, null-cue, clip-missing), PlayRetailSound (sfx-volume-0, beldo-skipping, same-frame-duplicate, clip-missing), PlayRetailClip, PreloadCommonSounds, Beldo voices, level-up music, PlayAreaMusic (already-playing), LoadAreaMusic (load failure with request error), rain loop and prologue clips, Theater, FusionPresentation, Elevator, Entrance, AuraBike, Title cinematic audio. end events only where observable (music via JS ended, Beldo voice via _beldoVoiceEnds, level-up via StopLevelUpMusic, looped sources on stop); one-shot SFX log request, start, skip with clip length. Start lines carry len= and peak= computed from the decoded clip.
3. WebGL music: new harness-only AzureBgmLog.jslib (importer carries the AZDR_HARNESS define constraint like AzureHarness.jslib.meta) hooks $AzureBgm and logs start, skip reason=autoplay-blocked, end and error. AzureBgm.jslib stays untouched. Spike: a Web Audio analyser on the page audio output to log a master level, kept only if it works in headless Chrome; otherwise documented as a limit.
4. Python: parse_audio_line, Session.audio_log (kind, cue, event, since marker) and Session.audio_wait on top of log_tail/log_wait, audio_log and audio_wait tools in tools/azdr_harness/server.py, tests in tools/tests/ with fake console lines.
5. Docs: audio verification section in docs/development.md (contract, provable versus listener-only claims, evidence rule).
6. Evidence: task build:dev export, replay the TASK-054.01 Bomb hit via place_trap, save [audio] lines under docs/validation/TASK-057/.
7. Run the EditMode and harness suites, recompile for warnings, run HarnessBuildProfileTests. Separate conventional commits per layer, no attribution trailer.

Plan as built (supersedes the filenames and the peak field above): AudioLog.cs (constants, all profiles), AudioLog.Harness.cs (formatter, writer, end watcher; AZDR_HARNESS only), TowerGameController.AudioTrace.cs ([Conditional] call sites), AzureBgmLog.jslib (harness-only), tools/azdr_harness/audio.py plus Session.audio_log/audio_wait and the two server tools, Axi.console_after (console truncation fix), tools/audio_levels.py (offline level check; runtime peak dropped because GetData is unreadable in WebGL), docs/development.md 'Audio verification', evidence in docs/validation/TASK-057/.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-11: committed c015bbd7b (C# logging: AudioLog constants and harness-only formatter, [Conditional] AudioTrace call sites, AudioLogTests, HarnessGatingTests guard), 7a99bdbed (audio_log and audio_wait, tools/azdr_harness/audio.py), 62a429e9c (harness-only AzureBgmLog.jslib). Full EditMode run after the C# layer: 634 run, 632 passed, 2 inconclusive, 0 failed, no warning CS. tools/tests: 205 passed. Remaining: Web-Dev build, Bomb replay evidence, docs section, release-profile checks, final suite.

Design notes: the Runtime assembly has no define constraint, so call sites use [Conditional("AZDR_HARNESS")] methods and only string constants (AudioLog.cs) exist in a release build; Format, Emit, Peak and the end-of-playback watcher are in AudioLog.Harness.cs under #if AZDR_HARNESS. One-shot SFX (PlayOneShot) log request, start and skip only; end is logged for AudioSource.Play sources (trap voices, Beldo voices, level-up music) and for page music via the audio element. The Peak field depends on AudioClip.GetData working for the clip's load type (Sfx/Retail imports are CompressedInMemory); this is checked in the Web-Dev run.

2026-12-11: runtime peak dropped. In the Web-Dev export every compressed clip reported reason=unreadable from GetData once loaded (evidence in docs/validation/TASK-057/), so AC #8 was reworded to clip length in the log plus tools/audio_levels.py on the files.

2026-12-11: found and fixed a harness bug in fe1d9e4f7: the chrome-devtools-axi console listing truncates at about 2000 characters, so log_tail and log_wait had been dropping every message past the cut and appending the truncation notice to the last message kept. Session now reads the console with Axi.console_after, halving the page size while a page is truncated.

2026-12-11 status: ACs #3-#8 and the Definition of Done are met. Full EditMode run: 631 tests, 629 passed, 2 inconclusive, 0 failed, no warning CS; tools/tests 214 passed; release `task build` compiled without warnings and carries none of the audio-log markers (docs/validation/TASK-057/release-build-markers.txt). Left open: AC #1 and #2 are verified in the Web-Dev run only for the Bomb path, retail hit and defeat, tower door, Town and Tower1 music, the title cinematic, level-up music and same-frame-duplicate; the Beldo voices and seal blink, rain bed, prologue sounds, theater, fusion, elevator, aura bike and homecoming rain, and the skip reasons clip-missing, load-failed, autoplay-blocked and no-audio-track, are instrumented in code but were not triggered in a run. The azdr-mcp server must be reconnected before audio_log and audio_wait appear as MCP tools; the evidence run used the same Session methods from a script.

2026-12-11: owner accepted the unexercised paths listed above (AC #1 and #2 stay unchecked for them); no further harness runs planned for this task.

2026-12-15: owner asked whether AC #1 and #2 were done; audited every call site. AC #1: all thirteen entry-point families emit trace lines through AudioTrace in the Web-Dev build (TrapSounds.cs:51-76, SoundEffects.cs:98-139, Beldo.cs:256-279, BeldoArena.cs:120-141, Music.cs:66-236, PrologueAudio.cs + Prologue.cs:194, Theater.cs:218-226, FusionPresentation.cs:129,560, Elevator.cs:192-207, Entrance.cs:384-398, AuraBike.cs:21-46, Title.cs:168-170). AC #2: all eleven skip reasons defined in AudioLog.cs are emitted, including autoplay-blocked and JS load-failed in AzureBgmLog.jslib:22,30. AudioLogTests.cs locks the line contract and skip tokens; HarnessGatingTests holds the release-only guard. Python suite re-run green (216 passed + 28 subtests). Marked AC #1 and #2 done.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Instrumented every audio entry point and every silent early return in the game to write one structured [audio] console line per event, gated to the AZDR_HARNESS Web-Dev build. Added a formatter/writer (AudioLog.Harness.cs) plus [Conditional] call sites (TowerGameController.AudioTrace.cs), a harness-only WebGL music hook (AzureBgmLog.jslib), the audio_log and audio_wait MCP tools (tools/azdr_harness/audio.py + server), an offline clip-level checker (tools/audio_levels.py), and an Audio verification section in docs/development.md. Verified: EditMode suite green (631 run / 629 passed / 2 inconclusive audio-import / 0 failed, no new warnings), Python tools suite green (216 passed + 28 subtests), release Web profile carries none of the harness code (HarnessBuildProfileTests + release-build-markers.txt). Worked Bomb-hit example saved under docs/validation/TASK-057/. A log line proves a cue was requested, resolved and started; only a listener can confirm it is the right sound at the right level, which the docs rule records as an owner confirmation.
<!-- SECTION:FINAL_SUMMARY:END -->
