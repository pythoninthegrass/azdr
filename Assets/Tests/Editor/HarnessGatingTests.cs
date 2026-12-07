using System;
using System.Linq;
using NUnit.Framework;

// Lives in the default EditMode assembly so the no-define branch runs in the baseline test run.
namespace AzureDreams.Reimagined.EditorTests
{
    public class HarnessGatingTests
    {
        [Test]
        public void NoLoadedAssembly_ContainsHarnessTypes_UnlessTheDefineIsSet()
        {
            var found = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(SafeTypes)
                .Any(t => t.FullName == "AzureDreams.Harness.DevHarness");
#if AZDR_HARNESS
            Assert.IsTrue(found);
#else
            Assert.IsFalse(found);
#endif
        }

        private static Type[] SafeTypes(System.Reflection.Assembly assembly)
        {
            try { return assembly.GetTypes(); }
            catch (System.Reflection.ReflectionTypeLoadException ex) { return ex.Types.Where(t => t != null).ToArray(); }
        }
    }
}
