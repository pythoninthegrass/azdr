using System;
using System.Collections.Generic;
using AzureDreams.Core;
using UnityEngine;

namespace AzureDreamsReimagined
{
    // Golem rocket punch, Tyrant berserk, Killer psyched-up strike and Stealth invisibility.
    // Odds, costs and conditions come from the decomp (docs/Monsters-Familiars.md).
    // NOT CONFIRMED in the C (provisional, owner-approved 2026-12-01): invisibility lasts until the Stealth attacks
    // or takes damage, berserk x1.3, psyched-up x1.5, rocket punch power = ice-boulder formula, no projectile art.
    public sealed partial class TowerGameController
    {
        private const int GolemPunchRange = 8;
        private const int BerserkMp = 8, PsychedMp = 16, GolemPunchMp = 8, VanishMp = 8;
        private readonly HashSet<ActorRecord> _invisibleActors = new();
        private readonly Dictionary<ActorRecord, int> _berserkTurns = new();

        private bool IsBerserk(ActorRecord actor) => actor != null && _berserkTurns.ContainsKey(actor);

        // advance_tyrant_hop_sequence.c: status slot 0x1A lasts (rand & 7) + 8 turns.
        private void StartBerserk(ActorRecord actor) => _berserkTurns[actor] = RollSpawnRange(8) + 8;

        // The timer runs down on each of the Tyrant's turns (advance_status_timers); MP 0 ends berserk at once
        // (tyrant/update_dungeon_actor_behavior.c clears status slot 0x1A). Returns whether this turn is berserk.
        private bool BeginBerserkTurn(ActorRecord actor)
        {
            if (!_berserkTurns.TryGetValue(actor, out int turns)) return false;
            if (MonsterExhausted(actor))
            {
                _berserkTurns.Remove(actor);
                return false;
            }
            if (turns <= 1) _berserkTurns.Remove(actor); else _berserkTurns[actor] = turns - 1;
            return true;
        }

        // Retail action 0x17 hop: costs the turn but no MP, then sets the berserk state.
        private bool TryBeginBerserk(ActorRecord actor, GameObject view, Vector2Int direction)
        {
            StartBerserk(actor);
            QueueMonsterSpriteAction(view, direction, casting: true, sound: (RetailSfx)0x51C);
            AddSpeciesMessage($"{TowerCombatName(actor)} went berserk!");
            return true;
        }

        // try_begin_tyrant_attack.c: a berserk Tyrant skips check_entity_interaction_compatibility, so it strikes
        // whoever occupies the one tile in front of it, allies included.
        private bool TryBerserkFront(Vector2Int from, Vector2Int toward, ActorRecord self, Vector2Int kohCell, out Vector2Int front)
        {
            front = from + HeadingStep(RoundedHeading(from, toward).Heading);
            if (front == from || !CanStrike(from, front) || IsSacredTile(front)) return false;
            return front == kohCell || (front != _playerCell && TryActorAt(front, self, out _));
        }

        // The monster-reveal flag (dungeon_floor_flags & 4, _seeMonsters here) fades every invisible Stealth in.
        private bool IsInvisible(ActorRecord actor) => actor != null && !_seeMonsters && _invisibleActors.Contains(actor);

        private void RevealMonsters()
        {
            _seeMonsters = true;
            foreach (var actor in new List<ActorRecord>(_invisibleActors)) SetInvisible(actor, false);
        }

        private GameObject ActorView(ActorRecord actor)
        {
            int enemy = CreatureIndexOf(actor);
            if (enemy >= 0) return _creatures[enemy].View;
            if (_familiar && actor == _familiarActor) return _familiar;
            return _blueCollarAlly?.Actor == actor ? _blueCollarAlly.View : null;
        }

        private void SetInvisible(ActorRecord actor, bool invisible)
        {
            if (actor == null) return;
            if (invisible) _invisibleActors.Add(actor); else _invisibleActors.Remove(actor);
            var view = ActorView(actor);
            if (view && view.GetComponentInChildren<MonsterTurnSpriteView>() is { } sprite)
                sprite.SetGhost(invisible ? 0.3f : 1f);
        }

        private void RevealActor(ActorRecord actor)
        {
            if (IsInvisible(actor)) SetInvisible(actor, false);
        }

        private void MaybeSpawnInvisible(CreatureState creature)
        {
            if ((MonsterSpecies)creature.Actor.Species == MonsterSpecies.STEALTH && !_seeMonsters && RollSpawnRange(4) == 0)
                SetInvisible(creature.Actor, true);
        }

        private bool TryVanish(ActorRecord actor, GameObject view, Vector2Int direction)
        {
            if (IsInvisible(actor) || _seeMonsters || !SpendMonsterMp(actor, VanishMp * 256)) return false;
            RevertManoevaDisguise(actor);
            QueueMonsterSpriteAction(view, direction, casting: true);
            SetInvisible(actor, true);
            AddSpeciesMessage($"{TowerCombatName(actor)} vanished!");
            return true;
        }

        // Wild plain attack: a berserk Tyrant strikes for 8 MP, a Killer psyches up 1/64 per turn for 16 MP, otherwise 1 MP.
        // Returns the MP, sound and psyched-up state for this strike.
        private (int Mp, int Sound, bool Psyched) PrepareWildStrike(CreatureState creature, bool berserk, bool confused)
        {
            var actor = creature.Actor;
            string name = TowerCombatName(actor);
            if (berserk) return (BerserkMp * 256, 0x809, false);
            if (!confused && actor.MpRaw > 0)
            {
                switch ((MonsterSpecies)actor.Species)
                {
                    case MonsterSpecies.KILLER when RollSpeciesAiOnce(actor, 64):
                        AddSpeciesMessage($"{name} is psyched up!");
                        AddSpeciesMessage($"{name} revealed its true power!");
                        return (PsychedMp * 256, 0x606, true);
                }
            }
            return (256, 0, false);
        }

        // ----- Golem rocket punch -------------------------------------------------------------

        private bool GolemPunchPathClear(Vector2Int from, Vector2Int to)
        {
            if (Mathf.Abs(TowerTileHeight(to) - TowerTileHeight(from)) > HeightRiseLimit) return false;
            var direction = new Vector2Int(Math.Sign(to.x - from.x), Math.Sign(to.y - from.y));
            for (var cell = from; cell != to; cell += direction)
            {
                var next = cell + direction;
                if (!HasTowerPassage(cell, direction) || (next != to && BellCellOccupied(next))) return false;
            }
            return true;
        }

        private bool QueueGolemPunch(ActorRecord caster, GameObject view, Vector2Int from, Vector2Int direction)
        {
            if (direction == Vector2Int.zero || !HasTowerPassage(from, direction)) return false;
            return QueueSpeciesAbility(caster, view, direction, GolemPunchMp, 0x808, true,
                () => ResolveGolemPunch(caster, direction));
        }

        private void ResolveGolemPunch(ActorRecord caster, Vector2Int direction)
        {
            if (!TryActorCell(caster, out var cell)) return;
            var origin = cell;
            bool wild = CreatureIndexOf(caster) >= 0;
            string name = TowerCombatName(caster);
            AddSpeciesMessage($"{name} fired a rocket punch.");
            for (int i = 0; i < GolemPunchRange && HasTowerPassage(cell, direction); i++)
            {
                cell += direction;
                if (!TryActorAt(cell, caster, out var victim)) continue;
                if ((CreatureIndexOf(victim) < 0) == wild && !IsSubmerged(victim) && !(wild && IsSacredTile(cell)))
                {
                    PlayRetailSound((RetailSfx)0x80B);
                    int attack = caster == _familiarActor ? FamiliarWeaponDamage() : caster.CurrentAttack;
                    HitWithProjectile(caster, victim, UnitElement(caster),
                        WithItemCombatEffects(caster, attack, victim, origin, cell));
                }
                break;
            }
        }
    }
}
