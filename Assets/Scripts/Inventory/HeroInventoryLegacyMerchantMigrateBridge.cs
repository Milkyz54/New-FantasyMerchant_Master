using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.Inventory
{
    /// <summary>One-shot per session: move legacy merchant <see cref="InventorySystem"/> stacks into the active hero bag.</summary>
    public static class HeroInventoryLegacyMerchantMigrateBridge
    {
        private static bool migratedThisSession;

        public static void MigrateToActiveHeroIfNeeded()
        {
            if (migratedThisSession)
            {
                return;
            }

            migratedThisSession = true;

            InventorySystem merchant = InventorySystem.Instance;
            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (merchant == null || heroInv == null)
            {
                return;
            }

            string heroId = HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
            InventoryItemSnapshot[] snap = merchant.CaptureInventoryForSave();
            if (snap == null)
            {
                return;
            }

            for (int i = 0; i < snap.Length; i++)
            {
                InventoryItemSnapshot slot = snap[i];
                if (slot == null || slot.quantity <= 0 || string.IsNullOrWhiteSpace(slot.itemId))
                {
                    continue;
                }

                string id = slot.itemId.Trim();
                if (!HeroInventoryRules.CanAcceptInHeroBag(id))
                {
                    continue;
                }

                if (WarehouseStoragePersistRules.ShouldRemainInMerchantWarehouse(id))
                {
                    continue;
                }

                int qty = slot.quantity;
                if (heroInv.TryAddItem(heroId, id, qty))
                {
                    merchant.RemoveItem(id, qty);
                }
            }
        }
    }
}
