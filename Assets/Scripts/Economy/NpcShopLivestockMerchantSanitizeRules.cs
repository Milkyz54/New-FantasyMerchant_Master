using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>Livestock should live in hero bag — strip accidental merchant stash copies after shop purchase / migrate.</summary>
    public static class NpcShopLivestockMerchantSanitizeRules
    {
        public static void ClearMerchantLivestockCopy(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            ItemDatabase.EnsureLoaded();
            string id = itemId.Trim();
            if (!ItemDatabase.TryGetAnimalDefinition(id, out AnimalFarmDefJson _))
            {
                return;
            }

            InventorySystem merchant = InventorySystem.Instance;
            if (merchant == null)
            {
                return;
            }

            int stash = merchant.GetCount(id);
            if (stash > 0)
            {
                merchant.RemoveItem(id, stash);
            }
        }
    }
}
