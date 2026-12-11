#if AZDR_HARNESS
using System;
using System.Collections.Generic;
using System.Linq;
using AzureDreams.Harness;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace AzureDreams.Harness.Tests
{
    public class HarnessPrefsTests
    {
        private Func<string, string> _originalGet;

        [SetUp]
        public void SetUp() => _originalGet = HarnessPrefs.Get;

        [TearDown]
        public void TearDown() => HarnessPrefs.Get = _originalGet;

        private static JObject Run(string json) => JObject.Parse(DevHarness.Run(json));

        [Test]
        public void ParseSeeds_ReadsEachPrefParamAsKeyAndValue()
        {
            var seeds = HarnessPrefs.ParseSeeds("http://127.0.0.1:8123/index.html?pref=ad_language%3Dpt-BR&pref=ad_other%3Da+b");

            CollectionAssert.AreEqual(
                new[] { ("ad_language", "pt-BR"), ("ad_other", "a b") },
                seeds.Select(s => (s.Key, s.Value)).ToArray());
        }

        [Test]
        public void ParseSeeds_KeepsEqualsSignsInTheValue()
        {
            var seeds = HarnessPrefs.ParseSeeds("http://h/index.html?pref=ad_k%3Da%3Db");

            Assert.AreEqual("a=b", seeds.Single().Value);
        }

        [TestCase("http://h/index.html")]
        [TestCase("http://h/index.html?other=1")]
        [TestCase("http://h/index.html?pref=")]
        [TestCase("http://h/index.html?pref=noequals")]
        [TestCase("http://h/index.html?pref=%3Dvalue")]
        [TestCase("http://h/index.html?pref=other_key%3D1")]
        [TestCase("http://h/index.html?pref=ad_%3D1")]
        [TestCase("")]
        [TestCase(null)]
        public void ParseSeeds_IgnoresMissingMalformedAndNonAdKeys(string url)
        {
            Assert.IsEmpty(HarnessPrefs.ParseSeeds(url));
        }

        [Test]
        public void ParseSeeds_StopsAtTheFragment()
        {
            var seeds = HarnessPrefs.ParseSeeds("http://h/index.html?pref=ad_a%3D1#pref=ad_b%3D2");

            Assert.AreEqual("ad_a", seeds.Single().Key);
        }

        [Test]
        public void ApplySeeds_WritesEverySeedThroughTheSetterAndReturnsTheCount()
        {
            var written = new List<(string, string)>();

            var count = HarnessPrefs.ApplySeeds("http://h/index.html?pref=ad_language%3Dpt-BR&pref=x%3D1", (k, v) => written.Add((k, v)));

            Assert.AreEqual(1, count);
            CollectionAssert.AreEqual(new[] { ("ad_language", "pt-BR") }, written);
        }

        [Test]
        public void PrefCommand_ReturnsTheStoredValue()
        {
            HarnessPrefs.Get = key => key == "ad_language" ? "pt-BR" : null;

            var reply = Run("{\"command\":\"pref\",\"key\":\"ad_language\"}");

            Assert.IsTrue(reply.Value<bool>("ok"), reply.ToString());
            Assert.AreEqual("ad_language", reply["result"].Value<string>("key"));
            Assert.AreEqual("pt-BR", reply["result"].Value<string>("value"));
        }

        [Test]
        public void PrefCommand_ReturnsNullForAnUnsetKey()
        {
            HarnessPrefs.Get = _ => null;

            var reply = Run("{\"command\":\"pref\",\"key\":\"ad_language\"}");

            Assert.IsTrue(reply.Value<bool>("ok"), reply.ToString());
            Assert.AreEqual(JTokenType.Null, reply["result"]["value"].Type);
        }

        [TestCase("{\"command\":\"pref\"}")]
        [TestCase("{\"command\":\"pref\",\"key\":\"\"}")]
        [TestCase("{\"command\":\"pref\",\"key\":\"other\"}")]
        public void PrefCommand_RefusesAMissingOrNonAdKey(string json)
        {
            var reply = Run(json);

            Assert.IsFalse(reply.Value<bool>("ok"), reply.ToString());
            Assert.IsNotEmpty(reply.Value<string>("error"));
        }
    }
}
#endif
