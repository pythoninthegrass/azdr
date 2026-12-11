# TASK-050 live run

Build: `task build:dev TAG=050` -> `Build/WebGL-dev-050`, log `Logs/webgl-dev-050.log`: "Build Finished, Result: Success", 0 `warning CS` lines (see build-result.txt). No C# changed; the export is the current main (0e0ce9d8).
Driver: azdr-mcp `open_build dev-050` (isolated headless Chrome, throwaway port), no Editor Play mode.

## Session 1 (command transcript, in order)

| Step | Command | Reply / observed |
| --- | --- | --- |
| 1 | `state` after boot | area Town (title screen up), floor 0 |
| 2 | `teleport {"cell":[5,5]}` | refused: "teleport cell needs the tower; the area is Town" (Town refusal intact) |
| 3 | `new_game` | `{requested:true, pollState:"area becomes Town"}` |
| 4 | `enter_tower` | `{requested:true, pollState:"area becomes Tower"}` |
| 5 | `state` | area Tower, floor 1, hp 16/16, mp 100/100, cell [1,1] |
| 6 | `teleport {"cell":[6,6]}` | `{teleported:true, cell:[6,6]}`; `state` then reported cell [6,6], position [6,0.55,6] |
| 7 | `floor {"floor":12}` | `{before:1, after:12}`; `state` reported floor 12 |
| 8 | `spawn {"species":"kewne","level":5}` | `{species:"Kewne", level:5, cell:[41,36]}`; screenshot shows it beside Koh |
| 9 | `kill {"all":true}` | `{killed:9}` (floor enemies plus the spawn); player went level 1 to 8, max HP 16 to 49 |
| 10 | `hp {"value":5}` | `{before:41, after:5, max:49}`; `state` hp 5/49 |
| 11 | `mp {"value":0}` | `{before:100, after:0, max:100}`; `state` mp 0/100 |
| 12 | `give {"item":"gold sword"}` / `take` | `{item:"Gold Sword", amount:1}` both |
| 13 | `seed {"seed":173}` | `{seed:173, appliesTo:"the next floor built"}` |

Screenshots: `*-floor12-after-spawn.png`, `*-floor12-after-kill.png`.

Not observed: the effect of `seed` (it applies to the next floor built and no later floor was built), the inventory contents after `give`/`take` (`state` does not report the bag; only the command replies were checked), and the enemy count after `kill` beyond its reply and the screenshot. One creature remains beside Koh after `kill all`; it was not identified (likely the party Kewne, unconfirmed).

## Owner PlayerPrefs (AC2)

Owner plist: `~/Library/Preferences/unity.Bravini Games.Azure Dreams.plist` (company Bravini Games, product Azure Dreams).

First baseline was taken at 01:13:01 while the CLI build was still running (the build log closed at 01:19:23). The plist then changed at 01:13:13 (102 to 131 bytes, now keys UnityGraphicsQuality and unity.cloud_userid, no game save keys). That change falls inside the Unity batch build and 4 to 6 minutes before any browser session opened; the batch build as the cause is likely but not proven. That baseline is therefore not used as evidence.

Clean check: with no Unity process running, plist state recorded, then a full session (`open_build`, `new_game`, `enter_tower`, `state`, `close_build`), then recorded again. `owner-prefs-before-session.txt` and `owner-prefs-after-session.txt` are identical (mtime 01:13:13, size 131, same SHA-256, same keys). `EnterTower()` calls `TownSaveVariables.Save()` and `new_game` clears the save stores, so those PlayerPrefs writes did happen, in the WebGL page's own browser storage in the isolated headless profile, never in the Editor's plist.

Limit: the second session did not run the tower commands of session 1; those do not write PlayerPrefs on their own, but this was not separately measured.
task test (Editor closed, Web-Dev activated by the task): 544 tests, 13 failed.
Failing set identical by name to docs/validation/TASK-040.02/editmode-full-final.xml (no new, none missing).
warning CS lines in Logs/editmode-20261210-012238-profile.log: 0.

## Addendum: seed and kill re-check (session 3, same dev-050 export)

Flow: `new_game`, `enter_tower`, `floor 12`.

- `kill {"all":true}` returned `{killed:4}`. A second `kill {"all":true}` was refused with "no enemies on this floor", so the floor was clear. (Session 1 killed 9 on a different run with a spawn added; the counts are not comparable.)
- `seed 173` then `floor 12`: arrival cell [4,10] (`*-seed173-a.png`). Repeating `seed 173` then `floor 12`: arrival cell [4,10] and the same room, enemy in the same place (`*-seed173-b.png`). `seed 999` then `floor 12`: arrival cell [7,12] and a different room (`*-seed999.png`). Session 1 with no seed set arrived at [40,37]. The same seed reproduced the floor and a different seed changed it.
- The creature that stays next to Koh after `kill all` (and appears on every fresh floor, moving relative to Koh between shots) is consistent with the party Kewne familiar. Not confirmed by a state field.
- Owner plist: it was not recorded at the start of this session, so there is no before/after pair for it. It now has mtime 01:23:03, size 102 and the same SHA-256 as the first baseline (UnityGraphicsQuality gone). 01:23:03 is during the `task test` run (started 01:22:38) and before this session opened, so this session did not write it. The plist therefore flipped between its two states at the CLI build (01:13:13, 102 to 131 bytes) and at the Unity test run (01:23:03, back to 102 bytes). Both are Unity batch runs, which makes them the likely writers; the browser sessions never changed it (sessions 1 and 2 are covered by the before/after files above). Inference from timing, not proven.

Still not observed: bag contents after `give` and `take` (`state` has no bag field; command replies only).
