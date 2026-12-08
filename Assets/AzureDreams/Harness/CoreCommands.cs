#if AZDR_HARNESS
using System;
using System.Linq;
using AzureDreamsReimagined;
using Newtonsoft.Json.Linq;

namespace AzureDreams.Harness
{
    // The core harness commands: teleport, invulnerable, vulnerable, coordinates, freeze, resume and console.
    public static class CoreCommands
    {
        public static void Register()
        {
            DevHarness.Register("teleport", Teleport);
            DevHarness.Register("invulnerable", _ => SetInvulnerable(true));
            DevHarness.Register("vulnerable", _ => SetInvulnerable(false));
            DevHarness.Register("freeze", _ => SetFrozen(true));
            DevHarness.Register("resume", _ => SetFrozen(false));
            DevHarness.Register("coordinates", Coordinates);
            DevHarness.Register("console", Console);
        }

        public static JToken GameState()
        {
            var game = HarnessGameLocator.Provider();
            if (game == null) return JValue.CreateNull();
            var s = game.Snapshot();
            return new JObject
            {
                ["area"] = s.Area,
                ["floor"] = s.Floor,
                ["hp"] = new JObject { ["current"] = s.Hp, ["max"] = s.MaxHp },
                ["mp"] = new JObject { ["current"] = s.Mp, ["max"] = s.MaxMp },
                ["position"] = new JArray(s.X, s.Y, s.Z),
                ["cell"] = new JArray(s.CellX, s.CellY),
                ["invulnerable"] = s.Invulnerable,
                ["frozen"] = s.Frozen,
                ["coordinates"] = s.Coordinates,
            };
        }

        private static JObject Teleport(HarnessCommand command)
        {
            var hasCell = command.Args.ContainsKey("cell");
            var hasPosition = command.Args.ContainsKey("position");
            if (hasCell == hasPosition) throw new ArgumentException("teleport needs exactly one of cell [x, y] (tower) or position [x, z] (town)");
            var game = HarnessGameLocator.Require();
            if (hasCell)
            {
                var cell = Numbers(command.Args["cell"], "cell", integersOnly: true);
                var error = game.TeleportCell((int)cell[0], (int)cell[1]);
                if (error != null) throw new InvalidOperationException(error);
                return new JObject { ["teleported"] = true, ["cell"] = new JArray((int)cell[0], (int)cell[1]) };
            }

            var position = Numbers(command.Args["position"], "position", integersOnly: false);
            var failure = game.TeleportPosition((float)position[0], (float)position[1]);
            if (failure != null) throw new InvalidOperationException(failure);
            return new JObject { ["teleported"] = true, ["position"] = new JArray((float)position[0], (float)position[1]) };
        }

        private static JObject SetInvulnerable(bool on)
        {
            var game = HarnessGameLocator.Require();
            game.SetInvulnerable(on);
            return new JObject { ["invulnerable"] = game.Snapshot().Invulnerable };
        }

        private static JObject SetFrozen(bool on)
        {
            var game = HarnessGameLocator.Require();
            game.SetFrozen(on);
            return new JObject { ["frozen"] = game.Snapshot().Frozen };
        }

        private static JObject Coordinates(HarnessCommand command)
        {
            var game = HarnessGameLocator.Require();
            var on = command.Args["on"];
            if (on == null) game.SetCoordinates(!game.Snapshot().Coordinates);
            else if (on.Type == JTokenType.Boolean) game.SetCoordinates(on.Value<bool>());
            else throw new ArgumentException("coordinates: \"on\" must be a boolean");
            return new JObject { ["coordinates"] = game.Snapshot().Coordinates };
        }

        private static JObject Console(HarnessCommand command)
        {
            var line = command.Args["line"];
            if (line == null || line.Type != JTokenType.String) throw new ArgumentException("console needs a string \"line\"");
            return new JObject { ["lines"] = new JArray(HarnessConsole.Run(line.Value<string>()).Cast<object>().ToArray()) };
        }

        private static double[] Numbers(JToken token, string name, bool integersOnly)
        {
            var allowed = integersOnly ? new[] { JTokenType.Integer } : new[] { JTokenType.Integer, JTokenType.Float };
            if (!(token is JArray array) || array.Count != 2 || array.Any(item => !allowed.Contains(item.Type)))
                throw new ArgumentException($"teleport: \"{name}\" must be an array of two {(integersOnly ? "integers" : "numbers")}");
            return array.Select(item => item.Value<double>()).ToArray();
        }
    }
}
#endif
