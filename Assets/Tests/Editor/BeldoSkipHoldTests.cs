using NUnit.Framework;
using AzureDreamsReimagined;

public sealed class BeldoSkipHoldTests
{
    const float Hold = 2f;

    [Test]
    public void HoldShorterThanTheLimitDoesNotTrigger()
    {
        var skip = new BeldoSkipHold();
        Assert.That(skip.Update(true, true, 1.9f, Hold), Is.False);
        Assert.That(skip.Progress(Hold), Is.EqualTo(0.95f).Within(0.001f));
    }

    [Test]
    public void HoldReachingTheLimitTriggersOnce()
    {
        var skip = new BeldoSkipHold();
        Assert.That(skip.Update(true, true, 1f, Hold), Is.False);
        Assert.That(skip.Update(true, true, 1f, Hold), Is.True);
        Assert.That(skip.Update(true, true, 1f, Hold), Is.False, "the same hold must not trigger again");
    }

    [Test]
    public void ReleasingResetsTheTimer()
    {
        var skip = new BeldoSkipHold();
        skip.Update(true, true, 1.5f, Hold);
        skip.Update(false, true, 0.1f, Hold);
        Assert.That(skip.Progress(Hold), Is.EqualTo(0f));
        Assert.That(skip.Update(true, true, 1.5f, Hold), Is.False);
    }

    [Test]
    public void ReleasedHoldCanTriggerAgain()
    {
        var skip = new BeldoSkipHold();
        Assert.That(skip.Update(true, true, 2f, Hold), Is.True);
        skip.Update(false, true, 0.1f, Hold);
        Assert.That(skip.Update(true, true, 2f, Hold), Is.True);
    }

    [Test]
    public void HeldOnEntryMustBeReleasedFirst()
    {
        var skip = new BeldoSkipHold();
        skip.RequireRelease();
        Assert.That(skip.Update(true, true, 5f, Hold), Is.False);
        Assert.That(skip.Progress(Hold), Is.EqualTo(0f));
        skip.Update(false, true, 0.1f, Hold);
        Assert.That(skip.Update(true, true, 2f, Hold), Is.True);
    }

    [Test]
    public void HoldWhileSkippingIsNotAllowedNeverTriggers()
    {
        var skip = new BeldoSkipHold();
        Assert.That(skip.Update(true, false, 5f, Hold), Is.False);
        Assert.That(skip.Progress(Hold), Is.EqualTo(0f));
    }

    [Test]
    public void HoldStartedWhereSkippingWasNotAllowedNeedsARelease()
    {
        var skip = new BeldoSkipHold();
        skip.Update(true, false, 1f, Hold);
        Assert.That(skip.Update(true, true, 5f, Hold), Is.False, "a hold that began at the choice is not a skip request");
    }

    [Test]
    public void ResetClearsHeldTimeAndGuard()
    {
        var skip = new BeldoSkipHold();
        skip.Update(true, true, 1.5f, Hold);
        skip.RequireRelease();
        skip.Reset();
        Assert.That(skip.Progress(Hold), Is.EqualTo(0f));
        Assert.That(skip.Update(true, true, 2f, Hold), Is.True);
    }
}
