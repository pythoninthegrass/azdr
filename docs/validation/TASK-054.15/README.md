# TASK-054.15 — Frog and Noise grounding and Koh hit art

## Bundle scope

The [upstream comparison](https://github.com/tecbravin/azure-dreams-reimagined/compare/d180f0f92e86dc3b3cfabb4bed3837766960a02b...1f2d0266c842052ad8bb1aa0b295d52ad8d76e77) changes 25 Frog and 51 Noise `frameRects[*].pivotY` values. It also changes eight Noise `magic` frame lists and their eight tick lists into a flute animation. The initial AZDR lock already selected an archive whose three members were byte-for-byte identical to the comparison head, including the deferred animation.

The patched Noise JSON keeps exactly the upstream pivot changes and the pre-flute action table. Its existing `magic` placeholder uses one frame per direction; the HD layout validator expects all seven action entries. The alternating flute frame lists and timing are absent, and `tools/install_noise_hd.py` is unchanged. The Frog JSON and the 1728 × 960 Reimagined Koh hit atlas match the comparison head exactly.

[Bundle verification](bundle-verification.txt) records the field-by-field diff, installed and packed hashes, unchanged GUIDs, and local restore check. The repacked archive is `.tools/bundles/unity-assets.zip`.

## Frog prefab registration

The initial `task build:dev TAG=054.15-before` export used the locked starting assets and reproduced a separate missing reference: the Frog spawn [used the scene's Mossling fallback](frog-missing-registration.png) because `Town/Retail/EggFamiliarPrefabs` did not exist. A Frog trap also fired without replacing Koh's sprite. The owner approved registering just Frog in that resource. This keeps the existing prefab and GUID; the other species slots are empty.

## Visual control

Because the locked starting bundle already had the approved visuals, the visual “before” is `Build/WebGL-dev-054.15-upstream-base-frog`. To make it, temporarily substitute only the three named files from comparison base `d180f0f92e86dc3b3cfabb4bed3837766960a02b`, run `task build:dev TAG=054.15-upstream-base-frog`, then restore the three files. Keep the Frog prefab registration in place for both the control and patched build.

## Reproduction

1. Open `dev-054.15-upstream-base-frog` in an isolated headless harness session. For the patched run, build a fresh `task build:dev TAG=054.15` and open `dev-054.15` in a new session. Close each session before opening the next.
2. Send `new_game` and wait for Town; send `art {"style":"reimagined"}` and `enter_tower`, then wait for floor 1 and the arrival animation to settle.
3. Send `coordinates {"on":true}`, `kill {"all":true}`, `teleport {"cell":[6,6]}`, and `key {"key":"J","frames":2}` to ask the familiar to wait. Spawn `{"species":"Noise","level":6,"cell":[7,6]}`.
4. Record the WebGL canvas while sending `key {"key":"Space","frames":2}` to pass one turn. Repeat at 1.5-second intervals if the attack misses; stop passing turns after `state` shows an HP drop. Save the reaction frame. Let Noise settle into its profile idle facing Koh and capture a second frame for foot placement.
5. Send `invulnerable`, then `kill {"all":true}` to clear Noise without dying on its last turn. Teleport to `[6,6]` and spawn `{"species":"Frog","level":1,"cell":[5,6]}`. Wait for the streamed sprite and take the Frog capture.
6. Clear the spawned Frog, teleport to `[6,6]`, send `place_trap {"trap":"Frog","cell":[6,7],"armed":true}`, then send `key {"key":"Up","frames":2}`. Wait for Koh's Frog form and capture it. Close the harness session.

All gameplay used the harness browser profile and loopback servers. The Editor was only used in batch mode for building and EditMode tests.

## Results

| Check | Upstream-base control | Patched `dev-054.15` |
| --- | --- | --- |
| Spawned Frog | [Feet above the floor and shadow](frog-before.png) | [Feet at floor level](frog-after.png) |
| Koh after stepping on the Frog trap | [Frog form floating above the pentagram](frog-form-before.png) | [Frog form on the pentagram](frog-form-after.png) |
| Noise after turning to face Koh | [Sole clipped by the floor](noise-before.png) | [Sole visible at floor level](noise-after.png) |
| Koh taking a 12 HP hit from Noise | [Retail hit sprite fallback](koh-hit-before.png) | [Reimagined hit sprite](koh-hit-after.png) |

Each screenshot pair uses the same crop. The hit captures are frame 10 of each canvas recording sampled at 12 fps; the damage number is visible in both. The older hit texture does not match the Reimagined loader's 9 × 5 bank of 192-pixel cells. The patched texture matches that grid and plays the HD reaction.

[Idle grounding measurements](idle-grounding.txt) compare sprite pivots against the streamed atlas alpha. [Console excerpts](console.txt) show the character spawns, HP loss, and trap cue. Both exports reported the same `SphereCollider` runtime error and persistent-data synchronization deprecation; neither reported a Frog or Noise HD layout mismatch.

The [full EditMode run](editmode-full.xml) reported **680 passed, zero failed, and two expected audio inconclusives**. [Test and compiler details](editmode.txt) include the Frog registry regression and warning comparison.
