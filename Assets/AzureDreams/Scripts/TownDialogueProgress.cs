using UnityEngine;
namespace AzureDreamsReimagined
{
    /// <summary>Unity conversation progress, deliberately separate from unresolved retail quest flags.</summary>
    public sealed class TownDialogueProgress : MonoBehaviour
    {
        private NPCController _npc;
        private string _pending;
        private void OnEnable() { TownEventBus.Subscribe(TownEventBus.EventId.NpcTalked, OnTalk); }
        private void OnDisable() { TownEventBus.Unsubscribe(TownEventBus.EventId.NpcTalked, OnTalk); _pending = null; }
        public void Prepare(NPCController npc)
        {
            _npc = npc;
            bool met = TownSaveVariables.GetBool("dialogue." + npc.npcId + ".introduced");
            _pending = "introduced";
            // Native excerpts use NTSC disc offsets. Other lines are adapted for the current quest flow.
            switch (npc.npcId)
            {
                case "fur":
                    npc.dialogueLines = new[]
                    {
                        "Welcome.",
                        "What would you like?"
                    };
                    break;
                // Original restaurant conversations from the local PS1 recording.
                case "patty":
                    npc.dialogueLines = new[] { "Hello. Can I help you?" };
                    break;
                case "coppe":
                    npc.dialogueLines = new[] { "Hi-ya {name}! Making good food comes from the heart!" };
                    break;
                case "dar":
                    npc.dialogueLines = new[] { "It's good, it's good, it's great." };
                    break;
                case "bet":
                    npc.dialogueLines = new[] { "The food here is the best in Monsbaiya." };
                    break;
                case "restaurant_hunter":
                    npc.dialogueLines = new[] { "The food's great and Patty's got a great personality." };
                    break;
                case "shiela": // 0x62C028
                    npc.dialogueLines = new[] { "Welcome to the Fortune Telling Palace.",
                        "I’m Mademoiselle Shiela, known as the mother of Monsbaiya." };
                    break;
                case "hush": // 0x59C8AC, 0x59C916
                    if (TownSaveVariables.GetBool("town.hush_bought_herb"))
                    {
                        npc.dialogueLines = new[] { "Keep a medicinal herb with you in the tower. Use it before your injuries get too serious." };
                        break;
                    }
                    npc.dialogueLines = new[] { "How are you doing? I haven’t seen you in a while.",
                        "In your case, germs and illnesses would want to run away from you, so you probably have little concern for a clinic." };
                    break;
                case "jorda": // 0x5B56C0, 0x5B6474
                    npc.dialogueLines = met
                        ? new[] { "Everything I told you, I heard from Guy. Think of it as your father telling you, and don’t forget." }
                        : new[] { "When entering the dungeon of the tower, you can find rare items and monster eggs.",
                            "If you bring these back with you, you can exchange them for money.",
                            "But the tower is a monster nest. Danger will always follow you." };
                    break;
                case "selfi": // 0x2DDD0E
                    npc.dialogueLines = new[] { "Hi there, Puffy lips! I know so much about you.",
                        "Well... I thought I did..." };
                    break;
                case "ghosh": // 0x2D2395
                    npc.dialogueLines = new[] { "A barbarian wouldn’t understand elegance." };
                    break;
                case "guy": // 0x6FB874, 0x6FB993
                    npc.dialogueLines = new[] { "Yeah, what’s the matter Nico?",
                        "Listen, {name}. A man must take good care of women." };
                    break;
                case "youngnico": // 0x6FB8D8, with Koh substituted for the player name token.
                    npc.dialogueLines = new[] { "Sob! {name} is teasing me." };
                    break;
                case "introangel": // 0x6F681F
                    npc.dialogueLines = new[] { "Oh, you’re awake. You are about to be reborn.",
                        "All you can decide on is your name." };
                    break;
                case "cat": npc.dialogueLines = new[] { "Meow." }; break;
                case "bird": npc.dialogueLines = new[] { "Chirp!" }; break;
                default:
                    _pending = null;
                    break;
            }
            if (_pending != null)
            {
                npc.dialogue = null;
                npc.loopDialogue = false;
            }
        }
        private void OnTalk(object value)
        {
            if (!(value is NPCDialogue.TalkEvent e) || e.Source != gameObject || !e.Completed || _npc == null || _pending == null) return;
            string prefix = "dialogue." + _npc.npcId + ".";
            TownSaveVariables.SetBool(prefix + _pending, true);
            TownSaveVariables.SetInt(prefix + "completed_conversations", TownSaveVariables.GetInt(prefix + "completed_conversations") + 1);
            TownSaveVariables.Save(); _pending = null;
        }
    }
}
