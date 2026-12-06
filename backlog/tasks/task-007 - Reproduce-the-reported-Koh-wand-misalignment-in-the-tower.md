---
id: TASK-007
title: Reproduce the reported Koh wand misalignment in the tower
status: To Do
assignee: []
created_date: '2026-12-05 19:14'
updated_date: '2026-12-06 00:45'
labels: []
dependencies: []
priority: low
ordinal: 7000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Original note (Claude, 2026-12-02): Cajado do Koh na torre pediu correcao de posicao, mas a recomposicao offline (corpo retail e HD + KohWandEquipment.json, idle/walk/ataque, 8 direcoes, replicando a matematica de KohSpriteView.PositionHand) nao mostra desalinhamento; nada foi alterado. Falta saber a pose (direcao, andando/correndo/atacando, modo Classic ou Reimagined) ou um print. Composicoes em ArtExperiments/CatBird/wand_*.png.
Blocked on: the pose (direction, walk/run/attack, Classic or Reimagined) or a screenshot from the reporter.
Source: HANDOFF.md (Open / blocked).
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 The reporter pose context (direction, walk/run/attack, Classic or Reimagined) or a screenshot is obtained
- [ ] #2 With that context the misalignment is reproduced with the offline recomposition covering all 8 directions and both art modes or proven not reproducible
- [ ] #3 If reproduced, the fix is implemented and verified; if not, the findings are recorded against the ArtExperiments/CatBird/wand compositions
<!-- AC:END -->
