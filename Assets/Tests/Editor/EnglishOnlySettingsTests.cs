using System.Reflection;
using AzureDreamsReimagined;
using NUnit.Framework;
using UnityEngine;

// TASK-046.05: the game has no language setting; a stored ad_language value changes no text and is left untouched.
public sealed class EnglishOnlySettingsTests
{
    private const string LegacyLanguageKey = "ad_language";
    private const BindingFlags StaticFlags = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

    private static readonly string[] ExpectedRowLabels =
    {
        "BGM", "SFX", "Game style", "Autorun", "Graphics Effects", "Input Mapping", "Return to title screen", "Close",
    };

    private bool _hadKey;
    private string _originalValue;

    [SetUp]
    public void StoreLegacyPortuguesePreference()
    {
        _hadKey = PlayerPrefs.HasKey(LegacyLanguageKey);
        _originalValue = PlayerPrefs.GetString(LegacyLanguageKey, null);
        PlayerPrefs.SetString(LegacyLanguageKey, "pt-BR");
    }

    [TearDown]
    public void RestoreLegacyPreference()
    {
        if (_hadKey) PlayerPrefs.SetString(LegacyLanguageKey, _originalValue);
        else PlayerPrefs.DeleteKey(LegacyLanguageKey);
    }

    private static string[] MainSettingsRowLabels()
    {
        var property = typeof(TowerGameController).GetProperty("MainSettingsRowLabels", StaticFlags);
        Assert.That(property, Is.Not.Null, "MainSettingsRowLabels is the label list of the main Settings screen");
        return (string[])property.GetValue(null);
    }

    [Test]
    public void StoredPortuguesePreferenceLeavesTheSettingsLabelsEnglish()
    {
        Assert.That(MainSettingsRowLabels(), Does.Not.Contain("Idioma"));
    }

    [Test]
    public void SettingsScreenHasNoLanguageRow()
    {
        Assert.That(MainSettingsRowLabels(), Is.EqualTo(ExpectedRowLabels));
    }

    [TestCase("SettingsRowBgm", "BGM")]
    [TestCase("SettingsRowSfx", "SFX")]
    [TestCase("SettingsRowGameStyle", "Game style")]
    [TestCase("SettingsRowAutorun", "Autorun")]
    [TestCase("SettingsRowGraphics", "Graphics Effects")]
    [TestCase("SettingsRowInputMapping", "Input Mapping")]
    [TestCase("SettingsRowReturnToTitle", "Return to title screen")]
    [TestCase("SettingsRowClose", "Close")]
    public void SettingsRowIndexPointsAtItsLabel(string constantName, string label)
    {
        var field = typeof(TowerGameController).GetField(constantName, BindingFlags.Static | BindingFlags.NonPublic);
        Assert.That(field, Is.Not.Null, constantName + " names a main Settings row index");
        Assert.That(MainSettingsRowLabels()[(int)field.GetRawConstantValue()], Is.EqualTo(label));
    }

    [Test]
    public void StoredPreferenceIsLeftUntouchedAtStartup()
    {
        var root = new GameObject("Settings startup");
        try
        {
            var controller = root.AddComponent<TowerGameController>();
            typeof(TowerGameController)
                .GetMethod("OnEnable", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(controller, null);
        }
        finally
        {
            Object.DestroyImmediate(root);
        }

        Assert.That(PlayerPrefs.GetString(LegacyLanguageKey, null), Is.EqualTo("pt-BR"), "the saved value is left in place");
    }
}
