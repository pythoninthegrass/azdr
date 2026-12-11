---
id: TASK-039
title: Track upstream changes for reconciliation
status: Done
assignee:
  - pythoninthegrass
created_date: '2026-12-08T18:11:51Z'
updated_date: '2026-12-08T18:34:32Z'
labels: []
dependencies: []
references:
  - https://github.com/tecbravin/azure-dreams-reimagined
  - https://github.com/pythoninthegrass/azdr/actions/runs/48131357362
  - https://github.com/pythoninthegrass/azdr/issues/8
  - https://github.com/pythoninthegrass/azdr/issues/9
modified_files:
  - .github/workflows/watch-upstream.yml
  - .github/workflows/copilot.yml
  - tools/watch_upstream.py
  - tools/tests/test_watch_upstream.py
  - docs/upstream-watch.md
  - docs/validation/TASK-039/README.md
type: feature
ordinal: 58600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
AZDR is a hard fork of tecbravin/azure-dreams-reimagined. Track upstream main independently so meaningful features, bug fixes, and assets can be reviewed for porting without manual polling.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Scheduled and manual checks track upstream main without relying on common history with AZDR.
- [x] #2 Meaningful batches produce one reconciliation issue with evidence and no duplicates on retries.
- [x] #3 Copilot drafts reconciliation findings without issue-write access; a failed analysis still leaves a usable issue.
- [x] #4 History rewrites are surfaced without advancing the checkpoint.
- [x] #5 Local tests cover change detection and checkpoint recovery; setup is documented.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Add tests for upstream-only range detection, housekeeping, rewrites, retry deduplication, and stale checkpoints. Implement a small Python helper using Git and GitHub CLI.
2. Add watch-upstream.yml for scheduling, polling, and publishing, with a dedicated tracking issue as durable state. Call copilot.yml only for meaningful changes; pass validated SHAs and transfer the optional report as a same-run artifact.
3. Document setting up the tracking issue and testing the live workflow. Verify with the Python tests and workflow linting in the watch-upstream worktree.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Local tests and real-upstream smoke passed; see docs/validation/TASK-039/README.md. Hosted Copilot authentication and issue publication are pending the first manual Actions run after the workflows and checkpoint configuration land on main. Unity EditMode and WebGL checks are not applicable to this CI-only change.

Manual dispatch on main passed all three jobs. The built-in token authenticated Copilot CLI, the publisher created issue #9 with the checklist, the REST recovery query found its marker, and tracking issue #8 advanced to d180f0f92e86dc3b3cfabb4bed3837766960a02b. The scheduled trigger uses the same jobs; an actual cron occurrence was not needed for the end-to-end check. GitHub emitted non-blocking Node.js 20 deprecation annotations for v4 artifact actions. Unity-specific Definition of Done items are not applicable.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Add a scheduled upstream watcher and a reusable Copilot CLI workflow. Twenty local tests and a hosted manual dispatch passed; the dispatch published the reconciliation issue and advanced the checkpoint.
<!-- SECTION:FINAL_SUMMARY:END -->
