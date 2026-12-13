# TASK-053: Beldo's retail sprite in WebGL

## Cause and fix

Species 56 went through `MonsterPrefab` to the egg familiar prefab registry. `Town/Retail/EggFamiliarPrefabs` was absent from the project, so the lookup returned the scene's `_creaturePrefab`, Mossling. Its stacked meshes are the teal figure in the [floor 31](before-31-classic.png) and [floor 40](before-40-redesigned.png) captures from `WebGL-dev-011.03`. Mossling has no `MonsterTurnSpriteView`, so `PrepareBeldoArena` returned before loading the retail combat bank or setting up the seal.

The existing Beldo prefab and its GUID now live under `Resources/Tower/Retail/Beldo`, which is also included in the deferred WebGL tower pack. `MonsterPrefab` loads it directly through `AssetMode`. Floor 31 selects the retail Human form on its vision actor; floor 40 uses the existing arena staging and retail form transitions. Fix commit: `8972fe0d`.

## EditMode

Before the fix, both cases of `BeldoResolvesToHisRetailSpriteWithoutTheFamiliarRegistry` failed with `Expected: "Beldo"` and `But was: "Mossling"`. With the fix, both passed. The full Web-Dev EditMode suite reported 678 tests: 676 passed, 0 failed, and 2 expected Inconclusive audio-import tests (`Logs/editmode-053.xml`).

## WebGL verification

`task build:dev TAG=053` succeeded with no `warning CS` lines. The harness ran `Build/WebGL-dev-053` in two isolated headless Chrome sessions, selecting the art mode in each before entering the tower.

| Check | Classic | Redesigned |
| --- | --- | --- |
| Floor 31: retail Human sprite beside the elevator during the apparition dialogue | [Screenshot](after-31-classic.png) | [Screenshot](after-31-redesigned.png) |
| Floor 40: retail Human sprite in front of the seal, planted sword, and egg | [Screenshot](after-40-classic-intro.png) | [Screenshot](after-40-redesigned-intro.png) |
| Floor 40: retail fused Beldo in the live duel | [Screenshot](after-40-classic-duel.png) | [Screenshot](after-40-redesigned-duel.png) |

For floor 40, enter the Introduction at `(32,44)`, then hold Q for 2.5 seconds to complete it. The console records `[audio] kind=music event=request cue=BeldoDuel.mp3` and the HUD returns. The Classic duel capture is from `(32,38)` and the Redesigned one is from `(32,39)`. For floor 31, set seed `173` before jumping to the floor, then teleport to the stairs at `(52,24)` to trigger the dialogue.

## SphereCollider console messages

On the original export the console was clear at the title and in Town. The three identical `Can't add component because class 'SphereCollider' doesn't exist!` messages first appeared on entering the small demo floor 1 at `(1,1)`; visiting floor 40 and then 31 added none. The non-managed `BuildTowerFloor` path creates exactly three `PrimitiveType.Sphere` item markers, and Unity tries to attach its built-in sphere collider before `CreatePrimitive` can remove it. The Web-Dev profile strips engine code and the item markers do not use colliders. This is independent of Beldo's prefab lookup.

```text
[error] Can't add component because class 'SphereCollider' doesn't exist!
 (1 args) [3 times]
```

Both fixed-export sessions produced the same three messages on floor 1. No new `SphereCollider` errors or exceptions appeared when visiting floors 40 and 31.
