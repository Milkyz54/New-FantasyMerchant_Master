using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>What an Arena Stadium and a Water Park take off every hit, and the tenth that a Theme Park adds to everything, last of all.</summary>
    public static class BuildingCityBuffDefenseBridge
    {
        private static float carried;

        /// <summary>Hits are whole numbers and a slime does only 5; what is left over counts with the next one, as with armor.</summary>
        public static int Soften(int damage, int defensePercent, int allPercent)
        {
            if (damage <= 0 || defensePercent <= 0 && allPercent <= 0) return damage;
            float exact = damage * (1f - Mathf.Clamp(defensePercent, 0, 90) / 100f) * (1f - Mathf.Clamp(allPercent, 0, 90) / 100f) + carried;
            int dealt = Mathf.FloorToInt(exact + .0001f);
            carried = Mathf.Max(0f, exact - dealt);
            return dealt;
        }

        public static void ResetForTests() => carried = 0f;
    }
}
