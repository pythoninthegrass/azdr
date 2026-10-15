---
id: TASK-022
title: 'Release BIOS parity: repeat gameplay verification on bundled OpenBIOS'
status: To Do
assignee: []
created_date: '2026-10-15 23:15'
labels: []
milestone: m-1
dependencies:
  - TASK-018
priority: medium
type: task
ordinal: 25000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Per README.md, releases run on the bundled MIT OpenBIOS (no retail BIOS dump is redistributed). However every gameplay session recorded in this backlog's history (TASK-010's seven sessions, and all navigation/overlay work) ran under SCPH1001 with PSX_BIOS_HLE=0, not OpenBIOS. m-0's milestone closure verified boot-to-title under both backends, but nothing past the title screen has been checked on the BIOS that ships in releases.

Using the reachable-state anchors (T-A), repeat the anchor route under OpenBIOS and confirm the game progresses identically (or document any BIOS-dependent divergence) through street, tower floor 1, the mid-tower floor, and the first boss.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Each of T-A's anchors (street, tower floor 1 post-Kewne, mid-tower floor, first boss) is reached under OpenBIOS using the same script/route as the SCPH1001 runs, with a screenshot at each
- [ ] #2 Any divergence from the SCPH1001 behavior at each anchor is identified and attributed (BIOS HLE difference, timing difference, or a defect), or the task states none was found
- [ ] #3 If a defect is found that is specific to one BIOS backend, it is filed as its own task rather than fixed inline here
<!-- AC:END -->
