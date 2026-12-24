using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class CityRaidDurabilityHudRulesTests
    {
        [Test]
        public void ShouldShow_InCityIndoorDuringWarning_ReturnsTrue()
        {
            bool show = CityRaidDurabilityHudRules.ShouldShow(
                CityNavContext.CityIndoorSceneName,
                BossRaidManager.RaidState.Warning,
                bossPresent: false);

            Assert.IsTrue(show);
        }

        [Test]
        public void ShouldShow_InMainScene_ReturnsFalse()
        {
            bool show = CityRaidDurabilityHudRules.ShouldShow(
                "Main",
                BossRaidManager.RaidState.Active,
                bossPresent: false);

            Assert.IsFalse(show);
        }

        [Test]
        public void ShouldShow_BossPresentInCityIndoor_ReturnsTrue()
        {
            bool show = CityRaidDurabilityHudRules.ShouldShow(
                CityNavContext.CityIndoorSceneName,
                BossRaidManager.RaidState.Idle,
                bossPresent: true);

            Assert.IsTrue(show);
        }

        [Test]
        public void FormatDurabilityLine_UsesDisplayNameAndClamps()
        {
            string line = CityRaidDurabilityHudRules.FormatDurabilityLine("Market Hall", 120, 100);

            Assert.AreEqual("Market Hall: 100/100", line);
        }

        [TestCase("CITY_MARKET_HALL", "Market Hall: 80/100")]
        [TestCase("AMUSEMENT_PARK", "Amusement Park: 80/100")]
        [TestCase("Market Hall", "Market Hall: 80/100")]
        public void FormatDurabilityLine_ShowsNoCodeName(string name, string expected)
        {
            Assert.AreEqual(expected, CityRaidDurabilityHudRules.FormatDurabilityLine(name, 80, 100));
        }
    }
}
