# TASK-039: Upstream reconciliation validation

## Local verification

- `python -m unittest tools.tests.test_watch_upstream tools.tests.test_release_assets`: 20 passed. Coverage includes unchanged and generated-only ranges, asset changes, rewritten history, retry deduplication, stale reruns, and raw issue fallback.
- Ruff lint and formatting passed for the helper and tests. Markdownlint passed for `docs/upstream-watch.md`.
- Actionlint passed for both workflows with only its unknown-permission diagnostic for GitHub's documented `copilot-requests` scope suppressed.
- A fresh temporary Git repository fetched upstream `main`; the scan classified `3a5b76ccb5a02508cc3c27b08934efc75bcc1bdd..d180f0f92e86dc3b3cfabb4bed3837766960a02b` as reviewable and included monster prefab changes. A separate Git repository fetched the same head by SHA and generated the reconciliation prompt.

## Hosted verification

- [Manual run 48131357362](https://github.com/pythoninthegrass/azdr/actions/runs/48131357362) succeeded on `main`. Detection, Copilot CLI authentication with `GITHUB_TOKEN`, and publishing each passed.
- [Review issue #9](https://github.com/pythoninthegrass/azdr/issues/9) contains the Copilot checklist and the expected batch marker. The same REST query used for retry recovery returned the bot-created issue.
- [Tracking issue #8](https://github.com/pythoninthegrass/azdr/issues/8) advanced to upstream `d180f0f92e86dc3b3cfabb4bed3837766960a02b`.
- GitHub reported Node.js 20 deprecation annotations for the v4 artifact actions and ran them on Node.js 24. Both artifact transfers succeeded.
