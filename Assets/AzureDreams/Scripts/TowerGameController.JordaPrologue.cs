using System;

namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        private enum BlessingCue
        {
            None, Impact, Offer, Basics, BasicsCheck, RepeatBasics, NextTopic,
            Secrets, SecretsCheck, Scold, RepeatSecrets, NoMoreRepeats, Scary,
            ScaryChoice, Decline, DepartureCheck, Stubborn, TowerChoice, PitaReceipt
        }

        private readonly struct BlessingPage
        {
            internal readonly (string Speaker, string En) Dialogue;
            internal readonly BlessingCue Cue;

            internal BlessingPage(string speaker, string english, BlessingCue cue = BlessingCue.None)
            {
                Dialogue = (speaker, english);
                Cue = cue;
            }
        }

        private bool _blessingRepeatingBasics, _blessingRepeatingSecrets;
        private bool _blessingPitaReceiptShown;

        // TOWN.BIN 0x412F40–0x4153C9. Both lessons use the original
        // acknowledgement pages again when Koh asks Jorda to repeat them.
        private static readonly BlessingPage[] BlessingPages =
        {
            new("Wreath", "Thanks again for waking him up every morning..."),
            new("Nico", "Don’t mention it. He will never get up until I get a good kick into him."),
            new("Jorda", "Ho, ho, ho, ho. You’ve grown up considerably since I last saw you."),
            new("Jorda", "Cause you never come to the temple at all, do you?"),
            new("Jorda", "I hear from Wreath that you want to go to the monster tower."),
            new("Jorda", "Ho, ho, ho, ho."),
            new("Jorda", "You’re fifteen today. You’re old enough now to go to the tower."),
            new("Jorda", "Here, just a moment. I’ve got a prayer for you."),
            new("Jorda", "Mumble, mumble... Mumble, mumble..."),
            new("Jorda", "There."),
            new("", "Bonk!", BlessingCue.Impact),
            new("Jorda", "There you go. We’re done."),
            new("Jorda", "What’s that you say... You look as if you want to go to the tower right this moment."),
            new("Jorda", "But... the tower is dangerous."),
            new("Jorda", "Do you want me to give you information on the specifics of the tower?", BlessingCue.Offer),
            new("Jorda", "I’m going to teach it to you thoroughly, so listen up."),
            new("Jorda", "When entering the dungeon of the tower, you’d be able to obtain rare items and monster eggs.", BlessingCue.Basics),
            new("Jorda", "If you bring that back with you, you’d be able to exchange these for money."),
            new("Jorda", "But the tower is a monster nest."),
            new("Jorda", "Danger will always follow you. You may be an adult now, but in the eyes of the veteran hunters, you’re still a kid."),
            new("Jorda", "Whether or not you can survive the dungeon all depends on your ability to control the monsters."),
            new("Jorda", "That’s a quality your ancestors had, so you were born with those skills."),
            new("Jorda", "You should be able to have monster eggs hatch, and train the young monsters to fight for you."),
            new("Jorda", "In other words, the key to your success depends on how well you can train monsters to fight for you."),
            new("Jorda", "As you know, you can also sell monsters, but they’re not as valuable as the unhatched monster eggs."),
            new("Jorda", "Also, the value of the eggs themselves can differ."),
            new("Jorda", "Give some thought to which eggs you want to use as your monsters and which you want to sell."),
            new("Jorda", "Okay, do you understand to this point?", BlessingCue.BasicsCheck),
            new("Jorda", "I’ll tell you one more time, so make sure you listen well.", BlessingCue.RepeatBasics),
            new("Jorda", "Moving along to the next point...", BlessingCue.NextTopic),
            new("Jorda", "There are three secrets to the tower.", BlessingCue.Secrets),
            new("Jorda", "First, it is said that you will always get lost when first entering the tower."),
            new("Jorda", "Why do you think this is?"),
            new("Jorda", "There is a spell cast on the inner structure so that the interior will change."),
            new("Jorda", "This is the first secret."),
            new("Jorda", "Next, even the warriors that repeatedly challenge return after only reaching the lower levels."),
            new("Jorda", "Why do you think this is?"),
            new("Jorda", "Because there is a spell cast at the entrance to reduce the power of human beings."),
            new("Jorda", "That’s why everyone starts at the first level each and every time."),
            new("Jorda", "This is the second secret."),
            new("Jorda", "The last secret has to do with what you have."),
            new("Jorda", "If you try to enter with too many items, the entrance of the tower will close, not allowing you to enter."),
            new("Jorda", "Probably because it’s the monster tower, a place where [Monsters], with empty hearts, rest."),
            new("Jorda", "Okay, do you understand to this point?", BlessingCue.SecretsCheck),
            new("Jorda", "You’ve got to be kidding! ...... Oh well.", BlessingCue.Scold),
            new("Jorda", "I’ll tell you one more time, so make sure you listen well.", BlessingCue.RepeatSecrets),
            new("Jorda", "You’ve got to be kidding! ...... Oh well.", BlessingCue.NoMoreRepeats),
            new("Jorda", "I told you, I’m not going to repeat myself."),
            new("Jorda", "You really should be listening when someone is talking."),
            new("Jorda", "That’s all I have to tell you."),
            new("Jorda", "So what do you think. Scary isn’t it?", BlessingCue.Scary),
            new("Jorda", "Do you still want to go after all that?", BlessingCue.ScaryChoice),
            new("Jorda", "Well, okay.", BlessingCue.Decline),
            new("Jorda", "There is no training that could top actual experience."),
            new("Jorda", "But are you all right with your lack of knowledge?", BlessingCue.DepartureCheck),
            new("Jorda", "Hmm... Even your stubbornness is just like Guy.", BlessingCue.Stubborn),
            new("Jorda", "Listen, {name}. Everything I told you, I heard from Guy."),
            new("Jorda", "Think of it as your father telling you, and don’t forget it."),
            new("Wreath", "This is a magic collar, that used to belong to your father."),
            new("Wreath", "Any tamed monster with this around its neck will come to help you wherever you are in the tower."),
            new("Wreath", "When you find an egg, and it hatches, put this on the monster."),
            new("Jorda", "Ho, ho, ho, ho. With a memento of his father, the great monster tamer,"),
            new("Jorda", "in hand, the son rises to the challenge to be the next great monster tamer."),
            new("Jorda", "I’m sure up in heaven, Guy would be proud to see his son develop into a great monster tamer."),
            new("Jorda", "Ho, ho, ho, ho."),
            new("Nico", "That’s great news. That means that now you’re able to enter that tower you always wanted to go to."),
            new("Wreath", "Are you heading out for the tower already?", BlessingCue.TowerChoice),
            new("Wreath", "Then take this with you."),
            new("", "(A Pita Fruit is received)", BlessingCue.PitaReceipt),
            new("Wreath", "Go do your best!"),
            new("Weedy", "Yup!"),
            new("Nico", "Don’t stumble!"),
            new("Weedy", "Yup!")
        };

        private BlessingCue CurrentBlessingCue => BlessingPages[_prologueLine].Cue;

        private (string Speaker, string En) CurrentBlessingDialogue() =>
            CurrentBlessingCue == BlessingCue.BasicsCheck && _blessingRepeatingBasics ||
            CurrentBlessingCue == BlessingCue.SecretsCheck && _blessingRepeatingSecrets
                ? ("Jorda", "All right, NOW do you understand?")
                : BlessingPages[_prologueLine].Dialogue;

        private (string First, string Second) BlessingChoices() => CurrentBlessingCue switch
        {
            BlessingCue.Impact => ("Hey, that hurts!", "I’ve gotta be patient."),
            BlessingCue.Offer => ("Yes.", "I don’t need you to tell me."),
            BlessingCue.BasicsCheck or BlessingCue.SecretsCheck => ("Yes.", "Not at all."),
            BlessingCue.NextTopic => ("go on, go on.", "I’ve heard enough."),
            BlessingCue.ScaryChoice or BlessingCue.DepartureCheck => ("Yes.", "I’m going no matter what."),
            BlessingCue.TowerChoice => ("I’m going", "Of course"),
            _ => default
        };

        private bool TryBranchBlessing()
        {
            bool decline = _prologueChoice == 1;
            BlessingCue destination;
            switch (CurrentBlessingCue)
            {
                case BlessingCue.Offer when decline:
                case BlessingCue.NextTopic when decline:
                    destination = BlessingCue.Decline;
                    break;
                case BlessingCue.BasicsCheck:
                    destination = decline && !_blessingRepeatingBasics ? BlessingCue.RepeatBasics : BlessingCue.NextTopic;
                    break;
                case BlessingCue.RepeatBasics:
                    _blessingRepeatingBasics = true;
                    destination = BlessingCue.Basics;
                    break;
                case BlessingCue.SecretsCheck:
                    destination = !decline ? BlessingCue.Scary :
                        _blessingRepeatingSecrets ? BlessingCue.NoMoreRepeats : BlessingCue.Scold;
                    break;
                case BlessingCue.RepeatSecrets:
                    _blessingRepeatingSecrets = true;
                    destination = BlessingCue.Secrets;
                    break;
                case BlessingCue.ScaryChoice:
                    destination = BlessingCue.Stubborn;
                    break;
                default: return false;
            }
            _prologueLine = Array.FindIndex(BlessingPages, page => page.Cue == destination);
            _prologueChoice = 0;
            return true;
        }
    }
}
