---
id: TASK-055
title: Make the upstream watch issue a deterministic triage table
status: In Progress
assignee: []
created_date: '2026-12-11 19:25'
updated_date: '2026-12-11 19:29'
labels:
  - upstream-review
dependencies:
  - TASK-054
references:
  - 'https://github.com/pythoninthegrass/azdr/issues/10'
modified_files:
  - tools/watch_upstream.py
  - tools/tests/test_watch_upstream.py
  - .github/workflows/copilot.yml
  - docs/upstream-watch.md
priority: medium
ordinal: 87600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Issue #10's Copilot draft was narration plus filename matching. Publish a deterministic triage table (group, change, local presence, meta-only for gitignored assets, full path list unclipped in the batch artifact) and constrain Copilot to one validated summary line per changed script.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Issue body carries a grouped triage table with local presence for every changed path, capped to the issue size limit
- [ ] #2 Copilot output is limited to validated one-line script summaries; narration, checklists and unknown paths are dropped
- [ ] #3 Unit tests cover grouping, presence, budget, report extraction and the prompt; docs/upstream-watch.md describes the issue layout
- [ ] #4 Triage table flags Portuguese-only and mixed files and added lines that use the removed bilingual API; Portuguese lines never reach Copilot and Portuguese summaries are dropped
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Add language handling: flag Portuguese and removed bilingual API usage per file in the triage table, strip Portuguese lines from the Copilot diff excerpt, require US English summaries and drop Portuguese ones.
<!-- SECTION:PLAN:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
