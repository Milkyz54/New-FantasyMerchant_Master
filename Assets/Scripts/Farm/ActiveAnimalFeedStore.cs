namespace FantasyMerchant.Farm
{
    /// <summary>C-3: holds animal feed selected via RMB in hero bag for active [E] barn feeding.</summary>
    public static class ActiveAnimalFeedStore
    {
        private const string PrefKey = "fm.activeAnimalFeed";

        private static string cached;
        private static bool loaded;

        public static System.Action OnChanged;

        public static string EquippedFeedId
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
            UnityEngine.PlayerPrefs.SetString(PrefKey, cached);
            UnityEngine.PlayerPrefs.Save();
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

            cached = UnityEngine.PlayerPrefs.GetString(PrefKey, string.Empty);
            loaded = true;
        }

        public static void ResetForTests()
        {
            cached = string.Empty;
            loaded = true;
        }
    }
}
