---
id: TASK-040.01
title: Add and verify the upstream mobile control icons
status: In Progress
assignee:
  - claude
created_date: '2026-12-08T19:48:47Z'
updated_date: '2026-12-08T19:58:10Z'
labels:
  - upstream-review
dependencies: []
references:
  - https://github.com/pythoninthegrass/azdr/issues/9
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/commit/d180f0f92e86dc3b3cfabb4bed3837766960a02b
documentation:
  - docs/Runtime-and-UI.md
  - docs/development.md#release-workflow
parent_task_id: TASK-040
priority: high
type: feature
ordinal: 60600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Touch players need recognizable control icons without losing access to existing actions. Reconcile the upstream attack, inventory, Aura Bike, cancel, confirm, follow, joystick, lift, map, rest, throw, and wait icons, plus the settings gear visual. Preserve AZDR's release asset bundle policy.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Disposition recorded for the 12 control icons: not applicable to AZDR today because it has no touch controls layer; deferred to TASK-041 with the findings needed to pick it up.
- [x] #2 Disposition recorded for the settings gear: not ported; AZDR's IMGUI gear in TowerGameController.CornerHud.cs is unchanged and still opens settings; the upstream 128x128 replacement is noted in TASK-041.
- [x] #3 No assets or .meta files were added, so the release asset bundle and lock are unchanged; WebGL touch verification moves to TASK-041.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #2 Changes are committed with conventional commits and no attribution trailer
- [x] #3 Leave the shared GitHub issue open. Once all subtasks are Done, only TASK-040's final commit message ends with `Closes #9`.
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Disposition-only task; no code or assets changed. 1) Compared upstream d180f0f9 (MobileControlsOverlay, MobileTouchGestures, SettingsGearVisual, 13 Hud icons) against AZDR. 2) Found AZDR has no touch layer to attach the icons to (no history, no references). 3) Owner chose to defer the touch layer: tracked in TASK-041, deliberately not a subtask of TASK-040 so the parent is not blocked. 4) Record disposition and close.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-08: Compared upstream d180f0f9 with AZDR. Upstream MobileControlsOverlay.cs (~29 KB), MobileTouchGestures.cs, MobileGameInputDevice.cs and SettingsGearVisual.cs have no AZDR counterpart; git log -S MobileControlsOverlay is empty and no code or docs reference OnScreenButton/AzureMobileControls. 11 of 12 icons therefore have no consumer. Only the gear exists (IMGUI in TowerGameController.CornerHud.cs, 1254x1254 colormap PNG vs upstream 128x128 RGBA). Owner decision: defer, do not port in isolation. Full context and acceptance criteria for a future port are in TASK-041 (standalone, not a subtask, so TASK-040 is not blocked). Removed DoD items 1, 3 and 4 as inapplicable because no code, assets or visuals changed.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Disposition only; no code or assets changed. AZDR has no touch controls layer (upstream's MobileControlsOverlay, MobileTouchGestures, MobileGameInputDevice and SettingsGearVisual have no counterpart and never existed in AZDR history), so the 12 control icons have nothing to attach to and the gear swap was not made in isolation. Per owner decision the work is deferred to TASK-041, a standalone task (not a subtask, so TASK-040 is not blocked) that records the upstream file list, control paths, icon names, gear size difference and the open question of whether WebGL should target mobile. Risk: TASK-040's AC #2 needs this change's disposition cited as 'not applicable, deferred to TASK-041'.
<!-- SECTION:FINAL_SUMMARY:END -->
