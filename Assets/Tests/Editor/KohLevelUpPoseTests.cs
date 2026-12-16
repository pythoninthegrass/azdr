using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AzureDreamsReimagined.EditorTests
{
    public sealed class KohLevelUpPoseTests
    {
        private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;
        private GameObject _root;
        private KohSpriteView _view;
        private SpriteRenderer _body;
        private Sprite _idle;
        private ArtStyle _previousStyle;

        [SetUp]
        public void SetUp()
        {
            _previousStyle = AssetMode.Current;
            _root = new GameObject("Koh pose test");
            _root.SetActive(false);
            _view = _root.AddComponent<KohSpriteView>();
            var visual = new GameObject("Body");
            visual.transform.SetParent(_root.transform, false);
            _body = visual.AddComponent<SpriteRenderer>();
            _idle = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), Vector2.zero);
            var locomotion = new Sprite[85];
            Array.Fill(locomotion, _idle);
            Set("_renderer", _body);
            Set("_retailFrames", locomotion);
        }

        [TearDown]
        public void TearDown()
        {
            Call("ReleaseHdActionFrames");
            if (typeof(KohSpriteView).GetField("_returnPoseFrames", Instance).GetValue(_view) is Sprite[] frames)
                foreach (Sprite frame in frames) Object.DestroyImmediate(frame);
            Object.DestroyImmediate(_root);
            Object.DestroyImmediate(_idle);
            AssetMode.Select(_previousStyle, save: false);
        }

        [TestCase(ArtStyle.Classic)]
        [TestCase(ArtStyle.Reimagined)]
        public void LevelUpLatchesFacingAtStartThenHopsAndLandsOnReturnCels(ArtStyle style)
        {
            AssetMode.Select(style, save: false);
            var camera = _root.AddComponent<Camera>();
            camera.transform.rotation = Quaternion.Euler(0f, 45f, 0f);
            Set("_gameplayCamera", camera);

            _view.SetFacing(new Vector2(1f, -1f)); // World octant 3, camera-relative octant 2.
            Call("PresentLevelUp", 0f);
            _view.SetFacing(Vector2.left);
            camera.transform.rotation = Quaternion.identity;
            AssertReturnCel(5);
            float standingY = _body.transform.localPosition.y;
            Assert.That(_body.sprite.rect.width, Is.EqualTo(style == ArtStyle.Classic ? 64 : 192));
            Assert.That(_body.sprite.pivot.y / _body.sprite.rect.height, Is.EqualTo(8.75f / 64f).Within(0.0001f));

            Call("PresentLevelUp", 10f / 30f);
            AssertReturnCel(4);
            Assert.That(_body.transform.localPosition.y - standingY, Is.EqualTo(0.28f).Within(0.001f));
            Assert.That(_body.sprite.pivot.y / _body.sprite.rect.height, Is.EqualTo(9.75f / 64f).Within(0.0001f));

            Call("PresentLevelUp", 18f / 30f);
            AssertReturnCel(5);
            Assert.That(_body.transform.localPosition.y, Is.EqualTo(standingY));
            Call("PresentLevelUp", 2.39f);
            AssertReturnCel(5);

            Call("PresentLevelUp", -1f);
            Call("LateUpdate");
            Assert.That(_body.sprite, Is.SameAs(_idle));
            Assert.That(_body.flipX, Is.False);
        }

        [TestCase(5.25f, 8)]
        [TestCase(5.75f, 9)]
        [TestCase(7.25f, 10)]
        public void ClassicHeldWalkUsesNativePassingCels(float clock, int expectedColumn)
        {
            AssetMode.Select(ArtStyle.Classic, save: false);
            var lift = new Sprite[5 * 19];
            lift[expectedColumn] = _idle;
            Set("_liftFrames", lift);
            Set("_lifting", true);
            Set("_liftStartedAt", Time.time - 10f);
            Set("_clock", clock);

            Call("PresentBody", 4, true, false);
            Assert.That(_body.sprite, Is.SameAs(_idle));
        }

        private void AssertReturnCel(int column)
        {
            Call("LateUpdate");
            Rect rect = _body.sprite.rect;
            Assert.That(rect.x / rect.width, Is.EqualTo(column), "Return-bank column");
            Assert.That(rect.y / rect.height, Is.EqualTo(2), "Return-bank row for octant 2");
            Assert.That(_body.flipX, Is.True, "Return-bank mirror for octant 2");
        }

        private void Set(string field, object value) =>
            typeof(KohSpriteView).GetField(field, Instance).SetValue(_view, value);

        private void Call(string method, params object[] args) =>
            typeof(KohSpriteView).GetMethod(method, Instance).Invoke(_view, args);
    }
}
