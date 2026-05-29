using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EquipmentHeroBagEquipBridgeTests
    {
        private GameObject _host;

        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
            EquipmentUpgradeTierStore.ClearForTests();
            EquipmentUpgradeSystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            HeroInventorySystem.ClearInstanceForTests();
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();

            _host = new GameObject("EquipHeroBagHost");
            EquipmentIntegrationTestHost.AddEquipmentSystem(_host);
            _host.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
            EquipmentIntegrationTestHost.AddMerchantInventory(_host);
        }

        [TearDown]
        public void TearDown()
        {
            EquipmentUpgradeSystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            HeroInventorySystem.ClearInstanceForTests();
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();
            Object.DestroyImmediate(_host);
        }

        [Test]
        public void TryEquipFromHeroBag_SteelSword_EquipsAndRemovesFromBag()
        {
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            Assert.IsTrue(hero.TryAddItem(heroId, "SteelSword", 1));

            Assert.IsTrue(
                EquipmentHeroBagEquipBridge.TryEquipFromHeroBag("SteelSword", 0, out string equipMessage),
                equipMessage);
            Assert.AreEqual("SteelSword", EquipmentSystem.Instance.EquippedWeaponId);
            Assert.AreEqual(0, hero.CountItem(heroId, "SteelSword"));
        }

        [Test]
        public void TryUnequipToHeroBag_ReturnsItemToBag()
        {
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            Assert.IsTrue(hero.TryAddItem(heroId, "SteelSword", 1));
            Assert.IsTrue(
                EquipmentHeroBagEquipBridge.TryEquipFromHeroBag("SteelSword", 0, out string equipMessage),
                equipMessage);

            Assert.IsTrue(EquipmentHeroBagEquipBridge.TryUnequipToHeroBag(EquipmentSlot.Weapon, out _));
            Assert.IsTrue(string.IsNullOrWhiteSpace(EquipmentSystem.Instance.EquippedWeaponId));
            Assert.AreEqual(1, hero.CountItem(heroId, "SteelSword"));
        }
    }
}
