using System.Collections.Generic;
using System.Reflection;
using AzureDreamsReimagined;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Enter is the confirm key of the title screen, the prologue, Beldo's scenes and the settings menu.
/// The town dialogue, the shops and the menus read _interact instead, so Enter has to be a binding of
/// that action or those screens look like they ignore the keyboard entirely.
/// </summary>
public sealed class ConfirmKeyTests
{
    private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.NonPublic;

    [Test]
    public void ConfirmAcceptsEAndBothEnterKeys()
    {
        var root = new GameObject("Confirm key bindings");
        try
        {
            var controller = root.AddComponent<TowerGameController>();
            var field = typeof(TowerGameController).GetField("_interact", InstanceFlags);
            if (field.GetValue(controller) == null)
                typeof(TowerGameController).GetMethod("OnEnable", InstanceFlags).Invoke(controller, null);
            var action = (InputAction)field.GetValue(controller);
            var paths = new List<string>();
            foreach (var binding in action.bindings) paths.Add(binding.effectivePath);

            Assert.That(paths, Is.EquivalentTo(new[] { "<Keyboard>/e", "<Keyboard>/enter", "<Keyboard>/numpadEnter" }),
                "E stays the in-world interact key and Enter joins it as the confirm key");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(root);
        }
    }
}
