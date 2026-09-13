using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class SeasonEndWarningTests
    {
        [Test]
        public void SeasonEndWarning_Day37_IsFalse()
        {
            var go = new GameObject("season");
            var season = go.AddComponent<SeasonSystem>();
            season.RefreshSeason(37);
            Assert.IsFalse(season.IsSeasonEndWarning);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void SeasonEndWarning_Day38_IsTrue()
        {
            var go = new GameObject("season");
            var season = go.AddComponent<SeasonSystem>();
            season.RefreshSeason(38);
            Assert.IsTrue(season.IsSeasonEndWarning);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void SeasonEndWarning_Day40_IsTrue()
        {
            var go = new GameObject("season");
            var season = go.AddComponent<SeasonSystem>();
            season.RefreshSeason(40);
            Assert.IsTrue(season.IsSeasonEndWarning);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void SeasonEndWarning_Day78_IsTrue()
        {
            var go = new GameObject("season");
            var season = go.AddComponent<SeasonSystem>();
            season.RefreshSeason(78);
            Assert.IsTrue(season.IsSeasonEndWarning);
            Assert.AreEqual(SeasonType.Rainy, season.CurrentSeason);
            Object.DestroyImmediate(go);
        }
    }
}
