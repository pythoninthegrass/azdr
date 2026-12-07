---
id: TASK-002
title: 'Trace native manual commands, costs and targets for monster traits'
status: To Do
assignee: []
created_date: '2026-12-05 19:14'
updated_date: '2026-12-07 00:29'
labels: []
dependencies: []
references:
  - docs/MonsterTraitsAndAbilities.md
priority: medium
ordinal: 2000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Original note (Codex, 2026-11-30): Auditoria traits/abilities concluida; comandos manuais faltantes e efeitos incertos listados em documentation/MonsterTraitsAndAbilities.md (Baloon/Dreamin/Golem/Killer/Saber/Snowman/Stealth/Tyrant/Weadog/Noise etc). Proximo: rastrear dispatch/custos/alvos nativos por especie antes de implementar. Noise Spell-proof vs MAGIC_BIND e Viper16384 precisam evidencia; eggs Nyuel/Battnel guia50 vs catalogo3 preservado.
Source: HANDOFF.md (Open / blocked).
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Native dispatch path, costs and target rules are traced for every species listed in docs/MonsterTraitsAndAbilities.md (Baloon, Dreamin, Golem, Killer, Saber, Snowman, Stealth, Tyrant, Weadog, Noise and the rest of the open list) with decomp file and function citations
- [x] #2 The Noise Spell-proof vs MAGIC_BIND question and the Viper16384 question are resolved with decomp evidence or marked unresolved with the exact evidence that would resolve them
- [x] #3 The Nyuel and Battnel egg guide50-vs-catalog3 discrepancy is resolved against the decomp tables
- [x] #4 docs/MonsterTraitsAndAbilities.md records a per-species status: confirmed native, missing in the remake, or uncertain
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-06: Native manual command table read from the retail menu image (DUNGEON.BIN menu-cache streams) and recorded in docs/MonsterTraitsAndAbilities.md ('Native manual commands, costs and targets'), with per-species name and hint, raw MP cost and source function, wild trigger and target rule, and remake status. 23 species have native commands; the remake is missing Blume, Manoeva, Barong, Picket, Viper, Naplass, Garuda and U-Boat Scout; Pulunpa has none. Manoeva, Naplass and Garuda costs are unresolved (evidence named). Noise Spell-proof is magic-bind resistance only; the Viper 0x4000 bit is a party-shared immunity to the Viper's attack-lowering hit; the Nyuel/Battnel egg value is +3 MP (catalog correct), the guide's 50 is the herb value, and all 57 catalog diet rows match the native entity_action_selectors table. No Unity code was changed.
<!-- SECTION:NOTES:END -->
