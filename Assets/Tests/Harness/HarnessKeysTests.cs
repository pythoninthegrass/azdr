#if AZDR_HARNESS
using AzureDreams.Harness;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine.InputSystem;

namespace AzureDreams.Harness.Tests
{
    public class HarnessKeysTests
    {
        private Keyboard _keyboard;

        [SetUp]
        public void SetUp() => _keyboard = InputSystem.AddDevice<Keyboard>();

        [TearDown]
        public void TearDown()
        {
            HarnessKeyDriver.Reset();
            InputSystem.RemoveDevice(_keyboard);
        }

        private static JObject Run(string json) => JObject.Parse(DevHarness.Run(json));

        [TestCase("Enter", Key.Enter)]
        [TestCase("enter", Key.Enter)]
        [TestCase("return", Key.Enter)]
        [TestCase("q", Key.Q)]
        [TestCase("Escape", Key.Escape)]
        [TestCase("up", Key.UpArrow)]
        [TestCase("Space", Key.Space)]
        public void NamesResolveToKeys(string name, Key expected)
        {
            Assert.IsNull(HarnessKeys.Resolve(name, out var key));
            Assert.AreEqual(expected, key);
        }

        [TestCase("")]
        [TestCase("NotAKey")]
        [TestCase("None")]
        public void UnknownNamesAreRefused(string name) =>
            StringAssert.Contains("unknown key", HarnessKeys.Resolve(name, out _));

        [Test]
        public void KeyCommandNeedsAKeyName()
        {
            var reply = Run("{\"command\":\"key\"}");
            Assert.IsFalse(reply.Value<bool>("ok"));
            StringAssert.Contains("key", reply.Value<string>("error"));
        }

        [TestCase(0)]
        [TestCase(601)]
        public void FramesOutsideTheRangeAreRefused(int frames)
        {
            var reply = Run("{\"command\":\"key\",\"key\":\"Enter\",\"frames\":" + frames + "}");
            Assert.IsFalse(reply.Value<bool>("ok"));
            StringAssert.Contains("frames", reply.Value<string>("error"));
        }

        [Test]
        public void KeyIsDownUntilTheFramesRunOut()
        {
            var reply = Run("{\"command\":\"key\",\"key\":\"Enter\",\"frames\":2}");
            Assert.IsTrue(reply.Value<bool>("ok"), reply.ToString());
            InputSystem.Update();
            Assert.IsTrue(_keyboard.enterKey.isPressed);

            HarnessKeyDriver.Tick();
            InputSystem.Update();
            Assert.IsTrue(_keyboard.enterKey.isPressed, "still held after one of two frames");

            HarnessKeyDriver.Tick();
            InputSystem.Update();
            Assert.IsFalse(_keyboard.enterKey.isPressed);
        }

        [TestCase(0)]
        [TestCase(30001)]
        public void MillisecondsOutsideTheRangeAreRefused(int ms)
        {
            var reply = Run("{\"command\":\"key\",\"key\":\"Enter\",\"ms\":" + ms + "}");
            Assert.IsFalse(reply.Value<bool>("ok"));
            StringAssert.Contains("ms", reply.Value<string>("error"));
        }

        [Test]
        public void FramesAndMillisecondsTogetherAreRefused()
        {
            var reply = Run("{\"command\":\"key\",\"key\":\"Enter\",\"frames\":3,\"ms\":500}");
            Assert.IsFalse(reply.Value<bool>("ok"));
            StringAssert.Contains("not both", reply.Value<string>("error"));
        }

        [Test]
        public void KeyIsDownUntilTheMillisecondsRunOut()
        {
            var reply = Run("{\"command\":\"key\",\"key\":\"Q\",\"ms\":2000}");
            Assert.IsTrue(reply.Value<bool>("ok"), reply.ToString());
            Assert.AreEqual(2000, reply.Value<JObject>("result").Value<int>("ms"));
            InputSystem.Update();
            Assert.IsTrue(_keyboard.qKey.isPressed);

            HarnessKeyDriver.Tick(1.5f);
            InputSystem.Update();
            Assert.IsTrue(_keyboard.qKey.isPressed, "still held after 1.5 of 2 s");

            HarnessKeyDriver.Tick(0.5f);
            InputSystem.Update();
            Assert.IsFalse(_keyboard.qKey.isPressed);
        }

        [Test]
        public void MillisecondHoldIgnoresFrameCount()
        {
            Run("{\"command\":\"key\",\"key\":\"Q\",\"ms\":1000}");
            for (var i = 0; i < 10; i++) HarnessKeyDriver.Tick(0.01f);
            InputSystem.Update();
            Assert.IsTrue(_keyboard.qKey.isPressed, "ten short frames must not release a one second hold");
        }

        [Test]
        public void SecondKeyIsRefusedWhileOneIsHeld()
        {
            Run("{\"command\":\"key\",\"key\":\"Enter\",\"frames\":5}");
            var reply = Run("{\"command\":\"key\",\"key\":\"Q\"}");
            Assert.IsFalse(reply.Value<bool>("ok"));
            StringAssert.Contains("already held", reply.Value<string>("error"));
        }
    }
}
#endif
