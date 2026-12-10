using UnityEngine;
using UnityEngine.InputSystem;

namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        private enum DebugQuestValueKind { RetailFlag, TownBoolean, StoryRoute }

        private readonly struct DebugQuestVariable
        {
            public readonly DebugQuestValueKind Kind;
            public readonly int FlagId;
            public readonly string SaveKey;
            public readonly string Route;
            public readonly string English;

            public DebugQuestVariable(int flagId, string english)
            {
                Kind = DebugQuestValueKind.RetailFlag;
                FlagId = flagId;
                SaveKey = null;
                Route = null;
                English = english;
            }

            public DebugQuestVariable(string saveKey, string english)
            {
                Kind = DebugQuestValueKind.TownBoolean;
                FlagId = 0;
                SaveKey = saveKey;
                Route = null;
                English = english;
            }

            public DebugQuestVariable(string route, int completionFlag, string english)
            {
                Kind = DebugQuestValueKind.StoryRoute;
                FlagId = completionFlag;
                SaveKey = null;
                Route = route;
                English = english;
            }
        }

        // These are the quest flags consumed by the retail-derived Town
        // scripts plus the equivalent Unity-side quest state.  Construction
        // completion is deliberately omitted: changing a built lot requires a
        // map rebuild, while these switches are safe to apply at runtime.
        private static readonly DebugQuestVariable[] DebugQuestVariables =
        {
            new(BarryFloor10Stock, "Blacksmith: floor 10 stock"),
            new(BarryFloor15Stock, "Blacksmith: floor 15 stock"),
            new(BarryFloor20Stock, "Blacksmith: floor 20 stock"),
            new(BarryFloor25Stock, "Blacksmith: floor 25 stock"),
            new("nico", 5230, "Nico route complete"),
            new("selfi", 5234, "Selfi route complete"),
            new("fur", 5232, "Fur route complete"),
            new("vivian", 5238, "Vivian route complete"),
            new("cherrl", 5240, "Cherrl route complete"),
            new("patty", 5242, "Patty route complete"),
            new("mia", 5236, "Mia route complete"),
            new(4605, "Cherrl becomes a nurse"),
            new(5211, "Selfi gave the egg"),
            new(5202, "Nico culture step"),
            new(4602, "Nico and Chero dispute"),
            new(5213, "Chero event complete"),
            new(5205, "Nico morning event"),
            new(147, "Nico fountain thanks"),
            new(160, "Wreath home talk"),
            new(150, "Pool restored"),
            new(4806, "Tavern quest complete"),
            new(5216, "Windmill repaired"),
            new(5001, "Beldo 31F scene seen"),
            new(4003, "Hospital construction requested"),
            new(4800, "Library construction requested"),
            new(4802, "Theater construction requested"),
            new(4807, "Casino construction requested"),
            new(4808, "Gym construction requested"),
            new(4809, "Arcade construction requested"),
            new(4810, "Bowling construction requested"),
            new(2865, "Race track construction requested"),
            new("quest.cherrl.healing_herb_delivered", "Cherrl received Healing Herb"),
            new("pool.request_seen", "Pool medal requested"),
            new("tower.ghosh_duel_won", "Ghosh duel won"),
            new("tower.beldo_defeated", "Beldo defeated"),
            new("town.hush_bought_herb", "Hush herb purchased"),
            new("home.wreath_pita_available", "Wreath's Pita Fruit available"),
            new("home.weedy_fruit_given", "Weedy's fruit already given this run"),
            new("temple.priest_blessing", "Jorda's blessing received")
        };

        private const float DebugQuestRowHeight = 26f;
        private bool _debugQuestPickerOpen;
        private int _debugQuestSelection;
        private Vector2 _debugQuestScroll;

        private bool TryOpenDebugQuestPicker()
        {
            if (DebugKeyboard?.numpad6Key.wasPressedThisFrame != true || !_player) return false;
            if (_area == Area.Town && (_townDoorOpening || _townJumpHeight > 0f || _townJumpVelocity != 0f ||
                _activeTownNpc || _townObjectDialogueOpen ||
                (_townFlow && _townFlow.State.Current != TownGameState.State.TownIdle))) return false;

            _debugQuestSelection = 0;
            _debugQuestScroll = Vector2.zero;
            _debugQuestPickerOpen = true;
            return true;
        }

        private void HandleDebugQuestPickerInput()
        {
            var keyboard = Keyboard.current;
            if (keyboard?.numpad6Key.wasPressedThisFrame == true || _cancel?.WasPressedThisFrame() == true)
            {
                _debugQuestPickerOpen = false;
                return;
            }
            if (keyboard == null) return;

            int step = MenuDirectionPressed(1) ? -1 : MenuDirectionPressed(2) ? 1 : 0;
            if (step != 0)
            {
                _debugQuestSelection = Mathf.Clamp(_debugQuestSelection + step, 0, DebugQuestVariables.Length - 1);
                float top = _debugQuestSelection * DebugQuestRowHeight;
                _debugQuestScroll.y = Mathf.Clamp(_debugQuestScroll.y, top - DebugQuestViewportHeight + DebugQuestRowHeight, top);
                PlayRetailSound(RetailSfx.Cursor);
            }
            if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
                ToggleDebugQuestVariable(_debugQuestSelection);
        }

        private static float DebugQuestViewportHeight
        {
            get
            {
                float scale = Mathf.Max(0.5f, Mathf.Min(Screen.width / 640f, Screen.height / 480f));
                return Mathf.Min(360f, Screen.height / scale - 92f);
            }
        }

        private bool DebugQuestEnabled(DebugQuestVariable variable) => variable.Kind switch
        {
            DebugQuestValueKind.RetailFlag => TownRetailScriptFlags.CreatePersistent().IsFlagSet(variable.FlagId),
            DebugQuestValueKind.StoryRoute => StoryStage(variable.Route) >= StoryComplete ||
                                                TownRetailScriptFlags.CreatePersistent().IsFlagSet(variable.FlagId),
            _ => TownSaveVariables.GetBool(variable.SaveKey)
        };

        private void ToggleDebugQuestVariable(int index)
        {
            if (index < 0 || index >= DebugQuestVariables.Length) return;
            var variable = DebugQuestVariables[index];
            bool enabled = DebugQuestEnabled(variable);
            if (variable.Kind == DebugQuestValueKind.RetailFlag)
            {
                var flags = TownRetailScriptFlags.CreatePersistent();
                if (enabled) flags.ClearBit(variable.FlagId);
                else flags.SetBit(variable.FlagId);
            }
            else if (variable.Kind == DebugQuestValueKind.StoryRoute)
            {
                var flags = TownRetailScriptFlags.CreatePersistent();
                if (enabled)
                {
                    flags.ClearBit(variable.FlagId);
                    AdvanceTownStory(variable.Route, 0);
                }
                else
                {
                    flags.SetBit(variable.FlagId);
                    AdvanceTownStory(variable.Route, StoryComplete);
                }
            }
            else TownSaveVariables.SetBool(variable.SaveKey, !enabled);

            PersistTownProgress();
            PlayRetailSound(RetailSfx.Confirm);
            string name = variable.English;
            _message = enabled ? $"{name}: OFF" : $"{name}: ON";
        }

        private void DrawDebugQuestPicker(float width, float height)
        {
            float panelWidth = Mathf.Min(490f, width - 20f);
            float listHeight = DebugQuestViewportHeight;
            float panelHeight = listHeight + 72f;
            var panel = new Rect((width - panelWidth) * 0.5f, (height - panelHeight) * 0.5f, panelWidth, panelHeight);
            DrawHudPanel(panel);
            CrispLabel(new Rect(panel.x + 12f, panel.y + 6f, panel.width - 106f, 24f),
                "Quest variables [Numpad 6]");
            if (CrispButton(new Rect(panel.xMax - 90f, panel.y + 6f, 78f, 24f), "Close"))
                _debugQuestPickerOpen = false;

            var viewport = new Rect(panel.x + 12f, panel.y + 34f, panel.width - 24f, listHeight);
            // Own row list instead of GUI.BeginScrollView, so the labels stay crisp (HudForm.cs).
            BeginHudForm(viewport, _debugQuestScroll.y, DebugQuestVariables.Length * DebugQuestRowHeight);
            int clicked = -1;
            int first = Mathf.Clamp(Mathf.FloorToInt(_debugQuestScroll.y / DebugQuestRowHeight), 0, DebugQuestVariables.Length);
            int last = Mathf.Min(DebugQuestVariables.Length, first + Mathf.CeilToInt(listHeight / DebugQuestRowHeight) + 1);
            HudFormSkip(first * DebugQuestRowHeight);
            for (int i = first; i < last; i++)
            {
                if (!HudFormRow(DebugQuestRowHeight, out var row, gap: 0f)) continue;
                row.height -= 2f;
                var variable = DebugQuestVariables[i];
                string prefix = i == _debugQuestSelection ? "> " : "";
                string state = DebugQuestEnabled(variable) ? "[ON]" : "[OFF]";
                string key = variable.Kind switch
                {
                    DebugQuestValueKind.RetailFlag => variable.FlagId.ToString(),
                    DebugQuestValueKind.StoryRoute => variable.Route + "/" + variable.FlagId,
                    _ => variable.SaveKey
                };
                if (CrispButton(row, $"{prefix}{state} {variable.English}  [{key}]")) clicked = i;
            }
            HudFormSkip((DebugQuestVariables.Length - last) * DebugQuestRowHeight);
            _debugQuestScroll.y = EndHudForm(out _, DebugQuestRowHeight);
            CrispLabel(new Rect(panel.x + 12f, viewport.yMax + 4f, panel.width - 24f, 26f),
                "Click a quest or use the arrow keys and Enter. Changes are saved immediately.");
            if (clicked >= 0) ToggleDebugQuestVariable(clicked);
        }
    }
}
