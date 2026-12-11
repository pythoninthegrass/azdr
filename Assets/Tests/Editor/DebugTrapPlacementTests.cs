using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace AzureDreamsReimagined.Tests
{
    public class DebugTrapPlacementTests
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        private TowerItemTrapManager _manager;
        private Vector2Int _cell;

        [SetUp]
        public void SetUp()
        {
            var floor = new TowerFloorManager();
            floor.Generate(1, 7);
            _manager = new TowerItemTrapManager(floor, 123);
            for (int y = 3; y < floor.SideLength - 3 && _cell == default; y++)
                for (int x = 3; x < floor.SideLength - 3 && _cell == default; x++)
                    if (floor.IsWalkable(x, y)) _cell = new Vector2Int(x, y);
            Assert.That(_cell, Is.Not.EqualTo(default(Vector2Int)), "The generated floor has no walkable cell.");
        }

        [Test]
        public void ArmedTrapIsRevealedAndActive()
        {
            Assert.That(Place(_cell, armed: true), Is.True);
            var trap = _manager.TrapAt(_cell);
            Assert.That(trap.IsRevealed, Is.True);
            Assert.That(trap.IsActive, Is.True);
            Assert.That(EffectOf(trap), Is.EqualTo("Bomb"));
        }

        [Test]
        public void DisarmedTrapIsRevealedAndInactive()
        {
            Assert.That(Place(_cell, armed: false), Is.True);
            var trap = _manager.TrapAt(_cell);
            Assert.That(trap.IsRevealed, Is.True);
            Assert.That(trap.IsActive, Is.False);
        }

        [Test]
        public void PlacingOverAnExistingTrapReplacesIt()
        {
            Place(_cell, armed: true);
            Assert.That(Place(_cell, armed: false), Is.True);
            Assert.That(_manager.TrapAt(_cell).IsActive, Is.False);
        }

        [Test]
        public void AWallCellRefusesTheTrap()
        {
            Assert.That(Place(Vector2Int.zero, armed: true), Is.False);
        }

        private bool Place(Vector2Int cell, bool armed) =>
            (bool)typeof(TowerItemTrapManager).GetMethod("PlaceDebugTrap", Flags)
                .Invoke(_manager, new object[] { cell, Enum.Parse(EffectProperty.PropertyType, "Bomb"), armed });

        private static PropertyInfo EffectProperty => typeof(TowerTrapState).GetProperty("Effect", Flags);

        private static string EffectOf(TowerTrapState trap) => EffectProperty.GetValue(trap).ToString();
    }
}
