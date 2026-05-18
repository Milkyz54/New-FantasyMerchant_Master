using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class SeasonalFungusRulesTests
    {
        [Test]
        public void InfectionChance_Is30_Or50WhenAnyFungus()
        {
            Assert.AreEqual(30, SeasonalFungusRules.GetInfectionChancePercent(false));
            Assert.AreEqual(50, SeasonalFungusRules.GetInfectionChancePercent(true));
        }

        [Test]
        public void RollInfects_RespectsThreshold()
        {
            Assert.IsTrue(SeasonalFungusRules.RollInfects(29, 30));
            Assert.IsFalse(SeasonalFungusRules.RollInfects(30, 30));
        }

        [Test]
        public void GetSeverityForDays_MatchesDocStages()
        {
            Assert.AreEqual(FungusSeverity.None, SeasonalFungusRules.GetSeverityForDays(0));
            Assert.AreEqual(FungusSeverity.Initial, SeasonalFungusRules.GetSeverityForDays(1));
            Assert.AreEqual(FungusSeverity.Initial, SeasonalFungusRules.GetSeverityForDays(2));
            Assert.AreEqual(FungusSeverity.Spreading, SeasonalFungusRules.GetSeverityForDays(3));
            Assert.AreEqual(FungusSeverity.Spreading, SeasonalFungusRules.GetSeverityForDays(4));
            Assert.AreEqual(FungusSeverity.Severe, SeasonalFungusRules.GetSeverityForDays(5));
        }

        [Test]
        public void ScaleYield_Spreading_IsHalfMinimumOne()
        {
            Assert.AreEqual(2, SeasonalFungusRules.ScaleYield(4, FungusSeverity.Spreading));
            Assert.AreEqual(1, SeasonalFungusRules.ScaleYield(1, FungusSeverity.Spreading));
        }

        [Test]
        public void FungusWeatherDayTracker_CapturesBeforeRoll()
        {
            FungusWeatherDayTracker.CaptureBeforeWeatherRoll(WeatherType.HeavyRain);
            Assert.AreEqual(WeatherType.HeavyRain, FungusWeatherDayTracker.PreviousDayEndWeather);
        }

        [Test]
        public void FungusOnlyAppliesInRainySeason()
        {
            Assert.IsTrue(SeasonalFungusRules.IsRainySeasonFungusContext(SeasonType.Rainy));
            Assert.IsFalse(SeasonalFungusRules.IsRainySeasonFungusContext(SeasonType.Summer));
        }
    }
}
