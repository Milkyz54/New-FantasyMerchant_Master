using FantasyMerchant.Economy;

namespace FantasyMerchant.Farm
{
    /// <summary>C-3: pure rules — which hero-bag items can be held for active barn feeding.</summary>
    public static class ActiveAnimalFeedEquipRules
    {
        public const string AnimalFeedCategory = "animal_feed";

        public static bool IsHoldableAnimalFeed(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            ItemDatabase.EnsureLoaded();
            if (!ItemDatabase.TryGetItem(itemId.Trim(), out ItemDbEntry entry) || entry == null)
            {
                return false;
            }

            return string.Equals(entry.category, AnimalFeedCategory, System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
