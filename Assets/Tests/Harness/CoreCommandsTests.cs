#if AZDR_HARNESS
using System;
using AzureDreams.Harness;
using AzureDreamsReimagined;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace AzureDreams.Harness.Tests
{
    public class CoreCommandsTests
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
        public void TearDown()
        {
            HarnessGameLocator.Provider = _originalProvider;
            HarnessConsole.Unregister("probe");
        }

        private static JObject Run(string json) => JObject.Parse(DevHarness.Run(json));

        private static string Error(JObject reply)
        {
            Assert.IsFalse(reply.Value<bool>("ok"), reply.ToString());
            return reply.Value<string>("error");
        }

        [Test]
        public void Teleport_Cell_CallsTheGameAndEchoesTheTarget()
        {
            var reply = Run("{\"command\":\"teleport\",\"cell\":[4,9]}");

            Assert.IsTrue(reply.Value<bool>("ok"), reply.ToString());
            Assert.AreEqual((4, 9), _game.LastCell);
            Assert.AreEqual(4, reply["result"]["cell"][0].Value<int>());
        }

        [Test]
        public void Teleport_Position_CallsTheGameWithWorldXz()
        {
            var reply = Run("{\"command\":\"teleport\",\"position\":[10.5,12]}");

            Assert.IsTrue(reply.Value<bool>("ok"), reply.ToString());
            Assert.AreEqual((10.5f, 12f), _game.LastPosition);
        }

        [Test]
        public void Teleport_GameRejection_BecomesAnError()
        {
            _game.CellError = "cell (0, 0) is out of bounds";

            StringAssert.Contains("out of bounds", Error(Run("{\"command\":\"teleport\",\"cell\":[0,0]}")));
        }

        [TestCase("{\"command\":\"teleport\"}")]
        [TestCase("{\"command\":\"teleport\",\"cell\":[1,2],\"position\":[1,2]}")]
        [TestCase("{\"command\":\"teleport\",\"cell\":[1]}")]
        [TestCase("{\"command\":\"teleport\",\"cell\":[1,\"a\"]}")]
        [TestCase("{\"command\":\"teleport\",\"cell\":[1.5,2]}")]
        [TestCase("{\"command\":\"teleport\",\"position\":[1]}")]
        [TestCase("{\"command\":\"teleport\",\"position\":\"x\"}")]
        public void Teleport_BadArguments_AreRejectedWithoutTouchingTheGame(string json)
        {
            Assert.IsNotEmpty(Error(Run(json)));
            Assert.IsNull(_game.LastCell);
            Assert.IsNull(_game.LastPosition);
        }

        [Test]
        public void InvulnerableAndVulnerable_ToggleTheFlagAndReportIt()
        {
            Assert.IsTrue(Run("{\"command\":\"invulnerable\"}")["result"].Value<bool>("invulnerable"));
            Assert.IsTrue(_game.Invulnerable);
            Assert.IsTrue(Run("{\"command\":\"state\"}")["result"]["game"].Value<bool>("invulnerable"));

            Assert.IsFalse(Run("{\"command\":\"vulnerable\"}")["result"].Value<bool>("invulnerable"));
            Assert.IsFalse(_game.Invulnerable);
        }

        [Test]
        public void FreezeAndResume_ToggleTheFlagAndReportIt()
        {
            Assert.IsTrue(Run("{\"command\":\"freeze\"}")["result"].Value<bool>("frozen"));
            Assert.IsTrue(_game.Frozen);
            Assert.IsFalse(Run("{\"command\":\"resume\"}")["result"].Value<bool>("frozen"));
            Assert.IsFalse(_game.Frozen);
        }

        [Test]
        public void Coordinates_OnOffAndToggle()
        {
            Assert.IsTrue(Run("{\"command\":\"coordinates\",\"on\":true}")["result"].Value<bool>("coordinates"));
            Assert.IsTrue(_game.Coordinates);
            Assert.IsFalse(Run("{\"command\":\"coordinates\"}")["result"].Value<bool>("coordinates"));
            Assert.IsTrue(Run("{\"command\":\"coordinates\"}")["result"].Value<bool>("coordinates"));
            Assert.IsFalse(Run("{\"command\":\"coordinates\",\"on\":false}")["result"].Value<bool>("coordinates"));
        }

        [Test]
        public void Coordinates_NonBooleanOn_IsRejected()
        {
            Assert.IsNotEmpty(Error(Run("{\"command\":\"coordinates\",\"on\":\"yes\"}")));
        }

        [TestCase("teleport", "{\"command\":\"teleport\",\"cell\":[1,1]}")]
        [TestCase("invulnerable", "{\"command\":\"invulnerable\"}")]
        [TestCase("freeze", "{\"command\":\"freeze\"}")]
        [TestCase("coordinates", "{\"command\":\"coordinates\",\"on\":true}")]
        public void GameCommands_WithoutAGame_FailReadably(string name, string json)
        {
            HarnessGameLocator.Provider = () => null;

            StringAssert.Contains("no game", Error(Run(json)).ToLowerInvariant());
            Assert.IsNotNull(name);
        }

        [Test]
        public void State_ReportsGameVitalsPositionAndMode()
        {
            var game = Run("{\"command\":\"state\"}")["result"]["game"];

            Assert.AreEqual("Tower", game.Value<string>("area"));
            Assert.AreEqual(7, game.Value<int>("floor"));
            Assert.AreEqual(21, game["hp"].Value<int>("current"));
            Assert.AreEqual(30, game["hp"].Value<int>("max"));
            Assert.AreEqual(4, game["mp"].Value<int>("current"));
            Assert.AreEqual(9, game["mp"].Value<int>("max"));
            Assert.AreEqual(3f, game["position"][0].Value<float>());
            Assert.AreEqual(5, game["cell"][1].Value<int>());
            Assert.IsFalse(game.Value<bool>("frozen"));
            Assert.IsFalse(game.Value<bool>("coordinates"));
        }

        [Test]
        public void State_InsideAnInterior_ReportsTheInteriorId()
        {
            _game.InteriorId = "Interior_14_monster_shop";

            var game = Run("{\"command\":\"state\"}")["result"]["game"];

            Assert.AreEqual("Interior_14_monster_shop", game.Value<string>("interior"));
        }

        [TestCase(null)]
        [TestCase("")]
        public void State_OutsideAnInterior_ReportsNullInterior(string id)
        {
            _game.InteriorId = id;

            var game = Run("{\"command\":\"state\"}")["result"]["game"];

            Assert.IsTrue(game.Value<JObject>().ContainsKey("interior"));
            Assert.AreEqual(JTokenType.Null, game["interior"].Type);
        }

        [Test]
        public void ConsoleState_ReportsTheInterior()
        {
            _game.InteriorId = "Interior_14_monster_shop";
            var inside = Run("{\"command\":\"console\",\"line\":\"state\"}")["result"]["lines"][0].Value<string>();
            _game.InteriorId = null;
            var outside = Run("{\"command\":\"console\",\"line\":\"state\"}")["result"]["lines"][0].Value<string>();

            StringAssert.Contains("interior=Interior_14_monster_shop", inside);
            StringAssert.Contains("interior=none", outside);
        }

        [Test]
        public void State_WithoutAGame_StillAnswersWithNullGame()
        {
            HarnessGameLocator.Provider = () => null;

            var reply = Run("{\"command\":\"state\"}");

            Assert.IsTrue(reply.Value<bool>("ok"));
            Assert.AreEqual(JTokenType.Null, reply["result"]["game"].Type);
            Assert.AreEqual(DevHarness.Version, reply["result"].Value<int>("harnessVersion"));
        }

        [Test]
        public void Console_Help_ListsTheBuiltInVerbs()
        {
            var lines = Run("{\"command\":\"console\",\"line\":\"help\"}")["result"]["lines"].ToObject<string[]>();

            CollectionAssert.IsSubsetOf(new[] { "help", "state" }, Array.ConvertAll(lines, l => l.Split(' ')[0]));
        }

        [Test]
        public void Console_RunsARegisteredVerbWithItsArguments()
        {
            HarnessConsole.Register("probe", "echo the arguments", args => new[] { "got " + string.Join("|", args) });

            var lines = Run("{\"command\":\"console\",\"line\":\"  probe a   b \"}")["result"]["lines"].ToObject<string[]>();

            CollectionAssert.AreEqual(new[] { "got a|b" }, lines);
        }

        [Test]
        public void Console_UnknownEmptyAndThrowingVerbs_AreErrors()
        {
            StringAssert.Contains("unknown console verb", Error(Run("{\"command\":\"console\",\"line\":\"nope\"}")));
            Assert.IsNotEmpty(Error(Run("{\"command\":\"console\",\"line\":\"   \"}")));
            Assert.IsNotEmpty(Error(Run("{\"command\":\"console\"}")));

            HarnessConsole.Register("probe", "throws", _ => throw new InvalidOperationException("verb blew up"));
            StringAssert.Contains("verb blew up", Error(Run("{\"command\":\"console\",\"line\":\"probe\"}")));
        }

        [Test]
        public void Console_DuplicateVerb_Throws()
        {
            HarnessConsole.Register("probe", "one", _ => new string[0]);

            Assert.Throws<InvalidOperationException>(() => HarnessConsole.Register("probe", "two", _ => new string[0]));
        }

        [TestCase(5, 5, 12, null)]
        [TestCase(0, 5, 12, "out of bounds")]
        [TestCase(5, 11, 12, "out of bounds")]
        [TestCase(11, 5, 12, "out of bounds")]
        [TestCase(1, 1, 12, null)]
        [TestCase(10, 10, 12, null)]
        public void TeleportRules_RejectCellsOutsideTheInnerGrid(int x, int y, int size, string expected)
        {
            var error = HarnessTeleportRules.CheckTowerCell(x, y, size, (_, __) => false);

            if (expected == null) Assert.IsNull(error);
            else StringAssert.Contains(expected, error);
        }

        [Test]
        public void TeleportRules_RejectABlockedCell()
        {
            var error = HarnessTeleportRules.CheckTowerCell(5, 5, 12, (x, y) => x == 5 && y == 5);

            StringAssert.Contains("not walkable", error);
        }
    }
}
#endif
