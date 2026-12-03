using System;
using FantasyMerchant.Environment;
using FantasyMerchant.Tools.Editor;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 SEASON-1 — the season preview menu works by handing SeasonSystem a day inside the season
    /// it wants. These tests feed the menu's day numbers to a real SeasonSystem, so they fail if the
    /// season length or order ever changes and the menu starts previewing the wrong season.
    /// </summary>
    public class SeasonPreviewV9Tests
    {
        private GameObject go;
        private SeasonSystem season;

        [SetUp]
        public void SetUp()
        {
            go = new GameObject("season", typeof(SeasonSystem));
            season = go.GetComponent<SeasonSystem>();
        }

        [TearDown]
        public void TearDown()
        {
            if (go != null)
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void EverySeason_HasADayThatActuallyLandsOnIt()
        {
            foreach (SeasonType expected in (SeasonType[])Enum.GetValues(typeof(SeasonType)))
            {
                season.RefreshSeason(SeasonPreviewDayRules.FirstDayOf(expected));
                Assert.AreEqual(
                    expected,
                    season.CurrentSeason,
                    "The preview day for " + expected + " lands on " + season.CurrentSeason + " instead.");
                Assert.AreEqual(1, season.DayInSeason, "The preview day should be day 1 of " + expected + ".");
            }
        }

        [Test]
        public void WinterIsDay81_WhichIsWhatMakesPlayingToItImpractical()
        {
            Assert.AreEqual(81, SeasonPreviewDayRules.WinterFirstDay);
            season.RefreshSeason(80);
            Assert.AreEqual(SeasonType.Rainy, season.CurrentSeason, "Day 80 should still be the season before winter.");
            season.RefreshSeason(81);
            Assert.AreEqual(SeasonType.Winter, season.CurrentSeason);
        }

        [Test]
        public void BackToTheRealDay_UndoesThePreviewExactly()
        {
            const int realDay = 9;
            season.RefreshSeason(realDay);
            SeasonType before = season.CurrentSeason;
            int dayInSeasonBefore = season.DayInSeason;

            season.RefreshSeason(SeasonPreviewDayRules.WinterFirstDay);
            Assert.AreEqual(SeasonType.Winter, season.CurrentSeason);

            season.RefreshSeason(realDay);
            Assert.AreEqual(before, season.CurrentSeason, "Restoring the real day must give the season back.");
            Assert.AreEqual(dayInSeasonBefore, season.DayInSeason, "Restoring the real day must give the day in season back.");
        }
    }
}
