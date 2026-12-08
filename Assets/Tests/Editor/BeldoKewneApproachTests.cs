using System.Reflection;
using AzureDreams.Core;
using NUnit.Framework;
using UnityEngine;

namespace AzureDreamsReimagined.Tests
{
    public class BeldoKewneApproachTests
    {
        private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;
        private const BindingFlags Static = BindingFlags.Static | BindingFlags.NonPublic;
        private static readonly System.Type Controller = typeof(TowerGameController);

        private GameObject _host;
        private TowerGameController _controller;
        private ArtStyle _savedStyle;
        private Texture2D _retailTexture;

        [SetUp]
        public void SetUp()
        {
            _host = new GameObject("Beldo Kewne EditMode Stub");
            _controller = _host.AddComponent<TowerGameController>();
            _savedStyle = AssetMode.Current;
        }

        [TearDown]
        public void TearDown()
        {
            AssetMode.Select(_savedStyle, save: false);
            Controller.GetField("s_plantedSeraphimHd", Static)?.SetValue(null, null);
            if (_retailTexture) Object.DestroyImmediate(_retailTexture);
            if (_host) Object.DestroyImmediate(_host);
        }

        private bool IsAbsorbed(ActorRecord actor) =>
            (bool)Controller.GetMethod("IsAbsorbedKewne", Instance).Invoke(_controller, new object[] { actor });

        private void SetAbsorbed(bool value) =>
            Controller.GetField("_beldoKewneAbsorbed", Instance).SetValue(_controller, value);

        private Sprite PlantedSprite(Sprite retail) =>
            (Sprite)Controller.GetMethod("PlantedSeraphimSprite", Static).Invoke(null, new object[] { retail });

        private Sprite MakeRetailSword()
        {
            _retailTexture = new Texture2D(11, 21);
            return Sprite.Create(_retailTexture, new Rect(0, 0, 11, 21), new Vector2(0.5f, 0.2f), 16f);
        }

        [Test]
        public void KewneIsNotAbsorbedBeforeTheFusion()
        {
            var kewne = new ActorRecord { Species = (byte)MonsterSpecies.KEWNE };
            Assert.That(IsAbsorbed(kewne), Is.False);
        }

        [Test]
        public void OnlyKewneIsAbsorbedAfterTheFusion()
        {
            SetAbsorbed(true);
            Assert.That(IsAbsorbed(new ActorRecord { Species = (byte)MonsterSpecies.KEWNE }), Is.True);
            Assert.That(IsAbsorbed(new ActorRecord { Species = (byte)MonsterSpecies.FROG }), Is.False);
            Assert.That(IsAbsorbed(null), Is.False);
        }

        [Test]
        public void ResettingTheEncounterReleasesKewne()
        {
            SetAbsorbed(true);
            Controller.GetMethod("ResetBeldoEncounter", Instance).Invoke(_controller, null);
            Assert.That(IsAbsorbed(new ActorRecord { Species = (byte)MonsterSpecies.KEWNE }), Is.False);
        }

        [Test]
        public void ClassicKeepsTheRetailPlantedSword()
        {
            AssetMode.Select(ArtStyle.Classic, save: false);
            var retail = MakeRetailSword();
            Assert.That(PlantedSprite(retail), Is.SameAs(retail));
        }

        [Test]
        public void RedesignedPlantedSwordKeepsRetailHeightAndBuriedPivot()
        {
            AssetMode.Select(ArtStyle.Reimagined, save: false);
            var retail = MakeRetailSword();
            var planted = PlantedSprite(retail);

            Assert.That(planted, Is.Not.SameAs(retail), "SwordPlanted.png must load in Redesigned mode");
            Assert.That(planted.rect.height / planted.pixelsPerUnit,
                Is.EqualTo(retail.rect.height / retail.pixelsPerUnit).Within(0.001f));
            Assert.That(planted.pivot.y / planted.rect.height,
                Is.EqualTo(retail.pivot.y / retail.rect.height).Within(0.001f));
            Assert.That(planted.pivot.x / planted.rect.width, Is.EqualTo(0.5f).Within(0.001f));
        }
    }
}
