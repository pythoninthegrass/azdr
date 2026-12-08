#if AZDR_HARNESS
using UnityEngine;

namespace AzureDreamsReimagined
{
    // Dev-harness access to the controller (TASK-038.04); compiled only with AZDR_HARNESS.
    public sealed partial class TowerGameController : IHarnessGame
    {
        private bool _harnessFrozen;
        private bool _harnessCoordinates;
        private GUIStyle _harnessCoordinatesStyle;

        HarnessGameState IHarnessGame.Snapshot()
        {
            var position = _player ? _player.transform.position : Vector3.zero;
            return new HarnessGameState
            {
                Area = _area.ToString(),
                Floor = _floor,
                Hp = _health,
                MaxHp = KohMaxHealth,
                Mp = _playerActor.CurrentMp,
                MaxMp = _playerActor.MaxMp,
                X = position.x,
                Y = position.y,
                Z = position.z,
                CellX = _playerCell.x,
                CellY = _playerCell.y,
                Invulnerable = _testInvulnerable,
                Frozen = _harnessFrozen,
                Coordinates = _harnessCoordinates,
            };
        }

        void IHarnessGame.SetInvulnerable(bool on) => _testInvulnerable = on;

        void IHarnessGame.SetFrozen(bool on) => _harnessFrozen = on;

        void IHarnessGame.SetCoordinates(bool on) => _harnessCoordinates = on;

        string IHarnessGame.TeleportCell(int x, int y)
        {
            if (_area != Area.Tower) return $"teleport cell needs the tower; the area is {_area}";
            if (!_player) return "no player in the scene";
            if (_turnBusy) return "a turn is resolving; try again";
            var error = HarnessTeleportRules.CheckTowerCell(x, y, ActiveMapSize, (cx, cy) => HarnessTowerCellBlocked(new Vector2Int(cx, cy)));
            if (error != null) return error;
            var cell = new Vector2Int(x, y);
            _playerCell = cell;
            SetActorCell(_playerActor, cell);
            _player.transform.position = CellPosition(cell);
            UpdateCameraFollow(snap: true);
            return null;
        }

        string IHarnessGame.TeleportPosition(float x, float z)
        {
            if (_area != Area.Town) return $"teleport position needs the town; the area is {_area}";
            if (!_player) return "no player in the scene";
            var target = new Vector3(x, _player.transform.position.y, z);
            if (!TownPositionOpen(target)) return $"position ({x}, {z}) is not open ground";
            _player.transform.position = target;
            _playerCell = new Vector2Int(Mathf.RoundToInt(x), Mathf.RoundToInt(z));
            UpdateCameraFollow(snap: true);
            return null;
        }

        private bool HarnessTowerCellBlocked(Vector2Int cell) =>
            _walls.Contains(cell) || _npcCells.Contains(cell) || _creatures.Exists(creature => creature.Cell == cell) ||
            (UsesManagedTowerLayout && _towerFloorLayout != null && !_towerFloorLayout.IsWalkable(cell.x, cell.y));

        private void DrawHarnessCoordinates()
        {
            if (!_harnessCoordinates) return;
            var matrix = GUI.matrix;
            GUI.matrix = Matrix4x4.identity;
            var position = _player ? _player.transform.position : Vector3.zero;
            var text = _player
                ? $"{_area} floor {_floor}  cell ({_playerCell.x}, {_playerCell.y})  pos ({position.x:0.00}, {position.y:0.00}, {position.z:0.00})"
                : $"{_area} floor {_floor}  no player";
            _harnessCoordinatesStyle ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                alignment = TextAnchor.MiddleLeft,
                clipping = TextClipping.Overflow,
                padding = new RectOffset(0, 0, 0, 0),
                normal = { textColor = Color.white },
            };
            GUI.Box(new Rect(8f, 8f, 460f, 32f), GUIContent.none);
            GUI.Label(new Rect(16f, 8f, 448f, 32f), text, _harnessCoordinatesStyle);
            GUI.matrix = matrix;
        }
    }
}
#endif
