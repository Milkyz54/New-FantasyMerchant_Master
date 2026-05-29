using FantasyMerchant.Fishing;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class LakeFishFoodUseRulesTests
    {
        [Test]
        public void IsFishFood_RecognizesNolandFishFoodIds()
        {
            Assert.IsTrue(LakeFishFoodUseRules.IsFishFood(LakeFishFoodUseRules.FishFoodCommonId));
            Assert.IsTrue(LakeFishFoodUseRules.IsFishFood(LakeFishFoodUseRules.FishFoodSpecialId));
            Assert.IsFalse(LakeFishFoodUseRules.IsFishFood("NolandBaitBasic"));
        }
    }
}
