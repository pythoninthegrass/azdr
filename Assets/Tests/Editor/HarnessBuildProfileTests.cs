using System.IO;
using NUnit.Framework;

namespace AzureDreams.Reimagined.EditorTests
{
    // Guards the release/dev split: only the Web-Dev profile and the bridge plugin may carry AZDR_HARNESS.
    public sealed class HarnessBuildProfileTests
    {
        private const string Profiles = "Assets/Settings/Build Profiles/";

        [Test]
        public void ReleaseWebProfile_DoesNotDefineHarness()
        {
            var text = File.ReadAllText(Profiles + "Web.asset");

            StringAssert.DoesNotContain("AZDR_HARNESS", text);
        }

        [Test]
        public void WebDevProfile_DefinesHarness()
        {
            var text = File.ReadAllText(Profiles + "Web-Dev.asset");

            StringAssert.Contains("m_HasScriptingDefines: 1", text);
            StringAssert.Contains("- AZDR_HARNESS", text);
            StringAssert.Contains("m_Name: Web-Dev", text);
        }

        [Test]
        public void BridgePlugin_IsExcludedWithoutTheDefine()
        {
            var meta = File.ReadAllText("Assets/Plugins/WebGL/AzureHarness.jslib.meta");

            StringAssert.Contains("defineConstraints:", meta);
            StringAssert.Contains("- AZDR_HARNESS", meta);
        }

        [Test]
        public void ProfilesHaveDistinctMetaGuids()
        {
            var release = File.ReadAllLines(Profiles + "Web.asset.meta")[1];
            var dev = File.ReadAllLines(Profiles + "Web-Dev.asset.meta")[1];

            Assert.AreNotEqual(release, dev);
        }
    }
}
