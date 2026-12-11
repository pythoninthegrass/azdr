using System.Collections.Generic;
using AzureDreams.Core;
using UnityEngine;

namespace AzureDreamsReimagined
{
    // Picket manual command (species 32): "Throw up" while carrying a stolen item, 2 MP
    // (0x200, see monster/picket/update_picket_dash_and_retreat.c and show_picket_held_item.c).
    // "Steal something" is left out: no enemy carries items in the remake, and wild stealing
    // only takes from Koh's bag. Without Steal no item gets here, so Picket has no menu line.
    public sealed partial class TowerGameController
    {
        // MP charged by the command; the same value is already spent by the wild one at the end of the theft.
        private const int PicketCommandMpRaw = 512;

        private readonly Dictionary<ActorRecord, DungeonItemEntry> _picketCarriedItems = new();

        // Throw up: vomit the carried item on the familiar's own tile. The native projectile
        // is not ported; the drop is the remake-side simplification (see DECISIONS-TASK-015.04).
        private bool TryPicketThrowUp(ActorRecord actor, GameObject view)
        {
            if (actor == null || !_picketCarriedItems.TryGetValue(actor, out var item)) return false;
            if (!TryActorCell(actor, out var cell)) return false;
            if (!SpendMonsterMp(actor, PicketCommandMpRaw)) return false;
            if (!DropTowerReward(cell, item))
            {
                AddSpeciesMessage("There is no room for the thrown item.");
                return true;
            }
            _picketCarriedItems.Remove(actor);
            PlayRetailSound(RetailSfx.PicketDash);
            AddSpeciesMessage($"{TowerCombatName(actor)} threw up {InventoryItemName(item)}!");
            return true;
        }
    }
}