using System;
using System.Reflection;
using AzureDreams.Core;
using AzureDreamsReimagined;
using NUnit.Framework;
using UnityEngine;
using CoreActor = AzureDreams.Core.ActorRecord;

namespace AzureDreamsReimagined.Tests
{
    // TASK-054.09: roll_actor_flag_once (dungeon/actor/state/roll_actor_flag_once.c) rolls only while
    // flags14 & 0x8000 is clear. apply_scaled_entity_velocity (dungeon/level/tile.c) clears that bit on every
    // ring actor, and every player turn-committing path calls it through process_unflagged_linked_entries, so
    // the roll is drawn once per actor per player turn, not once per floor.
    public sealed class SpeciesAiRollTests
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private const int Divisor = 2;
        private static readonly Vector2Int Origin = new(5, 5);
        private GameObject _root;
        private TowerGameController _controller;
        private TowerRunManager _run;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Species AI roll test");
            _root.SetActive(false);
            _controller = _root.AddComponent<TowerGameController>();
            SetField("_area", Enum.Parse(typeof(TowerGameController).GetNestedType("Area", BindingFlags.NonPublic), "Tower"));
            SetField("_floor", 10);
            SetField("_player", _root);
            SetField("_playerCell", Origin);
            SetField("_playerActor", new CoreActor { Hp = 20, MaxHp = 20, Level = 1 });
            SetField("_health", 100);
            _run = new TowerRunManager();
            _run.BeginRun(4242, 10, null, 20, 0, 1, string.Empty, 0);
            SetField("_towerRun", _run);
            var layout = new TowerFloorManager();
            layout.Generate(10, 7);
            layout.Dungeon.Grid[Origin.y, Origin.x] = DungeonGenerator.TileType.Floor;
            SetField("_towerItemTraps", new TowerItemTrapManager(layout, 123));
        }

        [TearDown]
        public void TearDown() => UnityEngine.Object.DestroyImmediate(_root);

        [Test]
        public void ARollRepeatsItsResultWithinOneTurn()
        {
            var actor = new CoreActor();
            PinRoll(passes: false);
            Assert.That(Roll(actor), Is.False);

            PinRoll(passes: true);
            Assert.That(Roll(actor), Is.False, "flags14 & 0x8000 stays set until the next player turn, so the result holds.");
        }

        [Test]
        public void AFailedRollCanSucceedOnALaterTurn()
        {
            var actor = new CoreActor();
            PinRoll(passes: false);
            Assert.That(Roll(actor), Is.False);

            Assert.That(_controller.TryTowerAction(Vector2Int.zero), Is.True);

            PinRoll(passes: true);
            Assert.That(Roll(actor), Is.True, "the player turn cleared flags14 & 0x8000, so the actor rolls again.");
        }

        [Test]
        public void APassedRollCanFailOnALaterTurn()
        {
            var actor = new CoreActor();
            PinRoll(passes: true);
            Assert.That(Roll(actor), Is.True);

            Assert.That(_controller.TryTowerAction(Vector2Int.zero), Is.True);

            PinRoll(passes: false);
            Assert.That(Roll(actor), Is.False, "roll_actor_flag_once clears action_state_flags 0x100 on a failed redraw.");
        }

        // Seed the tower RNG so the next RollSpawnRange(Divisor) passes (== 0) or fails.
        private void PinRoll(bool passes)
        {
            for (uint seed = 1; ; seed++)
            {
                _run.Rng.Seed = seed;
                if (((int)Call("RollSpawnRange", Divisor) == 0) != passes) continue;
                _run.Rng.Seed = seed;
                return;
            }
        }

        private bool Roll(CoreActor actor) => (bool)Call("RollSpeciesAiOnce", actor, Divisor);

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
