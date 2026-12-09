using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using AzureDreamsReimagined;

public sealed class BeldoCreditsSkipRectTests
{
    const float ButtonPadding = 16f;
    const float Margin = 16f;

    static Rect SkipRect(float width, float height, Vector2 labelSize)
    {
        var method = typeof(TowerGameController).GetMethod("BeldoCreditsSkipRect", BindingFlags.Static | BindingFlags.NonPublic);
        Assert.That(method, Is.Not.Null, "BeldoCreditsSkipRect must exist.");
        return (Rect)method.Invoke(null, new object[] { width, height, labelSize });
    }

    [TestCase(640f, 480f, 70f)]
    [TestCase(640f, 360f, 70f)]
    [TestCase(270f, 480f, 70f)]
    public void ShortLabelKeepsTheMinimumButtonSize(float width, float height, float labelWidth)
    {
        var rect = SkipRect(width, height, new Vector2(labelWidth, 20f));
        Assert.That(rect.width, Is.EqualTo(128f));
        Assert.That(rect.height, Is.EqualTo(28f));
    }

    [TestCase(640f, 480f, 150f)]
    [TestCase(640f, 360f, 190f)]
    [TestCase(270f, 480f, 150f)]
    public void WideLabelGrowsTheButtonToFitWithPadding(float width, float height, float labelWidth)
    {
        var rect = SkipRect(width, height, new Vector2(labelWidth, 20f));
        Assert.That(rect.width, Is.GreaterThanOrEqualTo(labelWidth + ButtonPadding));
    }

    [TestCase(640f, 480f, 190f)]
    [TestCase(270f, 480f, 150f)]
    [TestCase(270f, 480f, 400f)]
    public void ButtonStaysOnScreenAndAnchoredToTheRightEdge(float width, float height, float labelWidth)
    {
        var rect = SkipRect(width, height, new Vector2(labelWidth, 20f));
        Assert.That(rect.xMax, Is.EqualTo(width - Margin).Within(0.01f));
        Assert.That(rect.x, Is.GreaterThanOrEqualTo(0f));
        Assert.That(rect.yMax, Is.EqualTo(height - 12f).Within(0.01f));
    }
}
