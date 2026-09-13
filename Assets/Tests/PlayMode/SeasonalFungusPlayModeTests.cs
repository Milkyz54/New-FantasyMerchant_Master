using System.Collections;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>PlayMode tab coverage for Phase 5 fungus checkpoints (logic layer; no scene required).</summary>
    public class SeasonalFungusPlayModeTests
    {
        [UnityTest]
        public IEnumerator Checkpoint5a_HeavyRainYesterday_EnablesInfectionCheck()
        {
            FungusWeatherDayTracker.CaptureBeforeWeatherRoll(WeatherType.HeavyRain);
            Assert.IsTrue(SeasonalFungusRules.WasHeavyRainDay(FungusWeatherDayTracker.PreviousDayEndWeather));
            Assert.IsFalse(SeasonalFungusRules.WasHeavyRainDay(WeatherType.SteadyRain));
            yield return null;
        }

        [UnityTest]
        public IEnumerator Checkpoint5a_BaseInfectionChance_Is30Percent()
        {
            Assert.AreEqual(30, SeasonalFungusRules.GetInfectionChancePercent(false));
            Assert.IsTrue(SeasonalFungusRules.RollInfects(29, 30));
            Assert.IsFalse(SeasonalFungusRules.RollInfects(30, 30));
            yield return null;
        }

        [UnityTest]
        public IEnumerator Checkpoint5a_OnlyRainySeason_AllowsFungusContext()
        {
            Assert.IsTrue(SeasonalFungusRules.IsRainySeasonFungusContext(SeasonType.Rainy));
            Assert.IsFalse(SeasonalFungusRules.IsRainySeasonFungusContext(SeasonType.Summer));
            Assert.IsFalse(SeasonalFungusRules.IsRainySeasonFungusContext(SeasonType.Winter));
            yield return null;
        }

        [UnityTest]
        public IEnumerator Checkpoint5b_InitialThenSpreading_SeverityByDay()
        {
            Assert.AreEqual(FungusSeverity.Initial, SeasonalFungusRules.GetSeverityForDays(1));
            Assert.AreEqual(FungusSeverity.Initial, SeasonalFungusRules.GetSeverityForDays(2));
            Assert.AreEqual(FungusSeverity.Spreading, SeasonalFungusRules.GetSeverityForDays(3));
            Assert.AreEqual(FungusSeverity.Spreading, SeasonalFungusRules.GetSeverityForDays(4));
            yield return null;
        }

        [UnityTest]
        public IEnumerator Checkpoint5b_Spreading_HalvesHarvestYield()
        {
            Assert.AreEqual(2, SeasonalFungusRules.ScaleYield(4, FungusSeverity.Spreading));
            Assert.AreEqual(1, SeasonalFungusRules.ScaleYield(1, FungusSeverity.Spreading));
            yield return null;
        }

        [UnityTest]
        public IEnumerator Checkpoint5b_Severe_KillsCropFlag()
        {
            Assert.IsTrue(SeasonalFungusRules.ShouldKillCrop(FungusSeverity.Severe));
            Assert.IsFalse(SeasonalFungusRules.ShouldKillCrop(FungusSeverity.Spreading));
            yield return null;
        }

        [UnityTest]
        public IEnumerator Checkpoint5c_FungicideItemId_IsTL002()
        {
            Assert.AreEqual("TL002", SeasonalFungusRules.FungicideItemId);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Checkpoint5d_ElevatedChance_Is50WhenAnyPlotHasFungus()
        {
            Assert.AreEqual(50, SeasonalFungusRules.GetInfectionChancePercent(true));
            Assert.IsTrue(SeasonalFungusRules.RollInfects(49, 50));
            Assert.IsFalse(SeasonalFungusRules.RollInfects(50, 50));
            yield return null;
        }
    }
}
