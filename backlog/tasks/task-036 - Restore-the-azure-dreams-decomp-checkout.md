---
id: TASK-036
title: Restore the azure-dreams-decomp checkout
status: Done
assignee: []
created_date: '2026-12-07T06:33:00Z'
updated_date: '2026-12-11T03:45:20Z'
labels:
  - tooling
  - data-restore
dependencies:
  - TASK-022
references:
  - docs/Decomp-and-Rendering.md
  - docs/Tower.md
  - AGENTS.md
  - Assets/AzureDreams/Scripts/Actors/PulunpaSpawn.cs
priority: high
type: task
ordinal: 47600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
`../azure-dreams-decomp/` (the C decompilation, remote https://github.com/thingstuffs/azure-dreams-decomp) is the first lookup for any original behavior (see docs/Decomp-and-Rendering.md and AGENTS.md), but it is not present under ~/git/ on this machine. TASK-022 assumes the checkout already exists and its acceptance criteria (TASK-023 through TASK-028) do not restore it. Clone it next to this repo and confirm the tools and docs that cite `src/...` and `include/...` paths resolve.

First use once restored: re-check the Pulunpa sleep-resistance mask. `Assets/AzureDreams/Scripts/Actors/PulunpaSpawn.cs` tests `Flags14 & 0x4000`, an earlier port note says `0x200`, and `0x4000` is also the PartyMember bit set for kind 1. Verify against `spawn_pulunpa.c` and `ACTOR_RESIST_SLEEP`, then update docs/Tower.md (Pulunpa spawn port) and the code if they differ.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 azure-dreams-decomp is cloned at ~/git/azure-dreams-decomp and is a clean checkout of its remote
- [x] #2 A tool or doc path that cites azure-dreams-decomp src/ or include/ resolves against it
- [x] #3 The Pulunpa sleep-resistance mask is confirmed against spawn_pulunpa.c, and docs/Tower.md and PulunpaSpawn.cs agree with it
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. AC1: confirm ~/git/azure-dreams-decomp is a clean checkout of thingstuffs/azure-dreams-decomp (it already exists; it was 1 commit behind origin/master, fast-forwarded to 84b169752).
2. AC2: confirm a cited path resolves (docs/Decomp-and-Rendering.md cites src/engine/graphics/decompress_lz.c and tools/decoded/lz.py; verified_decode delegates to the latter).
3. AC3: read spawn_pulunpa.c and include/shared/actor_property_flags.h: ACTOR_RESIST_SLEEP = 0x200, ACTOR_PARTY_MEMBER = 0x4000. PulunpaSpawn.cs tests Flags14 & 0x4000 (wrong). TDD: add a failing EditMode test for the sleep-resistance mask (0x200), fix PulunpaSpawn.cs with a named constant, then correct docs/Tower.md (Pulunpa spawn port) and drop the 'decomp unavailable' open note. A fresh record has Flags14 = 0, so spawn behavior does not change; only the mask value and the docs.
4. Run EditMode with the Editor closed (task test): zero failed, two Inconclusive audio tests expected, no new warnings (TASK-046 bar; the 13-item wording is stale). Save the result under docs/validation/TASK-036.
5. Commits: docs and code in conventional commits, backlog task file separately, no attribution trailer, no push.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-10: ~/git/azure-dreams-decomp already existed on this machine (clean, remote https://github.com/thingstuffs/azure-dreams-decomp.git, branch master, one commit behind). Fast-forwarded to 84b169752. AC2: src/engine/graphics/decompress_lz.c and tools/decoded/lz.py resolve. AC3: spawn_pulunpa.c reads work->flags14 & ACTOR_RESIST_SLEEP; include/shared/actor_property_flags.h has ACTOR_RESIST_SLEEP = 0x200 and ACTOR_PARTY_MEMBER = 0x4000, so the 0x4000 test in PulunpaSpawn.cs was wrong. Red: PulunpaSpawnTests.ResistSleepMask_MatchesDecompActorResistSleep failed to compile (docs/validation/TASK-036/red-run.log). Green: docs/validation/TASK-036/editmode-036-green.xml, 598 tests, 596 passed, 0 failed, 2 Inconclusive (AssetImportValidationTests audio import), no warning CS in the two Editor logs searched. DoD #1 uses the TASK-046 bar; the 13-item wording is stale. DoD #3 not applicable (no visual change; spawn behavior is unchanged because a fresh record has Flags14 = 0). The pre-existing doc line numbers for spawn_pulunpa.c in docs/Tower.md (lines 56-129) no longer match the current decomp file and were not changed.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Confirmed ~/git/azure-dreams-decomp is a clean checkout of its remote (fast-forwarded to 84b169752) and that cited paths such as src/engine/graphics/decompress_lz.c and tools/decoded/lz.py resolve. Checked the Pulunpa sleep-resistance mask against spawn_pulunpa.c and actor_property_flags.h: ACTOR_RESIST_SLEEP is 0x200 and 0x4000 is ACTOR_PARTY_MEMBER, so PulunpaSpawn.cs now uses a named ResistSleepMask of 0x200 (test first, red then green) and docs/Tower.md agrees. Spawn behavior does not change, since a fresh ActorRecord has Flags14 = 0. EditMode: 598 tests, 0 failed, 2 expected Inconclusive audio-import tests. Not checked: the other fields of the Pulunpa port against the current spawn_pulunpa.c beyond the sleep branch, and the stale line range in docs/Tower.md.
<!-- SECTION:FINAL_SUMMARY:END -->
