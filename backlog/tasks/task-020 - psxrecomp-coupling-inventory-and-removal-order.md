---
id: TASK-020
title: psxrecomp coupling inventory and removal order
status: Done
assignee: []
created_date: '2026-10-15 23:14'
updated_date: '2026-10-16 03:25'
labels: []
milestone: m-1
dependencies: []
documentation:
  - README.md
  - CMakeLists.txt
  - .gitmodules
priority: low
type: task
ordinal: 23000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
This repo was scaffolded from the psxrecomp New Project Layout and still carries its abstractions: build integration (psxrecomp_add_game_runtime, PSXRECOMP_ROOT), tooling (psxrecomp/tools/*), and branding/scaffold (retcomm README marker blocks, launcher_assets/, catalog_identity.json, assets/psxrecomp.*, the recomp-ui dependency). Lance wants to keep psxrecomp's recompiler and runtime as the core until a 1.0.0 release, but wants to start shedding the rest of its abstractions where that is cheap, rather than carrying them indefinitely.

Also notable: the psxrecomp submodule's .gitmodules URL is a local filesystem path (/Users/lance/git/psxrecomp), which blocks any CI runner from cloning it -- this needs fixing regardless of the dependency-reduction goal (see the cross-platform CI task).

Produce an inventory of every touchpoint between this repo and psxrecomp, classified into: (a) core until 1.0 -- the recompiler, runtime, psxrecomp_add_game_runtime, and generated/ (the committed recompiled C); (b) tooling this repo could own itself in ./scripts/ instead of calling into psxrecomp/tools/ -- debug_client.py, devtrace_anchor.py, cycle_compare.py, sync_symbols.py (already duplicated once in this repo's own tools/); (c) scaffold or branding that could be removed now without touching the runtime -- the retcomm README marker-comment blocks, launcher_assets/, catalog_identity.json, assets/psxrecomp.ico/png/svg, and the recomp-ui submodule/dependency if it is not load-bearing for the runtime.

Output a removal order: for each class-(c) item and any easy class-(b) replacement, a short follow-up task description with what would need to change and what would verify nothing broke (boot-to-title screenshot at minimum, plus the T-A anchors once they exist). Do not delete or change anything in this task -- it is the inventory and plan, not the removals. Lance reviews and approves the list of what actually gets removed before any removal task is created or started.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Every touchpoint between this repo and the psxrecomp submodule (build integration, tooling imports, branding/scaffold files, the recomp-ui dependency) is listed and classified as (a) core-until-1.0, (b) tooling-we-could-own, or (c) scaffold-removable-now, with the classification reasoning stated for each
- [x] #2 The .gitmodules local-path issue for the psxrecomp submodule is documented as a named blocker for CI (cross-referenced to the cross-platform CI task), separate from the dependency-reduction classification
- [x] #3 A removal order is proposed, each item having a one-paragraph follow-up task description and how it would be verified (screenshot, anchor replay) if removed, without performing any removal in this task
- [x] #4 The inventory and removal order are written up as a tracked doc (docs/ or backlog task notes) and presented to Lance for approval of which class-(c) items to actually schedule for removal; no removal tasks are created until that approval is given
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Inventory and removal order written to docs/psxrecomp-coupling.md.

Covers all four ACs:
- AC#1: every psxrecomp touchpoint (build integration, tooling, scaffold/branding, recomp-ui) listed and classified (a) core-until-1.0 / (b) tooling-we-could-own / (c) scaffold-removable-now, with reasoning per item.
- AC#2: the .gitmodules local-path blocker (url = /Users/lance/git/psxrecomp) documented as a named CI blocker, cross-referenced to TASK-025 (owns the fix), kept separate from the dependency-reduction classification.
- AC#3: a 5-step removal order (framework_pins.txt -> README retcomm blocks + raid png -> .recomp.json/catalog_identity.json -> recomp-ui vestige -> assets/psxrecomp.* icon), each with a follow-up task sketch and verification (configure/build + boot-to-title screenshot, T-A anchor replay once TASK-018 lands). Class-(b) tooling and codegen_setup.* recommended to stay until 1.0.
- AC#4: nothing removed. AWAITING LANCE'S APPROVAL of which class-(c) items to schedule before any removal task is created.

Findings worth flagging: launcher_assets/ named in the task/README does not exist in the repo (nothing to remove). sync_symbols.py is already owned in ./tools/ and has no psxrecomp/tools/ copy \u2014 it is the precedent, not a target. framework_pins.txt is already stale (pins psxrecomp=54abcb70 vs real gitlink c443bb9f). .recomp.json and catalog_identity.json are referenced only by psxrecomp/tools/new_project_layout/, not psxrecomp/runtime/ \u2014 confirmed not build/runtime inputs.

Lance approved Removal Orders 1-4 as proposed in docs/psxrecomp-coupling.md. Order 5 (icon) approved with one adjustment: scoped to dropping APP_ICON rather than replacing the icon, since no Azure Dreams icon asset exists in this repo to replace it with. Class-(b) tooling (debug_client.py, devtrace_anchor.py, cycle_compare.py) and codegen_setup.{c,h} are not scheduled, per the doc's own recommendation -- revisit at the 1.0 cut or if the submodule tools/server ever diverge.

Follow-up tasks created: TASK-028 (framework_pins.txt), TASK-029 (retcomm README blocks + Discord badge), TASK-030 (.recomp.json + catalog_identity.json), TASK-031 (recomp-ui vestige, depends on TASK-028), TASK-032 (drop APP_ICON, adjusted scope).
<!-- SECTION:NOTES:END -->
