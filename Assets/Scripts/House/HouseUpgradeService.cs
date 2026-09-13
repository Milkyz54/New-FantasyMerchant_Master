using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Purchases the next house tier using <see cref="LedgerSystem.TryRecordExpense"/> (public API only).
    /// </summary>
    public static class HouseUpgradeService
    {
        /// <summary>
        /// Attempts gold purchase and tier advance. On success, reclaims out-of-bounds placements
        /// and rebuilds the interior when the player is already inside the house.
        /// </summary>
        public static bool TryPurchaseNextTier(out string userMessage)
        {
            userMessage = string.Empty;
            HouseTierSystem tierSys = HouseTierSystem.Instance;
            if (tierSys == null)
            {
                userMessage = "House tier system unavailable.";
                return false;
            }

            if (tierSys.CurrentTier >= HouseTierSystem.MaxTier)
            {
                userMessage = "House is already at max tier.";
                return false;
            }

            int cost = HouseUpgradeCostTable.GetGoldCostToAdvanceFrom(tierSys.CurrentTier);
            if (cost < 0)
            {
                userMessage = "No upgrade cost configured.";
                return false;
            }

            LedgerSystem ledger = LedgerSystem.Instance;
            if (ledger == null)
            {
                userMessage = "Ledger unavailable.";
                return false;
            }

            if (!ledger.TryRecordExpense("HouseUpgrade", cost))
            {
                userMessage = "Not enough gold.";
                return false;
            }

            if (!tierSys.TryAdvanceTier())
            {
                ledger.RecordIncome("HouseUpgradeRefund", cost);
                userMessage = "Could not advance tier.";
                return false;
            }

            int newTier = tierSys.CurrentTier;
            HouseDecorationSystem deco = HouseDecorationSystem.Instance;
            if (deco != null)
            {
                Rect bounds = HouseLayoutResolver.GetPlacementBoundsWorld(newTier);
                HousePlacementTierMigration.ReclaimPlacementsOutsideBounds(deco, bounds);
            }

            HouseInteriorManager interior = HouseInteriorManager.Instance;
            if (interior != null)
            {
                interior.RebuildRuntimeInteriorWhenInsideHouse();
            }

            userMessage = "House upgraded to tier " + newTier + ".";
            return true;
        }
    }
}
