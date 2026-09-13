using FantasyMerchant.Inventory;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>C-3: RMB animal feed in hero bag to hold it for active barn feeding.</summary>
    public static class ActiveAnimalFeedEquipBridge
    {
        public static bool TryEquipFromHeroBag(string itemId)
        {
            if (!ActiveAnimalFeedEquipRules.IsHoldableAnimalFeed(itemId))
            {
                return false;
            }

            string trimmed = itemId.Trim();

            if (ActiveAnimalFeedStore.IsEquipped(trimmed))
            {
                UIManager.Instance?.ShowPrompt($"{ItemDatabase.GetItemDisplayName(trimmed)} already equipped");
                return true;
            }

            if (FarmPlotHeroBagBridge.CountItem(trimmed) <= 0)
            {
                return false;
            }

            ActiveFarmToolStore.Clear();
            ActiveSeedStore.Clear();
            ActiveAnimalFeedStore.SetEquipped(trimmed);
            UIManager.Instance?.ShowPrompt($"Equipped {ItemDatabase.GetItemDisplayName(trimmed)} feed");
            return true;
        }

        public static bool Unequip()
        {
            string id = ActiveAnimalFeedStore.EquippedFeedId;
            if (string.IsNullOrWhiteSpace(id))
            {
                return false;
            }

            ActiveAnimalFeedStore.Clear();
            UIManager.Instance?.ShowPrompt($"Unequipped {ItemDatabase.GetItemDisplayName(id)} feed");
            return true;
        }

        public static string ResolveEquippedFeedId()
        {
            string id = ActiveAnimalFeedStore.EquippedFeedId;
            if (string.IsNullOrWhiteSpace(id))
            {
                return null;
            }

            string trimmed = id.Trim();
            if (HeroInventorySystem.Instance == null)
            {
                return trimmed;
            }

            if (FarmPlotHeroBagBridge.CountItem(trimmed) <= 0)
            {
                ActiveAnimalFeedStore.Clear();
                return null;
            }

            return trimmed;
        }
    }
}
