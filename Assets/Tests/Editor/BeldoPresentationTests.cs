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
    }
}
