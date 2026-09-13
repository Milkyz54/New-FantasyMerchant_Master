using FantasyMerchant.City;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class CommercialPadApeSabotageBuildingIdBridgeTests
    {
        [Test]
        public void IsCommercialPadBuildingId_IncludesRuntimeMarketHall()
        {
            Assert.IsTrue(CommercialPadApeSabotageBuildingIdBridge.IsCommercialPadBuildingId("CITY_MARKET_HALL"));
            Assert.IsTrue(CommercialPadApeSabotageBuildingIdBridge.IsCommercialPadBuildingId("MARKET_HALL"));
            Assert.IsFalse(CommercialPadApeSabotageBuildingIdBridge.IsCommercialPadBuildingId("HOUSING_TOWER"));
        }

        [Test]
        public void ToDataBuildingId_MapsRuntimeMarketHallToDataId()
        {
            Assert.AreEqual("MARKET_HALL", CommercialPadApeSabotageBuildingIdBridge.ToDataBuildingId("CITY_MARKET_HALL"));
            Assert.AreEqual("AMUSEMENT_PARK", CommercialPadApeSabotageBuildingIdBridge.ToDataBuildingId("AMUSEMENT_PARK"));
        }
    }
}
