---
id: TASK-054.04
title: Add the retail level-up value popup over units that gain a level
status: To Do
assignee: []
created_date: '2026-12-11 21:04'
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
- [ ] #1 A flashing 'LEVEL UP!!' popup appears over a unit when it gains a level, with the 0x18-frame start delay
- [ ] #2 No popup appears for a level-down
- [ ] #3 The label text is documented as an upstream inference and the scale and tint as remake choices
- [ ] #4 EditMode tests cover popup creation on level-up for the player side and the absence on level-down
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Write a failing test that a level gain requests exactly one popup and a level loss none. 2. Add the popup presenter in a new TowerGameController.LevelUpPopup.cs partial and hook it from the level-up path and DamageNumbers. 3. Record the inference notes in docs/Tower.md. 4. Run the EditMode suite; no Play mode.
<!-- SECTION:PLAN:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
