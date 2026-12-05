using System;
using System.Reflection;
using AzureDreamsReimagined;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Lifetime of the town message box. Walking keeps a notice on screen so it can be read on the way
/// somewhere, which is what the refresh in TowerGameController.Movement.cs is for, but a notice that
/// never leaves the screen (the "Fruta Pita obtida." banner after the skipped prologue) reads as a
/// frozen game. The refresh is therefore bounded by the deadline the message was posted with.
/// </summary>
public sealed class TownMessageLifetimeTests
{
    private const BindingFlags StaticFlags = BindingFlags.Static | BindingFlags.NonPublic;
    private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.NonPublic;

    private static float KeepAlive(float now, float activity, float deadline) =>
        (float)typeof(TowerGameController).GetMethod("KeepTownMessageAlive", StaticFlags)
            .Invoke(null, new object[] { now, activity, deadline });

    private static bool Expired(bool heldByDialogue, float now, float activity, float deadline) =>
        (bool)typeof(TowerGameController).GetMethod("MessageLogExpired", StaticFlags)
            .Invoke(null, new object[] { heldByDialogue, now, activity, deadline });

    [Test]
    public void WalkingCannotKeepAMessageOnScreenPastItsDeadline() =>
        Assert.That(KeepAlive(now: 100f, activity: 96f, deadline: 98f), Is.EqualTo(98f),
            "the walk may not push a notice beyond the deadline it was posted with");

    [Test]
    public void WalkingStillKeepsAFreshMessageOnScreen() =>
        Assert.That(KeepAlive(now: 100f, activity: 99f, deadline: 108f), Is.EqualTo(100f),
            "a notice that is still inside its window survives the walk");

    [Test]
    public void MessageLogExpiresOnceItsDeadlinePassesEvenWhileWalking() =>
        Assert.That(Expired(heldByDialogue: false, now: 100f, activity: 99.5f, deadline: 100f), Is.True);

    [Test]
    public void IdleMessageLogExpiresAfterTheIdleWindow() =>
        Assert.That(Expired(heldByDialogue: false, now: 100f, activity: 94f, deadline: 200f), Is.True);

    [Test]
    public void FreshMessageLogStaysUp() =>
        Assert.That(Expired(heldByDialogue: false, now: 100f, activity: 99f, deadline: 108f), Is.False);

    [Test]
    public void MessageLogStaysWhileAnNpcOrPromptHoldsTheWindow() =>
        Assert.That(Expired(heldByDialogue: true, now: 100f, activity: 90f, deadline: 95f), Is.False,
            "a dialogue still owns the window, so the log must not vanish under it");

    [Test]
    public void TownNoticeIsPostedWithABound() =>
        Assert.That(PostAndGetDeadline("Town"), Is.EqualTo(Time.unscaledTime + 8f).Within(1f),
            "a town notice has to leave the screen even if the player keeps walking");

    [Test]
    public void TowerLogIsPostedWithoutABound() =>
        Assert.That(float.IsPositiveInfinity(PostAndGetDeadline("Tower")), Is.True,
            "the tower log is a history the player scrolls back through");

    private static float PostAndGetDeadline(string area)
    {
        var areaType = typeof(TowerGameController).GetNestedType("Area", BindingFlags.NonPublic);
        var root = new GameObject("Town message lifetime");
        root.SetActive(false);
        try
        {
            var controller = root.AddComponent<TowerGameController>();
            typeof(TowerGameController).GetField("_area", InstanceFlags)
                .SetValue(controller, Enum.Parse(areaType, area));
            typeof(TowerGameController).GetProperty("_message", InstanceFlags)
                .SetValue(controller, "Fruta Pita obtida.");
            return (float)typeof(TowerGameController).GetField("_messageStackDeadline", InstanceFlags).GetValue(controller);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(root);
        }
    }
}
