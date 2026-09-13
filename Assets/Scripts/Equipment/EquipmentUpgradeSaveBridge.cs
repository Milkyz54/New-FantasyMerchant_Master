using System;
using UnityEngine;

namespace FantasyMerchant.Equipment
{
    /// <summary>PlayerPrefs persistence for equipment upgrade tiers (§HS9).</summary>
    public static class EquipmentUpgradeSaveBridge
    {
        public const string PlayerPrefsKey = "FantasyMerchant.EquipmentUpgradeSave.v1";

        [Serializable]
        private sealed class SaveRootV1
        {
            public int schemaVersion = 1;
            public string[] itemIds;
            public int[] tiers;
        }

        public static void CaptureAndSave()
        {
            EquipmentUpgradeTierStore.CaptureSnapshot(out string[] itemIds, out int[] tiers);
            SaveRootV1 root = new SaveRootV1
            {
                itemIds = itemIds,
                tiers = tiers
            };
            PlayerPrefs.SetString(PlayerPrefsKey, JsonUtility.ToJson(root));
            PlayerPrefs.Save();
        }

        public static bool TryApplySaved()
        {
            if (!TryLoad(out SaveRootV1 root) || root == null)
            {
                return false;
            }

            EquipmentUpgradeTierStore.ApplySnapshot(root.itemIds, root.tiers);
            return true;
        }

        public static void ClearSaved()
        {
            PlayerPrefs.DeleteKey(PlayerPrefsKey);
            PlayerPrefs.Save();
        }

        private static bool TryLoad(out SaveRootV1 root)
        {
            root = null;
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
                root = JsonUtility.FromJson<SaveRootV1>(json);
                return root != null;
            }
            catch
            {
                return false;
            }
        }
    }
}
