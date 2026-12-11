using System.Collections.Generic;
using AzureDreams.Core;
using UnityEngine;

namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        private const int BlastTrapCenterPower = 12;
        private const int BlastTrapArmPower = 6;
        private const int BlastTrapArmLength = 8;
        private static readonly Vector2Int[] BlastTrapArmDirections =
        {
            Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down
        };

        // Retail create_five_part_target_effect: the center, then four cardinal arms of eight tiles that ignore walls.
        private static List<(Vector2Int Cell, int Power)> BlastTrapPattern(Vector2Int center)
        {
            var pattern = new List<(Vector2Int Cell, int Power)>(1 + 4 * BlastTrapArmLength) { (center, BlastTrapCenterPower) };
            foreach (var direction in BlastTrapArmDirections)
                for (int step = 1; step <= BlastTrapArmLength; step++)
                    pattern.Add((center + direction * step, BlastTrapArmPower));
            return pattern;
        }

        private List<(Vector2Int Cell, int Power)> BlastTrapHits(Vector2Int center)
        {
            var hits = BlastTrapPattern(center);
            hits.RemoveAll(hit => !InsideMap(hit.Cell));
            return hits;
        }

        // Every blast hit uses the player's level and the Fire element (retail element mask 9), whoever the victim is.
        private bool DamageFromBlast(ActorRecord victim, int power) =>
            DamageFromTrap(victim, power, "a Bomb trap", _playerActor.Level, Element.Fire);

        private bool ResolveBlastTrap(Vector2Int center)
        {
            bool hit = false;
            foreach (var (cell, power) in BlastTrapHits(center))
            {
                _towerItemTraps?.TakeItem(cell);
                ConsumeFloorMarker(_itemMarkers, cell);
                if (_hasLoot && _lootCell == cell)
                {
                    _hasLoot = false;
                    if (_salvageMarker) RemoveGenerated(_salvageMarker);
                    _salvageMarker = null;
                }
                if (cell != center) ClearTrapAt(cell);
                if (cell == _playerCell) hit |= DamageFromBlast(_playerActor, power);
                if (_familiar && cell == _familiarCell) hit |= DamageFromBlast(_familiarActor, power);
                int enemy = CreatureAt(cell);
                if (enemy >= 0) hit |= DamageFromBlast(_creatures[enemy].Actor, power);
                foreach (var ally in _thrownEggs)
                    if (ally.View && ally.Cell == cell)
                        hit |= DamageFromBlast(ally.Actor, power);
            }
            return hit;
        }

        // Retail zeroes the floor object on a tile the blast reaches; a trap is the AZDR floor object.
        private void ClearTrapAt(Vector2Int cell)
        {
            if (_towerItemTraps != null) _towerItemTraps.RemoveTrapAt(cell);
            else _demoTraps.Remove(cell);
            ConsumeFloorMarker(_trapMarkers, cell);
            _sprungGoUpTraps.Remove(cell);
        }
    }
}
