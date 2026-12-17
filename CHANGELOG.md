# Changelog

## [0.6.0](https://github.com/pythoninthegrass/azdr/compare/v0.5.0...v0.6.0) (2026-12-17)


### Features

* **harness:** add a levelup command to drive the level-up popup in a run ([367ae89](https://github.com/pythoninthegrass/azdr/commit/367ae89f94d8fc69866532739640f333b3a2c1ef))
* **harness:** add a raw Manoeva flag fixture ([c700ee6](https://github.com/pythoninthegrass/azdr/commit/c700ee6ebe55f4ce9949a26c7b95a8f2dbe555ce))
* **harness:** add a raw set_monster_mp fixture ([12c3981](https://github.com/pythoninthegrass/azdr/commit/12c398105abc6030c97f4a8465c2d9e42d53c4b8))
* **tower:** add the retail level-up value popup over units that gain a level ([444777b](https://github.com/pythoninthegrass/azdr/commit/444777b22e5244909108091f564ec7e5e0e7b001))
* **tower:** give the familiar Tyrant the timed berserk state ([3fc3636](https://github.com/pythoninthegrass/azdr/commit/3fc3636fcf309aff02b5adb7c294cdcda57cc8d6))
* **tower:** port retail diagonal side-height rule for steps and strikes ([f839702](https://github.com/pythoninthegrass/azdr/commit/f8397029f3a6f25b71b5543a8f970c635379d7af))
* **tower:** replace the Tyrant per-strike berserk multiplier with a timed berserk state ([7a702c0](https://github.com/pythoninthegrass/azdr/commit/7a702c0ebb2ce7fe02d881e279d31017bd43cbae))


### Bug Fixes

* **tower:** align hostile Manoeva copy with retail ([6dffa9f](https://github.com/pythoninthegrass/azdr/commit/6dffa9f85a5fcab8bb949de689742a3d8a978cf4))
* **tower:** port retail terrain trap patches ([297c18c](https://github.com/pythoninthegrass/azdr/commit/297c18cea0a2cecc47091322003f90f200a4bff0))
* **tower:** port the Killer psyched-up strike luck, accuracy and critical rules ([67b32b7](https://github.com/pythoninthegrass/azdr/commit/67b32b734c3279f8e7edc44d3930604d8f39a410))
* **tower:** redraw the species AI roll cache every player turn ([e68e996](https://github.com/pythoninthegrass/azdr/commit/e68e996ef82cee2b8f541571f7eccc7c350bf55f))
* **tower:** replace Koh's level-up spin with a latched hop ([98f3173](https://github.com/pythoninthegrass/azdr/commit/98f3173565211d51f8ee009921fade3db8245b21))
* **tower:** resolve the Golem rocket punch through the shared damage function ([94bef75](https://github.com/pythoninthegrass/azdr/commit/94bef7519de7037d30bd411d98b40ace52648317))
* **tower:** resolve the submerged U-Boat strike in the surfacing turn ([4fe6c9b](https://github.com/pythoninthegrass/azdr/commit/4fe6c9b03f172428889b6a2e8e180abb9beb6dcf))
* **tower:** reveal a Stealth only through the monster-reveal flag ([96ada11](https://github.com/pythoninthegrass/azdr/commit/96ada115d4658caace478440b04257644dfcf18a))

## [0.5.0](https://github.com/pythoninthegrass/azdr/compare/v0.4.0...v0.5.0) (2026-12-13)


### Features

* **harness:** add audio_log and audio_wait tools to azdr-mcp ([7a99bdb](https://github.com/pythoninthegrass/azdr/commit/7a99bdbeddb07a1ca6009d285197845b76d22911))
* **harness:** add leave_tower command ([8cd43e6](https://github.com/pythoninthegrass/azdr/commit/8cd43e62ff5185574d4c5f0c85930051ae886451))
* **harness:** add place_trap command ([01bf1fb](https://github.com/pythoninthegrass/azdr/commit/01bf1fb7a04ea4758d8667dbe6ea7ce808ce9975))
* **harness:** add play_cue command to play a named audio cue directly ([f952601](https://github.com/pythoninthegrass/azdr/commit/f952601afbffe07ee10e3b78ceecdbcb4d34f237))
* **harness:** add stop_audio command to stop all audio the game started ([1ebf385](https://github.com/pythoninthegrass/azdr/commit/1ebf3850a704d7906d8d374309f1106d2bdf8857))
* **harness:** log audio requests, starts, skips and ends under AZDR_HARNESS ([c015bbd](https://github.com/pythoninthegrass/azdr/commit/c015bbd7b5151a59b640d08f8f9a2f46f4b129e6))
* **harness:** log WebGL music start, autoplay block and end from the page ([62a429e](https://github.com/pythoninthegrass/azdr/commit/62a429e9c2218c41154671135769eced2fbaf9f5))
* **harness:** read CHROME_DEVTOOLS_AXI_HEADED from .env to open a visible browser ([501fac6](https://github.com/pythoninthegrass/azdr/commit/501fac694506dc98947c9a8db659f52bb2e80492))
* **harness:** report the peak of a compressed clip once it is decoded ([60b5817](https://github.com/pythoninthegrass/azdr/commit/60b58177365dd83da47adb216435f91ed299f3d9))
* **tools:** add audio_levels to check shipped clips for silence ([fd481ef](https://github.com/pythoninthegrass/azdr/commit/fd481ef623e9edf69f368e225c569cd6c72ea917))
* **upstream-watch:** add triage table and constrain Copilot output ([1c6a16c](https://github.com/pythoninthegrass/azdr/commit/1c6a16c6e98ad301b05c48022c1abcfd2ebb1099))
* **upstream-watch:** count and list .meta files separately in the triage table ([caaa168](https://github.com/pythoninthegrass/azdr/commit/caaa16891c0146172e776c5399b2eb9e012305eb))
* **upstream-watch:** list changed scripts that have no Copilot summary ([312a3d0](https://github.com/pythoninthegrass/azdr/commit/312a3d02dad6c9d527a545058f8cf51eee417f64))


### Bug Fixes

* **assets:** port Frog and Noise grounding and Koh hit art ([2f79e53](https://github.com/pythoninthegrass/azdr/commit/2f79e53f0a476b0e94f6a0c56e0d82874588e202))
* **harness:** read the whole console when the axi CLI cuts a page short ([fe1d9e4](https://github.com/pythoninthegrass/azdr/commit/fe1d9e4f73213c17ca27078aed30997bd0cee9aa))
* **pulunpa:** test sleep resistance with ACTOR_RESIST_SLEEP (0x200) ([d2a1bd6](https://github.com/pythoninthegrass/azdr/commit/d2a1bd633f3b78492f317b503a560e817be9bbbd))
* repair split glob for HFS+ private directory in recomp/.gitignore ([3e1bf48](https://github.com/pythoninthegrass/azdr/commit/3e1bf48b57ce13a92f7fb3ad8b1c9d1dd578e606))
* repair split macOS ignore patterns ([10cf3af](https://github.com/pythoninthegrass/azdr/commit/10cf3af2caa43a8bcd2eab4eee34a25849154788))
* repair split macOS ignore patterns ([4990313](https://github.com/pythoninthegrass/azdr/commit/49903131b3574fa059a32d6e8c5f0bcffd5557c9))
* **tower:** load Beldo’s retail actor directly ([8972fe0](https://github.com/pythoninthegrass/azdr/commit/8972fe0d1ea9bbcbbf8a6db9dd580d4c4d98e245))
* **tower:** rebuild Beldo's retail bank on art changes ([e9c2e4a](https://github.com/pythoninthegrass/azdr/commit/e9c2e4a2203951158a1c7754bcf435502b56aae6))
* **tower:** use the retail five-part pattern for the Bomb trap blast ([61ce63f](https://github.com/pythoninthegrass/azdr/commit/61ce63fc37a2b956696621036a3863d4f39326ca))
* **town:** allow walking across the roulette rim ([fa20a27](https://github.com/pythoninthegrass/azdr/commit/fa20a275aa6b2321b9b8dc3922e7bda01c8f80e5))
* **webgl:** decode the embedded second-floor fallback without managed gzip ([6d720a1](https://github.com/pythoninthegrass/azdr/commit/6d720a1e86c0f6d9b378d0fafdd388922eb714ab))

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
