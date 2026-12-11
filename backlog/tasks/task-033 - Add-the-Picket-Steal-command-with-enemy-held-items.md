---
id: TASK-033
title: Add the Picket Steal command with enemy-held items
status: To Do
assignee: []
created_date: '2026-12-07 04:42'
labels:
  - monsters
dependencies:
  - TASK-015.04
ordinal: 43600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-015.04 merged only Throw up, because no enemy in the remake carries an item (only the Water Medal flag) and the wild theft takes from Koh's bag, so a commanded Steal would consume the player's own items. Native: 'Steal something' / 'Steal an item from enemy', 2 MP (0x200). Decide how enemies get held items, then add Steal as the empty-handed state of the existing adaptive Picket entry (one entry: Steal while empty-handed, Throw up while carrying), add Picket to HasSpeciesCommand, and decide whether a carried item survives a floor change (_picketCarriedItems is cleared on floor reset).
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Steal takes an item from an enemy that carries one and costs 2 MP
- [ ] #2 The Picket has one collar entry that shows Steal while empty-handed and Throw up while carrying
- [ ] #3 EditMode tests cover Steal dispatch, its cost, and the item surviving or not surviving a floor change as decided
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
