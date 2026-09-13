using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class PlayerVitalsBossRaidVisibilityRulesTests
    {
        [Test]
        public void ShouldShowPlayerVitals_TrueInDungeon_EvenWithoutRaid()
        {
            Assert.IsTrue(PlayerVitalsBossRaidVisibilityRules.ShouldShowPlayerVitals(isDungeonScene: true));
        }

        [Test]
        public void ShouldShowPlayerVitals_FalseInCity_WhenNoRaidManager()
        {
            Assert.IsFalse(PlayerVitalsBossRaidVisibilityRules.ShouldShowPlayerVitals(isDungeonScene: false));
        }
    }
}
