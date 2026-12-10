using UnityEngine;

namespace AzureDreamsReimagined
{
    /// <summary>
    /// After the Nico route is complete (StoryComplete), Chero returns to the fountain and
    /// plays any of the game's songs on request. The chosen cue goes through PlayAreaMusic, so
    /// MusicFileName resolves the Classic (Media/Music) or Reimagined overlay version, and a
    /// mode switch restarts it via RestartAreaMusicForAssetMode. The town theme comes back when
    /// Koh walks away from the fountain.
    /// </summary>
    public sealed partial class TowerGameController
    {
        private const float CheroConcertRange = 9f;
        private string _cheroConcertCue;

        private static readonly (string Cue, string En)[] CheroSongs =
        {
            ("Town", "Town Theme"),
            ("KohHouseTheme", "Koh's House"),
            ("AngelSong", "Angel's Song"),
            ("Tower1", "Tower I"),
            ("Tower2", "Tower II"),
            ("Tower3", "Tower III"),
            ("Tower4", "Tower IV"),
            ("Tower5", "Tower V"),
            ("Tower6", "Tower VI"),
            ("Tower7", "Tower VII"),
            ("Tower8", "Tower VIII"),
            ("TowerFinale", "Tower Finale"),
            ("VeiledGenuine", "Veiled Genuine"),
            ("BeldoDuel", "Duel with Beldo"),
            ("HeroFinale", "Hero's Finale"),
            ("Temple1", "Temple"),
            ("ArmShop", "Weapon Shop"),
            ("MonsterShop", "Monster Shop"),
            ("Casino", "Casino"),
            ("DanceAtPub", "Dance at the Pub"),
            ("Theatre", "Theater"),
            ("EntranceOfComedians", "Entrance of the Comedians"),
            ("ExitComedians", "Exit of the Comedians"),
            ("Playroom", "Playroom"),
            ("SwimmingPool", "Swimming Pool"),
            ("MonsterRacing", "Monster Racing"),
            ("MonsterRaceCourse", "Race Course"),
            ("CherrlTheme", "Cherrl's Theme"),
            ("NicoTheme", "Nico's Theme"),
            ("SelfiTheme", "Selfi's Theme"),
            ("MiaTheme", "Mia's Theme"),
            ("PattyTheme", "Patty's Theme"),
            ("VivianTheme", "Vivian's Theme"),
            ("FurTheme", "Fur's Theme"),
            ("GhoshTheme", "Ghosh's Theme"),
        };

        private bool CheroConcertOffer(NPCController chero) =>
            StoryAsk(chero, "Hello again, {name}. Would you like to hear a song?",
                ("Yes, please.", () => CheroSongPicker(chero)),
                ("Not now.", () => StoryTalk(chero, "Come back anytime. My cello is always ready.")));

        private void CheroSongPicker(NPCController chero)
        {
            var choices = new (string Label, System.Action Apply)[CheroSongs.Length + 1];
            for (int i = 0; i < CheroSongs.Length; i++)
            {
                var song = CheroSongs[i];
                choices[i] = (song.En, () => CheroPlaySong(chero, song.Cue, song.En));
            }
            choices[CheroSongs.Length] = ("Never mind.", () => StoryTalk(chero,
                "Another time, then."));
            StoryAsk(chero, "Which song shall I play?", choices);
        }

        private void CheroPlaySong(NPCController chero, string cue, string title)
        {
            _cheroConcertCue = cue;
            PlayAreaMusic(cue);
            StoryTalk(chero, $"♪ ... \"{title}\". I hope you enjoy it.");
        }

        /// <summary>Called every frame from UpdateOutdoorSelfiMusic.</summary>
        private void UpdateCheroConcertMusic()
        {
            if (_cheroConcertCue == null) return;
            if (_playingMusicCue != _cheroConcertCue) { _cheroConcertCue = null; return; }
            if (_area != Area.Town || _interior || !_player) return;
            var chero = FindStoryActor("chero");
            if (chero && Vector3.Distance(_player.transform.position, chero.transform.position) <= CheroConcertRange) return;
            _cheroConcertCue = null;
            PlayAreaMusic("Town");
        }
    }
}
