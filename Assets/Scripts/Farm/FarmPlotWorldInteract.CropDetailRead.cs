using UnityEngine;

namespace FantasyMerchant.Farm
{
    public partial class FarmPlotWorldInteract
    {
        public bool TryGetCropDetailForUi(
            out string seedItemId,
            out int requiredGrowDays,
            out float elapsedGrowProgressDays,
            out bool readyToHarvest,
            out bool isWilted)
        {
            seedItemId = selectedSeedItemId;
            requiredGrowDays = Mathf.Max(1, requiredGrowthDays);
            isWilted = HasActiveFungus;
            readyToHarvest = state == PlotState.Ready;

            if (state == PlotState.Empty)
            {
                elapsedGrowProgressDays = 0f;
                return false;
            }

            elapsedGrowProgressDays = state == PlotState.Seeded
                ? 0f
                : Mathf.Clamp(elapsedGrowthDays, 0f, requiredGrowDays);
            return true;
        }
    }
}
