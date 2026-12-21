using System;
using FantasyMerchant.Environment;
using FantasyMerchant.House;
using FantasyMerchant.NPC;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// 2026-12-21 weather audit, owner decisions: the TV says what the weather really does instead of a
    /// "market mood" figure no price used, and the hero's HeavyRain line (UI design §19.2) is finally spoken.
    /// </summary>
    public sealed class WeatherNewsAndHeavyRainSpeechV9Tests
    {
        [Test]
        public void HeavyRain_OnTheTv_GivesTheRealNumbers_TheRain_TheKappa_AndTheFungus()
        {
            string line = TVWeatherNewsRules.EffectsLine(WeatherType.HeavyRain, SeasonType.Rainy);
            StringAssert.Contains("walking x0.92", line);
            StringAssert.Contains("farm work stamina x1.10", line);
            StringAssert.Contains("rain waters your crops", line);
            StringAssert.Contains("Kappa", line);
            StringAssert.Contains("Fungicide", line);
            Assert.AreEqual("Weather today: Heavy Rain.", TVWeatherNewsRules.WeatherLine(WeatherType.HeavyRain));
        }

        [Test]
        public void ASunnySummerDay_HasNoWeatherEffect_ButLetsMagicFruitBePlanted()
        {
            string line = TVWeatherNewsRules.EffectsLine(WeatherType.Sunny, SeasonType.Summer);
            StringAssert.Contains("Outdoors: no weather effects.", line);
            StringAssert.Contains("Magic Fruit", line);
            StringAssert.DoesNotContain("Magic Fruit", TVWeatherNewsRules.EffectsLine(WeatherType.Sunny, SeasonType.Winter));
        }

        [Test]
        public void AScorchingDay_SaysTheWateringCanUsesTwoCharges()
        {
            string line = TVWeatherNewsRules.EffectsLine(WeatherType.Scorching, SeasonType.Summer);
            StringAssert.Contains("walking x0.95", line);
            StringAssert.Contains("farm work stamina x1.20", line);
            StringAssert.Contains("Watering uses 2 can charges.", line);
        }

        [Test]
        public void EveryWeather_HasANewsLine_AndNoneTalksAboutTheMarket()
        {
            foreach (WeatherType weather in Enum.GetValues(typeof(WeatherType)))
            {
                foreach (SeasonType season in Enum.GetValues(typeof(SeasonType)))
                {
                    string line = TVWeatherNewsRules.EffectsLine(weather, season);
                    StringAssert.StartsWith("Outdoors:", line, weather + " " + season);
                    StringAssert.DoesNotContain("market", line.ToLowerInvariant());
                    StringAssert.DoesNotContain("visib", line.ToLowerInvariant(), "fog does not hide anything yet; the TV must not say it does");
                }
            }
        }

        [Test]
        public void TheHeroSpeaks_OnceADay_OutdoorsInHeavyRain_AfterTheSceneSettles()
        {
            Assert.IsTrue(HeroSpeechHeavyRainRules.ShouldSpeak(WeatherType.HeavyRain, true, 44, -1, 2f));
            Assert.IsFalse(HeroSpeechHeavyRainRules.ShouldSpeak(WeatherType.HeavyRain, true, 44, 44, 2f), "once a day");
            Assert.IsFalse(HeroSpeechHeavyRainRules.ShouldSpeak(WeatherType.HeavyRain, false, 44, -1, 2f), "not indoors");
            Assert.IsFalse(HeroSpeechHeavyRainRules.ShouldSpeak(WeatherType.SteadyRain, true, 44, -1, 2f));
            Assert.IsFalse(HeroSpeechHeavyRainRules.ShouldSpeak(WeatherType.HeavyRain, true, 44, -1, 0.5f), "not while the scene loads");
            Assert.IsTrue(HeroSpeechHeavyRainRules.ShouldSpeak(WeatherType.HeavyRain, true, 45, 44, 2f), "the next heavy-rain day again");
        }

        [Test]
        public void TheHeavyRainLines_AreInThePool_ForEveryHero()
        {
            Assert.IsTrue(HeroSpeechPoolCatalog.TryGetLines(HeroSpeechHeavyRainRules.TriggerId, "Merchant", out string[] lines));
            CollectionAssert.Contains(lines, "Rain this heavy... the Kappa might appear.");
            CollectionAssert.Contains(HeroSpeechPoolCoverageRules.RequiredGeneralTriggers, HeroSpeechHeavyRainRules.TriggerId);
        }
    }
}
