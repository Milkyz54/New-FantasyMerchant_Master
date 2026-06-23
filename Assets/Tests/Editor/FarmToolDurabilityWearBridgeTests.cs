using FantasyMerchant.Equipment;
using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FarmToolDurabilityWearBridgeTests
    {
        [TearDown]
        public void TearDown()
        {
            EquipmentDurabilityStore.ClearForTests();
            ActiveFarmToolStore.ResetForTests();
        }

        [Test]
        public void ShouldRefreshHandSlot_TrueWhenEquippedToolWorn()
        {
            ActiveFarmToolStore.SetEquipped("Hoe");
            Assert.IsTrue(FarmToolDurabilityWearBridge.ShouldRefreshHandSlot("Hoe"));
        }

        [Test]
        public void ShouldRefreshHandSlot_FalseWhenDifferentToolEquipped()
        {
            ActiveFarmToolStore.SetEquipped("Axe");
            Assert.IsFalse(FarmToolDurabilityWearBridge.ShouldRefreshHandSlot("Hoe"));
        }

        [Test]
        public void ApplyWear_UpdatesStoreToZero()
        {
            EquipmentDurabilityStore.SetCurrent("Hoe", 1);
            FarmToolDurabilityWearBridge.ApplyWear("Hoe", 1);
            Assert.AreEqual(0, EquipmentDurabilityStore.GetCurrent("Hoe"));
        }
    }
}
