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
                player, Origin, TwoAway, 0, 0));
            Call("ResolveGolemPunch", golem, Vector2Int.right);

            Assert.That(expected, Is.GreaterThan(iceBoulderDamage), "the fixture must tell the two formulas apart");
            Assert.That(PendingPlayerDamage(), Is.EqualTo(expected),
                "the punch goes through the shared attack resolver with the Golem's attack, not the ice-boulder formula");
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
