using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>HP / Stamina numeric label format (HS4 polish).</summary>
    public static class PlayerVitalsNumericHudRules
    {
        public static string Format(float current, float max)
        {
            int cur = Mathf.Max(0, Mathf.RoundToInt(current));
            int cap = Mathf.Max(1, Mathf.RoundToInt(max));
            return $"{cur}/{cap}";
        }
    }
}
