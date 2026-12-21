using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// C-2: active harvest on free-form <see cref="WorldFarmTile"/> (E when Ready → hero bag + pickup feedback).
    /// New system — does not modify legacy FarmPlot / FarmPanel paths.
    /// </summary>
    public static class ActiveHarvestSystem
    {
        public static bool TryHarvestOnTile(WorldFarmTile tile)
        {
            if (tile == null)
            {
                return false;
            }

            if (!ActiveWateringRules.CanHarvest(tile.State))
            {
                if (ActiveWateringRules.CanWater(tile.State))
                {
                    ErrorToastBridge.Show("Water the crop first");
                }
                else
                {
                    ErrorToastBridge.Show("Nothing to harvest here");
                }

                return false;
            }

            string harvestItemId = tile.HarvestItemId;
            if (string.IsNullOrWhiteSpace(harvestItemId))
            {
                ErrorToastBridge.Show("Invalid crop");
                return false;
            }

            string cropId = tile.PlantedCropId;
            if (string.Equals(cropId, "MagicFruit", System.StringComparison.OrdinalIgnoreCase) &&
                FarmPlotHeroBagBridge.CountItem("GoldenScissors") < 1)
            {
                ErrorToastBridge.Show("Need Golden Scissors to harvest Magic Fruit");
                return false;
            }

            int yieldCount = SeasonalFungusRules.ScaleYield(                                  // §9.2: a spreading fungus halves it
                FarmGrowthAndHarvestBonusRules.ResolveYieldNow(tile.HarvestYieldCount),
                tile.CurrentFungusSeverity);
            if (!FarmPlotHeroBagBridge.AddHarvest(harvestItemId, yieldCount))
            {
                return false;
            }

            FarmingSkillExpBridge.NotifyHarvested(cropId, tile.RequiredGrowthDays);
            LedgerSystem ledger = Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            ledger?.RecordTodayItemCollected(yieldCount);

            string displayName = ItemDatabase.GetItemDisplayName(harvestItemId);
            tile.ApplyHarvested();
            ErrorToastBridge.Show($"Harvested {displayName} x{yieldCount}");
            return true;
        }
    }
}
