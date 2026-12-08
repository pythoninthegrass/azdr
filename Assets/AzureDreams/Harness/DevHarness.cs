#if AZDR_HARNESS
using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AzureDreams.Harness
{
    // Development-only command core: JSON in, JSON out, one handler per command name.
    // WebGL runs on a single thread, so a transport that calls Run from page script already runs on the main thread.
    public static class DevHarness
    {
        public const int Version = 1;

        private static readonly Dictionary<string, Func<HarnessCommand, JObject>> Handlers =
            new Dictionary<string, Func<HarnessCommand, JObject>>(StringComparer.Ordinal);

        static DevHarness()
        {
            Register("ping", _ => new JObject { ["pong"] = true });
            Register("state", _ => StateSnapshot());
            CoreCommands.Register();
        }

        public static void Register(string name, Func<HarnessCommand, JObject> handler)
        {
            if (Handlers.ContainsKey(name))
            {
                throw new InvalidOperationException("harness command already registered: " + name);
            }

            Handlers[name] = handler;
        }

        public static bool Unregister(string name) => Handlers.Remove(name);

        // Never throws: every failure comes back as an ok:false result.
        public static string Run(string json)
        {
            if (!HarnessCommand.TryParse(json, out var command, out var error))
            {
                return HarnessResult.Failure(null, error).ToJson();
            }

            return Run(command).ToJson();
        }

        public static HarnessResult Run(HarnessCommand command)
        {
            if (!Handlers.TryGetValue(command.Name, out var handler))
            {
                return HarnessResult.Failure(command.Name, "unknown harness command: " + command.Name);
            }

            return HarnessRunner.Run(command, handler);
        }

        private static JObject StateSnapshot() => new JObject
        {
            ["harnessVersion"] = Version,
            ["scene"] = SceneManager.GetActiveScene().name,
            ["game"] = CoreCommands.GameState(),
            ["build"] = new JObject
            {
                ["appVersion"] = Application.version,
                ["unityVersion"] = Application.unityVersion,
                ["platform"] = Application.platform.ToString(),
                ["debug"] = Debug.isDebugBuild,
            },
        };
    }
}
#endif
