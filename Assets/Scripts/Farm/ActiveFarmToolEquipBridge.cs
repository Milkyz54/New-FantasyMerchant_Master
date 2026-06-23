using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// FT-2b: right-click a farm tool in the hero bag (I) to make it the active tool — mirroring the
    /// existing right-click-to-equip gesture for weapons/armor. The equipped tool is removed from the
    /// bag (held in the Tool slot) and returned to the bag when unequipped or replaced. Right-click
    /// always equips; unequip by clicking the Tool slot on Panel Q. Returns false for non-tool items so
    /// the caller falls through to its other handlers.
    /// </summary>
    public static class ActiveFarmToolEquipBridge
    {
        public static bool TryEquipFromHeroBag(string itemId)
        {
            if (!FarmToolEquipRules.IsEquippableFarmTool(itemId))
            {
                return false;
            }

            string trimmed = itemId.Trim();

            // Already the active tool — don't pull a duplicate out of the bag.
            if (ActiveFarmToolStore.IsEquipped(trimmed))
            {
                UIManager.Instance?.ShowPrompt($"{ItemDatabase.GetItemDisplayName(trimmed)} already equipped");
                return true;
            }

            if (FarmPlotHeroBagBridge.CountItem(trimmed) <= 0)
            {
                return false;
            }

            // Keep the tool in the hero bag (so the equipped selection stays backed by the real, saved
            // inventory and can never become a "ghost" the player re-buys); the bag panel simply hides the
            // one that is equipped. Equipping a different tool only changes the selection — nothing is
            // moved, so the previously equipped tool reappears in the bag automatically.
            ActiveSeedStore.Clear();
            ActiveAnimalFeedStore.Clear();
            ActiveFarmToolStore.SetEquipped(trimmed);
            CoachMarkAdvanceBridge.NotifyFarmToolEquipped();
            UIManager.Instance?.ShowPrompt($"Equipped {ItemDatabase.GetItemDisplayName(trimmed)}");
            return true;
        }

        public static bool Unequip()
        {
            string id = ActiveFarmToolStore.EquippedToolId;
            if (string.IsNullOrWhiteSpace(id))
            {
                return false;
            }

            // The tool was never removed from the bag — clearing the selection is enough to "unequip".
            ActiveFarmToolStore.Clear();
            UIManager.Instance?.ShowPrompt($"Unequipped {ItemDatabase.GetItemDisplayName(id)}");
            return true;
        }

        /// <summary>
        /// Returns the equipped tool id only if the active hero still owns it in the bag. A stale
        /// selection (e.g. a PlayerPrefs value carried into a save/session that never had the tool) is
        /// cleared so it cannot appear as a phantom in the Tool slot or be double-counted against a
        /// freshly bought copy. Validation is skipped while the inventory system is unavailable so a
        /// legitimate selection is never wiped before the bag has loaded.
        /// </summary>
        public static string ResolveEquippedToolId()
        {
            string id = ActiveFarmToolStore.EquippedToolId;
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
                ActiveFarmToolStore.Clear();
                return null;
            }

            return trimmed;
        }
    }
}
