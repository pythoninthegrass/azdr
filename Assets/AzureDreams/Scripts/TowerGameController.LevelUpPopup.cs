using UnityEngine;
using CoreActor = AzureDreams.Core.ActorRecord;

namespace AzureDreamsReimagined
{
    // Retail raise_entity_level (can_entity_gain_level.c:387) pops a value popup when a unit gains a
    // level: create_actor_value_popup(0x8003, actor, -2, 1) (0x8002 when actor->flags14 & 0x2000).
    // create_actor_value_popup: flag 0x8000 flashes; a negative value selects value_popup_label_texts
    // [~value], so -2 is label index 1, and an index above 0 sets start_delay 0x18; callback mode 1
    // attaches the popup to the actor via update_attached_fading_effect. The label text is not in the
    // decomp or SLUS_006.14 (the table lives at 0x800DF24C): "LEVEL UP!!" at index 1 is upstream's
    // reading of retail data and stays an inference; only the index mapping is confirmed. World scale
    // and tint are remake choices. The level-down popup (lower_entity_level value -3, line 699) is out
    // of scope, so a level loss shows no popup. This build does not re-attach the popup to a moving
    // unit over its lifetime (remake simplification).
    public sealed partial class TowerGameController
    {
        private const string LevelUpPopupText = "LEVEL UP!!";
        private const int LevelUpPopupStartDelayFrames = 0x18;
        private const float LevelUpPopupStartDelaySeconds = LevelUpPopupStartDelayFrames / 60f;
        private const float LevelUpPopupScale = 1.35f;
        private static readonly Color LevelUpPopupColor = new Color(1f, .92f, .3f);

        private void ShowLevelUpPopup(CoreActor actor)
        {
            var view = TowerViewOf(actor);
            if (view)
                ShowCombatPopup(view, LevelUpPopupText, LevelUpPopupColor, LevelUpPopupScale,
                    LevelUpPopupStartDelaySeconds, flash: true);
        }

        private int CountLevelUpPopups()
        {
            int count = 0;
            foreach (var popup in _damageNumbers)
                if (popup.Label != null && popup.Label.text == LevelUpPopupText) count++;
            return count;
        }
    }
}
