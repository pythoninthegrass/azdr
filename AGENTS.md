# AGENTS.md

## Mandatory before every task

Read this `AGENTS.md` before investigating or changing the project, including after resuming or compacting context. Open work lives in the Backlog.md project in `backlog/` (`backlog task list`, `backlog task create`).

## Where things are

| Need | File |
|---|---|
| Full rules, workspace map, and the history of every system (why it is the way it is) | `docs/development.md` (long: search it, don't read it all) |
| Which script owns a feature | Search by symbol or filename in `Assets/Scripts/` and `tools/` |
| Open tasks and work in progress | Backlog.md project in `backlog/` (CLI: `backlog task list`, `backlog task create`) |
| Topic notes (tower, town residents, render, WebGL...) | `docs/*.md` |
| Publishing a release and restoring its Unity asset bundle | [Release workflow](docs/development.md#release-workflow) |
| Unity won't compile or `task test` exits 1 with `CS0246` (missing `AzureDreams.Core.dll`), or `.meta` files got deleted | `docs/development.md` ([Missing AzureDreams.Core.dll](docs/development.md#missing-azuredreamscoredll)); run `task bundle:restore` before opening Unity |
| Driving a WebGL build in a real browser (chrome-devtools-axi: boot checks, session cleanup) | `docs/development.md` (search "Driving the WebGL build in a browser") |
| Driving the running game from an agent (Web-Dev build, `azdr-harness` MCP server, command catalog, walkthrough oracle) | [Dev harness operator guide](docs/development.md#dev-harness-operator-guide) |
| Adding or changing a familiar manual command (which methods, the Viper Bite pattern, native costs and targets) | `docs/Monsters-Familiars.md` ("Species actions and native manual commands" and "Where the familiar manual commands live in the remake") |
| HD monster art and its color variants (enemy/fire/water/wind from ONE sheet) | `docs/Monsters-Familiars.md` |

## Golden rules (short version of `docs/development.md`)

- Unity 6000.6.7f1 project (URP, target WebGL). Remake of the PS1 game Azure Dreams (NTSC-U `SLUS_006.14`).
- **"Original" means extracted from the source**, never invented. Look in this order: `../azure-dreams-decomp/`
  (C decompilation; remote https://github.com/thingstuffs/azure-dreams-decomp, see docs/Decomp-and-Rendering.md),
  `.tools/extracted_assets/`, the retail disc containers in `.tools/disc/`, then
  `.tools/community/` (provisional). If there is no evidence, say so and mark the guess as an inference.
- **Classic vs Reimagined:** originals live at the normal path; redesigned art uses the same relative path under a
  `Reimagined/` folder and is loaded with `AssetMode.Load` (never `Resources.Load` at runtime). Graphics extras are Reimagined-only.
- `TowerGameController` is a `partial` class split into `TowerGameController.<Feature>.cs`: add a new partial file
  for a new feature instead of growing an existing one.
- Never move or rename an asset in `Assets/` without its `.meta`. Back up a file before a risky edit in `~/edits/orig/`.
- Do not drive gameplay in Play mode on the owner's machine: it writes the owner's saves (PlayerPrefs).
- Harness sessions run only against a `task build:dev` export in the harness's own headless Chrome profile (never Play mode, never the owner's browser profile); never ship a `WebGL-dev-*` export, since only the Web-Dev profile defines `AZDR_HARNESS`.
- Compile check: `unity recompile --project-path <project> --format json` (Unity CLI), or open the Editor. It needs a
  running Editor, and Unity Hub must be open for the license check and for builds (`open -a "Unity Hub"` on macOS):
  see "Compile check and builds with the Unity CLI" in `docs/development.md`.

<!-- BACKLOG.MD MCP GUIDELINES START -->

<CRITICAL_INSTRUCTION>

## BACKLOG WORKFLOW INSTRUCTIONS

This project uses Backlog.md MCP for all task and project management activities.

**CRITICAL GUIDANCE**

- If your client supports MCP resources, read `backlog://workflow/overview` to understand when and how to use Backlog for this project.
- If your client only supports tools or the above request fails, call `backlog.get_backlog_instructions()` to load the tool-oriented overview. Use the `instruction` selector when you need `task-creation`, `task-execution`, or `task-finalization`.

- **First time working here?** Read the overview resource IMMEDIATELY to learn the workflow
- **Already familiar?** You should have the overview cached ("## Backlog.md Overview (MCP)")
- **When to read it**: BEFORE creating tasks, or when you're unsure whether to track work

These guides cover:
- Decision framework for when to create tasks
- Search-first workflow to avoid duplicates
- Links to detailed guides for task creation, execution, and finalization
- MCP tools reference

You MUST read the overview resource to understand the complete workflow. The information is NOT summarized here.

</CRITICAL_INSTRUCTION>

<!-- BACKLOG.MD MCP GUIDELINES END -->
