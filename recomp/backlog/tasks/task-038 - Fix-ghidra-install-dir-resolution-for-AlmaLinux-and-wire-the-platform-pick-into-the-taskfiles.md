---
id: TASK-038
title: >-
  Fix ghidra install dir resolution for AlmaLinux and wire the platform pick
  into the taskfiles
status: Done
assignee: []
created_date: '2026-10-19 18:56'
updated_date: '2026-10-19 19:00'
labels: []
milestone: m-1
dependencies: []
references:
  - taskfiles/re.yml
  - scripts/ghidra_install_dir.py
  - taskfile.yml
documentation:
  - docs/development.md#ghidra
  - docs/mcp.md
  - >-
    backlog/tasks/task-035 -
    Connect-a-Ghidra-MCP-server-to-the-persistent-project.md
modified_files:
  - taskfiles/re.yml
  - taskfile.yml
  - scripts/ghidra_install_dir.py
priority: medium
type: task
ordinal: 41000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
TASK-018's re-scope needed the Ghidra install dir to resolve on AlmaLinux (ssh mf) as well as macOS. Investigation found three separate problems, all in taskfiles/re.yml + scripts/ghidra_install_dir.py.

FINDING 1 -- the /ghidra/libexec path does not exist on AlmaLinux. On macOS, Homebrew's ghidra formula installs the Ghidra tree under a libexec/ subdirectory: `/opt/homebrew/opt/ghidra/libexec` (formula line: `libexec.install (buildpath/"build/dist/ghidra_#{version}_PUBLIC").children`). AlmaLinux has no Homebrew, so Ghidra was installed from the upstream zip at `/home/lance/.local/opt/ghidra/ghidra_12.1.4_PUBLIC` -- the zip root IS the install dir, with no libexec/ level. Both contain `support/analyzeHeadless`, which is what actually matters, so the same GHIDRA_HEADLESS relative path works for both layouts. The existing scripts/ghidra_install_dir.py already models exactly this (Darwin -> Homebrew libexec, else -> the zip root), so the script's default was RIGHT; the taskfile wiring around it was not.

FINDING 2 -- mise is not on PATH in a noninteractive session. The taskfile sets `PATH: "$HOME/.local/share/mise/shims:{{.PATH}}"` (mise shims only). mise itself lives at ~/.local/bin/mise and has NO shim on either platform, so `mise exec --` (GHIDRA_RUN) fails in any noninteractive shell. The shims dir does provide java/uv/uvx/task/rg on both platforms, so mise just has to be invoked by absolute path or added to PATH.

FINDING 3 -- the sh: var CWD is the ROOT taskfile's directory, not the repo root, and the script path was relative to the wrong place. Verified: an `sh:` var in an INCLUDED taskfile runs with CWD = the root Taskfile's dir (repo root here) -- so `uv run scripts/ghidra_install_dir.py` DOES resolve from taskfiles/re.yml. The var resolves correctly on both platforms today (macOS -> /opt/homebrew/opt/ghidra/libexec, mf -> /home/lance/.local/opt/ghidra/ghidra_12.1.4_PUBLIC). However `task --summary` renders the var EMPTY (--summary does not evaluate dynamic vars), which makes it look broken when it is not -- worth noting so the next session does not re-debug it.

RESOLUTION. Keep scripts/ghidra_install_dir.py as the single source of truth for the install dir (it already has the Homebrew-vs-zip branch and the python-decouple .env/env override) but make the taskfile resolve it with an absolute path so it cannot depend on CWD, and make GHIDRA_RUN use mise by absolute path so it works noninteractively. Do NOT duplicate the platform branch in the taskfile -- the script owns it, and the taskfile should consume one name.

Also: GHIDRA_ROOT is Linux-only ($HOME/.local/opt/ghidra/ghidra_<ver>_PUBLIC) and is only used by the Linux zip-install branch of _install-ghidra, so it stays as-is; the macOS branch uses Homebrew and never reads it. The brew install path is also unpinned (brew install ghidra) while the Linux path is pinned to GHIDRA_VERSION/GHIDRA_BUILD/GHIDRA_SHA256 -- noted, not changed, since repinning Homebrew is out of scope here.

Verified on both platforms: task re:labels runs on mf; the install-dir var resolves to the right path on both; mise exec -- java works on mf once mise is on PATH.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 #1 The Ghidra install dir resolves to the correct per-platform path on both macOS (Homebrew libexec) and AlmaLinux (upstream zip root), with the platform branch owned in one place (scripts/ghidra_install_dir.py)
- [ ] #2 #2 taskfiles/re.yml invokes every mise-managed tool (mise, uv, uvx, java, rg) through `mise exec --` so the taskfile works in a noninteractive shell where mise is not on PATH
- [ ] #3 #3 Both taskfile.yml and taskfiles/re.yml validate against the Taskfile JSON schema (https://taskfile.dev/schema.json) via check-jsonschema
- [ ] #4 #4 Verified live on macOS and on AlmaLinux (ssh mf) in a clean env (env -i PATH=/usr/bin:/bin): vars resolve, re:test passes, and Ghidra's headless analyzer starts
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-10-19 IMPLEMENTED. Resolved the /ghidra/libexec question: there is no libexec on AlmaLinux -- that level exists only in Homebrew's ghidra formula (libexec.install (buildpath/"build/dist/ghidra_#{version}_PUBLIC").children). AlmaLinux runs the upstream zip, whose root IS the install dir: ~/.local/opt/ghidra/ghidra_12.1.4_PUBLIC. Both contain support/analyzeHeadless, which is what the taskfile actually needs, so one relative path serves both. scripts/ghidra_install_dir.py already encoded this branch correctly -- it was the wiring around it that was broken.

KEY DISCOVERY: `env: PATH` in a Taskfile is a NO-OP. Task gives the OS environment precedence over a taskfile's `env:` block (the TASK_X_ENV_PRECEDENCE experiment flips this, and is documented as breaking). Verified: an env: PATH of "/ZZZTOP:{{.PATH}}" was ignored at both taskfile and task level, while a non-PATH var (FOO) applied fine. The pre-existing `PATH: "$HOME/.local/share/mise/shims:{{.PATH}}"` in taskfile.yml therefore never did anything -- the repo just happened to work because interactive shells had mise's shims on PATH. Removed that line rather than leave a misleading one; the toolchain now comes from `mise exec --` instead, which is PATH-independent.

CHANGES. taskfiles/re.yml: added MISE var (resolves mise by absolute path ~/.local/bin/mise, since mise has NO shim on either platform) and MISE_EXEC = '{{.MISE}} exec --'. Routed GHIDRA_INSTALL_DIR, EXE_ARGS, GHIDRA_RUN, all uv/uvx calls, all 8 rg calls, and _install-java through it. GHIDRA_INSTALL_DIR and EXE_ARGS are now ROOT_DIR-anchored (uv run {{.ROOT_DIR}}/scripts/...) so they do not depend on the caller's cwd. taskfile.yml: removed the no-op env: PATH block, replaced with a comment explaining why (so a future session does not re-add it).

ALSO LEARNED: `task --summary` renders dynamic (sh:) vars as EMPTY -- it does not evaluate them -- so `task --summary re:disasm` shows GHIDRA_HEADLESS as /support/analyzeHeadless even when the var resolves correctly. Do not read that as a broken var; evaluate it by running the task or a probe task instead.

VERIFIED. Schema: check-jsonschema --schemafile https://taskfile.dev/schema.json taskfile.yml taskfiles/re.yml -> ok. Clean-env runs (env -i HOME=... PATH=/usr/bin:/bin) on macOS AND AlmaLinux: re:test passes (4 tests), all vars resolve to the right per-platform paths, and Ghidra's headless analyzer starts on mf (prints the Headless Analyzer usage banner under the pinned Temurin 21). Not done (out of scope): the macOS install branch is still unpinned (`brew install ghidra`) while the Linux branch is pinned to GHIDRA_VERSION/BUILD/SHA256; repinning Homebrew is a separate change. Also note task re:import/re:relabel on mf will build a SECOND persistent project (mf has no ghidra/projects yet) -- that is expected, not a bug.
<!-- SECTION:NOTES:END -->
