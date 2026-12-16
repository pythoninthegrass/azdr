# TASK-029: native monster special rules

Decomp checkout `84b169752`. Species commits, in order: Golem `94bef751`, Killer `67b32b73`, Tyrant `7a702c0e`, Stealth `96ada115`.

## EditMode

`Assets/Tests/Editor/MonsterSpecialsTests.cs` (20 tests). Each species went red for a behavior reason before the change and green after.

| Run | Result |
| --- | --- |
| `task test TAG=t029-full` (`editmode-t029-full.xml`) | 768 total, 766 passed, 0 failed, 2 Inconclusive (the audio-import tests) |
| `task recompile` | no errors, no warnings |
| `task build:dev TAG=t029` (`Logs/webgl-dev-t029.log`) | succeeded, no `warning CS` lines |

Red-phase notes: Golem 17 versus expected 156; Killer not-psyched crits 1019 of about 1024 versus expected 0 and 4-in-128 measured at 14.9; Tyrant MP cost 256 versus 2048; Stealth reveal on attack and on damage.

## Live (Web-Dev export, harness, throwaway port 58221, closed after capture)

- Stealth: spawned at a cell next to Koh on demo floor 1. Over two consecutive turns the Stealth attacked Kewne ([4 damage](stealth-attacks-and-is-hit-turn2.png), [3 damage](stealth-attacks-and-is-hit-turn3.png)) and was hit back by Kewne (3 and 2 damage). It stayed ghosted and off the minimap both turns; before this change either the strike or the damage revealed it. The ghost shape is identified by position and by the damage lines, not by a harness read of the invisible flag.
- Tyrant: the `seed` command reports it applies to the next floor built, so the 1/32 roll could not be pinned mid-floor. One turn showed [a plain 10-damage strike](tyrant-plain-strike-10.png). The berserk entry, 8 MP strike and expiry were not observed live; they are covered by the EditMode tests only.
- Killer and Golem were not run live.

## AC #3 (Stealth +0xA6 trace)

Traced in the decompiled C only; the DUNGEON.BIN overlays were not scanned. The C has more writers of `unk_A4.halves.high` than the 2026-12-11 note says. Stealth-specific ones are the fade-out and fade-in. Generic ones zero it in `actor/begin_actor_attack.c:24` and `player/position/begin_front_tile_attack.c:69`, in the player command path; many other species and effects use the same halfword as an unrelated timer. Nothing found routes a monster Stealth attack through the generic ones, but that is read from the C.
