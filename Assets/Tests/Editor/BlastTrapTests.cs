using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using AzureDreams.Core;
using AzureDreamsReimagined;
using NUnit.Framework;
using UnityEngine;
using CoreActor = AzureDreams.Core.ActorRecord;

namespace AzureDreamsReimagined.Tests
{
    // Retail create_five_part_target_effect (effect/trap.c:592-642): center power 12, four cardinal arms of 8 tiles at power 6, element 9, the player's level.
    public class BlastTrapTests
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic;
        private const int PlayerLevel = 10;
        private const int Defense = 4;
        private static readonly Type T = typeof(TowerGameController);

        private GameObject _root;
        private TowerGameController _controller;
        private CoreActor _player;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Blast trap test");
            _root.SetActive(false);
            _controller = _root.AddComponent<TowerGameController>();
            _player = (CoreActor)Field("_playerActor").GetValue(_controller);
            _player.Level = PlayerLevel;
            Field("_playerCell").SetValue(_controller, new Vector2Int(1, 1));
        }

        [TearDown]
        public void TearDown()
        {
            if (_root) UnityEngine.Object.DestroyImmediate(_root);
        }

        [Test]
        public void PatternIsTheCenterThenFourArmsOfEightTiles()
        {
            var center = new Vector2Int(20, 20);
            var pattern = Pattern(center);
            Assert.That(pattern.Count, Is.EqualTo(33));
            Assert.That(pattern[0].Cell, Is.EqualTo(center));
            Assert.That(pattern.Select(hit => hit.Cell).Distinct().Count(), Is.EqualTo(33));
            foreach (var direction in new[] { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down })
                for (int step = 1; step <= 8; step++)
                    Assert.That(pattern.Select(hit => hit.Cell), Does.Contain(center + direction * step));
            Assert.That(pattern.Select(hit => hit.Cell), Has.No.Member(center + Vector2Int.right * 9));
        }

        [Test]
        public void CenterHitsAtPowerTwelveAndEveryArmTileAtPowerSix()
        {
            var pattern = Pattern(new Vector2Int(20, 20));
            Assert.That(pattern[0].Power, Is.EqualTo(12));
            Assert.That(pattern.Skip(1).Select(hit => hit.Power), Is.All.EqualTo(6));
        }

        [Test]
        public void ArmsKeepGoingThroughWallsButNotOutsideTheMap()
        {
            var center = new Vector2Int(5, 5);
            var walls = (HashSet<Vector2Int>)Field("_walls").GetValue(_controller);
            walls.Add(center + Vector2Int.right * 2);
            walls.Add(center + Vector2Int.up);
            var cells = Hits(center).Select(hit => hit.Cell).ToList();
            Assert.That(cells, Does.Contain(center + Vector2Int.right * 2));
            Assert.That(cells, Does.Contain(center + Vector2Int.right * 3), "The arm stopped at a wall.");
            int size = (int)T.GetProperty("ActiveMapSize", Flags).GetValue(_controller);
            Assert.That(cells, Is.All.Matches<Vector2Int>(cell =>
                cell.x > 0 && cell.x < size - 1 && cell.y > 0 && cell.y < size - 1));
            Assert.That(cells.Count, Is.LessThan(33), "A blast near the edge must lose its out-of-map cells.");
            Assert.That(cells.Count, Is.GreaterThan(1));
        }

        [Test]
        public void EveryHitUsesThePlayersLevelNotTheVictims()
        {
            var center = new Vector2Int(5, 5);
            int center_victim = AddCreature(center, level: 1);
            int arm_victim = AddCreature(center + Vector2Int.left * 3, level: 1);
            Resolve(center);
            // damage = ((power + level) * 2 - defense) / 2
            Assert.That(Taken(center_victim), Is.EqualTo(((12 + PlayerLevel) * 2 - Defense) / 2));
            Assert.That(Taken(arm_victim), Is.EqualTo(((6 + PlayerLevel) * 2 - Defense) / 2));
        }

        [Test]
        public void ArmTileVictimBehindAWallStillTakesDamageAndDiagonalsDoNot()
        {
            var center = new Vector2Int(5, 5);
            ((HashSet<Vector2Int>)Field("_walls").GetValue(_controller)).Add(center + Vector2Int.up * 2);
            int behind = AddCreature(center + Vector2Int.up * 4, level: 1);
            int diagonal = AddCreature(center + new Vector2Int(1, 1), level: 1);
            Assert.That(Resolve(center), Is.True);
            Assert.That(Taken(behind), Is.GreaterThan(0));
            Assert.That(Taken(diagonal), Is.Zero);
        }

        [Test]
        public void ResolveReportsNoHitWhenNobodyIsInThePattern()
        {
            Assert.That(Resolve(new Vector2Int(5, 5)), Is.False);
        }

        [Test]
        public void ItemMarkersTrapsAndLootOnArmTilesAreCleared()
        {
            var center = new Vector2Int(5, 5);
            var itemCell = center + Vector2Int.right * 2;
            var trapCell = center + Vector2Int.down * 4;
            var lootCell = center + Vector2Int.left * 4;
            // Null marker values keep the test clear of Destroy, which edit mode rejects.
            ((Dictionary<Vector2Int, GameObject>)Field("_itemMarkers").GetValue(_controller))[itemCell] = null;
            ((Dictionary<Vector2Int, GameObject>)Field("_trapMarkers").GetValue(_controller))[trapCell] = null;
            ((IDictionary)Field("_demoTraps").GetValue(_controller))[trapCell] = new TowerTrapState();
            Field("_hasLoot").SetValue(_controller, true);
            Field("_lootCell").SetValue(_controller, lootCell);
            Resolve(center);
            Assert.That(((IDictionary)Field("_itemMarkers").GetValue(_controller)).Contains(itemCell), Is.False);
            Assert.That(((IDictionary)Field("_trapMarkers").GetValue(_controller)).Contains(trapCell), Is.False);
            Assert.That(((IDictionary)Field("_demoTraps").GetValue(_controller)).Contains(trapCell), Is.False);
            Assert.That(Field("_hasLoot").GetValue(_controller), Is.EqualTo(false));
        }

        [Test]
        public void ThingsOutsideThePatternAreLeftAlone()
        {
            var center = new Vector2Int(5, 5);
            var diagonal = center + new Vector2Int(2, 2);
            ((Dictionary<Vector2Int, GameObject>)Field("_itemMarkers").GetValue(_controller))[diagonal] = null;
            ((IDictionary)Field("_demoTraps").GetValue(_controller))[diagonal] = new TowerTrapState();
            Field("_hasLoot").SetValue(_controller, true);
            Field("_lootCell").SetValue(_controller, diagonal);
            Resolve(center);
            Assert.That(((IDictionary)Field("_itemMarkers").GetValue(_controller)).Contains(diagonal), Is.True);
            Assert.That(((IDictionary)Field("_demoTraps").GetValue(_controller)).Contains(diagonal), Is.True);
            Assert.That(Field("_hasLoot").GetValue(_controller), Is.EqualTo(true));
        }

        [Test]
        public void TheSprungTrapAtTheCenterStaysSoItCanBeRearmed()
        {
            var center = new Vector2Int(5, 5);
            ((IDictionary)Field("_demoTraps").GetValue(_controller))[center] = new TowerTrapState();
            Resolve(center);
            Assert.That(((IDictionary)Field("_demoTraps").GetValue(_controller)).Contains(center), Is.True);
        }

        [Test]
        public void PlayerOnAnArmTileTakesTheArmDamage()
        {
            var center = new Vector2Int(5, 5);
            _player.Hp = 99;
            _player.MaxHp = 99;
            _player.CurrentDefense = Defense;
            Field("_health").SetValue(_controller, 99);
            Field("_playerCell").SetValue(_controller, center + Vector2Int.right * 4);
            Assert.That(Resolve(center), Is.True);
            Assert.That(99 - _player.Hp, Is.EqualTo(((6 + PlayerLevel) * 2 - Defense) / 2));
        }

        [Test]
        public void FireElementDoublesAgainstWindAndQuartersAgainstWater()
        {
            var center = new Vector2Int(5, 5);
            int wind = AddCreature(center + Vector2Int.right, level: 1, genus: Element.Wind);
            int water = AddCreature(center + Vector2Int.left, level: 1, genus: Element.Water);
            Resolve(center);
            int power = (6 + PlayerLevel) * 2;
            Assert.That(Taken(wind), Is.EqualTo((power * 2 - Defense) / 2), "Retail doubles power on a positive affinity.");
            Assert.That(Taken(water), Is.EqualTo((power + ((-power + 3) >> 2) - Defense) / 2));
        }

        [Test]
        public void DamageIsAtLeastOne()
        {
            var center = new Vector2Int(5, 5);
            int tank = AddCreature(center + Vector2Int.up, level: 1, defense: 200);
            Resolve(center);
            Assert.That(Taken(tank), Is.EqualTo(1));
        }

        private List<(Vector2Int Cell, int Power)> Pattern(Vector2Int center) =>
            (List<(Vector2Int Cell, int Power)>)T.GetMethod("BlastTrapPattern", Flags).Invoke(null, new object[] { center });

        private List<(Vector2Int Cell, int Power)> Hits(Vector2Int center) =>
            (List<(Vector2Int Cell, int Power)>)T.GetMethod("BlastTrapHits", Flags).Invoke(_controller, new object[] { center });

        private bool Resolve(Vector2Int center) =>
            (bool)T.GetMethod("ResolveBlastTrap", Flags).Invoke(_controller, new object[] { center });

        private static FieldInfo Field(string name) => T.GetField(name, Flags);

        private readonly Dictionary<int, int> _startingHealth = new();

        private int AddCreature(Vector2Int cell, int level, int genus = 0, int defense = Defense)
        {
            var creatures = (IList)Field("_creatures").GetValue(_controller);
            var type = T.GetNestedType("CreatureState", BindingFlags.NonPublic);
            var state = Activator.CreateInstance(type);
            var actor = new CoreActor { Hp = 99, MaxHp = 99, Level = (byte)level, CurrentDefense = (byte)defense, Flags14 = (ushort)genus };
            type.GetField("Actor").SetValue(state, actor);
            type.GetField("Cell").SetValue(state, cell);
            type.GetField("Health").SetValue(state, 99);
            creatures.Add(state);
            _startingHealth[creatures.Count - 1] = 99;
            return creatures.Count - 1;
        }

        private int Taken(int creature)
        {
            var creatures = (IList)Field("_creatures").GetValue(_controller);
            var state = creatures[creature];
            return _startingHealth[creature] - ((CoreActor)state.GetType().GetField("Actor").GetValue(state)).Hp;
        }
    }
}
