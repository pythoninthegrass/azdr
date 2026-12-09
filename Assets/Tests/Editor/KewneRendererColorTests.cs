using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace AzureDreamsReimagined.Tests
{
    public class KewneRendererColorTests
    {
        private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        private static readonly System.Type View = typeof(KewneSpriteView);
        private static readonly Color Dimmed = new Color(0.25f, 0.25f, 0.25f, 1f);

        private GameObject _host;
        private Texture2D _atlas;
        private KewneSpriteView _view;
        private SpriteRenderer _renderer;

        [SetUp]
        public void SetUp()
        {
            _host = new GameObject("Kewne color EditMode stub");
            _view = _host.AddComponent<KewneSpriteView>();
            _atlas = new Texture2D(512, 320);
            View.GetField("_atlas", Instance).SetValue(_view, _atlas);
            // Awake does not run in EditMode, so build the renderer the way Awake does.
            View.GetMethod("Awake", Instance).Invoke(_view, null);
            View.GetField("_frames", Instance).SetValue(_view, new Sprite[40]);
            _renderer = _host.GetComponentInChildren<SpriteRenderer>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_host) Object.DestroyImmediate(_host);
            if (_atlas) Object.DestroyImmediate(_atlas);
        }

        private void LateUpdate() => View.GetMethod("LateUpdate", Instance).Invoke(_view, null);

        private void SetHold(bool hold) => View.GetProperty("HoldRendererColor", Instance).SetValue(_view, hold);

        [Test]
        public void LateUpdate_ResetsRendererColorToWhiteByDefault()
        {
            Assert.IsNotNull(_renderer);
            _renderer.color = Dimmed;
            LateUpdate();
            Assert.AreEqual(Color.white, _renderer.color);
        }

        [Test]
        public void LateUpdate_KeepsRendererColorWhileHeld()
        {
            Assert.IsNotNull(_renderer);
            SetHold(true);
            _renderer.color = Dimmed;
            LateUpdate();
            Assert.AreEqual(Dimmed, _renderer.color);
        }

        [Test]
        public void LateUpdate_ResetsRendererColorAfterHoldIsReleased()
        {
            Assert.IsNotNull(_renderer);
            SetHold(true);
            _renderer.color = Dimmed;
            LateUpdate();
            SetHold(false);
            LateUpdate();
            Assert.AreEqual(Color.white, _renderer.color);
        }
    }
}
