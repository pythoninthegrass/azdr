---
id: TASK-035
title: Consolidate Azure Dreams recomp into azdr
status: Done
assignee:
  - pythoninthegrass
created_date: '2026-12-07T05:08:00Z'
updated_date: '2026-12-07T05:18:00Z'
labels: []
dependencies: []
type: chore
ordinal: 45600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Maintain one canonical repository for the Unity remake and the static recompilation project. Lance confirmed azdr remains canonical and the old recomp checkout and GitHub repository should be retired after preservation is verified.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 The recomp project and its Git history are preserved in azdr under recomp/.
- [x] #2 Local submodule changes, Ghidra data, and saves are preserved.
- [x] #3 Reverse-engineering tasks and current setup documentation resolve the consolidated layout.
- [x] #4 After verifying the migration, remove the old local checkout and GitHub repository.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Inventory both repositories, source refs, GitHub metadata and local-only files; make a complete verified local recovery copy.
2. Import the old main tree at recomp/ with original Git ancestry; preserve other branch tips, configure the relocated submodule, and migrate local-only files without committing them.
3. Update task paths and current docs; compare trees, diffs, and refs and smoke-test the consolidated layout.
4. Publish and verify azdr before retiring the old checkout and GitHub repository; keep the verified recovery copy.

Publish from a separate checkout based on the latest azdr main, leaving the user's concurrent Renovate change out of the migration push. Publish only filtered recomp ancestry; preserve exact old commits and GitHub pull-request refs in Downloads.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Verified ~/Downloads/azure_dreams_recomp.bundle, a byte-checked checkout copy, and a GitHub mirror with PR refs and JSON metadata exports. Migrated the old checkout's data and all three submodule worktrees, matching the old HEADs and dirty diffs. Dry runs resolve both reverse-engineering wrappers to recomp/ and honor RECOMP_DIR. Three historical paths matching the current recomp ignore rules were removed from the public ancestry; the original bundle and mirror were retained.

Published and verified azdr main at 29377e9d and both archived branch tips. A clean checkout initialized all three pinned submodules. The original local checkout was moved to Trash after rechecking its recovery copy and the migrated files. GitHub deletion is pending: the authenticated owner account lacks the delete_repo scope and the deletion attempt returned HTTP 403. The existing Renovate file was kept byte-for-byte and was excluded from the migration push.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Consolidated the static recompilation project into azdr/recomp and published it to azdr/main, preserving the original history separately in a verified bundle and mirror. Verified fresh recursive submodule initialization, both reverse-engineering wrapper routes, and the copied local data. Removed the old local checkout and deleted pythoninthegrass/azure_dreams_recomp after granting the required scope; GitHub returned HTTP 404 on verification. Unity EditMode and visual checks were not run for this repository-only migration.
<!-- SECTION:FINAL_SUMMARY:END -->
