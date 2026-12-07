using System;
using NUnit.Framework;

// Lives in the default EditMode assembly so the no-define branch runs in the baseline test run.
namespace AzureDreams.Reimagined.EditorTests
{
    public class HarnessGatingTests
    {
        [Test]
        public void NoLoadedAssembly_ContainsHarnessTypes_UnlessTheDefineIsSet()
        {
            var found = Type.GetType("AzureDreams.Harness.DevHarness, AzureDreams.Harness") != null;
#if AZDR_HARNESS
            Assert.IsTrue(found);
#else
            Assert.IsFalse(found);
#endif
        }
    }
}
