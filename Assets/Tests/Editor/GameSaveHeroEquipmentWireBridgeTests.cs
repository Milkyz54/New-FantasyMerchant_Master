using FantasyMerchant.Core;
using FantasyMerchant.Equipment;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class GameSaveHeroEquipmentWireBridgeTests
    {
        [TearDown]
        public void TearDown()
        {
            PlayerPrefs.DeleteKey(HeroInventorySaveBridge.PlayerPrefsKey);
            PlayerPrefs.DeleteKey(EquipmentUpgradeSaveBridge.PlayerPrefsKey);
            PlayerPrefs.DeleteKey(EquipmentDurabilitySaveBridge.PlayerPrefsKey);
            PlayerPrefs.Save();
        }

        [Test]
        public void PopulateCaptureFields_EmbedsHeroEquipmentJson()
        {
            EquipmentUpgradeTierStore.SetTier("SteelSword", 3);
            EquipmentDurabilityStore.SetCurrent("SteelSword", 42);
            EquipmentUpgradeSaveBridge.CaptureAndSave();
            EquipmentDurabilitySaveBridge.CaptureAndSave();

            var file = new GameSaveFile();
            GameSaveHeroEquipmentWireBridge.PopulateCaptureFields(file);

            Assert.IsFalse(string.IsNullOrWhiteSpace(file.equipmentUpgradeSaveJson));
            Assert.IsFalse(string.IsNullOrWhiteSpace(file.equipmentDurabilitySaveJson));
            Assert.That(file.equipmentUpgradeSaveJson, Does.Contain("SteelSword"));
        }
    }
}
