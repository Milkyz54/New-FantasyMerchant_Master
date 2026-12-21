using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.Farm
{
    /// <summary>C-3: consume held animal feed from hero bag when feeding via active [E] path.</summary>
    public static class AnimalFeedHeroBagBridge
    {
        public static bool TryFeedSlotFromHeroBag(string penInstanceGuid, int slotIndex, string feedItemId)
        {
            if (string.IsNullOrWhiteSpace(feedItemId))
            {
                return false;
            }

            string feedId = feedItemId.Trim();
            AnimalFarmSystem farm = AnimalFarmSystem.Instance;
            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            InventorySystem merchant = InventorySystem.Instance;
            if (farm == null || heroInv == null || merchant == null)
            {
                return false;
            }

            if (!farm.TryGetPen(penInstanceGuid, out var pen) || slotIndex < 0 || slotIndex >= pen.slots.Count
                || !ItemDatabase.TryGetAnimalDefinition(pen.slots[slotIndex].animalDefId, out var animal)
                || animal.feedItemId != feedId) return false;
            string heroId = FarmPlotHeroBagBridge.ResolveActiveHeroId();
            if (heroInv.CountItem(heroId, feedId) < 1)
            {
                return false;
            }

            if (!heroInv.TryRemoveItem(heroId, feedId, 1))
            {
                return false;
            }

            merchant.AddItem(feedId, 1);
            bool fed = farm.TryFeedSlot(penInstanceGuid, slotIndex);
            if (!fed)
            {
                merchant.RemoveItem(feedId, 1);
                heroInv.TryAddItem(heroId, feedId, 1);
            }

            return fed;
        }
    }
}
