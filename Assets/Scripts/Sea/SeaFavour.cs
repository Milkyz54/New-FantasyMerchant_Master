using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// Ink's Favour: three Seashells, and for an hour of the game the strange ones look for the hero's line. The hour runs only while the line is in the
    /// water. Seven favours out of ten bring a special fish, however quickly somebody fishes: what counts at a bite is the time since the bite before,
    /// not the number of casts.
    /// </summary>
    public static class SeaFavour
    {
        /// <summary>One hour of the game in seconds, and how often the whole of it brings at least one special fish.</summary>
        public const float Whole = 50f, Promise = .70f;

        /// <summary>Within these last seconds a bite counts all that is left, because there may be no other bite after it.</summary>
        public const float Last = 5f;

        public const int Shells = 3;
        public const string Shell = "shell";

        private static readonly float EachSecond = -Mathf.Log(1f - Promise) / Whole;

        /// <summary>How likely a special fish is at the end of this many seconds with the line in the water.</summary>
        public static float Chance(float seconds) => seconds <= 0f ? 0f : 1f - Mathf.Exp(-EachSecond * seconds);

        /// <summary>The time that is left as the game counts it: a whole favour is 1:00.</summary>
        public static string Clock(float seconds)
        {
            int minutes = Mathf.Clamp(Mathf.CeilToInt(seconds / Whole * 60f - .001f), 0, 60);
            return $"{minutes / 60}:{minutes % 60:00}";
        }
    }
}
