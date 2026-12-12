# TASK-057 evidence

Build `Build/WebGL-dev-audio` (Web-Dev profile, built from the TASK-057 commits), driven through `tools/azdr_harness/session.py` in the harness's own headless Chrome profile.

- `bomb-step-audio.txt`: the `[audio]` lines the TASK-054.01 Bomb step caused (`place_trap bomb [5, 5]`, then `key Down` from `[5, 6]`).
- `bomb-run.json`: the same run with every `[audio]` event since the page launched (title cinematic, Town and Tower1 music, tower door, a monster hit and defeat, level-up music, the Bomb cues) and the first `sfx start` after the step.
- `getdata-unreadable-run.json`: an earlier build that tried to report a clip peak from `AudioClip.GetData`. Every compressed clip answered `event=peak reason=unreadable` once loaded, which is why the player does not report levels and `tools/audio_levels.py` reads the files instead.

The log proves requests, starts, skips and ends. It does not prove a sound was audible or correct; that stays an owner confirmation.
