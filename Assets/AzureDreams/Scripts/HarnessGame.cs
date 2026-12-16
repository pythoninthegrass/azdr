#if AZDR_HARNESS
using System;
using System.Collections.Generic;
using System.Linq;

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

        // The tower-only calls below also return null on success or a readable refusal, and change nothing on a refusal.
        string SetFloor(int floor);

        string SetHp(int value);

        string SetMp(int value);

        string GiveItem(string name, int amount, out string item);

        string TakeItem(string name, int amount, out string item);

        string SpawnMonster(string species, int level, (int x, int y)? near, out string spawned, out int cellX, out int cellY);

        // Sets only raw Flags14 bit 0x20000000 on the hostile Manoeva at the exact cell, without taking a turn.
        string SetManoevaFlags14Bit(int x, int y, out int before, out int after);

        // Sets raw MpRaw on the living tower monster at the exact cell, without taking a turn; 0 makes
        // MonsterExhausted report it spent, which is how the wild U-Boat's mode-0 surface is staged.
        string SetMonsterMp(int x, int y, int mp, out int before, out int after);

        // Tower only. Puts a revealed trap of the named effect on an open floor cell (null: Koh's cell), armed or disarmed, replacing any trap there. placed is the resolved trap name.
        string PlaceTrap(string name, (int x, int y)? cell, bool armed, out string placed, out int cellX, out int cellY);

        // Tower only. Puts a freshly hatched familiar of the species (a monster-egg species, such as Blume or Viper) in the red collar slot beside Koh; the one it replaces goes to the bag.
        string JoinFamiliar(string species, int level, out string joined);

        string KillEnemies(bool all, out int killed);

        // Tower only. Attempts a Koh tower movement step in direction (dx,dy) (one of the eight, -1..1).
        // Reports the from/to cells, whether the diagonal side-height rule blocks it, whether the step
        // is passable, and whether Koh actually moved. Used to drive 8-directional movement in a run.
        string TowerStep(int dx, int dy, out HarnessStepResult result);

        // Tower only. Attempts a Koh front-tile attack in direction (dx,dy). Reports the target cell,
        // whether a creature was there, whether the diagonal side-height rule blocks finding it, and
        // whether the swing still consumed a turn (begin_front_tile_attack: the gate clears the target
        // but the action still runs).
        string TowerAttack(int dx, int dy, out HarnessAttackResult result);

        // Applies a real level change (retail raise_entity_level / lower_entity_level) so a run can drive
        // the level-up value popup; reports the before/after level, max HP, and whether the popup appeared.
        string LevelUp(string who, int delta, out HarnessLevelResult result);

        // Tower only. Reports the cell of the stairs elevator on the current floor without moving anyone.
        string StairsCell(out int x, out int y);

        string SetSeed(int seed);

        // Both start work that finishes on later frames (web packs load asynchronously); poll state for the new area.
        // StartGame leaves the title screen without the prologue; EnterTowerRun starts a run from the town with the starter Kewne in the party.
        string StartGame();

        // generated: false keeps the retail floor layouts (floor 40 then has the seal, egg and planted sword); true is the Kewne-meeting layout.
        string EnterTowerRun(bool generated);

        // Tower only. Ends a survived run through the game's normal town return.
        string LeaveTower();

        // Town only. EnterInterior starts loading the named interior scene (poll state for the new room); HoldItem puts a new item in Koh's hands, as picking one up off the ground does, so talking to a heroine offers it as a gift.
        string EnterInterior(string id, out string interior);

        string HoldItem(string name, out string item);

        // Town only. Sets the saved story day and/or the highest tower floor reached (the shop master's reputation); null leaves a value as it is. Re-enter the room for characters to react.
        string SetTownProgress(int? day, int? highestFloor);

        // Town only. Marks a general store item (such as bed or plant) as bought so Koh's home shows it; re-enter the home to see it. owned is the item's resolved id.
        string OwnGoods(string name, out string owned);

        // Read-only lookups of the game's own data; they work in town as well as the tower.
        string ItemInfo(string name, out HarnessItemInfo info);

        string MonsterInfo(string species, int level, out HarnessMonsterInfo info);

        string FloorInfo(int floor, out string[] species);

        string TrapList(out HarnessTrapInfo[] traps);

        string TrapInfo(string name, out HarnessTrapInfo info);

        string FusionTraitInfo(string species, out HarnessFusionTraitInfo info);

        string BuildingList(out HarnessBuildingInfo[] buildings);

        string BuildingInfo(string name, out HarnessBuildingInfo info);

        // Plays a cue through the game's own play method, bypassing the gameplay trigger; HarnessCueRules lists the accepted kinds and cues. Returns null on success or a readable refusal; a silent skip (volume 0, clip missing) shows only in the [audio] log.
        string PlayCue(string kind, string cue);

        // Stops everything audible: the area and level-up music, the prologue rain bed and every audio source the game started. Area music restarts on the next area change.
        string StopAudio();
    }

    public enum HarnessCueTarget { Retail, Trap, Prologue, ClipByName, Fusion, RainLoop, TowerDoor, BeldoVoice, LevelUp, AreaMusic }

    public readonly struct HarnessCue
    {
        public HarnessCue(HarnessCueTarget target, int number, string name)
        {
            Target = target;
            Number = number;
            Name = name;
        }

        public HarnessCueTarget Target { get; }

        // The hex id for Retail, Trap and Prologue cues and the voice number for BeldoVoice; 0 otherwise.
        public int Number { get; }

        // The cue as the [audio] log names it (hex ids upper case).
        public string Name { get; }
    }

    public static class HarnessCueRules
    {
        public const string Supported = "sfx: Fusion, RainLoop, TowerDoor, Trap<hex> (Trap817), Prologue<hex> (Prologue704), Theater<n> and Casino<n> (Theater701), a three digit retail id (601); voice: Voice1..Voice6; music: LevelUp or an area music cue";

        public static string Resolve(string kind, string cue, out HarnessCue resolved)
        {
            resolved = default;
            if (string.IsNullOrWhiteSpace(cue)) return "cue must not be empty";
            switch (kind?.ToLowerInvariant())
            {
                case AudioLog.Sfx: return ResolveSfx(cue, out resolved);
                case AudioLog.Voice: return ResolveVoice(cue, out resolved);
                case AudioLog.Music:
                    resolved = string.Equals(cue, "LevelUp", StringComparison.OrdinalIgnoreCase)
                        ? new HarnessCue(HarnessCueTarget.LevelUp, 0, "LevelUp")
                        : new HarnessCue(HarnessCueTarget.AreaMusic, 0, cue);
                    return null;
                default: return $"unknown kind \"{kind}\" (sfx, music or voice)";
            }
        }

        private static string ResolveSfx(string cue, out HarnessCue resolved)
        {
            resolved = default;
            foreach (var (name, target) in new[] { ("Fusion", HarnessCueTarget.Fusion), ("RainLoop", HarnessCueTarget.RainLoop), ("TowerDoor", HarnessCueTarget.TowerDoor) })
                if (string.Equals(cue, name, StringComparison.OrdinalIgnoreCase))
                {
                    resolved = new HarnessCue(target, 0, name);
                    return null;
                }

            if (TryHexSuffix(cue, "Trap", out var id)) resolved = new HarnessCue(HarnessCueTarget.Trap, id, $"{id:X3}");
            else if (TryHexSuffix(cue, "Prologue", out id)) resolved = new HarnessCue(HarnessCueTarget.Prologue, id, $"{id:X3}");
            else if (TryNumberSuffix(cue, "Theater", out var name) || TryNumberSuffix(cue, "Casino", out name)) resolved = new HarnessCue(HarnessCueTarget.ClipByName, 0, name);
            else if (cue.Length == 3 && int.TryParse(cue, System.Globalization.NumberStyles.AllowHexSpecifier, null, out id)) resolved = new HarnessCue(HarnessCueTarget.Retail, id, $"{id:X3}");
            else return $"unknown sfx cue \"{cue}\"; supported: {Supported}";
            return null;
        }

        private static string ResolveVoice(string cue, out HarnessCue resolved)
        {
            resolved = default;
            if (!cue.StartsWith("Voice", StringComparison.OrdinalIgnoreCase) || !int.TryParse(cue.Substring(5), out var number) || number < 1 || number > 6)
                return $"unknown voice cue \"{cue}\"; supported: Voice1..Voice6";
            resolved = new HarnessCue(HarnessCueTarget.BeldoVoice, number, "Voice" + number);
            return null;
        }

        // A prefix (any case) followed by exactly three hex digits.
        private static bool TryHexSuffix(string cue, string prefix, out int id)
        {
            id = 0;
            return cue.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && cue.Length == prefix.Length + 3
                && int.TryParse(cue.Substring(prefix.Length), System.Globalization.NumberStyles.AllowHexSpecifier, null, out id);
        }

        // A prefix (any case) followed by digits; name is the cue with the canonical prefix, the clip name the game loads.
        private static bool TryNumberSuffix(string cue, string prefix, out string name)
        {
            name = null;
            if (!cue.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) || cue.Length == prefix.Length) return false;
            var digits = cue.Substring(prefix.Length);
            if (!digits.All(char.IsDigit)) return false;
            name = prefix + digits;
            return true;
        }
    }

    public sealed class HarnessTrapInfo
    {
        public string Name, Effect;
        public int Index;
    }

    public sealed class HarnessFusionTraitInfo
    {
        public string Species;
        public int Mask;
        public string[] Traits, Transferable;
    }

    public sealed class HarnessBuildingInfo
    {
        public string Id, Name;
        public int Price;
    }

    public sealed class HarnessStepResult
    {
        public int FromX, FromY, ToX, ToY;
        public bool Diagonal, SideBlocked, CanStep, Moved;
    }

    public sealed class HarnessAttackResult
    {
        public int TargetX, TargetY;
        public bool Diagonal, SideBlocked, CreaturePresent, TargetFound, Consumed;
    }

    public sealed class HarnessLevelResult
    {
        public string Who;
        public int OldLevel, NewLevel, OldMaxHp, NewMaxHp;
        public bool PopupShown;
    }

    public sealed class HarnessItemInfo
    {
        public string Name;
        public int Kind, Id;
        public int? Power;
        public int Resale;
    }

    public sealed class HarnessMonsterInfo
    {
        public string Species;
        public int Level, Hp, Mp, Atk, Def, Luck;
    }

    public sealed class HarnessGameState
    {
        public string Area;
        public int Floor;
        public int Hp, MaxHp, Mp, MaxMp;
        public float X, Y, Z;
        public int CellX, CellY;
        public bool Invulnerable, Frozen, Coordinates;
        // The adopted interior scene id (for example Interior_14_monster_shop); empty outside an interior.
        public string Interior;
    }

    public static class HarnessRules
    {
        public static string CheckRange(string name, int value, int min, int max) =>
            value < min || value > max ? $"{name} must be {min}..{max} (got {value})" : null;

        // Exact match ignoring case wins; otherwise a prefix that matches exactly one name; anything else is refused.
        public static string ResolveName(string input, IReadOnlyList<string> names, out string match)
        {
            match = null;
            foreach (var name in names)
                if (string.Equals(name, input, StringComparison.OrdinalIgnoreCase))
                {
                    match = name;
                    return null;
                }

            var prefixed = names.Where(name => name.StartsWith(input, StringComparison.OrdinalIgnoreCase)).Distinct().ToList();
            if (prefixed.Count == 1)
            {
                match = prefixed[0];
                return null;
            }

            return prefixed.Count == 0
                ? $"unknown name \"{input}\""
                : $"ambiguous name \"{input}\": {string.Join(", ", prefixed.Take(8))}{(prefixed.Count > 8 ? ", ..." : string.Empty)}";
        }
    }

    public static class HarnessInteriorRules
    {
        // Exact id ignoring case, then a unique prefix, then a unique substring such as "monster_shop"; anything else is refused.
        public static string Resolve(string input, IReadOnlyList<string> ids, out string match)
        {
            match = null;
            foreach (var id in ids)
                if (string.Equals(id, input, StringComparison.OrdinalIgnoreCase))
                {
                    match = id;
                    return null;
                }

            var found = ids.Where(id => id.StartsWith(input, StringComparison.OrdinalIgnoreCase)).Distinct().ToList();
            if (found.Count == 0) found = ids.Where(id => id.IndexOf(input, StringComparison.OrdinalIgnoreCase) >= 0).Distinct().ToList();
            if (found.Count == 1)
            {
                match = found[0];
                return null;
            }

            return found.Count == 0
                ? $"unknown interior \"{input}\""
                : $"ambiguous interior \"{input}\": {string.Join(", ", found.Take(8))}{(found.Count > 8 ? ", ..." : string.Empty)}";
        }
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
