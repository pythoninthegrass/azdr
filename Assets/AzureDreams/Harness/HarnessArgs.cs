#if AZDR_HARNESS
using System;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace AzureDreams.Harness
{
    // Argument parsing shared by the command handlers; every failure is an ArgumentException that becomes ok:false.
    internal static class HarnessArgs
    {
        // Turns a game's refusal string (null means success) into the exception that becomes ok:false.
        public static void Refuse(string error)
        {
            if (error != null) throw new InvalidOperationException(error);
        }

        public static int RequiredInt(HarnessCommand command, string name) =>
            OptionalInt(command, name) ?? throw new ArgumentException($"{command.Name} needs an integer \"{name}\"");

        public static int? OptionalInt(HarnessCommand command, string name)
        {
            var token = command.Args[name];
            if (token == null) return null;
            if (token.Type != JTokenType.Integer) throw new ArgumentException($"{command.Name}: \"{name}\" must be an integer");
            return token.Value<int>();
        }

        public static string RequiredString(HarnessCommand command, string name)
        {
            var token = command.Args[name];
            if (token == null || token.Type != JTokenType.String || string.IsNullOrWhiteSpace(token.Value<string>()))
                throw new ArgumentException($"{command.Name} needs a non-empty string \"{name}\"");
            return token.Value<string>();
        }

        public static bool OptionalBool(HarnessCommand command, string name)
        {
            var token = command.Args[name];
            if (token == null) return false;
            if (token.Type != JTokenType.Boolean) throw new ArgumentException($"{command.Name}: \"{name}\" must be a boolean");
            return token.Value<bool>();
        }

        public static double[] Numbers(JToken token, string command, string name, bool integersOnly)
        {
            var allowed = integersOnly ? new[] { JTokenType.Integer } : new[] { JTokenType.Integer, JTokenType.Float };
            if (!(token is JArray array) || array.Count != 2 || array.Any(item => !allowed.Contains(item.Type)))
                throw new ArgumentException($"{command}: \"{name}\" must be an array of two {(integersOnly ? "integers" : "numbers")}");
            return array.Select(item => item.Value<double>()).ToArray();
        }
    }
}
#endif
