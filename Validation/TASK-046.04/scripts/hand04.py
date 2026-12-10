import pathlib
R = pathlib.Path("Assets/AzureDreams/Scripts")
def edit(name, pairs):
    p = R / name
    s = p.read_text()
    for old, new in pairs:
        assert s.count(old) == 1, (name, old[:50], s.count(old))
        s = s.replace(old, new)
    p.write_text(s)

edit("TowerGameController.RetailArt.cs", [
    ("        private GUIStyle _portugueseHpStyle;\n", ""),
    ('''            if (GameLanguage.Portuguese)
            {
                _portugueseHpStyle ??= new GUIStyle(_bodyStyle)
                {
                    fontSize = 12,
                    alignment = TextAnchor.MiddleCenter,
                    wordWrap = false
                };
                DrawHudText(new Rect(hp.x + 10f, hp.y, hp.width - 20f, hp.height),
                    _hudHpText, _portugueseHpStyle);
            }
            else
            {
                DrawHudText(new Rect(hp.x + 16f, hp.y, 57f, hp.height), _hudHpText, _bodyStyle);
                DrawHudText(new Rect(hp.x + 78f, hp.y + 2f, 67f, 16f), _hudMaxHpText, _bodyStyle);
            }
''', '''            DrawHudText(new Rect(hp.x + 16f, hp.y, 57f, hp.height), _hudHpText, _bodyStyle);
            DrawHudText(new Rect(hp.x + 78f, hp.y + 2f, 67f, 16f), _hudMaxHpText, _bodyStyle);
'''),
])
edit("TowerGameController.HudTextCache.cs", [
    ("        private bool _hudHpPortuguese;\n", ""),
    ("private bool _hudFloorPortuguese, _hudFloorSecondTower;", "private bool _hudFloorSecondTower;"),
    ('''            bool portuguese = GameLanguage.Portuguese;
            if (_hudHpText != null && currentHp == _hudHpValue && maxHp == _hudMaxHpValue && portuguese == _hudHpPortuguese)
                return;
            _hudHpValue = currentHp;
            _hudMaxHpValue = maxHp;
            _hudHpPortuguese = portuguese;
            if (portuguese)
            {
                _hudHpText = $"{currentHp:000} / {maxHp:000} M\\u00c1X";
                _hudMaxHpText = null;
            }
            else
            {
                _hudHpText = $"{currentHp:000} /";
                _hudMaxHpText = $"MAX {maxHp:000}";
            }
''', '''            if (_hudHpText != null && currentHp == _hudHpValue && maxHp == _hudMaxHpValue)
                return;
            _hudHpValue = currentHp;
            _hudMaxHpValue = maxHp;
            _hudHpText = $"{currentHp:000} /";
            _hudMaxHpText = $"MAX {maxHp:000}";
'''),
    ('''            bool portuguese = GameLanguage.Portuguese;
            bool secondTower = InSecondTower;
            if (_hudFloorText == null || _floor != _hudFloorValue || portuguese != _hudFloorPortuguese ||
                secondTower != _hudFloorSecondTower)
            {
                _hudFloorValue = _floor;
                _hudFloorPortuguese = portuguese;
''', '''            bool secondTower = InSecondTower;
            if (_hudFloorText == null || _floor != _hudFloorValue || secondTower != _hudFloorSecondTower)
            {
                _hudFloorValue = _floor;
'''),
])
edit("TowerGameController.DebugItems.cs", [
    ('''            var compare = CultureInfo.GetCultureInfo(GameLanguage.Portuguese ? "pt-BR" : "en").CompareInfo;
''', ""),
    ("int byName = compare.Compare(a.label, b.label, CompareOptions.IgnoreCase);", "int byName = InventoryNameOrder.Compare(a.label, b.label);"),
])
