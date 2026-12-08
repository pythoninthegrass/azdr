#if AZDR_HARNESS
using System;

namespace AzureDreamsReimagined
{
    // What the dev harness may read and change in the running game; implemented by TowerGameController.Harness.cs.
    public interface IHarnessGame
    {
        HarnessGameState Snapshot();

        void SetInvulnerable(bool on);

        void SetFrozen(bool on);

        void SetCoordinates(bool on);

        // Each teleport returns null on success or a readable reason the target was refused.
        string TeleportCell(int x, int y);

        string TeleportPosition(float x, float z);
    }

    public sealed class HarnessGameState
    {
        public string Area;
        public int Floor;
        public int Hp, MaxHp, Mp, MaxMp;
        public float X, Y, Z;
        public int CellX, CellY;
        public bool Invulnerable, Frozen, Coordinates;
    }

    public static class HarnessTeleportRules
    {
        // The outer ring of a tower floor is wall, so valid cells run 1..size-2.
        public static string CheckTowerCell(int x, int y, int size, Func<int, int, bool> blocked)
        {
            if (x < 1 || y < 1 || x > size - 2 || y > size - 2)
                return $"cell ({x}, {y}) is out of bounds (valid 1..{size - 2})";
            return blocked(x, y) ? $"cell ({x}, {y}) is not walkable" : null;
        }
    }
}
#endif
