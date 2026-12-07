---
id: TASK-034
title: Publish Azure Dreams Reversed as a standalone repository
status: Done
assignee:
  - pythoninthegrass
created_date: '2026-12-07T04:54:00Z'
updated_date: '2026-12-07T04:59:00Z'
labels: []
dependencies: []
references:
  - 'https://github.com/pythoninthegrass/azure-dreams-reimagined'
  - 'https://github.com/tecbravin/azure-dreams-reimagined'
  - 'https://github.com/pythoninthegrass/azdr'
  - 'https://github.com/pythoninthegrass/azdr/releases/tag/v0.1.0'
type: chore
ordinal: 44600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Continue development in pythoninthegrass/azdr with independent history and direct readers of the original fork to the new home. Lance confirmed permission to redistribute the upstream code and Unity release bundle in the standalone public repo.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Publish public pythoninthegrass/azdr outside the upstream fork network, preserving Lance’s commits and existing Backlog files while removing upstream commits from its ancestry.
- [x] #2 Add the Unlicense for project-owned contributions and a short README with the requested sections and tecbravin credit.
- [x] #3 Verify that the existing verified bundle is available from the new repository for fresh checkouts.
- [x] #4 Publish the forwarding README and archive the original pythoninthegrass fork after verifying the new repository.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #2 Changes are committed with conventional commits and no attribution trailer
- [x] #3 Verify the Git history, repository metadata, release asset digest, and forwarding link.
- [x] #4 Pass the release asset tests and asset-policy check.
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Refresh and pin the current origin/main. Create an independent history rooted at a snapshot of the existing fork base, preserving each subsequent user commit, merge topology, and tree; verify before pushing.
2. Create a standalone public repository with the scoped Unlicense and concise README. Preserve v0.1.0 on its rewritten target and upload its checksum-verified bundle. Verify download behavior and preserved Backlog files.
3. Publish a forwarding README on the old fork by fast-forward push, archive it, and verify both repositories. Record completion in azdr.

Point the hardcoded release-assets repository setting at azdr and test the fresh-clone bundle restore before archiving.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Pulled origin/main at c396c3b91. Rebuilt the 82 user commits and verified their metadata, messages, trees, merge topology, and the 62-file Backlog tree. The ancestry starts at a credited snapshot of the upstream tree; the historical merge signature could not carry over to its new hash.

GitHub reports azdr as public, standalone, and Unlicense. Release tools now target azdr; the asset-policy workflow and eight release-tool tests passed. Prepared the old repository’s forwarding README locally.

Release Please has no RELEASE_PLEASE_TOKEN in the new repository. Its first run failed with a missing token; future automated release PRs need the secret configured on azdr. The migrated bundle release is handled separately.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Published Azure Dreams Reversed as a standalone public repo with the scoped Unlicense and a concise README crediting tecbravin. Verified all 82 user commits and all 62 original Backlog files. The rewritten history starts at an upstream snapshot. Published v0.1.0 with its matching Unity bundle and verified task bundle:restore in a fresh clone. The eight release asset tests and asset-policy CI check passed. The original fork now points to azdr and is archived. Release Please needs RELEASE_PLEASE_TOKEN configured on azdr for future automation.
<!-- SECTION:FINAL_SUMMARY:END -->
