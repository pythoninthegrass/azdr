#if AZDR_HARNESS
using System;
using AzureDreamsReimagined;
using Newtonsoft.Json.Linq;

namespace AzureDreams.Harness
{
    // The tower commands: floor, hp, mp, give, take, spawn, place_trap, kill, stairs, seed, new_game and enter_tower; the game refuses them outside a tower run.
    public static class TowerCommands
    {
        private const int MaxAmount = 20;
        private const int MaxLevel = 99;
        private const int MaxStoryDay = 99;
        private const int MaxTowerFloor = 40;

        public static void Register()
        {
            DevHarness.Register("floor", Floor);
            DevHarness.Register("hp", command => SetVital(command, "hp", 1, s => s.Hp, s => s.MaxHp, (game, value) => game.SetHp(value)));
            DevHarness.Register("mp", command => SetVital(command, "mp", 0, s => s.Mp, s => s.MaxMp, (game, value) => game.SetMp(value)));
            DevHarness.Register("give", command => Item(command, (IHarnessGame game, string name, int amount, out string item) => game.GiveItem(name, amount, out item)));
            DevHarness.Register("take", command => Item(command, (IHarnessGame game, string name, int amount, out string item) => game.TakeItem(name, amount, out item)));
            DevHarness.Register("spawn", Spawn);
            DevHarness.Register("set_manoeva_flags14_bit", SetManoevaFlags14Bit);
            DevHarness.Register("set_monster_mp", SetMonsterMp);
            DevHarness.Register("place_trap", PlaceTrap);
            DevHarness.Register("familiar", Familiar);
            DevHarness.Register("kill", Kill);
            DevHarness.Register("step", Step);
            DevHarness.Register("attack", Attack);
            DevHarness.Register("levelup", LevelUp);
            DevHarness.Register("stairs", Stairs);
            DevHarness.Register("seed", Seed);
            DevHarness.Register("key", Key);
            DevHarness.Register("art", Art);
            DevHarness.Register("play_cue", PlayCue);
            DevHarness.Register("stop_audio", StopAudio);
            DevHarness.Register("new_game", _ => Start(game => game.StartGame(), "area becomes Town"));
            DevHarness.Register("enter_interior", EnterInterior);
            DevHarness.Register("hold", Hold);
            DevHarness.Register("town_progress", TownProgress);
            DevHarness.Register("own_goods", OwnGoods);
            DevHarness.Register("enter_tower", command => Start(game => game.EnterTowerRun(HarnessArgs.OptionalBool(command, "generated")), "area becomes Tower"));
            DevHarness.Register("leave_tower", _ => Start(game => game.LeaveTower(), "game.area becomes Town"));
        }

        private delegate string ItemCall(IHarnessGame game, string name, int amount, out string item);

        private static JObject Floor(HarnessCommand command)
        {
            var floor = HarnessArgs.RequiredInt(command, "floor");
            if (floor < 1) throw new ArgumentException("floor must be 1 or higher");
            var game = HarnessGameLocator.Require();
            var before = game.Snapshot().Floor;
            HarnessArgs.Refuse(game.SetFloor(floor));
            return new JObject { ["before"] = before, ["after"] = game.Snapshot().Floor };
        }

        private static JObject SetVital(HarnessCommand command, string name, int min, Func<HarnessGameState, int> current, Func<HarnessGameState, int> max, Func<IHarnessGame, int, string> apply)
        {
            var value = HarnessArgs.RequiredInt(command, "value");
            var game = HarnessGameLocator.Require();
            var before = game.Snapshot();
            HarnessArgs.Refuse(HarnessRules.CheckRange(name, value, min, max(before)));
            HarnessArgs.Refuse(apply(game, value));
            return new JObject { ["before"] = current(before), ["after"] = current(game.Snapshot()), ["max"] = max(before) };
        }

        private static JObject Item(HarnessCommand command, ItemCall call)
        {
            var name = HarnessArgs.RequiredString(command, "item");
            var amount = HarnessArgs.OptionalInt(command, "amount") ?? 1;
            HarnessArgs.Refuse(HarnessRules.CheckRange("amount", amount, 1, MaxAmount));
            HarnessArgs.Refuse(call(HarnessGameLocator.Require(), name, amount, out var item));
            return new JObject { ["item"] = item, ["amount"] = amount };
        }

        private static JObject Spawn(HarnessCommand command)
        {
            var species = HarnessArgs.RequiredString(command, "species");
            var level = HarnessArgs.OptionalInt(command, "level") ?? 1;
            HarnessArgs.Refuse(HarnessRules.CheckRange("level", level, 1, MaxLevel));
            (int x, int y)? near = null;
            if (command.Args["cell"] != null)
            {
                var cell = HarnessArgs.Numbers(command.Args["cell"], command.Name, "cell", integersOnly: true);
                near = ((int)cell[0], (int)cell[1]);
            }

            HarnessArgs.Refuse(HarnessGameLocator.Require().SpawnMonster(species, level, near, out var spawned, out var cellX, out var cellY));
            return new JObject { ["species"] = spawned, ["level"] = level, ["cell"] = new JArray(cellX, cellY) };
        }

        private static JObject SetManoevaFlags14Bit(HarnessCommand command)
        {
            var cell = HarnessArgs.Numbers(command.Args["cell"], command.Name, "cell", integersOnly: true);
            int x = checked((int)cell[0]);
            int y = checked((int)cell[1]);
            HarnessArgs.Refuse(HarnessGameLocator.Require().SetManoevaFlags14Bit(x, y, out var before, out var after));
            return new JObject { ["cell"] = new JArray(x, y), ["flags14Before"] = before, ["flags14After"] = after };
        }

        private static JObject SetMonsterMp(HarnessCommand command)
        {
            var cell = HarnessArgs.Numbers(command.Args["cell"], command.Name, "cell", integersOnly: true);
            int x = checked((int)cell[0]);
            int y = checked((int)cell[1]);
            int mp = HarnessArgs.RequiredInt(command, "mp");
            HarnessArgs.Refuse(HarnessGameLocator.Require().SetMonsterMp(x, y, mp, out var before, out var after));
            return new JObject { ["cell"] = new JArray(x, y), ["mpBefore"] = before, ["mpAfter"] = after };
        }

        private static JObject PlaceTrap(HarnessCommand command)
        {
            var trap = HarnessArgs.RequiredString(command, "trap");
            var armed = command.Args["armed"] == null || HarnessArgs.OptionalBool(command, "armed");
            (int x, int y)? at = null;
            if (command.Args["cell"] != null)
            {
                var cell = HarnessArgs.Numbers(command.Args["cell"], command.Name, "cell", integersOnly: true);
                at = ((int)cell[0], (int)cell[1]);
            }

            HarnessArgs.Refuse(HarnessGameLocator.Require().PlaceTrap(trap, at, armed, out var placed, out var cellX, out var cellY));
            return new JObject { ["trap"] = placed, ["armed"] = armed, ["cell"] = new JArray(cellX, cellY) };
        }

        private static JObject Familiar(HarnessCommand command)
        {
            var species = HarnessArgs.RequiredString(command, "species");
            var level = HarnessArgs.OptionalInt(command, "level") ?? 1;
            HarnessArgs.Refuse(HarnessRules.CheckRange("level", level, 1, MaxLevel));
            HarnessArgs.Refuse(HarnessGameLocator.Require().JoinFamiliar(species, level, out var joined));
            return new JObject { ["species"] = joined, ["level"] = level };
        }

        private static JObject Kill(HarnessCommand command)
        {
            var all = HarnessArgs.OptionalBool(command, "all");
            HarnessArgs.Refuse(HarnessGameLocator.Require().KillEnemies(all, out var killed));
            return new JObject { ["killed"] = killed };
        }

        // Drives one real tower action so a run can exercise any of the eight directions and observe the retail diagonal side-height gate.
        private static JObject Step(HarnessCommand command)
        {
            ResolveStep(command, out var dx, out var dy);
            HarnessArgs.Refuse(HarnessGameLocator.Require().TowerStep(dx, dy, out var step));
            return new JObject
            {
                ["dir"] = new JArray(dx, dy),
                ["from"] = new JArray(step.FromX, step.FromY),
                ["to"] = new JArray(step.ToX, step.ToY),
                ["diagonal"] = step.Diagonal,
                ["sideBlocked"] = step.SideBlocked,
                ["canStep"] = step.CanStep,
                ["moved"] = step.Moved
            };
        }

        private static JObject Attack(HarnessCommand command)
        {
            ResolveStep(command, out var dx, out var dy);
            HarnessArgs.Refuse(HarnessGameLocator.Require().TowerAttack(dx, dy, out var strike));
            return new JObject
            {
                ["dir"] = new JArray(dx, dy),
                ["target"] = new JArray(strike.TargetX, strike.TargetY),
                ["diagonal"] = strike.Diagonal,
                ["sideBlocked"] = strike.SideBlocked,
                ["creaturePresent"] = strike.CreaturePresent,
                ["targetFound"] = strike.TargetFound,
                ["consumed"] = strike.Consumed
            };
        }

        // Applies a real level change so a run can drive the level-up value popup (default Koh, +1 level).
        private static JObject LevelUp(HarnessCommand command)
        {
            var who = command.Args["who"]?.Value<string>() ?? "koh";
            var delta = HarnessArgs.OptionalInt(command, "delta") ?? 1;
            HarnessArgs.Refuse(HarnessGameLocator.Require().LevelUp(who, delta, out var r));
            return new JObject
            {
                ["who"] = r.Who,
                ["oldLevel"] = r.OldLevel,
                ["newLevel"] = r.NewLevel,
                ["oldMaxHp"] = r.OldMaxHp,
                ["newMaxHp"] = r.NewMaxHp,
                ["popupShown"] = r.PopupShown
            };
        }

        // Accepts dx/dy integers or a dir alias (up, down, left, right, ul, ur, dl, dr); +y is up. Diagonals exercise the side-height rule.
        private static void ResolveStep(HarnessCommand command, out int dx, out int dy)
        {
            var dir = command.Args["dir"];
            if (dir != null)
            {
                if (dir.Type != JTokenType.String) throw new ArgumentException($"{command.Name}: \"dir\" must be a string");
                switch (dir.Value<string>().Trim().ToLowerInvariant())
                {
                    case "up": dx = 0; dy = 1; return;
                    case "down": dx = 0; dy = -1; return;
                    case "left": dx = -1; dy = 0; return;
                    case "right": dx = 1; dy = 0; return;
                    case "ul": case "upleft": dx = -1; dy = 1; return;
                    case "ur": case "upright": dx = 1; dy = 1; return;
                    case "dl": case "downleft": dx = -1; dy = -1; return;
                    case "dr": case "downright": dx = 1; dy = -1; return;
                    default: throw new ArgumentException($"{command.Name}: unknown dir \"{dir}\"");
                }
            }

            var x = HarnessArgs.OptionalInt(command, "dx");
            var y = HarnessArgs.OptionalInt(command, "dy");
            if (!x.HasValue || !y.HasValue) throw new ArgumentException($"{command.Name} needs \"dir\" or both \"dx\" and \"dy\"");
            dx = x.Value;
            dy = y.Value;
        }

        private static JObject PlayCue(HarnessCommand command)
        {
            var kind = HarnessArgs.RequiredString(command, "kind");
            var cue = HarnessArgs.RequiredString(command, "cue");
            HarnessArgs.Refuse(HarnessGameLocator.Require().PlayCue(kind, cue));
            return new JObject { ["kind"] = kind, ["cue"] = cue };
        }

        private static JObject StopAudio(HarnessCommand command)
        {
            HarnessArgs.Refuse(HarnessGameLocator.Require().StopAudio());
            return new JObject { ["stopped"] = true };
        }

        private static JObject Stairs(HarnessCommand command)
        {
            HarnessArgs.Refuse(HarnessGameLocator.Require().StairsCell(out var x, out var y));
            return new JObject { ["cell"] = new JArray(x, y) };
        }

        // Switches between Classic and Redesigned art for this session only; nothing is written to the saved preference.
        private static JObject Art(HarnessCommand command)
        {
            var name = HarnessArgs.RequiredString(command, "style");
            ArtStyle style;
            if (name.Equals("classic", StringComparison.OrdinalIgnoreCase)) style = ArtStyle.Classic;
            else if (name.Equals("reimagined", StringComparison.OrdinalIgnoreCase) || name.Equals("redesigned", StringComparison.OrdinalIgnoreCase)) style = ArtStyle.Reimagined;
            else throw new ArgumentException($"unknown art style \"{name}\" (classic or reimagined)");
            AssetMode.Select(style, save: false);
            return new JObject { ["style"] = AssetMode.Current.ToString() };
        }

        // Holds a keyboard key for `frames` frames (1..600) or `ms` milliseconds of unscaled time (1..30000), default 3 frames; a long hold expresses gestures such as hold-Q to skip.
        private static JObject Key(HarnessCommand command)
        {
            var name = HarnessArgs.RequiredString(command, "key");
            var framesArg = HarnessArgs.OptionalInt(command, "frames");
            var ms = HarnessArgs.OptionalInt(command, "ms");
            if (framesArg.HasValue && ms.HasValue) throw new ArgumentException("key takes frames or ms, not both");
            var frames = framesArg ?? 3;
            if (ms.HasValue) HarnessArgs.Refuse(HarnessRules.CheckRange("ms", ms.Value, 1, 30000));
            else HarnessArgs.Refuse(HarnessRules.CheckRange("frames", frames, 1, 600));
            HarnessArgs.Refuse(HarnessKeys.Resolve(name, out var key));
            HarnessArgs.Refuse(HarnessKeyDriver.Press(key, frames, ms ?? 0));
            var result = new JObject { ["key"] = key.ToString() };
            if (ms.HasValue) result["ms"] = ms.Value;
            else result["frames"] = frames;
            return result;
        }

        // These begin asynchronous work, so the reply says what to poll for instead of waiting for it.
        private static JObject Start(Func<IHarnessGame, string> call, string poll)
        {
            HarnessArgs.Refuse(call(HarnessGameLocator.Require()));
            return new JObject { ["requested"] = true, ["pollState"] = poll };
        }

        // Starts loading an interior scene from the town; the reply says what to poll for instead of waiting.
        private static JObject EnterInterior(HarnessCommand command)
        {
            var id = HarnessArgs.RequiredString(command, "id");
            HarnessArgs.Refuse(HarnessGameLocator.Require().EnterInterior(id, out var interior));
            return new JObject { ["requested"] = true, ["interior"] = interior, ["pollState"] = "the room has loaded once state reports game.interior equal to the returned interior; it keeps the previous value (null from the town) until then" };
        }

        // Sets the saved story day (0 is a fresh game; shops open from day 1) and the highest floor reached; re-enter the room to see characters react.
        private static JObject TownProgress(HarnessCommand command)
        {
            var day = HarnessArgs.OptionalInt(command, "day");
            var floor = HarnessArgs.OptionalInt(command, "highest_floor");
            if (!day.HasValue && !floor.HasValue) throw new ArgumentException("town_progress needs day and/or highest_floor");
            if (day.HasValue) HarnessArgs.Refuse(HarnessRules.CheckRange("day", day.Value, 0, MaxStoryDay));
            if (floor.HasValue) HarnessArgs.Refuse(HarnessRules.CheckRange("highest_floor", floor.Value, 0, MaxTowerFloor));
            HarnessArgs.Refuse(HarnessGameLocator.Require().SetTownProgress(day, floor));
            var result = new JObject();
            if (day.HasValue) result["day"] = day.Value;
            if (floor.HasValue) result["highest_floor"] = floor.Value;
            return result;
        }

        // Marks a general store item as bought (bed, table, plant ...) so Koh's home shows it for the examine text; re-enter the home to see it.
        private static JObject OwnGoods(HarnessCommand command)
        {
            var name = HarnessArgs.RequiredString(command, "goods");
            HarnessArgs.Refuse(HarnessGameLocator.Require().OwnGoods(name, out var owned));
            return new JObject { ["goods"] = owned };
        }

        // Puts a new item in Koh's hands in town, so talking to a heroine offers it as a gift.
        private static JObject Hold(HarnessCommand command)
        {
            var name = HarnessArgs.RequiredString(command, "item");
            HarnessArgs.Refuse(HarnessGameLocator.Require().HoldItem(name, out var item));
            return new JObject { ["item"] = item };
        }

        private static JObject Seed(HarnessCommand command)
        {
            var seed = HarnessArgs.RequiredInt(command, "seed");
            if (seed < 1) throw new ArgumentException("seed must be 1 or higher");
            HarnessArgs.Refuse(HarnessGameLocator.Require().SetSeed(seed));
            return new JObject { ["seed"] = seed, ["appliesTo"] = "the next floor built" };
        }
    }
}
#endif
