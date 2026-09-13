using FantasyMerchant.City;
using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class CommercialPadApeSabotageRulesTests
    {
        [Test]
        public void IsCommercialPadBuildingId_AllowsAmusementAndMarketHallOnly()
        {
            Assert.IsTrue(CommercialPadApeSabotageRules.IsCommercialPadBuildingId("AMUSEMENT_PARK"));
            Assert.IsTrue(CommercialPadApeSabotageRules.IsCommercialPadBuildingId("MARKET_HALL"));
            Assert.IsTrue(CommercialPadApeSabotageRules.IsCommercialPadBuildingId("CITY_MARKET_HALL"));
            Assert.IsFalse(CommercialPadApeSabotageRules.IsCommercialPadBuildingId("HOUSING_TOWER"));
            Assert.IsFalse(CommercialPadApeSabotageRules.IsCommercialPadBuildingId(""));
        }

        [Test]
        public void IsOnCommercialBuildingPad_MatchesBuildingPadCenter()
        {
            Vector3 padCenter = CityIndoorCommercialZoneLayoutRules.ZoneCenter
                + CityIndoorCommercialZoneLayoutRules.BuildingPadLocalOffset;
            Assert.IsTrue(CommercialPadApeSabotageRules.IsOnCommercialBuildingPad(padCenter));
            Assert.IsFalse(CommercialPadApeSabotageRules.IsOnCommercialBuildingPad(Vector3.zero));
        }
    }
}
