---
id: TASK-021
title: Memory card save/load round-trip
status: To Do
assignee: []
created_date: '2026-10-15 23:15'
labels: []
milestone: m-1
dependencies:
  - TASK-018
priority: high
type: task
ordinal: 24000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
No task has ever written a save to the memory card in this project. card1.mcd (and its counterpart on the second development Mac) is empty. Every gameplay session so far has been a single continuous process from a cold New Game; none has saved, quit, relaunched, and continued. A game that cannot save and resume is not playable end to end, regardless of how faithful its runtime is otherwise.

Using the reachable-state anchors (T-A), save the game in town, quit the process entirely, relaunch psx-runtime fresh, choose Continue from the title screen, and confirm the restored state matches what was saved (player position/room, inventory, familiar roster, and any other state the walkthrough identifies as save-relevant). Do this under both BIOS backends psx-runtime supports (OpenBIOS and SCPH1001 with PSX_BIOS_HLE=0), since only SCPH1001 has been used in gameplay sessions to date and releases ship on bundled OpenBIOS.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A save is written to the memory card from an in-town game state reached via T-A's anchors, under SCPH1001 (PSX_BIOS_HLE=0)
- [ ] #2 The process is fully stopped and a fresh psx-runtime process is launched, Continue is selected from the title screen, and the restored state (position/room, inventory, familiar roster) matches the saved state, verified by debug-server RAM reads and a screenshot
- [ ] #3 The same save/quit/relaunch/continue round-trip is repeated and verified under OpenBIOS
- [ ] #4 Any divergence between the two BIOS backends' save/load behavior is recorded, or the task states none was found
- [ ] #5 A committed PEP 723 script under ./scripts/ performs the save, relaunch, and continue sequence and checks the restored state against the saved state programmatically
<!-- AC:END -->
