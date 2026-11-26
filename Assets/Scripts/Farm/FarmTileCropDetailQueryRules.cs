using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    public static class FarmTileCropDetailQueryRules
    {
        public static bool TryFromWorldFarmTile(WorldFarmTile tile, out FarmCropDetailSnapshot snap)
        {
            snap = default;
            if (tile == null || !WorldFarmTileRules.HasCrop(tile.State))
            {
                return false;
            }

            string seedId = tile.PlantedSeedItemId;
            string display = string.IsNullOrWhiteSpace(seedId)
                ? "Crop"
                : ItemDatabase.GetItemDisplayName(seedId);
            bool ready = tile.State == WorldFarmTileState.Ready;
            float elapsed = tile.PlotGrowthProgress;
            int required = Mathf.Max(1, tile.RequiredGrowthDays);
            float timeScale = ResolveClockTimeScale();
            int minutes = FarmCropDetailMinutesRules.ResolveMinutesUntilHarvest(
                required,
                elapsed,
                ready,
                timeScale);
            snap = new FarmCropDetailSnapshot(display, ready, tile.IsCropWilted, minutes);
            return true;
        }

        public static bool TryFromFarmPlot(FarmPlotWorldInteract plot, out FarmCropDetailSnapshot snap)
        {
            snap = default;
            if (plot == null || !plot.TryGetCropDetailForUi(out string seedId, out int required, out float elapsed, out bool ready, out bool wilted))
            {
                return false;
            }

            string display = string.IsNullOrWhiteSpace(seedId)
                ? "Crop"
                : ItemDatabase.GetItemDisplayName(seedId);
            float timeScale = ResolveClockTimeScale();
            int minutes = FarmCropDetailMinutesRules.ResolveMinutesUntilHarvest(
                required,
                elapsed,
                ready,
                timeScale);
            snap = new FarmCropDetailSnapshot(display, ready, wilted, minutes);
            return true;
        }

        private static float ResolveClockTimeScale()
        {
            GameClock clock = Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            return clock != null ? clock.TimeScale : GameClock.DefaultTimeScale; // V9 R7 Q24 (was 60)
        }
    }
}
