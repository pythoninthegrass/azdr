using System.Collections;
using System.Reflection;
using AzureDreamsReimagined;
using NUnit.Framework;
using UnityEngine;

// Retail raise_entity_level (can_entity_gain_level.c:387) pops a flashing "LEVEL UP!!" value popup
// over a unit when it gains a level; lower_entity_level (value -3) is out of scope, so a level loss
// must not pop one. See docs/validation/TASK-054.04/.
public sealed class LevelUpPopupTests
{
    const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic;
    static object Call(TowerGameController c, string name, params object[] args) =>
        typeof(TowerGameController).GetMethod(name, Flags).Invoke(c, args);
    static FieldInfo Field(string name) => typeof(TowerGameController).GetField(name, Flags);

    static int PopupsWithLabel(IList popups, string label)
    {
        int found = 0;
        const BindingFlags fields = BindingFlags.NonPublic | BindingFlags.Instance;
        foreach (var popup in popups)
            if (((GUIContent)popup.GetType().GetField("Label", fields).GetValue(popup)).text == label) found++;
        return found;
    }

    [Test]
    public void LevelGain_PopsLevelUpOverThePlayer_AndLevelLoss_PopsNothing()
    {
        var root = new GameObject("Level up popup test"); root.SetActive(false);
        var unit = new GameObject("Koh view"); var cameraObject = new GameObject("Level up popup camera");
        try
        {
            var c = root.AddComponent<TowerGameController>();
            var camera = cameraObject.AddComponent<Camera>(); camera.enabled = false;
            camera.transform.position = new Vector3(0, 3, -6); camera.transform.LookAt(Vector3.zero);
            Field("_gameCamera").SetValue(c, camera);
            Field("_area").SetValue(c, System.Enum.Parse(Field("_area").FieldType, "Tower"));
            unit.transform.position = new Vector3(0, .55f, 0);
            Field("_player").SetValue(c, unit);
            var playerActor = Field("_playerActor").GetValue(c);
            var popups = (IList)Field("_damageNumbers").GetValue(c);

            Call(c, "ChangeActorLevel", playerActor, 1);
            Assert.AreEqual(1, PopupsWithLabel(popups, "LEVEL UP!!"), "A level gain did not pop LEVEL UP!! over the player");

            popups.Clear();
            Call(c, "ChangeActorLevel", playerActor, -1);
            Assert.AreEqual(0, PopupsWithLabel(popups, "LEVEL UP!!"), "A level loss must not pop LEVEL UP!!");
        }
        finally
        {
            Object.DestroyImmediate(unit); Object.DestroyImmediate(root); Object.DestroyImmediate(cameraObject);
        }
    }
}
