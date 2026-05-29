using FantasyMerchant.Utilities;

namespace FantasyMerchant.Ambient
{
    public static class PedestrianUtilitySanitationScaleRules
    {
        public static float ApplySanitationScale(float baseScale)
        {
            UtilitiesManager manager = UtilitiesManager.Instance;
            if (manager == null || manager.Sanitation == null)
            {
                return baseScale;
            }

            return baseScale * manager.Sanitation.GetPedestrianDensityMultiplier();
        }
    }
}
