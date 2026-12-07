#if AZDR_HARNESS
using System;
using System.Linq;
using AzureDreams.Harness;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace AzureDreams.Harness.Tests
{
    public class DevHarnessTests
    {
        private const string ProbeName = "test-probe";

        [TearDown]
        public void TearDown() => DevHarness.Unregister(ProbeName);

        private static JObject RunJson(string json) => JObject.Parse(DevHarness.Run(json));

        [Test]
        public void TryParse_ReadsNameAndArgs()
        {
            var ok = HarnessCommand.TryParse("{\"command\":\"ping\",\"x\":3}", out var command, out var error);

            Assert.IsTrue(ok, error);
            Assert.AreEqual("ping", command.Name);
            Assert.AreEqual(3, command.Args.Value<int>("x"));
        }

        [TestCase("{not json")]
        [TestCase("")]
        [TestCase("[1,2]")]
        [TestCase("42")]
        [TestCase("{}")]
        [TestCase("{\"command\":\"\"}")]
        [TestCase("{\"command\":7}")]
        public void TryParse_RejectsBadInputWithReadableError(string json)
        {
            var ok = HarnessCommand.TryParse(json, out var command, out var error);

            Assert.IsFalse(ok);
            Assert.IsNull(command);
            Assert.IsNotEmpty(error);
        }

        [TestCase("{not json")]
        [TestCase("")]
        [TestCase(null)]
        [TestCase("[1,2]")]
        [TestCase("{}")]
        public void Run_MalformedJson_ReturnsFailureAndDoesNotThrow(string json)
        {
            JObject result = null;

            Assert.DoesNotThrow(() => result = RunJson(json));
            Assert.IsFalse(result.Value<bool>("ok"));
            Assert.IsNotEmpty(result.Value<string>("error"));
        }

        [Test]
        public void Run_UnknownCommand_ReturnsFailureNamingTheCommand()
        {
            var result = RunJson("{\"command\":\"no-such-command\"}");

            Assert.IsFalse(result.Value<bool>("ok"));
            Assert.AreEqual("no-such-command", result.Value<string>("command"));
            StringAssert.Contains("no-such-command", result.Value<string>("error"));
        }

        [Test]
        public void Run_ThrowingHandler_IsCaughtAndReported()
        {
            DevHarness.Register(ProbeName, _ => throw new InvalidOperationException("probe blew up"));

            JObject result = null;
            Assert.DoesNotThrow(() => result = RunJson("{\"command\":\"" + ProbeName + "\"}"));

            Assert.IsFalse(result.Value<bool>("ok"));
            Assert.AreEqual(ProbeName, result.Value<string>("command"));
            StringAssert.Contains("probe blew up", result.Value<string>("error"));
        }

        [Test]
        public void Run_RegisteredHandler_ReceivesArgsAndItsResultIsReturned()
        {
            DevHarness.Register(ProbeName, c => new JObject { ["echo"] = c.Args.Value<string>("word") });

            var result = RunJson("{\"command\":\"" + ProbeName + "\",\"word\":\"hello\"}");

            Assert.IsTrue(result.Value<bool>("ok"));
            Assert.AreEqual(ProbeName, result.Value<string>("command"));
            Assert.AreEqual("hello", result["result"].Value<string>("echo"));
            Assert.IsNull(result["error"]);
        }

        [Test]
        public void Run_HandlerReturningNull_IsSuccessWithNullResult()
        {
            DevHarness.Register(ProbeName, _ => null);

            var result = RunJson("{\"command\":\"" + ProbeName + "\"}");

            Assert.IsTrue(result.Value<bool>("ok"));
            Assert.AreEqual(JTokenType.Null, result["result"].Type);
        }

        [Test]
        public void Register_DuplicateName_Throws()
        {
            DevHarness.Register(ProbeName, _ => null);

            Assert.Throws<InvalidOperationException>(() => DevHarness.Register(ProbeName, _ => null));
        }

        [Test]
        public void HarnessResult_ToJson_HasStableShape()
        {
            var success = JObject.Parse(HarnessResult.Success("a", new JObject { ["k"] = 1 }).ToJson());
            var failure = JObject.Parse(HarnessResult.Failure("b", "nope").ToJson());

            Assert.AreEqual(new[] { "command", "ok", "result" }, success.Properties().Select(p => p.Name).ToArray());
            Assert.AreEqual(new[] { "command", "ok", "error" }, failure.Properties().Select(p => p.Name).ToArray());
            Assert.AreEqual("nope", failure.Value<string>("error"));
        }

        [Test]
        public void Ping_IsRegisteredAndReplies()
        {
            var result = RunJson("{\"command\":\"ping\"}");

            Assert.IsTrue(result.Value<bool>("ok"));
            Assert.IsTrue(result["result"].Value<bool>("pong"));
        }

        [Test]
        public void State_ReportsSceneBuildInfoAndHarnessVersion()
        {
            var result = RunJson("{\"command\":\"state\"}");

            Assert.IsTrue(result.Value<bool>("ok"));
            var state = (JObject)result["result"];
            Assert.AreEqual(DevHarness.Version, state.Value<int>("harnessVersion"));
            Assert.IsNotNull(state["scene"]);
            Assert.IsNotEmpty(state["build"].Value<string>("unityVersion"));
            Assert.IsNotNull(state["build"]["platform"]);
        }

        [Test]
        public void HarnessTypes_ExistOnlyBecauseTheDefineIsSet()
        {
            var harnessTypes = typeof(DevHarness).Assembly.GetTypes().Where(t => t.Namespace == "AzureDreams.Harness");

            CollectionAssert.IsSubsetOf(
                new[] { "DevHarness", "HarnessCommand", "HarnessResult", "HarnessRunner" },
                harnessTypes.Select(t => t.Name).ToArray());
        }
    }
}
#endif
