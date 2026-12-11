# Runtime and UI

Reference for the runtime window design system, the Settings and inventory screens, WebGL player and Cloudflare packaging settings, package/asset compatibility repairs, and the latest full test results. Read it before changing any menu layout, the web build configuration, or the embedded Unity packages.

## Window design system

All game menus use the existing IMGUI window renderer. `WindowDesignSystem` is the shared contract; do not add per-scene fonts, background colors or opacity overrides.

| Element | Rule |
| --- | --- |
| Font | `Resources/UI/WindowFont` (Liberation Sans), shared by both art modes and all scenes |
| Text | White in every interaction state; semantic item/status colors remain explicit |
| Background | RGB 0.025 / 0.027 / 0.12, alpha 0.74 |
| Frame | Original game frame through `DrawDialogueFrame`, with the same background in the fallback |
| Padding / gap | 12 / 8 logical UI units, before the existing screen scaling |
| Page corner | Same 16-unit icon at bottom right; speaker windows and small HUD badges are excluded |
| Footer | Reserve 24 units when laying out content above the page corner |
| Speaker | `DrawSpeakerWindow`: separate measured window above the dialogue, left aligned, 8-unit gap; narration has no name |
| Long text | Measure font metrics; fit single-line labels to their rectangles and scroll long dialogue rather than clipping it |

Helpers:

- `DrawHudPanel` / `DrawDialogueFrame`: windows.
- `BeginHudMenu`: automatic content padding and footer.
- `DrawInventoryButton`: measured action labels.
- `DrawDialogueText`: scrollable dialogue.
- `DrawContinuePrompt`: click-to-advance on the common page indicator. Decorative page corners do not introduce an input action, and inventory pagination keeps its own next-page action in the same position.

Rules:

- Do not put speaker names inside the body or place dialogue choices outside the main dialogue window.
- Keep larger menu panels tall enough for their rows; fitting is a safeguard for localized labels, not a substitute for layout space.
- When adding a fixed-position panel, reserve `Content(panel, footer: true)` before filling it.

`WindowDesignSystemTests` covers footer separation, speaker placement, font availability, opacity and text states. After changing an individual screen's layout, validate it in Play Mode, including long text and large inventory values.

## Settings screen and controls

- Settings has a vertical scrollbar, including the controls and graphics-effects lists. Keyboard selection follows the scroll in the main panel.
- The titles Settings, Control Mapping and Graphics Effects are centered.
- Style and auto-run descriptions appear as tooltips. The auto-run label and button share one line.
- Sliders reserve 76 units for the percentage so it never wraps.
- In Control Mapping, binding buttons are 162.5 wide (was 125) and 31.2 tall (base 24 x 1.3). The Restore and Back buttons keep their previous size.

### Cancel binding

Back/Cancel/Close labels use `WithCancelHint`, which reads `GetBindingDisplayString` for the Cancel action. Q remains the default. The action is listed in Control Mapping as "Back / cancel / skip", with a persisted preference and restore-defaults support. The start menu, Settings, house screens and checkpoints query the Cancel action instead of checking Q directly. Q is no longer reserved, but duplicate-key prevention still applies. Controller buttons no longer contain hardcoded `[Esc]` or `[Q]`.

### Default key bindings

| Action | Key |
| --- | --- |
| Inventory | I |
| Settings | O (still reserved for Settings) |
| Turn without walking | C |
| Map | M |
| Rotate camera left / right | K / L |
| Stand up | X |
| Familiar follow/wait command | J (moved from K to avoid the camera conflict) |

The main scene and script default values carry these bindings; existing personal preferences stay valid.

## Inventory layout

- The item, status and description panel group is centered horizontally and vertically.
- Columns grew from 228 to 299 units on the 640-wide logical screen, up to 445 on wide screens.
- Main height is up to 300, adjusting to the familiar strip without leaving the screen.
- The description panel is 112 units tall and holds up to four lines. Talents live in the description area, not in an extra window outside the group.
- Names, headers, numeric fields and buttons use font fitting without automatic wrapping. Descriptive text has its own wrapping style capped at four lines.
- The Sort option has reserved space so it does not cover the title. Item rows grew with panel height.

Validation: runtime compile plus an isolated Unity test at logical widths 640, 854 and 1066, with zero to five familiars and the familiar page. It checked centering, no overlap or off-screen clipping, the larger dimensions, and fitting of long names with the real OpenDyslexic font (receipt: `docs/validation/NpcRestaurant/InventoryLayout-passed.txt`). The full interface was not captured visually in that run, so a screenshot pass is still open.

## WebGL player settings

Required in `ProjectSettings/ProjectSettings.asset`:

- `m_ColorSpace: 0` (Gamma, for WebGL compatibility)
- `m_GraphicsJobs: 0` (disabled for WebGL)
- `m_MTRendering: 1` (enabled)

| Area | Setting |
| --- | --- |
| Template | Default (not Minimal) |
| Data Caching | Enabled |
| Threads (Unity 6) | Enabled |
| Memory Size | 512 MB |
| Compression | Gzip (not Brotli, for compatibility) |
| Name Files As Hashes | Disabled (Cloudflare Pages) |
| Development Build | Disabled for release |
| Quality | Default Medium; Very Low for low-end devices; High for desktop browsers |

To apply: Edit > Project Settings > Player > WebGL, set Memory Size to 512, enable Data Caching and Threads, set Compression to Gzip.

### Cloudflare Pages packaging

In Unity, select the Web profile under File > Build Profiles, then choose Azure Dreams > Build for Cloudflare. The command builds and packages the game, then opens the new folder under `Builds/Cloudflare`. It requires Python 3.11 or newer on PATH.

To package an existing build, use the Default template with Gzip compression, decompression fallback disabled, and unhashed filenames:

```bash
python tools/package_webgl.py Build Build-Cloudflare
```

- Use a new destination directory on each run, and publish it as the site root.
- The service worker requires HTTPS or localhost and a browser with gzip `DecompressionStream` support.
- The generated `_headers` file supplies response types and encodings for the Unity runtime files.
- The package leaves extracted diagnostic files out of the site and checks the 25 MiB per-file limit.

## Asset and Timeline compatibility repair

Baseline: Unity 6000.5.6f1, Timeline 1.8.7.

- **Timeline:** `AnimatorBindingCache` used `GetInstanceID`, which this Editor rejects as CS0619. The official registry's Timeline 1.8.13 uses `GetObjectId` with a `UNITY_6000_3_OR_NEWER` branch to `GetEntityId`. The unmodified official package is embedded under `Packages/com.unity.timeline` (Package Manager resolves it as embedded). `Library/PackageCache` was not edited and the manifest pin was preserved.
- **Quarantined PNGs:** six `.png` files actually contained serialized Sprite YAML. They were restored from `verified_decode/sprites/quarantine` with their `.meta` GUIDs preserved (backups in `Temp/AssetRepairBackup`).
- **Builders:** the split-spritesheet builder saves generated Sprite assets with `.asset` extensions, never over `.png`. Quarantined builders use persistent imported Sprite subassets instead of unsaved in-memory sprites. The targeted postprocessor imports quarantine PNGs as single point-filtered sprites.
- **Shader and CLUT:** `KohColorKey.shader` uses consistent LF line endings. The CLUT generator names new assets `clut_words`; the Editor renamed 51 existing Texture2D objects.
- **Result:** `Logs/AssetRepairValidation.json` confirms all 40 quarantine PNGs load as sprites and the rename completed. The open Editor recompiled and logged `ASSET_REPAIR_OK`. Earlier errors in the retained log are historical.

Full-suite validation runs in a copy at `docs/validation/AssetAndTests_20261104` (Assets, Packages, ProjectSettings) on Unity 6000.5.6f1, which preserves the user's open Editor and unsaved scene. Reports go to the principal project's `Logs/CurrentFullEditMode.xml` and `Logs/CurrentFullPlayMode.xml`.

## Unity Pipeline disconnect fix

Unity Pipeline 1.0.1 (the version the registry search returned) is embedded in `Packages/com.unity.pipeline` so the fix persists without editing `Library/PackageCache`.

- **Cause:** `HandleCommandsRequest` logged a disposed response as an internal error, then wrote a 500 to the same disposed response, causing a second error in `ProcessRequest`.
- **Fix:** `SendCommandCatalogResponse` now contains only the response-write transport guard. `ObjectDisposedException`, `HttpListenerException` and `IOException` while writing a command catalog count as disconnected clients. Catalog construction errors still log and use the existing safe `SendErrorResponse` helper.

### Dialogue choice crash

A separate game error: `DrawStoryChoices` can synchronously close the pool changing room, which clears `_dialogueLine`, and `DrawMessageWindow` then dereferenced its `Length` after the callback. Continuation visibility is now calculated from the current page before any choice buttons are drawn.

### Regression tests

- `PipelineDisconnectedResponseTests`: an already-closed real localhost response and a healthy 200 JSON response.
- `DialogueChoiceCloseRegressionTests`: clicks the actual changing-room choice via IMGUI and verifies the text is cleared without the draw method throwing.

Both passed (2/2) in the main Unity 6000.6.7f1 Editor, so the project has moved from 6000.5.6f1 to 6000.6.7f1 since the repair and verification runs above.

## Current test verification

Latest complete run (2026-11-04): Unity 6000.5.6f1, D3D11, an isolated project copied from current Assets, Packages and ProjectSettings.

| Report | Result |
| --- | --- |
| `Logs/CurrentFullEditModeFinal.xml` | 187 passed, 0 failed, 0 skipped |
| `Logs/CurrentFullPlayModeFinal.xml` | 177 passed, 0 failed, 0 skipped |

`Logs/CurrentTestSummary.json` records the counts and source/copy equivalence. These reports supersede earlier partial or failing ones. They verify the existing test scope only, not completion of the original-game Town port.

Fixes made to reach green (the first complete PlayMode run had 56 failures):

- Old reflection helpers referenced singleton creature fields after the controller moved to `List<CreatureState>`. Five fixtures now inspect and position the first list member explicitly, with value-type writeback. Isolation helpers remove all creatures when enemy effects are outside a test's scope. Lifecycle, health, targeting, movement and shared turn timing assertions were preserved.
- The gate test asserts that interaction does not instantly enter the tower, then waits up to 20 frames for the existing 16-update opening ramp.
- A pickup fixture saves, clears and restores its own persistent potion-cache flag.
- The defeated-enemy assertion checks removal from the active collection instead of reading a member of an empty list.
- Production defect: `TryTowerAttack` found a pre-turn target but `TryTowerAction(Wait)` reset `_pendingCreatureTarget` to -1. The explicit attack now restores the selected creature index after preparing the shared turn, so `TickTurnPresentation` applies the committed damage. The cardinal, diagonal, keyboard-aim and snapshot tests pass.
- The WebGL availability test calls `BuildPipeline.IsBuildTargetSupported` instead of switching the active platform mid-suite; the switch had forced a full reimport and altered the environment of unrelated tests.

No failing tests were ignored or disabled. Re-run the full suites after the 6000.6.7f1 move if a fresh baseline is needed. The repairs above are described in the Asset and Timeline compatibility repair section.
