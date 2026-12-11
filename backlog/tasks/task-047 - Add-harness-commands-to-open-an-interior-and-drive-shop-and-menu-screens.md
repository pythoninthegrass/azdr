---
id: TASK-047
title: Add harness commands to open an interior and drive shop and menu screens
status: Done
assignee: []
created_date: '2026-12-09T20:21:46Z'
updated_date: '2026-12-09T22:51:20Z'
labels:
  - harness
dependencies: []
references:
  - Assets/AzureDreams/Scripts/TowerGameController.Interiors.cs
  - Assets/AzureDreams/Harness/TowerCommands.cs
  - Assets/Tests/Harness/FakeHarnessGame.cs
  - docs/development.md
priority: low
type: enhancement
ordinal: 79600
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The dev harness cannot reach any interior or shop menu. teleport moves within the current scene by cell, LoadInterior(id) in TowerGameController.Interiors.cs is a private coroutine, and the F2 interior list needs a mouse click that no harness command provides. TASK-046.01 therefore could not visually check the monster shop, general store, Weedy book, home goods, restaurant, gift dialogue or inventory item text in a WebGL export (only the F2 interior labels were captured).

Proposed shape, to confirm while planning: an enter_interior {id} command (new IHarnessGame member, FakeHarnessGame stub, implementation beside LoadInterior in TowerGameController.Harness.cs, command registration and tests), then teleport to the counter cell plus the existing key command to open each shop page. Check whether the inventory screen, the restaurant and the heroine gift dialogue can be reached the same way, or need further commands such as give for held items.

Context: TASK-038 built the harness (AZDR_HARNESS define, Web-Dev profile, MCP server). Never ship the commands in the release profile.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 enter_interior {id} loads the named interior scene in a Web-Dev export and refuses an unknown id with a clear error.
- [x] #2 Through the MCP, a documented sequence of commands opens the monster shop, general store, Weedy book and Koh home goods screens and a screenshot is saved for each.
- [x] #3 The inventory item text, the restaurant dish description and a heroine gift response can be reached through the MCP, or the task records which one cannot and why.
- [x] #4 EditMode tests cover the new command, the FakeHarnessGame stub is updated, and the release Web profile contains no harness code.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [x] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [x] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [x] #4 Evidence such as screenshots logs and captures is saved under docs/validation for the task
- [x] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
Research (2026-12-09, rg/ast-grep on main d75da2d7)
- Shop and book menus are keyboard driven, not IMGUI clicks: HandleMonsterShopInput, HandleGeneralStoreInput, HandleWeedyBookInput and HandleKohHomeInput read the Interact (E), Cancel (Q) and arrow InputActions, which the existing key command reaches via Keyboard.current. The F2 interior list (DrawInteriorMenu) is the only click-only screen, and enter_interior replaces it.
- key note: Enter does not map to Interact; use E (interact) and Q (cancel).
- LoadInterior is private but IHarnessGame is implemented in the same partial class (TowerGameController.Harness.cs), so no visibility change is needed. enter_interior wraps it with StartCoroutine.
- teleport position works in interiors (Area stays Town); needs TownPositionOpen.
- Monster shop counter: MasterCounter (16,12), TryMonsterShopCounter via E within 1.2 of the cell. General store counter, Weedy and Koh home goods cells are not yet known; find them in-game with the coordinates command in the one build.
- Save data: no PlayerPrefs or persist calls found in LoadInterior, AdoptInterior (to line 330) or RevealAfterDoor; the WebGL PlayerPrefs live in the throwaway browser profile anyway (docs/development.md safety rules). Re-check the remainder of AdoptInterior during implementation.
- Weedy book and Koh home goods need a Koh house interior (HouseIndex >= 0: Interior_01..03_koh_house_N); Weedy book opens through Weedy dialogue (WeedyBookOffer -> StoryAsk -> OpenWeedyBook), home goods through TryExamineHomeGoods facing a furnishing.
- Restaurant dish: Interior_0e_restaurant, talk to Patty, BeginRestaurantMeal (not yet traced to its menu trigger).
- Inventory item text and heroine gift: give/take are tower-only (HarnessTowerGuard), and TryHeldHeroineGift needs _carriedItem (a held item in town). Neither is reachable with enter_interior + teleport + key alone. Needs a design decision (see open questions).

Plan
1. Failing tests first (TowerCommandsTests): enter_interior with id registers, calls IHarnessGame.EnterInterior, returns {requested, pollState}; missing id arg errors; game refusal surfaces as an error. Add a no-op EnterInterior stub to IHarnessGame and FakeHarnessGame so the tests compile, confirm they fail on behavior.
2. Pure rule in HarnessRules/HarnessInteriorRules (testable in EditMode): resolve the id against the interior scene names (exact, then unique prefix, via HarnessRules.ResolveName) and refuse unknown ids with the candidate list. Test: unknown, ambiguous, exact, prefix.
3. IHarnessGame.EnterInterior(string id, out string resolved) in IHarnessGame.cs; implementation in TowerGameController.Harness.cs: refuse unless Area.Town with a player and no title/prologue, refuse when _changingInterior, _heldTownPot, _carriedItem or the interior is already loaded (mirroring LoadInterior's silent early return so the harness gives a reason), enumerate scene ids from SceneUtility build settings under Assets/AzureDreams/Scenes/Interiors/, then StartCoroutine(LoadInterior(id)).
4. TowerCommands: register enter_interior {id}; reply {requested, interior, pollState}. Asynchronous like new_game and enter_tower.
5. state: consider adding the loaded interior id to the snapshot so a sequence can poll for it (minor, only if tests stay small).
6. One WebGL dev build (task build:dev TAG=task047). In-game: new_game, enter_interior for the monster shop, general store, a Koh house, restaurant; use coordinates + state to find counter cells, teleport position, key E/Q/arrows; screenshot each; save under docs/validation/TASK-047/.
7. docs/development.md: add enter_interior to the catalog and a per-screen command sequence in the operator guide (one-line paragraphs).
8. Verification: EditMode run vs the 13-item baseline (docs/validation/TASK-040.02/editmode-full-final.xml) with a script; compiler warnings from Logs/webgl-dev-<tag>.log; release profile check that AZDR_HARNESS is absent (HarnessBuildProfileTests plus a grep of Web.asset scripting defines and the release build's assemblies if a release build is feasible, else state that only the define check was done).

Open questions for the owner (asked before any build)
- Inventory item text and heroine gift in town: extend give to work in town (adds to _townInventory) and add a harness way to pick up an item so it becomes _carriedItem, or record these two as not reachable and why.

Owner decision 2026-12-09: add the harness commands needed to reach the inventory item text and the heroine gift instead of recording them as unreachable. Added scope: (a) give and take also work in town, where CarriedInventory is _townInventory; the game-side guard allows Town or Tower with a live player, and the command layer is unchanged. (b) New command hold {item}: IHarnessGame.HoldItem(name, out item) builds the debug item and sets _carriedItem in town only, so a talk (E) next to a heroine runs TryHeldHeroineGift; refused outside town or when something is already held. (c) Interior id matching: pure HarnessInteriorRules.Resolve (exact, unique prefix, unique substring such as monster_shop) with tests; unknown ids list no candidates, ambiguous ones list up to 8. Tests: enter_interior and hold in TowerCommandsTests with FakeHarnessGame stubs (EnterInterior, HoldItem), rule tests beside HarnessRulesTests.

Plan update (final shape): the work grew beyond enter_interior and hold. town_progress {day?, highest_floor?} was added because the monster shop menu stays closed on story day 0 (owner approved: add the command). own_goods {goods} was added because Koh home goods only appear once bought and the harness has no gold command; it was added without a separate owner question, as the same kind of extension. The F2 interior list is replaced by enter_interior. state does not report the interior; the enter_interior reply says to watch for a new position instead.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
2026-12-09 verification. Commits: 82b2f331 (enter_interior, hold, give/take in town), 2413db18 (town_progress), 34a18cd9 (own_goods), 16a00ef7 and 336b29f0 (docs and evidence). TDD: each command's tests were written first and failed on behavior (unknown command or no-op stub) before implementation. EditMode: 539 tests, 13 failures, identical by name to docs/validation/TASK-040.02/editmode-full-final.xml, compared by script. Warnings: no `warning CS` or `error CS` in the three build logs (the CLI test run does not log compile output). Save data: the commands write TownSaveVariables in memory only (town_progress, own_goods) and enter_interior calls LoadInterior, in which I found no PlayerPrefs write in LoadInterior, AdoptInterior to line 330 or RevealAfterDoor; browser PlayerPrefs live in the throwaway profile. The gift flow (CompleteHeldGift) and the shop flows do call PersistTownProgress in the page profile, which is isolated. Findings: day 0 hides the monster shop menu (town_progress needed); home goods need purchases (own_goods needed) and only goods with an examine box respond; Weedy follows Koh and takes E when adjacent. Release profile: ReleaseWebProfile_DoesNotDefineHarness and BridgePlugin_IsExcludedWithoutTheDefine pass, and every changed game and harness file is wrapped in #if AZDR_HARNESS; no release build was made or inspected, so AC4's last clause rests on the define, the guards and that test only.

Release proof (2026-12-09): `task build TAG=task047rel` with the Web profile succeeded with no warning CS or error CS lines. A node script brotli-decompressed the four payload files and searched for enter_interior, own_goods, town_progress, HarnessBridge, IHarnessGame, azdrHarness, DevHarness, HarnessKeyDriver, TowerCommands and azdrHarnessReady. The dev export dev-task047c (positive control) matched in its data and framework files; the release export matched nothing in any file. Output in docs/validation/TASK-047/release-build-harness-scan.txt. This replaces the earlier note that AC4's last clause rested on the define and guards only. Follow-up created with owner approval: TASK-048 (state reports the current interior).
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Added four harness commands and extended two, so the shop and menu screens can be reached through the MCP in a Web-Dev export. enter_interior {id} loads a town interior (exact id, unique prefix or unique part such as monster_shop; unknown or ambiguous ids are refused with a clear error) by wrapping the private LoadInterior coroutine from the harness partial class. hold {item} puts an item in Koh's hands for the heroine gift flow. town_progress {day?, highest_floor?} moves past story day 0 so the monster shop menu opens. own_goods {goods} marks a general store item as bought so Koh's home shows it. give and take now work in town. All of it is inside #if AZDR_HARNESS. Verified: every command was test-first (failures were on behavior), the EditMode run has 539 tests and 13 failures identical by name to the main baseline, and the dev build logs have no compiler warnings. In-game screenshots under docs/validation/TASK-047/ show the monster shop (greeting, services, buy, sell), general store (services, buy), Weedy book (index, entry), home goods (table examine), inventory item text, a heroine gift response and the restaurant menu and dish description; docs/development.md has the command catalog rows and a per-screen command sequence. A release Web build contains none of the harness strings that the dev build contains. Risks: the Weedy and home goods sequences depend on Weedy's wandering and need a screenshot check before pressing E; own_goods, town_progress and the gift flow change in-memory or page-profile town state only, never the owner's saves. state does not report the current interior (TASK-048).
<!-- SECTION:FINAL_SUMMARY:END -->
