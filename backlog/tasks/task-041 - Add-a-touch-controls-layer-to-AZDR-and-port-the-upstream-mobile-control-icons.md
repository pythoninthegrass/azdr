---
id: TASK-041
title: Add a touch controls layer to AZDR and port the upstream mobile control icons
status: To Do
assignee: []
created_date: '2026-12-08T19:57:50Z'
updated_date: '2026-12-11 21:05'
labels:
  - upstream-review
dependencies: []
references:
  - 'https://github.com/pythoninthegrass/azdr/issues/9'
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/commit/d180f0f92e86dc3b3cfabb4bed3837766960a02b
documentation:
  - docs/Runtime-and-UI.md
  - docs/development.md#release-workflow
priority: low
ordinal: 65600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
AZDR has no on-screen touch controls, so touch players on the WebGL build have no way to play. Upstream (tecbravin/azure-dreams-reimagined) built a touch layer and, in commit d180f0f9, added icons for it. Reconciling that commit under TASK-040.01 found nothing in AZDR to attach the icons to, so the icon work was deferred here rather than ported in isolation.

Findings from TASK-040.01 (2026-12-08), so a future agent need not re-derive them:
- Upstream files with no AZDR counterpart: Assets/AzureDreams/Scripts/MobileControlsOverlay.cs (~29 KB), MobileTouchGestures.cs, MobileGameInputDevice.cs, and SettingsGearVisual.cs (added by d180f0f9). `git log -S MobileControlsOverlay` finds no history in AZDR, and nothing under Assets/AzureDreams, docs/ or tools/ references OnScreenButton, OnScreenStick or `<AzureMobileControls>/...` control paths.
- Upstream control paths the overlay binds: settings, inventory, confirm, cancel, attack, lift, map, familiar, waitTurn, plus camera controls (zoomIn, zoomOut, cameraLeft, cameraRight) that d180f0f9 hides in favor of camera gestures. Icons in d180f0f9 under Resources/UI/Hud: atk, bag, bike, cancel, confirm, follow, gear (modified), joystick, lift, map, rest, throw, wait (128x128 RGBA PNGs with .meta sidecars). Upstream swaps confirm to the throw icon in throw mode, familiar between follow and wait, and waitTurn between rest (tower) and bike (town).
- The only existing AZDR piece is the settings gear, drawn by IMGUI in Assets/AzureDreams/Scripts/TowerGameController.CornerHud.cs (loads Resources `UI/Hud/gear`, 1254x1254 colormap PNG). Upstream's gear.png is 128x128 RGBA (sha1 34b1ee0d...). The gear swap was not made in 040.01.
- Upstream diff for reference: `gh api repos/tecbravin/azure-dreams-reimagined/commits/d180f0f92e86dc3b3cfabb4bed3837766960a02b -H 'Accept: application/vnd.github.diff'`.
- Not confirmed: whether the WebGL build is meant to target mobile browsers. Confirm with the owner before starting, since this is a new feature, not reconciliation.

Related: GitHub issue #9 and TASK-040 / TASK-040.01 (the reconciliation that deferred this). This task is deliberately not a subtask of TASK-040 so it does not block that parent.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Owner confirms touch support is wanted for the WebGL build and states the target layouts before implementation starts.
- [ ] #2 A touch layer exists with controls for attack, inventory, Aura Bike, cancel, confirm, follow, joystick, lift, map, rest, throw, and wait, each showing its icon and invoking the existing game action.
- [ ] #3 The settings gear is readable on touch and desktop and still opens settings; desktop and non-touch layouts keep their current behavior.
- [ ] #4 The icons and their .meta import metadata restore through the release asset bundle (`task bundle:pack` and `task bundle:restore`) with unity-assets.lock.json updated.
- [ ] #5 The touch layout is verified in a CLI-built WebGL export with evidence saved under docs/validation for this task.
- [ ] #6 Behavior covered by EditMode tests where testable, and docs/Runtime-and-UI.md describes the touch layer.
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-10 from TASK-040 closeout (docs/validation/TASK-040/dispositions.md): three more upstream d180f0f9 items were deferred here by the owner. O7: tower HUD gold coin icon without the G suffix, town money plaque shifted left and the settings gear moved beside it (HudTextCache.cs, RetailArt.cs, CornerHud.cs, one DrawCornerSettingsButton call in TowerGameController.cs); belongs with the gear visual. O5: familiar Follow and Wait override (FamiliarOrders.cs MovementOverride, InventoryMenu.cs, SpellPresentation.cs, the Familiar command in TowerGameController.cs); upstream toggles red and blue-collar allies together and does not persist Wait, AZDR toggles only the red familiar; pairs with the touch Follow and Wait buttons. O4: AuraBikeGroundContact.cs and TowerGameController.AuraBike.cs gate ground contacts to town and not interior (AllowsAuraBikeGroundContact); unverified in AZDR, no symptom reproduced, the harness own_goods command can give the bike for a check.

2026-12-11, from the TASK-054 triage (docs/validation/TASK-054/dispositions.md). Touch-layer items deferred here from upstream range d180f0f9..1f2d0266: FamiliarCollarButtons.cs (quick tap toggles follow and wait, hold opens the command list for one collar through _commandSingleCollar, the coin icon follows the familiar's AI), collar_blue.png and collar_red.png with their .meta, the consumers of the six ai-* icons (their .meta files are already in AZDR from 2a097bc1), the familiarBlue bit 15 in MobileGameInputDevice, swipe to switch character and tap-a-familiar in the inventory (ConsumeFacingSwipe, _mobileControls), the _mobileControls hint gating in Settings.cs, ShopText.cs and InventoryMenu.cs, the FamiliarOrders Follow and Stop toggle (mode = FamiliarsWaitingOverride ? 0 : 2, which needs a MovementOverride that AZDR lacks), MobileCoinFlip, and the MobileControlsOverlay, SettingsGearVisual and MobileGestures hunks. Owner declined the non-touch parts (shop option removals, door icon on every back button, the formation diagram, Stay striking an adjacent enemy); a door icon gated on touch only is still possible here.
<!-- SECTION:NOTES:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
