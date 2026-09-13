using FantasyMerchant.Economy;

namespace FantasyMerchant.Inventory
{
    public static class WardrobeRules
    {
        public const int SlotCount = 50;

        public static bool CanAccept(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            ItemDatabase.EnsureLoaded();
            if (!ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry) || entry == null)
            {
                return false;
            }

            return HeroInventoryRules.IsEquipmentCategory(entry.category);
        }
    }
}
