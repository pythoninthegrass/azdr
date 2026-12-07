---
id: TASK-006
title: Revisit unconfirmed monster special values against the decomp
status: To Do
assignee: []
created_date: '2026-12-05 19:14'
updated_date: '2026-12-07 00:24'
labels: []
dependencies: []
priority: low
ordinal: 6000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Original note (Claude, 2026-12-01): UNCONFIRMED in the decomp (provisional by owner decision): invisibility duration (until attack/damage), berserk x1.3, psyched-up x1.5, rocket punch power formula/no projectile art, Killer forced-crit not ported; Picket has no manual command (confirmed absent). Revisit if the overlays reveal real values.
Source: HANDOFF.md (Open / blocked).
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Invisibility duration, berserk x1.3, psyched-up x1.5, the rocket punch power formula and the Killer forced crit are each re-checked against the decomp with file and function citations
- [x] #2 Each value is confirmed, corrected or marked provisional with the specific evidence that would resolve it
- [x] #3 The absence of a Picket manual command stays documented as confirmed absent unless the decomp shows otherwise
- [x] #4 Resolutions are recorded in docs/MonsterTraitsAndAbilities.md or the doc that owns each value
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-06: Re-read against the decomp and recorded in docs/MonsterTraitsAndAbilities.md (section 'Unconfirmed special values re-checked'). Berserk x1.3 and psyched-up x1.5 are not in the C (removed as unsupported); Killer forced crit corrected to a raised crit chance (Luck 0xFF, 4/128, 100% with Anger, crit = x1.5); Golem rocket punch uses the shared damage resolver (no punch-specific formula); Stealth invisibility has no timer (ends on the spell action or floor flag 4; plain attacks keep it), damage-reveal unresolved with the needed evidence named; Picket DOES have two native manual commands (menu table rows, actions 9 and 10), so the 'confirmed absent' note was wrong. The menu text bank was decoded from DUNGEON.BIN 0x4A3014 and checked against config/decoded/menu_cache.json. No Unity code was changed: the remake still implements the provisional values owner-approved on 2026-12-01 and needs a follow-up decision.
<!-- SECTION:NOTES:END -->
