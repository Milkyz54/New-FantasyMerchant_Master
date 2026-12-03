using System;
using System.IO;
using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 WEATHER-HUD-1 — the HUD said "-- Unknown" during a forced Storm because the label switch
    /// had no case for Storm or Rainy. These tests fail if any WeatherType loses its label again.
    /// </summary>
    public class WeatherHudLabelV9Tests
    {
        [Test]
        public void EveryWeatherType_HasARealLabel()
        {
            foreach (WeatherType weather in (WeatherType[])Enum.GetValues(typeof(WeatherType)))
            {
                string label = WeatherHudLabelRules.Format(weather);
                Assert.IsFalse(
                    string.IsNullOrWhiteSpace(label),
                    "No HUD label for WeatherType." + weather);
                Assert.AreNotEqual(
                    WeatherHudLabelRules.UnknownLabel,
                    label,
                    "WeatherType." + weather + " falls through to the unknown label; add a case.");
            }
        }

        [Test]
        public void StormAndRainy_AreTheOnesThatWereMissing()
        {
            Assert.AreEqual("Storm", WeatherHudLabelRules.Format(WeatherType.Storm));
            Assert.AreEqual("Rainy", WeatherHudLabelRules.Format(WeatherType.Rainy));
        }

        [Test]
        public void MultiWordTypes_ReadAsTwoWords()
        {
            Assert.AreEqual("Heavy Rain", WeatherHudLabelRules.Format(WeatherType.HeavyRain));
            Assert.AreEqual("Steady Rain", WeatherHudLabelRules.Format(WeatherType.SteadyRain));
        }

        [Test]
        public void SeasonWeatherHud_ReadsItsLabelFromTheseRules()
        {
            string src = File.ReadAllText("Assets/Scripts/UI/SeasonWeatherHUD.cs");
            StringAssert.Contains(
                "WeatherHudLabelRules.Format(",
                src,
                "SeasonWeatherHUD grew its own weather switch again; these tests no longer cover the HUD.");
        }
    }
}
