#if AZDR_HARNESS
using System.Globalization;
using AzureDreamsReimagined;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AzureDreams.Harness.Tests
{
    public class AudioLogTests
    {
        [Test]
        public void Format_WritesFieldsInContractOrder()
        {
            string line = AudioLog.Format(AudioLog.Sfx, AudioLog.Start, "601", "Sfx/Retail/601", 0.65f, 0.4f);
            Assert.AreEqual("[audio] kind=sfx event=start cue=601 clip=Sfx/Retail/601 gain=0.65 len=0.400", line);
        }

        [Test]
        public void Format_OmitsFieldsThatAreNotSet()
        {
            Assert.AreEqual("[audio] kind=music event=stop cue=Tower1", AudioLog.Format(AudioLog.Music, AudioLog.Stop, "Tower1"));
        }

        [Test]
        public void Format_PutsTheReasonLastAndKeepsItsSpaces()
        {
            string line = AudioLog.Format(AudioLog.Music, AudioLog.Skip, "Tower1", reason: "load-failed HTTP/1.1 404 Not Found");
            Assert.AreEqual("[audio] kind=music event=skip cue=Tower1 reason=load-failed HTTP/1.1 404 Not Found", line);
        }

        [Test]
        public void Format_ReplacesWhitespaceInKeyValueFields()
        {
            string line = AudioLog.Format(AudioLog.Voice, AudioLog.Request, "Voice 3", "Beldo Voice/3");
            Assert.AreEqual("[audio] kind=voice event=request cue=Voice_3 clip=Beldo_Voice/3", line);
        }

        [Test]
        public void Format_IgnoresTheCurrentCulture()
        {
            var saved = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("de-DE");
                StringAssert.Contains("gain=0.65", AudioLog.Format(AudioLog.Sfx, AudioLog.Start, "601", gain: 0.65f));
            }
            finally { CultureInfo.CurrentCulture = saved; }
        }

        [Test]
        public void SkipReasons_AreStableTokens()
        {
            Assert.AreEqual("sfx-volume-0", AudioLog.SfxVolumeZero);
            Assert.AreEqual("null-cue", AudioLog.NullCue);
            Assert.AreEqual("clip-missing", AudioLog.ClipMissing);
            Assert.AreEqual("already-playing", AudioLog.AlreadyPlaying);
            Assert.AreEqual("beldo-skipping", AudioLog.BeldoSkipping);
            Assert.AreEqual("same-frame-duplicate", AudioLog.SameFrameDuplicate);
        }

        [Test]
        public void Emit_WritesOneConsoleLine()
        {
            LogAssert.Expect(LogType.Log, "[audio] kind=sfx event=skip cue=601 reason=sfx-volume-0");
            AudioLog.Emit(AudioLog.Sfx, AudioLog.Skip, "601", reason: AudioLog.SfxVolumeZero);
        }
    }
}
#endif
