using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.Core
{
    /// <summary>
    /// Snapshots hero bag, wardrobe, upgrade tiers, durability, and equipped ids into <see cref="GameSaveFile"/>
    /// so main save/load stays consistent (§HS9 / §HS9b).
    /// </summary>
    public static class GameSaveHeroEquipmentWireBridge
    {
        public static void CaptureBeforeMainSave()
        {
            HeroInventorySaveBridge.CaptureAndSave();
            EquipmentUpgradeSaveBridge.CaptureAndSave();
            EquipmentDurabilitySaveBridge.CaptureAndSave();
        }

        public static void PopulateCaptureFields(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            CaptureBeforeMainSave();

            file.heroInventorySaveJson = ReadPrefs(HeroInventorySaveBridge.PlayerPrefsKey);
            file.equipmentUpgradeSaveJson = ReadPrefs(EquipmentUpgradeSaveBridge.PlayerPrefsKey);
            file.equipmentDurabilitySaveJson = ReadPrefs(EquipmentDurabilitySaveBridge.PlayerPrefsKey);

            EquipmentSystem eq = EquipmentSystem.Instance;
            file.equippedWeaponId = eq != null ? eq.EquippedWeaponId : null;
            file.equippedArmorId = eq != null ? eq.EquippedArmorId : null;
        }

        public static void ApplyFromSaveFile(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            WritePrefsIfPresent(HeroInventorySaveBridge.PlayerPrefsKey, file.heroInventorySaveJson);
            WritePrefsIfPresent(EquipmentUpgradeSaveBridge.PlayerPrefsKey, file.equipmentUpgradeSaveJson);
            WritePrefsIfPresent(EquipmentDurabilitySaveBridge.PlayerPrefsKey, file.equipmentDurabilitySaveJson);

            HeroInventorySaveBridge.TryApplySaved();
            EquipmentUpgradeSaveBridge.TryApplySaved();
            EquipmentDurabilitySaveBridge.TryApplySaved();
            EquipmentEquippedRestoreBridge.TryRestore(file.equippedWeaponId, file.equippedArmorId);
        }

        private static string ReadPrefs(string key)
        {
            return PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key, string.Empty) : string.Empty;
        }

        private static void WritePrefsIfPresent(string key, string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return;
            }

            PlayerPrefs.SetString(key, json);
        }
    }
}
