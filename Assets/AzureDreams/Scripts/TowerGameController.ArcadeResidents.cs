using UnityEngine;
using UnityEngine.InputSystem;

namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        // English text decoded from TOWN.BIN 0x4B2059–0x4B2712 and
        // 0x4B4011–0x4B4907. Portuguese is a translation, controls are rebound.
        private bool ArcadeResidentDialogue(NPCController npc)
        {
            if (!InArcade || !npc || !npc.npcId.StartsWith("arcade_", System.StringComparison.Ordinal)) return false;
            switch (npc.npcId)
            {
                case "arcade_attendant":
                    if (_heldTownPot || _carriedItem != null)
                        return StoryTalk(npc, "Put down what you’re holding first.");
                    return StoryAsk(npc, ArcadeBatting
                            ? "Welcome to the entertainment center.\nDo you want to play at the batting center?"
                            : "Welcome to the amusement center.\nDo you want to play ”Hit the Mole”?",
                        (T("Yes, let me try.", "Sim, quero tentar."), () => AskArcadeInstructions(npc)),
                        (ArcadeBatting ? T("Go to Hit the Mole", "Ir para Acerte a Toupeira") :
                            T("Go to the batting center", "Ir para o centro de rebatidas"), () =>
                            {
                                if (!_changingInterior && _arcadePhase == ArcadePhase.Closed)
                                    StartCoroutine(LoadInterior(ArcadeBatting ? ArcadeMoleRoom : ArcadeBattingRoom));
                            }),
                        (T("No, not today.", "Hoje não."), () => StoryTalk(npc,
                            "We’ll see you again next time.")));
                case "arcade_bet": return ArcadeBetDialogue(npc);
                case "arcade_boy":
                    return StoryTalk(npc, ArcadeBatting ? "{name}, this entertainment center is really fun, isn’t it?" : "{name}, this amusement center is really fun, isn’t it?");
                case "arcade_girl": return StoryTalk(npc, "Eeeeek!\nWooow!");
                case "arcade_visitor":
                    if (!ArcadeBatting) return StoryTalk(npc, "Those two seem to really enjoy this place!");
                    return StoryAsk(npc, "Do you want to know the secret of Bet?",
                        (T("Yes.", "Sim."), () => StoryTalk(npc, "He practices for hours after you leave.")),
                        (T("No.", "Não."), () => StoryTalk(npc, "I’m not telling you.")));
                default: return false;
            }
        }

        private void AskArcadeInstructions(NPCController npc)
        {
            StoryAsk(npc, "Would you like an explanation on the game?",
                (T("I don’t need it.", "Não preciso."), () => ReadyArcadeGame(npc)),
                (T("Let me hear it.", "Quero ouvir."), () =>
                {
                    string attack = _attackAction?.GetBindingDisplayString() ?? "Attack";
                    string jump = _wait?.GetBindingDisplayString() ?? "Jump";
                    string run = _runAction?.GetBindingDisplayString() ?? "Run";
                    if (ArcadeBatting)
                        TownDialogueSequence(npc, null, () => ReadyArcadeGame(npc),
                            $"Press up or down on Directional button to move.\nPress {attack} to hit.",
                            "Attack the balls of ink the Takopoos shoot.",
                            "By hitting it at the appropriate timing, you can return the balls.");
                    else
                        TownDialogueSequence(npc, null, () => ReadyArcadeGame(npc),
                            $"Press {jump} to jump, press {run} for dash, press Directional button to move, and press {attack} to attack.",
                            "Hit the moles accurately!");
                }));
        }

        private void ReadyArcadeGame(NPCController npc) =>
            StoryTalk(npc, "Ready, set,\nGO!", BeginArcadeGame);

        private bool ArcadeBetDialogue(NPCController npc)
        {
            string key = ArcadeScoreKey;
            if (TownSaveVariables.GetBool(key + ".played"))
            {
                int score = TownSaveVariables.GetInt(key + ".last");
                if (TownSaveVariables.GetBool(key + ".new_record"))
                    return TownDialogueSequence(npc, null, null,
                        "Wow, you’re really something.",
                        ArcadeBatting ? "You’re not some famous gamer by chance, are you?" : "You’re not some famous gambler by chance, are you?");
                if (score > 0)
                    return TownDialogueSequence(npc, null, null,
                        ArcadeBatting ? $"{score} points!  Not bad at all!" : $"{score} moles!\nNot bad at all!",
                        ArcadeBatting ? "By the way, have you ever made the Takopoo completely black?" : "But you’ve got promise.");
                return TownDialogueSequence(npc, null, null,
                    "Well, good try.",
                    "But you’ve got promise.");
            }
            return TownDialogueSequence(npc, null, null,
                "Yo, bro.\nI’ve done this game enough to know it inside out.",
                ArcadeBatting ? "I’m pretty strong when it comes to betting." : "I’m pretty good when it comes to placing bets.",
                ArcadeBatting ? "That’s because I’m a genuine gambler right down to the core." : "That’s because I’m a gambler right down to the core.");
        }

        private bool TryArcadePassage()
        {
            if (!InArcade || !_player || _changingInterior || _storyChoices != null || _arcadePhase != ArcadePhase.Closed || _heldTownPot || _carriedItem != null) return false;
            // Centres of the blue door mats in the captured rooms (page_149_clut_28672 / 28800): the left door of the
            // mole room (x 15–16, z 16–17; screen-left is +X) and the batting room's return mat (x 9–10, z 20–21).
            // Both used to sit one cell off the mat, so stepping on it did nothing.
            Vector2 door = ArcadeBatting ? new(9.5f, 20.5f) : new(15.5f, 16.5f);
            var playerPoint = new Vector2(_player.transform.position.x, _player.transform.position.z);
            if (Vector2.Distance(playerPoint, door) > .65f) return false;
            StartCoroutine(LoadInterior(ArcadeBatting ? ArcadeMoleRoom : ArcadeBattingRoom));
            return true;
        }
    }
}
