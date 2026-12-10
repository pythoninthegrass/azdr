# TASK-015.01 live run (Blume Brainwash)

Build: `task build:dev TAG=t015` (Web-Dev export, `Build/WebGL-dev-t015`), driven through azdr-mcp. No Editor Play mode. Owner PlayerPrefs plist hash unchanged (`plist-before.sha`, `plist-after.sha`).

Setup: `new_game`, `enter_tower {"generated": false}`, `familiar {"species": "blume", "level": 3}` (new harness command; the starter Kewne goes to the bag), `spawn {"species": "kewne"}` next to the pair. Menu driven with `key`: `I`, Right to the familiar page, Enter on Command.

| Step | Evidence |
| --- | --- |
| Blume joins the red collar | `015-01-blume-joined.png` |
| Command list shows Brainwash (AC3) | `015-01-command-list.png` |
| Blume MP before 80 / 80 | `015-01-command-menu.png` |
| Brainwash used on the adjacent Kewne: "Kewne resisted." (the roll failed, the order was dispatched) | `015-01-after-turn.png` |
| Blume MP after the first use 64 / 80 (16 MP, AC1) | `015-01-blume-mp-after.png` |
| Second use: "Kewne resisted." again; MP 48 / 80 | `015-01-attempt2-result.png`, `015-01-blume-mp-after-2.png` |

Not observed live: a successful brainwash roll (two of two rolls resisted; the roll uses the target's luck), the refusal of an already-brainwashed target, and the enemies-only filter. The unit tests cover those (`BrainwashNeverTargetsKohOrAnAllyNextToTheFamiliar` and the dispatch tests).
