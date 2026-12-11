# TASK-045 survivor fade analysis (code read, no build)

Date: 2026-12-09. Scope narrowed by the owner: AC1 is a code-read comparison, not a pre-2ba66855 WebGL export. No build was made and no frames were captured, so the result below is not confirmed in a running build.

## Result

The survivor staying lit during the state 9 fade is not a regression from 2ba66855. It is a defect in the port that predates that commit, and it is not evidence of a retail difference.

## Evidence

- `2ba66855-shader-diff.txt`: the commit changed only the depth slope line in the URP and Built-in blocks of `ActorSpriteDepth.shader`. Slope feeds depth, not color.
- `KewneSpriteView.cs:168`, inside `LateUpdate` (line 133): `_renderer.color` is assigned every frame as Paralysis, the exhausted pulse, or `Color.white`. `LateUpdate` runs after the fusion coroutine tick, so the `TintFusionSprites` call at `TowerGameController.FusionPresentation.cs:159` is overwritten on the Kewne each frame.
- `kewne-color-line-history.txt`: `git log -L` shows the line was introduced by the a13e40ee baseline import (2026-12-04), before 2ba66855 (2026-12-08). A pre-2ba66855 build carries the same line.
- `MonsterTurnSpriteView.cs` (Troll view, lines 490 to 510) writes `_renderer.color` only while paralyzed, exhausted, tinted or ghosted, so the fusion tint persists and the Troll fades. This matches the TASK-043 frames.

## Retail

No retail capture or note exists in the repo or docs. The only statement is the state 9 comment in `PresentFamiliarFusion` ("both familiars fade out, each colour channel halves every tick"), which describes the port's intent. It is not retail evidence, so no retail claim is made.

## Open item

Proposed fix, pending owner agreement: stop `KewneSpriteView.LateUpdate` from writing `_renderer.color` while a fusion is playing. A code fix needs a failing test first. No fix was made under this task.
