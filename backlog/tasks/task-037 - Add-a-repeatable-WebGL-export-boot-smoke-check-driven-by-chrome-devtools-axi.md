---
id: TASK-037
title: Add a repeatable WebGL export boot smoke check driven by chrome-devtools-axi
status: To Do
assignee: []
created_date: '2026-12-07T17:26:00Z'
labels:
  - verification
  - webgl
  - tooling
dependencies: []
references:
  - docs/development.md
  - taskfile.yml
  - backlog/tasks/task-014.04 - Verify-the-web-build-config-and-PWA.md
  - backlog/tasks/task-012.03 - Verify-the-streamed-HD-art-pipeline.md
  - backlog/tasks/task-014.02 - Run-the-video-playback-pass.md
priority: medium
type: chore
ordinal: 48600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The WebGL validation recipe in docs/development.md ('Driving the WebGL build in a browser for validation') depends on a serve helper and a console-capturing debug.html that live outside the repository, so it cannot be repeated unattended. Bring both into the repo and add one script that boots a CLI-built export in chrome-devtools-axi and records pass/fail evidence from machine-readable signals only. This is the mechanical half of TASK-014.04 AC#3, TASK-012.03 AC#1/#2 and TASK-014.02; visual judgments stay with the owner.

Scope:
- tools/serve_unity_webgl.py: static server for a Build/WebGL-<TAG> directory on a caller-supplied port. It sends Content-Encoding: br for .br files with the right Content-Type for the underlying type, sets Cross-Origin-Opener-Policy: same-origin and Cross-Origin-Embedder-Policy: require-corp, and answers Range requests with 206 Partial Content.
- debug.html written beside index.html by the script (not committed inside Build/): installs console/error recording into page-level arrays before the loader runs, then boots the same loader.
- A smoke script (tools/webgl_smoke.py or a task target) that, given a TAG: starts the server on a throwaway port, opens debug.html through `npx -y chrome-devtools-axi` using its own CHROME_DEVTOOLS_AXI_SESSION and port, waits for boot (about a minute on a full export), reads the recorded console tail, lists network requests, takes one screenshot, then stops its own bridge and server. It never reloads a booted page.
- Evidence written to docs/validation/WebGLSmoke/<TAG>/ (console log, network summary, screenshot, result.json). result.json records the data.br status, the HdArt blob statuses, the count of console errors and warnings, and whether any 'unreachable' RuntimeError appeared.

Constraints: do not drive gameplay in Editor Play mode; input only through axi's built-in key press (no OS-level input, no hand-rolled KeyboardEvent on the canvas); do not edit verification or gating tooling to make the check pass. The export itself comes from `task build TAG=<TAG>` run beforehand with Unity Hub open; this task does not need to invoke it.

No comparable tool has landed in this repo yet, so a supervised first run is expected before any unattended run.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 tools/serve_unity_webgl.py serves an export with brotli Content-Encoding, COOP/COEP headers and 206 range responses, covered by a pytest that asserts all three against a temp directory
- [ ] #2 The smoke script boots a CLI-built export in chrome-devtools-axi, and exits non-zero when result.json shows an 'unreachable' RuntimeError, a non-200 data.br, or a non-2xx HdArt blob request
- [ ] #3 A run against a real export saves the console log, network summary, screenshot and result.json under docs/validation/WebGLSmoke/<TAG>/
- [ ] #4 The script stops its own axi bridge, headless Chrome and server on every exit path, verified with lsof on the throwaway port
- [ ] #5 docs/development.md replaces the 'helper lives outside the repository' note with the in-repo tool and its usage
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->
