using FantasyMerchant.Map;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class CoachMarkTradeZoneAdvanceRulesTests
    {
        [Test]
        public void TradeZone_CityIndoorScene_Counts()
        {
            Assert.IsTrue(CoachMarkTradeZoneAdvanceRules.IsInTradeZoneContext(
                CityNavContext.CityIndoorSceneName,
                ZoneType.Path));
        }

        [Test]
        public void TradeZone_MainFarmZone_DoesNotCount()
        {
            Assert.IsFalse(CoachMarkTradeZoneAdvanceRules.IsInTradeZoneContext(
                CityNavContext.MainSceneName,
                ZoneType.Farm));
        }

        [Test]
        public void TradeZone_CityZoneOnAnyScene_Counts()
        {
            Assert.IsTrue(CoachMarkTradeZoneAdvanceRules.IsInTradeZoneContext(
                CityNavContext.MainSceneName,
                ZoneType.City));
        }
    }
}
