---
id: TASK-049
title: Make the EditMode test run always include the harness tests
status: Done
assignee: []
created_date: '2026-12-10T04:32:07Z'
updated_date: '2026-12-10T04:45:17Z'
labels:
  - harness
  - tooling
dependencies: []
references:
  - Taskfile.yml
  - docs/development.md
  - docs/validation/TASK-040.02/editmode-full-final.xml
  - >-
    backlog/tasks/task-048 -
    Make-the-harness-state-command-report-the-current-interior.md
priority: medium
type: bug
ordinal: 81600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The harness EditMode tests are compiled only when the AZDR_HARNESS scripting define is active, and `task test` uses whichever build profile is active in the local Editor state. After a release build (Web profile, no AZDR_HARNESS) that profile stays active, so `task test` silently runs about 332 tests instead of 544 or more, the 140 or so harness tests are missing, and the run exits green or with only baseline failures. Found during TASK-048: filtered runs executed 0 tests with exit code 0 and no warning, and the cause was only visible by comparing the suite count with the baseline (docs/validation/TASK-040.02/editmode-full-final.xml has 472). The Taskfile `test` summary and docs/development.md (Harness section, around the lines saying the default run includes the harness tests because the active profile defines AZDR_HARNESS) currently assume the profile is already right. The workaround used in TASK-048 was activating the Web-Dev profile with `unity run . -- -activeBuildProfile "Assets/Settings/Build Profiles/Web-Dev.asset"`, which changes only local, untracked Editor state.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 After a release `task build` has left the Web profile active, `task test` still runs the harness tests (the results XML contains the AzureDreams.Harness.Tests fixtures).
- [x] #2 When the harness tests cannot be included, `task test` fails with a clear message instead of reporting a smaller suite as a normal run.
- [x] #3 A run that executes zero tests fails instead of exiting 0.
- [x] #4 The Taskfile `test` summary and docs/development.md describe the real behavior, including how the profile is chosen.
- [x] #5 The mechanism does not leave tracked files modified and does not drive Editor Play mode.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Research (2026-12-09):
- Active profile lives in gitignored Library/EditorUserBuildSettings.asset (m_ActiveBuildProfile). `unity test` has no profile or define option (checked `unity test --help`).
- `unity run . -- -activeBuildProfile <asset>` works: probe run with Web-Dev took 8 s wall, log line "Build profile assigned via command line", no tracked files changed.
- `task build` and `task build:dev` pass `--profile` explicitly, so the profile switch cannot change what a build uses. The only thing the switch affects is which profile is active for the next `task test` or an owner-opened Editor.
- Scripts live in tools/ (python, run as `python tools/<name>.py`, see bump_submodule.py); pytest testpaths already include tools/tests.

Options:
(a) Taskfile step before `unity test` that activates Web-Dev via `unity run`. Fixes AC1 only; if activation silently fails the run is still short, so AC2 and AC3 are not covered. Cost: one extra Editor launch, about 8 s.
(b) Post-run guard script that reads the results XML and fails when total is 0 or no AzureDreams.Harness.Tests fixture is present. Covers AC2 and AC3 but a post-release-build `task test` would fail instead of working, so AC1 is not met on its own.
(c) Both. Recommended: (a) makes the run correct, (b) makes any remaining gap loud and covers zero-test filtered runs.

Plan for (c):
1. Reproduce (red): activate Web.asset via `unity run`, run `task test TAG=049-red`, confirm ~332 tests, no harness fixtures, no failure from the new check. Save XML under docs/validation/TASK-049/.
2. Write tools/tests/test_check_test_results.py first (zero total, harness absent, harness present with failures, filtered run that deliberately targets non-harness tests), confirm it fails, then write tools/check_test_results.py (stdlib only) to pass. Harness-presence check is skipped only when the user passes --filter that excludes the namespace? Decision to confirm: filtered runs also fail on zero tests, but the harness-presence check applies to full runs only (no --filter in CLI_ARGS).
3. Taskfile `test`: step 1 `unity run . --log-file ... -- -activeBuildProfile Web-Dev.asset`; step 2 `unity test ...`; step 3 run the guard on the XML. Preserve the unity test exit code so the guard runs even when baseline failures make it exit 2, and the task exit reflects the worst of the two. Update desc and summary (drop the stale 265, state 544+ and the profile switch).
4. Update docs/development.md lines ~3798 and ~3839 to describe the real behavior.
5. Verify green path (normal run, 544+ tests, failures equal the 13 baseline via name compare), zero-test filter fails, and the harness-missing path fails (simulate by running the guard against the saved 049-red XML).
6. Save evidence under docs/validation/TASK-049/, record final summary, finalize.
Open design questions for the owner: (1) option (c) vs (a) or (b) alone; (2) harness-presence check on full runs only; (3) leave Web-Dev active at the end (current state).
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Evidence in docs/validation/TASK-049/: editmode-049-red.xml (Web active, before the fix: 332 tests, 0 harness fixtures, exit 2 from baseline failures only), editmode-049-green.xml and task-test-green.out (started from Web active, after the fix: 544 tests, 250 Harness.Tests mentions, failures equal the 13 baseline, baseline-compare.out), editmode-049-zero.xml and task-test-zero.out (filter matching nothing: guard exit 1), editmode-049-filtered.xml (filtered 6-test run passes), task-test-harness-missing.out and editmode-049-sim.xml (task run with a scratch Taskfile copy whose activation step pointed at Web.asset: fails with the clear message, scratch file deleted), guard-on-red.out. Release build state was simulated by activating Web.asset with the same -activeBuildProfile mechanism, not by a 7-minute task build. No C# changed, so no WebGL build was run; DoD 1 no-new-warnings rests on that. DoD 3 (visual checks) does not apply and is left unchecked. Pre-existing and unrelated: tools/tests/test_verified_decode.py fails without the sibling azure-dreams-decomp checkout (fails identically with the change stashed). Active profile at finish: Web-Dev.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
task test now has three steps: unity run activates Assets/Settings/Build Profiles/Web-Dev.asset (about 10 s extra Editor launch, local untracked state only, task build is unaffected because it passes --profile), unity test runs with the original exit code preserved, then tools/check_test_results.py fails the task when the run executed zero tests or, for an unfiltered run, when no AzureDreams.Harness.Tests fixtures are in the results. A --filter run skips only the harness check. The Taskfile summary (stale 265 count removed) and the two docs/development.md passages describe this. Verified: reproduced the bug from Web (332 tests, no harness, no failure); after the fix the same start gives 544 tests with failures equal to the 13-item baseline; a no-match filter fails; a forced wrong profile fails with the clear message. Pytest for the guard: 6 tests. Not verified: a real 7-minute task build as the starting state (simulated via Web.asset activation), compiler warnings (no C# changed, none checked), DoD 3 not applicable.
<!-- SECTION:FINAL_SUMMARY:END -->
