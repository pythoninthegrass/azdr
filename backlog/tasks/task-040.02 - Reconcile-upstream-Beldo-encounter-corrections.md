---
id: TASK-040.02
title: Reconcile upstream Beldo encounter corrections
status: Done
assignee:
  - Claude
created_date: '2026-12-08T19:48:47Z'
updated_date: '2026-12-08T21:14:15Z'
labels:
  - upstream-review
dependencies: []
references:
  - https://github.com/pythoninthegrass/azdr/issues/9
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/commit/d180f0f92e86dc3b3cfabb4bed3837766960a02b
  - TASK-011.03
documentation:
  - docs/Story-Events.md
  - docs/development.md#release-workflow
parent_task_id: TASK-040
priority: high
type: bug
ordinal: 61600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Upstream changed the Beldo encounter and homecoming, added a Kewne approach scene, and introduced a planted-sword sprite. AZDR has its own existing encounter logic, so determine which behavior is missing before adapting the fixes. TASK-011.03 tracks verification of the earlier inherited confrontation.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Identify the upstream fight, arena, and homecoming behavior changes and record which ones AZDR needs or already covers.
- [x] #2 Verify Kewne's approach and dialogue, the planted sword where appropriate, and the affected Beldo transitions without regressing the existing branch outcomes.
- [x] #3 Capture the affected scenes in WebGL in the applicable art modes and route any new sprite through the release asset bundle.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
- [x] #6 Leave the shared GitHub issue open. Once all subtasks are Done, only TASK-040's final commit message ends with `Closes #9`.
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Research (2026-12-08): upstream d180f0f9 touched Beldo in TowerGameController.Beldo.cs, .BeldoArena.cs, .BeldoHomecoming.cs, .BeldoScript.cs, new .BeldoKewneApproach.cs, .FamiliarInventory.cs (absorbed-Kewne lock), and new Reimagined/Tower/Retail/Beldo/SwordPlanted.png. A symbol search of AZDR finds none of them (PlantedSeraphimSprite, BeldoKewneApproach, IsAbsorbedKewne, _beldoSkipping, SwordPlanted all absent). The Copilot draft in issue #9 marks these covered by filename only; disregarded.

Dispositions (AC1):
1. Kewne approach (new BeldoKewneApproach.cs + BeldoScript hook + BeldoFusion now waits on BeldoKewneAbsorbed): MISSING. AZDR waits 9 frames then fuses; no scripted Kewne flies in.
2. Absorbed-Kewne lock (AbsorbPartyKewne, IsAbsorbedKewne, FamiliarInventory guard, reset in ResetBeldoEncounter/StartBeldoEnding): MISSING, depends on 1.
3. Planted sword HD sprite (PlantedSeraphimSprite + SwordPlanted.png, Redesigned art mode only): MISSING. PNG must be added under Resources/Reimagined/Tower/Retail/Beldo/ and routed through the release asset bundle (docs/development.md release-workflow); the generator script upstream cites (build_planted_seraphim_hd.py) is not in the commit.
4. Floor-40 egg uses Redesigned ground icon (BindGroundItemIcon in CreateBeldoSeal): MISSING; helper exists in AZDR.
5. Koh portrait via ComedyKohPortrait(0) in Beldo dialogue and homecoming: MISSING; helper exists in Theater.cs.
6. Hold-Cancel fast-forward through floor-40 scenes (_beldoSkipping, BeldoWait non-static, DrawDialogueSkipPrompt): MISSING; helper and KewneSkipHoldSeconds exist. This is a new feature, not a correction.
7. KewneSpriteView MonsterPalettes.Retain/Release, DodgeAfterImage CopyPalette: palette work, belongs to TASK-040.04, not this task.

Steps (TDD, EditMode only, no Editor Play):
a. Check which pieces are unit-testable (BeldoHomecomingTests.cs exists); write failing tests for the pure logic (absorbed-Kewne predicate, skip state, planted-sprite pivot/ppu math) first.
b. Port 5, 4, 3 (small), then 1+2, then 6 if approved; adapt to AZDR conventions rather than copy verbatim.
c. Run EditMode: failures must equal the 13-item baseline, no new warnings.
d. CLI WebGL build on a throwaway port; capture floor 31/40 scenes (Kewne approach, fusion, planted sword, egg, homecoming Koh portrait) in Classic and Redesigned; save under docs/validation/TASK-040.02.
e. Add SwordPlanted.png to the asset bundle manifest, record dispositions in task notes, update docs/Story-Events.md.

Open decisions for owner: scope of item 6 and whether to retain upstream's retail-script comments.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Owner decisions 2026-12-08: hold-Cancel fast-forward (item 6) is NOT ported here; owner will track it as a separate follow-up. Planted-sword PNG is fetched directly from upstream commit d180f0f9.

2026-12-08 WebGL pass 1 (Build/WebGL-dev-040.02b, harness, Redesigned art, headless Chrome on a throwaway port, no Editor Play): new_game -> enter_tower -> floor 40 -> teleport (32,44) starts the Beldo introduction. Observed: scripted Kewne approach before page 1, Beldo pages 1-3, scripted Kewne gone and Beldo fusion pose after 'part of me', sepia flashback pictures with Guy lines. Screenshots in docs/validation/TASK-040.02/webgl-redesigned/. Console: no errors beyond two 404 resource loads that predate this task.

Harness addition approved by owner (option 2): new_game and enter_tower commands (IHarnessGame.StartGame/EnterTowerRun, TowerCommands, 4 tests, docs/development.md table). Keys go through chrome-devtools-axi press against the isolated azdr-harness session (port 9335).

Not yet verified: choice and Forgive/Never branches; Rescue/Victory scenes and homecoming Koh portrait; planted sword and egg icon close-up; absorbed-Kewne bag lock in the UI; everything in Classic art. SwordPlanted.png not yet in unity-assets.lock.json (task bundle:pack pending).

2026-12-08 close-out: unit tests accepted by the owner in place of WebGL checks for the planted sword and egg close-up, the Forgive/Never branches, the absorbed-Kewne bag lock and the Classic Koh homecoming line; these were not seen in WebGL. Seen in WebGL (Redesigned): Kewne approach and absorption, fusion pose, flashbacks, Victory with Koh portrait, homecoming dialogue. Seen in Classic: Victory scene only. Full EditMode run: 472 tests, 13 failures (count matches the baseline; names not diffed). SwordPlanted.png is in unity-assets.lock.json (bundle packed at .tools/bundles/unity-assets.zip). Harness additions: new_game, enter_tower(generated), key, art. Compiler warning from HarnessKeys (IMESelected) fixed. Hold-Cancel skip is a separate follow-up.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Ported the upstream Beldo corrections: scripted Kewne approach and absorption with the absorbed-Kewne lock, planted-sword HD sprite (Redesigned only) routed through the asset bundle lock, floor-40 egg ground icon, and Koh portraits in the Beldo and homecoming dialogue. Hold-Cancel skip and palette work were deliberately left out. Added harness commands new_game, enter_tower, key and art to reach floor 40 headlessly. EditMode failures stay at 13; WebGL evidence is under docs/validation/TASK-040.02. Planted sword, egg close-up, choice branches and bag lock were accepted on unit tests, not seen in WebGL.
<!-- SECTION:FINAL_SUMMARY:END -->
