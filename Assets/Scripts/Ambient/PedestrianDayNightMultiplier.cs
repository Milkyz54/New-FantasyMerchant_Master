using UnityEngine;

namespace FantasyMerchant.Ambient
{
    /// <summary>Applies <see cref="DayNightMultiplierType.Pedestrian"/> to ambient spawn counts.</summary>
    public static class PedestrianDayNightMultiplier
    {
        public static int ScalePedestrianCount(int baseCount)
        {
            if (baseCount <= 0)
            {
                return 0;
            }

            float scale = PedestrianDayNightAuthority.GetPedestrianScale();
            scale = PedestrianUtilitySanitationScaleRules.ApplySanitationScale(scale);
            scale = PedestrianUtilityTransportScaleRules.ApplyTransportScale(scale);
            return Mathf.Max(1, Mathf.RoundToInt(baseCount * scale));
        }
    }
}
