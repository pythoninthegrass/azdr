using System.Globalization;

namespace AzureDreamsReimagined
{
    // Alphabetical order of inventory item names: culture-aware and case-insensitive, with English as the only game language.
    public static class InventoryNameOrder
    {
        public static int Compare(string left, string right) =>
            CultureInfo.InvariantCulture.CompareInfo.Compare(left, right, CompareOptions.IgnoreCase);
    }
}
