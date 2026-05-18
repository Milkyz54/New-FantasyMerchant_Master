using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class SeasonalWateringRulesTests
    {
        [Test]
        public void WeatherAutoWaters_RainTypes_ReturnTrue()
        {
            Assert.IsTrue(SeasonalWateringRules.WeatherAutoWaters(WeatherType.Drizzle));
            Assert.IsTrue(SeasonalWateringRules.WeatherAutoWaters(WeatherType.SteadyRain));
            Assert.IsTrue(SeasonalWateringRules.WeatherAutoWaters(WeatherType.HeavyRain));
            Assert.IsFalse(SeasonalWateringRules.WeatherAutoWaters(WeatherType.Sunny));
        }

        [Test]
        public void WateringCanChargeCost_Scorching_IsTwo()
        {
            Assert.AreEqual(2, SeasonalWateringRules.WateringCanChargeCost(WeatherType.Scorching));
            Assert.AreEqual(1, SeasonalWateringRules.WateringCanChargeCost(WeatherType.Sunny));
        }

        [Test]
        public void GetDryDayGrowthScale_SummerFirstDryDay_IsHalf()
        {
            Assert.AreEqual(0.5f, SeasonalWateringRules.GetDryDayGrowthScale(SeasonType.Summer, 1));
            Assert.AreEqual(0f, SeasonalWateringRules.GetDryDayGrowthScale(SeasonType.Summer, 2));
        }

        [Test]
        public void ShouldEnterWilt_OnlySummerAfterTwoDryDays()
        {
            Assert.IsFalse(SeasonalWateringRules.ShouldEnterWilt(SeasonType.Rainy, 2));
            Assert.IsTrue(SeasonalWateringRules.ShouldEnterWilt(SeasonType.Summer, 2));
        }
    }
}
