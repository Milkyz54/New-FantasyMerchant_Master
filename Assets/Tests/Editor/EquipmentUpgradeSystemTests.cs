using System.Reflection;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EquipmentUpgradeSystemTests
    {
        private GameObject _host;
        private LedgerSystem _ledger;

        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
            ResetStaticInstance(typeof(EquipmentSystem));
            EquipmentUpgradeSystem.ClearInstanceForTests();
            EquipmentUpgradeCombatBonusBridge.ResetForTests();
            EquipmentUpgradeSaveBridge.ClearSaved();
            WardrobeSystem.ClearInstanceForTests();
            HeroInventorySystem.ClearInstanceForTests();

            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();

            _host = new GameObject("EquipUpgradeHost");
            EquipmentIntegrationTestHost.AddEquipmentSystem(_host);
            _host.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
            _host.AddComponent<WardrobeSystem>().RegisterInstanceForEditModeTests();
            _host.AddComponent<EquipmentUpgradeSystem>().RegisterInstanceForEditModeTests();
            _ledger = EquipmentIntegrationTestHost.AddLedgerWithGold(_host, 1000);
            HeroProgressionDataCatalog.EnsureLoaded();
        }

        [TearDown]
        public void TearDown()
        {
            EquipmentUpgradeSystem.ClearInstanceForTests();
            EquipmentUpgradeCombatBonusBridge.ResetForTests();
            EquipmentUpgradeSaveBridge.ClearSaved();
            WardrobeSystem.ClearInstanceForTests();
            HeroInventorySystem.ClearInstanceForTests();
            EquipmentIntegrationTestHost.SetInstanceNull(typeof(LedgerSystem));
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();
            Object.DestroyImmediate(_host);
        }

        private static void ResetStaticInstance(System.Type type)
        {
            PropertyInfo inst = type.GetProperty(
                "Instance",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            inst?.SetValue(null, null);
        }

        [Test]
        public void TryUpgrade_SteelSwordInHeroBag_IncrementsTierAndDeductsGold()
        {
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(heroId, "SteelSword", 1));

            int goldBefore = _ledger.Gold;

            EquipmentUpgradeSystem upgrade = EquipmentUpgradeSystem.Instance;
            Assert.IsTrue(upgrade.TryUpgrade("SteelSword", out string message), message);
            Assert.AreEqual(1, upgrade.GetTier("SteelSword"));
            Assert.AreEqual(goldBefore - 50, _ledger.Gold);
            Assert.IsTrue(message.Contains("+1"));
        }

        [Test]
        public void TryUpgrade_WithoutItemInBagOrWardrobe_Fails()
        {
            EquipmentUpgradeSystem upgrade = EquipmentUpgradeSystem.Instance;
            Assert.IsFalse(upgrade.TryUpgrade("SteelSword", out string message));
            Assert.IsTrue(message.Contains("hero bag", System.StringComparison.OrdinalIgnoreCase));
        }
    }
}
