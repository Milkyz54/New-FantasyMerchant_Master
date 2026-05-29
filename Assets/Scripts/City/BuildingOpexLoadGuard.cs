using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>
    /// Suppresses hourly building OPEX briefly after save load so gold matches the saved snapshot on re-entry.
    /// </summary>
    public static class BuildingOpexLoadGuard
    {
        private static float suppressUntilUnscaledTime;

        public static void SuppressForSeconds(float seconds)
        {
            suppressUntilUnscaledTime = Time.unscaledTime + Mathf.Max(0f, seconds);
        }

        public static bool ShouldSuppressHourlyOpex =>
            Time.unscaledTime < suppressUntilUnscaledTime;
    }
}
