# TASK-015.05 live run (Viper Bite)

Same build and method as `docs/validation/TASK-015.01/live-run.md` (`task build:dev TAG=t015`, azdr-mcp, no Editor Play mode, plist hash unchanged).

Setup: `familiar {"species": "viper", "level": 3}` replaced the Blume in the red collar; the Kewne enemy stayed adjacent.

| Step | Evidence |
| --- | --- |
| Viper joins the red collar | `015-05-viper-joined.png` |
| Command list shows Bite (AC3); Viper MP 80 / 80 | `015-05-viper-command-list.png` |
| Bite selected | `015-05-bite-selected.png` |
| After one turn: "Viper hit Kewne for 8 damage." | `015-05-after-bite.png` |
| Viper MP after the bite 79 / 80 (1 MP, AC1) | `015-05-viper-mp-after.png` |

Not observed live: the ATK-lowering hit (a luck roll, and the Kewne's ATK is not shown on screen) and the 0x4000 protection. `ViperBiteTests` covers both.
