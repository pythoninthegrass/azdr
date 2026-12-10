using System.Collections;
using UnityEngine;

namespace AzureDreamsReimagined
{
    /// <summary>
    /// Beldo's retail scripts, page by page. Sources in DUNGEON.BIN: the floor 31 apparition from about
    /// 0x1274800 (further copies every 0x6000 bytes), the confrontation from about 0x135CD00 and the finale from
    /// about 0x135E300. "Wait" counts are the
    /// scripts' 30 Hz frames; pages with empty text are the original silent pages under a voice or picture.
    /// Beldo's own poses follow the pose scripts (BeldoArena.cs). Not recreated: Koh's and Kewne's poses between
    /// pages (a short wait stands in where the script paused).
    /// </summary>
    public sealed partial class TowerGameController
    {
        private const string BeldoPortrait = "Dialogue/Beldo_variant0_frame0";
        // Retail variant 1: Beldo showing the creature fused with his hand.
        private const string BeldoFusedPortrait = "Dialogue/Beldo_variant1_frame0";

        private static string KewneFace(int variant) => KewnePortraitPrefix + variant + "_frame0";

        private IEnumerator BeldoVisionScript(int scene)
        {
            IEnumerator Say(string english) =>
                BeldoSay(scene, "Beldo", BeldoPortrait, english);

            yield return BeldoWait(10);
            yield return Say("How do you do. It’s an honor to meet you.");
            yield return Say("You came all this way. Well you have grown up quite well. Like the son of Guy that you are.");
            yield return Say("Hm hm hm hm. Do you know who I am? I bet you don’t.");
            yield return Say("The last man your father Guy saw.");
            yield return Say("That’s me, I am Beldo the most powerful monster tamer of all.");
            yield return Say("And yes, it was me who killed Guy. It was as easy as the snap of a finger with my magic.");
            yield return Say("But... My right hand is throbbing.");
            yield return Say("I thirst for your blood. The right hand that was cut off by your father.");
            yield return Say("Yes, my right hand was once cut off by Guy. Harming my body is such a unforgivable act.");
            yield return Say("Uuuuummmm. Do you understand? My grudge is bigger than just killing Guy.");
            yield return Say("I will shred you into pieces too. My actual body is on the top floor.");
            yield return Say("Grow up to become stronger than your father. I look forward to it.");
            yield return Say("If you wish to find out about your father, and about me, come to the top floor.");
            yield return Say("I’ll be waiting.");
            BeldoCloseWindow();
            yield return BeldoWait(10);
            if (_beldoVision) RemoveGenerated(_beldoVision);
            _beldoVision = null;
            TownRetailScriptFlags.CreatePersistent().ApplyOneTimeFlagOperation(BeldoVisionFlag);
            PersistTownProgress();
            BeldoEndScene();
        }

        private IEnumerator BeldoIntroductionScript(int scene)
        {
            IEnumerator Beldo(string portrait, string english) =>
                BeldoSay(scene, "Beldo", portrait, english);
            // The retail script hides both portraits while the flashback pictures are up.
            IEnumerator Past(string speaker, string english) =>
                BeldoSay(scene, speaker, null, english);
            IEnumerator Picture(int index) => BeldoShowPicture(scene, index);
            IEnumerator Button() => BeldoButton(scene);
            BeldoBeginStaging();
            // Retail: the scripted Kewne flies up first; the first page waits until its action 4 begins.
            StartCoroutine(BeldoKewneApproach(scene));
            while (_beldoKewnePhase < 4 && scene == _beldoGeneration) yield return null;

            yield return Beldo(BeldoPortrait, "Well done. You have trained him and led him here. Well done.");
            yield return BeldoSay(scene, "{name}", null, "[?????]");
            yield return Beldo(BeldoPortrait, "Quite reasonable that you are so surprised, but this guy is a part of me!");
            BeldoClearText();
            PlayBeldoVoice(2);
            yield return BeldoFusion(scene);

            yield return Beldo(BeldoFusedPortrait, "Now I shall tell you everything, just as I promised.");
            yield return Beldo(BeldoFusedPortrait,
                "Seven years ago, your father Guy and I met in the tower, and together we tried to reach the top floor.");
            yield return Beldo(BeldoFusedPortrait, "The top floor is where the ultimate egg can be found.");
            BeldoCloseWindow();
            yield return BeldoWait(6);

            // Flashback: the 18 sepia pictures, in the script's order.
            yield return Picture(0);
            yield return Past("Guy", "Wow! This is the ultimate egg!");
            yield return Picture(1);
            BeldoWindow("Guy", null, "");
            PlayBeldoVoice(1);
            yield return BeldoWait(40);
            PlayRetailSound(RetailSfx.BeldoStrike);
            yield return Button();
            yield return BeldoWait(10);
            yield return Picture(2);
            yield return Past("Guy", "W...what’re you doing, Beldo!");
            yield return Picture(3);
            yield return Past("Beldo", "I owe you for what you have done so far, Guy. I appreciate that. But, this belongs to me.");
            yield return Past("Beldo", "I am the one who is going use its power. I’m the proper bearer of the ultimate power.");
            yield return Picture(2);
            yield return Past("Guy", "B... Beldo... You are...");
            yield return Picture(4);
            yield return Past("Beldo", "I am the best and the only monster tamer in the world who can fuse with monsters.");
            yield return Past("Beldo", "I shall take this egg. It will be part of me and the world will be mine.");
            yield return Picture(5);
            BeldoWindow("Guy", null, "I won’t let you.");
            PlayRetailSound(RetailSfx.WeaponSwing);
            yield return BeldoWait(10);
            PlayRetailSound(RetailSfx.Hit);
            yield return Button();
            yield return Picture(16);
            BeldoClearText();
            PlayBeldoVoice(3);
            yield return Button();
            yield return BeldoWait(10);
            yield return Picture(6);
            BeldoWindow("Beldo", null, "");
            yield return BeldoWait(6);
            BeldoWindow("Beldo", null, "Wooooow...!");
            PlayBeldoVoice(1);
            yield return Button();
            yield return Picture(7);
            BeldoWindow("Guy", null, "");
            PlayRetailSound(RetailSfx.BeldoStrike);
            yield return Button();
            yield return Picture(8);
            yield return Past("Guy", "Ha Ha Ha.");
            yield return Picture(9);
            yield return Past("Guy", "The Fire, The Water, The Wind. And the power of all nature!");
            yield return Picture(10);
            yield return Past("Guy",
                "Born between the fine line of humans and monsters, let this egg be sealed for the sake of my blood. Abra cadabra!");
            yield return Picture(17);
            BeldoClearText();
            PlayBeldoVoice(4);
            yield return Button();
            yield return BeldoWait(10);
            yield return Picture(6);
            BeldoWindow("Beldo", null, "You Idiot!");
            PlayBeldoVoice(1);
            yield return Button();
            yield return Picture(11);
            BeldoWindow("Guy", null, "");
            PlayRetailSound(RetailSfx.BeldoStrike);
            yield return Button();
            yield return Picture(12);
            yield return Past("Beldo", "You will regret your stupidity! Although... Almost..");
            yield return Past("Beldo", "But you have died and I have survived.");
            yield return Picture(13);
            yield return Past("Beldo", "Haaaa!");
            yield return BeldoWait(10);
            yield return Picture(14);
            BeldoWindow("Beldo", null, "");
            PlayBeldoVoice(2);
            yield return BeldoWait(20);
            yield return Past("Beldo", "Huh...");
            yield return Picture(15);
            yield return Past("Beldo", "The netherworld... Sealed by the blood of a monster tamer...");
            yield return Past("Beldo", "Well, that’s alright. All I need is the blood of a monster tamer.");
            yield return Past("Beldo",
                "The blood of someone who is strong enough to reach the top floor or the blood of a monster tamer who is even stronger.");
            BeldoRemovePicture();

            yield return Beldo(BeldoFusedPortrait, "Do you... understand, Mr.{name}?");
            yield return Beldo(BeldoFusedPortrait, "That’s right! The blood is yours.");
            PlayBeldoVoice(1);
            BeldoArmGesture();
            yield return BeldoWait(50);
            yield return Beldo(BeldoFusedPortrait, "Now I’ve got new blood to open the seal of the monster tamer’s blood.");
            yield return Beldo(BeldoFusedPortrait, "Three gods and souls. I command here on the blood of the monster tamer.");
            yield return Beldo(BeldoFusedPortrait, "Break this spell!");
            BeldoClearText();
            yield return BeldoBreakSeal(scene);
            yield return Beldo(BeldoFusedPortrait, "You are going to be killed by the sword of your own father.");
            BeldoCloseWindow();
            yield return BeldoWait(6);
            BeldoEndStaging();
            BeldoEndScene();
            PlayAreaMusic(BeldoDuelMusicCue);
        }

        private IEnumerator BeldoRescueScript(int scene)
        {
            IEnumerator Beldo(string portrait, string english) =>
                BeldoSay(scene, "Beldo", portrait, english);
            IEnumerator Kewne(int face, string english) =>
                BeldoSay(scene, "Kewne", KewneFace(face), english);

            BeldoRescueStaging();
            yield return BeldoWait(12);
            PlayBeldoVoice(5);
            yield return BeldoWait(6);
            BeldoShakePose();
            yield return Beldo(BeldoFusedPortrait, "Ohhh?! W... what happened?");
            yield return Beldo(BeldoFusedPortrait, "You are a part of me now. You won’t survive without me.");
            BeldoClearText();
            PlayBeldoVoice(2);
            yield return BeldoSeparate(scene);
            yield return BeldoWait(26);
            BeldoCloseWindow();
            yield return BeldoWait(30);

            yield return Kewne(12, "This man is my master. {name}, he is the very best monster tamer in body and mind.");
            yield return Kewne(12, "I can’t take any command but his.");
            yield return Kewne(12, "{name}! This is the sword of Guy, your father. It is a masterpiece. Soul Shooter!");
            BeldoCloseWindow();
            _beldoKohDown = false;
            _beldoSwordGiven = true;
            yield return BeldoWait(20);
            yield return Kewne(4, "Please avenge Guy with this.");
            BeldoCloseWindow();
            yield return BeldoApproach(scene);
            yield return Kewne(6, "Woooo! For the blood and love of your father! Lethal Soul Shooter!");
            BeldoCloseWindow();
            yield return BeldoWait(30);
            yield return Beldo(BeldoPortrait, "Oh my god! I don’t wanna die...!");
            BeldoClearText();
            yield return BeldoSwordStrike(scene);
            PlayBeldoVoice(6);
            yield return BeldoWait(48);
            yield return Beldo(BeldoPortrait, "Oh my god!");
            BeldoCloseWindow();
            RemoveDefeatedBeldo();
            yield return BeldoWait(30);

            yield return Kewne(5, "You will regret your stupidity.");
            BeldoCloseWindow();
            yield return BeldoWait(20);
            yield return Kewne(7, "Hmmm... Oh, yeah... I didn’t die. What..");
            yield return Kewne(4, "Ah!");
            BeldoCloseWindow();
            yield return BeldoWait(20);
            yield return Kewne(8, "Well, looks like I am your master now!");
            BeldoWindow("Kewne", KewneFace(7), "");
            yield return BeldoWait(30);
            yield return Kewne(9, "I’m so sorry, {name}. I tricked you.");
            yield return Kewne(9, "But you always took good care of me. Just like your father did.");
            yield return Kewne(9, "That’s why I couldn’t leave you to die.");
            yield return Kewne(9, "No. Ever since the first time I sensed Guy in you, you were to have been my master.");
            yield return Kewne(9, "Would you... Can you forgive me?");

            BeldoWindow("{name}", null, "");
            _beldoChoice = 0;
            _beldoFirstChoice = "Not bad to have a talking one";
            _beldoSecondChoice = "Betrayal is never forgiven";
            _beldoChoosing = true;
            yield return BeldoButton(scene);
            _beldoChoosing = false;

            var flags = TownRetailScriptFlags.CreatePersistent();
            flags.SetBit(BeldoFinaleFlag);
            if (_beldoChoice == 0)
                yield return Kewne(10, "{name}!");
            else
            {
                flags.SetBit(KewneDepartedFlag);
                _beldoKewneLeaves = true;
                yield return Kewne(11, "Of course. I’m sorry. But I really liked you, {name}.\nGood-bye.");
            }
            BeldoCloseWindow();
            yield return BeldoWait(6);
            CompleteBeldoVictory();
        }

        /// <summary>Remake-only ending for defeating Beldo outright; retail has no script for it.</summary>
        private IEnumerator BeldoVictoryScript(int scene)
        {
            yield return BeldoSay(scene, "{name}", null,
                "Beldo is defeated. The Ultimate Egg and my father’s sword are finally safe.");
            CompleteBeldoVictory();
        }

        private void BeldoEndScene()
        {
            _beldoScene = BeldoScene.None;
            _beldoSkipping = false;
            _beldoSpeaker = _beldoPortrait = null;
            _beldoPicture = _beldoLeavingPicture = null;
            _beldoRoutine = null;
        }
    }
}
