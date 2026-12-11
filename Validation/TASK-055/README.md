# TASK-055: Upstream watch triage table validation

## Local verification

- `python -m unittest tools.tests.test_watch_upstream`: 39 passed. New coverage: path grouping, local presence including `meta-only`, the issue size budget, separate file and `.meta` counts, `BEGIN_REPORT` extraction and filtering, Portuguese detection and notes, the bilingual `T()` pair detector, Portuguese lines stripped from the diff excerpt, the prompt contract, and the `Not summarized` list.
- `ruff check` and `ruff format --check` passed for `tools/watch_upstream.py` and `tools/tests/test_watch_upstream.py`. Markdownlint passed for `docs/upstream-watch.md`.
- The tests were written first and run red before each change.
- The language heuristic was run against the real `d180f0f9..1f2d0266` range: 11 of 95 files with added lines flagged, and all four flagged `.cs` lines were Portuguese. It first missed `T($"...", $"...")`; a test and a regex fix covered that.

## Hosted verification

- [Run 48859652705](https://github.com/pythoninthegrass/azdr/actions/runs/48859652705) (manual dispatch on `main`) succeeded. The checkpoint was seeded to a batch that issue #13 already covered, so detection took the recover path, advanced the checkpoint, and skipped Copilot.
- [Run 48860101461](https://github.com/pythoninthegrass/azdr/actions/runs/48860101461) succeeded with detect, analyze (Copilot), and publish. It filed [issue #14](https://github.com/pythoninthegrass/azdr/issues/14) for `695da180..70b42df6`: 10 summary lines, one per changed script, in US English, with no narration or invented paths. The batch has 10 summary targets, so no script was left out. Issue #14 was closed as a test artifact that overlaps #13.
- [Issue #10](https://github.com/pythoninthegrass/azdr/issues/10) and [issue #13](https://github.com/pythoninthegrass/azdr/issues/13) were re-rendered with the final table layout. Their marker lines are unchanged.
- The tracking issue's checkpoint was seeded twice for these runs and ended at upstream `70b42df6fec1c02b504f37aa6bfb10d03fea6a9b`.

## Not verified

- The Copilot step ran once on a one-commit batch. A large batch that hits the 48 KB excerpt cap has not run in CI, so the `Not summarized` list is covered by unit tests only.
- `actionlint` is not installed here, so `copilot.yml` was only parsed with `yq`.
