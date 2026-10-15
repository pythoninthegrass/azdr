---
id: TASK-010
title: Verify AOT static overlay coverage reaches town/dungeon in-game
status: To Do
assignee: []
created_date: '2026-10-14 20:25'
updated_date: '2026-10-15 07:33'
labels: []
milestone: m-0
dependencies:
  - TASK-005
priority: medium
ordinal: 16000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
task-005 built azure_dreams/aot/overlays.json and confirmed via the live TCP debug server (overlay_loader_status, overlay_static_entries) that native static dispatch replaces the interpreter for the main.shared-bank/town.core shared address range once boot reaches the memory-card/no-save-detected screen (static_hits went from 0 to 5291 with zero misses). However, dungeon.core, dungeon.low-bank, town.low-window, and town.sn-gym-tasklet-candidate were never runtime-exercised in that pass because the game hasn't progressed past the memory-card screen into an actual new-game/town/dungeon session -- getting past that screen requires real menu navigation (Load/Copy/Delete submenu interaction) that was out of scope for task-005. Once a save-game/new-game flow can be driven through the debug server (or manually), re-check overlay_loader_status/overlay_static_entries while the game is actually in town and in a dungeon to confirm static_hits for those regions' address ranges, and update azure_dreams/aot/overlays.json's confidence annotations if the runtime data upgrades or contradicts any region's "static-candidate" / "static-corroborated" status.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 overlay_loader_status/overlay_static_entries confirm static_hits (not interpreter fallback) for dungeon.core, dungeon.low-bank, town.low-window, and town.sn-gym-tasklet-candidate's address ranges while the game is actually running in town and in a dungeon
- [ ] #2 aot/overlays.json's confidence fields are updated if runtime evidence upgrades or contradicts any region's current confirmed/candidate label
<!-- AC:END -->
