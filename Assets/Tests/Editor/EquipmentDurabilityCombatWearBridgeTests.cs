using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EquipmentDurabilityCombatWearBridgeTests
    {
        private static readonly string HeadAndRingsKey = "fm.hero5slot." + HeroProgressionRules.MerchantHeroId;

        private GameObject _host;
        private string _storedHeadAndRings;
        private string _storedDurability;

        [SetUp]
        public void SetUp()
        {
            // These tests wear a helmet and two rings on the player's real save; put back what was there.
            _storedHeadAndRings = PlayerPrefs.GetString(HeadAndRingsKey, null);
            _storedDurability = PlayerPrefs.GetString(EquipmentDurabilitySaveBridge.PlayerPrefsKey, null);
            HeroProgressionDataCatalog.EnsureLoaded();
            EquipmentDurabilityStore.ClearForTests();
            HeroFiveSlotEquipmentStore.ClearForTests();
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();

            _host = new GameObject("DurabilityWearBridgeHost");
            EquipmentIntegrationTestHost.AddMerchantInventory(_host);
            EquipmentIntegrationTestHost.AddEquipmentSystem(_host).EnsureEquipDataLoaded();
        }

        [TearDown]
        public void TearDown()
        {
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();
            Object.DestroyImmediate(_host);
            PutBack(HeadAndRingsKey, _storedHeadAndRings);
            PutBack(EquipmentDurabilitySaveBridge.PlayerPrefsKey, _storedDurability);
            PlayerPrefs.Save();
            HeroFiveSlotEquipmentStore.ClearForTests();
            EquipmentDurabilityStore.ClearForTests();
        }

        private static void PutBack(string key, string stored)
        {
            if (string.IsNullOrEmpty(stored))
            {
                PlayerPrefs.DeleteKey(key);
            }
            else
            {
                PlayerPrefs.SetString(key, stored);
            }
        }

        [Test]
        public void ApplyWeaponAttackWear_ReducesEquippedWeaponDurability()
        {
            InventorySystem.Instance.AddItem("SteelSword", 1);
            Assert.IsTrue(EquipmentSystem.Instance.Equip("SteelSword"));
            EquipmentDurabilityStore.RestoreToMax("SteelSword");

            EquipmentDurabilityCombatWearBridge.ApplyWeaponAttackWear();

            Assert.Less(EquipmentDurabilityStore.GetCurrent("SteelSword"), 100);
        }

        [Test]
        public void ApplyHeadHitWear_ReducesEquippedHeadDurability()
        {
            HeroFiveSlotEquipmentStore.SetEquipped(
                HeroProgressionRules.MerchantHeroId, EquipmentFiveSlotKind.Head, "AR-MC01");
            EquipmentDurabilityStore.RestoreToMax("AR-MC01");

            EquipmentDurabilityCombatWearBridge.ApplyHeadHitWear();

            Assert.Less(EquipmentDurabilityStore.GetCurrent("AR-MC01"), 100);
        }

        [Test]
        public void ApplyRingPassiveWear_ReducesBothEquippedRings()
        {
            HeroFiveSlotEquipmentStore.SetEquipped(
                HeroProgressionRules.MerchantHeroId, EquipmentFiveSlotKind.RingLeft, "RG-MC01");
            HeroFiveSlotEquipmentStore.SetEquipped(
                HeroProgressionRules.MerchantHeroId, EquipmentFiveSlotKind.RingRight, "RG-MC02");
            EquipmentDurabilityStore.RestoreToMax("RG-MC01");
            EquipmentDurabilityStore.RestoreToMax("RG-MC02");

            EquipmentDurabilityCombatWearBridge.ApplyRingPassiveWear();

            Assert.Less(EquipmentDurabilityStore.GetCurrent("RG-MC01"), 100);
            Assert.Less(EquipmentDurabilityStore.GetCurrent("RG-MC02"), 100);
        }
    }
}
