---
id: TASK-035.01
title: Align asset policy and development hooks with the consolidated repository
status: Done
assignee:
  - pythoninthegrass
created_date: '2026-12-07T05:28:00Z'
updated_date: '2026-12-07T05:30:00Z'
labels: []
dependencies: []
parent_task_id: TASK-035
type: bug
ordinal: 46600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The asset-policy workflow rejects generated recomp overlay sources introduced during consolidation. Add the requested repo-specific prek, Claude Code, and OpenCode configuration using megabonk_mods as the reference.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 The asset guard accepts expected generated recomp overlays and the imported history while enforcing the existing limit for unrelated files.
- [x] #2 The repository has working prek, Claude Code, and OpenCode configuration using only relevant tooling and supported file formats.
- [x] #3 Regression tests cover the exception boundary and the guard accepts both previously failing commit ranges.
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
Add a failing guard regression, then cap only the recomp generator’s overlay C files at 40 MiB, retaining the 5 MiB default and Unity exclusions. Recognize the old layout only in the known import merge’s second-parent history. Adapt the reference hooks and agent settings to azdr, use supported opencode.jsonc, and verify both failed ranges and the new tooling.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
The new regression failed before the fix. With the fix, all nine release-assets tests, the HEAD check, both failing CI base ranges, Ruff, and targeted prek hooks passed. OpenCode loaded its project configuration and reported Backlog connected. The existing .tool-versions prek pin is included; Unity gameplay and rendering were not exercised.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Kept the 5 MiB default and Unity asset restrictions while allowing the recomp generator’s overlay C output up to 40 MiB. Applied the standalone layout exception only to the original import ancestry. Adapted the Megabonk prek, Claude Code, and OpenCode configurations and verified both formerly failing guard ranges plus the new regression and tooling checks. Unity EditMode and visual checks were not run because this work changes developer tooling only.
<!-- SECTION:FINAL_SUMMARY:END -->
