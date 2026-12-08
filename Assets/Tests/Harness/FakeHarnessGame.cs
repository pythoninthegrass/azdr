#if AZDR_HARNESS
using AzureDreamsReimagined;

namespace AzureDreams.Harness.Tests
{
    // Records every call a handler makes; set an *Error field to make that call refuse.
    internal sealed class FakeHarnessGame : IHarnessGame
    {
        public bool Invulnerable, Frozen, Coordinates;
        public string CellError, PositionError, FloorError, HpError, MpError, GiveError, TakeError, SpawnError, KillError, SeedError, ItemInfoError, MonsterInfoError, FloorInfoError;
        public (int x, int y)? LastCell;
        public (float x, float z)? LastPosition;
        public int? LastFloor, LastHp, LastMp, LastSeed;
        public (string name, int amount)? LastGive, LastTake;
        public (string species, int level, (int x, int y)? near)? LastSpawn;
        public bool? LastKillAll;
        public int KilledCount = 1;
        public string[] FloorSpecies = { "NOISE", "TROLL" };
        public (string species, int level)? LastMonsterInfo;
        public string LastItemInfo;
        public int? LastFloorInfo;
        public bool ItemHasPower = true;

        public HarnessGameState Snapshot() => new HarnessGameState
        {
            Area = "Tower", Floor = LastFloor ?? 7, Hp = LastHp ?? 21, MaxHp = 30, Mp = LastMp ?? 4, MaxMp = 9,
            X = 3f, Y = 0.5f, Z = 5f, CellX = 3, CellY = 5,
            Invulnerable = Invulnerable, Frozen = Frozen, Coordinates = Coordinates,
        };

        public void SetInvulnerable(bool on) => Invulnerable = on;

        public void SetFrozen(bool on) => Frozen = on;

        public void SetCoordinates(bool on) => Coordinates = on;

        public string TeleportCell(int x, int y)
        {
            LastCell = (x, y);
            return CellError;
        }

        public string TeleportPosition(float x, float z)
        {
            LastPosition = (x, z);
            return PositionError;
        }

        public string SetFloor(int floor)
        {
            if (FloorError != null) return FloorError;
            LastFloor = floor;
            return null;
        }

        public string SetHp(int value)
        {
            if (HpError != null) return HpError;
            LastHp = value;
            return null;
        }

        public string SetMp(int value)
        {
            if (MpError != null) return MpError;
            LastMp = value;
            return null;
        }

        public string GiveItem(string name, int amount, out string item)
        {
            LastGive = (name, amount);
            item = name.ToUpperInvariant();
            return GiveError;
        }

        public string TakeItem(string name, int amount, out string item)
        {
            LastTake = (name, amount);
            item = name.ToUpperInvariant();
            return TakeError;
        }

        public string SpawnMonster(string species, int level, (int x, int y)? near, out string spawned, out int cellX, out int cellY)
        {
            LastSpawn = (species, level, near);
            spawned = species.ToUpperInvariant();
            cellX = near?.x ?? 6;
            cellY = near?.y ?? 6;
            return SpawnError;
        }

        public string KillEnemies(bool all, out int killed)
        {
            LastKillAll = all;
            killed = KilledCount;
            return KillError;
        }

        public string SetSeed(int seed)
        {
            if (SeedError != null) return SeedError;
            LastSeed = seed;
            return null;
        }

        public string ItemInfo(string name, out HarnessItemInfo info)
        {
            LastItemInfo = name;
            info = new HarnessItemInfo { Name = name.ToUpperInvariant(), Kind = 15, Id = 2, Power = ItemHasPower ? 3 : (int?)null, Resale = 150 };
            return ItemInfoError;
        }

        public string MonsterInfo(string species, int level, out HarnessMonsterInfo info)
        {
            LastMonsterInfo = (species, level);
            info = new HarnessMonsterInfo { Species = species.ToUpperInvariant(), Level = level, Hp = 12, Mp = 100, Atk = 6, Def = 6, Luck = 32 };
            return MonsterInfoError;
        }

        public string FloorInfo(int floor, out string[] species)
        {
            LastFloorInfo = floor;
            species = FloorSpecies;
            return FloorInfoError;
        }
    }
}
#endif
