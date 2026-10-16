---
id: TASK-036
title: Evaluate PsyQ SDK signature matching for naming library functions
status: To Do
assignee: []
created_date: '2026-10-16 04:53'
labels: []
dependencies:
  - TASK-033
type: spike
ordinal: 39000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
`symbols.toml` already has several PsyQ SDK function names found by hand (e.g. PsyQ_CdIntToPos, PsyQ_LoadImage, several `_external_candidate`-suffixed guesses). Ghidra has function-signature matching (FID/FunctionID databases, or third-party PSX-specific signature sets like `ghidra_psx_ldr`) that can potentially confirm or extend these automatically against the Ghidra project TASK-033 set up.

This task is a spike: evaluate whether a usable PsyQ/PSX signature set exists, whether it can run against this project's import (BinaryLoader, MIPS:LE:32:default, no overlays yet), and how much it actually resolves versus the manually-identified set already in symbols.toml. Record findings and a recommendation; don't commit to wiring it in without confirming it's worth the setup cost.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A usable PsyQ/PSX Ghidra signature source (FID database, ghidra_psx_ldr, or equivalent) is identified, or the search concludes none exists for this SDK version/toolchain
- [ ] #2 The signature set (if found) is run against the TASK-033 project and the match results (count, confidence, overlap with symbols.toml's existing PsyQ entries) are recorded
- [ ] #3 A recommendation is given: adopt it as a regular step in task re:import, adopt it as a manual one-off, or skip it, with the reasoning
<!-- AC:END -->
