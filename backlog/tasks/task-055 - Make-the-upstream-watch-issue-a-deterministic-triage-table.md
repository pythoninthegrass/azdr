---
id: TASK-055
title: Make the upstream watch issue a deterministic triage table
status: Done
assignee: []
created_date: '2026-12-11 19:25'
updated_date: '2026-12-11 19:51'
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
- [x] #1 Issue body carries a grouped triage table with local presence for every changed path, capped to the issue size limit
- [x] #2 Copilot output is limited to validated one-line script summaries; narration, checklists and unknown paths are dropped
- [x] #3 Unit tests cover grouping, presence, budget, report extraction and the prompt; docs/upstream-watch.md describes the issue layout
- [x] #4 Triage table flags Portuguese-only and mixed files and added lines that use the removed bilingual API; Portuguese lines never reach Copilot and Portuguese summaries are dropped
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Write failing tests, then add a deterministic triage table to tools/watch_upstream.py (grouping, local presence, meta-only, size budget, full path list kept in the batch). 2. Constrain Copilot to one validated summary line per changed script (BEGIN_REPORT block, paths must be in the batch, 300-character cap). 3. Flag Portuguese and removed bilingual API usage, strip Portuguese lines from the excerpt, require US English summaries. 4. List scripts without a summary and show files and .meta files separately. 5. Update docs/upstream-watch.md and verify with dispatched runs.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-11. Shipped in 1c6a16c6, 312a3d02 and caaa1689 (pushed to main). Evidence is in docs/upstream/watch-triage-verification.md. DoD #1 and #3 are Unity checks and do not apply to this Python and workflow change; they stay unchecked, as in TASK-039. The Copilot step has run once, on a one-commit batch; a batch large enough to hit the 48 KB excerpt cap has not run in CI. actionlint was not available, so copilot.yml was only parsed.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
The upstream watch issue now leads with a deterministic triage table: every changed path grouped by area, files and .meta files counted separately, local presence with meta-only for gitignored assets, and Portuguese and removed-bilingual-API notes per file. Copilot gets only script diffs with Portuguese lines stripped and must print one US English line per script inside BEGIN_REPORT and END_REPORT; the publisher keeps only valid lines for paths in the batch and lists scripts left without a summary. 39 unit tests pass. Run 48860101461 exercised the full flow and filed issue #14 (closed as an overlapping test); issues #10 and #13 were refreshed to the new layout.
<!-- SECTION:FINAL_SUMMARY:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are no failed tests (the two Inconclusive audio-import tests are expected) and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
