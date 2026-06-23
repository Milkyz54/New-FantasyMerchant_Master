using FantasyMerchant.Farm;
using FantasyMerchant.Environment;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WateringCanSeasonalChargeRulesTests
    {
        [Test]
        public void ResolveChargeCost_CommonScorching_IsDouble()
        {
            int cost = WateringCanSeasonalChargeRules.ResolveChargeCost(
                SeasonType.Summer,
                WeatherType.Scorching,
                "WateringCan");
            Assert.AreEqual(2, cost);
        }

        [Test]
        public void ResolveChargeCost_RareSummerScorching_IsSingle()
        {
            int cost = WateringCanSeasonalChargeRules.ResolveChargeCost(
                SeasonType.Summer,
                WeatherType.Scorching,
                "RareWateringCan");
            Assert.AreEqual(1, cost);
        }

        [Test]
        public void ResolveChargeCost_RareWinterScorching_StillDouble()
        {
            int cost = WateringCanSeasonalChargeRules.ResolveChargeCost(
                SeasonType.Winter,
                WeatherType.Scorching,
                "RareWateringCan");
            Assert.AreEqual(2, cost);
        }
    }
}
