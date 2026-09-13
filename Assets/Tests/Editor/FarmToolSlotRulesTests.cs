using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>[5b] §A-2 FarmToolSlot — hand slot rules on hero bag [I].</summary>
    public sealed class FarmToolSlotRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            ActiveFarmToolStore.ResetForTests();
            ActiveSeedStore.ResetForTests();
        }

        [TearDown]
        public void TearDown()
        {
            ActiveFarmToolStore.ResetForTests();
            ActiveSeedStore.ResetForTests();
        }

        [Test]
        public void A2_ResolveActiveSlot_SeedWhenEquipped()
        {
            ActiveSeedStore.SetEquipped("TomatoSeed");
            Assert.IsTrue(FarmToolSlotRules.TryResolveActiveSlot(out FarmToolSlotState state));
            Assert.IsTrue(state.IsSeed);
            Assert.AreEqual("TomatoSeed", state.ItemId);
        }

        [Test]
        public void A2_ResolveActiveSlot_ToolWhenEquipped()
        {
            ActiveFarmToolStore.SetEquipped("Hoe");
            Assert.IsTrue(FarmToolSlotRules.TryResolveActiveSlot(out FarmToolSlotState state));
            Assert.IsFalse(state.IsSeed);
            Assert.AreEqual("Hoe", state.ItemId);
        }

        [Test]
        public void A2_ResolveActiveSlot_SeedPriorityWhenBothSet()
        {
            ActiveFarmToolStore.SetEquipped("Axe");
            ActiveSeedStore.SetEquipped("TomatoSeed");
            Assert.IsTrue(FarmToolSlotRules.TryResolveActiveSlot(out FarmToolSlotState state));
            Assert.IsTrue(state.IsSeed);
        }

        [Test]
        public void A2_FormatStatusLine_EmptyWhenNone()
        {
            StringAssert.Contains("none", FarmToolSlotRules.FormatStatusLine());
            StringAssert.Contains("RMB", FarmToolSlotRules.FormatStatusLine());
        }

        [Test]
        public void A2_FormatSlotCaption_ToolPrefix()
        {
            string caption = FarmToolSlotRules.FormatSlotCaption(false, "Hoe");
            StringAssert.StartsWith("Tool", caption);
        }
    }
}
