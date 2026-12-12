#if AZDR_HARNESS
using System;
using UnityEngine;

namespace AzureDreamsReimagined
{
    // Dev-harness cue playback (TASK-014.01); compiled only with AZDR_HARNESS.
    public sealed partial class TowerGameController
    {
        string IHarnessGame.PlayCue(string kind, string cue)
        {
            var error = HarnessCueRules.Resolve(kind, cue, out var resolved);
            if (error != null) return error;
            if (!Application.isPlaying) return "the game is not running";
            switch (resolved.Target)
            {
                case HarnessCueTarget.Retail: PlayRetailSound((RetailSfx)resolved.Number); break;
                case HarnessCueTarget.Trap: PlayTrapSound(resolved.Name); break;
                case HarnessCueTarget.Prologue: PlayPrologueSound(resolved.Number); break;
                case HarnessCueTarget.ClipByName: PlayTheaterSound(resolved.Name); break;
                case HarnessCueTarget.Fusion: PlayHutFusionCue(); break;
                case HarnessCueTarget.RainLoop: SetPrologueRainBed(true); break;
                case HarnessCueTarget.TowerDoor: PlayEntranceDoorSound(); break;
                case HarnessCueTarget.BeldoVoice: PlayBeldoVoice(resolved.Number); break;
                case HarnessCueTarget.LevelUp: PlayLevelUpMusic(); break;
                case HarnessCueTarget.AreaMusic: PlayAreaMusic(resolved.Name); break;
                default: throw new ArgumentOutOfRangeException(nameof(resolved), resolved.Target, null);
            }
            return null;
        }

        string IHarnessGame.StopAudio()
        {
            if (!Application.isPlaying) return "the game is not running";
            SetPrologueRainBed(false);
            StopLevelUpMusic(resumeBackground: false);
            ReleaseAreaMusic();
            foreach (var source in GetComponentsInChildren<AudioSource>(true)) source.Stop();
            return null;
        }
    }
}
#endif
