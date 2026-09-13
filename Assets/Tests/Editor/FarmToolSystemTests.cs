using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>[5b] §A-1 FarmToolSystem — equip facade + LMB dispatch rules.</summary>
    public sealed class FarmToolSystemTests
    {
        [SetUp]
        public void SetUp()
        {
            ActiveFarmToolStore.ResetForTests();
            ItemDatabase.EnsureLoaded();
        }

        [TearDown]
        public void TearDown()
        {
            ActiveFarmToolStore.ResetForTests();
        }

        [Test]
        public void A1_CanDispatchLmb_FalseWhenFishingRodEquipped()
        {
            ActiveFarmToolStore.SetEquipped("FishingRod");
            Assert.IsFalse(FarmToolSystem.CanDispatchLmbWorldAction());
        }

        [Test]
        public void A1_CanDispatchLmb_TrueWhenHoeEquipped()
        {
            ActiveFarmToolStore.SetEquipped("Hoe");
            Assert.IsTrue(FarmToolSystem.CanDispatchLmbWorldAction());
        }

        [Test]
        public void A1_DispatchRules_FishingRodBlocked()
        {
            Assert.IsFalse(FarmToolSystemDispatchRules.CanDispatchLmbForSubType(FarmToolSubType.FishingRod));
            Assert.IsTrue(FarmToolSystemDispatchRules.CanDispatchLmbForSubType(FarmToolSubType.WateringCan));
        }

        [Test]
        public void A1_IsEquippedTool_CaseInsensitive()
        {
            ActiveFarmToolStore.SetEquipped("hoe");
            Assert.IsTrue(FarmToolSystem.IsEquippedTool("Hoe"));
            Assert.IsFalse(FarmToolSystem.IsEquippedTool("Axe"));
        }

        [Test]
        public void A1_ResolveGatherOutcome_WrongToolWhenMismatch()
        {
            ActiveFarmToolStore.SetEquipped("Axe");
            Assert.AreEqual(FarmGatherOutcome.WrongTool, FarmToolSystem.ResolveEquippedGatherOutcome("Shovel"));
        }

        [Test]
        public void A1_TryEquipFromHeroBag_FalseForNonTool()
        {
            Assert.IsFalse(FarmToolSystem.TryEquipFromHeroBag("WoodLog"));
        }
    }
}
