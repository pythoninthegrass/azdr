#if AZDR_HARNESS
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace AzureDreamsReimagined
{
    // Contract: "[audio] kind= event= cue= clip= gain= len= peak= reason=", unset fields omitted, reason last because it may hold spaces.
    public static partial class AudioLog
    {
        private static readonly Dictionary<EntityId, float?> PeakByClip = new();
        private static bool _musicHooked;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern void AzureBgmLogEnable();
#endif

        // WebGL music plays in the page (AzureBgm.jslib); AzureBgmLog.jslib logs its start, autoplay block and end from there.
        public static void HookMusic()
        {
            if (_musicHooked) return;
            _musicHooked = true;
#if UNITY_WEBGL && !UNITY_EDITOR
            AzureBgmLogEnable();
#endif
        }

        public static string Format(string kind, string ev, string cue, string clip = null, float? gain = null,
            float? length = null, float? peak = null, string reason = null)
        {
            var line = new StringBuilder("[audio] kind=").Append(kind).Append(" event=").Append(ev);
            if (cue != null) line.Append(" cue=").Append(Token(cue));
            if (clip != null) line.Append(" clip=").Append(Token(clip));
            if (gain.HasValue) line.Append(" gain=").Append(gain.Value.ToString("0.###", CultureInfo.InvariantCulture));
            if (length.HasValue) line.Append(" len=").Append(length.Value.ToString("0.000", CultureInfo.InvariantCulture));
            if (peak.HasValue) line.Append(" peak=").Append(peak.Value.ToString("0.000", CultureInfo.InvariantCulture));
            if (reason != null) line.Append(" reason=").Append(reason);
            return line.ToString();
        }

        public static void Emit(string kind, string ev, string cue, string clip = null, float? gain = null,
            float? length = null, float? peak = null, string reason = null) =>
            Debug.Log(Format(kind, ev, cue, clip, gain, length, peak, reason));

        // Start line of a decoded clip: carries its length and peak so a silent or truncated clip shows in the log.
        // A compressed clip that is not decoded yet has no readable peak; it follows in a peak line (QueuePeak).
        public static void EmitStart(string kind, string cue, string clip, AudioClip audio, float gain)
        {
            var peak = Peak(audio);
            Emit(kind, Start, cue, clip, gain, audio ? audio.length : null, peak);
            if (audio && !peak.HasValue) QueuePeak(kind, cue, clip, audio);
        }

        private const int PeakGiveUpFrames = 600;
        private static readonly List<(string Kind, string Cue, string Clip, AudioClip Audio, int Frames)> PendingPeaks = new();
        private static readonly HashSet<EntityId> PeakReported = new();

        public static void QueuePeak(string kind, string cue, string clip, AudioClip audio)
        {
            var id = audio.GetEntityId();
            if (PeakReported.Contains(id) || PendingPeaks.Exists(entry => entry.Audio == audio)) return;
            PendingPeaks.Add((kind, cue, clip, audio, 0));
        }

        // Largest absolute sample, or null when there is no clip or its data cannot be read (still loading, streamed).
        public static float? Peak(AudioClip clip)
        {
            if (!clip) return null;
            var id = clip.GetEntityId();
            if (PeakByClip.TryGetValue(id, out var cached)) return cached;
            float? peak = null;
            var samples = new float[clip.samples * clip.channels];
            if (samples.Length > 0 && clip.GetData(samples, 0))
            {
                float largest = 0f;
                foreach (float sample in samples) largest = Mathf.Max(largest, Mathf.Abs(sample));
                peak = largest;
            }
            if (peak.HasValue) PeakByClip[id] = peak;
            return peak;
        }

        private static readonly List<(string Kind, string Cue, AudioSource Source)> Watched = new();

        // Logs an end line once a started AudioSource stops playing; only for sources nothing pauses on its own.
        public static void Watch(string kind, string cue, AudioSource source)
        {
            Watched.RemoveAll(entry => entry.Source == source);
            Watched.Add((kind, cue, source));
        }

        public static void PollWatched()
        {
            PollPendingPeaks();
            for (int i = Watched.Count - 1; i >= 0; i--)
            {
                var (kind, cue, source) = Watched[i];
                if (source && (source.isPlaying || AudioListener.pause)) continue;
                Watched.RemoveAt(i);
                Emit(kind, End, cue);
            }
        }

        private static void PollPendingPeaks()
        {
            for (int i = PendingPeaks.Count - 1; i >= 0; i--)
            {
                var (kind, cue, clip, audio, frames) = PendingPeaks[i];
                if (!audio) { PendingPeaks.RemoveAt(i); continue; }
                if (audio.loadState == AudioDataLoadState.Unloaded) audio.LoadAudioData();
                if (audio.loadState == AudioDataLoadState.Loaded || frames >= PeakGiveUpFrames)
                {
                    var peak = Peak(audio);
                    PendingPeaks.RemoveAt(i);
                    PeakReported.Add(audio.GetEntityId());
                    Emit(kind, Measured, cue, clip, null, null, peak, peak.HasValue ? null : Unreadable);
                }
                else PendingPeaks[i] = (kind, cue, clip, audio, frames + 1);
            }
        }

        private static string Token(string value) => string.Join("_", value.Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries));
    }
}
#endif
