using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class SeasonalCropRulesTests
    {
        [Test]
        public void Planting_Tomato_Winter_IsDenied()
        {
            bool denied = SeasonalCropPlantingRules.TryGetDenialMessage(
                "Tomato",
                "Summer|Rainy",
                SeasonType.Winter,
                WeatherType.Sunny,
                "Tomato",
                out string message);

            Assert.IsTrue(denied);
            Assert.That(message, Does.Contain("winter"));
        }

        [Test]
        public void Planting_Tomato_Summer_IsAllowed()
        {
            bool denied = SeasonalCropPlantingRules.TryGetDenialMessage(
                "Tomato",
                "Summer|Rainy",
                SeasonType.Summer,
                WeatherType.Sunny,
                "Tomato",
                out _);

            Assert.IsFalse(denied);
        }

        [Test]
        public void Planting_MagicFruit_RainySummer_RequiresSunnyDay()
        {
            bool denied = SeasonalCropPlantingRules.TryGetDenialMessage(
                SeasonalCropPlantingRules.MagicFruitCropId,
                "Summer",
                SeasonType.Summer,
                WeatherType.SteadyRain,
                "Magic Fruit",
                out string message);

            Assert.IsTrue(denied);
            Assert.That(message, Does.Contain("sunny"));
        }

        [Test]
        public void Planting_MagicFruit_SunnySummer_IsAllowed()
        {
            bool denied = SeasonalCropPlantingRules.TryGetDenialMessage(
                SeasonalCropPlantingRules.MagicFruitCropId,
                "Summer",
                SeasonType.Summer,
                WeatherType.Sunny,
                "Magic Fruit",
                out _);

            Assert.IsFalse(denied);
        }

        [Test]
        public void Growth_Cucumber_Rainy_HasRainBoost()
        {
            Assert.AreEqual(1.25f, SeasonalCropGrowthRules.GetDailyGrowthSpeedMultiplier("Cucumber", SeasonType.Rainy));
        }

        [Test]
        public void Growth_Tomato_Summer_HasSummerBoost()
        {
            Assert.AreEqual(1.2f, SeasonalCropGrowthRules.GetDailyGrowthSpeedMultiplier("Tomato", SeasonType.Summer));
        }

        [Test]
        public void Growth_Lettuce_Winter_HasWinterBoost()
        {
            Assert.AreEqual(1.1f, SeasonalCropGrowthRules.GetDailyGrowthSpeedMultiplier("Lettuce", SeasonType.Winter));
        }

        [Test]
        public void CropCatalog_ParsesSeasonColumn_FromResources()
        {
            CropCatalog.EnsureLoaded();
            Assert.IsTrue(CropCatalog.TryGetByCropId("Tomato", out CropDefinition tomato));
            Assert.AreEqual("Summer|Rainy", tomato.SeasonSpec);
            Assert.IsTrue(CropCatalog.TryGetByCropId("MagicFruit", out CropDefinition magic));
            Assert.AreEqual("Summer", magic.SeasonSpec);
        }
    }
}
