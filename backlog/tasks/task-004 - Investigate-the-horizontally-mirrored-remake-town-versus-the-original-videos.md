---
id: TASK-004
title: Investigate the horizontally mirrored remake town versus the original videos
status: To Do
assignee: []
created_date: '2026-12-05 19:14'
updated_date: '2026-12-06 00:45'
labels: []
dependencies: []
priority: low
ordinal: 4000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Original note (Claude, 2026-12-01): A cidade do remake aparece espelhada na horizontal em relação aos vídeos originais (no original o bar e o porquinho ficam à direita do restaurante; na câmera yaw 180 ficam à esquerda). Não alterado.
Source: HANDOFF.md (Open / blocked).
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The mirroring is confirmed or refuted against original video frames showing the bar and the pig relative to the restaurant, with side-by-side evidence
- [ ] #2 If confirmed, the root cause is identified (camera yaw, layout data or art) and the fix plan respects docs/TownOriginalObjectPlacements.md
- [ ] #3 No layout change is committed without an explicit owner decision on the intended orientation
<!-- AC:END -->
