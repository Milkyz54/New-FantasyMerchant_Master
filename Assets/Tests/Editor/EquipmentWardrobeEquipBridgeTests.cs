using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EquipmentWardrobeEquipBridgeTests
    {
        private GameObject _host;

        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
            EquipmentUpgradeTierStore.ClearForTests();
            EquipmentUpgradeSystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();

            _host = new GameObject("EquipWardrobeHost");
            EquipmentIntegrationTestHost.AddEquipmentSystem(_host);
            _host.AddComponent<WardrobeSystem>().RegisterInstanceForEditModeTests();
            EquipmentIntegrationTestHost.AddMerchantInventory(_host);
        }

        [TearDown]
        public void TearDown()
        {
            EquipmentUpgradeSystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();
            Object.DestroyImmediate(_host);
        }

        [Test]
        public void TryEquipFromWardrobe_SteelSword_EquipsAndRemovesFromWardrobe()
        {
            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            Assert.IsTrue(wardrobe.TryDeposit("SteelSword", 1));

            Assert.IsTrue(
                EquipmentWardrobeEquipBridge.TryEquipFromWardrobe("SteelSword", out string equipMessage),
                equipMessage);
            Assert.AreEqual("SteelSword", EquipmentSystem.Instance.EquippedWeaponId);
            Assert.IsFalse(wardrobe.TryWithdraw("SteelSword", 1));
        }

        [Test]
        public void TryUnequipToWardrobe_ReturnsItemToWardrobe()
        {
            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            Assert.IsTrue(wardrobe.TryDeposit("SteelSword", 1));
            Assert.IsTrue(
                EquipmentWardrobeEquipBridge.TryEquipFromWardrobe("SteelSword", out string equipMessage),
                equipMessage);

            Assert.IsTrue(EquipmentWardrobeEquipBridge.TryUnequipToWardrobe(EquipmentSlot.Weapon, out _));
            Assert.IsTrue(string.IsNullOrWhiteSpace(EquipmentSystem.Instance.EquippedWeaponId));
            Assert.IsTrue(wardrobe.TryWithdraw("SteelSword", 1));
        }
    }
}
