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
            bool foundIsHeart = false;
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

                // V9 §26 H1: Boss Hearts (also used for upgrades/grades) are only auto-picked when no normal seed exists.
                bool isHeart = FantasyMerchant.Inventory.BossHeartItemRules.IsHeartId(slot.itemId);
                bool better = !found
                    || (foundIsHeart && !isHeart)
                    || (foundIsHeart == isHeart && string.Compare(
                        ItemDatabase.GetItemDisplayName(slot.itemId),
                        ItemDatabase.GetItemDisplayName(seedItemId),
                        StringComparison.OrdinalIgnoreCase) < 0);
                if (better)
                {
                    cropDef = def;
                    seedItemId = slot.itemId.Trim();
                    found = true;
                    foundIsHeart = isHeart;
                }
            }

            return found && !string.IsNullOrWhiteSpace(seedItemId);
        }

        public static bool TryRemoveSeed(string seedItemId)
        {
            if (string.IsNullOrWhiteSpace(seedItemId))
            {
                return false;
            }

            // V9 §26 H1: a heart used as Magic Fruit seed spends the lowest tier in the bag first.
            // Hearts live in the bag by design, so this branch is the one that needs it to exist —
            // requiring it up front refused a plain seed held in the main store.
            if (FantasyMerchant.Inventory.BossHeartItemRules.IsHeartId(seedItemId))
            {
                HeroInventorySystem heroInv = HeroInventorySystem.Instance;
                return heroInv != null
                    && FantasyMerchant.Inventory.BossHeartItemRules.TryConsumeOneLowest(
                        heroInv, ResolveActiveHeroId(), null, out _);
            }

            // Takes the seed from whichever store has it, all-or-nothing (§11.3). Planting must not
            // fail because the seed sat in the store this bridge does not read.
            return InventoryGateway.TryRemoveAnywhere(seedItemId.Trim(), 1);
        }

        public static bool AddHarvest(string itemId, int quantity)
        {
            return FarmHarvestItemPickupBridge.TryAddHarvestWithPickupFeedback(itemId, quantity);
        }

        /// <summary>
        /// How many the player has, in either store (§11.3).
        ///
        /// This is the farm's one question about stock — roughly twenty call sites ask it before
        /// telling the player they cannot plant, equip, feed or harvest. It used to look only in the
        /// hero bag, so a seed bought and left in the main store read as zero and the answer was "you
        /// have none" while the seed was in the game. Seeds, feed and fishing supplies all reach the
        /// player through both stores, so one store is never the whole answer.
        /// </summary>
        public static int CountItem(string itemId)
        {
            return InventoryGateway.CountTotal(itemId);
        }

        /// <summary>
        /// Takes the items from whichever store holds them (§11.3).
        ///
        /// This has to match <see cref="CountItem"/> exactly. Both of its callers count first and then
        /// remove, and FishingBaitUseBridge ignores the result: with a counting half that sees both
        /// stores and a removing half that saw only the bag, bait bought into the main store would be
        /// counted, fail to be removed, and still grant the cast — every cast, for ever.
        /// </summary>
        public static bool TryRemoveItem(string itemId, int quantity)
        {
            return InventoryGateway.TryRemoveAnywhere(itemId, quantity);
        }
    }
}
