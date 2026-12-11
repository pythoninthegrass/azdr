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

Use the issue's upstream comparison, commit subjects, triage table, and Copilot change summaries to decide what to port. Split confirmed ports into focused issues; use the [release asset bundle workflow](development.md#release-workflow) for assets. If Copilot fails, the issue still contains the raw evidence.

## What the issue contains

- **Triage table:** built by `tools/watch_upstream.py` with no model involved. Every changed path is grouped by area and checked against AZDR's tracked files at publish time. Files and `.meta` files are counted and listed separately, and the presence and Portuguese counts cover files only. `present` only means the same path exists in AZDR, not that the content matches. `meta-only` means AZDR tracks the `.meta` but not the payload, because `/Assets/**/*.png` is gitignored and assets ship in the release bundle. `Upstream housekeeping` (`Assets/_Recovery/`, `Documentation/`, `Tools/`, `CLAUDE.md`, `HANDOFF.md`) is usually not applicable. The table is capped to fit the issue size limit; the `upstream-batch` artifact holds the full path list.
- **Language notes:** AZDR is English-only (TASK-046), so the Notes column flags what would undo that work. `Portuguese only` and `Portuguese in N of M added lines` come from a word-list heuristic over added diff lines (two Portuguese stopwords, two accented words, or one of each). `uses removed bilingual API` marks added lines that call `T("en", "pt")` pairs or mention `GameLanguage`, `.Portuguese`, or `ptBr`. Port the logic, take the English string, and drop the Portuguese half. Treat `Portuguese only` changes (upstream docs, handoff notes, comments) as not applicable. The heuristic has no model in it and can miss short or mixed lines, so skim flagged files before discarding them.
- **Copilot change summaries:** Copilot sees only the commit subjects, the changed script list, and a diff excerpt of `*.cs` files (48 KB cap, `Assets/_Recovery/` excluded, Portuguese lines removed before it sees them). It prints one line per script between `BEGIN_REPORT` and `END_REPORT` describing what the diff changes. The publisher keeps only the last block and only lines of the form ``- `<path>`: <sentence>`` whose path is in the batch, caps each sentence at 300 characters, and drops everything else, including summaries that are not US English, so narration, checklists, and invented paths never reach the issue. Scripts the report skipped are listed under `Not summarized`, so a short report is not mistaken for a complete one. A run with no valid lines publishes "No Copilot report was available". The summaries describe the diff; they make no port decisions and are not checked against AZDR.

The checkpoint records what CI has filed, so closing a review issue is independent of the next run. Keep the first line of each bot-created issue intact: the workflow uses that hidden marker to recover if it posts an issue but cannot update the checkpoint.

If upstream rewrites its history, the workflow opens a review issue and holds the checkpoint. Inspect the rewritten range and set the tracking issue's marker to an appropriate SHA on the new upstream history before running it again. Avoid editing the checkpoint while a run is publishing.
