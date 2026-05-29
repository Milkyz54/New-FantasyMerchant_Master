using System;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Clears legacy wardrobe items from PlayerPrefs (pre-§HS9 deposit-only design).
    /// Wardrobe storage is only populated by explicit player deposit at home (E).
    /// </summary>
    public static class HouseWardrobeDepositOnlySaveMigrationBridge
    {
        public const string MigrationDoneKey = "FantasyMerchant.HouseWardrobe.DepositOnly.v1";

        [Serializable]
        private sealed class HeroBagSaveRow
        {
            public string heroId;
            public string[] itemIds;
            public int[] quantities;
        }

        [Serializable]
        private sealed class SaveRootV1
        {
            public int schemaVersion = 1;
            public HeroBagSaveRow[] heroBags;
            public string[] wardrobeItemIds;
            public int[] wardrobeQuantities;
        }

        public static void RunBeforeLoad()
        {
            if (PlayerPrefs.GetInt(MigrationDoneKey, 0) >= 1)
            {
                return;
            }

            if (PlayerPrefs.HasKey(HeroInventorySaveBridge.PlayerPrefsKey))
            {
                TryClearWardrobeInSavedJson();
            }

            PlayerPrefs.SetInt(MigrationDoneKey, 1);
            PlayerPrefs.Save();
        }

        /// <summary>Clears in-memory wardrobe when save has no stored gear (fixes stale runtime after migration).</summary>
        public static void SyncRuntimeIfSaveWardrobeEmpty()
        {
            if (!TryReadSavedWardrobeIsEmpty(out bool saveEmpty) || !saveEmpty)
            {
                return;
            }

            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            if (wardrobe == null || !RuntimeWardrobeHasItems(wardrobe))
            {
                return;
            }

            wardrobe.ApplySnapshot(new HeroItemSlot[WardrobeRules.SlotCount]);
        }

        private static bool TryReadSavedWardrobeIsEmpty(out bool isEmpty)
        {
            isEmpty = true;
            if (!PlayerPrefs.HasKey(HeroInventorySaveBridge.PlayerPrefsKey))
            {
                return true;
            }

            string json = PlayerPrefs.GetString(HeroInventorySaveBridge.PlayerPrefsKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
            {
                return true;
            }

            try
            {
                SaveRootV1 root = JsonUtility.FromJson<SaveRootV1>(json);
                if (root?.wardrobeItemIds == null || root.wardrobeQuantities == null)
                {
                    return true;
                }

                int count = Mathf.Min(root.wardrobeItemIds.Length, root.wardrobeQuantities.Length);
                for (int i = 0; i < count; i++)
                {
                    if (!string.IsNullOrWhiteSpace(root.wardrobeItemIds[i]) && root.wardrobeQuantities[i] > 0)
                    {
                        isEmpty = false;
                        return true;
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private static bool RuntimeWardrobeHasItems(WardrobeSystem wardrobe)
        {
            var slots = wardrobe.GetSlotsReadOnly();
            for (int i = 0; i < slots.Count; i++)
            {
                if (!slots[i].IsEmpty)
                {
                    return true;
                }
            }

            return false;
        }

        private static void TryClearWardrobeInSavedJson()
        {
            string json = PlayerPrefs.GetString(HeroInventorySaveBridge.PlayerPrefsKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
            {
                return;
            }

            try
            {
                SaveRootV1 root = JsonUtility.FromJson<SaveRootV1>(json);
                if (root == null)
                {
                    return;
                }

                root.schemaVersion = 2;
                root.wardrobeItemIds = Array.Empty<string>();
                root.wardrobeQuantities = Array.Empty<int>();
                PlayerPrefs.SetString(HeroInventorySaveBridge.PlayerPrefsKey, JsonUtility.ToJson(root));
                PlayerPrefs.Save();
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[HouseWardrobeDepositOnlySaveMigrationBridge] Could not migrate save: " + ex.Message);
            }
        }
    }
}
