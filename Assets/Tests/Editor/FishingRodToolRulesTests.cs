using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Fishing;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FishingRodToolRulesTests
    {
        [Test]
        public void IsFishingRodItemId_TrueForCommonAndRare()
        {
            Assert.IsTrue(FishingRodToolRules.IsFishingRodItemId(FarmFishingRodItemDbRules.CommonRodId));
            Assert.IsTrue(FishingRodToolRules.IsFishingRodItemId(FarmFishingRodItemDbRules.RareRodId));
        }

        [Test]
        public void IsFishingRodItemId_FalseForOtherTools()
        {
            Assert.IsFalse(FishingRodToolRules.IsFishingRodItemId("Hoe"));
            Assert.IsFalse(FishingRodToolRules.IsFishingRodItemId(""));
        }

        [Test]
        public void FarmToolEquipRules_AcceptsFishingRod()
        {
            Assert.IsTrue(FarmToolEquipRules.IsEquippableFarmTool(FarmFishingRodItemDbRules.CommonRodId));
            Assert.IsTrue(FarmToolEquipRules.IsEquippableFarmTool(FarmFishingRodItemDbRules.RareRodId));
        }
    }
}
