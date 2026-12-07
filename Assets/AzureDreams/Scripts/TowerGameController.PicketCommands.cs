using System.Collections.Generic;
using AzureDreams.Core;
using UnityEngine;

namespace AzureDreamsReimagined
{
    // Comando manual do Picket (especie 32): "Steal something" com as maos vazias e
    // "Throw up" enquanto carrega um item roubado, ambos 2 MP (0x200, ver
    // monster/picket/update_picket_dash_and_retreat.c e show_picket_held_item.c).
    public sealed partial class TowerGameController
    {
        // MP cobrado nos dois comandos; o mesmo valor ja e gasto pela selvagem no fim do roubo.
        private const int PicketCommandMpRaw = 512;

        private readonly Dictionary<ActorRecord, DungeonItemEntry> _picketCarriedItems = new();

        // O menu do remake mostra um comando por especie, entao o rotulo acompanha o estado:
        // "Throw up" so enquanto o Picket carrega o item roubado (padrao STEALTH/U_BOAT).
        private bool IsPicketHoldingItem(ActorRecord actor) => actor != null &&
            actor.Species == (byte)MonsterSpecies.PICKET && _picketCarriedItems.ContainsKey(actor);

        // Steal: same source as the wild theft (_runInventory.DungeonItems), the same
        // steal-proof guard, and the native 2 MP spend once the item leaves the bag.
        private bool TryPicketSteal(ActorRecord actor, GameObject view)
        {
            if (actor == null || _picketCarriedItems.ContainsKey(actor)) return false;
            var items = _runInventory?.DungeonItems;
            if (items == null || items.Count == 0) return false;
            if (IsTraitProtected(_playerActor, StealProofTalent)) return false;
            // Spend the MP before touching the bag: SpendMonsterMp refuses only an exhausted
            // familiar, and a failed spend must not consume an item at all.
            if (!SpendMonsterMp(actor, PicketCommandMpRaw)) return false;
            int index = RollSpawnRange(items.Count);
            var item = items[index];
            if (!CanEnemyStealItem(item) || !_runInventory.ConsumeDungeonItem(index, item.Kind)) return true;
            _picketCarriedItems[actor] = item;
            PlayRetailSound(RetailSfx.PicketDash);
            AddSpeciesMessage(T($"{TowerCombatName(actor)} stole {InventoryItemName(item)}!",
                $"{TowerCombatName(actor)} roubou {InventoryItemName(item)}!"));
            return true;
        }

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

        private void DropPicketCarriedItem(ActorRecord actor, Vector2Int cell)
        {
            if (_picketCarriedItems.TryGetValue(actor, out var item) && DropTowerReward(cell, item))
                _picketCarriedItems.Remove(actor);
        }
    }
}