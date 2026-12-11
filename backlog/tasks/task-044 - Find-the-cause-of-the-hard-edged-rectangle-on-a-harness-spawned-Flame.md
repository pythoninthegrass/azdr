---
id: TASK-044
title: Find the cause of the hard-edged rectangle on a harness-spawned Flame
status: Done
assignee:
  - Claude
created_date: '2026-12-08T23:59:51Z'
updated_date: '2026-12-09T02:39:45Z'
labels:
  - upstream-review
dependencies: []
references:
  - >-
    backlog/tasks/task-040.05 -
    Reconcile-upstream-monster-grounding-and-sprite-data.md
  - >-
    backlog/tasks/task-040.04 -
    Reconcile-upstream-monster-palette-and-shader-changes.md
  - docs/validation/TASK-040.05/final2-classic-flame.png
  - docs/validation/TASK-040.05/final2-reimagined-flame.png
  - Assets/AzureDreams/Scripts/MonsterTurnSpriteView.FlameFire.cs
priority: medium
type: bug
ordinal: 69600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
A Flame (species 6) spawned with the harness on floor 1 draws a hard-edged mottled rectangle in Classic and Reimagined, with no HD fire. Found in TASK-040.04 (flat red and black version, on main without the depth change) and narrowed in TASK-040.05: with upstream's re-exported streamed sheets (StreamingAssets/Monsters/Community/monster_06_*.png) the flat color becomes full color but the rectangle remains (docs/validation/TASK-040.05/final2-classic-flame.png, final2-reimagined-flame.png). So the flat color belongs to the sprite-data batch; the rectangle does not. Suspects not yet checked: the Flame prefab binding to FlameActions.png versus the streamed Community sheets, the FlameFireHD quad (MonsterTurnSpriteView.FlameFire.cs, Resources/Shaders/FlameFireHD.shader) drawing its body texture without the sprite alpha, and the Community action load path for species 6. Out of scope: Flame fire extinguish, the GPU palette path and fusion glow (TASK-043).
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Identify why a spawned Flame draws a hard-edged rectangle in Classic and Reimagined, with evidence from a CLI-built WebGL export.
- [x] #2 Record whether the cause is a code, shader or asset defect and fix it with a failing test or a before/after capture, or record a decision not to fix.
- [x] #3 Evidence is saved under docs/validation for the task and the result is noted in docs/Monsters-Familiars.md.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Starting state: working tree holds upstream re-exported payloads (45 Resources sheets, 327 streamed Community sheets, wedy.dxt5z) over the gitignored originals; builds dev-040.05b (upstream sheets, rectangle visible) and dev-040.04-base (flat sheets) exist. Every new capture records which payload state it used.

Research so far (code reading, not evidence): Flame prefab binds _atlas to Sprites/Monsters/Community/FlameActions.png. Awake loads Resources/Monsters/RetailActions/monster_06 first, then Resources/Monsters/Community/monster_06 and sets _usingCommunityAtlas. TowerGameController ~1252 and UseCommunityAtlas repeat that and call BuildFrames(Recolor(...indexed)). StartCommunityActionLoad streams monster_06_* via manifest.json and BuildCommunityFrames builds 96 px cells with pivot (0.5,0), 64 ppu. In Reimagined, RefreshReimaginedPresentation loads Monsters/HD/Flame and creates the FlameFireHD quad. FlameFireHD.frag returns only fire.x * opacity as alpha, so by code reading the shader cannot paint an opaque body rectangle; that is a suspect to disprove with a build, not to assume. The rectangle shows in Classic too, where the fire quad is not created, which also points away from the shader.

Steps:
1. Identify which sprite is the Flame in the existing dev-040.05b export (open_build, new_game, enter_tower, invulnerable, teleport 6,6, spawn Flame L1; check_monster, state). Note the dark armored creature versus the rectangle.
2. Offline data check (no Unity): decode FlameActions.png and Community monster_06_* sheets (alpha, index values, cell size, opaque bounding box per cell) with Python -I via mise to see whether a cell carries opaque non-sprite pixels.
3. Add a temporary uncommitted harness verb that dumps every renderer under the spawned Flame (name, sprite name and rect, texture name and size, material and shader, sortingOrder, bounds, flipX, enabled). Build once with TAG=044 and capture Classic and Reimagined. This gives the object-level cause with CLI-built WebGL evidence. If more discriminating variants are needed (hide a renderer, swap sheets), add them as further temporary verbs in the same build to avoid 10 to 15 minute rebuilds.
4. Check a natural tower spawn and a Flame in a battle in the same build.
5. Classify the cause as code, shader or asset. Do not choose a fix design without asking Lance. If code: failing EditMode test first, confirm failure, then implement. If shader or asset only: before/after WebGL capture and flag the TDD deviation. Document-only is a valid outcome.
6. Save evidence in docs/validation/TASK-044/, add a note to docs/Monsters-Familiars.md, run EditMode and compare to the 13-item baseline (docs/validation/TASK-040.02/editmode-full-final.xml) if any code changes, revert temporary harness files with git checkout of the specific files, finalize per the guide, commit with conventional commits and no attribution trailer. No push, issue #9 stays open.

Outcome: steps 1 to 3 and 5 done as planned (two builds, 044 and 044b, because the first renderer filter matched no object). Step 4 partly done: a combat pose was captured, a natural spawn was not. Owner chose document only, so no fix, no code change and no EditMode run; the temporary harness verbs were reverted with git checkout.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
AC1 findings (builds dev-044 and dev-044b, upstream streamed sheets in the tree; dev-044b adds temporary uncommitted harness verbs diag_near and diag_toggle, reverted with git checkout). The dark armored creature IS the Flame; the rectangle is part of the same sprite. The Flame is one SpriteRenderer (Tower creature: FLAME - generated floor/Locomotion Visual/Sprite, ActorSpriteDepth) drawing the recolored streamed monster_06_idle sheet, 96x96 cell, pivot (48,0). No second quad or sprite exists in Classic or Reimagined. Offline: the Community sheets carry an opaque rectangular block (about 18x21 px in idle r0c1, cols 45-62, rows 75-95) with mottled palette indices where the prefab atlas Sprites/Monsters/Community/FlameActions.png has a clean shield shape on transparent background. Alpha is byte-identical between AZDR's original pre-upstream sheets (localbak) and upstream's re-export, so the block predates TASK-040.05 and is an asset defect in the Community sheets (and the Resources/Monsters/Community/monster_06.png copy). 35 to 40 cells per action sheet have a solid opaque rectangle of 150+ px (max 396 to 544) versus 187 px max for FlameActions.png; supporting evidence only. Reimagined shows no HD fire because Resources/Reimagined/Monsters/HD/Flame.json is absent (gitignored, only UBoat.json exists), so RefreshReimaginedPresentation returns early and keeps the Classic sprite; Flame.dxt5z and Flame_VariantMask.dxt5z are present. The FlameFireHD shader is not involved (no fire renderer exists, and its alpha is fire-only). Battle: after facing the Flame and pressing F, the block is still drawn in a combat pose (dev-044b-reimagined-flame-battle-pose.png). Not checked: a natural tower spawn (Flame was only harness-spawned), and flame fire visuals with a Flame.json present.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Cause found: the rectangle is an asset defect. The Flame is a single SpriteRenderer drawing the streamed monster_06 Community sheet, and those sheets (and Resources/Monsters/Community/monster_06.png) carry an opaque rectangular block of mottled palette indices where the shield should be; the prefab atlas FlameActions.png has a clean shield on a transparent background. The alpha is byte-identical before and after the upstream d180f0f9 re-export, so the block predates TASK-040.05. Reimagined shows no HD fire because Resources/Reimagined/Monsters/HD/Flame.json is missing, so the HD path returns early and the Classic sprite stays. The FlameFireHD shader is not involved. Evidence: WebGL export dev-044b renderer dump and Classic, Reimagined and combat-pose captures, plus an offline cell comparison and sheet scan, all in docs/validation/TASK-044; note added to docs/Monsters-Familiars.md. Owner decision: document only, no fix. Verification gaps: a natural tower spawn was not checked, the fire quad with a Flame.json present was not checked, and the EditMode suite was not run because no code changed (DoD 1 left unchecked). Follow-ups (not created): mask the block in the sheets, or keep FlameActions.png for species 6, and restore Flame.json.
<!-- SECTION:FINAL_SUMMARY:END -->
