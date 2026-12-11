# Changelog

## [0.4.0](https://github.com/pythoninthegrass/azdr/compare/v0.3.0...v0.4.0) (2026-12-11)


### Features

* **harness:** add a stairs command that reports the stairs cell ([d2b4da9](https://github.com/pythoninthegrass/azdr/commit/d2b4da99e3f6f68d4ef1364b80989b1760794168))
* **harness:** seed PlayerPrefs from the page URL ([d3e8ca4](https://github.com/pythoninthegrass/azdr/commit/d3e8ca436851fdf8f0015a6a01f41e6df99a7043))

## [0.3.0](https://github.com/pythoninthegrass/azdr/compare/v0.2.0...v0.3.0) (2026-12-10)


### Features

* **beldo:** hold Cancel to fast-forward the floor 40 scenes ([924c9c6](https://github.com/pythoninthegrass/azdr/commit/924c9c69916b800ad3aedecb6438d29f129cffcf))
* **ci:** watch upstream changes for reconciliation ([405e86b](https://github.com/pythoninthegrass/azdr/commit/405e86baab0a533f8f458fa8ef17960b88ea0c81))
* **harness:** add art command and clear saves in new_game ([d24a50c](https://github.com/pythoninthegrass/azdr/commit/d24a50c6da98fd2c98bfcd1efc874fbdf3096f52))
* **harness:** add DevHarness command core behind AZDR_HARNESS ([e7265b5](https://github.com/pythoninthegrass/azdr/commit/e7265b5891cf961e4350dca3e7635dc858907b7a))
* **harness:** add enter_interior and hold commands, allow give and take in town ([82b2f33](https://github.com/pythoninthegrass/azdr/commit/82b2f3310fb52b87938dac5ff84a0c000a6ad296))
* **harness:** add floor, hp, mp, give, take, spawn, kill and seed commands ([3d6a051](https://github.com/pythoninthegrass/azdr/commit/3d6a051b1b182d4617d62066e4ae56a80e0bad12))
* **harness:** add key command ([1d42bd8](https://github.com/pythoninthegrass/azdr/commit/1d42bd87dc38d80b323064f0953bb5f6eadfb0c5))
* **harness:** add new_game and enter_tower commands ([bd545d4](https://github.com/pythoninthegrass/azdr/commit/bd545d4cfe272a9a543e3f42c697d0baa01b81cb))
* **harness:** add own_goods so Koh's home shows bought furnishings ([34a18cd](https://github.com/pythoninthegrass/azdr/commit/34a18cd9b9c761badcc2c91727376f1a370801c2))
* **harness:** add teleport, invulnerable, coordinates, freeze and console commands ([cbb2ccb](https://github.com/pythoninthegrass/azdr/commit/cbb2ccb9e86ebb454be206c0ca9e8b42b11e8e32))
* **harness:** add the azdr-harness MCP server over chrome-devtools-axi ([16428f5](https://github.com/pythoninthegrass/azdr/commit/16428f5d926834df8d1921f6ece76be69a8ba59b))
* **harness:** add the familiar command ([5f7468b](https://github.com/pythoninthegrass/azdr/commit/5f7468b95b2d0e167feb4b75f553e5ebc9c4bd21))
* **harness:** add the walkthrough oracle and live item, monster and floor queries ([5cc8325](https://github.com/pythoninthegrass/azdr/commit/5cc832533362f18b36f5311bc2f8edeca9b5678a))
* **harness:** add town_progress to set the story day and highest floor ([2413db1](https://github.com/pythoninthegrass/azdr/commit/2413db18b0f3f22895f777c4062a3b9bd89639dd))
* **harness:** expose window.azdrHarness and add the Web-Dev build profile ([1023620](https://github.com/pythoninthegrass/azdr/commit/1023620f7cfd772cb1ec9891a81a46b4a13f718b))
* **harness:** extend the walkthrough oracle to traps, fusion traits and building costs ([941b6d9](https://github.com/pythoninthegrass/azdr/commit/941b6d9a751331b5af0f09dcf480fb92b80a3bc5))
* **harness:** hold a key for a duration in milliseconds ([31f8c64](https://github.com/pythoninthegrass/azdr/commit/31f8c64856419a9bf1632d2885aca715398a002f))
* **harness:** let enter_tower choose the floor layout ([4edb236](https://github.com/pythoninthegrass/azdr/commit/4edb236b4c802ce699ef635ae02b66e193366007))
* **harness:** report the loaded interior in the state command ([1dcc509](https://github.com/pythoninthegrass/azdr/commit/1dcc50959b16b6a8d4e0c2d5e13c2abcd104651c))
* **tools:** add psxrecomp:bump task to pin and commit the submodule ([9923d04](https://github.com/pythoninthegrass/azdr/commit/9923d04eaa3253c09b530aae28642fdaf6830e2f))


### Bug Fixes

* **beldo:** port upstream floor-40 Kewne approach and planted sword ([666b612](https://github.com/pythoninthegrass/azdr/commit/666b6127e86f7afe21d182593a3e85c93f11916c))
* **ci:** allow bounded generated recomp overlays ([1020152](https://github.com/pythoninthegrass/azdr/commit/10201526921008c232d1ccab8dcb775690118304))
* **credits:** size the Skip credits button to its label ([dcb266e](https://github.com/pythoninthegrass/azdr/commit/dcb266e4c63a810007277bf990ee9c0d75215047))
* **fusion:** keep the fusion fade tint on the Kewne survivor ([000bc10](https://github.com/pythoninthegrass/azdr/commit/000bc10c60acc5e0895d0fb8a32004229298519e))
* **harness:** avoid AppDomain.GetAssemblies in the gating test ([f4e207c](https://github.com/pythoninthegrass/azdr/commit/f4e207c048a19a432c309f7dd733b00a223dbe48))
* **harness:** avoid the obsolete IMESelected key reference ([2841148](https://github.com/pythoninthegrass/azdr/commit/2841148e877a17a56b2d3c39ed01124ebea6b5b1))
* **monsters:** roll Blume Brainwash on the attacker's luck ([546734f](https://github.com/pythoninthegrass/azdr/commit/546734f140e330a4a2d5a46939015aeec249e786))
* **rendering:** keep depth slope sign under the Reversal trap ([2ba6685](https://github.com/pythoninthegrass/azdr/commit/2ba6685544a23f931d6ce613a0c92cc2da9eeffb))
* **tooling:** include the harness tests in every task test run ([3fff1f3](https://github.com/pythoninthegrass/azdr/commit/3fff1f309beb571cb7c42ea1d51e781dc5c088bd))

## [0.2.0](https://github.com/pythoninthegrass/azdr/compare/v0.1.0...v0.2.0) (2026-12-07)


### Features

* **tower:** add the Blume Brainwash collar command ([5a49724](https://github.com/pythoninthegrass/azdr/commit/5a49724ef0362269379a416ff74441b0b77882b5))
* **tower:** add the Picket Steal and Throw up collar commands ([d8d38da](https://github.com/pythoninthegrass/azdr/commit/d8d38da10e783c2d9f4fafc06a73a9d5f3183ab1))
* **tower:** add the Viper Bite collar command ([7332fe2](https://github.com/pythoninthegrass/azdr/commit/7332fe21a98d5d325862e1e508e9a14c24662066))


### Bug Fixes

* **release:** publish after verifying the asset bundle ([c8fa316](https://github.com/pythoninthegrass/azdr/commit/c8fa316c9326a1b1aef4d05a5f2133da06befb42))
* **release:** read asset bundle version from changelog ([a80abc4](https://github.com/pythoninthegrass/azdr/commit/a80abc4af60d766b53903f80d46f72aae03601e1))
* **tower:** hold the Picket Steal command and keep Throw up ([5df6263](https://github.com/pythoninthegrass/azdr/commit/5df6263fb17b3398fec45c7125267a28c0dc98f5))
* **tower:** limit the Blume Brainwash command to enemies ([cab349b](https://github.com/pythoninthegrass/azdr/commit/cab349b8789e94489d9dd9d87d4f8fa6d455f371))

## 0.1.0 (2026-12-07)


### Features

* distribute Unity assets with releases ([6087fee](https://github.com/pythoninthegrass/azure-dreams-reimagined/commit/6087fee447d86e7ccca6093e0557b8d1272a3a94))
