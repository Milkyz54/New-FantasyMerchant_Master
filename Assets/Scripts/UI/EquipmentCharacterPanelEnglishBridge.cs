using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using UnityEngine;

namespace FantasyMerchant.UI
{
    [Serializable]
    internal class WeaponCraftEnglishNameRowJson
    {
        public string id;
        public string nameEn;
    }

    [Serializable]
    internal class WeaponCraftEnglishNamesRootJson
    {
        public int schemaVersion;
        public WeaponCraftEnglishNameRowJson[] names;
    }

    /// <summary>English item names for Panel Q (WeaponCraft v1.3).</summary>
    public static class EquipmentCharacterPanelEnglishBridge
    {
        private const string ResourcePath = "Data/WeaponCraftEnglishNames";
        private static bool loaded;
        private static readonly Dictionary<string, string> ById =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public static string GetItemDisplayName(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return string.Empty;
            }

            string id = itemId.Trim();
            EnsureLoaded();
            if (ById.TryGetValue(id, out string en) && !string.IsNullOrWhiteSpace(en))
            {
                return en.Trim();
            }

            return ItemDatabase.GetItemDisplayName(id);
        }

        public static string FormatItemWithTier(string itemId, int upgradeTier = -1)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return string.Empty;
            }

            string name = GetItemDisplayName(itemId);
            int tier = upgradeTier >= 0
                ? upgradeTier
                : EquipmentUpgradeTierStore.GetTier(itemId);
            return EquipmentUpgradeRules.FormatDisplayName(name, tier);
        }

        private static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            loaded = true;
            TextAsset ta = Resources.Load<TextAsset>(ResourcePath);
            if (ta == null || string.IsNullOrWhiteSpace(ta.text))
            {
                return;
            }

            try
            {
                WeaponCraftEnglishNamesRootJson root =
                    JsonUtility.FromJson<WeaponCraftEnglishNamesRootJson>(ta.text);
                if (root?.names == null)
                {
                    return;
                }

                for (int i = 0; i < root.names.Length; i++)
                {
                    WeaponCraftEnglishNameRowJson row = root.names[i];
                    if (row == null || string.IsNullOrWhiteSpace(row.id))
                    {
                        continue;
                    }

                    ById[row.id.Trim()] = row.nameEn?.Trim() ?? row.id.Trim();
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[EquipmentCharacterPanelEnglishBridge] " + ex.Message);
            }
        }
    }
}
