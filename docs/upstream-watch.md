# Upstream reconciliation

`watch-upstream.yml` checks `tecbravin/azure-dreams-reimagined:main` twice daily. It compares upstream commits with each other; AZDR's hard-fork history does not need to share a merge base. A batch is reviewable if it changes any tracked paths outside Unity's generated root directories. This includes asset files, `.meta` files, and bundle definitions.

## Setup

1. In AZDR, create a GitHub issue titled **Upstream watch checkpoint**. Put the following marker on its own line in the **body**, replacing `FULL_UPSTREAM_SHA` with the last upstream commit already reviewed. To watch future changes only, use the current upstream `main` SHA (`git ls-remote https://github.com/tecbravin/azure-dreams-reimagined.git refs/heads/main`).

   ```html
   <!-- azdr-upstream-sha: FULL_UPSTREAM_SHA -->
   ```

2. Create the `upstream-review` repository label and set the Actions repository **variable** `UPSTREAM_TRACKING_ISSUE` to the tracking issue's number.
3. After the workflows land on the default branch, manually run **Watch upstream** from the Actions tab. An unchanged checkpoint exits without calling Copilot. To exercise the full flow, seed with an earlier reviewed upstream commit that still has meaningful changes after it. The analysis uses the repository owner's Copilot seat via `GITHUB_TOKEN`; the publisher uses its own job token.

## Reviewing a batch

Use the issue's upstream comparison, commit subjects, changed paths, and Copilot checklist to decide what to port. Split confirmed ports into focused issues; use the [release asset bundle workflow](development.md#release-workflow) for assets. If Copilot fails, the issue still contains the raw evidence. The checkpoint records what CI has filed, so closing a review issue is independent of the next run. Keep the first line of each bot-created issue intact: the workflow uses that hidden marker to recover if it posts an issue but cannot update the checkpoint.

If upstream rewrites its history, the workflow opens a review issue and holds the checkpoint. Inspect the rewritten range and set the tracking issue's marker to an appropriate SHA on the new upstream history before running it again. Avoid editing the checkpoint while a run is publishing.
