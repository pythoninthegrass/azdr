# TASK-054.12: Rebuild Beldo's retail bank when art mode changes

## Reproduction and cause

[TASK-053](../TASK-053/README.md) fixed the missing familiar prefab registry that made species 56 resolve to Mossling. That prefab had no `MonsterTurnSpriteView`, so the floor 40 setup never built the retail bank. This test starts after the correct Beldo view has already built the bank.

`PrepareBeldoArena` on floor 40 and the floor 31 apparition both call `UseRetailBeldo`. Before this fix, `UseRetailBeldo` reused any existing sprite array, and `ReleaseRetailBeldo` ran only on destruction and cleared only the sprites. `AssetMode.Select` raised `Changed`, but the subscribed view refresh skipped actors with a retail bank. The [upstream comparison](https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77) describes a null clip dictionary after a Play-mode script reload. Switching art on the pre-fix `WebGL-dev-053` export reproduced no null reference; the EditMode test reproduced reuse of both banks.

The art change now replaces the sprite and clip banks together and presents the current frame from the replacement bank. A running action resolves its clip by name, so it keeps its timing and destination form through the switch. The planted sword keeps its own sprite because its arena renderers outlive the actor's bank. Both art modes intentionally use the same retail combat atlas.

## EditMode

1. Before the production change, run `task test TAG=054.12-red -- --filter SwitchingArtRebuildsTheLiveRetailBeldoBank`. The cases build retail sprites and clips, start the sword summon, and call `AssetMode.Select` on the same enabled view in each direction. Both failed with `Expected: (False, False)` / `But was: (True, True)` for reuse of the sprite and clip banks.
2. After the fix, run `task test TAG=054.12`. Both cases passed, including disposal of the old sprite, preservation of the planted sword, and continued presentation of the sword summon from the rebuilt bank. The full suite reported 680 tests: 678 passed (including all 292 harness tests), zero failed, and two expected inconclusive audio-import tests. See [EditMode results](editmode.txt).

## Live WebGL reproduction

1. Export with `task build:dev TAG=054.12` and open `dev-054.12` with the harness `open_build` tool. Use the harness's isolated headless Chrome session; no Editor Play mode is needed.
2. Send `art {"style":"classic"}`, `new_game`, and `enter_tower`, waiting for `state` to report Town and Tower after the respective transitions. The harness's `art` command calls `AssetMode.Select` like the settings menu, without saving the preference.
3. Send `floor {"floor":40}` and `teleport {"cell":[32,44]}` to trigger the introduction. Switch to `reimagined` and back to `classic` while the human Beldo and the planted sword are on screen.
4. Send `key {"key":"Q","ms":2500}` and wait for the console request for `BeldoDuel.mp3`. Move into view with `teleport {"cell":[32,39]}`.
5. Capture the Classic duel, send `art {"style":"reimagined"}` and capture the same actor, then send `art {"style":"classic"}` and capture the round trip. Keep the same page, floor, and actor for both switches. Close the build when finished.

The fresh export succeeded with no C# compiler warnings. The isolated run on port `63654` kept the planted sword visible after the introduction switch. In the duel, the same fused Beldo remained visible through Classic → Redesigned → Classic at `(32,39)`, while the backdrop and music switched. The browser reported no exceptions; the floor 1 `SphereCollider` messages and a resource 404 also appeared in the pre-fix control. See the [console excerpts](console.txt).

| Scene | Classic | Redesigned | Back to Classic |
| --- | --- | --- | --- |
| Introduction | [Human Beldo and the planted sword](intro-classic.png) | [Planted sword after switching](intro-redesigned.png); the dialogue portrait covers most of the actor | |
| Live duel | [Before switching](duel-classic.png) | [After switching](duel-redesigned.png) | [After switching back](duel-classic-restored.png) |
