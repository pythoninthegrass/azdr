using System.Collections;
using System.Reflection;
using AzureDreams.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AzureDreamsReimagined.Tests
{
    public sealed class BeldoPresentationTests
    {
        private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;

        [TestCase(ArtStyle.Classic)]
        [TestCase(ArtStyle.Reimagined)]
        public void BeldoResolvesToHisRetailSpriteWithoutTheFamiliarRegistry(ArtStyle style)
        {
            var savedStyle = AssetMode.Current;
            var host = new GameObject("Beldo presentation test");
            try
            {
                AssetMode.Select(style, save: false);
                var controller = host.AddComponent<TowerGameController>();
                var type = typeof(TowerGameController);
                var fallback = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/AzureDreams/Prefabs/Mossling.prefab");
                Assert.That(fallback, Is.Not.Null);
                type.GetField("_creaturePrefab", Instance).SetValue(controller, fallback);

                var prefab = (GameObject)type.GetMethod("MonsterPrefab", Instance)
                    .Invoke(controller, new object[] { (MonsterSpecies)56 });
                Assert.That(prefab.name, Is.EqualTo("Beldo"));
                var actor = Object.Instantiate(prefab, host.transform);
                Assert.That(actor.GetComponentInChildren<MeshRenderer>(), Is.Null);
                var view = actor.GetComponentInChildren<MonsterTurnSpriteView>();
                Assert.That(view, Is.Not.Null);
                Assert.That(typeof(MonsterTurnSpriteView).GetMethod("UseRetailBeldo", Instance)
                    .Invoke(view, null), Is.True);
                Assert.That(view.GetComponent<SpriteRenderer>().sprite.texture,
                    Is.SameAs(AssetMode.Load<Texture2D>("Tower/Retail/Beldo/Boss")));
            }
            finally
            {
                Object.DestroyImmediate(host);
                AssetMode.Select(savedStyle, save: false);
            }
        }

        [TestCase(ArtStyle.Classic, ArtStyle.Reimagined)]
        [TestCase(ArtStyle.Reimagined, ArtStyle.Classic)]
        public void SwitchingArtRebuildsTheLiveRetailBeldoBank(ArtStyle initialStyle, ArtStyle nextStyle)
        {
            const string bossPath = "Tower/Retail/Beldo/Boss";
            var savedStyle = AssetMode.Current;
            var actor = new GameObject("Beldo art switch test");
            var renderer = actor.AddComponent<SpriteRenderer>();
            var view = actor.AddComponent<MonsterTurnSpriteView>();
            var type = typeof(MonsterTurnSpriteView);
            var spritesField = type.GetField("_beldoSprites", Instance);
            var clipsField = type.GetField("_beldoClips", Instance);
            var update = type.GetMethod("LateUpdate", Instance);
            try
            {
                AssetMode.Select(initialStyle, save: false);
                type.GetMethod("OnEnable", Instance).Invoke(view, null);
                Assert.That(type.GetMethod("UseRetailBeldo", Instance).Invoke(view, null), Is.True);
                type.GetMethod("BeldoSummonSword", Instance).Invoke(view, null);
                update.Invoke(view, null);

                var oldSprites = (Sprite[])spritesField.GetValue(view);
                var oldClips = (IDictionary)clipsField.GetValue(view);
                Assert.That(oldClips["summon"], Is.Not.Null);
                var oldFrame = renderer.sprite;
                var pose = oldFrame.name;
                var swordArgs = new object[1];
                Assert.That(type.GetMethod("TryGetBeldoSword", Instance).Invoke(view, swordArgs), Is.True);
                var plantedSword = (Sprite)swordArgs[0];

                AssetMode.Select(nextStyle, save: false);
                update.Invoke(view, null);

                var reusedBanks = (ReferenceEquals(spritesField.GetValue(view), oldSprites),
                    ReferenceEquals(clipsField.GetValue(view), oldClips));
                Assert.That(reusedBanks, Is.EqualTo((false, false)), "Sprite and clip bank reuse after switching art");
                Assert.That(oldFrame == null, Is.True, "Prior sprite was not released");
                Assert.That(plantedSword != null, Is.True, "The arena lost its planted sword sprite");
                Assert.That(renderer.sprite.name, Is.EqualTo(pose), "Sword summon changed pose");
                Assert.That(spritesField.GetValue(view), Does.Contain(renderer.sprite));
                Assert.That(renderer.sprite.texture, Is.SameAs(AssetMode.Load<Texture2D>(bossPath)));
                Assert.That(type.GetProperty("RetailBeldoForm", Instance).GetValue(view).ToString(),
                    Is.EqualTo("Sword"));
            }
            finally
            {
                type.GetMethod("OnDisable", Instance).Invoke(view, null);
                Object.DestroyImmediate(actor);
                AssetMode.Select(savedStyle, save: false);
            }
        }
    }
}
