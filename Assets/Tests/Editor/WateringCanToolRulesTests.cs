using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>B-1a: rare + common watering-can id rules.</summary>
    public sealed class WateringCanToolRulesTests
    {
        [Test]
        public void IsWateringCanItemId_TrueForCommonAndRare()
        {
            Assert.IsTrue(WateringCanToolRules.IsWateringCanItemId(FarmToolItemDbRules.WateringCanCommonId));
            Assert.IsTrue(WateringCanToolRules.IsWateringCanItemId(FarmToolItemDbRules.WateringCanRareId));
            Assert.IsTrue(WateringCanToolRules.IsWateringCanItemId("rarewateringcan"));
        }

        [Test]
        public void IsWateringCanItemId_FalseForOtherTools()
        {
            Assert.IsFalse(WateringCanToolRules.IsWateringCanItemId("Hoe"));
            Assert.IsFalse(WateringCanToolRules.IsWateringCanItemId(""));
            Assert.IsFalse(WateringCanToolRules.IsWateringCanItemId(null));
        }

        [Test]
        public void FarmToolEquipRules_AcceptsRareWateringCan()
        {
            Assert.IsTrue(FarmToolEquipRules.IsEquippableFarmTool(FarmToolItemDbRules.WateringCanRareId));
        }

        [Test]
        public void ActiveWateringRules_AcceptsRareEquippedId()
        {
            Assert.IsTrue(ActiveWateringRules.IsWateringCanEquipped(FarmToolItemDbRules.WateringCanRareId));
        }
    }
}
