#if AZDR_HARNESS
using System;
using System.Collections.Generic;
using System.Linq;

namespace AzureDreams.Harness
{
    // Verb registry behind the `console` command: later slices add a verb here instead of new bridge plumbing.
    public static class HarnessConsole
    {
        private sealed class Verb
        {
            public string Help;
            public Func<string[], IReadOnlyList<string>> Run;
        }

        private static readonly Dictionary<string, Verb> Verbs = new Dictionary<string, Verb>(StringComparer.Ordinal);

        static HarnessConsole()
        {
            Register("help", "list the console verbs", _ => Verbs.OrderBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => $"{pair.Key} - {pair.Value.Help}").ToList());
            Register("state", "one-line summary of the game state", _ => new[] { Summary() });
        }

        public static void Register(string verb, string help, Func<string[], IReadOnlyList<string>> run)
        {
            if (Verbs.ContainsKey(verb)) throw new InvalidOperationException("console verb already registered: " + verb);
            Verbs[verb] = new Verb { Help = help, Run = run };
        }

        public static bool Unregister(string verb) => Verbs.Remove(verb);

        public static IReadOnlyList<string> Run(string line)
        {
            var words = (line ?? string.Empty).Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0) throw new InvalidOperationException("console line is empty; try \"help\"");
            if (!Verbs.TryGetValue(words[0], out var verb)) throw new InvalidOperationException("unknown console verb: " + words[0]);
            return verb.Run(words.Skip(1).ToArray());
        }

        private static string Summary()
        {
            var game = HarnessGameLocator.Provider();
            if (game == null) return "no game";
            var s = game.Snapshot();
            return $"area={s.Area} floor={s.Floor} hp={s.Hp}/{s.MaxHp} mp={s.Mp}/{s.MaxMp} cell=({s.CellX},{s.CellY}) pos=({s.X:0.00},{s.Y:0.00},{s.Z:0.00}) invulnerable={s.Invulnerable} frozen={s.Frozen} coordinates={s.Coordinates} interior={(string.IsNullOrEmpty(s.Interior) ? "none" : s.Interior)}";
        }
    }
}
#endif
