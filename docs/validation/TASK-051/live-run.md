# TASK-051 live run (2026-12-10)

Build: `task build:dev TAG=051` (Build/WebGL-dev-051, Web-Dev profile, no `warning CS` lines in Logs/webgl-dev-051.log). Opened with the azdr-mcp `open_build` tool (isolated headless session, no AUTO_CONNECT or USER_DATA_DIR). Title and New Game were reached with trusted CDP `press Enter` through chrome-devtools-axi; every hold below was sent as `command("key", {...})` through the MCP server.

| Step | Call | Result | Screenshot |
| --- | --- | --- | --- |
| Boot | | black opening | 051-boot |
| Enter | press Enter | title menu, New Game selected | 051-after-enter |
| Enter | press Enter | prologue, angel dialogue, Skip [Q] prompt | 051-after-newgame |
| Short hold | `key` Q ms 1000 | still in the angel dialogue (below the game's 2 s threshold) | 051-after-short-hold-1000ms |
| Hold 1 | `key` Q ms 2500 | skips to the next prologue stage (baby scene) | 051-after-hold-2500ms |
| Hold 2 | `key` Q ms 2500 | next stage (Wreath dialogue) | 051-after-second-hold-2500ms |
| Hold 3 | `key` Q ms 2500 | prologue ends, Koh in town, no Skip prompt | 051-after-third-hold-2500ms |
| Input resumes | `key` down ms 600 | state position z 57.035 to 60.965 (cell 57 to 61) | state output |

Each 2 s hold skips one prologue stage, so three holds finish it, matching TASK-040.03. The reply to `key` returns at once with `{key, ms}`; waits between steps were `chrome-devtools-axi wait`.

Owner PlayerPrefs plist (`~/Library/Preferences/unity.Bravini Games.Azure Dreams.plist`): sha1 before the browser session 4b25aaee405347ce5dc13f2a9425225903f4d906; unchanged after the session (plutil -p diff empty, same sha1).
