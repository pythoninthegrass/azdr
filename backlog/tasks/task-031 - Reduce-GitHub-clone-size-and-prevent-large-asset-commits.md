---
id: TASK-031
title: Reduce GitHub clone size and prevent large asset commits
status: Done
assignee:
  - '@Assistant'
created_date: '2026-12-07T01:45:00Z'
updated_date: '2026-12-07T02:23:00Z'
labels: []
dependencies: []
documentation:
  - docs/development.md
  - docs/validation/RepositoryTrim/checks.md
type: chore
ordinal: 41600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
A normal GitHub clone downloads 1.69 GiB before checkout. Preserve reproducible Unity assets and keep locally owned disc inputs under the ignored .tools directory while making normal clones substantially smaller.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Measure the full Git pack and quantify current assets versus previous revisions.
- [x] #2 Validate a smaller full clone and a documented way to restore any assets moved out of Git.
- [x] #3 Reject accidental commits of oversized files and generated payloads using the agreed repository policy.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Measure packed history, LFS, current checkout, and source availability. Compare retaining the self-contained tip with separating optional/generated assets. Review the asset policy and history cutover with Lance before implementation or publication. Validate the selected policy and guard in an isolated clone before changing published refs.

Lance approved separating generated HD payloads and requested a GitHub Release asset, with a preference for keeping only .meta files for externalized assets. Stage and verify the previously agreed HD payloads in a local archive. Define the wider boundary for Unity-native authored files and vendored package content before removing more paths. Pin archive version and SHA-256 in Git, and restore payloads to their existing paths with tracked .meta files kept in place. Do not package local disc inputs.

Use the sibling Megabonk workflow conventions (manifest, conventional-commit PR, release token), with a simple project version and draft releases. One pinned Unity bundle includes core and HD media; a maintainer packs and attaches it to the draft matching the release version, then publishes after verification. Bootstrap restores only manifest-listed files before Unity opens. Keep editable Unity assets and sidecars in Git; check proposed and current trees for new externalized assets and oversized blobs. Rehearse the history cleanup in an isolated clone, with an untouched backup, before asking to replace GitHub main.

Expose the bundle commands through the root Taskfile's bundle namespace in taskfiles/bundle.yml, per Lance.

Lance requested automatic publication after verified attachment. Keep Release Please in draft mode; have bundle:upload check the GitHub attachment's state and SHA-256 before publishing. Allow retry with an existing matching attachment and reject mismatches without replacing files. Verify with mocked release transitions without publishing the live draft during development.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
GitHub advertises only main, currently 4fff46a7f. Local packed full clone is 1.70 GiB and Git LFS reports zero files across all history. A real depth-one local transport checkout packed to 898.72 MiB. Packed attribution: about 842 MiB of blobs absent from the tip; 540.5 MiB of current HD Art, mostly generated .dxt5z. A pack simulation omitting 2,018 unique tip HD payload blobs and retaining metadata measured 375,343,989 bytes (358 MiB); this is not yet the full-history result. Verified mini is at the same tip with ignored disc, extracted_assets and community folders. The BIN symlink resolves to ~/Downloads/azure_dreams/Azure Dreams (USA).bin and the image matches the expected SHA-1. Originals and ArtExperiments source folders were absent on mini, so preserve existing generated payloads rather than assuming regeneration. Pending approval of an external HD bundle and history rewrite; no Git refs changed.

The tip contains about 586 MiB of .dxt5z, 188 MiB of PNG, 80 MiB of OGG and 33 MiB of MP4 under Assets, as well as authored scenes, prefabs, shaders and package files. The latter need an explicit policy before broader removal.

Staged local HD release archive hd-art-4fff46a7f.tar.gz: 584 MiB, SHA-256 2a7d6d0f965f4360b3ff3eac9a17519f3e0698608f96b3d903c2335de53aa8e8. Extracted it to a scratch checkout and verified the SHA-256 of all 2,025 payload files; all 2,025 have tracked .meta sidecars. Archive contains only project .dxt5z payloads, no ignored files or retail BIN. Awaiting decision on whether Unity-authored source files stay in Git.

Lance approved keeping authored Unity source in Git and requested Megabonk-style Release Please plus taskfiles/bundle.yml. Added a draft-release workflow, bundle pack/restore/upload/check tasks, a tracked SHA-256 lock, and a CI asset policy. Manually attach the verified archive to the draft target before publishing; the public repository currently has no RELEASE_PLEASE_TOKEN secret. No GitHub refs, repository settings, or releases were changed.

Prepared rewritten main 6087fee447d86e7ccca6093e0557b8d1272a3a94 in isolation. The durable candidate is .tools/bundles/rewrite-6087fee4.bundle. A fresh full local transport clone took 9.17 s at 43.68 MiB (from 1.70 GiB) and passed git fsck; no reachable blob exceeds 5 MiB. The independently tested CI range check rejected an externalized texture and a 6 MiB file even after both were removed in a later commit.

.tools/bundles/unity-assets.zip contains 6,900 payload files, is approximately 921 MiB, and matches the committed SHA-256 lock. A clean clone restored twice cleanly. Every restored payload and the other 17,740 Unity/package files matched original Git blob IDs, including every retained .meta file. The 16 Python tests passed in the restored scratch clone with the sibling decomp checkout from mini, as did actionlint, Ruff, and diff checks. Unity EditMode validation was launched in the restored scratch checkout. GitHub cutover awaits Lance's explicit authorization and the release token.

Batchmode EditMode on the restored verification clone: 265 total, 250 passed, 13 failed, two inconclusive. Compared all failed test names to the baseline XML from mini; the sets matched exactly. No C# compiler warnings or errors appeared in the Editor log. The Editor serialized settings changes only in the verification clone; those files are excluded from the release candidate.

Lance installed RELEASE_PLEASE_TOKEN and approved the cutover. Verified expected old/new SHAs, created and verified a complete pre-cutover backup at ~/edits/orig/azure-dreams-reimagined-main-4fff46a7f.bundle, and lease-protected force-pushed 6087fee447d86e7ccca6093e0557b8d1272a3a94 to GitHub main. Asset policy and Release Please push workflows passed, and Release Please opened https://github.com/pythoninthegrass/azure-dreams-reimagined/pull/1 for 0.1.0. Merging the release PR and publication were left to the established manual release process.

A normal, fresh SSH clone from GitHub after the force push completed in 17.96 seconds. It checked out 6087fee4 with a clean working tree; Git's pack is 43.84 MiB.

Moved the complete pre-cutover backup to ~/Downloads/azure-dreams-reimagined-main-4fff46a7f.bundle at Lance's request. After Release Please PR #1 was merged, aligned the mbp checkout's local main to origin/main at 119c87ce1 without overwriting the existing asset files or the local task record. Verified git pull --ff-only, task bundle:restore with the local archive, and task bundle:check. v0.1.0 exists as a draft with no assets attached yet.

Implemented publishing through task bundle:upload after confirming GitHub reports unity-assets.zip as uploaded with the same SHA-256 as the target commit's lock. Reuses a matching attachment on retry; a missing or wrong digest blocks publication. All six focused tests and Ruff checks passed. The live v0.1.0 draft still has the verified attachment and was not published during development.

Release workflow is documented in docs/development.md and linked from AGENTS.md. Published v0.1.0 with its verified attachment. docs/validation/RepositoryTrim/checks.md collects the evidence. Visual checks were not applicable because the restored Unity content was byte-identical and the workflow changes do not affect gameplay or rendering. Follow-up implementation and docs are in 4f96cbb97.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Reduced the normal GitHub clone from 1.69 GiB to a 43.84 MiB Git pack; the verified full SSH clone completed in 17.96 seconds. Moved 6,900 Unity payloads into the checksum-verified release bundle and preserved editable Unity source and .meta files. Asset policy passed on GitHub and rejected test violations. Release Please creates a draft, and task bundle:upload publishes it only after GitHub confirms the matching attachment. v0.1.0 is published. The source and restored Unity files were byte-identical; EditMode matched the existing baseline.
<!-- SECTION:FINAL_SUMMARY:END -->
