using FantasyMerchant.Equipment;
using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FarmToolDurabilityRulesTests
    {
        [TearDown]
        public void TearDown()
        {
            EquipmentDurabilityStore.ClearForTests();
        }

        [Test]
        public void ComputeFillRatio_UsesCurrentOverMax()
        {
            EquipmentDurabilityStore.SetCurrent("Hoe", 25);
            Assert.AreEqual(0.25f, FarmToolDurabilityRules.ComputeFillRatio("Hoe"), 0.001f);
        }

        [Test]
        public void IsUsable_FalseAtZero()
        {
            EquipmentDurabilityStore.SetCurrent("Hoe", 0);
            Assert.IsFalse(FarmToolDurabilityRules.IsUsable("Hoe"));
        }

        [Test]
        public void IsLowDurability_TrueBelowThirtyPercent()
        {
            EquipmentDurabilityStore.SetCurrent("Hoe", 29);
            Assert.IsTrue(FarmToolDurabilityRules.IsLowDurability("Hoe"));
        }

        [Test]
        public void ResolveBarColor_OrangeBelowThirtyPercent()
        {
            UnityEngine.Color color = FarmToolDurabilityRules.ResolveBarColor(0.29f);
            Assert.Greater(color.r, color.g);
        }

        [Test]
        public void FormatDetailWarningLine_BrokenAtZero()
        {
            EquipmentDurabilityStore.SetCurrent("Hoe", 0);
            StringAssert.Contains("Broken", FarmToolDurabilityRules.FormatDetailWarningLine("Hoe"));
        }
    }
}
