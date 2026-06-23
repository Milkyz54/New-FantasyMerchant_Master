using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// C-1: holds the seed the hero is actively holding for world planting (selected via right-click in bag).
    /// The seed stays in the hero bag; this only tracks which one [E] planting will use on a tilled tile.
    /// </summary>
    public static class ActiveSeedStore
    {
        private const string PrefKey = "fm.activeSeed";

        private static string cached;
        private static bool loaded;

        public static System.Action OnChanged;

        public static string EquippedSeedId
        {
            get
            {
                EnsureLoaded();
                return cached;
            }
        }

        public static void SetEquipped(string itemId)
        {
            EnsureLoaded();
            string trimmed = string.IsNullOrWhiteSpace(itemId) ? string.Empty : itemId.Trim();
            if (string.Equals(cached, trimmed, System.StringComparison.Ordinal))
            {
                return;
            }

            cached = trimmed;
            PlayerPrefs.SetString(PrefKey, cached);
            PlayerPrefs.Save();
            OnChanged?.Invoke();
        }

        public static void Clear()
        {
            SetEquipped(string.Empty);
        }

        public static bool IsEquipped(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            EnsureLoaded();
            return !string.IsNullOrWhiteSpace(cached) &&
                string.Equals(cached, itemId.Trim(), System.StringComparison.OrdinalIgnoreCase);
        }

        private static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            cached = PlayerPrefs.GetString(PrefKey, string.Empty);
            loaded = true;
        }

        public static void ResetForTests()
        {
            cached = string.Empty;
            loaded = true;
        }
    }
}
