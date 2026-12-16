---
id: TASK-054.04
title: Add the retail level-up value popup over units that gain a level
status: Done
assignee: []
created_date: '2026-12-11T21:04:00Z'
updated_date: '2026-12-16T02:44:01Z'
labels:
  - upstream-review
  - tower
  - ui
dependencies: []
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
parent_task_id: TASK-054
priority: medium
ordinal: 92600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Retail raise_entity_level (../azure-dreams-decomp/src/dungeon/player/object/can_entity_gain_level.c:85) shows a popup when a unit gains a level: create_actor_value_popup(stat_gain_m, actor, -2, 1) at can_entity_gain_level.c:387, where stat_gain_m is 0x8003 (0x8002 when actor->flags14 & 0x2000). The call at line 700 (value -3) is the level-down path and is out of scope. create_actor_value_popup.c: flag 0x8000 flashes, the low nibble is the text style, a negative value selects value_popup_label_texts[~value] (table at 0x800DF24C, three entries, not in SLUS_006.14), an index above 0 sets start_delay 0x18, and mode 1 uses update_attached_fading_effect. The label text is not in the decomp: 'LEVEL UP!!' at index 1 is upstream's reading of retail data and must stay marked as an inference; only the index mapping is confirmed. AZDR has no popup. Upstream: TowerGameController.LevelUpPopup.cs (new), a DamageNumbers.cs hook and Experience.cs ShowLevelUpPopup, with world scale and tint chosen by upstream as remake choices. AZDR touch points: TowerGameController.Experience.cs (level-up path near line 61) and DamageNumbers.cs. Text is US English only.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 A flashing 'LEVEL UP!!' popup appears over a unit when it gains a level, with the 0x18-frame start delay
- [x] #2 No popup appears for a level-down
- [x] #3 The label text is documented as an upstream inference and the scale and tint as remake choices
- [x] #4 EditMode tests cover popup creation on level-up for the player side and the absence on level-down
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
1. Write a failing test that a level gain requests exactly one popup and a level loss none. 2. Add the popup presenter in a new TowerGameController.LevelUpPopup.cs partial and hook it from the level-up path and DamageNumbers. 3. Record the inference notes in docs/Tower.md. 4. Run the EditMode suite; no Play mode.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
RESUME STATE (2026-12-15, owner asleep; stopped at a clean point). Implementation + EditMode DONE and committed 444777b2 (feat, not pushed): TowerGameController.LevelUpPopup.cs (ShowLevelUpPopup + constants), hook in SetActorLevel (level>oldLevel && area==Tower -> ShowLevelUpPopup, covers player/familiar/reserve/monster; player-only celebration kept separate), DamageNumbers.cs extended (DamageNumber.StartDelay + Flashing; ShowCombatPopup takes startDelay/flash; DrawDamageNumbers honors delay-before-appear + 0.1s flash blink; removal now StartDelay+DamageNumberSeconds). EditMode test Assets/Tests/Editor/LevelUpPopupTests.cs (reflection, drives ChangeActorLevel +1/-1, asserts one LEVEL UP!! popup on gain and none on loss; Area is a private nested enum so set via Enum.Parse). Full EditMode suite 704 total/702 passed/0 failed/2 expected-inconclusive, 0 CS warnings. docs/Tower.md '## Level-up value popup' section documents the inference (LEVEL UP!! text, table 0x800DF24C not in SLUS_006.14) + remake choices (scale 1.35, tint 1/.92/.3, flash 0.1s, no re-attach-to-moving-unit simplification).

PENDING OWNER DECISION (asked, no answer before sleep): WebGL live evidence for the transient (~2s IMGUI) popup. Cannot self-verify screenshot pixels; natural kill-to-levelup path has uncertain XP crediting + tight timing. Options given: (1 RECOMMENDED) add a dev-only harness 'levelup' command (AZDR_HARNESS gated, never ships) to deterministically trigger a level gain, capture screenshot + level-up state change - matches the 054.03 step/attack precedent; (2) no new command, spawn+kill bursts + screenshots for owner to eyeball in a confirmation session; (3) skip live WebGL, rely on EditMode + code, record DoD#3 owner-confirmation-only. Build Build/WebGL-dev-t05404-lvl already exists (0 CS warn/err). To resume: get the owner's option, then drive that build (azdr-mcp not connected as MCP tools -> reuse Session/Axi directly, see memory task05403_harness_commands), capture evidence into docs/validation/TASK-054.04/, check ACs+DoD, finalSummary, status Done, commit backlog. ACs #1-#4 are met by the EditMode test + code; only DoD#3 live-visual is outstanding.

Do NOT push (owner away). Commits so far for 054.04: 444777b2 (feat). No azdr-harness chrome / uv driver processes running (clean).

COMPLETED (2026-12-15). Owner chose Option 1: added dev-only harness levelup command (AZDR_HARNESS gated, never ships). Commits (local): 444777b2 feat(popup), 367ae89f feat(harness levelup cmd). Full EditMode suite 707 total/705 passed/0 failed/2 expected-inconclusive, 0 CS warnings.

WebGL live proof (Build/WebGL-dev-t05404-lvl2, 0 CS warn/err; isolated headless azdr-harness Chrome, throwaway port, no Play mode): new_game -> enter_tower generated (floor 1, hp 16/16) -> levelup {who:koh,delta:1} -> oldLevel 1->2, oldMaxHp 16->newMaxHp 26, popupShown=true. state confirms hp.max 16->26. Screenshots 01-before vs 02/03-popup (0.7s/1.3s after gain, inside the 0.4s-delay ~2.1s window). azdr-mcp not connected as MCP tools -> reused Session/Axi directly (Logs/t05404_drive.py); needed CHROME_DEVTOOLS_AXI_MCP_PATH -> on-disk chrome-devtools-mcp + raised axi.CALL_TIMEOUT/BRIDGE_TIMEOUT (cold npx start, degraded network).

Evidence: docs/validation/TASK-054.04/ (README + 3 screenshots). Inference + remake choices in docs/Tower.md. ACs #1-4 and DoD #1-5 met. Honest limits recorded: popup creation machine-verified (popupShown), glyph pixels not OCR-checked here (eyeball 02/03 vs 01); flash cadence + exact 0x18 delay are code-level.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Added the retail level-up value popup. Retail raise_entity_level (can_entity_gain_level.c:387) calls create_actor_value_popup(0x8003, actor, -2, 1): 0x8000 flashes, value -2 selects value_popup_label_texts[1] with a 0x18-frame start delay, callback mode 1 attaches it. ShowLevelUpPopup (new TowerGameController.LevelUpPopup.cs) reuses the damage-number presenter (extended with StartDelay + Flashing) to draw a flashing LEVEL UP!! over the unit after a 0.4s (0x18/60) delay. Hooked into SetActorLevel (level > oldLevel && area == Tower), so it fires for Koh, the active/reserve familiars and tower monsters on a real level gain, not on level set at spawn. A level loss shows no popup (lower_entity_level value -3, out of scope). "LEVEL UP!!" text is an upstream inference (the label table 0x800DF24C is not in the decomp/SLUS_006.14); scale/tint/flash cadence are remake choices, documented in docs/Tower.md.

Verification: LevelUpPopupTests (one popup on gain, none on loss); 3 TowerCommandsTests for the levelup harness command; full EditMode suite 707/0 failed/2 expected-inconclusive, 0 CS warnings. Added a dev-only (AZDR_HARNESS-gated, never ships) levelup command (owner Option 1) and drove it live in Build/WebGL-dev-t05404-lvl2: koh 1->2, maxHp 16->26, popupShown=true, screenshots captured.

Commits (local, no attribution): 444777b2 feat(popup), 367ae89f feat(harness levelup). Evidence docs/validation/TASK-054.04/. ACs #1-4 and DoD #1-5 met.
<!-- SECTION:FINAL_SUMMARY:END -->
