---
id: TASK-040.04
title: Reconcile upstream monster palette and shader changes
status: Done
assignee:
  - Claude
created_date: '2026-12-08T19:48:47Z'
updated_date: '2026-12-08T22:45:14Z'
labels:
  - upstream-review
dependencies: []
references:
  - https://github.com/pythoninthegrass/azdr/issues/9
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/commit/d180f0f92e86dc3b3cfabb4bed3837766960a02b
documentation:
  - docs/Monsters-Familiars.md
  - docs/HD-Art.md
parent_task_id: TASK-040
priority: medium
type: enhancement
ordinal: 63600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Upstream centralized part of monster palette handling and added a shared shader include. Determine whether its palette behavior fixes a rendering gap in AZDR before porting it, including interactions with Flame fire, fusion glow, and sprite depth.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Document which upstream palette and shader changes are already covered, needed, or specific to upstream.
- [x] #2 Applicable visual fixes are present and Classic and Reimagined monster variants retain the expected enemy and elemental colors and depth behavior in WebGL; Flame rendering moves to TASK-040.05 and fusion glow to TASK-043.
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
Research (done, no code touched): upstream d180f0f9 contains four separable palette/shader changes. Dispositions below are provisional until each is compared against AZDR behavior and the owner confirms scope.

1. GPU indexed-palette path (new AzureMonsterPalette.hlsl, MonsterTurnSpriteView.Palette.cs, MonsterPalettes LUT/Retain/Release/ReadPixels, ActorSpriteDepth and FusionGlow palette lookups, prefab _atlas cleared, monster png.meta isReadable 1 to 0). Stated purpose is memory: no 6.5 MB recolored RGBA32 copy per species and genus. Colors are meant to be identical to the CPU Recolor path. Provisional disposition: upstream-specific memory optimization unless AZDR shows a WebGL memory or color problem. AZDR still uses CPU MonsterPalettes.Recolor (MonsterTurnSpriteView.cs lines 241, 256, 337). Prefab and png.meta edits overlap TASK-040.05 (sprite data); flag only.
2. Reversal-trap depth slope in ActorSpriteDepth.shader (URP and Built-in): upstream keeps the sign of UNITY_MATRIX_V[1].y so the depth plane tilts correctly while the camera is rolled 180 degrees. AZDR has the old abs() form at ActorSpriteDepth.shader lines 136 and 222, and does roll the camera for Reversal (TowerGameController.Camera.cs lines 154, 327, CameraFacingSprite.ScreenRoll). Candidate real gap. Needs a WebGL check under Reversal before deciding.
3. FlameFireHD _FlameMotion.w extinguish: shrinks flames and drops sparks while the Flame sleeps. AZDR passes w=0 (MonsterTurnSpriteView.FlameFire.cs line 90), so a sleeping Flame burns at full strength. Provisional: behavior addition, not a palette fix; needs retail evidence or owner decision.
4. HD json edits (Dragon, Maximum, Noise, Tyrant) and MonsterTurnSpriteView.Reimagined/.cs edits: sprite data and grounding, belongs to TASK-040.05.

Next steps: (a) owner decides scope for items 1 to 3; (b) for any item ported, write a failing test first (EditMode where the logic is C#; shader-only changes get a CLI WebGL check), confirm it fails, then implement; (c) record dispositions in docs/Monsters-Familiars.md as a table in the style of docs/Story-Events.md Video and cutscene input, with evidence; (d) build task build:dev TAG=040.04 and verify Classic and Reimagined enemy and elemental colors, Flame, fusion glow and depth through the azdr-harness MCP on a throwaway port, evidence under docs/validation/TASK-040.04/; (e) EditMode failures must equal the 13-item main baseline with no new warnings; (f) conventional commit, no attribution trailer, no Closes #9.

Final approach (2026-12-08): ported only the Reversal depth-slope fix in ActorSpriteDepth.shader; GPU palette path, Flame extinguish and FusionGlow lookup documented as upstream-specific; HD json and grounding left to TASK-040.05. Dispositions are in docs/Monsters-Familiars.md under Upstream palette and shader changes (d180f0f9).
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Owner decisions (2026-12-08): GPU indexed-palette path = document only (memory optimization, no color gap); Flame extinguish-when-asleep = document only; Reversal depth slope = verify in WebGL first, port only if a real defect shows.

Analysis: world up in view space is (V[0].y, V[1].y, V[2].y), so the upright-plane slope is V[2].y / V[1].y. AZDR divides by abs(V[1].y), which flips the sign once the camera is rolled 180 degrees by Reversal. The shader has no EditMode harness, so the failing-test step is a WebGL A/B capture (old slope vs sign-preserving slope) under Reversal.

Temporary, uncommitted, to be reverted: _AzDbgSlopeFix global toggle in ActorSpriteDepth.shader (URP block), IHarnessGame.DebugReversal, its TowerGameController.Harness.cs implementation and a dbg_reversal command in TowerCommands.cs. The Harness test fake FakeHarnessGame does not implement DebugReversal, so EditMode must not run while this code exists.

Reversal depth slope: confirmed real defect and fixed in ActorSpriteDepth.shader (URP and Built-in blocks). WebGL A/B on build dev-040.04 with temporary harness code (now reverted): old slope under Reversal hides Koh and a Pulunpa (sunk into the floor) in Classic and Reimagined; sign-preserving slope shows them. Final build with the shipped shader repeated Reversal in both styles and the upright view after clearing it. Screenshots under docs/validation/TASK-040.04/ (labels reversal-old-slope, reversal-fixed-slope, final-*).

Open finding, not yet attributed: a harness-spawned Flame (floor 1, cell 6,5) renders as a flat red and black silhouette with a hard rectangular edge and no HD fire, in both Classic and Reimagined, on the shipped build. The ActorSpriteDepth change only moves depth, so it should not cause this, but a pre-change comparison was inconclusive (the 040.03 export did not update its view after teleport). Screenshots: final-classic-flame, final-reimagined-flame, final-reimagined-flame-locate. Needs an owner decision on scope; possible overlap with TASK-040.05 (Flame prefab atlas, sprite data).

Baseline comparison for the Flame silhouette: export built from main without the slope change (Build/WebGL-dev-040.04-base) shows the same flat red and black Flame in Classic and Reimagined, so it predates this change. Screenshots base-classic-flame and base-reimagined-flame. Root cause not investigated; flagged for TASK-040.05.

EditMode: Logs/editmode-040.04.xml, 472 tests, 457 passed, 13 failed; the failing set is identical to docs/validation/TASK-040.02/editmode-full-final.xml (the 13-item main baseline). No warning CS lines in the test run or the two WebGL build logs. Copy in docs/validation/TASK-040.04/.

Not verified in WebGL: elemental (fire, water, wind) variant colors, fusion glow or defeat fade, a Flame that renders correctly, and Flame in battle. AC2 therefore stays unchecked.

Owner decision: Flame rendering goes to TASK-040.05.

Genus colors verified on export dev-040.04-pal (shipped shader plus a temporary dbg_palette verb, reverted): enemy, fire, water and wind recolor a spawned Troll, Pulunpa and two other creatures with distinct colors in Classic and Reimagined; screenshots pal-classic-* and pal-reimagined-* in docs/validation/TASK-040.04/.

Still not verified: fusion glow (the harness cannot set up red and blue collar allies; FusionGlow.shader is unchanged) and a healthy Flame (deferred to TASK-040.05). AC2 as written names both, so it stays unchecked pending an owner decision on narrowing it.

Owner approved narrowing AC2 (2026-12-08): Flame rendering is deferred to TASK-040.05 and the fusion glow capture to the new TASK-043. Evidence for the narrowed AC2: Reversal old-slope and fixed-slope captures, upright views, and enemy, fire, water and wind captures in Classic and Reimagined under docs/validation/TASK-040.04/.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Compared upstream d180f0f9's palette and shader changes by behavior and ported one: ActorSpriteDepth.shader now keeps the sign of the view-space up component (URP and Built-in), so actors no longer sink into the floor while the Reversal trap rolls the camera 180 degrees. WebGL A/B captures in Classic and Reimagined show the defect with the old slope and the fix with the new one. The GPU indexed-palette path (memory optimization), Flame extinguish-when-asleep and the FusionGlow palette lookup are documented as upstream-specific and not ported; HD json and grounding edits belong to TASK-040.05. Dispositions with evidence are in docs/Monsters-Familiars.md ("Upstream palette and shader changes (d180f0f9)"). Verification: EditMode failures are the same 13 as the main baseline with no compiler warnings; enemy, fire, water and wind colors verified in Classic and Reimagined on a CLI-built export; evidence under docs/validation/TASK-040.04. Risks and follow-ups: the depth fix has no EditMode test (the shader has no harness; the WebGL captures stand in); a harness-spawned Flame renders as a flat red and black silhouette with no HD fire on both this build and a baseline without the change (flagged for TASK-040.05); fusion glow was not captured (TASK-043).
<!-- SECTION:FINAL_SUMMARY:END -->
