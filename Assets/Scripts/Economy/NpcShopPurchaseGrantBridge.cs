using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>Prevents double-click duplicate grants and clears legacy merchant livestock copies after hero-bag purchase.</summary>
    public static class NpcShopPurchaseGrantBridge
    {
        private static string lastItemId = string.Empty;
        private static int lastPurchaseFrame = -1;

        public static bool TryPurchaseAndGrantHeroBag(
            string itemId,
            int quantity,
            LedgerSystem ledger,
            InventorySystem inventory)
        {
            ItemDatabase.EnsureLoaded();
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0 || ledger == null || inventory == null)
            {
                return false;
            }

            string id = itemId.Trim();
            if (IsDuplicateClick(id))
            {
                return false;
            }

            int unit = FantasyMerchant.Hero.HeroStatsAndRingsRules.ApplyShopDiscount(ItemDatabase.GetNpcBuyPrice(id));
            if (unit <= 0)
            {
                return false;
            }

            int total = unit * quantity;
            if (!ledger.TryRecordExpense("NpcShop_" + id, total))
            {
                return false;
            }

            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null)
            {
                return false;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            int before = heroInv.CountItem(heroId, id);
            if (!HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(id, quantity))
            {
                return false;
            }

            int after = heroInv.CountItem(heroId, id);
            if (after - before != quantity)
            {
                int extra = after - before - quantity;
                if (extra > 0)
                {
                    heroInv.TryRemoveItem(heroId, id, extra);
                }
            }

            // Wear is kept by item name, so a new axe came out of the shop as broken as the one it replaces.
            if (EquipmentDurabilityRules.TryGetFarmTool(id, out _))
            {
                EquipmentDurabilityStore.RestoreToMax(id);
                EquipmentDurabilitySaveBridge.CaptureAndSave();
            }

            NpcShopLivestockMerchantSanitizeRules.ClearMerchantLivestockCopy(id);
            MarkPurchase(id);
            return true;
        }

        private static bool IsDuplicateClick(string itemId)
        {
            return lastPurchaseFrame == Time.frameCount &&
                string.Equals(lastItemId, itemId, System.StringComparison.Ordinal);
        }

        private static void MarkPurchase(string itemId)
        {
            lastItemId = itemId;
            lastPurchaseFrame = Time.frameCount;
        }
    }
}
