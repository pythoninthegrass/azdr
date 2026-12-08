#if AZDR_HARNESS
using System;
using AzureDreams.Harness;
using AzureDreamsReimagined;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace AzureDreams.Harness.Tests
{
    public class QueryCommandsTests
    {
        private FakeHarnessGame _game;
        private Func<IHarnessGame> _originalProvider;

        [SetUp]
        public void SetUp()
        {
            _game = new FakeHarnessGame();
            _originalProvider = HarnessGameLocator.Provider;
            HarnessGameLocator.Provider = () => _game;
        }

        [TearDown]
        public void TearDown() => HarnessGameLocator.Provider = _originalProvider;

        private static JObject Run(string json) => JObject.Parse(DevHarness.Run(json));

        private static JObject Ok(JObject reply)
        {
            Assert.IsTrue(reply.Value<bool>("ok"), reply.ToString());
            return (JObject)reply["result"];
        }

        private static string Error(JObject reply)
        {
            Assert.IsFalse(reply.Value<bool>("ok"), reply.ToString());
            return reply.Value<string>("error");
        }

        [Test]
        public void ItemInfo_ReportsTheResolvedItemAndItsNativeValues()
        {
            var result = Ok(Run("{\"command\":\"item_info\",\"item\":\"gold\"}"));

            Assert.AreEqual("gold", _game.LastItemInfo);
            Assert.AreEqual("GOLD", result.Value<string>("item"));
            Assert.AreEqual(15, result.Value<int>("kind"));
            Assert.AreEqual(2, result.Value<int>("id"));
            Assert.AreEqual(3, result.Value<int>("power"));
            Assert.AreEqual(150, result.Value<int>("resale"));
        }

        [Test]
        public void ItemInfo_ForAnItemWithoutPower_ReportsNullPower()
        {
            _game.ItemHasPower = false;

            var result = Ok(Run("{\"command\":\"item_info\",\"item\":\"pita\"}"));

            Assert.AreEqual(JTokenType.Null, result["power"].Type);
        }

        [Test]
        public void ItemInfo_GameRejection_BecomesAnError()
        {
            _game.ItemInfoError = "item: unknown name \"nope\"";

            StringAssert.Contains("unknown name", Error(Run("{\"command\":\"item_info\",\"item\":\"nope\"}")));
        }

        [TestCase("{\"command\":\"item_info\"}")]
        [TestCase("{\"command\":\"item_info\",\"item\":\"\"}")]
        [TestCase("{\"command\":\"item_info\",\"item\":3}")]
        public void ItemInfo_BadArguments_AreRejectedWithoutTouchingTheGame(string json)
        {
            Assert.IsNotEmpty(Error(Run(json)));
            Assert.IsNull(_game.LastItemInfo);
        }

        [Test]
        public void MonsterInfo_DefaultsToLevelOneAndReportsTheStats()
        {
            var result = Ok(Run("{\"command\":\"monster_info\",\"species\":\"kewne\"}"));

            Assert.AreEqual(("kewne", 1), _game.LastMonsterInfo);
            Assert.AreEqual("KEWNE", result.Value<string>("species"));
            Assert.AreEqual(1, result.Value<int>("level"));
            Assert.AreEqual(12, result.Value<int>("hp"));
            Assert.AreEqual(100, result.Value<int>("mp"));
            Assert.AreEqual(6, result.Value<int>("atk"));
            Assert.AreEqual(6, result.Value<int>("def"));
            Assert.AreEqual(32, result.Value<int>("luck"));
        }

        [Test]
        public void MonsterInfo_PassesTheLevel()
        {
            Ok(Run("{\"command\":\"monster_info\",\"species\":\"kewne\",\"level\":20}"));

            Assert.AreEqual(("kewne", 20), _game.LastMonsterInfo);
        }

        [Test]
        public void MonsterInfo_GameRejection_BecomesAnError()
        {
            _game.MonsterInfoError = "species: unknown name \"nope\"";

            StringAssert.Contains("unknown name", Error(Run("{\"command\":\"monster_info\",\"species\":\"nope\"}")));
        }

        [TestCase("{\"command\":\"monster_info\"}")]
        [TestCase("{\"command\":\"monster_info\",\"species\":\"\"}")]
        [TestCase("{\"command\":\"monster_info\",\"species\":\"kewne\",\"level\":0}")]
        [TestCase("{\"command\":\"monster_info\",\"species\":\"kewne\",\"level\":100}")]
        [TestCase("{\"command\":\"monster_info\",\"species\":\"kewne\",\"level\":1.5}")]
        public void MonsterInfo_BadArguments_AreRejectedWithoutTouchingTheGame(string json)
        {
            Assert.IsNotEmpty(Error(Run(json)));
            Assert.IsNull(_game.LastMonsterInfo);
        }

        [Test]
        public void FloorInfo_ListsTheSpeciesForTheFloor()
        {
            var result = Ok(Run("{\"command\":\"floor_info\",\"floor\":3}"));

            Assert.AreEqual(3, _game.LastFloorInfo);
            Assert.AreEqual(3, result.Value<int>("floor"));
            CollectionAssert.AreEqual(new[] { "NOISE", "TROLL" }, result["species"].ToObject<string[]>());
        }

        [Test]
        public void FloorInfo_GameRejection_BecomesAnError()
        {
            _game.FloorInfoError = "floor 99 has no encounter table";

            StringAssert.Contains("no encounter table", Error(Run("{\"command\":\"floor_info\",\"floor\":99}")));
        }

        [TestCase("{\"command\":\"floor_info\"}")]
        [TestCase("{\"command\":\"floor_info\",\"floor\":0}")]
        [TestCase("{\"command\":\"floor_info\",\"floor\":\"3\"}")]
        public void FloorInfo_BadArguments_AreRejectedWithoutTouchingTheGame(string json)
        {
            Assert.IsNotEmpty(Error(Run(json)));
            Assert.IsNull(_game.LastFloorInfo);
        }

        [Test]
        public void Queries_WithoutAGame_AreRefused()
        {
            HarnessGameLocator.Provider = () => null;

            foreach (var json in new[]
            {
                "{\"command\":\"item_info\",\"item\":\"gold\"}", "{\"command\":\"monster_info\",\"species\":\"kewne\"}",
                "{\"command\":\"floor_info\",\"floor\":1}",
            })
                StringAssert.Contains("no game controller", Error(Run(json)));
        }
    }
}
#endif
