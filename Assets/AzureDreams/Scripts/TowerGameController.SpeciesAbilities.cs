using System;
using System.Collections;
using System.Collections.Generic;
using AzureDreams.Core;
using UnityEngine;

namespace AzureDreamsReimagined
{
    // Species abilities checked against dungeon/actor/select_creature_action_and_target.c and
    // the dungeon/monster/* files. The original's roll_actor_flag_once(N) chances are
    // 1/N per turn. Adaptation: the original looks at the square the monster is facing; here
    // the adjacent target it chose (or a familiar in reach) counts.
    public sealed partial class TowerGameController
    {
        private const byte MeatItemId = 6;
        private const int LowMpThreshold = 64;      // has_low_actor_mp
        private const int MeatMpGain = 10;          // feed_actor_restore_mp: +0xA00
        private const int MeatThrowTiles = 3;
        private const int HypnosisRange = 16;
        private const int SleepSpellCue = 37;       // LaSleep: reuses the sleep visual
        private const sbyte SpeciesStatusTurns = 16;
        private const int HeightRiseLimit = 32;
        private const int BiteMpRaw = 256;   // native plain attack spend_actor_mp(actor, 0x100)

        private readonly struct SpeciesTarget
        {
            internal readonly ActorRecord Actor;
            internal readonly Vector2Int Cell;
            internal SpeciesTarget(ActorRecord actor, Vector2Int cell) { Actor = actor; Cell = cell; }
        }

        // Effects applied after the turn's damage: whoever was defeated does not finish the action.
        private readonly List<(ActorRecord Caster, Action Effect)> _pendingSpeciesEffects = new();
        // Glacier ice balls: resolved together with the damage, already at the final positions.
        private readonly List<(ActorRecord Caster, Vector2Int Direction)> _pendingIceBoulders = new();
        private readonly List<(int Spell, int Level)> _speciesSpellScratch = new(MaxFamiliarSpells);

        // ----- Wild monsters -----------------------------------------------------------------

        /// <summary>true = the monster used the species ability and spent its turn.</summary>
        private bool TryWildSpeciesAbility(CreatureState creature, bool aware, ActorRecord target,
            Vector2Int targetCell, Vector2Int kohCell)
        {
            var actor = creature.Actor;
            var view = creature.View;
            var from = creature.Cell;
            bool facing = target != null && CanStrike(from, targetCell) && !IsSacredTile(targetCell);
            var toTarget = targetCell - from;
            switch ((MonsterSpecies)actor.Species)
            {
                case MonsterSpecies.DREAMIN:
                    return facing && !Combat.HasStatus(target, StatusId.SLEEP) && RollSpawnRange(2) == 0 &&
                        QueueHypnosis(actor, view, from, toTarget, new SpeciesTarget(target, targetCell));
                case MonsterSpecies.ZU:
                    return facing && !Combat.HasStatus(target, StatusId.PARALYSIS) && RollSpawnRange(2) == 0 &&
                        QueueZuRoar(actor, view, toTarget, target);
                case MonsterSpecies.MANDARA:
                    return facing && !Combat.HasStatus(target, StatusId.CONFUSION) && RollSpawnRange(16) == 0 &&
                        QueueMandaraSpin(actor, view, from, new SpeciesTarget(target, targetCell));
                case MonsterSpecies.NOISE:
                    return RollSpawnRange(16) == 0 &&
                        TryAdjacentPartyFamiliar(from, HasAnySpell, out var singer) &&
                        QueueMagicBind(actor, view, singer.Cell - from, singer.Actor);
                case MonsterSpecies.CYCLONE:
                    return RollSpawnRange(8) == 0 &&
                        TryAdjacentPartyFamiliar(from, ally => !Combat.HasStatus(ally, StatusId.PARALYSIS), out var hungry) &&
                        QueueAnorexia(actor, view, hungry.Cell - from, hungry.Actor);
                case MonsterSpecies.BLUME:
                    return RollSpawnRange(4) == 0 &&
                        TryAdjacentPartyFamiliar(from, ally => !Combat.HasStatus(ally, StatusId.BRAINWASH), out var puppet) &&
                        Mathf.Abs(TowerTileHeight(puppet.Cell) - TowerTileHeight(from)) <= HeightRiseLimit &&
                        QueueBrainwash(actor, view, puppet.Cell - from, puppet.Actor);
                case MonsterSpecies.BALOON:
                    return TileDistance(from, kohCell) == 1 && CanStrike(from, kohCell) &&
                        NeedsHealing(creature.Health, actor.MaxHp, actor.Level) && RollSpawnRange(16) == 0 &&
                        QueueBaloonFlight(actor, view, kohCell - from);
                case MonsterSpecies.SABER:
                case MonsterSpecies.SNOWMAN:
                    return TryFindAdjacentObstacle(actor, from, out var obstacle) &&
                        QueueObstacleBreak(actor, view, from, obstacle);
                case MonsterSpecies.WEADOG:
                    return aware && RollSpawnRange(32) == 0 && ActorRoomAt(from) >= 0 && AnyPartyFamiliarWithLowMp() &&
                        QueueMeatThrow(actor, view, from, HeadingStep(RoundedHeading(from, kohCell).Heading));
                default:
                    return false;
            }
        }

        // ----- Familiar species command ------------------------------------------------------

        private static bool IsDirectionalSpecies(ActorRecord actor) =>
            actor != null && (MonsterSpecies)actor.Species is MonsterSpecies.VOLCANO or MonsterSpecies.GLACIER or
                MonsterSpecies.DREAMIN or MonsterSpecies.ZU or MonsterSpecies.MANDARA or MonsterSpecies.NOISE or
                MonsterSpecies.CYCLONE or MonsterSpecies.SABER or MonsterSpecies.SNOWMAN or MonsterSpecies.WEADOG or
                MonsterSpecies.GOLEM or MonsterSpecies.TYRANT or MonsterSpecies.KILLER;

        private bool CanAimSpecies(ActorRecord actor, Vector2Int from, Vector2Int direction)
        {
            if (direction == Vector2Int.zero || !InsideMap(from + direction)) return false;
            return (MonsterSpecies)actor.Species switch
            {
                MonsterSpecies.VOLCANO => CanCreateRockAt(from, direction),
                MonsterSpecies.GLACIER => IceBoulderStep(from, direction),
                _ => true
            };
        }

        /// <summary>Abilities ported in this file; false = the species is not handled here.</summary>
        private bool TryFamiliarSpeciesAbility(ActorRecord actor, GameObject view, Vector2Int from, Vector2Int direction)
        {
            var front = from + direction;
            bool used;
            switch ((MonsterSpecies)actor.Species)
            {
                case MonsterSpecies.GLACIER:
                    used = QueueIceBoulder(actor, view, from, direction);
                    break;
                case MonsterSpecies.DREAMIN:
                    used = QueueHypnosis(actor, view, from, direction, FirstActorAlong(actor, from, direction, HypnosisRange));
                    break;
                case MonsterSpecies.ZU:
                    used = TryActorAt(front, actor, out var barked) && CanStrike(from, front) &&
                        QueueZuRoar(actor, view, direction, barked);
                    break;
                case MonsterSpecies.MANDARA:
                    used = TryActorAt(front, actor, out var spun) && CanStrike(from, front) &&
                        QueueMandaraSpin(actor, view, from, new SpeciesTarget(spun, front));
                    break;
                case MonsterSpecies.NOISE:
                    used = TryActorAt(front, actor, out var muted) && CanStrike(from, front) && HasAnySpell(muted) &&
                        QueueMagicBind(actor, view, direction, muted);
                    break;
                case MonsterSpecies.CYCLONE:
                    used = TryActorAt(front, actor, out var patient) && CanStrike(from, front) &&
                        Combat.HasStatus(patient, StatusId.ANOREXIA) && QueueAnorexiaCure(actor, view, direction, patient);
                    break;
                case MonsterSpecies.SABER:
                case MonsterSpecies.SNOWMAN:
                    used = QueueObstacleBreak(actor, view, from, front) || QueueHeavyStrike(actor, view, from, direction);
                    break;
                case MonsterSpecies.WEADOG:
                    used = QueueMeatThrow(actor, view, from, direction);
                    break;
                case MonsterSpecies.GOLEM:
                    used = QueueGolemPunch(actor, view, from, direction);
                    break;
                case MonsterSpecies.TYRANT:
                    used = QueueHeavyStrike(actor, view, from, direction, BerserkMp, 0x809, BerserkNum, BerserkDen,
                        "went berserk!");
                    break;
                case MonsterSpecies.KILLER:
                    used = QueueHeavyStrike(actor, view, from, direction, PsychedMp, 0x606, PsychedNum, PsychedDen,
                        "revealed its true power!");
                    break;
                case MonsterSpecies.VIPER:
                    used = TryFamiliarBite(actor, view, from, direction);
                    break;
                case MonsterSpecies.BLUME:
                    used = TryFamiliarBrainwash(actor, view, from);
                    break;
                case MonsterSpecies.STEALTH:
                    if (IsInvisible(actor)) { RevealActor(actor); used = true; }
                    else used = TryVanish(actor, view, direction == Vector2Int.zero ? _towerFacing : direction);
                    break;
                case MonsterSpecies.PICKET:
                    used = TryPicketThrowUp(actor, view);
                    break;
                case MonsterSpecies.BALOON:
                    used = QueueBaloonFlight(actor, view, direction == Vector2Int.zero ? _towerFacing : direction);
                    break;
                default:
                    return false;
            }
            if (!used)
                AddSpeciesMessage("The familiar could not use that ability.");
            return true;
        }

        // ----- Habilidades -------------------------------------------------------------------

        // Spends the MP (as in the original, having any is enough), shows the gesture and schedules the effect.
        private bool QueueSpeciesAbility(ActorRecord caster, GameObject view, Vector2Int direction, int mp,
            int sound, bool casting, Action effect)
        {
            if (!SpendMonsterMp(caster, mp * 256)) return false;
            RevertManoevaDisguise(caster);
            QueueMonsterSpriteAction(view, direction, casting: casting, sound: (RetailSfx)sound);
            if (effect != null) _pendingSpeciesEffects.Add((caster, effect));
            return true;
        }

        private bool QueueHypnosis(ActorRecord caster, GameObject view, Vector2Int from, Vector2Int direction,
            SpeciesTarget target)
        {
            var name = TowerCombatName(caster);
            if (!QueueSpeciesAbility(caster, view, direction, 12, 0x812, true, () =>
                {
                    AddSpeciesMessage($"{name} used hypnosis.");
                    if (target.Actor != null)
                        InflictByLuck(target.Actor, StatusId.SLEEP, 8, SpeciesStatusTurns,
                            "fell asleep");
                })) return false;
            // Reimagined: no thrown orb for hypnosis; the swinging pocket watch (MonsterTurnSpriteView.DreaminWatch.cs) is the whole cue.
            return true;
        }

        // Zu's roar: roar-proof targets do not feel it; a group familiar switches to a more
        // passive AI; Koh, monsters and familiars on Wait can be paralyzed.
        private bool QueueZuRoar(ActorRecord caster, GameObject view, Vector2Int direction, ActorRecord target)
        {
            var name = TowerCombatName(caster);
            return QueueSpeciesAbility(caster, view, direction, 8, 0x815, true, () =>
            {
                if (target.Hp == 0) return;
                var victim = TowerCombatName(target);
                AddSpeciesMessage($"{name} barked loudly.");
                if (IsTraitProtected(target, RoarProofTalent))
                {
                    // Retail D_800E18F5.
                    AddSpeciesMessage($"{victim} was not affected by the barking.");
                    return;
                }
                if (TryMakeFamiliarPassive(target))
                {
                    // Retail D_800E195C.
                    AddSpeciesMessage($"{victim}'s behaviour changed!");
                    return;
                }
                InflictByLuck(target, StatusId.PARALYSIS, 16, SpeciesStatusTurns, "was paralyzed");
            });
        }

        // Original: AI byte +1 (0 aggressive ... 4 wait). The mapping to the remake's menu is
        // inferred: Aggressive > Direct > Support > Follow > Wait; Mix Magic > Follow.
        private bool TryMakeFamiliarPassive(ActorRecord target)
        {
            bool red = _familiar && target == _familiarActor;
            if (!red && target != _blueCollarAlly?.Actor) return false;
            var current = red && _familiarWaiting ? FamiliarAi.Wait : OrdersFor(target).Ai;
            if (current == FamiliarAi.Wait) return false;
            SetFamiliarAi(target, current switch
            {
                FamiliarAi.Aggressive => FamiliarAi.Direct,
                FamiliarAi.Direct => FamiliarAi.Support,
                FamiliarAi.Support => FamiliarAi.Follow,
                FamiliarAi.MixMagic => FamiliarAi.Follow,
                _ => FamiliarAi.Wait
            });
            return true;
        }

        private bool QueueMandaraSpin(ActorRecord caster, GameObject view, Vector2Int from, SpeciesTarget target)
        {
            var name = TowerCombatName(caster);
            if (!QueueSpeciesAbility(caster, view, target.Cell - from, 8, 0x60A, true, () =>
                {
                    if (target.Actor.Hp == 0) return;
                    AddSpeciesMessage($"{name} spun {TowerCombatName(target.Actor)} around.");
                    if (target.Actor == _playerActor)
                    {
                        _towerFacing = RollTowerDirection(allowDiagonals: true);
                        if (_kohSprite) _kohSprite.SetFacing(_towerFacing);
                    }
                    else MindOf(target.Actor).Heading = RollActorRange(8);
                    InflictByLuck(target.Actor, StatusId.CONFUSION, 40, SpeciesStatusTurns,
                        "became confused");
                })) return false;
            QueueSpellCue(0, UnitElement(caster), from, target.Cell); // 0 = spin without a spell
            return true;
        }

        // Bite: the native Viper attack (plain strike plus roll_actor_stack_split), aimed at the
        // enemy in the ordered direction and, failing that, at the nearest enemy in reach.
        private bool TryFamiliarBite(ActorRecord actor, GameObject view, Vector2Int from, Vector2Int direction)
        {
            var front = direction == Vector2Int.zero ? from : from + direction;
            if (CreatureAt(front) >= 0 && CanStrike(from, front)) return QueueViperStrike(actor, view, from, front);
            for (int heading = 0; heading < 8; heading++)
            {
                var cell = from + HeadingStep(heading);
                if (CreatureAt(cell) >= 0 && CanStrike(from, cell)) return QueueViperStrike(actor, view, from, cell);
            }
            AddSpeciesMessage("The familiar could not find anything to bite.");
            return false;
        }

        // The native hint, "Decreases HP with poison.", does not match the code: the hit lowers ATK
        // (MonsterTraits). Only the plain attack cost is ported here; the hit itself is reused.
        private bool QueueViperStrike(ActorRecord actor, GameObject view, Vector2Int from, Vector2Int cell)
        {
            int enemy = CreatureAt(cell);
            // Retail spends whatever MP is left; only a player-ordered familiar must afford the cost.
            if (actor.MpRaw < BiteMpRaw && !_mpProtection.ContainsKey(actor)) return false;
            if (!SpendMonsterMp(actor, BiteMpRaw)) return false;
            RevertManoevaDisguise(actor);
            QueueMonsterSpriteAction(view, cell - from);
            if (enemy < 0) return true;
            // The contact hit is what queues the ATK roll (QueueCreatureDamage -> QueueViperAttackDown).
            QueueCreatureDamage(actor, enemy, WithItemCombatEffects(actor, FamiliarWeaponDamage(),
                _creatures[enemy].Actor, from, cell), contact: true);
            return true;
        }

        private bool QueueMagicBind(ActorRecord caster, GameObject view, Vector2Int direction, ActorRecord target)
        {
            int level = caster.Level;
            return QueueSpeciesAbility(caster, view, direction, 4, 0x80D, true, () =>
                InflictByLuck(target, StatusId.MAGIC_BIND, level * 4, level / 4 + 16,
                    "had its magic sealed"));
        }

        private bool QueueAnorexia(ActorRecord caster, GameObject view, Vector2Int direction, ActorRecord target)
        {
            int level = caster.Level;
            if (!QueueSpeciesAbility(caster, view, direction, 4, 0x708, true, () =>
                    InflictByLuck(target, StatusId.ANOREXIA, 16, level / 4 + 32 + RollSpawnRange(4),
                        "lost its appetite"))) return false;
            if (TryActorCell(caster, out var from) && TryActorCell(target, out var to))
                QueueSpellCue(0, UnitElement(caster), from, to, cycloneSmoke: true);
            return true;
        }

        private bool QueueAnorexiaCure(ActorRecord caster, GameObject view, Vector2Int direction, ActorRecord target) =>
            QueueSpeciesAbility(caster, view, direction, 4, 0x708, true, () =>
            {
                if (target.Hp == 0) return;
                Status(target, StatusId.ANOREXIA, 0);
                AddSpeciesMessage($"{TowerCombatName(target)} got its appetite back.");
            });

        // Brainwash: rand % attacker luck + level/4 >= 48.
        private bool QueueBrainwash(ActorRecord caster, GameObject view, Vector2Int direction, ActorRecord target)
        {
            int bonus = caster.Level / 4;
            return QueueSpeciesAbility(caster, view, direction, 16, (int)RetailSfx.Spell, true, () =>
            {
                if (target.Hp == 0) return;
                int luck = caster.Luck;
                if ((luck > 0 ? RollSpawnRange(luck) : 0) + bonus < 48 ||
                    !InflictSpeciesStatus(target, StatusId.BRAINWASH, SpeciesStatusTurns))
                    AddSpeciesMessage($"{TowerCombatName(target)} resisted.");
                else
                    AddSpeciesMessage($"{TowerCombatName(target)} was brainwashed!");
            });
        }

        // rand % luck < threshold.
        private void InflictByLuck(ActorRecord target, sbyte status, int limit, int turns,
            string english)
        {
            if (target.Hp == 0) return;
            string name = TowerCombatName(target);
            int luck = TargetLuck(target);
            if ((luck <= 0 || RollSpawnRange(luck) < limit) && InflictSpeciesStatus(target, status, turns))
                AddSpeciesMessage($"{name} {english}!");
            else AddSpeciesMessage($"{name} resisted.");
        }

        private int TargetLuck(ActorRecord target) => target == _playerActor && _area == Area.Tower
            ? KohLuckAtTowerTurn(_completedTowerTurns) : target.Luck;

        private bool InflictSpeciesStatus(ActorRecord target, sbyte status, int turns)
        {
            if (IsSubmerged(target) || (target == _playerActor && _testInvulnerable)) return false;
            Status(target, status, (sbyte)Mathf.Clamp(turns, 1, sbyte.MaxValue));
            return Combat.HasStatus(target, status);
        }

        // Wounded Baloon's flight: reappears far from Koh (Manhattan distance 33+, 32 attempts).
        private bool QueueBaloonFlight(ActorRecord caster, GameObject view, Vector2Int direction) =>
            QueueSpeciesAbility(caster, view, direction, 16, 0x80A, true, () =>
            {
                for (int attempt = 0; attempt < 32; attempt++)
                {
                    var cell = new Vector2Int(1 + RollSpawnRange(ActiveMapSize - 2), 1 + RollSpawnRange(ActiveMapSize - 2));
                    var away = cell - _playerCell;
                    if (Mathf.Abs(away.x) + Mathf.Abs(away.y) < 33 || !IsOpenSpeciesTile(cell)) continue;
                    if (!TryActorCell(caster, out var from)) return;
                    SpawnFx(_fxMagic, CellPosition(from));
                    PlaceActorAt(caster, cell);
                    SpawnFx(_fxMagic, CellPosition(cell));
                    PlayRetailSound((RetailSfx)0x705);
                    AddSpeciesMessage($"{TowerCombatName(caster)} floated away.");
                    return;
                }
            });

        // ----- Self-heal and confused strike -------------------------------------------------

        // select_creature_action_and_target.c: whoever has Heal/Forth and low HP for the
        // level heals itself, with no roll (among wild ones, Battnel and Nyuel with DeHeal).
        private bool TryMonsterSelfHeal(CreatureState creature)
        {
            var actor = creature.Actor;
            if (!CanCastMagic(actor) || !NeedsHealing(creature.Health, actor.MaxHp, actor.Level)) return false;
            int spell = UnitProfile(actor.Species)?.nativeSpellId ?? 0;
            int family = SpellFamily(spell);
            if (family is not (8 or 9)) return false;
            int cost = NativeSpellCost(spell);
            if ((actor.MpRaw < ConservedMpCost(actor, cost) && !_mpProtection.ContainsKey(actor)) ||
                !SpendMonsterMp(actor, cost)) return false;
            RevertManoevaDisguise(actor);
            QueueMonsterSpriteAction(creature.View, HeadingStep(CurrentHeading(actor)), casting: true);
            QueueSpellCue(spell, UnitElement(actor), creature.Cell, creature.Cell);
            _pendingSpeciesEffects.Add((actor, () =>
            {
                int index = CreatureIndexOf(actor);
                if (index < 0) return;
                AdjustItemHealth(actor, family == 9 ? actor.MaxHp : 20);
                actor.Hp = StatByte(_creatures[index].Health);
                AddSpeciesMessage($"{TowerCombatName(actor)} healed itself.");
            }));
            return true;
        }

        // check_entity_interaction_compatibility: confused, any neighbor works as a target.
        private bool HasAdjacentOther(ActorRecord self, Vector2Int from, Vector2Int kohCell)
        {
            for (int heading = 0; heading < 8; heading++)
            {
                var cell = from + HeadingStep(heading);
                if (!CanStrike(from, cell)) continue;
                int enemy = CreatureAt(cell);
                if ((self != _playerActor && cell == kohCell) ||
                    (_familiar && self != _familiarActor && cell == _familiarCell) ||
                    (enemy >= 0 && _creatures[enemy].Actor != self) ||
                    _thrownEggs.Exists(ally => ally.Actor != self && ally.View && ally.Cell == cell)) return true;
            }
            return false;
        }

        // Strike by a confused monster on another monster or on a thrown familiar.
        private void StrikeBystander(CreatureState attacker, Vector2Int cell)
        {
            int enemy = CreatureAt(cell);
            var ally = enemy < 0 ? _thrownEggs.Find(other => other.View && other.Turns > 0 && other.Cell == cell) : null;
            var target = enemy >= 0 ? _creatures[enemy].Actor : ally?.Actor;
            if (target == null || target == attacker.Actor) return;
            int damage = WithItemCombatEffects(attacker.Actor, Mathf.Max(1, (int)attacker.Actor.CurrentAttack), target,
                attacker.Cell, cell);
            if (enemy >= 0) QueueCreatureDamage(attacker.Actor, enemy, damage, contact: true);
            else
            {
                target.Hp = StatByte(target.Hp - damage);
                RecordTowerHit(attacker.Actor, target, damage);
            }
        }

        // Confused familiar hitting Koh or another ally.
        private void QueueConfusedFriendlyStrike(ActorRecord actor, Vector2Int from, Vector2Int cell,
            Vector2Int kohCell)
        {
            var view = actor == _familiarActor ? _familiar : _blueCollarAlly?.View;
            QueueMonsterSpriteAction(view, cell - from, targetHeight: TowerTileHeight(cell) - TowerTileHeight(from));
            SpendMonsterMp(actor, 256);
            var ally = _thrownEggs.Find(other => other.Actor != actor && other.View && other.Turns > 0 && other.Cell == cell);
            var target = cell == kohCell ? _playerActor :
                _familiar && actor != _familiarActor && cell == _familiarCell ? _familiarActor : ally?.Actor;
            if (target == null || IsSacredTile(cell)) return;
            int attack = actor == _familiarActor ? FamiliarWeaponDamage() : actor.CurrentAttack;
            int damage = WithItemCombatEffects(actor, attack, target, from, cell);
            if (target == _playerActor) _pendingPlayerDamage += damage;
            else if (target == _familiarActor) _pendingFamiliarDamage += damage;
            else if (target == _blueCollarAlly?.Actor) _pendingBlueCollarDamage += damage;
            else target.Hp = StatByte(target.Hp - damage);
            RecordTowerHit(actor, target, damage, needsActiveFamiliar: target == _familiarActor);
            RevertManoevaDisguise(actor);
        }

        // ----- Obstacles (Saber / Snowman) ---------------------------------------------------

        private bool IsObstacleAt(Vector2Int cell, ActorRecord self)
        {
            if (_iceBlocks.Exists(block => block.cell == cell)) return true;
            int enemy = CreatureAt(cell);
            return enemy >= 0 && _creatures[enemy].Actor != self && _creatures[enemy].Actor.Species == RockSpecies &&
                _creatures[enemy].Health > 0;
        }

        private bool TryFindAdjacentObstacle(ActorRecord actor, Vector2Int from, out Vector2Int cell)
        {
            for (int heading = 0; heading < 8; heading++)
            {
                cell = from + HeadingStep(heading);
                if (IsObstacleAt(cell, actor) && CanStrike(from, cell)) return true;
            }
            cell = default;
            return false;
        }

        private bool QueueObstacleBreak(ActorRecord caster, GameObject view, Vector2Int from, Vector2Int cell)
        {
            if (!IsObstacleAt(cell, caster) || !CanStrike(from, cell)) return false;
            bool ice = _iceBlocks.Exists(block => block.cell == cell);
            int rock = ice ? -1 : CreatureAt(cell);
            if (!QueueSpeciesAbility(caster, view, cell - from, 4, 0x606, false, () =>
                {
                    PlayRetailSound((RetailSfx)(ice ? 0x80B : 0x601));
                    if (ice) RemoveIceBlock(cell);
                    AddSpeciesMessage($"{TowerCombatName(caster)} smashed the obstacle.");
                })) return false;
            if (rock >= 0) QueueCreatureDamage(caster, rock, Mathf.Max(1, _creatures[rock].Health));
            return true;
        }

        private void RemoveIceBlock(Vector2Int cell)
        {
            int index = _iceBlocks.FindIndex(block => block.cell == cell);
            if (index < 0) return;
            _walls.Remove(cell);
            SpawnFx(AssetMode.Load<GameObject>("FX/FX_Water"), CellPosition(cell) + Vector3.up * 0.5f);
            RemoveGenerated(_iceBlocks[index].view);
            _iceBlocks.RemoveAt(index);
        }

        // Saber/Snowman familiar against a monster: a hit with 1.5x the strength (4 MP).
        private bool QueueHeavyStrike(ActorRecord actor, GameObject view, Vector2Int from, Vector2Int direction,
            int mp = 4, int sound = 0x606, int num = 3, int den = 2, string message = null)
        {
            var cell = from + direction;
            int enemy = CreatureAt(cell);
            if (enemy < 0 || !CanStrike(from, cell) ||
                !QueueSpeciesAbility(actor, view, direction, mp, sound, false, null)) return false;
            if (message != null) AddSpeciesMessage($"{TowerCombatName(actor)} {message}");
            int attack = actor == _familiarActor ? FamiliarWeaponDamage() : actor.CurrentAttack;
            QueueCreatureDamage(actor, enemy, WithItemCombatEffects(actor, Mathf.Max(1, attack * num / den), _creatures[enemy].Actor,
                from, cell), contact: true);
            return true;
        }

        // ----- Carne (Weadog) ----------------------------------------------------------------

        private static bool IsMeat(DungeonItemEntry item) =>
            item != null && item.Kind == CollarKind && item.Subtype == MeatItemId;

        private bool AnyPartyFamiliarWithLowMp() =>
            (_familiar && _familiarActor.CurrentMp < LowMpThreshold) ||
            (_blueCollarAlly?.View && _blueCollarAlly.Actor.Hp > 0 && _blueCollarAlly.Actor.CurrentMp < LowMpThreshold);

        private bool QueueMeatThrow(ActorRecord caster, GameObject view, Vector2Int from, Vector2Int direction)
        {
            var landing = from;
            for (int i = 0; i < MeatThrowTiles && HasThrowPassage(landing, direction); i++) landing += direction;
            var name = TowerCombatName(caster);
            return QueueSpeciesAbility(caster, view, direction, 32, 0x707, false, () =>
            {
                if (DropTowerReward(landing, ItemSystem.CreateFloorItem(MeatItemId, CollarKind, 0)))
                    AddSpeciesMessage($"{name} threw a piece of meat.");
            });
        }

        // With less than 64 MP and meat in the room, the monster goes to it before any other
        // action. Stepping on it consumes the meat without restoring MP (original game behavior).
        private bool TryPlanMeatWalk(ActorRecord actor, Vector2Int from, Func<Vector2Int, bool> open, out Vector2Int step)
        {
            step = Vector2Int.zero;
            if (actor.Species == (byte)MonsterSpecies.WEADOG || actor.CurrentMp >= LowMpThreshold ||
                _towerItemTraps == null) return false;
            int room = ActorRoomAt(from), best = int.MaxValue;
            if (room < 0) return false;
            Vector2Int meat = default;
            foreach (var cell in _itemMarkers.Keys)
            {
                int distance = TileDistance(from, cell);
                if (distance >= best || ActorRoomAt(cell) != room || !IsMeat(_towerItemTraps.GetItemAt(cell))) continue;
                best = distance;
                meat = cell;
            }
            if (best == int.MaxValue) return false;
            if (meat != from)
            {
                step = ApproachStep(actor, from, meat, open);
                return true;
            }
            if (Combat.HasStatus(actor, StatusId.ANOREXIA) || _towerItemTraps.TakeItem(from) == null) return false;
            if (_itemMarkers.Remove(from, out var view) && view) RemoveGenerated(view);
            PlayRetailSound(RetailSfx.Eat);
            AddSpeciesMessage($"{TowerCombatName(actor)} ate the meat.");
            return true;
        }

        // feed_actor_restore_mp: with anorexia the familiar refuses any food.
        private bool RefusesByAnorexia(DungeonItemEntry item, ActorRecord actor)
        {
            if (item == null || actor == null || !Combat.HasStatus(actor, StatusId.ANOREXIA) ||
                !(item.Kind is ItemKind.Herb or ItemKind.Fruit or ItemKind.Seed || item.Kind == MonsterEgg.Kind ||
                  IsMeat(item))) return false;
            _message = "The familiar has no appetite and refuses it.";
            return true;
        }

        // ----- Ice ball (Glacier) ------------------------------------------------------------

        // The ball (and whoever it pushes) moves straight ahead without descending and climbing at most one block.
        private bool IceBoulderStep(Vector2Int cell, Vector2Int direction)
        {
            if (!HasTowerPassage(cell, direction)) return false;
            int rise = TowerTileHeight(cell + direction) - TowerTileHeight(cell);
            return rise >= 0 && rise <= HeightRiseLimit;
        }

        private bool IceBoulderPathClear(Vector2Int from, Vector2Int to)
        {
            var direction = new Vector2Int(Math.Sign(to.x - from.x), Math.Sign(to.y - from.y));
            for (var cell = from; cell != to; cell += direction)
                if (!IceBoulderStep(cell, direction)) return false;
            return true;
        }

        // The MP is spent even if the ball breaks along the way.
        private bool QueueIceBoulder(ActorRecord caster, GameObject view, Vector2Int from, Vector2Int direction)
        {
            if (!IceBoulderStep(from, direction) ||
                !QueueSpeciesAbility(caster, view, direction, 8, 0x80A, true, null)) return false;
            _pendingIceBoulders.Add((caster, direction));
            return true;
        }

        private void ResolveIceBoulders()
        {
            foreach (var (caster, direction) in _pendingIceBoulders)
            {
                int casterIndex = CreatureIndexOf(caster);
                // Koh acts first: a Glacier defeated this turn never gets to throw the ball.
                if (casterIndex >= 0 && _creatureDamage.ForTarget(casterIndex) >= _creatures[casterIndex].Health) continue;
                if (!TryActorCell(caster, out var from)) continue;
                var spawn = from + direction;
                AddSpeciesMessage($"{TowerCombatName(caster)} rolled a block of ice.");
                if (!IceBoulderStep(from, direction) || BellCellOccupied(spawn))
                {
                    StartCoroutine(RollIceBoulder(spawn, spawn));
                    continue;
                }
                var position = spawn;
                ActorRecord victim = null;
                while (IceBoulderStep(position, direction))
                {
                    var next = position + direction;
                    if (BellCellOccupied(next))
                    {
                        bool wild = casterIndex >= 0;
                        if (TryActorAt(next, caster, out var hit) && (CreatureIndexOf(hit) < 0) == wild &&
                            !IsSubmerged(hit) && !(wild && IsSacredTile(next))) victim = hit;
                        position = victim != null ? next : position;
                        break;
                    }
                    position = next;
                }
                if (victim != null)
                {
                    while (IceBoulderStep(position, direction) && !BellCellOccupied(position + direction))
                        position += direction;
                    PlaceActorAt(victim, position);
                    HitWithIceBoulder(caster, victim);
                }
                StartCoroutine(RollIceBoulder(spawn, position));
            }
            _pendingIceBoulders.Clear();
        }

        // Retail mask 10 is Water plus the flag that skips the item-record trigger.
        private void HitWithIceBoulder(ActorRecord caster, ActorRecord target)
        {
            if (BlocksDamage(target)) return;

            var shield = CombatGear(target, true);
            int shieldDefense = shield == null
                ? target.DefenseBonus()
                : Inventory.EquipmentStat(shield, InventoryText.Find(shield));
            int defense = target.CurrentDefense + Mathf.Clamp(shieldDefense, 0, 99);
            if (IsFrog(target)) defense >>= 1;

            int power = (7 + caster.Level) * 2;
            if (Combat.HasStatus(target, StatusId.WIND_PROTECT)) power >>= 2;
            else
            {
                int elements = target.Flags14 & 7;
                if (elements == 0) elements = UnitElement(target);
                elements |= GearElement(shield);
                int affinity = ((elements & Element.Fire) != 0 ? 1 : 0) -
                    ((elements & Element.Wind) != 0 ? 1 : 0);
                int adjustment = power * affinity;
                power += adjustment < 0 ? (adjustment + 3) >> 2 : adjustment;
            }

            int damage = Mathf.Max(1, (power - Mathf.Max(1, defense)) / 2);
            HitWithProjectileDamage(caster, target, Element.Water, damage);
        }

        private void HitWithProjectile(ActorRecord caster, ActorRecord target, int element)
        {
            if (BlocksDamage(target)) return;
            byte oldDefense = target.CurrentDefense, oldDefenseBonus = target.DefenseEquipBase;
            var oldShield = target.Shield;
            int defense;
            try
            {
                ApplyCombatDefense(target, ActiveCombatShield(target));
                defense = target.CurrentDefense + target.DefenseEquipBase;
            }
            finally
            {
                target.CurrentDefense = oldDefense;
                target.DefenseEquipBase = oldDefenseBonus;
                target.Shield = oldShield;
            }
            int damage = Mathf.Max(1, ((7 + caster.Level) * 2 - defense) / 2);
            HitWithProjectileDamage(caster, target, element, damage);
        }

        private void HitWithProjectileDamage(ActorRecord caster, ActorRecord target, int element, int damage)
        {
            RevertManoevaDisguise(target);
            int enemy = CreatureIndexOf(target);
            if (enemy >= 0)
            {
                QueueCreatureDamage(caster, enemy, damage, element: element);
                return;
            }
            if (target == _playerActor) _pendingPlayerDamage += damage;
            else if (target == _familiarActor) _pendingFamiliarDamage += damage;
            else if (target == _blueCollarAlly?.Actor) _pendingBlueCollarDamage += damage;
            else target.Hp = StatByte(target.Hp - damage);
            RecordTowerHit(caster, target, damage, needsActiveFamiliar: target == _familiarActor, element: element);
        }

        private IEnumerator RollIceBoulder(Vector2Int from, Vector2Int to)
        {
            var view = CreateIceView(from, "Ice Boulder", out var lift);
            PlayRetailSound((RetailSfx)0x808);
            var start = view.transform.position;
            var end = start + CellPosition(to) - CellPosition(from);
            float duration = 0.08f * Mathf.Max(1, TileDistance(from, to));
            for (float elapsed = 0f; view && elapsed < duration; elapsed += Time.deltaTime)
            {
                view.transform.position = Vector3.Lerp(start, end, elapsed / duration);
                yield return null;
            }
            if (!view) yield break;
            PlayRetailSound((RetailSfx)0x80B);
            SpawnFx(AssetMode.Load<GameObject>("FX/FX_Water"), CellPosition(to) + Vector3.up * lift);
            RemoveGenerated(view);
        }

        // ----- Consultas ---------------------------------------------------------------------

        private bool HasAnySpell(ActorRecord actor)
        {
            FillFamiliarSpellList(actor, _speciesSpellScratch);
            return _speciesSpellScratch.Count > 0;
        }

        private bool TryAdjacentPartyFamiliar(Vector2Int from, Func<ActorRecord, bool> eligible, out SpeciesTarget target)
        {
            if (_familiar && _familiarHealth > 0 && Reachable(_familiarActor, _familiarCell))
            {
                target = new SpeciesTarget(_familiarActor, _familiarCell);
                return true;
            }
            var blue = _blueCollarAlly;
            if (blue?.View && blue.Actor.Hp > 0 && Reachable(blue.Actor, blue.Cell))
            {
                target = new SpeciesTarget(blue.Actor, blue.Cell);
                return true;
            }
            target = default;
            return false;

            bool Reachable(ActorRecord actor, Vector2Int cell) => !IsSubmerged(actor) &&
                !_manoevaDisguised.ContainsKey(actor) && CanStrike(from, cell) && !IsSacredTile(cell) && eligible(actor);
        }

        /// <summary>Whoever occupies the square (Koh, familiars, thrown eggs or monsters), except whoever is acting.</summary>
        private bool TryActorAt(Vector2Int cell, ActorRecord self, out ActorRecord actor)
        {
            int enemy = CreatureAt(cell);
            actor = enemy >= 0 ? _creatures[enemy].Actor :
                cell == _playerCell ? _playerActor :
                _familiar && cell == _familiarCell ? _familiarActor :
                _thrownEggs.Find(ally => ally.View && ally.Turns > 0 && ally.Cell == cell)?.Actor;
            if (actor == null && _blueCollarAlly?.View && _blueCollarAlly.Cell == cell) actor = _blueCollarAlly.Actor;
            return actor != null && actor != self;
        }

        private bool TryActorCell(ActorRecord actor, out Vector2Int cell)
        {
            int enemy = CreatureIndexOf(actor);
            if (enemy >= 0) { cell = _creatures[enemy].Cell; return true; }
            if (actor == _playerActor) { cell = _playerCell; return true; }
            if (_familiar && actor == _familiarActor) { cell = _familiarCell; return true; }
            if (_blueCollarAlly?.View && actor == _blueCollarAlly.Actor) { cell = _blueCollarAlly.Cell; return true; }
            if (ThrownEggOf(actor) is { } ally && ally.View) { cell = ally.Cell; return true; }
            cell = default;
            return false;
        }

        private SpeciesTarget FirstActorAlong(ActorRecord self, Vector2Int from, Vector2Int direction, int range)
        {
            var cell = from;
            for (int i = 0; i < range; i++)
            {
                if (!FamiliarHasSight(cell, cell + direction)) break;
                cell += direction;
                if (TryActorAt(cell, self, out var actor)) return new SpeciesTarget(actor, cell);
            }
            return default;
        }

        private void PlaceActorAt(ActorRecord actor, Vector2Int cell)
        {
            GameObject view = null;
            int enemy = CreatureIndexOf(actor);
            if (enemy >= 0)
            {
                var creature = _creatures[enemy];
                creature.Cell = cell;
                _creatures[enemy] = creature;
                view = creature.View;
            }
            else if (actor == _playerActor)
            {
                _playerCell = cell;
                view = _player;
                _elevatorDeclined = false;
            }
            else if (_familiar && actor == _familiarActor)
            {
                _familiarCell = cell;
                view = _familiar;
            }
            else if (_blueCollarAlly?.View && actor == _blueCollarAlly.Actor)
            {
                _blueCollarAlly.Cell = cell;
                view = _blueCollarAlly.View;
            }
            else if (ThrownEggOf(actor) is { } ally)
            {
                ally.Cell = cell;
                view = ally.View;
            }
            SetActorCell(actor, cell);
            if (view) view.transform.position = CellPosition(cell);
            if (actor == _playerActor) UpdateCameraFollow(snap: true);
        }

        private void ResolveSpeciesEffects()
        {
            foreach (var (caster, effect) in _pendingSpeciesEffects)
                if (caster.Hp > 0) effect();
            _pendingSpeciesEffects.Clear();
        }

        // Brainwash: 16 MP to brainwash an adjacent enemy within the native height limit
        // (height difference under 0x21 = 33) that is not already brainwashed. Native
        // try_toggle_brainwash_status skips player-side targets, so Koh and allies are never chosen.
        private bool TryFamiliarBrainwash(ActorRecord actor, GameObject view, Vector2Int from)
        {
            for (int heading = 0; heading < 8; heading++)
            {
                var cell = from + HeadingStep(heading);
                if (!CanStrike(from, cell)) continue;
                int enemy = CreatureAt(cell);
                if (enemy < 0) continue;
                var target = _creatures[enemy].Actor;
                if (IsSubmerged(target) || Combat.HasStatus(target, StatusId.BRAINWASH))
                    continue; // skip already brainwashed
                if (Mathf.Abs(TowerTileHeight(cell) - TowerTileHeight(from)) > 32)
                    continue; // height difference must be under 0x21 (33)
                return QueueBrainwash(actor, view, cell - from, target);
            }
            AddSpeciesMessage("The familiar could not find anyone to brainwash.");
            return false;
        }
    }
}
