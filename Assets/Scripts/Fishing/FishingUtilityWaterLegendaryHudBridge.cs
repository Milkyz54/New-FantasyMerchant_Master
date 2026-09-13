using FantasyMerchant.Utilities;

namespace FantasyMerchant.Fishing
{
    /// <summary>§U4-R4 — HUD hint at Lake when Water T3 legendary bonus is active.</summary>
    public static class FishingUtilityWaterLegendaryHudBridge
    {
        public static string FormatLakeHudLine()
        {
            float bonus = FishingUtilityWaterLegendaryBridge.GetLegendaryRateBonus();
            if (bonus <= 0f)
            {
                return "Water T3: no legendary bonus yet";
            }

            return $"Water T3: legendary +{bonus * 100f:0.#}% (need bait in [I])";
        }
    }
}
