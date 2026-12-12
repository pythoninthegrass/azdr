using System;
using System.Reflection;
using AzureDreamsReimagined;
using NUnit.Framework;
using UnityEngine;

// Lives in the default EditMode assembly so the no-define branch runs in the baseline test run.
namespace AzureDreams.Reimagined.EditorTests
{
    public class HarnessGatingTests
    {
        private static MethodInfo LeaveTowerMethod() => typeof(TowerGameController)
            .GetMethod("AzureDreamsReimagined.IHarnessGame.LeaveTower", BindingFlags.Instance | BindingFlags.NonPublic);

        [Test]
        public void LeaveTowerControllerMethodRequiresTheHarnessDefine()
        {
#if AZDR_HARNESS
            Assert.IsNotNull(LeaveTowerMethod());
#else
            Assert.IsNull(LeaveTowerMethod());
#endif
        }

#if AZDR_HARNESS
        [TestCase(null, null, "the area is Town")]
        [TestCase("Tower", null, "no tower run is active")]
        [TestCase("Tower", "_turnBusy", "a turn is resolving")]
        [TestCase("Tower", "_returnMagicPlaying", "return magic")]
        [TestCase("Tower", "_quakeAscending", "quake ascent")]
        [TestCase("Tower", "_elevatorAscending", "elevator ascent")]
        [TestCase("Tower", "_beldoSkipping", "fast-forward")]
        [TestCase("Tower", "_towerArrivalPlaying", "tower arrival")]
        [TestCase("Tower", "_goDownTransition", "floor transition")]
        public void LeaveTowerRefusesWhileTheTowerIsUnavailable(string area, string busyFlag, string reason)
        {
            var leaveTower = LeaveTowerMethod();
            Assert.IsNotNull(leaveTower, "the harness controller has no leave_tower entry point");
            var stub = new GameObject("Leave tower guard test");
            stub.SetActive(false);
            try
            {
                var controller = stub.AddComponent<TowerGameController>();
                if (area != null)
                {
                    var areaField = ControllerField("_area");
                    areaField.SetValue(controller, Enum.Parse(areaField.FieldType, area));
                }
                if (busyFlag != null)
                {
                    var run = new TowerRunManager();
                    run.BeginRun(1, 40, null, 20, 0, 1, string.Empty, 0);
                    ControllerField("_towerRun").SetValue(controller, run);
                    ControllerField("_player").SetValue(controller, stub);
                    ControllerField(busyFlag).SetValue(controller, true);
                }
                StringAssert.Contains(reason, (string)leaveTower.Invoke(controller, null));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(stub);
            }
        }

        private static FieldInfo ControllerField(string name) =>
            typeof(TowerGameController).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
#endif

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

        [Test]
        public void AudioLog_HasNoWriter_UnlessTheDefineIsSet()
        {
            var type = Type.GetType("AzureDreamsReimagined.AudioLog, AzureDreams.Runtime");
            Assert.IsNotNull(type, "the constants are compiled in every profile");
            var writer = type.GetMethod("Emit");
#if AZDR_HARNESS
            Assert.IsNotNull(writer);
#else
            Assert.IsNull(writer);
#endif
        }
    }
}
