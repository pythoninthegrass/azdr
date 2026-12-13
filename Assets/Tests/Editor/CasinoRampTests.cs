using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace AzureDreamsReimagined.Tests
{
    public class CasinoRampTests
    {
        private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
        private GameObject _controllerObject;
        private GameObject _roomObject;
        private GameObject _playerObject;
        private TowerGameController _controller;
        private TownInteriorScene _room;

        [SetUp]
        public void SetUp()
        {
            _controllerObject = new GameObject("Casino ramp controller");
            _controllerObject.SetActive(false);
            _controller = _controllerObject.AddComponent<TowerGameController>();
            _roomObject = new GameObject("Casino ramp interior");
            _roomObject.SetActive(false);
            _room = _roomObject.AddComponent<TownInteriorScene>();
            _room.interiorId = "Interior_06_casino_2";
            _playerObject = new GameObject("Casino ramp player");
            _playerObject.transform.position = new Vector3(17.9f, .55f, 9.5f);

            Set(_controller, "_interior", _room);
            Set(_controller, "_player", _playerObject);
            Set(_controller, "_townHeights", Resources.Load<TextAsset>("Town/Interiors/Interior_06_casino_2/heights").bytes);
            Type areaType = typeof(TowerGameController).GetNestedType("Area", BindingFlags.NonPublic);
            Set(_controller, "_area", Enum.Parse(areaType, "Town"));
        }

        [TearDown]
        public void TearDown()
        {
            if (_controllerObject) UnityEngine.Object.DestroyImmediate(_controllerObject);
            if (_roomObject) UnityEngine.Object.DestroyImmediate(_roomObject);
            if (_playerObject) UnityEngine.Object.DestroyImmediate(_playerObject);
        }

        [Test]
        public void MovementWalksUpRampAndSlidesBackDownWithoutJumping()
        {
            bool slidingWasObserved = false;
            for (int i = 0; i < 120 && _playerObject.transform.position.x > 13.7f; i++)
                _controller.MoveInTown(Vector2.left, .016f);

            Vector3 top = _playerObject.transform.position;
            Assert.That(top.x, Is.LessThanOrEqualTo(13.8f));
            Assert.That(top.y, Is.EqualTo(4.55f).Within(.15f));
            Assert.That((float)Get(_controller, "_townJumpHeight"), Is.EqualTo(0f).Within(.01f));

            for (int i = 0; i < 120 && (_playerObject.transform.position.x < 17.99f || (bool)Get(_controller, "_casinoRampSliding")); i++)
            {
                _controller.MoveInTown(Vector2.right, .016f);
                slidingWasObserved |= (bool)Get(_controller, "_casinoRampSliding");
            }

            Assert.That(slidingWasObserved, Is.True);
            Assert.That((bool)Get(_controller, "_casinoRampSliding"), Is.False);
            Assert.That(_playerObject.transform.position.x, Is.GreaterThan(17.9f));
            Assert.That((float)Get(_controller, "_townJumpHeight"), Is.EqualTo(0f).Within(.01f));
        }

        [Test]
        public void RampSurfaceAllowsFeetOnTopAndColliderHasSolidMesh()
        {
            MethodInfo heightQuery = typeof(TowerGameController).GetMethod("TryCasinoRampHeight", PrivateInstance);
            object[] args = { new Vector3(16f, 0f, 9.5f), 0f, false };
            Assert.That(heightQuery.Invoke(_controller, args), Is.EqualTo(true));
            Assert.That((float)args[1], Is.EqualTo(2f).Within(.15f));
            args = new object[] { new Vector3(13.5f, 0f, 9.5f), 0f, false };
            Assert.That(heightQuery.Invoke(_controller, args), Is.EqualTo(true));
            Assert.That((float)args[1], Is.EqualTo(4f).Within(.15f));

            MethodInfo positionOpen = typeof(TowerGameController).GetMethod("TownPlayerPositionOpen", PrivateInstance);
            Assert.That(positionOpen.Invoke(_controller, new object[] { new Vector3(16f, 0f, 9.5f), Vector3.zero, 0f }), Is.EqualTo(false));
            Assert.That(positionOpen.Invoke(_controller, new object[] { new Vector3(16f, 0f, 9.5f), Vector3.zero, 2f }), Is.EqualTo(true));



            typeof(TowerGameController).GetMethod("BuildCasinoRampCollider", PrivateInstance).Invoke(_controller, null);
            MeshCollider collider = _controllerObject.GetComponentInChildren<MeshCollider>();
            Assert.That(collider, Is.Not.Null);
            Assert.That(collider.sharedMesh, Is.Not.Null);
            Assert.That(collider.sharedMesh.vertexCount, Is.GreaterThan(0));
        }

        [Test]
        public void MovementCrossesRouletteRimWhereCasinoGridIsSolid()
        {
            var wheel = new GameObject("Roulette wheel support");
            try
            {
                wheel.transform.position = new Vector3(13.5f, 0f, 13.5f);
                Set(_controller, "_wheel", wheel);
                var ramp = new Vector3(13.4f, 4.55f, 9.5f);
                var rim = new Vector3(13.4f, 0f, 11.1f);
                var outsideWheel = new Vector3(12.9f, 0f, 10.54f);
                var solidNeighbor = new Vector3(12f, 0f, 10f);
                MethodInfo height = typeof(TowerGameController).GetMethod("RetailTownHeight", PrivateInstance);
                MethodInfo positionOpen = typeof(TowerGameController).GetMethod("TownPlayerPositionOpen", PrivateInstance);

                // Both destinations round to (13, 11), but only one is supported by the wheel.
                Assert.That(height.Invoke(_controller, new object[] { rim }), Is.EqualTo(-128f));
                Assert.That(height.Invoke(_controller, new object[] { outsideWheel }), Is.EqualTo(-128f));
                Assert.That(positionOpen.Invoke(_controller, new object[] { outsideWheel, ramp, 4f }), Is.False);
                Assert.That(height.Invoke(_controller, new object[] { solidNeighbor }), Is.EqualTo(-128f));
                Assert.That(positionOpen.Invoke(_controller, new object[] { solidNeighbor, ramp, 4f }), Is.False);
                Assert.That(positionOpen.Invoke(_controller, new object[] { rim, Vector3.left, 0f }), Is.False,
                    "Floor-level feet must still be blocked by the raised wheel.");

                _playerObject.transform.position = ramp;
                for (int i = 0; i < 120 && _playerObject.transform.position.z < 11.4f; i++)
                    _controller.MoveInTown(Vector2.up, .016f);

                Assert.That(_playerObject.transform.position.z, Is.GreaterThan(11.3f),
                    "Koh should cross the solid grid sample onto the supported rim.");
                for (int i = 0; i < 120; i++)
                    _controller.MoveInTown(Vector2.zero, .016f);
                Assert.That(_playerObject.transform.position.y, Is.InRange(1.54f, 2.56f),
                    "Koh should land on the wheel.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(wheel);
            }
        }

        private static object Get(object target, string name) => target.GetType().GetField(name, PrivateInstance).GetValue(target);
        private static void Set(object target, string name, object value) => target.GetType().GetField(name, PrivateInstance).SetValue(target, value);
    }
}

