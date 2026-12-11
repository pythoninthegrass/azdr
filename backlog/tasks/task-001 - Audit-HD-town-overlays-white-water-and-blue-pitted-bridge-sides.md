---
id: TASK-001
title: 'Audit HD town overlays: white water and blue pitted bridge sides'
status: To Do
assignee: []
created_date: '2026-12-05 19:14'
updated_date: '2026-12-06 00:45'
labels: []
dependencies: []
references:
  - docs/validation/CivicMinigameHD/town-bridges-planters-comparison.png
priority: medium
ordinal: 1000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Original note (Codex, 2026-12-01): Cidade HD anterior: captura full em docs/validation/CivicMinigameHD/town-bridges-planters-comparison.png mostra agua branca, laterais azuis/buracos em pontes. Diagnostico town-task-patches-final.png recomposto com apenas 14 atlases/17 patches novos elimina esses defeitos; origem sao pixels HD anteriores fora dos patches desta tarefa. Nao confundir com orientacao dos 15 blobs novos, todos GPU-validados.
Next step: auditar regioes UV restantes de page8 e agua nos overlays antigos; manter novos patches.
Source: HANDOFF.md (Open / blocked).
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Every remaining UV region of page8 and the water regions in the old HD town overlays is audited and each defect region is classified fixed, still broken, or out of scope with evidence
- [ ] #2 The 14-atlas/17-patch set from town-task-patches-final.png stays intact and GPU-validated after the fix
- [ ] #3 The white water and blue pitted bridge sides are resolved or a root-cause note with a reproduction capture is recorded
- [ ] #4 A full-frame comparison capture is saved under docs/validation/CivicMinigameHD next to town-bridges-planters-comparison.png
<!-- AC:END -->
