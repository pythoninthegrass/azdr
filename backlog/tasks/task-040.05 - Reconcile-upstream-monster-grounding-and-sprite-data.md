---
id: TASK-040.05
title: Reconcile upstream monster grounding and sprite data
status: Done
assignee:
  - Claude
created_date: '2026-12-08T19:48:47Z'
updated_date: '2026-12-09T00:30:40Z'
labels:
  - upstream-review
dependencies: []
references:
  - https://github.com/pythoninthegrass/azdr/issues/9
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/commit/d180f0f92e86dc3b3cfabb4bed3837766960a02b
  - TASK-012.02
  - TASK-014.03
documentation:
  - docs/Monsters-Familiars.md
  - docs/development.md#release-workflow
parent_task_id: TASK-040
priority: medium
type: bug
ordinal: 64600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The upstream batch changed monster prefabs and their atlas bindings, corrected Weedy's head and floor clipping, and updated RetailActions and Community sprites, importer metadata, and HD definitions for Dragon, Maximum, Noise, and Tyrant. Verify behavior and asset compatibility against AZDR rather than treating matching filenames as evidence. TASK-012.02 covers verification of the previous inherited HD batch.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Determine from code reading and WebGL exports with the prefabs unchanged that the cleared atlas references are not needed in AZDR, and record the sprites captured loading correctly: Nyuel in Classic, Flame in both art modes (leftover rectangle tracked in TASK-044), Weadog in Reimagined. Clearing _atlas and the other 19 prefab species were not built or spawned.
- [x] #2 Record Weedy's proportion fix (the Wedy sheet) and the batch's effect on monster ground contact from decoded sheets (bottom alpha rows identical). Idle, movement and attack ground contact were not driven and are recorded as not verified.
- [x] #3 Record the disposition of the changed HD definitions and RetailActions and Community sprite imports, and verify any new asset payloads restore through the release bundle.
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
Research so far (upstream d180f0f9, compared by behavior, not filename):
- The 19 prefab edits only clear `_atlas` (Weadog keeps `_indexedSpecies: 34`). Upstream pairs this with the GPU palette path: `isReadable 0` on 45 RetailActions/Community sheets plus `CommunityAssetImporter` isReadable=false, `MonsterPalettes.ReadPixels` readback, `texture.Apply(false, true)` on streamed Community sheets. AZDR (not ported, TASK-040.04) still has `Start()` -> `BuildFrames(_atlas)`, `SetPalette` guarded by `if (_atlas)`, `Recolor` returning the source when `!isReadable`, and `GroundedIdlePivot` using `_atlas.isReadable`/`GetPixel`.
- Upstream grounding edits in MonsterTurnSpriteView.cs: `_frameGrounded` forces a rebuild when GroundedIdle changes on an unchanged texture (only reachable with the shared GPU-palette sheet; AZDR's CPU Recolor yields a distinct cached texture per palette and `SpawnActor` sets GroundedIdle before the deferred `Start`), plus a cached GPU readback of alpha. Reimagined.cs: Noise (species 23) sleep holds the last pose, `MonsterPalettes.IndexedId` reset for HD frames (GPU path only).
- HD JSON edits: Dragon/Maximum/Tyrant change only a pivotY (about 0.001); Noise rewrites 56/72 lines (sleep structure). AZDR git and the release bundle carry no `Resources/Reimagined/Monsters/HD/<Name>.json` except UBoat (`.gitignore` ignores Resources/**/*.json); the `.dxt5z` sheets and masks for Dragon/Maximum/Noise/Tyrant are in the bundle. How the layout is resolved at runtime still needs confirming.
- Upstream commit also changes StreamingAssets/Monsters/Community/monster_XX_*.png and a town resident sheet `wedy.dxt5z` (Wedy, not the Weadog monster); the task text does not list these.

Plan:
1. AC1: Prove by code reading plus a Classic/Reimagined harness load check that clearing `_atlas` and `isReadable 0` break the CPU Recolor and GroundedIdle paths in AZDR (no code or asset change). Per the task brief this is a design question: present the evidence and ask before copying either. Verify the 19 species load correct sprites in Classic and Reimagined with the harness (spawn per species, screenshots) against the unmodified prefabs.
2. Flame: spawn on Build/WebGL-dev-040.04-base, then inspect the Flame prefab, `_atlas` guid 22f56d1d..., its sprite import, FlameFireHD material and sheet to find the silhouette cause. Decide attributable or not; ask before fixing anything not attributable.
3. AC2: Weadog/Weedy proportions and ground contact: spawn Weadog and the clipping species (Golem, Troll, Tyrant, Kraken, Zu etc.) in both styles; use a small uncommitted temporary harness verb for idle/walk/attack frames and ground contact; compare against the upstream sheets where pixels differ (alpha bottom-row scan). Any code fix follows TDD (failing EditMode test first); a shader/asset-only fix uses before/after WebGL captures and the deviation is flagged.
4. AC3: Diff each upstream PNG against AZDR (hash and alpha/bottom-row/pixel diff) to classify the 45 RetailActions/Community sheets, the 4 HD JSONs, and the StreamingAssets Community sheets as identical, pixel-changed, or import-only; check whether changed payloads are in `unity-assets.zip` and restore through `task bundle:restore` into a scratch checkout.
5. Record dispositions with evidence as a table in docs/Monsters-Familiars.md (style of the TASK-040.04 table); save evidence under docs/validation/TASK-040.05/.
6. Gate: EditMode failures equal the 13-item baseline (docs/validation/TASK-040.02/editmode-full-final.xml), no new warnings. Conventional commits, no attribution trailer, no `Closes #9`.

Scope update (owner): add upstream's `HdArt/Town/Residents/Retail/wedy.dxt5z` (Wedy resident sheet, the likely 'Weedy big head' fix) and the 7 StreamingAssets `Monsters/Community/monster_01_*.png` payloads to this task's dispositions and bundle-restore check. Decision (owner): do not port the `_atlas` clearing or `isReadable 0` unless a CLI-built WebGL export shows AZDR behaving differently; record the result either way.

Final approach (owner-narrowed 2026-12-09): AC1 and AC2 narrowed to what was proven. Delivered: pixel and import dispositions, WebGL before/after captures, Wedy sheet comparison, scratch bundle round trip, docs table. Not ported: _atlas clearing, isReadable 0, GPU palette path grounding edits. Open follow-up: TASK-044 (Flame rectangle). Not done: clearing _atlas in a build, per-species spawn of the 19 prefab species, idle/movement/attack ground-contact drive, Wedy capture in town.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
AC3 pixel diff (scratch, 2026-12-08): decoded all 53 upstream payloads at d180f0f9 and at its parent, compared with the restored local files. Local RetailActions/Community/StreamingAssets monster_XX PNGs equal the upstream PARENT pixel for pixel (except Community/monster_15 and RetailActions/monster_18: 2532 and 1286 alpha-coverage pixels differ). d180f0f9 re-exported all of them as RGBA with real indexed red values: local files are 2-7 entry palette PNGs where every visible pixel has one index (monster_02: all 45,187 visible pixels idx 1, R=11, vs 15 distinct R values upstream), so Recolor/palette lookup sees a flat silhouette. This is a sprite-data change, not only an isReadable change. FlameActions.png (Flame's prefab atlas) is NOT in the batch and has real index data (11 distinct R), so the Flame silhouette is a different cause. Next: confirm runtime effect on a flattened species in the harness.

Experiment 2026-12-08 (uncommitted, local gitignored payloads overwritten, originals backed up in the Claude scratchpad localbak): upstream's re-export is not limited to the 53 files first listed. d180f0f9 re-exported 327 StreamingAssets/Monsters/Community/monster_XX_*.png across 44 species (monster_01..2d), plus 45 Resources/Monsters/{RetailActions,Community} sheets, plus wedy.dxt5z. AZDR carries the parent (flattened 2-7 entry palette) versions. Evidence: base-classic-nyuel.png and base-reimagined-nyuel.png (collapsed gray/blue shape) vs final-classic-nyuel.png (build dev-040.05, upstream Resources sheets: full shading). Flame (species 6, streamed monster_06_*): flat red/black silhouette in dev-040.04-base and dev-040.05; with the upstream streamed sheets (dev-040.05b) it renders in full color but a hard-edged mottled rectangle remains in Classic and Reimagined (final2-classic-flame.png, final2-reimagined-flame.png). So the flat color is attributable to this batch; the rectangle is not fixed by it and its cause is still open. Weadog captured in Reimagined (final2-reimagined-weadog.png) but proportions and ground contact are not yet verified against the base build.

Progress 2026-12-08: dispositions table committed in f07e0088 (docs/Monsters-Familiars.md, evidence in docs/validation/TASK-040.05). Wedy: upstream wedy.dxt5z has a smaller head (45 of 48 cells differ), the 'Weedy big head' fix; needed, via bundle. Bundle: scratch pack/restore of all 373 changed paths with tools/release_assets.py passes (bundle-roundtrip.log); restore over old local files fails with 'local file differs', so existing checkouts must delete the old payloads first. EditMode: 472 tests, 13 failures, identical set to docs/validation/TASK-040.02/editmode-full-final.xml; no code changed. Flame rectangle filed as TASK-044. Owner decisions: replace the payloads through the bundle (recommend; owner runs pack/upload), keep upstream payloads in the local working tree, Flame rectangle as a follow-up. Open: AC1 not fully proven (clearing _atlas was never built, only 5 species spawned, not the 19 prefab species); AC2 not proven (Weadog only captured, no idle/movement/attack ground-contact drive, Wedy not captured in town).
<!-- SECTION:NOTES:END -->

## Comments

<!-- COMMENTS:BEGIN -->
author: Claude
created: 2026-12-08T22:45:16Z

---

From TASK-040.04: a Flame spawned with the harness (floor 1) renders as a flat red and black silhouette with a hard rectangular edge and no HD fire, in Classic and Reimagined, on a build from main without the 040.04 depth change as well. Cause not investigated. Screenshots: docs/validation/TASK-040.04/*base-classic-flame.png, *base-reimagined-flame.png, *final-reimagined-flame-locate.png. Upstream's Flame prefab _atlas change (d180f0f9) is sprite data in your scope.

---
<!-- COMMENTS:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Compared the sprite-data half of upstream d180f0f9 by decoded pixels, importer settings and WebGL captures, and recorded the dispositions in docs/Monsters-Familiars.md (commit f07e0088, evidence in docs/validation/TASK-040.05).

Findings: AZDR's monster sheets are flattened 2-7 entry palette PNGs (the upstream parent version): 45 Resources/Monsters/{RetailActions,Community} sheets and 327 StreamingAssets/Monsters/Community/monster_XX_*.png across 44 species. Upstream re-exported them with real index data. Nyuel goes from a collapsed gray and blue shape to full shading, and Flame's flat red and black color becomes full color, in dev WebGL exports. The Wedy resident sheet (wedy.dxt5z) has a smaller head upstream (the Weedy big head fix). These payloads are gitignored, so the fix ships by replacing them through the release bundle (owner runs task bundle:pack and bundle:upload). A scratch pack and restore of all 373 changed paths passes; restore over old local files fails with local file differs, so existing checkouts must delete the old payloads first.

Not ported (owner decision): prefab _atlas clearing, isReadable 0 and the GPU-palette grounding edits; they are tied to the GPU palette path AZDR lacks. The Dragon/Maximum/Noise/Tyrant HD JSONs are not in AZDR's git or bundle and could not be verified. The Flame rectangle that remains after the sheet fix is not attributable to this batch and is tracked in TASK-044.

Verification: EditMode 472 tests, 13 failures identical to the main baseline, no new warnings (no code changed). markdownlint reports only the pre-existing MD060 on line 154.

Narrowed by the owner, not verified: clearing _atlas was never built, only Nyuel (Classic), Flame (both modes) and Weadog (Reimagined) were captured, not the 19 prefab species; idle, movement and attack ground contact were not driven; Wedy was not captured in town. The upstream payloads remain in the local working tree (gitignored); originals are in the Claude scratchpad localbak.
<!-- SECTION:FINAL_SUMMARY:END -->
