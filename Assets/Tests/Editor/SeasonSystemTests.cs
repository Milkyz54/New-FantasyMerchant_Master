using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.Editor
{
    public class SeasonSystemTests
    {
        [Test]
        public void Day1_CurrentSeason_IsSummer()
        {
            var go = new GameObject("season");
            var season = go.AddComponent<SeasonSystem>();
            season.Initialize(1);
            Assert.AreEqual(SeasonType.Summer, season.CurrentSeason);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void Day41_CurrentSeason_IsRainy()
        {
            var go = new GameObject("season");
            var season = go.AddComponent<SeasonSystem>();
            season.Initialize(41);
            Assert.AreEqual(SeasonType.Rainy, season.CurrentSeason);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void Day81_CurrentSeason_IsWinter()
        {
            var go = new GameObject("season");
            var season = go.AddComponent<SeasonSystem>();
            season.Initialize(81);
            Assert.AreEqual(SeasonType.Winter, season.CurrentSeason);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void Day121_CurrentSeason_IsSummer_Loop()
        {
            var go = new GameObject("season");
            var season = go.AddComponent<SeasonSystem>();
            season.Initialize(121);
            Assert.AreEqual(SeasonType.Summer, season.CurrentSeason);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void Day37_IsSeasonEndWarning_IsFalse()
        {
            var go = new GameObject("season");
            var season = go.AddComponent<SeasonSystem>();
            season.Initialize(37);
            Assert.IsFalse(season.IsSeasonEndWarning);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void Day38_IsSeasonEndWarning_IsTrue()
        {
            var go = new GameObject("season");
            var season = go.AddComponent<SeasonSystem>();
            season.Initialize(38);
            Assert.IsTrue(season.IsSeasonEndWarning);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void Day41_DayInSeason_Is1()
        {
            var go = new GameObject("season");
            var season = go.AddComponent<SeasonSystem>();
            season.Initialize(41);
            Assert.AreEqual(1, season.DayInSeason);
            Object.DestroyImmediate(go);
        }
    }
}
