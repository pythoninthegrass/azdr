using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AzureDreamsReimagined
{
    // Floor 40: a scripted Kewne flies up to Koh and is absorbed by Beldo; the retail script is documented in docs/Story-Events.md.
    public sealed partial class TowerGameController
    {
        private GameObject _beldoKewne;
        private int _beldoKewnePhase = -1;
        private bool _beldoKewneAbsorbed;
        private readonly List<Renderer> _beldoHiddenFamiliar = new();

        private Vector3 BeldoKewnePosition(Vector2 cell) => new(cell.x, CellPosition(_playerCell).y, cell.y);

        // Phases 0..4 of the retail callback; sets _beldoKewnePhase as it goes.
        private IEnumerator BeldoKewneApproach(int generation)
        {
            _beldoKewnePhase = -1;
            if (!_kewnePrefab || !_player) { _beldoKewnePhase = 5; yield break; }
            HideBeldoFamiliarKewne();
            var start = _playerCell + new Vector2Int(-1, 7);
            const int species = (int)AzureDreams.Core.MonsterSpecies.KEWNE;
            _beldoKewne = SpawnActor(_kewnePrefab, start, "Kewne - Beldo fusion", species: species,
                palette: FamiliarPalette(species, _familiarActor));
            if (!_beldoKewne) { _beldoKewnePhase = 5; yield break; }
            var view = _beldoKewne.GetComponent<KewneSpriteView>();
            Vector2 position = start;
            void Place() { if (_beldoKewne) _beldoKewne.transform.position = BeldoKewnePosition(position); }
            void Face(Vector2 direction) { if (view) view.Face(direction); }
            // Retail facing 0xC00: towards Beldo (-y).
            Face(Vector2.down);

            _beldoKewnePhase = 0;
            yield return BeldoWait(31);
            if (generation != _beldoGeneration) yield break;

            _beldoKewnePhase = 1; // 8 units (1/8 tile) per frame for 56 frames.
            yield return BeldoKewneFly(position, position + Vector2.down * 7f, 56, p => { position = p; Place(); });
            if (generation != _beldoGeneration) yield break;

            _beldoKewnePhase = 2;
            yield return BeldoWait(31);
            if (generation != _beldoGeneration) yield break;

            // Phase 3: facing +0x200 at frames 3 and 4 (towards Koh, +x), back at 18 and 20.
            _beldoKewnePhase = 3;
            yield return BeldoWait(3);
            Face(new Vector2(0.7071f, -0.7071f));
            yield return BeldoWait(1);
            Face(Vector2.right);
            yield return BeldoWait(14);
            Face(new Vector2(0.7071f, -0.7071f));
            yield return BeldoWait(2);
            Face(Vector2.down);
            yield return BeldoWait(10);
            if (generation != _beldoGeneration) yield break;

            // Phase 4 runs while the first page is up; the script waits only for it to begin.
            _beldoKewnePhase = 4;
            yield return BeldoKewneFly(position, position + Vector2.down * 2f, 16, p => { position = p; Place(); });
            _beldoKewnePhase = 5;
        }

        private IEnumerator BeldoKewneFly(Vector2 from, Vector2 to, int frames, System.Action<Vector2> place)
        {
            float duration = frames / RetailFrameRate;
            for (float elapsed = 0f; elapsed < duration && !_beldoSkipping; elapsed += Time.unscaledDeltaTime)
            {
                place(Vector2.Lerp(from, to, elapsed / duration));
                yield return null;
            }
            place(to);
        }

        // Phases 6..7: nine retail frames, matching the wait before the fusion pose.
        private IEnumerator BeldoKewneAbsorbed(int generation)
        {
            if (!_beldoKewne) { yield return BeldoWait(9); yield break; }
            var view = _beldoKewne.GetComponent<KewneSpriteView>();
            Vector3 from = _beldoKewne.transform.position, to = from + Vector3.right * 0.25f;
            // Phase 6 (one frame): the dart pose.
            if (view) view.PresentAttack(Vector2.right, 0f);
            yield return BeldoWait(1);
            // Phase 7: 8 frames, with the absorption effects on Beldo at frame 3.
            float duration = 8f / RetailFrameRate;
            bool effects = false;
            void SpawnAbsorptionEffects()
            {
                effects = true;
                int beldo = BeldoCreatureIndex();
                if (beldo >= 0) SpawnFx(_fxMagic, CellPosition(_creatures[beldo].Cell));
            }
            for (float elapsed = 0f; elapsed < duration && !_beldoSkipping; elapsed += Time.unscaledDeltaTime)
            {
                if (generation != _beldoGeneration) yield break;
                if (_beldoKewne) _beldoKewne.transform.position = Vector3.Lerp(from, to, elapsed / duration);
                if (view) view.PresentAttack(Vector2.right, elapsed / duration);
                if (!effects && elapsed >= 3f / RetailFrameRate) SpawnAbsorptionEffects();
                yield return null;
            }
            if (generation != _beldoGeneration) yield break;
            if (!effects) SpawnAbsorptionEffects();
            RemoveBeldoKewne();
            AbsorbPartyKewne();
            _beldoKewnePhase = 8;
        }

        private bool IsAbsorbedKewne(AzureDreams.Core.ActorRecord actor) =>
            _beldoKewneAbsorbed && actor != null && actor.Species == (byte)AzureDreams.Core.MonsterSpecies.KEWNE;

        // Kewne is now Beldo's arm: a summoned Kewne vanishes into the bag and stays unusable until the fight ends.
        private void AbsorbPartyKewne()
        {
            _beldoKewneAbsorbed = true;
            _beldoHiddenFamiliar.Clear();
            if ((_familiar || _carriedFamiliar) && IsAbsorbedKewne(_familiarActor)) PutFamiliarInBag();
            if (_blueCollarAlly?.View && IsAbsorbedKewne(_blueCollarAlly.Actor)) PutBlueCollarFamiliarInBag();
        }

        // The party's own Kewne would stand beside the scripted one, so it stays out of sight meanwhile.
        private void HideBeldoFamiliarKewne()
        {
            _beldoHiddenFamiliar.Clear();
            if (!_familiar || _familiarActor == null || _familiarActor.Species != (byte)AzureDreams.Core.MonsterSpecies.KEWNE) return;
            foreach (var renderer in _familiar.GetComponentsInChildren<Renderer>())
                if (renderer.enabled) { renderer.enabled = false; _beldoHiddenFamiliar.Add(renderer); }
        }

        private void RemoveBeldoKewne()
        {
            if (_beldoKewne) RemoveGenerated(_beldoKewne);
            _beldoKewne = null;
        }

        // End of the confrontation scene, or any reset: remove the scripted Kewne and show the familiar again.
        private void EndBeldoKewneStaging()
        {
            RemoveBeldoKewne();
            _beldoKewnePhase = -1;
            foreach (var renderer in _beldoHiddenFamiliar) if (renderer) renderer.enabled = true;
            _beldoHiddenFamiliar.Clear();
        }
    }
}
