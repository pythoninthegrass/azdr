using System.Collections.Generic;
using AzureDreams.Core;
using UnityEngine;

namespace AzureDreamsReimagined
{
    // Comando manual do Picket (especie 32): "Throw up" enquanto carrega um item roubado, 2 MP
    // (0x200, ver monster/picket/update_picket_dash_and_retreat.c e show_picket_held_item.c).
    // "Steal something" fica de fora: nenhum inimigo carrega itens no remake, e o roubo selvagem
    // so tira da bolsa do Koh. Sem Steal nenhum item chega aqui, entao o Picket nao tem linha no menu.
    public sealed partial class TowerGameController
    {
        // MP cobrado pelo comando; o mesmo valor ja e gasto pela selvagem no fim do roubo.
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
                AddSpeciesMessage(T("There is no room for the thrown item.", "Não há espaço para o item."));
                return true;
            }
            _picketCarriedItems.Remove(actor);
            PlayRetailSound(RetailSfx.PicketDash);
            AddSpeciesMessage(T($"{TowerCombatName(actor)} threw up {InventoryItemName(item)}!",
                $"{TowerCombatName(actor)} vomitou {InventoryItemName(item)}!"));
            return true;
        }
    }
}