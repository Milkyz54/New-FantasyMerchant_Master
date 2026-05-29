using FantasyMerchant.Utilities;

namespace FantasyMerchant.Ambient
{
    /// <summary>§U4-13/14 — Transport tier scales pedestrian respawn target count.</summary>
    public static class PedestrianUtilityTransportScaleRules
    {
        public static float ApplyTransportScale(float baseScale)
        {
            return baseScale * UtilityUbServicesAccessBridge.GetPedestrianRespawnSpeedMultiplier();
        }
    }
}
