# TASK-028 checks: community raw-sources restore

## Destination and method

`~/git/community/` was rebuilt from hash-verified committed copies only. Nothing was fetched from the network and nothing in `Assets/` or Unity was touched. The restore tool is `tools/restore_community_sources.py`; it reads the committed manifests in `docs/community/`, pulls bytes from the main checkout's git history at the 2026-11-11 init commit `2caca86271e1da668050b4f5cd1fe2d4a0d2ad8b`, verifies every byte against the recorded SHA-256 before writing, and refuses to overwrite a file whose bytes differ.

## Restored files (all hash-verified)

| Item | Source of bytes | Recorded hash source | Result |
|---|---|---|---|
| AzureDreams_GameObjectives.ods | `docs/community/sources/` | `source_manifest.json` | 23,629 bytes, SHA-256 `50d9cec62fad0d8502a56335f61aa5ab5c839aeefda3d386319b893a057bb745` match |
| Baldwin's Enemy Monster Compendium PDF | `docs/community/sources/` | `source_manifest.json` | 574,304 bytes, SHA-256 `ab97a40697226d336cc4719765dec394ff30ec8b7c560b9e708202f492534e10` match |
| JustDevin's Azure Dreams Stuff PDF | `docs/community/sources/` | `source_manifest.json` | 70,623 bytes, SHA-256 `251f3f48892e726933dac444406ff92c7a1e0862efc93dbf771a1d4225e86361` match |
| guy.png | init-commit blob `d7f5e9bab7649d8fa7b08da4a001d9037d12a181` (path `Assets/AzureDreams/Sprites/Characters/Guy/Community/guy.png`) | `source_manifest.json` | 8,667 bytes, SHA-256 `4e0b459feb4120bbdc82590a32940eab31bb9df9d8ee33b9b16d0368a73bccff` match |
| kewne.png | init-commit blob `05b49d54519e96009733733eac3af466c6c1d99c` (the init commit stored it as `kewne2.png`) | `source_manifest.json` | 9,724 bytes, SHA-256 `fe1a6abb425931524575ceb0edeb3dc2321d1bb6da28b9b4f955395a6590ad0c` match |
| koh-walking-animation.png | init-commit blob `b48f430b386dcb92874ee59f13435fc2f0168ef9` | `source_manifest.json` | 11,043 bytes, SHA-256 `6a3817ba9ef48e8eb77928c7f6fe2428bd4da755ff699b35aec62492ef921bc9` match |
| monsters.png | init-commit blob `fcd79aa80e3d896150e7cfd3689b70f525bf9fb3` | `source_manifest.json` | 237,914 bytes, SHA-256 `a7b825c416a24c4acba96ac5aca8aa80ef158dc36e0b6d941838fd8915b40fe4` match |
| monsters2.png | init-commit blob `93b42bbccdaf13cf0e10ce471b0009b0470b1523` | `source_manifest.json` | 100,584 bytes, SHA-256 `2b7cdf621150ec74c862537a0bd3ad09e757e40db3a3f3d12c334c97115b97cf` match |
| 2,658 monster animation frames | init-commit tree `Assets/AzureDreams/Sprites/Monsters/Community/monster_*/animation_*/` (2,658 frame PNGs; the same files survived in the 2026-12-03 cleanup commit's parent) | `sprite_inventory.json` per-frame SHA-256 | 2,658 of 2,658 hash matches, 0 mismatches |

Counts: 2,667 files in `~/git/community/` (8 root files plus 2,658 frames under `monster_animations/`), all recorded in `restored_files.sha256`. A second restore run reported 2,666 already present plus the manifest-conflicting Items List (see below); the counts agree because `monster_animations` holds exactly the restored frames.

## Sprite pack completeness

`sprite_inventory.json` records 4,419 images: 5 root PNGs plus 4,414 animation frames in 1,191 groups across 46 monster IDs. The restore covers the 5 root PNGs and 2,658 of the 4,414 frames. The remaining 1,756 frames (for example `monster_02_animation_11_frame_00.png`) exist only as hashes and dimensions in the inventory: the inventory carries no source URL, no copy exists in either repository's history, in `~/git/extracted_assets/`, in Spotlight (`mdfind`), or anywhere else searched on this machine. The pack is therefore restored partially and the missing frames are documented as unavailable. Provenance searches: `HANDOFF.md` and `docs/SpritersResourceAssets.md` record Spriters Resource downloads for the separate `Assets/AzureDreams/SpritersResource/` folder (109 PNGs), not for this pack; `docs/community/README.md` states the pack has no recorded source URL. No URL was invented.

## Items List MHTML: manifest conflict, not restored

`source_manifest.json` records the Thundercleese Items List MHTML as 531,817 bytes, SHA-256 `f7a592a0e6d53f265d3f7bef1d9ef458eca5d3b9ae100263cb38f4464ee232f8`. The committed file in `docs/community/sources/` is 519,581 bytes, SHA-256 `48eb478ff3d04b40530dd04b9c26ea37f863669f3083787812ddf341c3c65afa`, and that 519,581-byte blob is the only version that ever existed in either repository (checked every commit; blob `9f8ea63c3d6f4b689e944bbb47d8e35bb55f627c` since the init commit). The manifest hash has never existed in git. The restore tool refuses the copy in this state; the decision is recorded in `DECISIONS-028.md` entry 1. The separate Skrybezero MHTML is not in `source_manifest.json` (it is referenced by `SkrybeMechanics.json`, which records SHA-256 `f598258e9d1fa74ee9c00d6e26ed27c5f91dc53d87a01937d688546efecb347e` while the committed file hashes to `82ea7e51da80ffbb690f56767055460b521b2006a4b74f9d060d51fd5f74d1d9`; also a pre-existing conflict, unchanged by this task).

## Consumer runs (all exit 0, tracked files byte-identical afterwards)

Run from this checkout with `community/` symlinked to `~/git/community/` and `.tools/community_readers/` (a local uv venv with pypdf, beautifulsoup4, pillow, matching the historical layout in `docs/community/README.md`):

- `tools/read_community_sources.py`: exit 0. Re-extracted the ODS (4 sheets), both PDFs (16 and 6 pages), and the Items guide from the restored folder. Every processed output except `source_manifest.json` came back byte-identical to the committed version. The regenerated manifest lists exactly the 8 files in the restored folder, each with the hash and size the committed manifest recorded for that file; the committed manifest also listed the Items List MHTML (the manifest-conflicting file, deliberately absent from the restored folder) and nothing else.
- `tools/index_community_references.py`: exit 0. Reported `{'building_scores': 16, 'event_cells': 139, 'pngs': 2663, 'animation_groups': 906, 'monster_ids': 46, 'noncontiguous': 274}`; the committed inventory's 4,419/1,191/46 counts reduce to the restored subset with all 46 monster IDs still covered.
- `tools/extract_skrybe_mechanics.py`: exit 0, `39 floors, 63 egg rates, 44 luck stats`. It rewrites `Assets/AzureDreams/Data/Community/SkrybeMechanics.json` with CRLF-to-LF-normalized text and the current MHTML hash, so its output was reverted after the run; the committed file is untouched in git.
- `tools/index_quest_objectives.py`: exit 0, `12 quest lines, 139 source cells`; it only reads committed data, no writes.
- `tools/integrate_community_assets.py`: not run. It writes thousands of PNGs into `Assets/` (forbidden here) and requires `~/git/extracted_assets/ad_state_display/`, `azure_dreams_3d_models/`, and `azure_main/`, none of which exist on this machine (TASK-022 does not cover them). Documented in `DECISIONS-028.md` entry 3.

Byte-identity check: the 38 tracked files under `docs/community/` and `Assets/AzureDreams/Data/Community/` were hashed before and after the consumer runs (`scratch/consumer_before.sha256`, `scratch/consumer_after.sha256`); all identical after reverting the one `SkrybeMechanics.json` rewrite.

## Environment notes

- The five reader scripts hard-code workspace-relative paths (`Path.cwd()` with `community/` and `.tools/community_readers/` siblings, and `index_community_references.py` additionally the old `Azure Dreams Reimagined/` folder name for its output). The runs above used symlinks to reproduce that layout without modifying the tools.
- `.tools/community_readers/` is a local uv venv (gitignored by `/.tools/*`), rebuilt because the old machine's copy was lost with TASK-022.

## Not done by this task

- No Unity, no EditMode test run, no Play mode, no WebGL build: nothing in `Assets/` changed, so the Unity definition-of-done items do not apply to a pure data-restore task beyond confirming zero `Assets/` modifications (`git status` shows only `tools/restore_community_sources.py`, `Validation/CommunityRestore/`, and the untracked `DECISIONS-028.md`).
- The task file is not marked Done; that stays with the owner.