using System;
using System.Collections;
using System.Reflection;
using AzureDreams.Core;
using AzureDreamsReimagined;
using NUnit.Framework;
using UnityEngine;
using CoreActor = AzureDreams.Core.ActorRecord;

namespace AzureDreamsReimagined.Tests
{
    // TASK-029: native rules for the Golem punch, Killer psych-up, Tyrant berserk and Stealth reveal.
    // Retail references live in docs/Monsters-Familiars.md (TASK-006 section) and the TASK-029 notes.
    public sealed class MonsterSpecialsTests
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private const int FullMpRaw = 10 * 256;
        private static readonly Vector2Int Origin = new(5, 5);
        private static readonly Vector2Int TwoAway = Origin + new Vector2Int(2, 0);
        private GameObject _root;
        private TowerGameController _controller;
        private TowerRunManager _run;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Monster specials test");
            _root.SetActive(false);
            _controller = _root.AddComponent<TowerGameController>();
            SetField("_area", Enum.Parse(typeof(TowerGameController).GetNestedType("Area", BindingFlags.NonPublic), "Tower"));
            SetField("_floor", 10);
            SetField("_player", _root);
            SetField("_playerCell", TwoAway);
            SetField("_playerActor", new CoreActor { Hp = 20, MaxHp = 20, Level = 1 });
            SetField("_health", 100);
            _run = new TowerRunManager();
            _run.BeginRun(4242, 10, null, 20, 0, 1, string.Empty, 0);
            SetField("_towerRun", _run);
            var layout = new TowerFloorManager();
            layout.Generate(10, 7);
            for (int x = Origin.x - 1; x <= TwoAway.x + 1; x++)
                layout.Dungeon.Grid[Origin.y, x] = DungeonGenerator.TileType.Floor;
            SetField("_towerItemTraps", new TowerItemTrapManager(layout, 123));
        }

        [TearDown]
        public void TearDown() => UnityEngine.Object.DestroyImmediate(_root);

        // ----- Golem ---------------------------------------------------------------------------

        [Test]
        public void GolemPunchUsesTheSharedDamageFunctionWithTheGolemAttack()
        {
            var golem = SpawnSpecies(MonsterSpecies.GOLEM, Origin);
            golem.Level = 10;
            golem.CurrentAttack = 100;
            var player = (CoreActor)Field("_playerActor").GetValue(_controller);
            int iceBoulderDamage = ((7 + golem.Level) * 2 - player.CurrentDefense - player.DefenseEquipBase) / 2;

            int expected = PinSeedForDamage(() => (int)Call("WithItemCombatEffects", golem, (int)golem.CurrentAttack,
                player, Origin, TwoAway, 0, 0, false));
            Call("ResolveGolemPunch", golem, Vector2Int.right);

            Assert.That(expected, Is.GreaterThan(iceBoulderDamage), "the fixture must tell the two formulas apart");
            Assert.That(PendingPlayerDamage(), Is.EqualTo(expected),
                "the punch goes through the shared attack resolver with the Golem's attack, not the ice-boulder formula");
        }

        // ----- Killer --------------------------------------------------------------------------

        // Retail begin_killer_attack_action.c: a psyched-up strike (action_state_flags 0x8000) sets luck to 0xFF
        // for the lift attack; a plain strike clears the critical flag. A critical rolls when (luck >> 6) >=
        // (rand & 0x7F), or (luck >> 1) with ACTOR_ANGRY.
        [Test]
        public void APsychedUpKillerCritsFourTimesIn128()
        {
            var killer = SpawnSpecies(MonsterSpecies.KILLER, Origin);
            var (hits, crits) = StrikeAcrossSeeds(killer, psychedUp: true, seeds: 4096);

            Assert.That(hits, Is.GreaterThan(2000));
            Assert.That(crits * 128.0 / hits, Is.InRange(2.5, 5.5), $"crits {crits} of {hits} hits");
        }

        [Test]
        public void AnAngryPsychedUpKillerAlwaysCrits()
        {
            var killer = SpawnSpecies(MonsterSpecies.KILLER, Origin);
            killer.Flags1C |= ActorFlag.ANGRY;
            var (hits, crits) = StrikeAcrossSeeds(killer, psychedUp: true, seeds: 256);

            Assert.That(hits, Is.GreaterThan(100));
            Assert.That(crits, Is.EqualTo(hits), "luck 0xFF >> 1 is 127, so every hit that lands is a critical");
        }

        [Test]
        public void AKillerThatIsNotPsychedUpNeverCrits()
        {
            var killer = SpawnSpecies(MonsterSpecies.KILLER, Origin);
            killer.Luck = 0xFF;
            killer.Flags1C |= ActorFlag.ANGRY;
            var (hits, crits) = StrikeAcrossSeeds(killer, psychedUp: false, seeds: 1024);

            Assert.That(hits, Is.GreaterThan(500));
            Assert.That(crits, Is.EqualTo(0), "begin_killer_attack_action.c clears the critical flag on a plain strike");
        }

        [Test]
        public void ThePsychedUpStrikeLeavesTheKillersLuckAsItWas()
        {
            var killer = SpawnSpecies(MonsterSpecies.KILLER, Origin);
            killer.Luck = 12;
            StrikeAcrossSeeds(killer, psychedUp: true, seeds: 8);

            Assert.That(killer.Luck, Is.EqualTo(12), "advance_killer_jump_attack.c restores the stored luck");
        }

        [Test]
        public void ThePsychedUpWildStrikeCarriesNoDamageMultiplier()
        {
            SpawnSpecies(MonsterSpecies.KILLER, Origin);
            PinRoll(64, passes: true);

            var strike = Call("PrepareWildStrike", Creatures[0], true, false);

            Assert.That(strike.GetType().GetField("Item5").GetValue(strike), Is.True, "the 1/64 roll psyches the Killer up");
            Assert.That(strike.GetType().GetField("Item1").GetValue(strike), Is.EqualTo(strike.GetType().GetField("Item2").GetValue(strike)),
                "retail has no x1.5 on the strike");
            Assert.That(strike.GetType().GetField("Item3").GetValue(strike), Is.EqualTo(16 * 256));
        }

        // Strikes the player with the same actor under seeds 1..N and counts landed hits and criticals.
        private (int Hits, int Crits) StrikeAcrossSeeds(CoreActor attacker, bool psychedUp, int seeds)
        {
            var player = (CoreActor)Field("_playerActor").GetValue(_controller);
            var criticals = (System.Collections.Generic.HashSet<(CoreActor, CoreActor)>)Field("_turnCriticals").GetValue(_controller);
            int hits = 0, crits = 0;
            for (uint seed = 1; seed <= seeds; seed++)
            {
                _run.Rng.Seed = seed;
                criticals.Clear();
                int damage = (int)Call("WithItemCombatEffects", attacker, 20, player, Origin, TwoAway, 0, 0, psychedUp);
                if (damage <= 0) continue;
                hits++;
                if (criticals.Contains((attacker, player))) crits++;
            }
            criticals.Clear();
            return (hits, crits);
        }

        private void PinRoll(int divisor, bool passes)
        {
            for (uint seed = 1; ; seed++)
            {
                _run.Rng.Seed = seed;
                if (((int)Call("RollSpawnRange", divisor) == 0) != passes) continue;
                _run.Rng.Seed = seed;
                return;
            }
        }

        // Finds the first seed whose probe lands a hit, then rewinds the RNG so the code under test draws the same rolls.
        private int PinSeedForDamage(Func<int> probe)
        {
            for (uint seed = 1; ; seed++)
            {
                _run.Rng.Seed = seed;
                int damage = probe();
                if (damage <= 0) continue;
                _run.Rng.Seed = seed;
                return damage;
            }
        }

        // ----- helpers -------------------------------------------------------------------------

        private CoreActor SpawnSpecies(MonsterSpecies species, Vector2Int cell)
        {
            Call("SpawnManagedCreature", cell, species, false, 10, false, null);
            var actor = Creature(Creatures.Count - 1).Actor;
            actor.MaxHp = 20;
            actor.Hp = 20;
            actor.MaxMp = 10;
            actor.MpRaw = FullMpRaw;
            return actor;
        }

        private (CoreActor Actor, GameObject View) Creature(int index)
        {
            var state = Creatures[index];
            return ((CoreActor)state.GetType().GetField("Actor").GetValue(state),
                (GameObject)state.GetType().GetField("View").GetValue(state));
        }

        private int PendingPlayerDamage() => (int)Field("_pendingPlayerDamage").GetValue(_controller);
        private IList Creatures => (IList)Field("_creatures").GetValue(_controller);
        private static FieldInfo Field(string name) => typeof(TowerGameController).GetField(name, Private);
        private void SetField(string name, object value) => Field(name).SetValue(_controller, value);

        private object Call(string name, params object[] args)
        {
            var method = typeof(TowerGameController).GetMethod(name, Private);
            Assert.That(method, Is.Not.Null, "Missing method: " + name);
            return method.Invoke(_controller, args);
        }
    }
}
