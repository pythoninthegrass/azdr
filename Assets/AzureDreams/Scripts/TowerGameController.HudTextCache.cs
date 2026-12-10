namespace AzureDreamsReimagined
{
    // The tower HUD is IMGUI: OnGUI runs at least twice per frame (Layout + Repaint).
    // Rebuild its number strings only when the value (or language) changes instead of
    // interpolating new strings on every GUI event.
    public sealed partial class TowerGameController
    {
        private int _hudLevelValue = int.MinValue;
        private string _hudLevelText;
        private int _hudHpValue = int.MinValue, _hudMaxHpValue = int.MinValue;
        private string _hudHpText, _hudMaxHpText;
        private int _hudLootValue = int.MinValue;
        private string _hudLootText;
        private int _hudFloorValue = int.MinValue;
        private bool _hudFloorSecondTower;
        private string _hudFloorText;

        private string HudLevelText(int level)
        {
            if (_hudLevelText == null || level != _hudLevelValue)
            {
                _hudLevelValue = level;
                _hudLevelText = $"{level}";
            }
            return _hudLevelText;
        }

        private void RefreshHudHpText(int currentHp, int maxHp)
        {
            if (_hudHpText != null && currentHp == _hudHpValue && maxHp == _hudMaxHpValue)
                return;
            _hudHpValue = currentHp;
            _hudMaxHpValue = maxHp;
            _hudHpText = $"{currentHp:000} /";
            _hudMaxHpText = $"MAX {maxHp:000}";
        }

        private int _hudGoldValue = int.MinValue;
        private string _hudGoldText;

        // The town money plaque redraws on every IMGUI event: build "{gold}G" only when the amount changes.
        private string HudGoldText()
        {
            if (_hudGoldText == null || _gold != _hudGoldValue)
            {
                _hudGoldValue = _gold;
                _hudGoldText = $"{_gold}G";
            }
            return _hudGoldText;
        }

        private string HudLootText()
        {
            if (_hudLootText == null || _runLoot != _hudLootValue)
            {
                _hudLootValue = _runLoot;
                _hudLootText = $"{_runLoot}G";
            }
            return _hudLootText;
        }

        private string CachedHudFloorText()
        {
            bool secondTower = InSecondTower;
            if (_hudFloorText == null || _floor != _hudFloorValue || secondTower != _hudFloorSecondTower)
            {
                _hudFloorValue = _floor;
                _hudFloorSecondTower = secondTower;
                _hudFloorText = HudFloorText;
            }
            return _hudFloorText;
        }
    }
}
