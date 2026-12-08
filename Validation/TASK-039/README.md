# TASK-039: Upstream reconciliation validation

## Local verification

- `python -m unittest tools.tests.test_watch_upstream tools.tests.test_release_assets`: 20 passed. Coverage includes unchanged and generated-only ranges, asset changes, rewritten history, retry deduplication, stale reruns, and raw issue fallback.
- Ruff lint and formatting passed for the helper and tests. Markdownlint passed for `docs/upstream-watch.md`.
- Actionlint passed for both workflows with only its unknown-permission diagnostic for GitHub's documented `copilot-requests` scope suppressed.
- A fresh temporary Git repository fetched upstream `main`; the scan classified `3a5b76ccb5a02508cc3c27b08934efc75bcc1bdd..d180f0f92e86dc3b3cfabb4bed3837766960a02b` as reviewable and included monster prefab changes. A separate Git repository fetched the same head by SHA and generated the reconciliation prompt.

## Hosted verification

After the tracking issue and repository variable are configured and the workflows land on `main`, manually run **Watch upstream** for a range with changes. Confirm the review issue and checkpoint update, and whether GitHub authorizes the built-in token for Copilot. No live Copilot request or GitHub issue write was performed during local validation.
