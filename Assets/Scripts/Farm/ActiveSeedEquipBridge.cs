using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// C-1: right-click a seed in the hero bag to hold it for active planting on tilled world tiles.
    /// Mutually exclusive with the active farm tool selection.
    /// </summary>
    public static class ActiveSeedEquipBridge
    {
        public static bool TryEquipFromHeroBag(string itemId)
        {
            if (!ActiveSeedEquipRules.IsPlantableSeed(itemId))
            {
                return false;
            }

            string trimmed = itemId.Trim();

            if (ActiveSeedStore.IsEquipped(trimmed))
            {
                UIManager.Instance?.ShowPrompt($"{ItemDatabase.GetItemDisplayName(trimmed)} already equipped");
                return true;
            }

            if (FarmPlotHeroBagBridge.CountItem(trimmed) <= 0)
            {
                return false;
            }

            ActiveFarmToolStore.Clear();
            ActiveAnimalFeedStore.Clear();
            ActiveSeedStore.SetEquipped(trimmed);
            UIManager.Instance?.ShowPrompt($"Equipped {ItemDatabase.GetItemDisplayName(trimmed)} seed");
            return true;
        }

        public static bool Unequip()
        {
            string id = ActiveSeedStore.EquippedSeedId;
            if (string.IsNullOrWhiteSpace(id))
            {
                return false;
            }

            ActiveSeedStore.Clear();
            UIManager.Instance?.ShowPrompt($"Unequipped {ItemDatabase.GetItemDisplayName(id)} seed");
            return true;
        }

        public static string ResolveEquippedSeedId()
        {
            string id = ActiveSeedStore.EquippedSeedId;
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
                ActiveSeedStore.Clear();
                return null;
            }

            return trimmed;
        }
    }
}
