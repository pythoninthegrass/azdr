---
id: TASK-058
title: Fix clipping in the last seconds of Beldo Voice4
status: To Do
assignee: []
created_date: '2026-12-12 05:06'
labels:
  - audio
  - bug
dependencies: []
references:
  - Assets/AzureDreams/Resources/Tower/Retail/Beldo/Voice4.ogg
  - docs/validation/TASK-014.01/README.md
  - tools/audio_levels.py
priority: low
ordinal: 105600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Found in the TASK-014.01 listening pass (2026-12-12, build WebGL-dev-audio-014b, headed Chrome): the owner heard clipping in the last 1 to 2 seconds of Beldo Voice4 (Tower/Retail/Beldo/Voice4, 16.32 s) when it played at gain 1 with all other audio stopped. The other five voices played without a reported problem. The shipped file does not clip at its native rate (ffmpeg astats: whole-file peak -0.27 dB, last 3 s peak -1.66 dB, no flat factor), so the cause is more likely in the build or the runtime than in the WAV to Vorbis conversion. Candidates to check: the AudioImportPostprocessor recompressing the clip at build time; WebGL resampling to the output rate (tools/audio_levels.py reports a resampled peak of 1.137 for Voice4 and 1.251 for Voice6, which overshoot 1.0); the playback gain of 1 in PlayBeldoVoice; and the retail source itself. Voice6 has the higher resampled peak and was not reported, so compare the two tails. Evidence and the audio log lines are in docs/validation/TASK-014.01/. Only a listener can confirm a fix.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The cause of the Voice4 tail clipping is identified (file, build import settings, resampling or playback gain) with measurements saved under docs/validation/
- [ ] #2 Voice4 plays through its last 2 seconds without audible clipping, confirmed by the owner on a Web-Dev build
- [ ] #3 Voice1 to Voice6 are re-checked for the same fault and the result is recorded
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
