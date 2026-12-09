# TASK-044 renderer dump (build dev-044b, upstream streamed sheets in the working tree)

Temporary harness verb `diag_near` (uncommitted, reverted) dumped every renderer within 1 cell of the player at (6,6) with a Flame spawned at (6,5) on floor 1.

Classic and Reimagined return the same Flame object, one SpriteRenderer:

- path: `Tower creature: FLAME - generated floor/Locomotion Visual/Sprite`
- shader `AzureDreams/ActorSpriteDepth`, material `Sprites-Default (upright depth)`, color white
- texture ` (Enemy)` 768x480 RGBA32 (the recolored copy of `StreamingAssets/Monsters/Community/monster_06_idle.png`), cell rect 96x96, pivot (48,0), 64 ppu

Other Flame renderers: ground shadow, ground shadow silhouette (Reimagined only). In Reimagined there is no `Flame HD animated fire` renderer and the sprite texture is unchanged, so the HD presentation did not engage.

No second quad or sprite draws the rectangle. It is opaque data inside the sheet cell (see `cell-comparison-streamed-resources-flameactions.png` and `sheet-scan.txt`).
