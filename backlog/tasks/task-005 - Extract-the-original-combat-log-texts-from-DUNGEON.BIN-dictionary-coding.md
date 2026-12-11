---
id: TASK-005
title: Extract the original combat log texts from DUNGEON.BIN dictionary coding
status: To Do
assignee: []
created_date: '2026-12-05 19:14'
updated_date: '2026-12-06 00:45'
labels: []
dependencies: []
priority: low
ordinal: 5000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Original note: Original combat log texts — DUNGEON.BIN stores them with a dictionary text coding (around file 0xFB63E, symbols D_800E0D92..D_800E0DEA); the remake uses its own wording for evasion/critical lines.
Source: HANDOFF.md (Open / blocked).
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The dictionary text coding around 0xFB63E in DUNGEON.BIN (symbols D_800E0D92 through D_800E0DEA) is decoded and every original combat log string is extracted
- [ ] #2 The extraction method is documented so the decode is reproducible
- [ ] #3 Original strings are compared with the remake wording for evasion and critical lines and every difference is recorded
- [ ] #4 The extracted text is stored as a reference artifact under docs/ or docs/validation/
<!-- AC:END -->
