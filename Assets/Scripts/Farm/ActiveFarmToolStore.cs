using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// FT-2b: holds the single farm tool the hero currently has "equipped" (selected as active).
    /// The tool stays in the hero bag; this only tracks which one [E] gathering will use.
    /// Persisted to PlayerPrefs so the selection survives a reload (mirrors the five-slot store).
    /// </summary>
    public static class ActiveFarmToolStore
    {
        private const string PrefKey = "fm.activeFarmTool";

        private static string cached;
        private static bool loaded;

        public static System.Action OnChanged;

        public static string EquippedToolId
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
