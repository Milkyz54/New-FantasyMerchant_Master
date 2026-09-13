using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>PlayerPrefs persistence for merchant EXP (MP1). Does not touch frozen save core.</summary>
    public static class MerchantProgressionSaveBridge
    {
        public const string PlayerPrefsKey = "FantasyMerchant.MerchantProgressionSave.v1";

        [System.Serializable]
        private class SaveRoot
        {
            public int totalExp;
        }

        public static void CaptureAndSave()
        {
            MerchantProgressionSystem system = MerchantProgressionSystem.Instance;
            if (system == null)
            {
                return;
            }

            var root = new SaveRoot { totalExp = system.GetTotalExp() };
            PlayerPrefs.SetString(PlayerPrefsKey, JsonUtility.ToJson(root));
            PlayerPrefs.Save();
        }

        public static bool TryApplySaved()
        {
            if (!PlayerPrefs.HasKey(PlayerPrefsKey))
            {
                return false;
            }

            string json = PlayerPrefs.GetString(PlayerPrefsKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }

            try
            {
                SaveRoot root = JsonUtility.FromJson<SaveRoot>(json);
                MerchantProgressionSystem system = MerchantProgressionSystem.Instance;
                if (system == null)
                {
                    return false;
                }

                system.SetTotalExp(root.totalExp);
                return true;
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[MerchantProgressionSaveBridge] Parse failed: " + ex.Message);
                return false;
            }
        }

        public static bool TryPeekSavedTotalExp(out int totalExp)
        {
            totalExp = 0;
            if (!PlayerPrefs.HasKey(PlayerPrefsKey))
            {
                return false;
            }

            string json = PlayerPrefs.GetString(PlayerPrefsKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }

            try
            {
                SaveRoot root = JsonUtility.FromJson<SaveRoot>(json);
                totalExp = Mathf.Max(0, root.totalExp);
                return true;
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[MerchantProgressionSaveBridge] Peek failed: " + ex.Message);
                return false;
            }
        }

        public static void ClearForTests()
        {
            PlayerPrefs.DeleteKey(PlayerPrefsKey);
            PlayerPrefs.Save();
        }
    }
}
