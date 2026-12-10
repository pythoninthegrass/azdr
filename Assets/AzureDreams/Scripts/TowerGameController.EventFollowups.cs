using System.Collections;
using UnityEngine;

namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        // TOWN.BIN 0x56D519–0x56D695: Ghosh's seated restaurant conversation.
        private bool RestaurantGhoshRepeat(NPCController npc) => StoryAsk(npc,
            "Don't sit close to me.\nThis wonderful taste will be ruined with your presence.", GhoshPortrait,
            (T("Shut up.", "Cale a boca."), () =>
                GhoshIrritatedTalk(npc, "Who are you telling to shut up!\nYou need your mouth washed with soap!")),
            (T("Don't sit close to me too.", "Também não sente perto de mim."), null));

        // Reuse the extracted theater request (0x4B6F46 onward), rather than the alias placeholder.
        private bool FonOutsideComedyInvitation(NPCController npc) => FonTalkSequence(npc,
            () => FonAsk(npc, "My stand-up partner ran away!",
                (T("I'll help.", "Vou ajudar."), () => StartCoroutine(EnterFonComedy())),
                (T("Later", "Depois"), null)),
            new FonStoryLine("You've come at the perfect time! {name}!"),
            new FonStoryLine("Could you help? We've got a problem!"));

        private IEnumerator EnterFonComedy()
        {
            yield return LoadInterior(TheaterRoom);
            if (StoryRoom != TheaterRoom) yield break;
            var fon = FindStoryActor("theater_fon");
            if (fon) FonComedyInvitation(fon);
        }
    }
}
