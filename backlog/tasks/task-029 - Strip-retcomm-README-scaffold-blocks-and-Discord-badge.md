---
id: TASK-029
title: Strip retcomm README scaffold blocks and Discord badge
status: Done
assignee: []
created_date: '2026-10-16 03:21'
updated_date: '2026-10-20 04:49'
labels: []
milestone: m-1
dependencies:
  - TASK-020
documentation:
  - docs/psxrecomp-coupling.md
priority: low
ordinal: 32000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-020's psxrecomp coupling inventory (docs/psxrecomp-coupling.md, Removal Order 2) classified the three `retcomm` HTML-comment-delimited README marker blocks as scaffold-removable-now: `retcomm-readme-metrics` (download-count badges pointing at `RetroPortingToolKit/azure_dreams`, not this repo's actual release home), `retcomm-readme-launcher` (a Retro Launcher promo with two remote screenshot embeds), and `retcomm-readme-raid` (an R.A.I.D. Discord footer). These are pure presentation; the runtime reads none of it. `.github/raid-discord.png` is used only by the raid block and should go with it.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 The retcomm-readme-metrics, retcomm-readme-launcher, and retcomm-readme-raid marker blocks are removed from README.md
- [x] #2 .github/raid-discord.png is deleted
- [x] #3 README.md still reads coherently as a short, accurate project description after the blocks are removed (replace with real content/links if anything in the removed blocks was actually load-bearing for a reader, e.g. a correct release link)
- [x] #4 A clean cmake configure and build succeeds (docs-only change, no screenshot required)
<!-- AC:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Removed the three retcomm marker blocks (metrics, launcher, raid) from README.md and deleted .github/raid-discord.png. Replaced the "Add a short pitch" placeholder with a one-line description. No replacement release links added: the removed badges pointed at RetroPortingToolKit/azure_dreams, and no releases or workflows exist on the real remote. Clean cmake configure and psx-runtime build succeed (required `git submodule update --init --recursive` for the nested psxrecomp submodules, which were uninitialized). Remaining stale README text (Scaffolded-with line, release CI paragraph, recomp-ui mention in Framework pins) left untouched as out of scope.
<!-- SECTION:FINAL_SUMMARY:END -->
