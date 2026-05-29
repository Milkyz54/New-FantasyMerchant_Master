using System;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>Real-time hero swap cooldown via PlayerPrefs (HS3).</summary>
    public static class HeroSwapCooldownBridge
    {
        public const string PlayerPrefsKey = "FantasyMerchant.HeroSwapCooldown.v1";

        private static long cachedEndUnixUtc;

        public static void LoadFromPrefs()
        {
            cachedEndUnixUtc = 0;
            if (!PlayerPrefs.HasKey(PlayerPrefsKey))
            {
                return;
            }

            string raw = PlayerPrefs.GetString(PlayerPrefsKey, "0");
            if (long.TryParse(raw, out long endUnix))
            {
                cachedEndUnixUtc = endUnix;
            }
        }

        public static float GetRemainingSeconds()
        {
            if (cachedEndUnixUtc <= 0)
            {
                return 0f;
            }

            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return Mathf.Max(0f, cachedEndUnixUtc - now);
        }

        public static bool IsCooldownActive()
        {
            return GetRemainingSeconds() > 0f;
        }

        public static void StartCooldown(int seconds)
        {
            int clamped = Mathf.Max(0, seconds);
            if (clamped <= 0)
            {
                ClearCooldown();
                return;
            }

            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            cachedEndUnixUtc = now + clamped;
            PlayerPrefs.SetString(PlayerPrefsKey, cachedEndUnixUtc.ToString());
            PlayerPrefs.Save();
        }

        public static void ClearCooldown()
        {
            cachedEndUnixUtc = 0;
            PlayerPrefs.DeleteKey(PlayerPrefsKey);
            PlayerPrefs.Save();
        }

        public static string FormatRemainingMmSs(float remainingSeconds)
        {
            int total = Mathf.CeilToInt(Mathf.Max(0f, remainingSeconds));
            int minutes = total / 60;
            int seconds = total % 60;
            return $"{minutes:00}:{seconds:00}";
        }
    }
}
