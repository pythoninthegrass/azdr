# TASK-040.06 live run

Dev export `Build/WebGL-dev-beldoskip` (tag `beldoskip`, built 2026-12-10 after the sound muting change). `Logs/webgl-dev-beldoskip.log` has no `warning CS` lines. Driven through azdr-mcp in an isolated headless session: `new_game`, `enter_tower {"generated": false}`, `floor 40`, `key` with `ms`, `kill`, `hp`. The owner PlayerPrefs plist hash is the same before and after (`plist-before.sha`, `plist-after.sha`).

Default art in a fresh session is Redesigned; Classic was set with `art {"style": "classic"}`.

## Redesigned art

| Step | Result | Screenshot |
| --- | --- | --- |
| Walk into Beldo's range (`key S ms 4500`) | Introduction opens, skip prompt top right | `redesigned-01-intro-prompt.png` |
| Short press, `key Q ms 400` | page unchanged | `redesigned-02-after-short-press.png` |
| `key Q ms 2500` | scene fast-forwards (frame taken after the flashback, on the "Do you... understand" page) | `redesigned-03-skipping-flashback-passed.png` |
| After the skip | scene over, control returned | `redesigned-04-after-skip-intro.png` |
| `kill` | Victory scene opens with the prompt | `redesigned-05-victory-prompt.png` |
| `key Q ms 2500` | Koh returns to town and the rainy homecoming scene starts | `redesigned-06-after-victory-skip-homecoming.png` |

## Classic art

| Step | Result | Screenshot |
| --- | --- | --- |
| Introduction | opens with the prompt | `classic-01-intro-prompt.png` |
| `key Q ms 2500` | scene fast-forwards and ends, control returns | (state check) |
| `key Q ms 6000`, then `kill` while Q is still down | Victory page still up after about 4 s of continuous hold: the held-on-entry guard blocked the skip | `classic-02-held-on-entry-no-skip.png` |
| After the 6 s hold ended, still on floor 40 | no skip fired | (state check) |
| New `key Q ms 2500` | area becomes Town | (state check) |
| New game, Introduction skipped, `hp 1`, one step | Rescue scene opens ("Ohhh?! W... what happened?") with the prompt | `classic-03-rescue-prompt.png` |
| `key Q ms 2500` | fast-forwards through the separation, the sword hand-over, the strike and Kewne's lines and stops on the choice; Koh holds the sword; prompt hidden | `classic-04-skip-stops-at-choice.png` |
| 5 s with no input | choice still shown | `classic-05-choice-waits-5s.png` |
| `key Q ms 2500` on the choice | choice still shown | `classic-06-choice-survives-q-hold.png` |
| `key S`, `key E` ("Betrayal is never forgiven") | Kewne's farewell page; prompt back | `classic-07-never-branch-prompt-returns.png` |
| `key Q ms 2500` | area becomes Town (homecoming) | (state check) |

## Not proven live

- The Forgive branch was not driven; only Never was.
- No watched (unskipped) run was compared with a skipped one. End state is argued from the design: every script step still runs through the same code. Observed: the Rescue scene ran after a skipped Introduction (so the absorbed-Kewne lock was released), the sword was in Koh's hand at the choice, Never reached Kewne's farewell, and Victory and Rescue endings reached town and the homecoming.
- Kewne leaving the party and hut after Never was not inspected in the browser.
- Sound muting was not heard; it is not observable headless.
- The console shows `Can't add component because class 'SphereCollider' doesn't exist` and one 404; neither string appears in `Assets/AzureDreams/Scripts` or the diff, and no baseline build was compared.
