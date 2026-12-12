namespace AzureDreamsReimagined
{
    // Vocabulary of the harness audio lines (TASK-057). Only constants live here so the call sites compile in every
    // profile; the formatter and the console writer are in AudioLog.Harness.cs, compiled only with AZDR_HARNESS.
    public static partial class AudioLog
    {
        public const string Sfx = "sfx", Music = "music", Voice = "voice";
        public const string Request = "request", Start = "start", Skip = "skip", Stop = "stop", End = "end";
        // Sent once per compressed clip when its decoded data first becomes readable (a start line cannot carry it yet).
        public const string Measured = "peak";

        public const string SfxVolumeZero = "sfx-volume-0";
        public const string NullCue = "null-cue";
        public const string ClipMissing = "clip-missing";
        public const string AlreadyPlaying = "already-playing";
        public const string BeldoSkipping = "beldo-skipping";
        public const string SameFrameDuplicate = "same-frame-duplicate";
        public const string NotInTower = "not-in-tower";
        public const string ClipNotLoaded = "clip-not-loaded";
        public const string NoAudioTrack = "no-audio-track";
        public const string Unreadable = "unreadable";
        public const string LoadFailed = "load-failed";
        public const string AutoplayBlocked = "autoplay-blocked";
    }
}
