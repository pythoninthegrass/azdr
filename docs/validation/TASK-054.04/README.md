# TASK-054.04 evidence

Port of the retail level-up value popup (`raise_entity_level` `../azure-dreams-decomp/src/dungeon/player/object/can_entity_gain_level.c:387`
→ `create_actor_value_popup(0x8003, actor, -2, 1)`) into the tower: a flashing `LEVEL UP!!` popup over
a unit when it gains a level, with the 0x18-frame start delay. Hooked into `SetActorLevel` so it fires
for Koh, the active/reserve familiars and tower monsters. A level **loss** shows no popup (retail
`lower_entity_level` uses value `-3`, out of scope). Inference + remake-choice notes are in
`docs/Tower.md` ("Level-up value popup").

## What runs where

The popup is a ~2s IMGUI overlay drawn by the damage-number presenter, so it is verified two ways:
an EditMode test of the create/suppress rule, and a live WebGL run that triggers a real level gain in
a shipped build. There is no Play mode here (it writes the owner's `PlayerPrefs`).

### EditMode (run locally, `task test`)

- `Assets/Tests/Editor/LevelUpPopupTests.cs`: drives `ChangeActorLevel(+1)` and `(-1)` on a real
  `TowerGameController` with a player view, asserts exactly one `LEVEL UP!!` popup on a gain and none
  on a loss. (AC #2, #4.)
- `Assets/Tests/Harness/TowerCommandsTests.cs` — 3 new tests for the `levelup` command (default koh
  +1, `who`/`delta` args, game refusal → `ok:false`).
- Full unfiltered suite: **707 total, 705 passed, 0 failed, 2 inconclusive** (the two expected
  audio-import tests), no new `warning CS`/`error CS`.

### Harness `levelup` command (dev-only, AZDR_HARNESS gated; never ships)

`levelup {who (koh|familiar, default koh), delta (default 1)}` calls `ChangeActorLevel` and reports the
before/after level and max HP plus whether a `LEVEL UP!!` popup was added. Added (owner-approved,
Option 1) so the transient popup can be driven and observed end-to-end, like the 054.03 `step`/`attack`
commands.

### WebGL live run (isolated headless `azdr-harness` Chrome, throwaway loopback port, no Play mode)

Build `Build/WebGL-dev-t05404-lvl2` (`task build:dev TAG=t05404-lvl2`, no `warning CS`/`error CS`).
Recipe: `new_game` → `enter_tower {"generated": true}` (floor 1, hp 16/16) → `levelup {"who":"koh","delta":1}`.

Reply: `oldLevel 1 → newLevel 2`, `oldMaxHp 16 → newMaxHp 26`, **`popupShown: true`** — the shipped
build created the `LEVEL UP!!` popup over Koh's real view on the level gain (`state` confirms hp.max
16 → 26). Screenshots: `01-before-levelup.png` (no popup), `02-levelup-popup-a.png` /
`03-levelup-popup-b.png` taken 0.7s and 1.3s after the gain — inside the popup window (0x18-frame
= 0.4s delay, ~2.1s lifetime).

Honest limits: the popup being added over the view is machine-verified (`popupShown`), and the renderer
is the damage-number presenter already validated for damage numbers; but the glyph pixels themselves
are not OCR-verified here — read `02`/`03` against `01` (or confirm in an owner session) for the actual
`LEVEL UP!!` text. The flash blink (0.1s cadence) and the exact 0x18 delay are code-level and not
provable from static screenshots; the popup lifetime/delay are exercised by the WebGL window above.

Bridge note: `npx -y chrome-devtools-mcp` cold-started slower than the 60s default this session
(degraded network); ran with `CHROME_DEVTOOLS_AXI_MCP_PATH` pointed at the on-disk `chrome-devtools-mcp`
and a raised `axi.CALL_TIMEOUT` / `CHROME_DEVTOOLS_AXI_BRIDGE_TIMEOUT_MS`. Driver: `Logs/t05404_drive.py` (gitignored).

## Code

- `TowerGameController.LevelUpPopup.cs`: `ShowLevelUpPopup(CoreActor)` + constants; `CountLevelUpPopups()`.
- Hook in `SetActorLevel` (`TowerGameController.Experience.cs`): `if (level > oldLevel && _area == Area.Tower) ShowLevelUpPopup(actor)`.
- `TowerGameController.DamageNumbers.cs`: `DamageNumber.StartDelay`/`.Flashing`; `ShowCombatPopup(..., startDelay, flash)`;
  `DrawDamageNumbers` honours the delay-before-appear and the flash blink.
- Harness: `IHarnessGame.LevelUp` + `HarnessLevelResult` (`HarnessGame.cs`), impl in `TowerGameController.Harness.cs`,
  registered in `TowerCommands.cs`.
