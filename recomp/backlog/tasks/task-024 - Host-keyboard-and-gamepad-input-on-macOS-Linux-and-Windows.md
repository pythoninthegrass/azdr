---
id: TASK-024
title: 'Host keyboard and gamepad input on macOS, Linux and Windows'
status: To Do
assignee: []
created_date: '2026-10-15 23:15'
labels: []
milestone: m-1
dependencies: []
priority: high
type: task
ordinal: 27000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Every input test to date (TASK-010's navigation sessions, TASK-017's clear_input experiment) used the debug server's set_input/press TCP commands to inject input directly, bypassing any real host input device entirely. No task has verified that a real keyboard or a real gamepad, on any of the three target OSes, actually controls the game. This is a basic requirement for \"playable\" that the current backlog has never addressed.

Verify real host input works end to end on macOS, Linux and Windows: default keyboard bindings, and at least one common gamepad (e.g. an Xbox or DualShock-class controller) via the runtime's SDL input layer. Confirm all the actions a full playthrough needs (movement, confirm/cancel, menu navigation, the equivalent of the PSX START/SELECT functions) are reachable with the default bindings, and that rebinding (if the runtime supports it) works.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Default keyboard bindings are verified to control the game (movement, confirm, cancel, menu navigation, pause/start-equivalent) on at least one of the three target OSes, with the others covered if hardware/VM access allows or explicitly flagged as not independently verified on this pass
- [ ] #2 A real gamepad is verified to control the game through the same action set, on at least one target OS
- [ ] #3 Any missing or non-functional default binding is filed as a defect with the specific action and platform
- [ ] #4 If the runtime exposes input rebinding, it is exercised and confirmed to take effect; if it does not, that is recorded as a gap rather than assumed
<!-- AC:END -->
