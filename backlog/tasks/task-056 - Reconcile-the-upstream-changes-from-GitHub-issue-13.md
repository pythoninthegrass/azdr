---
id: TASK-056
title: 'Reconcile the upstream changes from GitHub issue #13'
status: To Do
assignee: []
created_date: '2026-12-11 19:51'
labels:
  - upstream-review
dependencies:
  - TASK-054
references:
  - 'https://github.com/pythoninthegrass/azdr/issues/13'
  - >-
    https://github.com/tecbravin/azure-dreams-reimagined/compare/1f2d0266c842052ad8bb1aa0b295d52ad8d76e77...70b42df6fec1c02b504f37aa6bfb10d03fea6a9b
documentation:
  - docs/validation/TASK-040/dispositions.md
priority: medium
ordinal: 88600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Track disposition of the changes proposed in the third upstream reconciliation issue, range 1f2d0266..70b42df6 (three upstream commits: ff95a6c3 girl animations, 695da180 new HUD, 70b42df6 HD Beldo, girl animations and town orientation). The issue's triage table shows about 230 changed paths, 20 new scripts and 4 files with Portuguese text; one script group (BarryShop, GeneralStore, MonsterShop, Settings) uses the removed bilingual T() pair API. AZDR is English-only (TASK-046): port logic, take the English strings, drop the Portuguese. AZDR is a hard fork and path presence alone does not establish coverage; assets are gitignored and ship through the release bundle. Keep the GitHub issue open until every path group has a recorded disposition.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Every upstream path group has a recorded disposition (ported, already covered, or not applicable) with evidence, in docs/validation/TASK-056/dispositions.md
- [ ] #2 Each disposition of ported has its own follow-up task, with Portuguese text and T() pairs reduced to English; touch-input work is routed to TASK-041
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Pull the full path list with gh api and annotate local presence (as in docs/validation/TASK-054/upstream-paths.tsv). 2. Group by area using the issue's triage table: new HUD and party vitals, Beldo and girl animations and HD art, mobile lifecycle and haptics, DXT software decoder and particles setting, style choice, town mirror, tower and town data. 3. Read upstream diffs per group against AZDR code and the TASK-040 and TASK-054 dispositions; treat Portuguese-only files (CLAUDE.md, HANDOFF.md, Documentation) as not applicable. 4. Write dispositions.md and lint it. 5. Create follow-up tasks only for ported items. Close with Closes #13 in the final commit.
<!-- SECTION:PLAN:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
