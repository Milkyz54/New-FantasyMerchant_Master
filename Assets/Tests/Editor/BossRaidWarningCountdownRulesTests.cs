using FantasyMerchant.Combat.BossRaid;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// The raid warning panel (RaidAlertUI) lives only in Main.unity under the main Canvas, and raids
    /// happen in CityIndoor, so the panel never appeared there and the owner lost the "incoming"
    /// warning. These lock the text countdown that replaces it in other scenes.
    /// </summary>
    public class BossRaidWarningCountdownRulesTests
    {
        [Test]
        public void LongWarning_OnlyTicksTheLastSeconds()
        {
            // RaidWaveConfig defaults warningSeconds to 60; sixty status lines would be spam.
            Assert.AreEqual(
                BossRaidWarningCountdownRules.MaxCountdownSeconds,
                BossRaidWarningCountdownRules.ResolveCountdownStartSeconds(60f));
            Assert.AreEqual(50f, BossRaidWarningCountdownRules.ResolveDelayBeforeCountdown(60f), 1e-4f);
        }

        [Test]
        public void ShortWarning_CountsDownTheWholeThing()
        {
            Assert.AreEqual(4, BossRaidWarningCountdownRules.ResolveCountdownStartSeconds(4f));
            Assert.AreEqual(0f, BossRaidWarningCountdownRules.ResolveDelayBeforeCountdown(4f), 1e-4f);
        }

        [Test]
        public void NoWarningTime_CountsDownNothing()
        {
            Assert.AreEqual(0, BossRaidWarningCountdownRules.ResolveCountdownStartSeconds(0f));
            Assert.AreEqual(0f, BossRaidWarningCountdownRules.ResolveDelayBeforeCountdown(0f), 1e-4f);
        }

        [Test]
        public void Message_NamesTheBossAndTheSeconds()
        {
            string msg = BossRaidWarningCountdownRules.FormatCountdownMessage("BOSS_T1", 10);

            StringAssert.Contains("10", msg);
            StringAssert.Contains("Goblin King", msg);
            StringAssert.Contains("Ancient Titan", BossRaidWarningCountdownRules.FormatArrivalMessage("BOSS_T5"));
            StringAssert.DoesNotContain("BOSS_T", msg);       // names, not codes (owner, 2026-12-26)
        }

        [Test]
        public void Message_SurvivesAMissingBossId()
        {
            Assert.IsNotEmpty(BossRaidWarningCountdownRules.FormatCountdownMessage(null, 3));
            Assert.IsNotEmpty(BossRaidWarningCountdownRules.FormatCountdownMessage("  ", 3));
            Assert.IsNotEmpty(BossRaidWarningCountdownRules.FormatArrivalMessage(null));
        }

        [Test]
        public void Message_NeverShowsNegativeSeconds()
        {
            StringAssert.Contains("0", BossRaidWarningCountdownRules.FormatCountdownMessage("BOSS_T1", -5));
        }
    }
}
