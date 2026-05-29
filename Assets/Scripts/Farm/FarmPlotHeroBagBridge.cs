using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.Farm
{
    /// <summary>Plant/harvest using active hero bag instead of merchant <see cref="InventorySystem"/>.</summary>
    public static class FarmPlotHeroBagBridge
    {
        public static string ResolveActiveHeroId()
        {
            return HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
        }

        public static bool TryPickSeedForPlant(out string seedItemId, out CropDefinition cropDef)
        {
            seedItemId = string.Empty;
            cropDef = default;

            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null)
            {
                return false;
            }

            string heroId = ResolveActiveHeroId();
            IReadOnlyList<HeroItemSlot> bag = heroInv.GetBagReadOnly(heroId);
            if (bag == null)
            {
                return false;
            }

            bool found = false;
            for (int i = 0; i < bag.Count; i++)
            {
                HeroItemSlot slot = bag[i];
                if (slot.IsEmpty || slot.quantity <= 0)
                {
                    continue;
                }

                if (!CropCatalog.TryGetBySeedItemId(slot.itemId, out CropDefinition def))
                {
                    continue;
                }

                if (!found || string.Compare(
                        ItemDatabase.GetItemDisplayName(slot.itemId),
                        ItemDatabase.GetItemDisplayName(seedItemId),
                        StringComparison.OrdinalIgnoreCase) < 0)
                {
                    cropDef = def;
                    seedItemId = slot.itemId.Trim();
                    found = true;
                }
            }

            return found && !string.IsNullOrWhiteSpace(seedItemId);
        }

        public static bool TryRemoveSeed(string seedItemId)
        {
            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null || string.IsNullOrWhiteSpace(seedItemId))
            {
                return false;
            }

            return heroInv.TryRemoveItem(ResolveActiveHeroId(), seedItemId.Trim(), 1);
        }

        public static bool AddHarvest(string itemId, int quantity)
        {
            return FarmHarvestItemPickupBridge.TryAddHarvestWithPickupFeedback(itemId, quantity);
        }

        public static int CountItem(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return 0;
            }

            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null)
            {
                return 0;
            }

            return heroInv.CountItem(ResolveActiveHeroId(), itemId.Trim());
        }

        public static bool TryRemoveItem(string itemId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            {
                return false;
            }

            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null)
            {
                return false;
            }

            return heroInv.TryRemoveItem(ResolveActiveHeroId(), itemId.Trim(), quantity);
        }
    }
}
