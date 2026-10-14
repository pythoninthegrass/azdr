---
id: TASK-006
title: 'Verify and close: boots to title screen under both BIOS backends'
status: To Do
assignee: []
created_date: '2026-10-14 18:27'
labels: []
milestone: m-0
dependencies:
  - TASK-002
  - TASK-003
references:
  - psxrecomp/CLAUDE.md
  - psxrecomp/docs/BIOS_SELECTION.md
priority: high
ordinal: 6000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Closing task for the Static Recompilation Bring-Up milestone. Once task-002's boot-display stall is fixed, confirm end-to-end that psx-runtime reaches the Konami/publisher logo and the Azure Dreams title screen -- not just that GP1 writes resume, per psxrecomp/CLAUDE.md Rule 5 (no partial milestones: 'the pixels appear on screen, or the phase is not done'). Verify under both linked BIOS backends (OpenBIOS default, and the retail SCPH1001 backend via game.toml [runtime] openbios = false or an explicit --bios flag), each captured with the TCP debug server's screenshot command, not a visual guess. Cross-check the reached state against psx-beetle (task-003) at the same point using tools/parity_diff.py / tools/devtrace_diff.py to confirm the recompiled runtime and the oracle agree up to that point, not merely that both show something on screen.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A debug-server screenshot taken under OpenBIOS shows the Konami logo or the Azure Dreams title screen (saved under this task's notes or backlog/docs for the record)
- [ ] #2 The same screenshot is captured under the SCPH1001 retail backend
- [ ] #3 tools/parity_diff.py (or devtrace_diff.py) against psx-beetle shows no unexplained divergence up to the title screen
- [ ] #4 Milestone 'Static Recompilation Bring-Up' acceptance criteria are all checked and the milestone is marked complete
<!-- AC:END -->
