#if AZDR_HARNESS
using AzureDreams.Harness;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace AzureDreams.Harness.Tests
{
    public class HarnessBridgeTests
    {
        [Test]
        public void Receive_Ping_ReturnsOkJson()
        {
            var result = JObject.Parse(HarnessBridge.Receive("{\"command\":\"ping\"}"));

            Assert.IsTrue(result.Value<bool>("ok"));
            Assert.IsTrue(result["result"].Value<bool>("pong"));
        }

        [TestCase("{bad")]
        [TestCase("")]
        [TestCase(null)]
        public void Receive_BadInput_ReturnsFailureJsonAndDoesNotThrow(string json)
        {
            string raw = null;

            Assert.DoesNotThrow(() => raw = HarnessBridge.Receive(json));
            Assert.IsFalse(JObject.Parse(raw).Value<bool>("ok"));
        }

        [Test]
        public void ReadyFlagName_IsTheDocumentedGlobal()
        {
            Assert.AreEqual("azdrHarnessReady", HarnessBridge.ReadyFlag);
            Assert.AreEqual("azdrHarness", HarnessBridge.EntryPoint);
        }
    }
}
#endif
