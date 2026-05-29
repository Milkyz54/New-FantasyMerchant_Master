using FantasyMerchant.Utilities;

namespace FantasyMerchant.Fishing
{
    /// <summary>§U4-4 — Water T3 adds +2% legendary tier mass on lake fishing rolls.</summary>
    public static class FishingUtilityWaterLegendaryBridge
    {
        public static float GetLegendaryRateBonus()
        {
            return UtilityUbServicesAccessBridge.GetLakeLegendaryBonus();
        }
    }
}
