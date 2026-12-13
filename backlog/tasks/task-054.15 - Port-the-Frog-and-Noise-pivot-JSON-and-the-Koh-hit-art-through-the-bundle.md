---
id: TASK-054.15
title: Port the Frog and Noise pivot JSON and the Koh hit art through the bundle
status: Done
assignee:
  - '@pythoninthegrass'
created_date: '2026-12-11T21:04:00Z'
updated_date: '2026-12-13T03:37:51Z'
labels:
  - upstream-review
  - monsters
  - assets
dependencies: []
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
  - docs/validation/TASK-054.15/README.md
parent_task_id: TASK-054
priority: medium
ordinal: 103600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Owner decision 8 (2026-12-11): approved. Upstream re-grounded the Frog and Noise HD monsters (Resources/Reimagined/Monsters/HD/Frog.json and Noise.json; Frog uses a --snap that lowers pivots under floating art, for example 0.0046 to 0.257) and replaced Resources/Reimagined/Tower/KohActionsHD/hit.png (254 KB to 429 KB). AZDR tracks only the .meta files for these; the payloads ship through the release bundle. Owner decision 9 defers the Noise flute cast, so take only the pivot changes from Noise.json and leave the new magic action out, and do not take the install_noise_hd.py flute line. Upstream's grounding method (Tools/ground_monster_hd_pivots.py --snap, measuring empty rows under alpha >= 128) differs from AZDR's tools/ground_hd_monsters.py (median idle gap), so the values cannot be compared directly; verify visually. This continues TASK-040.05 and relates to TASK-012.02.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Frog.json and Noise.json pivot changes and the new hit.png are installed through the bundle with the lock updated
- [x] #2 The Noise magic (flute) action is not present in the installed Noise.json
- [x] #3 Frog and Noise no longer float or sink in a visual comparison in a CLI-built WebGL export
- [x] #4 Evidence is saved under docs/validation for the task
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Compare both upstream revisions and the locked baseline payloads; identify individual pivot leaves and preserve all other installed JSON fields. Back up the original payloads and ZIP.
2. Capture a fresh baseline via task build:dev TAG=054.15-before. Install the scoped JSON changes and exact upstream Koh hit.png; pack and verify the ZIP, lock, payload deltas, and unchanged Git sidecars.
3. Run task build:dev TAG=054.15 and replay the same scene and hit trigger in isolated headless harness sessions. Run the full EditMode suite and compare compiler warnings.
4. Save evidence, update and close the task on verified criteria, and commit locally.

The locked starting bundle already matches the upstream head bytes for all three payloads. Preserve its approved pivots and Koh art, and restore only Noise's pre-flute magic directions from the upstream comparison base. Relabel the fresh locked-bundle build as the starting-state control in evidence and build a second visual control with the comparison base payloads temporarily substituted; restore the backed-up payloads before packing.

Owner approved Frog-only prefab registration after the locked-start WebGL run exposed the missing EggFamiliarPrefabs resource. Add a regression check for the Frog registry slot, populate only that slot with the existing prefab, and repeat the upstream-base control and patched builds from the same source. Preserve the existing Frog prefab and sidecar.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Confirmed locked ZIP SHA-256 and matched all three installed member hashes to upstream head. The upstream comparison modifies an existing Noise magic action: the pre-flute entry is a single-pose placeholder per direction and is retained to preserve the original action table. Only the deferred flute frames/ticks are reverted.

The initial 054.15-before WebGL run spawned species 46 but showed the Mossling fallback; a probe with the Frog trap also left Koh unchanged after it fired. Assets/AzureDreams/Prefabs/Monsters/Frog.prefab is present but has no serialized references, and the runtime registry asset is missing. The owner authorized adding a Frog-only registration to unblock the gameplay criterion.

Packed `.tools/bundles/unity-assets.zip` and updated the lock to SHA-256 11c090bb27a8df1d7182fd0f44cbd631284055bb577518b1f2907177eb73f53c. Verified all 7,422 members against the old ZIP, then verified local restore. Only Noise.json changed relative to the locked starting ZIP; Frog.json and hit.png were already byte-identical to the approved upstream head. Relative to upstream comparison base, the installed JSON diff contains only 25 Frog and 51 Noise pivotY leaves. The original asset sidecars/GUIDs and Noise installer are unchanged.

The targeted Frog registry EditMode check failed with the missing registry and passed after the Frog-only registration. The registered-Frog upstream-base control reproduced floating Frog, sunk profile Noise, and the retail Koh hit fallback.

The fresh `task build:dev TAG=054.15` export and registered-Frog upstream-base control were run in separate isolated headless Chrome sessions. Frog's feet land on the floor, the Frog trap renders the grounded form, and Noise's profile sole is no longer clipped. Noise landed a 12 HP hit in each run, changing Koh's retail fallback to the HD reaction in the patched export. Full EditMode: 680 passed, zero failed, two expected audio inconclusives (682 total). Both CLI build logs and the EditMode logs show no new compiler warnings. The bundle guard passed against ac601b2b.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Packed and locally restored all three approved art payloads with an updated lock. Removed the deferred Noise flute frames and timing while retaining the original seven-action table, and registered the existing Frog prefab after owner approval. Verified Frog and Noise grounding and Koh's HD reaction in before-and-after CLI-built WebGL exports. The full EditMode suite passed with zero failures and two expected audio inconclusives. Evidence: docs/validation/TASK-054.15/. Implementation committed locally as 2f79e53f; no release or push.
<!-- SECTION:FINAL_SUMMARY:END -->
