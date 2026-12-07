using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using AzureDreams.Core;
using AzureDreamsReimagined;
using NUnit.Framework;
using UnityEngine;
using CoreActor = AzureDreams.Core.ActorRecord;
using CoreDungeon = AzureDreams.Core.DungeonGenerator;
namespace AzureDreamsReimagined.Tests
{
    // Picket's "Steal something" and "Throw up" collar commands: 2 MP each (native 0x200),
    // Steal only while empty-handed and Throw up only while carrying a stolen item.
    public class PicketCommandTests
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private const int PicketMpRaw = 512; // native spend_actor_mp(actor, 0x200)

        private GameObject _root;
        private TowerGameController _controller;
        private TowerFloorManager _layout;
        private TowerItemTrapManager _traps;
        private GameObject _view;
        private CoreActor _picket;
        private CoreActor _enemy;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Picket command test");
            // Active: DropTowerReward queues a ground-item icon coroutine on this component.
            _view = new GameObject("Picket familiar");
            _view.transform.SetParent(_root.transform);
            _controller = _root.AddComponent<TowerGameController>();
            var type = typeof(TowerGameController);
            Field("_area").SetValue(_controller, Enum.Parse(type.GetNestedType("Area", BindingFlags.NonPublic), "Tower"));
            Field("_useGeneratedTowerFloors").SetValue(_controller, true);
            // A minimal walkable floor so DropTowerReward can place the thrown item (as ViperEggTests).
            _layout = new TowerFloorManager();
            var dungeon = new CoreDungeon(1, 1);
            var roomsProperty = typeof(CoreDungeon).GetProperty("Rooms");
            Array rooms = (Array)roomsProperty.GetValue(dungeon);
            Type roomType = rooms.GetType().GetElementType();
            object room = Activator.CreateInstance(roomType);
            foreach (var (member, value) in new[] { ("X", 5), ("Y", 5), ("Width", 8), ("Height", 8) })
            {
                var field = roomType.GetField(member, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (field != null) field.SetValue(room, value);
                else roomType.GetProperty(member, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                    .SetValue(room, value);
            }
            rooms.SetValue(room, 0);
            typeof(CoreDungeon).GetProperty("RoomCount").SetValue(dungeon, 1);
            var grid = (Array)typeof(CoreDungeon).GetProperty("Grid").GetValue(dungeon);
            object floorTile = Enum.Parse(grid.GetType().GetElementType(), "Floor");
            object wallTile = Enum.Parse(grid.GetType().GetElementType(), "Wall");
            for (int y = 0; y < grid.GetLength(0); y++)
                for (int x = 0; x < grid.GetLength(1); x++) grid.SetValue(wallTile, y, x);
            for (int y = 5; y < 13; y++)
                for (int x = 5; x < 13; x++) grid.SetValue(floorTile, y, x);
            _layout.GetType().GetProperty("Dungeon").SetValue(_layout, dungeon);
            _layout.GetType().GetProperty("Heights").SetValue(_layout, new int[64, 64]);
            var openCells = (IList)typeof(TowerFloorManager).GetField("_openCells", BindingFlags.Instance | BindingFlags.NonPublic)
                .GetValue(_layout);
            for (int y = 5; y < 13; y++)
                for (int x = 5; x < 13; x++) openCells.Add(new Vector2Int(x, y));
            _traps = new TowerItemTrapManager(_layout, 1);
            Field("_towerFloorLayout").SetValue(_controller, _layout);
            Field("_towerItemTraps").SetValue(_controller, _traps);
            Field("_floor").SetValue(_controller, 1);
            Field("_familiar").SetValue(_controller, _view);
            _picket = new CoreActor { Species = (byte)MonsterSpecies.PICKET, Hp = 20, MaxHp = 20,
                MaxMp = 10, MpRaw = 10 * 256, Level = 1, Luck = 32 };
            Field("_familiarActor").SetValue(_controller, _picket);
            Field("_familiarCell").SetValue(_controller, new Vector2Int(5, 5));
            Field("_playerCell").SetValue(_controller, new Vector2Int(1, 1));
            _enemy = new CoreActor { Hp = 20, MaxHp = 20, Level = 1, Luck = 32 };
            AddCreature(new Vector2Int(6, 5), _enemy, 6);
            var run = new TowerRunManager();
            run.BeginRun(4242, 1, null, 20, 0, 1, string.Empty, 0);
            Field("_towerRun").SetValue(_controller, run);
            Field("_runInventory").SetValue(_controller, run.RunInventory);
        }

        [TearDown]
        public void TearDown()
        {
            if (_root) UnityEngine.Object.DestroyImmediate(_root);
        }

        [Test]
        public void StealIsTheDefaultPicketCommandLabel()
        {
            Assert.That(Call("HasSpeciesCommand", _picket), Is.EqualTo(true), "Steal must be a collar command.");
            Assert.That((string)Call("SpeciesCommandLabel", _picket), Does.Contain("Steal"));
            Assert.That(Call("IsDirectionalSpecies", _picket), Is.EqualTo(false),
                "The Picket commands aim themselves, like the native dash.");
        }

        [Test]
        public void ThrowUpTakesOverTheLabelOnlyWhileCarryingAStolenItem()
        {
            StockedBag();
            Assert.That(Steal(), Is.EqualTo(true), "The setup steal must land so the label can flip.");
            Assert.That((string)Call("SpeciesCommandLabel", _picket), Does.Contain("Throw"));
        }

        [Test]
        public void StealCostsTwoMpAndMovesOneItemOutOfTheBag()
        {
            var bag = StockedBag();
            int before = _picket.MpRaw;
            Assert.That(Steal(), Is.EqualTo(true), "The steal command was not dispatched.");
            Assert.That(_picket.MpRaw, Is.EqualTo(before - PicketMpRaw), "Steal must cost the native 2 MP.");
            Assert.That(bag.DungeonItems, Is.Empty, "Steal must take exactly one item out of the bag.");
            Assert.That(Messages() ?? string.Empty, Does.Contain("stole"),
                "A successful steal announces the stolen item.");
        }

        [Test]
        public void StealIsRefusedWhileAlreadyCarryingAndWhileOutOfMp()
        {
            var bag = StockedBag();
            Assert.That(Steal(), Is.EqualTo(true), "The setup steal must land for the refusal checks.");
            // A carrying Picket dispatches Throw up, so the steal refusal is checked directly.
            Assert.That(StealDirect(), Is.EqualTo(false), "A Picket that already carries cannot steal again.");
            Assert.That(bag.DungeonItems, Is.Empty, "The refused steal must not empty the bag either.");

            var second = new Inventory();
            second.AddDungeonItem(ItemSystem.CreateFloorItem(1, ItemKind.Herb, 0));
            Field("_runInventory").SetValue(_controller, second);
            _picket.MpRaw = 0;
            Assert.That(StealDirect(), Is.EqualTo(false),
                "SpendMonsterMp refuses an exhausted familiar, so nothing is spent or taken.");
            Assert.That(second.DungeonItems, Has.Count.EqualTo(1), "The exhausted steal must not touch the bag.");
        }

        [Test]
        public void ThrowUpCostsTwoMpAndDropsTheCarriedItem()
        {
            var bag = StockedBag();
            Steal();
            _picket.MpRaw = 10 * 256;
            int before = _picket.MpRaw;
            Assert.That(Call("TryFamiliarSpeciesAbility", _picket, _view, new Vector2Int(5, 5), Vector2Int.zero),
                Is.EqualTo(true), "The throw up command was not dispatched.");
            Assert.That(_picket.MpRaw, Is.EqualTo(before - PicketMpRaw), "Throw up must cost the native 2 MP.");
            Assert.That(Messages() ?? string.Empty, Does.Contain("threw up"),
                "A successful throw up announces the vomited item.");
        }

        [Test]
        public void ThrowUpIsRefusedEmptyHandedAndSavesTheMp()
        {
            StockedBag();
            Assert.That(Steal(), Is.EqualTo(true), "The setup steal must land so the Picket starts empty-handed.");
            // Spend the carried item first; the next dispatch is the empty-handed throw up.
            Assert.That(Call("TryFamiliarSpeciesAbility", _picket, _view, new Vector2Int(5, 5), Vector2Int.zero),
                Is.EqualTo(true));
            int before = _picket.MpRaw;
            Assert.That(Call("TryFamiliarSpeciesAbility", _picket, _view, new Vector2Int(5, 5), Vector2Int.zero),
                Is.EqualTo(true), "The command is dispatched for the Picket species.");
            Assert.That(_picket.MpRaw, Is.EqualTo(before),
                "An empty-handed Picket must not spend the throw up cost.");
        }

        private Inventory StockedBag()
        {
            var bag = (Inventory)Field("_runInventory").GetValue(_controller);
            bag.AddDungeonItem(ItemSystem.CreateFloorItem(1, ItemKind.Herb, 0));
            return bag;
        }

        private bool Steal() => (bool)Call("TryFamiliarSpeciesAbility", _picket, _view, new Vector2Int(5, 5),
            Vector2Int.zero);

        private bool StealDirect() => (bool)Call("TryPicketSteal", _picket, _view);

        private string Messages() => (string)Field("_speciesActionMessages").GetValue(_controller);

        private void AddCreature(Vector2Int cell, CoreActor actor, int health)
        {
            var state = Activator.CreateInstance(typeof(TowerGameController).GetNestedType("CreatureState",
                BindingFlags.NonPublic), nonPublic: true);
            var type = state.GetType();
            type.GetField("Actor").SetValue(state, actor);
            type.GetField("Cell").SetValue(state, cell);
            type.GetField("Health").SetValue(state, health);
            ((IList)Field("_creatures").GetValue(_controller)).Add(state);
        }

        private FieldInfo Field(string name) => typeof(TowerGameController).GetField(name, Flags);

        private object Call(string name, params object[] args)
        {
            var method = typeof(TowerGameController).GetMethod(name, Flags | BindingFlags.Static);
            Assert.That(method, Is.Not.Null, "Missing method: " + name);
            return method.Invoke(_controller, args);
        }
    }
}