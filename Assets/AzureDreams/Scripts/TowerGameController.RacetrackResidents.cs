using UnityEngine;
using UnityEngine.InputSystem;

namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        private bool RacetrackResidentDialogue(NPCController npc)
        {
            switch (npc.npcId)
            {
                case "race_clerk":
                    if (BoughtRaceTickets > 0)
                    {
                        _raceScreen = RaceScreen.Tickets;
                        return true;
                    }
                    // TOWN.BIN 0x4E2284–0x4E2740.
                    return StoryAsk(npc, "Would you like to buy some betting tickets?",
                        ("Yes I’m buying some.", () =>
                        {
                            if (_gold < RaceTicketPrice)
                                StoryTalk(npc, "To buy horse race betting tickets, you would need a minimum of 100 G.");
                            else _raceScreen = RaceScreen.Tickets;
                        }),
                        ("I’m only joking", () =>
                            StoryTalk(npc, "Please buy some next time, okay?")));
                case "race_host":
                    if (TownSaveVariables.GetBool(RaceRecord))
                    {
                        TownSaveVariables.SetBool(RaceRecord, false);
                        PersistTownProgress();
                        return TownDialogueSequence(npc, null, () => RaceAttendantMenu(npc),
                            "You set a new track record. Congratulations!");
                    }
                    return RaceAttendantMenu(npc);
                case "race_bet": return RaceBetDialogue(npc);
                case "race_husband": return RaceHusbandDialogue(npc);
            }
            if (!npc.npcId.StartsWith("race_nyuel_", System.StringComparison.Ordinal) ||
                !int.TryParse(npc.npcId.Substring("race_nyuel_".Length), out int horse) ||
                (uint)horse >= (uint)RaceNames.Length) return false;
            var host = FindStoryActor("race_host");
            return StoryTalk(host ? host : npc, $"She’s No. {horse + 1}, {RaceNames[horse]}.");
        }

        private bool RaceAttendantMenu(NPCController npc) =>
            StoryAsk(npc, "Welcome, {name}. What would you like to do at the track?",
                ("I’m going to race.", () =>
                    StoryTalk(npc, "Good luck!", () => BeginNyuelRace(false))),
                ("I’ll just watch.", () => BeginNyuelRace(true)),
                ("Show me how to ride a horse.", () => ShowNyuelInstructions(npc)),
                ("Not today.", () => StoryTalk(npc,
                    "I see. Well, if you need me for anything, let me know.")));

        // TOWN.BIN 0x4E29A6–0x4E2BD6, with the keys bound to circle, cross and triangle.
        private void ShowNyuelInstructions(NPCController npc)
        {
            string forward = InteractKey, back = CancelKey;
            string jump = _wait?.GetBindingDisplayString() ?? "Space";
            string left = _move?.GetBindingDisplayString(3) ?? "A";
            string right = _move?.GetBindingDisplayString(4) ?? "D";
            TownDialogueSequence(npc, null, () => RaceAttendantMenu(npc),
                $"Press {forward} button to move forward, and {back} button to move backwards.",
                "If you keep pressing the button, the horse will trot slowly, and if you quickly push the button several times, the horse will trot faster.",
                $"Press {jump} button for the horse jump.",
                $"To move left or right, press {left} or {right}.");
        }

        // TOWN.BIN 0x4E1814–0x4E1F15. Bet reacts to Koh's latest race.
        private bool RaceBetDialogue(NPCController npc)
        {
            int place = TownSaveVariables.GetInt(RaceLastPlace);
            if (place == 1)
                return TownDialogueSequence(npc, null, null,
                    "Yesss! You’re the best!\nYou’re going to be huge some day.",
                    "At the same time, this shows my gambler instincts are not that rusty after all.",
                    "Thanks, bro.\nNow I can return home with my head high.");
            if (place > 1)
                return TownDialogueSequence(npc, null, null,
                    "It’s okay, bro.\nA person cannot grow until he knows the humiliation of losing.\nDon’t worry about it!",
                    "All the cash I had didn’t amount to much anyway.\n......sniff......",
                    "...sniff...weep... boo hooo, awwwwww!");
            return TownDialogueSequence(npc, null, null,
                "Whew.\nMe,of all people, to lose again.",
                "The problem with that last race was not with the monsters! It was the jockey that was shameful!",
                "’Cause there’s no way I could be wrong with my instincts as a gambler.",
                "Are you going to be in today’s race?\nIf you are, I’m gonna bet on you.",
                "I’m betting everything!\nI’m what you’d call a genuine gambler.\nI’m counting on ya, bro!");
        }

        // TOWN.BIN 0x4E1F3D–0x4E2244.
        private bool RaceHusbandDialogue(NPCController npc) =>
            TownDialogueSequence(npc, null, () => StoryAsk(npc,
                "Oh, it’s only you, {name}, don’t scare me like that!\nI thought you were my wife.",
                ("...keep trying", () => StoryTalk(npc,
                    "Of course!")),
                ("Why don’t quit if scared?", () =>
                    TownDialogueSequence(npc, null, null,
                        "What did you say!?\nI’m a man, and a man’s got to do what a man’s got to do!",
                        "You keep trying."))),
                "Aaaaaaah!\nForgive me, Naco!",
                "????");
    }
}
