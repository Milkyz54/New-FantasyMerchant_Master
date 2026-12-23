using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Ambient;
using FantasyMerchant.Environment;
using FantasyMerchant.House;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WeatherSkyRulesTests
    {
        private const int Year = 120;

        [Test]
        public void EverySky_ComesUpInAYear_AndBelongsToItsWeather()
        {
            var seen = new HashSet<SkyKind>();
            foreach (WeatherType weather in Enum.GetValues(typeof(WeatherType)))
                for (int day = 0; day < Year; day++) seen.Add(WeatherSkyRules.Of(weather, day));
            CollectionAssert.AreEquivalent(Enum.GetValues(typeof(SkyKind)).Cast<SkyKind>(), seen);

            for (int day = 0; day < Year; day++)
            {
                Assert.That(WeatherSkyRules.Of(WeatherType.HeavyRain, day), Is.EqualTo(SkyKind.HeavyRain).Or.EqualTo(SkyKind.Storm));
                Assert.That(WeatherSkyRules.Of(WeatherType.Foggy, day), Is.EqualTo(SkyKind.ThinFog).Or.EqualTo(SkyKind.ThickFog));
                Assert.That(WeatherSkyRules.Of(WeatherType.Freezing, day), Is.EqualTo(SkyKind.Cold).Or.EqualTo(SkyKind.LightSnow).Or.EqualTo(SkyKind.HeavySnow));
                Assert.AreEqual(SkyKind.Sunny, WeatherSkyRules.Of(WeatherType.Sunny, day));
            }
        }

        [Test]
        public void TheSameDay_AlwaysShowsTheSameSky_AndLeavesTheGameDiceAlone()
        {
            UnityEngine.Random.InitState(5);
            var before = UnityEngine.Random.state;
            for (int day = 0; day < Year; day++)
                Assert.AreEqual(WeatherSkyRules.Of(WeatherType.Freezing, day), WeatherSkyRules.Of(WeatherType.Freezing, day));
            Assert.AreEqual(before, UnityEngine.Random.state);
        }

        [Test]
        public void EverySky_HasAName_APicture_AndWordsForTheTownsfolk()
        {
            var names = new HashSet<string>();
            var pictures = new HashSet<string>();
            foreach (SkyKind sky in Enum.GetValues(typeof(SkyKind)))
            {
                string name = WeatherHudLabelRules.Format(sky), picture = SeasonWeatherHUD.PictureOf(sky);
                Assert.IsTrue(names.Add(name) && name != WeatherHudLabelRules.UnknownLabel, sky + " has no name of its own");
                Assert.IsTrue(pictures.Add(picture), sky + " shares its picture");
                Assert.IsNotNull(PixelUi.Picture(picture), picture);
                StringAssert.Contains(name, TVWeatherNewsRules.WeatherLine(sky));
                for (int i = 0; i < 6; i++) Assert.IsNotEmpty(MarketChatter.Pick(WeatherType.Sunny, sky, SeasonType.Summer, false, i));
            }
        }
    }
}
