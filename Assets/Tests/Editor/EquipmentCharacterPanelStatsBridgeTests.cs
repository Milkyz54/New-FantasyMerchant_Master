using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EquipmentCharacterPanelStatsBridgeTests
    {
        private GameObject _host;

        [SetUp]
        public void SetUp()
        {
            EquipmentUpgradeTierStore.ClearForTests();
            EquipmentDefenseDamageBridge.IgnoreWornGearForTests = true;
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();
            _host = new GameObject("CharPanelStatsHost");
            EquipmentIntegrationTestHost.AddEquipmentSystem(_host);
            InventorySystem inv = EquipmentIntegrationTestHost.AddMerchantInventory(_host);
            EquipmentSystem.Instance.EnsureEquipDataLoaded();
            inv.AddItem("SteelSword", 1);
        }

        [TearDown]
        public void TearDown()
        {
            EquipmentDefenseDamageBridge.IgnoreWornGearForTests = false;
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();
            Object.DestroyImmediate(_host);
        }

        [Test]
        public void BuildSummaryBlock_EmptySlots_ShowsZeroAtkDef()
        {
            string block = EquipmentCharacterPanelStatsBridge.BuildSummaryBlock();
            Assert.That(block, Does.Contain("ATK 0"));
            Assert.That(block, Does.Contain("DEF 0"));
            Assert.That(block, Does.Not.Contain("Weapon:"));
            Assert.That(block, Does.Not.Contain("Armor:"));
        }

        [Test]
        public void BuildSummaryBlock_EquippedWeapon_IncludesAtk()
        {
            EquipmentSystem.Instance.Equip("SteelSword");
            string block = EquipmentCharacterPanelStatsBridge.BuildSummaryBlock();
            Assert.That(block, Does.Contain("ATK"));
            Assert.That(block, Does.Not.Contain("Weapon: (empty)"));
        }
    }
}
