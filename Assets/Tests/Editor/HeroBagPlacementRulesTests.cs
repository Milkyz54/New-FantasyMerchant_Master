using FantasyMerchant.Inventory;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class HeroBagPlacementRulesTests
    {
        [Test]
        public void IsPlaceEligible_FarmPlotToken_ReturnsTrue()
        {
            Assert.IsTrue(HeroBagPlacementRules.IsPlaceEligible("FP001"));
        }

        [Test]
        public void IsPlaceEligible_Empty_ReturnsFalse()
        {
            Assert.IsFalse(HeroBagPlacementRules.IsPlaceEligible(string.Empty));
            Assert.IsFalse(HeroBagPlacementRules.IsPlaceEligible(null));
        }
    }
}
