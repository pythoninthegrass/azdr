#if AZDR_HARNESS
using AzureDreamsReimagined;

namespace AzureDreams.Harness.Tests
{
    // Records every call a handler makes; set an *Error field to make that call refuse.
    internal sealed class FakeHarnessGame : IHarnessGame
    {
        public bool Invulnerable, Frozen, Coordinates;
        public string CellError, PositionError, FloorError, HpError, MpError, GiveError, TakeError, SpawnError, FamiliarError, KillError, StepError, AttackError, LevelUpError, SeedError, StartError, EnterError, InteriorError, HoldError, ProgressError, GoodsError, ItemInfoError, MonsterInfoError, FloorInfoError, TrapListError, TrapInfoError, FusionTraitError, BuildingListError, BuildingInfoError, StairsError, PlaceTrapError, MonsterMpError, PlayCueError, StopAudioError;
        public (int x, int y)? LastCell;
        public (float x, float z)? LastPosition;
        public int? LastFloor, LastHp, LastMp, LastSeed;
        public int StartCalls, EnterCalls, StopAudioCalls;
        public bool? LastEnterGenerated;
        public (string kind, string cue)? LastPlayCue;
        public string LastInterior, LastHold, LastGoods;
        public string InteriorId;
        public (int? day, int? highestFloor)? LastProgress;
        public (string name, int amount)? LastGive, LastTake;
        public (string species, int level, (int x, int y)? near)? LastSpawn;
        public (int x, int y)? LastManoevaFlags14Cell;
        public (int x, int y, int mp)? LastMonsterMp;
        public (string species, int level)? LastFamiliar;
        public (string trap, (int x, int y)? cell, bool armed)? LastPlaceTrap;
        public bool? LastKillAll;
        public int KilledCount = 1;
        public (int dx, int dy)? LastStep, LastAttack;
        public HarnessStepResult StepResult = new HarnessStepResult { FromX = 4, FromY = 6, ToX = 5, ToY = 7, Diagonal = true };
        public HarnessAttackResult AttackResult = new HarnessAttackResult { TargetX = 5, TargetY = 7, Diagonal = true, SideBlocked = true };
        public (string who, int delta)? LastLevelUp;
        public HarnessLevelResult LevelUpResult = new HarnessLevelResult { Who = "koh", OldLevel = 1, NewLevel = 2, OldMaxHp = 16, NewMaxHp = 18, PopupShown = true };
        public string[] FloorSpecies = { "NOISE", "TROLL" };
        public (string species, int level)? LastMonsterInfo;
        public string LastItemInfo;
        public int? LastFloorInfo;
        public bool ItemHasPower = true;
        public string LastTrapInfo, LastFusionTrait, LastBuildingInfo;
        public bool TrapListCalled, BuildingListCalled;
        public HarnessTrapInfo[] Traps =
        {
            new HarnessTrapInfo { Name = "Bomb", Effect = "Bomb", Index = 7 },
            new HarnessTrapInfo { Name = "Go down", Effect = "GoDown", Index = 17 },
        };
        public HarnessBuildingInfo[] Buildings =
        {
            new HarnessBuildingInfo { Id = "temple", Name = "Renovate the temple", Price = 4000 },
            new HarnessBuildingInfo { Id = "arcade", Name = "Build the amusement center", Price = 3000 },
        };

        public HarnessGameState Snapshot() => new HarnessGameState
        {
            Area = "Tower", Floor = LastFloor ?? 7, Hp = LastHp ?? 21, MaxHp = 30, Mp = LastMp ?? 4, MaxMp = 9,
            X = 3f, Y = 0.5f, Z = 5f, CellX = 3, CellY = 5,
            Invulnerable = Invulnerable, Frozen = Frozen, Coordinates = Coordinates,
            Interior = InteriorId,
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

        public string SetManoevaFlags14Bit(int x, int y, out int before, out int after)
        {
            LastManoevaFlags14Cell = (x, y);
            before = 0x4001;
            after = 0x20004001;
            return null;
        }

        public string SetMonsterMp(int x, int y, int mp, out int before, out int after)
        {
            LastMonsterMp = (x, y, mp);
            before = 32;
            after = mp;
            return MonsterMpError;
        }

        public string PlaceTrap(string name, (int x, int y)? cell, bool armed, out string placed, out int cellX, out int cellY)
        {
            LastPlaceTrap = (name, cell, armed);
            placed = name.ToUpperInvariant();
            cellX = cell?.x ?? 6;
            cellY = cell?.y ?? 6;
            return PlaceTrapError;
        }

        public string JoinFamiliar(string species, int level, out string joined)
        {
            LastFamiliar = (species, level);
            joined = species.ToUpperInvariant();
            return FamiliarError;
        }

        public string StairsCell(out int x, out int y)
        {
            x = 14;
            y = 22;
            return StairsError;
        }

        public string KillEnemies(bool all, out int killed)
        {
            LastKillAll = all;
            killed = KilledCount;
            return KillError;
        }

        public string TowerStep(int dx, int dy, out HarnessStepResult result)
        {
            LastStep = (dx, dy);
            result = StepResult;
            return StepError;
        }

        public string TowerAttack(int dx, int dy, out HarnessAttackResult result)
        {
            LastAttack = (dx, dy);
            result = AttackResult;
            return AttackError;
        }

        public string LevelUp(string who, int delta, out HarnessLevelResult result)
        {
            LastLevelUp = (who, delta);
            result = LevelUpResult;
            return LevelUpError;
        }

        public string StartGame()
        {
            if (StartError != null) return StartError;
            StartCalls++;
            return null;
        }

        public string EnterTowerRun(bool generated)
        {
            if (EnterError != null) return EnterError;
            EnterCalls++;
            LastEnterGenerated = generated;
            return null;
        }

        public string LeaveError;
        public int LeaveCalls;

        public string LeaveTower()
        {
            if (LeaveError != null) return LeaveError;
            LeaveCalls++;
            return null;
        }

        public string EnterInterior(string id, out string interior)
        {
            interior = id;
            if (InteriorError != null) return InteriorError;
            LastInterior = id;
            return null;
        }

        public string SetTownProgress(int? day, int? highestFloor)
        {
            if (ProgressError != null) return ProgressError;
            LastProgress = (day, highestFloor);
            return null;
        }

        public string OwnGoods(string name, out string owned)
        {
            owned = name.ToLowerInvariant();
            if (GoodsError != null) return GoodsError;
            LastGoods = name;
            return null;
        }

        public string StopAudio()
        {
            if (StopAudioError != null) return StopAudioError;
            StopAudioCalls++;
            return null;
        }

        public string PlayCue(string kind, string cue)
        {
            if (PlayCueError != null) return PlayCueError;
            LastPlayCue = (kind, cue);
            return null;
        }

        public string HoldItem(string name, out string item)
        {
            item = name.ToUpperInvariant();
            if (HoldError != null) return HoldError;
            LastHold = name;
            return null;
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

        public string TrapList(out HarnessTrapInfo[] traps)
        {
            TrapListCalled = true;
            traps = Traps;
            return TrapListError;
        }

        public string TrapInfo(string name, out HarnessTrapInfo info)
        {
            LastTrapInfo = name;
            info = new HarnessTrapInfo { Name = name.ToUpperInvariant(), Effect = "Poison", Index = 2 };
            return TrapInfoError;
        }

        public string FusionTraitInfo(string species, out HarnessFusionTraitInfo info)
        {
            LastFusionTrait = species;
            info = new HarnessFusionTraitInfo
            {
                Species = species.ToUpperInvariant(), Mask = 9437184,
                Traits = new[] { "Unbrainwashable", "Survives fusion" }, Transferable = new[] { "Unbrainwashable" },
            };
            return FusionTraitError;
        }

        public string BuildingList(out HarnessBuildingInfo[] buildings)
        {
            BuildingListCalled = true;
            buildings = Buildings;
            return BuildingListError;
        }

        public string BuildingInfo(string name, out HarnessBuildingInfo info)
        {
            LastBuildingInfo = name;
            info = new HarnessBuildingInfo { Id = "temple", Name = "Renovate the temple", Price = 4000 };
            return BuildingInfoError;
        }
    }
}
#endif
