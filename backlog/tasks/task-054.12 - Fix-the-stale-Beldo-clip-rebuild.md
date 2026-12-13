---
id: TASK-054.12
title: Fix the stale Beldo clip rebuild
status: Done
assignee:
  - pythoninthegrass
created_date: '2026-12-11T21:04:00Z'
updated_date: '2026-12-13T00:42:57Z'
labels:
  - upstream-review
  - tower
  - story
dependencies:
  - TASK-053
references:
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/dispositions.md
  - docs/validation/TASK-054.12/README.md
modified_files:
  - Assets/AzureDreams/Scripts/MonsterTurnSpriteView.Beldo.cs
  - Assets/AzureDreams/Scripts/MonsterTurnSpriteView.Reimagined.cs
  - Assets/AzureDreams/Scripts/MonsterTurnSpriteView.cs
  - Assets/Tests/Editor/BeldoPresentationTests.cs
  - docs/validation/TASK-054.12/README.md
  - docs/validation/TASK-054.12/console.txt
  - docs/validation/TASK-054.12/editmode.txt
  - docs/validation/TASK-054.12/duel-classic.png
  - docs/validation/TASK-054.12/duel-redesigned.png
  - docs/validation/TASK-054.12/duel-classic-restored.png
  - docs/validation/TASK-054.12/intro-classic.png
  - docs/validation/TASK-054.12/intro-redesigned.png
parent_task_id: TASK-054
priority: low
ordinal: 100600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Changing the art mode on an already-spawned retail Beldo reused both the sprite and clip banks: the view's AssetMode.Changed refresh skipped retail Beldo. Rebuild the two banks together and preserve the encounter form. The linked upstream RebuildRetailBeldo addresses a null clip dictionary after a Play-mode script reload; a null reference was not reproduced during an art-mode change. TASK-053 addressed the separate prefab lookup that spawned Mossling instead of Beldo.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Changing the art mode rebuilds Beldo's sprites and clips without a stale reference
- [x] #2 The relation to TASK-053 is recorded
- [x] #3 An EditMode test covers a rebuild after the sprites were already built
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
1. Exercise AssetMode.Select in both directions on one initialized retail view in EditMode; observe sprite/clip identities and encounter form before touching production code.
2. Adapt upstream’s paired bank rebuild to the existing art-change event, preserving form and active animation and keeping the planted sword independent of the actor bank's lifetime.
3. Run the full Web-Dev EditMode suite, then switch both ways on a live floor 40 actor in a fresh isolated Web-Dev export. Save reproduction and evidence, close the task, and commit locally.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
TASK-053 fixed species 56 resolving through the missing egg familiar registry to Mossling, which had no MonsterTurnSpriteView and never reached UseRetailBeldo. This task starts after the correct retail view is already initialized: AssetMode.Select raises Changed, but the view's refresh currently returns when _beldoSprites exists. The upstream diff describes a Play-mode script reload dropping the clip dictionary; a null reference on an art switch is unconfirmed.

Before the fix both directions failed with sprite/clip bank reuse (expected `(False, False)`; got `(True, True)`). The TASK-053 Web-Dev export also switched both ways on floor 40 without a null reference. The full post-fix EditMode suite is green: 680 total, 678 passed, 0 failed, 2 expected audio-import Inconclusive. The fix rebuilds both banks together, looks up in-flight actions by clip name, and gives the planted sword a sprite independent of those banks.

Fresh Web-Dev export `task build:dev TAG=054.12` succeeded with no C# compiler warnings. A single isolated headless Chrome run on port 63654 switched both ways during the introduction and the live floor 40 duel. The planted sword stayed visible in the introduction, and fused Beldo stayed on screen at (32,39) throughout the duel switches. No exceptions were logged. Editor Play mode was never used. Evidence and reproduction: `docs/validation/TASK-054.12/README.md`. Fix and evidence committed locally as `e9c2e4a2`.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Rebuild Beldo's retail sprite and clip banks together when Classic and Redesigned art are switched. Keep the current form and animation timing, and keep the arena's planted sword sprite alive across the rebuild. The red EditMode cases reproduced reuse of both banks, a separate issue from TASK-053's prefab fallback; no art-switch null reference reproduced. Full EditMode: 678 passed, 0 failed, 2 expected Inconclusive. Verified both switch directions on the same live floor 40 actor in a fresh isolated Web-Dev export and saved the screenshots, console excerpts, and reproduction steps.
<!-- SECTION:FINAL_SUMMARY:END -->
