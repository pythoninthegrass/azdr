using UnityEngine;

namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        // Calls to these are removed by the compiler without AZDR_HARNESS, arguments included, so a release build never evaluates them.
        [System.Diagnostics.Conditional("AZDR_HARNESS")]
        private static void AudioTrace(string kind, string ev, string cue, string clip = null, float? gain = null,
            float? length = null, string reason = null)
        {
#if AZDR_HARNESS
            if (kind == AudioLog.Music) AudioLog.HookMusic();
            AudioLog.Emit(kind, ev, cue, clip, gain, length, reason: reason);
#endif
        }

        [System.Diagnostics.Conditional("AZDR_HARNESS")]
        private static void AudioTraceWatch(string kind, string cue, AudioSource source)
        {
#if AZDR_HARNESS
            AudioLog.Watch(kind, cue, source);
#endif
        }

        [System.Diagnostics.Conditional("AZDR_HARNESS")]
        private static void AudioTraceTick()
        {
#if AZDR_HARNESS
            AudioLog.PollWatched();
#endif
        }

        [System.Diagnostics.Conditional("AZDR_HARNESS")]
        private static void AudioTraceStart(string kind, string cue, string clip, AudioClip audio, float gain)
        {
#if AZDR_HARNESS
            AudioLog.EmitStart(kind, cue, clip, audio, gain);
#endif
        }
    }
}
