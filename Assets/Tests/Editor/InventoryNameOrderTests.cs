using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using AzureDreamsReimagined;
using NUnit.Framework;

namespace AzureDreams.Reimagined.EditorTests
{
    // TASK-046.03: the alphabetical inventory order no longer depends on the game language and must keep the order the English culture gave.
    public sealed class InventoryNameOrderTests
    {
        private const BindingFlags Any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

        private static readonly CompareInfo EnglishCulture = CultureInfo.GetCultureInfo("en").CompareInfo;

        private static int EnglishCultureCompare(string left, string right) =>
            EnglishCulture.Compare(left, right, CompareOptions.IgnoreCase);

        private static List<string> CatalogNames()
        {
            var catalog = typeof(TowerGameController).Assembly.GetType("AzureDreamsReimagined.InventoryText");
            var entries = (IEnumerable)catalog.GetProperty("Entries", Any).GetValue(null);
            var names = new List<string> { "Medicinal Herb" };
            foreach (var entry in entries)
            {
                var name = (string)entry.GetType().GetField("en", Any).GetValue(entry);
                if (!string.IsNullOrEmpty(name)) names.Add(name);
            }
            return names;
        }

        // The controller sorts indices by name and breaks ties by index.
        private static List<int> Order(IReadOnlyList<string> names, System.Comparison<string> compare)
        {
            var order = new List<int>();
            for (int i = 0; i < names.Count; i++) order.Add(i);
            order.Sort((left, right) =>
            {
                int result = compare(names[left], names[right]);
                return result != 0 ? result : left.CompareTo(right);
            });
            return order;
        }

        [Test]
        public void CatalogNamesSortExactlyAsTheEnglishCultureDid()
        {
            var names = CatalogNames();
            Assert.That(names.Count, Is.GreaterThan(100), "the inventory text catalog must be loaded");
            CollectionAssert.AreEqual(Order(names, EnglishCultureCompare), Order(names, InventoryNameOrder.Compare));
        }

        [Test]
        public void MixedCaseAndPunctuationSortExactlyAsTheEnglishCultureDid()
        {
            var names = new List<string>
            {
                "apple", "Apple", "APPLE", "Apple Seed", "apple-seed", "Apple's Core", "Ball", "ball", "Bell", "Zucchini",
                "Éclair", "eclair", "Red Herb", "red herb", "Heavy Ball", "Heavy  Ball", "1 Coin", "10 Coins", "2 Coins", "",
            };
            CollectionAssert.AreEqual(Order(names, EnglishCultureCompare), Order(names, InventoryNameOrder.Compare));
        }
    }
}
