---
id: TASK-025
title: Cross-platform CI build and release-zip smoke test
status: To Do
assignee: []
created_date: '2026-10-15 23:15'
labels: []
milestone: m-1
dependencies: []
documentation:
  - README.md
priority: high
type: task
ordinal: 28000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
README.md states that CI builds the committed generated/ C on Linux, Windows and macOS and attaches azuredreams-<version>-<platform>.zip release artifacts on a tag push, and that scripts/package_release.sh does this locally. However this repo's .github/workflows/ is empty -- only the psxrecomp submodule's .github/ has workflows (cli-release.yml, nightly-source-release.yml), and those build psxrecomp itself, not this game. There is no working cross-platform CI for this project today, and the psxrecomp submodule's .gitmodules URL is a local filesystem path (/Users/lance/git/psxrecomp) that no CI runner could clone even if a workflow existed.

Fix the submodule URL to a reachable remote, add a GitHub Actions workflow in this repo that builds psx-runtime on all three target OSes from the committed generated/ C (matching the Quick start steps in README.md) and packages release zips via scripts/package_release.sh, and smoke-test each platform's build: boot to title screen (a Rule-5 screenshot equivalent, or the closest the CI runner environment allows -- e.g. headless software renderer) at minimum, extended to a T-A anchor if the runner supports it.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The psxrecomp submodule's .gitmodules URL points to a remote a CI runner can clone, not a local filesystem path
- [ ] #2 A GitHub Actions workflow in this repo (.github/workflows/) builds psx-runtime from the committed generated/ C on Linux, macOS and Windows runners
- [ ] #3 The workflow packages a release zip per platform using scripts/package_release.sh (or an equivalent committed script) matching the README's documented release artifact naming
- [ ] #4 Each platform's build is smoke-tested in CI: it boots to the title screen under at least one BIOS backend, verified by a screenshot or debug-server check captured as a CI artifact
- [ ] #5 The workflow is documented (in README.md or docs/) as the one that fulfills the already-stated 'CI builds Linux, Windows and macOS' claim
<!-- AC:END -->
