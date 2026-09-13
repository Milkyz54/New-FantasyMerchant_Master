using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class BossVictoryHeroDialogRulesTests
    {
        [Test]
        public void PickLine_BossTier_ReturnsPoolLine()
        {
            Assert.AreEqual("That easy? What a mess...", BossVictoryHeroDialogRules.PickLine("BOSS_T1"));
            Assert.AreEqual("No discipline at all, goblins.", BossVictoryHeroDialogRules.PickLine("BOSS_T2"));
        }

        [Test]
        public void FormatBossTitle_UsesFloorAndTier()
        {
            string title = BossVictoryHeroDialogRules.FormatBossTitle("BOSS_T2", 3);
            StringAssert.Contains("Floor 3", title);
            StringAssert.Contains("Tier 2", title);
        }
    }
}
