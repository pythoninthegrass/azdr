---
id: TASK-029
title: Replace the provisional monster special values with the native rules
status: To Do
assignee: []
created_date: '2026-12-07 00:42'
labels:
  - tower
  - monsters
  - combat
dependencies:
  - TASK-006
references:
  - docs/MonsterTraitsAndAbilities.md
  - Assets/AzureDreams/Scripts/TowerGameController.MonsterSpecials.cs
priority: medium
ordinal: 39600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-006 found that the values owner-approved on 2026-12-01 are not in the decomp (docs/MonsterTraitsAndAbilities.md, 'Unconfirmed special values re-checked'). The remake still uses them. Port the native rules: Tyrant berserk attacks every adjacent occupant in front, allies included, with a 10-tick animation and 8 MP, and no damage multiplier; Killer's psych-up lift attack sets Luck to 0xFF for the strike (crit chance 4/128, certain with Anger status), the Killer never crits when not psyched up, and a crit is x1.5; Golem's punch uses the shared damage function with the Golem's attack; Stealth invisibility has no timer and ends when it casts a spell (plain attacks keep it).
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Tyrant berserk, Killer psych-up, Golem punch and Stealth follow the native rules in the TASK-006 section, and the x1.3 and x1.5 multipliers are gone
- [ ] #2 EditMode tests cover the Killer crit chance with and without Anger, the Tyrant target rule, and the Stealth reveal rule
- [ ] #3 The Stealth damage-reveal question is either traced (every write to actor byte +0xA6 across the dungeon overlay images, and the meaning of floor flag 4) or kept as a documented deviation
- [ ] #4 docs/MonsterTraitsAndAbilities.md no longer lists the old provisional values as in force
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
