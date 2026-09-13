using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>AM010 cooldown reduce percent → hero swap cooldown seconds (P2).</summary>
    public static class BuildingCityBuffCooldownBridge
    {
        public static int ApplyReduction(int baseCooldownSeconds)
        {
            int baseSeconds = Mathf.Max(0, baseCooldownSeconds);
            int reducePercent = Mathf.Clamp(BuildingCityBuffP2RuntimeStore.CooldownReducePercent, 0, 99);
            if (reducePercent <= 0)
            {
                return baseSeconds;
            }

            float scaled = baseSeconds * (1f - reducePercent / 100f);
            return Mathf.Max(1, Mathf.RoundToInt(scaled));
        }
    }
}
