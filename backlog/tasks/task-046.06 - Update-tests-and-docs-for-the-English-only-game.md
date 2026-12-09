---
id: TASK-046.06
title: Update tests and docs for the English-only game
status: To Do
assignee: []
created_date: '2026-12-09T18:41:15Z'
labels:
  - i18n
  - cleanup
dependencies:
  - TASK-046.05
parent_task_id: TASK-046
priority: low
type: docs
ordinal: 77600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Remove Portuguese from tests, harness tooling and docs. Known on 2026-12-09: Assets/Tests/Editor/TownHeroineGiftTests.cs; any harness tool or oracle that selects or asserts a language (check tools/azdr_harness and Assets/AzureDreams/Harness); docs/development.md (8 mentions), docs/Story-Events.md (6), docs/Town-Minigames.md, docs/Town-Locations.md, docs/Runtime-and-UI.md, docs/reverse-engineering.md. Do not edit vendored text (docs/community/sources). Use the markdownlint config .markdownlint.jsonc without -f; the MD060 error on docs/Monsters-Familiars.md line 154 is pre-existing.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 No test, harness tool or doc mentions Portuguese, pt-BR, ptBr or a language switch, except vendored text and listed owner-approved leftovers.
- [ ] #2 The EditMode run still has exactly the 13 baseline failures with identical names.
- [ ] #3 markdownlint with .markdownlint.jsonc reports no new errors on the changed docs.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
