using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// C-1: active planting on free-form <see cref="WorldFarmTile"/> (equip seed → press E on tilled soil).
    /// New system — does not modify legacy FarmPanel / FP001 / FarmPlotWorldInteract paths.
    /// </summary>
    public static class ActivePlantingSystem
    {
        public static bool TryPlantOnTile(WorldFarmTile tile)
        {
            if (tile == null)
            {
                return false;
            }

            if (!WorldFarmTileRules.CanPlant(tile.State))
            {
                if (tile.State == WorldFarmTileState.Seeded ||
                    tile.State == WorldFarmTileState.Growing ||
                    tile.State == WorldFarmTileState.Ready)
                {
                    ErrorToastBridge.Show("Already has a crop here");
                }
                else
                {
                    ErrorToastBridge.Show("Need tilled soil to plant");
                }

                return false;
            }

            string seedId = ActiveSeedEquipBridge.ResolveEquippedSeedId();
            if (string.IsNullOrWhiteSpace(seedId))
            {
                ErrorToastBridge.Show("Equip a seed first (right-click it in bag)");
                return false;
            }

            if (!CropCatalog.TryGetBySeedItemId(seedId, out CropDefinition crop))
            {
                ErrorToastBridge.Show("Invalid seed");
                return false;
            }

            DailyCycleSystem cycle = Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            string displayName = ItemDatabase.GetItemDisplayName(seedId);
            if (SeasonalCropPlantingRules.TryGetDenialMessage(crop.CropId, cycle, displayName, out string denial))
            {
                ErrorToastBridge.Show(denial);
                return false;
            }

            if (FarmPlotHeroBagBridge.CountItem(seedId) <= 0)
            {
                ActiveSeedStore.Clear();
                ErrorToastBridge.Show("No seed left in bag");
                return false;
            }

            if (!FarmPlotHeroBagBridge.TryRemoveSeed(seedId))
            {
                ErrorToastBridge.Show("Could not use seed");
                return false;
            }

            tile.ApplyPlanted(seedId, crop);
            FarmingSkillExpBridge.NotifyPlanted(crop.CropId, crop.GrowDays);

            if (FarmPlotHeroBagBridge.CountItem(seedId) <= 0)
            {
                ActiveSeedStore.Clear();
            }

            ErrorToastBridge.Show($"Planted {displayName} — press E to water");
            UI.TrophyBook.Plant();
            FantasyMerchant.UI.CoachMarkAdvanceBridge.NotifyWorldFarmTilePlanted();
            return true;
        }
    }
}
