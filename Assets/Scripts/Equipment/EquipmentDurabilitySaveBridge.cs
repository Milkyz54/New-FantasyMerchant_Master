using System;
using UnityEngine;

namespace FantasyMerchant.Equipment
{
    /// <summary>PlayerPrefs persistence for equipment durability (§HS9b).</summary>
    public static class EquipmentDurabilitySaveBridge
    {
        public const string PlayerPrefsKey = "FantasyMerchant.EquipmentDurabilitySave.v1";

        [Serializable]
        private sealed class SaveRootV1
        {
            public int schemaVersion = 1;
            public string[] itemIds;
            public int[] currents;
        }

        public static void CaptureAndSave()
        {
            EquipmentDurabilityStore.CaptureSnapshot(out string[] itemIds, out int[] currents);
            SaveRootV1 root = new SaveRootV1
            {
                itemIds = itemIds,
                currents = currents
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

            EquipmentDurabilityStore.ApplySnapshot(root.itemIds, root.currents);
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
