---
id: TASK-030
title: 'Remove unused catalog metadata files (.recomp.json, catalog_identity.json)'
status: To Do
assignee: []
created_date: '2026-10-16 03:21'
labels: []
milestone: m-1
dependencies:
  - TASK-020
documentation:
  - docs/psxrecomp-coupling.md
priority: low
type: chore
ordinal: 33000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-020's psxrecomp coupling inventory (docs/psxrecomp-coupling.md, Removal Order 3) classified `.recomp.json` and `catalog_identity.json` as scaffold-removable-now, verify-first. A grep of the psxrecomp submodule during that inventory found both filenames referenced only under `psxrecomp/tools/new_project_layout/` (the scaffold generator that wrote them originally) and not anywhere under `psxrecomp/runtime/` -- the build and runtime do not read them. `.recomp.json` is a recomp.fyi external catalog descriptor; `catalog_identity.json` is a scaffold catalog manifest (disc fingerprint, EXE header, marketing blurb) whose disc-identity facts are duplicated in `disc_probe.json`.

Re-run the grep against the submodule at the pinned commit before deleting, in case the submodule has moved since the inventory was written, to confirm neither file is read outside the scaffold generator.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Re-confirmed via grep of the psxrecomp submodule that neither .recomp.json nor catalog_identity.json is referenced outside psxrecomp/tools/new_project_layout/
- [ ] #2 .recomp.json and catalog_identity.json are deleted from the repo root
- [ ] #3 A clean cmake configure and build succeeds
- [ ] #4 A boot-to-title-screen screenshot confirms the runtime still identifies the disc correctly (disc identity is the one thing these files' contents touch)
<!-- AC:END -->
