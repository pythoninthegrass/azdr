using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace AzureDreamsReimagined.Tests
{
    public class TerrainTrapTests
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private const int Step = 32;
        private static readonly Vector2Int Center = new(8, 8);
        private static readonly Vector2Int OtherCenter = new(16, 16);
        private GameObject _root;
        private TowerGameController _controller;
        private TowerFloorManager _floor;
        private Random.State _randomState;

        [SetUp]
        public void SetUp()
        {
            _randomState = Random.state;
            _root = new GameObject("Terrain trap test");
            _root.SetActive(false);
            _controller = _root.AddComponent<TowerGameController>();
            _floor = new TowerFloorManager();
            GenerateTestFloor(4, 7);
            Field("_area").SetValue(_controller, Enum.Parse(Field("_area").FieldType, "Tower"));
            Field("_useGeneratedTowerFloors").SetValue(_controller, true);
            Field("_towerFloorLayout").SetValue(_controller, _floor);
            Field("_towerItemTraps").SetValue(_controller, new TowerItemTrapManager(_floor, 7));
            Field("_stairCell").SetValue(_controller, new Vector2Int(24, 24));
            OpenPatch(Center);
            OpenPatch(OtherCenter);
        }

        [TearDown]
        public void TearDown()
        {
            RemoveRenderObjects();
            Object.DestroyImmediate(_root);
            Random.state = _randomState;
        }

        [Test]
        public void PatchIsFiveByFiveAndLeavesWallsAndElevatorFixed()
        {
            var wall = Center + Vector2Int.left;
            var elevator = Center + Vector2Int.right;
            InvokeOn(_floor, "CloseCell", wall);
            Field("_stairCell").SetValue(_controller, elevator);
            var before = Heights();

            ChangeTerrain(Center, Step);

            var changed = Heights().Keys.Where(cell => Height(cell) != before[cell]);
            Assert.That(changed, Is.EquivalentTo(Patch(Center).Except(new[] { wall, elevator })));
        }

        [TestCase(Step)]
        [TestCase(-Step)]
        public void EachCellUsesItsOwnOneToThreeStepRoll(int direction)
        {
            var before = Heights();
            Random.InitState(170);
            var expected = Patch(Center).ToDictionary(cell => cell, _ => Random.Range(0, 3) + 1);
            Assert.That(expected.Values.Distinct(), Is.EquivalentTo(new[] { 1, 2, 3 }));

            Random.InitState(170);
            ChangeTerrain(Center, direction);

            foreach (var cell in Patch(Center))
                Assert.That(Height(cell) - before[cell], Is.EqualTo(direction * expected[cell]), $"Cell {cell}");
        }

        [TestCase(Step)]
        [TestCase(-Step)]
        public void OtherTerrainTrapCannotChangeOrExtendTheActivePatch(int direction)
        {
            var before = Heights();
            ChangeTerrain(Center, direction);
            var active = Heights();
            FinishTurn(10);

            var rng = Random.state;
            ChangeTerrain(Center + Vector2Int.right, -direction);
            ChangeTerrain(OtherCenter, -direction);
            Assert.That(Heights(), Is.EquivalentTo(active));
            Assert.That(Random.state, Is.EqualTo(rng));

            FinishTurn(21);
            Assert.That(Heights(), Is.EquivalentTo(before));
            ChangeTerrain(OtherCenter, -direction);
            Assert.That(Height(OtherCenter), Is.Not.EqualTo(before[OtherCenter]));
        }

        [Test]
        public void RestoresUnevenHeightsAndMovesKohAndGroundItemsWithTheFloor()
        {
            var itemCell = Center + Vector2Int.up;
            var koh = ViewAt(Center);
            var item = ViewAt(itemCell);
            Field("_player").SetValue(_controller, koh);
            Field("_playerCell").SetValue(_controller, Center);
            ((IDictionary)Field("_itemMarkers").GetValue(_controller)).Add(itemCell, item);
            float kohY = koh.transform.position.y;
            float itemY = item.transform.position.y;
            var before = Heights();

            ChangeTerrain(Center, Step);
            Assert.That(koh.transform.position.y, Is.EqualTo(kohY + (Height(Center) - before[Center]) / 64f));
            Assert.That(item.transform.position.y, Is.EqualTo(itemY + (Height(itemCell) - before[itemCell]) / 64f));
            var active = Heights();

            FinishTurn(20);
            Assert.That(Heights(), Is.EquivalentTo(active));
            FinishTurn(21);
            Assert.That(Heights(), Is.EquivalentTo(before));
            Assert.That(koh.transform.position.y, Is.EqualTo(kohY));
            Assert.That(item.transform.position.y, Is.EqualTo(itemY));
        }

        [Test]
        public void FloorCleanupClearsTheLockoutAndPendingRestoration()
        {
            ChangeTerrain(Center, Step);
            RemoveRenderObjects();
            Invoke("ClearGenerated");
            GenerateTestFloor(5, 8);
            OpenPatch(OtherCenter);
            Field("_towerItemTraps").SetValue(_controller, new TowerItemTrapManager(_floor, 8));
            var before = Heights();
            FinishTurn(10);

            ChangeTerrain(OtherCenter, -Step);

            Assert.That(Height(OtherCenter), Is.LessThan(before[OtherCenter]));
            var active = Heights();
            FinishTurn(21);
            Assert.That(Heights(), Is.EquivalentTo(active), "The old floor's restore must not affect this floor.");
            FinishTurn(31);
            Assert.That(Heights(), Is.EquivalentTo(before));
        }

        private static IEnumerable<Vector2Int> Patch(Vector2Int center)
        {
            for (int y = -2; y <= 2; y++)
                for (int x = -2; x <= 2; x++)
                    yield return center + new Vector2Int(x, y);
        }

        private void GenerateTestFloor(int floor, int seed)
        {
            _floor.Generate(floor, seed);
            typeof(TowerFloorManager).GetProperty("Retail").SetValue(_floor, null);
        }

        private void OpenPatch(Vector2Int center)
        {
            var openCells = (List<Vector2Int>)_floor.OpenCells;
            foreach (var cell in Patch(center))
            {
                _floor.Dungeon.Grid[cell.y, cell.x] = AzureDreams.Core.DungeonGenerator.TileType.Floor;
                if (!openCells.Contains(cell)) openCells.Add(cell);
                _floor.SetHeight(cell.x, cell.y, Step * ((cell.x + cell.y) % 3));
            }
        }

        private Dictionary<Vector2Int, int> Heights() => _floor.OpenCells
            .Concat(Patch(Center)).Concat(Patch(OtherCenter)).Distinct().ToDictionary(cell => cell, Height);

        private int Height(Vector2Int cell) => _floor.GroundHeight(cell.x, cell.y);

        private GameObject ViewAt(Vector2Int cell)
        {
            var view = new GameObject("Terrain follower");
            view.transform.SetParent(_root.transform);
            view.transform.position = new Vector3(cell.x, Height(cell) / 64f + 1f, cell.y);
            return view;
        }

        private void ChangeTerrain(Vector2Int center, int direction)
        {
            RemoveMeshes();
            Invoke("ChangeTrapTerrain", center, direction);
        }

        private void FinishTurn(int turns)
        {
            RemoveMeshes();
            Field("_completedTowerTurns").SetValue(_controller, turns);
            Invoke("RestoreExpiredTrapTerrain");
        }

        private void RemoveRenderObjects()
        {
            RemoveMeshes();
            var materials = (Dictionary<Material, Material>)Field("_wallVisibilityMaterials").GetValue(_controller);
            foreach (var material in materials.Values)
                Object.DestroyImmediate(material);
            materials.Clear();
        }

        // The fixture checks layout data and view transforms; dispose of generated render meshes immediately in EditMode.
        private void RemoveMeshes()
        {
            foreach (var mesh in (List<Mesh>)Field("_ownedManagedFloorMeshes").GetValue(_controller))
                Object.DestroyImmediate(mesh);
            ((List<Mesh>)Field("_ownedManagedFloorMeshes").GetValue(_controller)).Clear();
            foreach (string name in new[] { "_managedFloorMesh", "_managedWallMesh" })
                Object.DestroyImmediate((GameObject)Field(name).GetValue(_controller));
        }

        private static FieldInfo Field(string name) => typeof(TowerGameController).GetField(name, Flags);
        private void Invoke(string name, params object[] args) => InvokeOn(_controller, name, args);
        private static void InvokeOn(object target, string name, params object[] args) =>
            target.GetType().GetMethod(name, Flags).Invoke(target, args);
    }
}
