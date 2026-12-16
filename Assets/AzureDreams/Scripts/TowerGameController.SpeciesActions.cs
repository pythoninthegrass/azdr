using System;
using System.Collections.Generic;
using AzureDreams.Core;
using UnityEngine;

namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        private const byte RockSpecies = 0x36;
        private const int RockMpCost = 4 * 256;
        private const int IceWallSpecies = 52;
        private const int SpeciesSpawnLimit = 32;
        private readonly Dictionary<ActorRecord, bool> _speciesAiRolls = new();
        private readonly Dictionary<ActorRecord, (GameObject View, Renderer[] Renderers)> _submergedActors = new();
        private readonly List<(ActorRecord Actor, Vector2Int Cell)> _pendingRocks = new();
        private readonly Dictionary<ActorRecord, bool> _manoevaDisguised = new(); // true = disguised as an item, false = as a monster
        // Egg each Viper is carrying (ate it off the floor, not yet defeated) -
        // see TryViperGrabEgg. It drops back on the floor when the Viper is defeated (Movement.cs).
        private readonly Dictionary<ActorRecord, AzureDreams.Core.DungeonItemEntry> _viperCarriedEgg = new();
        private string _speciesActionMessages;

        // Naplass's Narcolepsy and Garuda's Abduct are involuntary/hostile and never appear
        // as a command in the collar menu.
        private static bool HasSpeciesCommand(ActorRecord actor) =>
            actor != null && (IsDirectionalSpecies(actor) || (MonsterSpecies)actor.Species is
                MonsterSpecies.U_BOAT or MonsterSpecies.MANOEVA or MonsterSpecies.BALOON or MonsterSpecies.STEALTH or
                MonsterSpecies.VIPER or MonsterSpecies.BLUME);

        private string SpeciesCommandLabel(ActorRecord actor) => (MonsterSpecies)actor.Species switch
        {
            MonsterSpecies.U_BOAT => IsSubmerged(actor) ? "Surface" : "Dive",
            MonsterSpecies.VOLCANO => "Create Rock",
            MonsterSpecies.GLACIER => "Ice Boulder",
            MonsterSpecies.DREAMIN => "Hypnosis",
            MonsterSpecies.ZU => "Bark",
            MonsterSpecies.MANDARA => "Spin",
            MonsterSpecies.NOISE => "Seal Magic",
            MonsterSpecies.CYCLONE => "Cure Appetite",
            MonsterSpecies.SABER or MonsterSpecies.SNOWMAN => "Heavy Strike",
            MonsterSpecies.WEADOG => "Throw Meat",
            MonsterSpecies.BALOON => "Fly",
            MonsterSpecies.MANOEVA => "Revert Form",
            MonsterSpecies.GOLEM => "Rocket Punch",
            MonsterSpecies.TYRANT => "Berserk",
            MonsterSpecies.KILLER => "Psych Up",
            MonsterSpecies.VIPER => "Bite",
            MonsterSpecies.BLUME => "Brainwash",
            MonsterSpecies.STEALTH => IsInvisible(actor) ? "Appear" : "Vanish",
            MonsterSpecies.PICKET => "Throw up",
            _ => string.Empty
        };

        private bool IsSubmerged(ActorRecord actor) =>
            actor != null && _submergedActors.TryGetValue(actor, out var dive) && dive.View;

        private static int SpeciesDistance(Vector2Int from, Vector2Int to) =>
            Mathf.Max(Mathf.Abs(from.x - to.x), Mathf.Abs(from.y - to.y));

        // One roll per actor per player turn; CommitTowerTurn clears the cache.
        private bool RollSpeciesAiOnce(ActorRecord actor, int divisor)
        {
            if (_speciesAiRolls.TryGetValue(actor, out bool enabled)) return enabled;
            enabled = RollSpawnRange(divisor) == 0;
            _speciesAiRolls.Add(actor, enabled);
            return enabled;
        }

        // roll_actor_flag_once chances per turn. VOLCANO and GLACIER require the monster to have
        // noticed Koh (aware); U_BOAT, NAPLASS and GARUDA do not.
        private bool TryEnemySpeciesAction(CreatureState creature, bool canAct, bool aware, bool hasEngageTarget,
            Vector2Int engageCell, Vector2Int kohCell)
        {
            var actor = creature.Actor;
            var from = creature.Cell;
            int distance = SpeciesDistance(from, kohCell);
            if (IsSubmerged(actor))
            {
                // Retail mode 0 surfacing (begin_actor_exclusive_action mode 0, update_actor_turn_and_action.c):
                // spent out of MP, the turn goes to surfacing and no strike follows. A frog cannot stay under.
                if (IsFrog(actor) || MonsterExhausted(actor))
                {
                    Surface(actor, from);
                    return true;
                }
                // Retail mode 1: an engage target it can actually strike leaves action 8 pending, and
                // begin_u_boat_attack_action surfaces for free so the attack resolves the same turn
                // (leave_actor_aura_mode only clears the pending action for mode 0). Returning false lets the
                // caller's canAttack/attack planning land the single strike; the attack is neither swallowed
                // nor doubled.
                if (canAct && hasEngageTarget && !IsSacredTile(engageCell) && CanStrike(from, engageCell))
                {
                    Surface(actor, from);
                    return false;
                }
                // Retail command 0xB: still submerged, the caller plans a walk.
                return false;
            }
            if (!canAct) return false;
            var toKoh = HeadingStep(RoundedHeading(from, kohCell).Heading);
            switch ((MonsterSpecies)actor.Species)
            {
                case MonsterSpecies.U_BOAT when distance >= 2 && RollSpawnRange(8) == 0:
                    Dive(actor, creature.View, from);
                    return true;
                // Reimagined: 1 in 6 per eligible turn instead of retail's 1 in 32, so the rock is actually seen in play.
                case MonsterSpecies.VOLCANO when aware && distance == 2 && RollSpawnRange(6) == 0:
                    return TryQueueSpeciesObstacle(actor, creature.View, from, toKoh);
                case MonsterSpecies.GLACIER when aware && distance is >= 2 and <= 8 && IsAligned(from, kohCell) &&
                    !IsSacredTile(kohCell) && IceBoulderPathClear(from, kohCell) && RollSpawnRange(4) == 0:
                    return QueueIceBoulder(actor, creature.View, from, toKoh);
                case MonsterSpecies.STEALTH when aware && !IsInvisible(actor) && !_seeMonsters && RollSpeciesAiOnce(actor, 4):
                    return TryVanish(actor, creature.View, toKoh);
                case MonsterSpecies.TYRANT when aware && !IsBerserk(actor) && RollSpeciesAiOnce(actor, 32):
                    return TryBeginBerserk(actor, creature.View, toKoh);
                case MonsterSpecies.GOLEM when aware && distance is >= 2 and <= GolemPunchRange && IsAligned(from, kohCell) &&
                    !IsSacredTile(kohCell) && GolemPunchPathClear(from, kohCell) && RollSpawnRange(4) == 0:
                    return QueueGolemPunch(actor, creature.View, from, toKoh);
                case MonsterSpecies.NAPLASS when RollSpawnRange(32) == 0:
                    NaplassNarcolepsy(actor, from);
                    return true;
                case MonsterSpecies.GARUDA when RollSpawnRange(16) == 0 && TryGarudaAbduct(actor, from):
                    return true;
                case MonsterSpecies.MANOEVA when !hasEngageTarget:
                    return TryHostileManoevaDisguise(creature);
                default:
                    return false;
            }
        }

        // Garuda's Abduct: grabs an adjacent familiar (never Koh - only the two familiar "slots"
        // exist as possible targets, like the original, which scans only the ring
        // of allies and never the player's target list) and takes it to a random corner
        // of the floor, reusing the same teleport as the warp traps.
        private bool TryGarudaAbduct(ActorRecord actor, Vector2Int cell)
        {
            ActorRecord target = null;
            Vector2Int targetCell = default;
            if (_familiar && !IsSubmerged(_familiarActor) && SpeciesDistance(cell, _familiarCell) == 1)
            {
                target = _familiarActor;
                targetCell = _familiarCell;
            }
            else if (_blueCollarAlly?.View && _blueCollarAlly.Actor.Hp > 0 && !IsSubmerged(_blueCollarAlly.Actor) &&
                     SpeciesDistance(cell, _blueCollarAlly.Cell) == 1)
            {
                target = _blueCollarAlly.Actor;
                targetCell = _blueCollarAlly.Cell;
            }
            // Clay Halo 3.2, Kid/Dragon Abduct-proof; native talent bit in unit_progression.
            if (target == null || HasTalent(target, 0x00020000)) return false;
            var name = TowerCombatName(actor);
            var familiarName = TowerCombatName(target);
            AddSpeciesMessage($"{name} carries {familiarName} away!");
            WarpTrapActor(targetCell, target);
            return true;
        }

        // The familiar's floor gate and scan are remake behavior.
        private bool ManoevaCanDisguise => _floor >= 16 || InSecondTower;

        // Retail check_forward_target runs after engage-target selection and uses the variant set by spawn_manoeva.
        private bool TryHostileManoevaDisguise(CreatureState creature)
        {
            var actor = creature.Actor;
            if (creature.SpawnLevel < 10 || (actor.Flags14 & 0x20000000) != 0 ||
                _manoevaDisguised.ContainsKey(actor)) return false;

            var direction = HeadingStep(CurrentHeading(actor));
            var front = creature.Cell + direction;
            if (Mathf.Abs(TowerTileHeight(front) - TowerTileHeight(creature.Cell)) >= TowerFloorManager.TerrainBlockHeight * 2)
                return false;

            if (creature.SpawnLevel >= 20 && TryActorAt(front, actor, out var target) &&
                target.Hp > 0 && !IsSubmerged(target) &&
                target.Species is >= 1 and <= 45 && target.Species != (byte)MonsterSpecies.MANOEVA)
                CopyManoevaMonster(actor, target);
            else if (!TryCopyManoevaItem(actor, front)) return false;

            if (creature.View) creature.View.GetComponentInChildren<MonsterTurnSpriteView>()?.Face(direction);
            return true;
        }

        // While disguised, Manoeva stays put; attacking or taking damage drops the disguise.
        private bool TryManoevaDisguise(ActorRecord actor, Vector2Int cell)
        {
            foreach (var step in BellSteps)
            {
                var target = cell + step;
                int enemy = CreatureAt(target);
                if (enemy >= 0 && _creatures[enemy].Actor != actor &&
                    _creatures[enemy].Actor.Species != (byte)MonsterSpecies.MANOEVA)
                {
                    CopyManoevaMonster(actor, _creatures[enemy].Actor);
                    return true;
                }
            }
            return TryCopyManoevaItem(actor, cell);
        }

        private void CopyManoevaMonster(ActorRecord actor, ActorRecord target)
        {
            _manoevaDisguised[actor] = false;
            AddSpeciesMessage($"{TowerCombatName(actor)} copies {TowerCombatName(target)}!");
        }

        private bool TryCopyManoevaItem(ActorRecord actor, Vector2Int cell)
        {
            if (_towerItemTraps?.GetItemAt(cell) == null) return false;
            _manoevaDisguised[actor] = true;
            AddSpeciesMessage($"{TowerCombatName(actor)} disguises as the item!");
            return true;
        }

        // Attacking or taking damage restores the original form (user request). Used for both
        // wild monsters and disguised familiars.
        private bool RevertManoevaDisguise(ActorRecord actor)
        {
            if (actor == null || !_manoevaDisguised.Remove(actor)) return false;
            var name = TowerCombatName(actor);
            AddSpeciesMessage($"{name} reverts to its true form!");
            return true;
        }

        // User-requested behavior: walk onto the egg before picking it up.
        // Keep the exact item entry for the death drop, including species/heat/flags.
        private bool TryViperGrabEgg(ActorRecord actor, Vector2Int cell)
        {
            if (_viperCarriedEgg.ContainsKey(actor)) return false;
            var item = _towerItemTraps?.GetItemAt(cell);
            if (item == null || item.Kind != AzureDreams.Core.ItemKind.Egg) return false;
            item = _towerItemTraps.TakeItem(cell);
            if (item == null) return false;
            _viperCarriedEgg[actor] = item;
            if (_itemMarkers.Remove(cell, out var view) && view) RemoveGenerated(view);
            PlayRetailSound(RetailSfx.Pickup);
            AddSpeciesMessage($"{TowerCombatName(actor)} picked up the egg!");
            return true;
        }

        // Manoeva multiplies when hit and survives - an ability distinct from and
        // parallel to the copy-form one (confirmed by the user; I did not find the name of the
        // matching function in the decomp in this batch, so the exact chance (50%) and the
        // HP split (in half) are a reasonable reconstruction, not a value
        // extracted byte by byte - adjust if the user knows the exact numbers).
        // Only applies to wild Manoevas (_creatures list); a tamed Manoeva
        // (familiar/blue collar ally) does not multiply.
        // Returns the adjusted damage: when there is a split, the returned damage is reduced so
        // that the original Manoeva's final HP is exactly the half it kept.
        private int TryManoevaSplit(ActorRecord target, int damage)
        {
            if (damage <= 0 || target == null || target.Species != (byte)MonsterSpecies.MANOEVA ||
                _creatures.Count >= SpeciesSpawnLimit) return damage;
            int survivingHp = target.Hp - damage;
            if (survivingHp <= 1) return damage; // died or would be left with 1 HP - nothing to split
            int cellIndex = CreatureIndexOf(target);
            if (cellIndex < 0) return damage; // tamed Manoeva (familiar/ally) - does not multiply
            if (RollSpawnRange(2) != 0) return damage;
            var original = _creatures[cellIndex];
            Vector2Int cell = original.Cell;
            Vector2Int? openCell = null;
            foreach (var step in BellSteps)
            {
                var candidate = cell + step;
                if (_walls.Contains(candidate) || CreatureAt(candidate) >= 0 || candidate == _playerCell ||
                    candidate == _stairCell || (_familiar && candidate == _familiarCell) ||
                    _towerItemTraps?.GetItemAt(candidate) != null) continue;
                openCell = candidate;
                break;
            }
            if (openCell == null) return damage; // no free space next to it - does not multiply
            int half = Mathf.Max(1, survivingHp / 2);
            SpawnManagedCreature(openCell.Value, AzureDreams.Core.MonsterSpecies.MANOEVA,
                levelOverride: target.Level, allowSpawnSleep: false);
            int cloneIndex = _creatures.Count - 1;
            var clone = _creatures[cloneIndex];
            clone.SpawnLevel = original.SpawnLevel;
            clone.Actor.Hp = StatByte(half);
            clone.Health = half;
            _creatures[cloneIndex] = clone;
            AddSpeciesMessage($"{TowerCombatName(target)} splits in two!");
            return target.Hp - half; // damage adjusted so the final HP is exactly 'half'
        }

        // Naplass's Narcolepsy: 1 in 32 chance per turn to doze off on its own,
        // needing no target or line of sight (like the original game - see
        // start_naplass_status_action.c in the decomp). Reuses the generic status immunity
        // gate in Status(), so any Sleep-proof talent
        // Naplass may get in the future keeps working.
        private void NaplassNarcolepsy(ActorRecord actor, Vector2Int cell)
        {
            SpawnFx(_fxMagic, CellPosition(cell));
            var name = TowerCombatName(actor);
            AddSpeciesMessage($"{name} nods off.");
            Status(actor, StatusId.SLEEP, 4);
        }

        private void Dive(ActorRecord actor, GameObject view, Vector2Int cell)
        {
            var renderers = Array.FindAll(view.GetComponentsInChildren<Renderer>(), renderer => renderer.enabled);
            foreach (var renderer in renderers) renderer.enabled = false;
            _submergedActors[actor] = (view, renderers);
            // Reimagined: a black puddle with the periscope up marks where it is (added after the renderer list so it stays visible).
            UBoatPuddleView.Create(view.transform, CellPosition(cell) - Vector3.up * 0.55f);
            SpawnFx(_fxMagic, CellPosition(cell));
            var name = TowerCombatName(actor);
            AddSpeciesMessage($"{name} dives underground.");
        }

        private void Surface(ActorRecord actor, Vector2Int cell)
        {
            if (!_submergedActors.Remove(actor, out var dive)) return;
            foreach (var renderer in dive.Renderers)
                if (renderer) renderer.enabled = true;
            if (dive.View) UBoatPuddleView.Remove(dive.View.transform);
            SpawnFx(_fxMagic, CellPosition(cell));
            var name = TowerCombatName(actor);
            AddSpeciesMessage($"{name} surfaces.");
        }

        private bool IsOpenSpeciesTile(Vector2Int cell) =>
            InsideMap(cell) && !_walls.Contains(cell) && !_npcCells.Contains(cell) && cell != _stairCell &&
            !BellCellOccupied(cell) && !IsSacredTile(cell) && !_itemMarkers.ContainsKey(cell) &&
            (!_hasLoot || cell != _lootCell);

        private bool CanCreateRockAt(Vector2Int from, Vector2Int direction) =>
            direction != Vector2Int.zero && HasThrowPassage(from, direction) && IsOpenSpeciesTile(from + direction);

        // Volcano stone (monster 0x36), 4 MP.
        private bool TryQueueSpeciesObstacle(ActorRecord actor, GameObject view, Vector2Int from, Vector2Int direction)
        {
            var cell = from + direction;
            int cost = ConservedMpCost(actor, RockMpCost) * (_doubleMpCost.ContainsKey(actor) ? 2 : 1);
            if (!CanCreateRockAt(from, direction) ||
                // Retail never compares MP with the cost (spend_actor_mp only needs MP left); only a player-ordered familiar must afford it.
                (!_mpProtection.ContainsKey(actor) && (CreatureIndexOf(actor) >= 0 ? actor.MpRaw == 0 : actor.MpRaw < cost)) ||
                _pendingRocks.Exists(pending => pending.Cell == cell)) return false;
            _pendingRocks.Add((actor, cell));
            QueueMonsterSpriteAction(view, direction, casting: true, sound: (RetailSfx)0x80C);
            return true;
        }

        private void ResolveSpeciesObstacles()
        {
            foreach (var (caster, cell) in _pendingRocks)
            {
                if (!IsOpenSpeciesTile(cell)) continue;
                if (_creatures.Count + _thrownEggs.Count >= SpeciesSpawnLimit ||
                    !SpendMonsterMp(caster, RockMpCost)) continue;
                var name = TowerCombatName(caster);
                var actor = CreateTowerEnemy((MonsterSpecies)RockSpecies, out _, 1, allowSpawnSleep: false);
                actor.MaxHp = actor.Hp = StatByte(actor.MaxHp + caster.Level * 2 + RollSpawnRange(4));
                SetActorCell(actor, cell);
                var view = CreateMarker(cell, "Volcano Rock", _wallMaterial, PrimitiveType.Sphere, 0.78f, 0.39f);
                view.AddComponent<TowerObstacleArtView>().Initialize(false);
                _creatures.Add(new CreatureState { Actor = actor, Cell = cell, Health = actor.Hp, View = view });
                SpawnFx(AssetMode.Load<GameObject>("FX/FX_Smoke"), CellPosition(cell) + Vector3.up * 0.4f);
                AddSpeciesMessage($"{name} created a rock.");
            }
            _pendingRocks.Clear();
            ResolveSpeciesEffects();
        }

        private GameObject CreateIceView(Vector2Int cell, string objectName, out float lift)
        {
            lift = 0.5f;
            var prefab = RegisteredMonsterPrefab(IceWallSpecies);
            if (prefab)
            {
                var registered = Spawn(prefab, cell, objectName);
                registered.AddComponent<GlacierIceArtView>().Configure();
                return registered;
            }
            // The retail sprite is not decoded yet. Keep the ice distinct from the rock and floor.
            var position = CellPosition(cell) + Vector3.up * 0.45f;
            var view = CreatePrimitive(PrimitiveType.Cube, objectName, position,
                new Vector3(0.82f, 0.90f, 0.76f), null, false);
            var tint = new MaterialPropertyBlock();
            var iceColor = new Color(0.43f, 0.76f, 0.96f);
            tint.SetColor("_BaseColor", iceColor);
            tint.SetColor("_Color", iceColor);
            view.GetComponent<Renderer>().SetPropertyBlock(tint);
            // CellPosition includes Koh's .55 foot offset; ground the HD mesh only.
            view.AddComponent<TowerObstacleArtView>().Initialize(true, -0.55f);
            return view;
        }

        private void RevealStarGlassesTargets()
        {
            RevealMonsters();
            _seeElevator = true;
            ActivateSeeAllLoupe();
            RevealTowerTraps();
        }

        private bool TryScoutTowerFloor(ActorRecord actor, GameObject view, Vector2Int direction)
        {
            const int cost = 16 * 256;
            int effectiveCost = ConservedMpCost(actor, cost) * (_doubleMpCost.ContainsKey(actor) ? 2 : 1);
            if ((!_mpProtection.ContainsKey(actor) && actor.MpRaw < effectiveCost) ||
                !SpendMonsterMp(actor, cost)) return false;
            QueueMonsterSpriteAction(view, direction, casting: true);
            RevealStarGlassesTargets();
            string name = TowerCombatName(actor);
            AddSpeciesMessage($"{name} scouted the floor.");
            return true;
        }

        private bool TryRecycleThrownItem(ActorRecord target, Vector2Int impact)
        {
            if (target == null || target.Species != (byte)MonsterSpecies.BARONG || target.Hp == 0 ||
                target.MpRaw == 0 || IsFrog(target)) return false;

            // Recycle is triggered by the impact even with less than 5 MP remaining.
            Leveling.SpendActorMpRaw(target, ConservedMpCost(target, 5 * 256));
            var item = RollBarongItem();
            if (DropTowerReward(impact, item))
            {
                SpawnFx(_fxMagic, CellPosition(impact));
                string name = TowerCombatName(target);
                string itemName = InventoryItemName(item);
                AddSpeciesMessage($"{name} spat out {itemName}.");
            }
            else AddSpeciesMessage("There is no room for the recycled item.");
            return true;
        }

        private DungeonItemEntry RollBarongItem()
        {
            var choices = new List<(byte Kind, byte Id)>();
            foreach (var entry in InventoryText.Entries)
            {
                byte kind = (byte)entry.kind;
                byte id = (byte)entry.id;
                // Ordinary tower categories. Quest items, collars and town merchandise are outside these ranges.
                bool eligible = kind switch
                {
                    ItemKind.Herb => id is >= 1 and <= 14 and not 8,
                    ItemKind.Sword => id is >= 1 and <= 15 and not SeraphimKeepsake and not SeraphimSword,
                    ItemKind.Wand => id is >= 1 and <= 9,
                    ItemKind.Shield => id is >= 1 and <= 11,
                    ItemKind.Fruit or ItemKind.Seed or ItemKind.Ball or ItemKind.Scroll or ItemKind.Crystal or
                    ItemKind.Bell or ItemKind.Glasses or ItemKind.Loupe or ItemKind.Sand or ItemKind.Coin => true,
                    _ => false
                };
                if (eligible) choices.Add((kind, id));
            }
            if (GetEggCatalog()?.floors is { } floors)
            {
                var species = new SortedSet<int>();
                foreach (var floor in floors)
                    if (floor.choices != null)
                        foreach (var choice in floor.choices)
                            if (choice.weight > 0 && IsRandomTowerEggSpecies(choice.species))
                                species.Add(choice.species);
                foreach (int id in species) choices.Add((MonsterEgg.Kind, (byte)id));
            }

            if (choices.Count == 0) return ItemSystem.CreateFloorItem(1, ItemKind.Herb, 20);
            var (itemKind, subtype) = choices[RollSpawnRange(choices.Count)];
            if (itemKind == MonsterEgg.Kind) return MonsterEgg.Create(subtype, identified: false);
            if (itemKind is ItemKind.Sword or ItemKind.Wand or ItemKind.Shield)
                return TowerItemTrapManager.CreateTowerEquipment(itemKind, subtype, RollSpawnRange(1024));
            sbyte param = itemKind switch
            {
                ItemKind.Ball => subtype == 17 ? (sbyte)1 : (sbyte)(4 + RollSpawnRange(4)),
                ItemKind.Coin => 10,
                _ => 0
            };
            return ItemSystem.CreateFloorItem(subtype, itemKind, param);
        }

        private void AddSpeciesMessage(string message) =>
            _speciesActionMessages = JoinTowerMessages(_speciesActionMessages, message);

        private void ResetSpeciesActions()
        {
            _actorMinds.Clear();
            _submergedActors.Clear();
            _speciesAiRolls.Clear();
            _pendingRocks.Clear();
            _pendingSpeciesEffects.Clear();
            _pendingIceBoulders.Clear();
            _manoevaDisguised.Clear();
            _invisibleActors.Clear();
            _berserkTurns.Clear();
            _viperCarriedEgg.Clear();
            _enemyStolenItems.Clear();
            _picketCarriedItems.Clear();
            _pendingEnemyThefts.Clear();
            _thiefFollowUps.Clear();
            _thiefMidCells.Clear();
            _speciesActionMessages = null;
        }
    }
}
