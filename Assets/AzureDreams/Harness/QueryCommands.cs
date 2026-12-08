#if AZDR_HARNESS
using System;
using System.Linq;
using AzureDreamsReimagined;
using Newtonsoft.Json.Linq;

namespace AzureDreams.Harness
{
    // Read-only lookups of the game's own data (item_info, monster_info, floor_info, trap_list/trap_info, fusion_trait_info, building_list/building_info); the walkthrough oracle diffs against these.
    public static class QueryCommands
    {
        private const int MaxLevel = 99;

        public static void Register()
        {
            DevHarness.Register("item_info", ItemInfo);
            DevHarness.Register("monster_info", MonsterInfo);
            DevHarness.Register("floor_info", FloorInfo);
            DevHarness.Register("trap_list", TrapList);
            DevHarness.Register("trap_info", TrapInfo);
            DevHarness.Register("fusion_trait_info", FusionTraitInfo);
            DevHarness.Register("building_list", BuildingList);
            DevHarness.Register("building_info", BuildingInfo);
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

        private static JObject TrapJson(HarnessTrapInfo trap) =>
            new JObject { ["trap"] = trap.Name, ["effect"] = trap.Effect, ["index"] = trap.Index };

        private static JObject TrapList(HarnessCommand command)
        {
            HarnessArgs.Refuse(HarnessGameLocator.Require().TrapList(out var traps));
            return new JObject { ["traps"] = new JArray(traps.Select(TrapJson)) };
        }

        private static JObject TrapInfo(HarnessCommand command)
        {
            var name = HarnessArgs.RequiredString(command, "trap");
            HarnessArgs.Refuse(HarnessGameLocator.Require().TrapInfo(name, out var info));
            return TrapJson(info);
        }

        private static JObject FusionTraitInfo(HarnessCommand command)
        {
            var species = HarnessArgs.RequiredString(command, "species");
            HarnessArgs.Refuse(HarnessGameLocator.Require().FusionTraitInfo(species, out var info));
            return new JObject
            {
                ["species"] = info.Species,
                ["mask"] = info.Mask,
                ["traits"] = new JArray(info.Traits),
                ["transferable"] = new JArray(info.Transferable),
            };
        }

        private static JObject BuildingJson(HarnessBuildingInfo building) =>
            new JObject { ["id"] = building.Id, ["name"] = building.Name, ["price"] = building.Price };

        private static JObject BuildingList(HarnessCommand command)
        {
            HarnessArgs.Refuse(HarnessGameLocator.Require().BuildingList(out var buildings));
            return new JObject { ["buildings"] = new JArray(buildings.Select(BuildingJson)) };
        }

        private static JObject BuildingInfo(HarnessCommand command)
        {
            var name = HarnessArgs.RequiredString(command, "building");
            HarnessArgs.Refuse(HarnessGameLocator.Require().BuildingInfo(name, out var info));
            return BuildingJson(info);
        }
    }
}
#endif
