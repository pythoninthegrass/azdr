#if AZDR_HARNESS
using AzureDreamsReimagined;
using NUnit.Framework;

namespace AzureDreams.Harness.Tests
{
    public class HarnessCueRulesTests
    {
        [TestCase("sfx", "Fusion", HarnessCueTarget.Fusion, 0, "Fusion")]
        [TestCase("sfx", "RainLoop", HarnessCueTarget.RainLoop, 0, "RainLoop")]
        [TestCase("sfx", "TowerDoor", HarnessCueTarget.TowerDoor, 0, "TowerDoor")]
        [TestCase("sfx", "Trap817", HarnessCueTarget.Trap, 0x817, "817")]
        [TestCase("sfx", "trap50d", HarnessCueTarget.Trap, 0x50D, "50D")]
        [TestCase("sfx", "Prologue704", HarnessCueTarget.Prologue, 0x704, "704")]
        [TestCase("sfx", "Theater701", HarnessCueTarget.ClipByName, 0, "Theater701")]
        [TestCase("sfx", "Casino700", HarnessCueTarget.ClipByName, 0, "Casino700")]
        [TestCase("sfx", "601", HarnessCueTarget.Retail, 0x601, "601")]
        [TestCase("sfx", "50a", HarnessCueTarget.Retail, 0x50A, "50A")]
        [TestCase("voice", "Voice1", HarnessCueTarget.BeldoVoice, 1, "Voice1")]
        [TestCase("voice", "voice6", HarnessCueTarget.BeldoVoice, 6, "Voice6")]
        [TestCase("music", "LevelUp", HarnessCueTarget.LevelUp, 0, "LevelUp")]
        [TestCase("music", "Town", HarnessCueTarget.AreaMusic, 0, "Town")]
        public void ResolvesTheCueToTheGamesOwnPlayMethod(string kind, string cue, HarnessCueTarget target, int number, string name)
        {
            Assert.IsNull(HarnessCueRules.Resolve(kind, cue, out var resolved));
            Assert.AreEqual(target, resolved.Target);
            Assert.AreEqual(number, resolved.Number);
            Assert.AreEqual(name, resolved.Name);
        }

        [TestCase("noise", "Fusion")]
        [TestCase("sfx", "")]
        [TestCase("sfx", "Nonsense")]
        [TestCase("sfx", "ElevatorAscent")]
        [TestCase("sfx", "TrapZZZ")]
        [TestCase("sfx", "Prologue704RainLoop")]
        [TestCase("voice", "Voice7")]
        [TestCase("voice", "Voice0")]
        [TestCase("voice", "Fusion")]
        [TestCase("music", "")]
        public void RefusesAnUnknownKindOrCue(string kind, string cue)
        {
            Assert.IsNotNull(HarnessCueRules.Resolve(kind, cue, out _));
        }
    }
}
#endif
