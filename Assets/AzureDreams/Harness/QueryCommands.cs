#if AZDR_HARNESS
using System;
using AzureDreamsReimagined;
using Newtonsoft.Json.Linq;

namespace AzureDreams.Harness
{
    // Read-only lookups of the game's own data (item_info, monster_info, floor_info); the walkthrough oracle diffs against these.
    public static class QueryCommands
    {
        private const int MaxLevel = 99;

        public static void Register()
        {
            DevHarness.Register("item_info", ItemInfo);
            DevHarness.Register("monster_info", MonsterInfo);
            DevHarness.Register("floor_info", FloorInfo);
        }

        private static JObject ItemInfo(HarnessCommand command)
        {
            var name = HarnessArgs.RequiredString(command, "item");
            HarnessArgs.Refuse(HarnessGameLocator.Require().ItemInfo(name, out var info));
            return new JObject
            {
                ["item"] = info.Name,
                ["kind"] = info.Kind,
                ["id"] = info.Id,
                ["power"] = info.Power.HasValue ? new JValue(info.Power.Value) : JValue.CreateNull(),
                ["resale"] = info.Resale,
            };
        }

        private static JObject MonsterInfo(HarnessCommand command)
        {
            var species = HarnessArgs.RequiredString(command, "species");
            var level = HarnessArgs.OptionalInt(command, "level") ?? 1;
            HarnessArgs.Refuse(HarnessRules.CheckRange("level", level, 1, MaxLevel));
            HarnessArgs.Refuse(HarnessGameLocator.Require().MonsterInfo(species, level, out var info));
            return new JObject
            {
                ["species"] = info.Species,
                ["level"] = info.Level,
                ["hp"] = info.Hp,
                ["mp"] = info.Mp,
                ["atk"] = info.Atk,
                ["def"] = info.Def,
                ["luck"] = info.Luck,
            };
        }

        private static JObject FloorInfo(HarnessCommand command)
        {
            var floor = HarnessArgs.RequiredInt(command, "floor");
            if (floor < 1) throw new ArgumentException("floor must be 1 or higher");
            HarnessArgs.Refuse(HarnessGameLocator.Require().FloorInfo(floor, out var species));
            return new JObject { ["floor"] = floor, ["species"] = new JArray(species) };
        }
    }
}
#endif
