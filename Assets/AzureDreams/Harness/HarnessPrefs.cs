#if AZDR_HARNESS
using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace AzureDreams.Harness
{
    // Dev-only PlayerPrefs seeding from the page URL (?pref=ad_key%3Dvalue) before the first scene loads, plus the pref read-back command; only ad_ keys are accepted.
    public static class HarnessPrefs
    {
        public const string QueryParam = "pref";
        public const string KeyPrefix = "ad_";

        // Swapped by tests so they never touch the real PlayerPrefs.
        public static Func<string, string> Get = key => PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : null;

        public static void Register() => DevHarness.Register("pref", Pref);

        public static IReadOnlyList<KeyValuePair<string, string>> ParseSeeds(string url)
        {
            var seeds = new List<KeyValuePair<string, string>>();
            if (string.IsNullOrEmpty(url)) return seeds;
            var query = url;
            var fragment = query.IndexOf('#');
            if (fragment >= 0) query = query.Substring(0, fragment);
            var start = query.IndexOf('?');
            if (start < 0) return seeds;
            foreach (var pair in query.Substring(start + 1).Split('&'))
            {
                var split = pair.IndexOf('=');
                if (split < 0 || Decode(pair.Substring(0, split)) != QueryParam) continue;
                var entry = Decode(pair.Substring(split + 1));
                var equals = entry.IndexOf('=');
                if (equals <= KeyPrefix.Length || !entry.StartsWith(KeyPrefix, StringComparison.Ordinal)) continue;
                seeds.Add(new KeyValuePair<string, string>(entry.Substring(0, equals), entry.Substring(equals + 1)));
            }

            return seeds;
        }

        public static int ApplySeeds(string url, Action<string, string> set)
        {
            var seeds = ParseSeeds(url);
            foreach (var seed in seeds) set(seed.Key, seed.Value);
            return seeds.Count;
        }

        private static string Decode(string text) => Uri.UnescapeDataString(text.Replace('+', ' '));

        private static JObject Pref(HarnessCommand command)
        {
            var key = HarnessArgs.RequiredString(command, "key");
            if (!key.StartsWith(KeyPrefix, StringComparison.Ordinal)) throw new ArgumentException($"pref: \"key\" must start with \"{KeyPrefix}\"");
            var value = Get(key);
            return new JObject { ["key"] = key, ["value"] = value == null ? JValue.CreateNull() : value };
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void SeedFromPageUrl()
        {
            var count = ApplySeeds(Application.absoluteURL, PlayerPrefs.SetString);
            if (count == 0) return;
            PlayerPrefs.Save();
            Debug.Log($"[harness] seeded {count} PlayerPrefs key(s) from the page URL");
        }
#endif
    }
}
#endif
