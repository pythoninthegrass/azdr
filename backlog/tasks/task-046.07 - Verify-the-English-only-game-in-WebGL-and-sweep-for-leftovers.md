---
id: TASK-046.07
title: Verify the English-only game in WebGL and sweep for leftovers
status: To Do
assignee: []
created_date: '2026-12-09T18:41:19Z'
updated_date: '2026-12-10T17:10:26Z'
labels:
  - i18n
  - webgl
dependencies:
  - TASK-046.06
parent_task_id: TASK-046
priority: low
type: task
ordinal: 78600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Final proof for TASK-046. Build a dev WebGL export, seed ad_language=pt-BR in the page's PlayerPrefs before boot, and capture the title, settings, a town conversation, a shop, the tower HUD, a minigame and the credits button to confirm only English shows. Run a repository sweep with rg for Portuguese, ptBr, pt-BR and common accented Portuguese words in Assets/AzureDreams, Assets/Tests and docs, and check whether AzureDreams.Core.dll carries Portuguese strings (strings or the rea tools); report what cannot be changed. Use the harness MCP, one fresh open_build per scenario.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Captures of the title, settings, a town conversation, a shop, the tower HUD, a minigame and the credits button show only English with a pt-BR preference seeded, saved under Validation/TASK-046.07.
- [ ] #2 The rg sweep result is recorded, and every remaining hit is vendored text or an owner-approved leftover.
- [ ] #3 The finding on AzureDreams.Core.dll is recorded, with a follow-up proposed to the owner if it holds Portuguese strings.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-10 owner decision (from TASK-046.02 review): translate the Portuguese code comments to English in this sweep (for example StoryActors.cs lines 8-9); `rg` for Portuguese letters in comments too, not only string literals.
<!-- SECTION:NOTES:END -->
