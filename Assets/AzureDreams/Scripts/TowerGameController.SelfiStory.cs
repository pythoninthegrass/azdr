using UnityEngine;
using AzureDreams.Core;

namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        // TOWN.BIN 0x2DD020–0x2DEBxx. The retail name control token is
        // normalized to {name} by the existing dialogue formatter.
        private const int SelfiTowerIntroductions = 1;
        private const int SelfiGhoshEncounter = 2;
        private const int SelfiTreasureHunt = 3;
        private const int SelfiOasis = 4;
        private const int SelfiPulunpaRescue = 5;
        private const int SelfiEggReward = 6;
        private const int SelfiNailRumor = 7;
        private const int SelfiPantsRumor = 8;
        private const int SelfiNoseRumor = 9;
        private const int SelfiMainInterest = 10;
        private const int SelfiUBoatRescue = 11;
        private const int SelfiFirstQuestion = 12;
        private const int SelfiSecondQuestion = 13;
        private const int SelfiMisunderstanding = 14;
        private const int SelfiVisitQuestion = 15;
        private const int SelfiFinalGreeting = 16;
        private const int SelfiLoveFlag = 5234;
        private const int SelfiTowerInvitationFlag = 5210; // F_selfy_dungeon_ok
        private const int SelfiGotEggFlag = 5211; // F_selfy_get_tamago
        private const string SelfiEggGrantedKey = StoryPrefix + "selfi.eggGranted";
        private const string SelfiRouteVersionKey = StoryPrefix + "selfi.routeVersion";
        private const int SelfiRouteVersion = 3;
        private GameObject _selfiEggGuest;

        private void EnsureSelfiRouteVersion()
        {
            int routeVersion = TownSaveVariables.GetInt(SelfiRouteVersionKey);
            if (routeVersion >= SelfiRouteVersion) return;
            int stage = StoryStage("selfi");
            // Version 0 contained only the key scenes. Version 2 represented
            // the new U-Boat scene but still folded all of the 2F visits into
            // one. Move existing saves to their nearest unrepeated retail beat.
            stage = routeVersion switch
            {
                <= 0 => stage switch
                {
                    2 => SelfiPulunpaRescue,
                    3 => SelfiEggReward,
                    4 => SelfiNailRumor,
                    5 => SelfiFirstQuestion,
                    6 => SelfiSecondQuestion,
                    _ => stage
                },
                2 => stage switch
                {
                    2 => SelfiPulunpaRescue,
                    3 => SelfiEggReward,
                    4 => SelfiNailRumor,
                    5 => SelfiUBoatRescue,
                    6 => SelfiFirstQuestion,
                    7 => SelfiSecondQuestion,
                    8 => SelfiMisunderstanding,
                    9 => SelfiVisitQuestion,
                    10 => SelfiFinalGreeting,
                    _ => stage
                },
                _ => stage
            };
            TownSaveVariables.SetInt(StoryPrefix + "selfi.stage", stage);
            TownSaveVariables.SetInt(SelfiRouteVersionKey, SelfiRouteVersion);
            PersistTownProgress();
        }

        // Frame durations from the original portrait descriptors, in PS1 frames.
        private const string SelfiPortraitPrefix = "Dialogue/SelfiRetail_variant";
        private const string SelfiSmilePortrait = SelfiPortraitPrefix + "4_frame0";
        private static readonly int[] SelfiBlinkFrames = { 96, 4, 8, 2 };
        private static readonly int[] SelfiSmileBlinkFrames = { 128, 4, 8, 4 };

        private static string SelfiPortrait(int expression) =>
            $"{SelfiPortraitPrefix}{Mathf.Clamp(expression, 0, 5)}_frame0";

        private static int[] SelfiPortraitFrameDurationsFor(string path) =>
            path != null && path.StartsWith(SelfiPortraitPrefix, System.StringComparison.Ordinal)
                ? path == SelfiSmilePortrait ? SelfiSmileBlinkFrames : SelfiBlinkFrames
                : null;

        private Texture2D VisitorDialoguePortrait()
        {
            if (!IsShowingVisitorDialogue || _visitorPortraitPath == null) return null;
            if (_visitorPortraitPath == GhoshIrritatedPortrait)
                return GhoshDialoguePortrait(_visitorPortraitPath, _visitorPortraitStarted);
            var durations = SelfiPortraitFrameDurationsFor(_visitorPortraitPath);
            if (durations == null) return StreamPortrait(_visitorPortraitPath);
            int elapsed = Mathf.FloorToInt((Time.unscaledTime - _visitorPortraitStarted) * 60f);
            int frame = StoryPortraitFrame(durations, elapsed);
            return StreamPortrait(_visitorPortraitPath.Replace("_frame0", "_frame" + frame))
                ?? StreamPortrait(_visitorPortraitPath);
        }

        private bool SelfiTalk(NPCController npc, int expression, string en,
            System.Action next = null) => StoryTalk(npc, en, SelfiPortrait(expression), next);

        private bool SelfiAsk(NPCController npc, int expression, string en,
            params (string Label, System.Action Apply)[] choices) =>
            StoryAsk(npc, en, SelfiPortrait(expression), choices);

        private readonly struct SelfiStoryLine
        {
            internal readonly int Expression;
            internal readonly string English;

            internal SelfiStoryLine(int expression, string english)
            {
                Expression = expression;
                English = english;
            }
        }

        private bool SelfiTalkSequence(NPCController npc, System.Action next, params SelfiStoryLine[] lines)
        {
            if (lines == null || lines.Length == 0)
            {
                next?.Invoke();
                return true;
            }
            return SelfiTalkSequenceAt(npc, lines, 0, next);
        }

        private bool SelfiTalkSequenceAt(NPCController npc, SelfiStoryLine[] lines, int index, System.Action next)
        {
            var line = lines[index];
            System.Action continueSequence = index + 1 < lines.Length
                ? () => SelfiTalkSequenceAt(npc, lines, index + 1, next)
                : next;
            return SelfiTalk(npc, line.Expression, line.English, continueSequence);
        }

        private bool SelfiTownStory(NPCController npc)
        {
            const string route = "selfi";
            if (_interior || npc != _outdoorSelfi) return false;
            EnsureSelfiRouteVersion();

            int stage = StoryStage(route);
            if (stage == 0)
                return SelfiTalkSequence(npc, () =>
                    {
                        TownRetailScriptFlags.CreatePersistent().SetBit(SelfiTowerInvitationFlag);
                        AdvanceTownStory(route, SelfiTowerIntroductions);
                    },
                    new SelfiStoryLine(0, "Hi there, Puffy lips! I, too,\nstarted a tower adventure for\nmagic training."),
                    new SelfiStoryLine(0, "I shall become a monster tamer\ntrue to my legendary family\nname, Rode."));

            if (stage == SelfiEggReward)
                return GiveSelfiEgg(npc);

            if (stage == SelfiFirstQuestion && StoryNewDay(route))
                return AskSelfiFirstQuestion(npc);
            if (stage == SelfiSecondQuestion && StoryNewDay(route))
                return AskSelfiSecondQuestion(npc);
            if (stage == SelfiMisunderstanding && StoryNewDay(route))
                return SelfiTalk(npc, 2, "{name} doesn’t understand my\nfeelings. I wonder why. I feel\nsad. More mystery here.",
                    () => AdvanceTownStory(route, SelfiVisitQuestion));
            if (stage == SelfiVisitQuestion && StoryNewDay(route))
                return AskSelfiVisitQuestion(npc);
            if (stage == SelfiFinalGreeting || stage >= StoryComplete)
                return SelfiTalkSequence(npc, stage == SelfiFinalGreeting ? CompleteSelfiStory : null,
                    new SelfiStoryLine(4, "Mr. {name}!"),
                    new SelfiStoryLine(4, "Mr. {name}. I’m so happy to\nsee you, Mr. {name}."));
            return SelfiTownSmallTalk(npc, stage);
        }

        // TOWN.BIN 0x2DD19D–0x2DDFD1. These conversations are available
        // between the tower encounters and do not advance the rescue quest.
        private bool SelfiTownSmallTalk(NPCController npc, int stage) => stage switch
        {
            SelfiTowerIntroductions => SelfiAsk(npc, 0,
                "Hi there, Puffy lips! What a bad day, having a barbarian like you talking to me.",
                ("Who’s the barbarian?", () =>
                    SelfiTalk(npc, 0, "I heard the rumor from my brother Ghosh.")),
                ("You are so right.", () =>
                    SelfiTalk(npc, 0, "Ha ha ha.\nBe careful from now on."))),
            SelfiGhoshEncounter => SelfiTalkSequence(npc, () => SelfiAsk(npc, 0,
                    "You’re jealous of my brother Ghosh, and you’re harassing him again, aren’t you? Enough is enough.",
                    ("Ghosh being jealous.", () =>
                        SelfiTalk(npc, 0, "Why would my brother be jealous of you? My brother has everything you don’t have, and you have nothing.")),
                    ("Is that right?", () =>
                        SelfiTalk(npc, 0, "Can’t you take responsibility for yourself? I pity you."))),
                new SelfiStoryLine(0, "Ah! It’s Puffy lips! {name}.")),
            SelfiTreasureHunt => SelfiTalkSequence(npc, null,
                new SelfiStoryLine(0, "Hi there, Puffy lips! I heard from my brother Ghosh. You seem to have nothing but"),
                new SelfiStoryLine(0, "failure in the tower as well. Human life is so fragile, you know. Take good care of it."),
                new SelfiStoryLine(0, "Ha ha ha.")),
            SelfiOasis => SelfiTalkSequence(npc, () => SelfiAsk(npc, 0,
                    "But you and I are no match.",
                    ("Selfi sure looks heavy.", () => SelfiRudeReply(npc)),
                    ("I don’t want to be a match.", () => SelfiRudeReply(npc))),
                new SelfiStoryLine(0, "Hi there, Puffy lips!\nI understand you wanted to talk to me.")),
            SelfiPulunpaRescue when TownRetailScriptFlags.CreatePersistent().IsFlagSet(SelfiLeftInTowerFlag) =>
                SelfiTalkSequence(npc, null,
                    new SelfiStoryLine(0, "You are such a bastard!"),
                    new SelfiStoryLine(0, "You’re the worst!")),
            SelfiPulunpaRescue => SelfiAsk(npc, 0,
                "Hi there, Puffy lips! What is the relationship between you and my brother?",
                ("Friends.", () =>
                    SelfiTalk(npc, 0, "You guys are close friends despite how it looks. All my brother talks about is {name}.")),
                ("Not good friends.", () =>
                    SelfiTalk(npc, 0, "Well... But all my brother talks about is {name}."))),
            SelfiNailRumor when !StoryNewDay("selfi") =>
                SelfiTalk(npc, 0, "Hi there, Puffy lips.\n......."),
            SelfiNailRumor => SelfiTalkSequence(npc, null,
                new SelfiStoryLine(0, "Hi there, Puffy lips! All my brother talks about at home is {name}."),
                new SelfiStoryLine(0, "I know so much about you.")),
            SelfiPantsRumor => AskSelfiTownRumor(npc, "I heard you wear frilly pink panties."),
            SelfiNoseRumor => AskSelfiTownRumor(npc, "I heard your brain weighs as much as frog’s."),
            SelfiMainInterest => AskSelfiTownRumor(npc, "I heard you’re really 30 years old."),
            SelfiUBoatRescue => AskSelfiTownRumor(npc, "I heard you have scales on your back."),
            SelfiFirstQuestion => SelfiTalk(npc, 0,
                "Hi there, Puffy lips!\nI thought there is still a lot that I don’t know yet.", () => AskSelfiAboutMystery(npc)),
            _ => SelfiTalkSequence(npc, null,
                new SelfiStoryLine(0, "Hi there, Puffy lips!"),
                new SelfiStoryLine(0, "I know so much about you.\nWell... I thought I did..."))
        };

        private void SelfiRudeReply(NPCController npc) => SelfiTalk(npc, 0, "How rude.");

        private void AskSelfiAboutMystery(NPCController npc)
        {
            void Reply(string en) => SelfiTalk(npc, 0, en, () => SelfiTalk(npc, 0,
                "You are the most interesting person for me right now."));
            SelfiAsk(npc, 0, "Listen! I will find out about your mystery myself.",
                ("I don’t have any mystery.", () =>
                    Reply("I’ve nothing to hide, you know.")),
                ("That’s impossible.", () =>
                    Reply("I don’t care if I don’t find out.")));
        }

        private bool AskSelfiTownRumor(NPCController npc, string en)
        {
            void Reply() => SelfiTalk(npc, 0, "{name} is such a mystery.");
            return SelfiAsk(npc, 0, en,
                ("No, that’s not true!", Reply),
                ("Yes, that’s right.", Reply));
        }

        private bool GiveSelfiEgg(NPCController npc)
        {
            if (TownSaveVariables.GetBool(SelfiEggGrantedKey))
                return FinishSelfiEggGift(npc);
            if (_townInventory.TotalItems + FamiliarInventoryCount >= Inventory.SlotCapacity)
                return SelfiTalk(npc, 0, "Please make room in your bag first.");

            // TOWN.BIN 0x2D3868–0x2D3A94.
            void OfferEgg(string en) => SelfiTalk(npc, 0, en, () =>
            {
                _townInventory.AddDungeonItem(MonsterEgg.Create((byte)MonsterSpecies.PULUNPA, true));
                TownSaveVariables.SetBool(SelfiEggGrantedKey, true);
                TownRetailScriptFlags.CreatePersistent().SetBit(SelfiGotEggFlag);
                PersistTownProgress();
                StoryTalk(npc, "(You got a monster egg.)",
                    () => FinishSelfiEggGift(npc));
                _dialogueSpeaker = HeroName;
                _dialoguePortrait = null;
            });
            return SelfiAsk(npc, 0,
                "Hi there, Puffy lips!\nYou wouldn’t dare ask a favor of me because you rescued me.",
                ("Every life is valuable.", () => OfferEgg("F... fine.")),
                ("Be grateful.", () =>
                    SelfiTalk(npc, 0, "Huh, you are such a bastard after all.",
                        () => OfferEgg("F... fine."))));
        }

        private bool FinishSelfiEggGift(NPCController npc) =>
            SelfiTalk(npc, 0, "This is for saving me in the tower.\nNow we are even.",
                () => SelfiEggGhoshVisit(npc));

        private void SelfiEggGhoshVisit(NPCController selfi)
        {
            var ghosh = FindStoryActor("ghosh");
            var prefab = FindStoryResidentPrefab("ghosh");
            if (!ghosh && prefab)
            {
                var position = selfi.transform.position;
                var near = new Vector2Int(Mathf.RoundToInt(position.x), Mathf.RoundToInt(position.z));
                foreach (var step in VisitorSteps)
                {
                    var cell = near + step;
                    if (!StoryResidentCellOpen(cell)) continue;
                    _selfiEggGuest = Spawn(prefab, cell, "Selfi egg event - Ghosh");
                    _selfiEggGuest.transform.position = RetailTownActorPosition(CellPosition(cell), 0f);
                    ghosh = _selfiEggGuest.GetComponent<NPCController>();
                    break;
                }
            }
            if (!ghosh)
            {
                FinishSelfiEggVisit();
                return;
            }

            // TOWN.BIN 0x2D3B6E: telling Ghosh directly skips Selfi's explanation.
            void GhoshReact() => GhoshTalk(ghosh, "The egg Selfi cherished so much?!",
                () => GhoshIrritatedTalk(ghosh,
                    "Grr... Come back in a million years if you want to seduce my sister.",
                    () => GhoshIrritatedTalk(ghosh, "Selfi, get away from that dirty thing!",
                        () => SelfiTalk(selfi, 0, "Yes, Brother.",
                            () => GhoshIrritatedTalk(ghosh, "We’re going home.", FinishSelfiEggVisit)))));
            StoryAsk(ghosh, "{name}! What are you doing?", GhoshPortrait,
                ("I received an egg.", GhoshReact),
                ("It’s a secret.", () =>
                    SelfiTalk(selfi, 0, "I just gave him an egg.", GhoshReact)));
        }

        private void FinishSelfiEggVisit()
        {
            ClearSelfiEggGuest();
            AdvanceTownStory("selfi", SelfiNailRumor);
        }

        private void ClearSelfiEggGuest()
        {
            if (!_selfiEggGuest) return;
            RemoveGenerated(_selfiEggGuest);
            _selfiEggGuest = null;
        }

        // TOWN.BIN 0x2DE0A1–0x2DE7xx: both question scenes open with face 2 (`1C 07 02`); the confession uses face 4.
        private bool SelfiQuestionAboutRescue(NPCController npc, params (string Label, System.Action Apply)[] choices) =>
            SelfiTalkSequence(npc, () => SelfiAsk(npc, 2, "Why is that, I wonder?", choices),
                new SelfiStoryLine(2, "Puffy lips..... I don’t understand. Why did I jeopardize my own life to"),
                new SelfiStoryLine(2, "rescue someone like {name}?\nIsn’t this the biggest mystery of the century?"));

        private bool AskSelfiFirstQuestion(NPCController npc)
        {
            return SelfiQuestionAboutRescue(npc,
                ("You love me. Don't you?", () =>
                    // Original: this branch ends on the laugh (no "I knew I shouldn't have asked you").
                    SelfiTalkSequence(npc, () => AdvanceTownStory("selfi", SelfiSecondQuestion),
                        new SelfiStoryLine(2, "Ha ha ha ha. You must be\nkidding. Who me?\nHa ha ha ha."))),
                ("I have no idea.", () =>
                    SelfiTalkSequence(npc, () => AdvanceTownStory("selfi", SelfiSecondQuestion),
                        new SelfiStoryLine(0, "That’s right. If I don’t\nunderstand, how could anyone\nlike {name} understand?"),
                        new SelfiStoryLine(0, "I knew I shouldn’t have asked\nyou."))));
        }

        private bool AskSelfiSecondQuestion(NPCController npc)
        {
            return SelfiQuestionAboutRescue(npc,
                ("You love me. Don't you?", () =>
                    SelfiTalkSequence(npc, () => AskSelfiConfessionAnswer(npc),
                        new SelfiStoryLine(2, "I fell in love with {name}?\nI love {name}?!\nI love {name}!"),
                        new SelfiStoryLine(4, "I must be in love with {name}!\nAhhhhhh! Mr. {name}!"),
                        new SelfiStoryLine(4, "It’s natural to be surprised.\nI’m a cute woman who is noble,\nsmart and beautiful."),
                        new SelfiStoryLine(4, "And this woman is attracted to\nyou. No, you don’t have to\nsay anything, Mr. {name}."))),
                ("I have no idea.", () =>
                    // Original (choice target 0x8001F5AD): straight to the sad line in the same conversation; the next visit
                    // is "You came to see me, right?". It used to take one more day (SelfiMisunderstanding).
                    SelfiTalkSequence(npc, () => AdvanceTownStory("selfi", SelfiVisitQuestion),
                        new SelfiStoryLine(2, "{name} doesn’t understand my\nfeelings. I wonder why. I feel\nsad. More mystery here."))));
        }

        private bool AskSelfiConfessionAnswer(NPCController npc) =>
            SelfiAsk(npc, 4, "Mr. {name} rescued me.\nDoes it mean Mr. {name} loves\nme too!?",
                ("That's not true.", () => FinishSelfiConfession(npc)),
                ("That's right.", () => FinishSelfiConfession(npc)));

        private void FinishSelfiConfession(NPCController npc)
        {
            SelfiTalkSequence(npc, CompleteSelfiStory,
                new SelfiStoryLine(4, "No, no, you don’t have to say\nanything, I understand\neverything."),
                new SelfiStoryLine(4, "And... which means... oh my,\nMr. {name}...\nI’m so embarrassed."));
        }

        private bool AskSelfiVisitQuestion(NPCController npc) =>
            SelfiAsk(npc, 4, "Mr. {name}. You came to see\nme, right?",
                ("That's not true.", () =>
                    SelfiTalkSequence(npc, null,
                        new SelfiStoryLine(4, "It’s a lie. It’s a lie. It’s a lie. A lie. A lie.\nHoly cow!"),
                        new SelfiStoryLine(4, "You came to see Selfi, right?"))),
                ("That's right.", () =>
                    SelfiTalk(npc, 4, "I’m so happy.",
                        () => AdvanceTownStory("selfi", SelfiFinalGreeting))));

        private void SelfiWakeUpStory(NPCController npc, bool survived)
        {
            if (!survived) // TOWN.BIN 0x41BD0D.
            {
                SelfiTalkSequence(npc, null,
                    new SelfiStoryLine(0, "Oh yes, yes, yes!\nMr. {name}.\nYou have awaken!"),
                    new SelfiStoryLine(0, "Oh! This is so moving.\nThe sight of you slowly opening your eyes in the morning sunlight!"),
                    new SelfiStoryLine(0, "You have returned from hell to once again spend some time with me."),
                    new SelfiStoryLine(0, "Oh Mr. {name}, when the tamed monster brought you home all scarred and wounded,"),
                    new SelfiStoryLine(0, "I fainted on the spot.\nBut I’m truly glad that I stayed by your side."),
                    new SelfiStoryLine(0, "This is great!\nI couldn’t see how I could live on without you, Mr. {name}."),
                    new SelfiStoryLine(0, "I think I know a little about the dungeon, enough to ask you to please not overdo it."),
                    new SelfiStoryLine(0, "Please do not overdo it."));
                return;
            }

            // TOWN.BIN 0x41649B–0x41699C, the bedroom and farewell scenes.
            void AskAboutLeaving() => SelfiAsk(npc, 0, "Are you on your way out?",
                ("I’m going.", () => SelfiTalk(npc, 0, "Take care, see you later.\nMr. {name}.")),
                ("I’m not going yet.", () => SelfiTalkSequence(npc, null,
                    new SelfiStoryLine(0, "Oh my! What are you doing!? You’re embarrassing me!"),
                    new SelfiStoryLine(0, "Well then, watch my beautiful body as you wish, get down on your knees,"),
                    new SelfiStoryLine(0, "and when I put my foot forward."),
                    new SelfiStoryLine(0, "Oh! I was being my imaginary self, that was not the real me."),
                    new SelfiStoryLine(0, "Good Luck!"))));

            SelfiAsk(npc, 0, "Good morning, Mr. {name}.\nDo you still feel sleepy?",
                ("I’m sleepy.", () => SelfiTalkSequence(npc, AskAboutLeaving,
                    new SelfiStoryLine(0, "You must still be quite exhausted. Let me do something about it."),
                    new SelfiStoryLine(0, "Sweet dreams..."),
                    new SelfiStoryLine(0, "I’ll be waiting in the living room."))),
                ("No, I’m not sleepy", AskAboutLeaving));
        }

        private bool SelfiPoolStory(NPCController npc) => SelfiTalkSequence(npc, null, // TOWN.BIN 0x535BC9.
            new SelfiStoryLine(5, "Oh my, this is wonderful that I’m able to meet you like this, Mr. {name}."),
            new SelfiStoryLine(5, "Personally, I’m more relaxed in my own pool at home."),
            new SelfiStoryLine(5, "I’m glad I came. I thought there might be a possibility of seeing you if I came."),
            new SelfiStoryLine(5, "I’m sure this is a sign that we are to be together.\nYes, I’m certain."));

        private void CompleteSelfiStory()
        {
            TownRetailScriptFlags.CreatePersistent().SetBit(SelfiLoveFlag);
            TownSaveVariables.SetBool("quest.selfi.complete", true);
            AdvanceTownStory("selfi", StoryComplete);
        }
    }
}
