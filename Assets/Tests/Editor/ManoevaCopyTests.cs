using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using AzureDreams.Core;
using NUnit.Framework;
using UnityEngine;

namespace AzureDreamsReimagined.Tests
{
    public sealed class ManoevaCopyTests
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private static readonly Vector2Int Origin = new(5, 5);
        private static readonly Vector2Int Front = Origin + Vector2Int.right;
        private static readonly Vector2Int Side = Origin + Vector2Int.up;
        private GameObject _root;
        private TowerGameController _controller;
        private TowerRunManager _run;
        private TowerItemTrapManager _items;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Manoeva copy test");
            _root.SetActive(false);
            _controller = _root.AddComponent<TowerGameController>();
            SetField("_area", Enum.Parse(typeof(TowerGameController).GetNestedType("Area", BindingFlags.NonPublic), "Tower"));
            SetField("_floor", 16);
            SetField("_player", _root);
            SetField("_playerCell", new Vector2Int(2, 5));
            SetField("_playerActor", new ActorRecord { Hp = 20, MaxHp = 20, Level = 1 });
            _run = new TowerRunManager();
            _run.BeginRun(4242, 16, null, 20, 0, 1, string.Empty, 0);
            SetField("_towerRun", _run);
            var layout = new TowerFloorManager();
            layout.Generate(16, 7);
            foreach (var cell in new[] { Origin, Front, Side })
                layout.Dungeon.Grid[cell.y, cell.x] = DungeonGenerator.TileType.Floor;
            _items = new TowerItemTrapManager(layout, 123);
            SetField("_towerItemTraps", _items);
        }

        [TearDown]
        public void TearDown() => UnityEngine.Object.DestroyImmediate(_root);

        [TestCase(9, null)]
        [TestCase(10, true)]
        [TestCase(19, true)]
        [TestCase(20, false)]
        public void SpawnLevelSelectsCopyMode(int spawnLevel, bool? itemDisguise)
        {
            var mano = SpawnManoeva(spawnLevel);
            AddMonster(Front, 1);
            PlaceItem(Front);
            Assert.That(TakeTurn(mano, oldRollPasses: spawnLevel == 9), Is.EqualTo(itemDisguise));
        }

        [TestCase(0, true)]
        [TestCase((int)MonsterSpecies.MANOEVA, true)]
        [TestCase(45, false)]
        [TestCase(46, true)]
        public void MonsterModeFallsBackToItemUnlessTheSpeciesIsEligible(int targetSpecies, bool itemDisguise)
        {
            var mano = SpawnManoeva(20);
            AddMonster(Front, targetSpecies);
            PlaceItem(Front);
            Assert.That(TakeTurn(mano, oldRollPasses: true), Is.EqualTo(itemDisguise));
        }

        [Test]
        public void OffHeadingMonsterAndItemsAreIgnored()
        {
            var mano = SpawnManoeva(20);
            AddMonster(Side, 1);
            PlaceItem(Side);
            PlaceItem(Origin);
            Assert.That(TakeTurn(mano, oldRollPasses: true), Is.Null);
        }

        [Test]
        public void AnEngageTargetSuppressesCopyingEvenWithAnEligibleMonsterAhead()
        {
            var mano = SpawnManoeva(20);
            AddMonster(Front, 1);
            SetField("_playerCell", Origin + Vector2Int.left);
            Assert.That(TakeTurn(mano, oldRollPasses: true), Is.Null);
        }

        [Test]
        public void CopiesWithoutSightOfKoh()
        {
            var mano = SpawnManoeva(10);
            PlaceItem(Front);
            ((HashSet<Vector2Int>)Field("_walls").GetValue(_controller)).Add(Origin + Vector2Int.left);
            Assert.That(TakeTurn(mano), Is.True);
        }

        [Test]
        public void RawFlags14BitExcludesTheCopyPath()
        {
            var mano = SpawnManoeva(20);
            mano.Flags14 |= 0x20000000;
            AddMonster(Front, 1);
            Assert.That(TakeTurn(mano, oldRollPasses: true), Is.Null);
        }

#if AZDR_HARNESS
        [Test]
        public void SetManoevaFlags14Bit_ChangesOnlyTheRawBitBeforeTheCopyTurn()
        {
            var mano = SpawnManoeva(20);
            mano.Flags14 = 0x4001;
            AddMonster(Front, 1);
            var harness = (IHarnessGame)_controller;

            Assert.That(harness.SetManoevaFlags14Bit(Origin.x, Origin.y, out var before, out var after), Is.Null);
            Assert.That(before, Is.EqualTo(0x4001));
            Assert.That(after, Is.EqualTo(0x20004001));
            Assert.That(mano.Flags14, Is.EqualTo(after));
            Assert.That(Field("_turnBusy").GetValue(_controller), Is.False);
            Assert.That(TakeTurn(mano), Is.Null);
        }

        [Test]
        public void SetManoevaFlags14Bit_RefusesACellWithoutAHostileManoeva()
        {
            var mano = SpawnManoeva(20);
            int flags = mano.Flags14;
            AddMonster(Front, 1);

            var harness = (IHarnessGame)_controller;
            StringAssert.Contains("no living hostile Manoeva", harness.SetManoevaFlags14Bit(Front.x, Front.y, out _, out _));
            StringAssert.Contains("no living hostile Manoeva", harness.SetManoevaFlags14Bit(Side.x, Side.y, out _, out _));
            Assert.That(mano.Flags14, Is.EqualTo(flags));
        }
#endif

        [TestCase(9, 10, null)]
        [TestCase(19, 20, true)]
        [TestCase(20, 19, false)]
        public void LiveLevelChangeDoesNotChangeTheSpawnMode(int spawnLevel, int liveLevel, bool? itemDisguise)
        {
            var mano = SpawnManoeva(spawnLevel);
            Call("ChangeActorLevel", mano, liveLevel - spawnLevel);
            Assert.That(mano.Level, Is.EqualTo(liveLevel));
            AddMonster(Front, 1);
            PlaceItem(Front);
            Assert.That(TakeTurn(mano, oldRollPasses: spawnLevel == 9), Is.EqualTo(itemDisguise));
        }

        private ActorRecord SpawnManoeva(int level)
        {
            Call("SpawnManagedCreature", Origin, MonsterSpecies.MANOEVA, false, level, false, null);
            var state = Creatures[0];
            var actor = (ActorRecord)state.GetType().GetField("Actor").GetValue(state);
            Assert.That(actor.Level, Is.EqualTo(level));
            var mind = Call("MindOf", actor);
            mind.GetType().GetField("Heading", Private).SetValue(mind, 0); // East
            return actor;
        }

        private void AddMonster(Vector2Int cell, int species)
        {
            var state = Activator.CreateInstance(typeof(TowerGameController).GetNestedType("CreatureState", BindingFlags.NonPublic));
            var type = state.GetType();
            // An exhausted actor still occupies its tile but will not act in the test turn.
            type.GetField("Actor").SetValue(state, new ActorRecord { Species = (byte)species, Hp = 20, MaxHp = 20, MaxMp = 1 });
            type.GetField("Health").SetValue(state, 20);
            type.GetField("Cell").SetValue(state, cell);
            Creatures.Add(state);
        }

        private void PlaceItem(Vector2Int cell)
        {
            var place = typeof(TowerItemTrapManager).GetMethod("TryPlaceItem", Private);
            Assert.That(place.Invoke(_items, new object[] { cell, new DungeonItemEntry(1, ItemSystem.Kind.Sword, 0, 0) }), Is.True);
        }

        private bool? TakeTurn(ActorRecord actor, bool oldRollPasses = false)
        {
            // Pin the old 1-in-16 roll so regressions cannot pass just because it rejects the attempt.
            for (uint seed = 1; ; seed++)
            {
                _run.Rng.Seed = seed;
                if (((int)Call("RollSpawnRange", 16) == 0) != oldRollPasses) continue;
                _run.Rng.Seed = seed;
                break;
            }
            Assert.That(_controller.TryTowerAction(Vector2Int.zero), Is.True);
            var disguises = (Dictionary<ActorRecord, bool>)Field("_manoevaDisguised").GetValue(_controller);
            return disguises.TryGetValue(actor, out bool item) ? item : null;
        }

        private IList Creatures => (IList)Field("_creatures").GetValue(_controller);
        private static FieldInfo Field(string name) => typeof(TowerGameController).GetField(name, Private);
        private void SetField(string name, object value) => Field(name).SetValue(_controller, value);
        private object Call(string name, params object[] args) =>
            typeof(TowerGameController).GetMethod(name, Private).Invoke(_controller, args);
    }
}
