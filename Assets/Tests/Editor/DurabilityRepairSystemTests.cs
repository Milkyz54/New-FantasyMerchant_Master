using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DurabilityRepairSystemTests
    {
        private GameObject _host;
        private LedgerSystem _ledger;

        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
            EquipmentDurabilityStore.ClearForTests();
            EquipmentDurabilitySaveBridge.ClearSaved();
            DurabilityRepairSystem.ClearInstanceForTests();
            EquipmentUpgradeSystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            HeroInventorySystem.ClearInstanceForTests();
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();

            _host = new GameObject("RepairTestHost");
            EquipmentIntegrationTestHost.AddEquipmentSystem(_host);
            _host.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
            EquipmentIntegrationTestHost.AddMerchantInventory(_host);
            _host.AddComponent<WardrobeSystem>().RegisterInstanceForEditModeTests();
            _host.AddComponent<EquipmentUpgradeSystem>().RegisterInstanceForEditModeTests();
            _host.AddComponent<DurabilityRepairSystem>().RegisterInstanceForEditModeTests();
            _ledger = EquipmentIntegrationTestHost.AddLedgerWithGold(_host, 500);
            HeroProgressionDataCatalog.EnsureLoaded();

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            HeroInventorySystem.Instance.TryAddItem(heroId, "SteelSword", 1);
            EquipmentDurabilityStore.ApplyWear("SteelSword", 50);
            InventorySystem merchant = InventorySystem.Instance;
            merchant.AddItem(EquipmentDurabilityRules.IronOreItemId, 10);
            merchant.AddItem(EquipmentDurabilityRules.StoneOreItemId, 10);
        }

        [TearDown]
        public void TearDown()
        {
            DurabilityRepairSystem.ClearInstanceForTests();
            EquipmentUpgradeSystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            HeroInventorySystem.ClearInstanceForTests();
            EquipmentIntegrationTestHost.SetInstanceNull(typeof(LedgerSystem));
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();
            Object.DestroyImmediate(_host);
        }

        [Test]
        public void TryRepair_DamagedSword_RestoresDurabilityAndDeductsGold()
        {
            int goldBefore = _ledger.Gold;
            Assert.IsTrue(DurabilityRepairSystem.Instance.TryRepair("SteelSword", out string message), message);
            Assert.AreEqual(100, EquipmentDurabilityStore.GetCurrent("SteelSword"));
            Assert.Less(_ledger.Gold, goldBefore);
        }

        [Test]
        public void TryRepair_FullDurability_Fails()
        {
            EquipmentDurabilityStore.RestoreToMax("SteelSword");
            Assert.IsFalse(DurabilityRepairSystem.Instance.TryRepair("SteelSword", out string message));
            Assert.That(message, Does.Contain("No repair").IgnoreCase);
        }
    }
}
