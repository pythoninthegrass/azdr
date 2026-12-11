---
id: TASK-019
title: Generate the full Kewne HD sheets
status: To Do
assignee: []
created_date: '2026-12-06 00:46'
updated_date: '2026-12-06 00:46'
labels:
  - art
  - hd-art
dependencies: []
references:
  - ArtExperiments/KewneHDBase/README-GPT.md
  - tools/kewne_hd_base.py
  - HANDOFF.md
priority: medium
ordinal: 19000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The [open] how-to in HANDOFF.md: generate the full Kewne HD sheets with the GPT procedure in ArtExperiments/KewneHDBase/README-GPT.md (attach smooth-sheet-x8 plus parts/parts-sheet-x8 plus outline-sheet-x8 from the sheet's folder; one view row and one frame/small strip at a time; locomotion frame 0 first, reuse as reference; 512 px cells; mirror-safe, no text), then validate with python tools/kewne_hd_base.py check <png> --sheet locomotion|actions --snap <out.png> (target IoU >= 0.80). The installed Kewne HD (KewneSpriteHD/FullSheet-v2-aligned) stays untouched until the new sheets pass.
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The README-GPT.md procedure is executed for the locomotion and actions sheets
- [ ] #2 python tools/kewne_hd_base.py check passes with IoU at least 0.80 per sheet
- [ ] #3 Results are recorded under ArtExperiments/KewneHDBase and the installed FullSheet-v2-aligned art is untouched until the new sheets pass
<!-- AC:END -->
