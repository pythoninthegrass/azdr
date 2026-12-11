---
id: TASK-054
title: 'Reconcile the upstream changes from GitHub issue #10'
status: To Do
assignee: []
created_date: '2026-12-11 19:14'
updated_date: '2026-12-11 21:05'
labels:
  - upstream-review
dependencies: []
references:
  - 'https://github.com/pythoninthegrass/azdr/issues/10'
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77
documentation:
  - docs/validation/TASK-054/upstream-paths.tsv
  - docs/validation/TASK-040/dispositions.md
priority: medium
ordinal: 86600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Track disposition of the changes proposed in the second upstream reconciliation issue, range d180f0f9..1f2d0266 (two upstream commits, 116 paths). AZDR is a hard fork and the presence or absence of an upstream filename alone does not establish coverage; assets are gitignored (/Assets/**/*.png) and ship through the release bundle, so check the .meta and the bundle, not git. The Copilot draft in the issue is filename matching and is not evidence. Keep the shared GitHub issue open until every path group has a recorded disposition.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Every upstream path group has a recorded disposition (ported, already covered, or not applicable) with evidence, in docs/validation/TASK-054/dispositions.md
- [ ] #2 Each disposition of ported has its own follow-up task; touch-input work is routed to TASK-041
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Use docs/validation/TASK-054/upstream-paths.tsv (full 116-path list with local presence). 2. Group by area: trap fixes (TrapStench.mp3, Traps, TrapEffects, TrapSounds), mobile and touch (ai-* icons, collar_*, FamiliarCollarButtons, MobileCoinFlip, Mobile* files), monster action sheet relocation and prefabs, HD pivot and resident JSON, new scripts (LevelUpPopup, HitchPreload, TownInteriorScene.Obstacles, ProfilerSessionCapture), not applicable (_Recovery, docs, upstream tools). 3. Read upstream diffs per group against AZDR code and the TASK-040.x dispositions. 4. Write dispositions.md and lint it. 5. Create follow-up tasks only for ported items. Close with Closes #10 in the final commit.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-11. Issue #10 was re-rendered with the TASK-055 triage table (files and .meta counts, local presence, Portuguese notes). The old Copilot draft was removed from the issue body and is not evidence. Next batch is tracked in TASK-056 (issue #13).

2026-12-11 triage draft. docs/validation/TASK-054/dispositions.md holds dispositions for all 116 paths from three read-only reviews (tower and gameplay, mobile and UI, art and data), merged and spot-checked: 10 PORT items, 11 owner decisions, touch work deferred to TASK-041, resource-optimization and GPU-palette changes kept declined per TASK-040.04, .05 and O8. Decomp citations for Tyrant, Stealth, Manoeva, u_boat and Glacier are unverified; the level-up popup citation was corrected (player/object/can_entity_gain_level.c:387 and :700). Acceptance criteria stay unchecked until the owner decisions are resolved.

2026-12-11 owner decisions: 1 declined (Stench trap); 2 approved (Stealth reveal rule, verify decomp and reconcile with TASK-029); 3 deferred (QuickMonsters phase); 4 skipped (keep the 2.4 s celebration); 5 declined (resource-optimization and memory batch); 6 declined (shop UI); 7 declined (FamiliarOrders diagram and Stay); 8 approved (Frog and Noise pivot JSON and Koh hit.png through the bundle, Noise pivots only); 9 deferred (Noise flute cast); 10 declined (tower-entry Kewne walk-in); 11 declined (keep the Skip credits button). Decisions 8 and 9 conflict inside Noise.json: take the pivots, leave the magic flute action out. Result: 12 PORT items (the ten listed plus Stealth and the Frog/Noise/hit.png bundle port), TASK-041 appends, no open owner decisions. Details in docs/validation/TASK-054/dispositions.md.

2026-12-11 follow-up tasks created after a decomp verification pass: TASK-054.01 to TASK-054.15 (blast trap, terrain patch, diagonal rule, level-up popup, Koh hop, Manoeva, U-Boat, Glacier boulder, per-turn rolls, resident scale and Vivian, homecoming placement, Beldo rebuild, roulette walkability, optional caching, Frog/Noise/hit art through the bundle). The monster AI item was split four ways and the Beldo and roulette hunks into two tasks. The Tyrant berserk port and the approved Stealth rule were not given new tasks: TASK-029 already covers them, and the verified decomp findings, including a correction to its Stealth text, were added there. Touch items were appended to TASK-041. Corrections from verification are in docs/validation/TASK-054/dispositions.md under Verification results. TASK-054 stays In Progress until the children are done or closed.
<!-- SECTION:NOTES:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
