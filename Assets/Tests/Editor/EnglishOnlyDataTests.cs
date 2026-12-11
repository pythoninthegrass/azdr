using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using AzureDreamsReimagined;
using NUnit.Framework;
using UnityEngine;

namespace AzureDreams.Reimagined.EditorTests
{
    // TASK-046.01: the Town JSON data carries US English only, and its readers load it without any Portuguese member.
    public sealed class EnglishOnlyDataTests
    {
        private const BindingFlags Any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

        public sealed class DataFile
        {
            public string Path;
            public Func<Type> Reader;
            public string[] Collections;
            public string EnglishHash;
            public override string ToString() => Path;
        }

        private static Type NestedOfController(string name) => typeof(TowerGameController).GetNestedType(name, Any);

        // Hashes come from docs/validation/TASK-046.01/english_hash.py run on the files as they were before the change.
        private static readonly DataFile[] Files =
        {
            new() { Path = "Town/Retail/unit_progression", Reader = () => NestedOfController("ProgressionCatalog"),
                Collections = new[] { "talents=25", "units=58" },
                EnglishHash = "c32132148978451f51f7de0eb7b249588d2dfe23171c03c1f72e27d84f81534a" },
            new() { Path = "Town/Retail/monster_shop", Reader = () => NestedOfController("MonsterShopData"),
                Collections = new[] { "hunters=15", "eggs=56" },
                EnglishHash = "b86a9818c702378ebce8a6b7d6926b8374e458cc8146a7d28de4877ce6847e69" },
            new() { Path = "Town/Retail/inventory_text",
                Reader = () => typeof(TowerGameController).Assembly.GetType("AzureDreamsReimagined.InventoryText").GetNestedType("Catalog", Any),
                Collections = new[] { "entries=129" },
                EnglishHash = "1c2c8eec5938a8319a4a2001a86a05f299f6f965058b44f60ef2103af5e35caa" },
            new() { Path = "Town/WeedyBook/pages", Reader = () => NestedOfController("MonsterBook"),
                Collections = new[] { "pages=50" },
                EnglishHash = "9b6d48dcea1fc66f2cd4f3c55ec2e71daf8b7157ae58635a9655fcbf712e713a" },
            new() { Path = "Town/GeneralStore/catalog", Reader = () => NestedOfController("GeneralStoreCatalog"),
                Collections = new[] { "entries=33" },
                EnglishHash = "116d82b7b1a6465f202b9e6c00d7b700674f2c8fc3c80f6c44be4757cf1927c4" },
            new() { Path = "Town/Interiors/catalog", Reader = () => NestedOfController("InteriorCatalog"),
                Collections = new[] { "entries=42" },
                EnglishHash = "308746c7d9d8ff142d6863103799787adae67384d66e370f1b0fef3ead8432e6" },
            new() { Path = "Town/Home/Goods/koh_goods", Reader = () => NestedOfController("KohGoodsData"),
                Collections = new[] { "items=31" },
                EnglishHash = "23a72af8d5f044c05fe5fabc987be5f8df96dea59c784588a6217296492abc9b" },
            new() { Path = "Town/Retail/restaurant_meals", Reader = () => NestedOfController("RestaurantDishCatalog"),
                Collections = new[] { "entries=15" },
                EnglishHash = "01bf5a94ae8516dc9e018cd56735b860438f4f19d6be0b01f152bac3eb431c49" },
            new() { Path = "Town/Retail/heroine-gifts", Reader = () => typeof(TownHeroineGifts.Catalog),
                Collections = new[] { "heroes=7", "responses=47" },
                EnglishHash = "d8aaba4f725411329234195d475c65cb0139650e5133bf785e4b3087d557a3b9" },
        };

        private static IEnumerable<TestCaseData> Cases()
        {
            foreach (var file in Files) yield return new TestCaseData(file);
        }

        private static string LoadText(DataFile file)
        {
            var asset = Resources.Load<TextAsset>(file.Path);
            Assert.That(asset, Is.Not.Null, file.Path + " must load through Resources.Load");
            return asset.text;
        }

        private static bool IsPortugueseName(string name) =>
            name == "pt" || name == "ptBr" || name == "portuguese" || name == "translationLanguage" || name.EndsWith("PtBr", StringComparison.Ordinal);

        [TestCaseSource(nameof(Cases))]
        public void DataFileHasNoPortugueseKeyOrText(DataFile file)
        {
            string text = LoadText(file);
            var keys = new List<string>();
            CollectKeys(new MiniJson(text).ParseValue(), keys);
            Assert.That(keys.FindAll(IsPortugueseName), Is.Empty, file.Path + " has Portuguese keys");
            Assert.That(text, Does.Not.Contain("ortugu"), file.Path);
            Assert.That(text, Does.Not.Contain("pt-BR"), file.Path);
        }

        [TestCaseSource(nameof(Cases))]
        public void DataFileEnglishStringsMatchTheBaseline(DataFile file)
        {
            var lines = new List<string>();
            WalkEnglish(new MiniJson(LoadText(file)).ParseValue(), "", 0, lines);
            using var sha = SHA256.Create();
            string hash = BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(string.Join("\n", lines)))).Replace("-", "").ToLowerInvariant();
            Assert.That(hash, Is.EqualTo(file.EnglishHash), file.Path + " English content changed");
        }

        [TestCaseSource(nameof(Cases))]
        public void ReaderTypeLoadsTheFileWithoutPortugueseMembers(DataFile file)
        {
            var reader = file.Reader();
            Assert.That(reader, Is.Not.Null, file.Path + " reader type not found");
            var loaded = JsonUtility.FromJson(LoadText(file), reader);
            Assert.That(loaded, Is.Not.Null);
            foreach (string collection in file.Collections)
            {
                string[] parts = collection.Split('=');
                var array = reader.GetField(parts[0], Any)?.GetValue(loaded) as Array;
                Assert.That(array, Is.Not.Null, file.Path + "." + parts[0]);
                Assert.That(array.Length, Is.EqualTo(int.Parse(parts[1], CultureInfo.InvariantCulture)), file.Path + "." + parts[0]);
            }
            var names = new List<string>();
            CollectMemberNames(reader, names, new HashSet<Type>());
            Assert.That(names.FindAll(IsPortugueseName), Is.Empty, reader.Name + " still has Portuguese members");
        }

        [Test]
        public void InventoryTextEntryHasNoPortugueseMembers()
        {
            var entry = typeof(TowerGameController).Assembly.GetType("AzureDreamsReimagined.InventoryText").GetNestedType("Entry", Any);
            Assert.That(entry.GetField("en"), Is.Not.Null);
            Assert.That(entry.GetField("descriptionEn"), Is.Not.Null);
            var names = new List<string>();
            CollectMemberNames(entry, names, new HashSet<Type>());
            Assert.That(names.FindAll(n => IsPortugueseName(n) || n.EndsWith("PtBr", StringComparison.Ordinal)), Is.Empty);
        }

        private static void CollectMemberNames(Type type, List<string> names, HashSet<Type> seen)
        {
            if (type.IsArray) type = type.GetElementType();
            if (type == null || type.Namespace == "System" || type.IsPrimitive || !seen.Add(type)) return;
            foreach (var field in type.GetFields(Any))
            {
                names.Add(field.Name);
                CollectMemberNames(field.FieldType, names, seen);
            }
        }

        private static void CollectKeys(object node, List<string> keys)
        {
            if (node is List<KeyValuePair<string, object>> members)
                foreach (var pair in members)
                {
                    keys.Add(pair.Key);
                    CollectKeys(pair.Value, keys);
                }
            else if (node is List<object> items)
                foreach (var item in items) CollectKeys(item, keys);
        }

        // Mirrors docs/validation/TASK-046.01/english_hash.py: every scalar except Portuguese keys and the root "source".
        private static void WalkEnglish(object node, string path, int depth, List<string> lines)
        {
            if (node is List<KeyValuePair<string, object>> members)
            {
                lines.Add(path + "={}");
                foreach (var pair in members)
                {
                    if (IsPortugueseName(pair.Key) || (depth == 0 && pair.Key == "source")) continue;
                    WalkEnglish(pair.Value, path + "/" + pair.Key, depth + 1, lines);
                }
            }
            else if (node is List<object> items)
            {
                lines.Add(path + "=[" + items.Count + "]");
                for (int i = 0; i < items.Count; i++) WalkEnglish(items[i], path + "[" + i + "]", depth + 1, lines);
            }
            else lines.Add(path + "=" + node);
        }

        // Minimal JSON reader: objects keep key order, scalars come back as "s:", "n:" or "b:" tagged text.
        private sealed class MiniJson
        {
            private readonly string _text;
            private int _pos;
            public MiniJson(string text) { _text = text; }

            public object ParseValue()
            {
                Skip();
                char c = _text[_pos];
                if (c == '{') return ParseObject();
                if (c == '[') return ParseArray();
                if (c == '"') return "s:" + ParseString();
                int start = _pos;
                while (_pos < _text.Length && ",]} \t\r\n".IndexOf(_text[_pos]) < 0) _pos++;
                string token = _text.Substring(start, _pos - start);
                return token is "true" or "false" ? "b:" + token : token == "null" ? "b:null" : "n:" + token;
            }

            private List<KeyValuePair<string, object>> ParseObject()
            {
                var members = new List<KeyValuePair<string, object>>();
                _pos++;
                Skip();
                if (_text[_pos] == '}') { _pos++; return members; }
                while (true)
                {
                    Skip();
                    string key = ParseString();
                    Skip();
                    _pos++;
                    members.Add(new KeyValuePair<string, object>(key, ParseValue()));
                    Skip();
                    if (_text[_pos++] == '}') return members;
                }
            }

            private List<object> ParseArray()
            {
                var items = new List<object>();
                _pos++;
                Skip();
                if (_text[_pos] == ']') { _pos++; return items; }
                while (true)
                {
                    items.Add(ParseValue());
                    Skip();
                    if (_text[_pos++] == ']') return items;
                }
            }

            private string ParseString()
            {
                var sb = new StringBuilder();
                _pos++;
                while (_text[_pos] != '"')
                {
                    char c = _text[_pos++];
                    if (c != '\\') { sb.Append(c); continue; }
                    char e = _text[_pos++];
                    switch (e)
                    {
                        case 'n': sb.Append('\n'); break;
                        case 'r': sb.Append('\r'); break;
                        case 't': sb.Append('\t'); break;
                        case 'b': sb.Append('\b'); break;
                        case 'f': sb.Append('\f'); break;
                        case 'u':
                            sb.Append((char)int.Parse(_text.Substring(_pos, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                            _pos += 4;
                            break;
                        default: sb.Append(e); break;
                    }
                }
                _pos++;
                return sb.ToString();
            }

            private void Skip()
            {
                while (_pos < _text.Length && char.IsWhiteSpace(_text[_pos])) _pos++;
            }
        }
    }
}
