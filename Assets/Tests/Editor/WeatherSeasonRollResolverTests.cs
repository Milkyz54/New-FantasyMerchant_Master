using FantasyMerchant.Environment;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class WeatherSeasonRollResolverTests
    {
        [Test]
        public void Summer_BoundaryRolls_MatchDocWeights()
        {
            Assert.AreEqual(WeatherType.Sunny, WeatherSeasonRollResolver.Resolve(SeasonType.Summer, 0));
            Assert.AreEqual(WeatherType.Sunny, WeatherSeasonRollResolver.Resolve(SeasonType.Summer, 49));
            Assert.AreEqual(WeatherType.Cloudy, WeatherSeasonRollResolver.Resolve(SeasonType.Summer, 50));
            Assert.AreEqual(WeatherType.Cloudy, WeatherSeasonRollResolver.Resolve(SeasonType.Summer, 74));
            Assert.AreEqual(WeatherType.Scorching, WeatherSeasonRollResolver.Resolve(SeasonType.Summer, 75));
            Assert.AreEqual(WeatherType.Scorching, WeatherSeasonRollResolver.Resolve(SeasonType.Summer, 89));
            Assert.AreEqual(WeatherType.Foggy, WeatherSeasonRollResolver.Resolve(SeasonType.Summer, 90));
            Assert.AreEqual(WeatherType.Foggy, WeatherSeasonRollResolver.Resolve(SeasonType.Summer, 99));
        }

        [Test]
        public void Rainy_BoundaryRolls_MatchDocWeights()
        {
            Assert.AreEqual(WeatherType.Sunny, WeatherSeasonRollResolver.Resolve(SeasonType.Rainy, 0));
            Assert.AreEqual(WeatherType.Sunny, WeatherSeasonRollResolver.Resolve(SeasonType.Rainy, 4));
            Assert.AreEqual(WeatherType.Cloudy, WeatherSeasonRollResolver.Resolve(SeasonType.Rainy, 5));
            Assert.AreEqual(WeatherType.Cloudy, WeatherSeasonRollResolver.Resolve(SeasonType.Rainy, 14));
            Assert.AreEqual(WeatherType.Drizzle, WeatherSeasonRollResolver.Resolve(SeasonType.Rainy, 15));
            Assert.AreEqual(WeatherType.Drizzle, WeatherSeasonRollResolver.Resolve(SeasonType.Rainy, 49));
            Assert.AreEqual(WeatherType.SteadyRain, WeatherSeasonRollResolver.Resolve(SeasonType.Rainy, 50));
            Assert.AreEqual(WeatherType.SteadyRain, WeatherSeasonRollResolver.Resolve(SeasonType.Rainy, 74));
            Assert.AreEqual(WeatherType.HeavyRain, WeatherSeasonRollResolver.Resolve(SeasonType.Rainy, 75));
            Assert.AreEqual(WeatherType.HeavyRain, WeatherSeasonRollResolver.Resolve(SeasonType.Rainy, 89));
            Assert.AreEqual(WeatherType.Drizzle, WeatherSeasonRollResolver.Resolve(SeasonType.Rainy, 90));
            Assert.AreEqual(WeatherType.Drizzle, WeatherSeasonRollResolver.Resolve(SeasonType.Rainy, 99));
        }

        [Test]
        public void Winter_BoundaryRolls_MatchDocWeights()
        {
            Assert.AreEqual(WeatherType.Sunny, WeatherSeasonRollResolver.Resolve(SeasonType.Winter, 0));
            Assert.AreEqual(WeatherType.Sunny, WeatherSeasonRollResolver.Resolve(SeasonType.Winter, 9));
            Assert.AreEqual(WeatherType.Cloudy, WeatherSeasonRollResolver.Resolve(SeasonType.Winter, 10));
            Assert.AreEqual(WeatherType.Cloudy, WeatherSeasonRollResolver.Resolve(SeasonType.Winter, 29));
            Assert.AreEqual(WeatherType.Foggy, WeatherSeasonRollResolver.Resolve(SeasonType.Winter, 30));
            Assert.AreEqual(WeatherType.Foggy, WeatherSeasonRollResolver.Resolve(SeasonType.Winter, 64));
            Assert.AreEqual(WeatherType.Brisk, WeatherSeasonRollResolver.Resolve(SeasonType.Winter, 65));
            Assert.AreEqual(WeatherType.Brisk, WeatherSeasonRollResolver.Resolve(SeasonType.Winter, 84));
            Assert.AreEqual(WeatherType.Freezing, WeatherSeasonRollResolver.Resolve(SeasonType.Winter, 85));
            Assert.AreEqual(WeatherType.Freezing, WeatherSeasonRollResolver.Resolve(SeasonType.Winter, 99));
        }

        [Test]
        public void RollPercent_ClampsOutOfRange()
        {
            Assert.AreEqual(WeatherSeasonRollResolver.Resolve(SeasonType.Summer, 0), WeatherSeasonRollResolver.Resolve(SeasonType.Summer, -5));
            Assert.AreEqual(WeatherSeasonRollResolver.Resolve(SeasonType.Summer, 99), WeatherSeasonRollResolver.Resolve(SeasonType.Summer, 200));
        }
    }
}
