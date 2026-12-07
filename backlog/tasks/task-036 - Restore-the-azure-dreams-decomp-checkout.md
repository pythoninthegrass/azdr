---
id: TASK-036
title: Restore the azure-dreams-decomp checkout
status: To Do
assignee: []
created_date: '2026-12-07T06:33:00Z'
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
- [ ] #1 azure-dreams-decomp is cloned at ~/git/azure-dreams-decomp and is a clean checkout of its remote
- [ ] #2 A tool or doc path that cites azure-dreams-decomp src/ or include/ resolves against it
- [ ] #3 The Pulunpa sleep-resistance mask is confirmed against spawn_pulunpa.c, and docs/Tower.md and PulunpaSpawn.cs agree with it
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
