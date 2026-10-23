using FantasyMerchant.Player;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Landing a hit used to cost 5 stamina, ending a fight after twenty swings. The cost is serialized
    /// into all 21 scene files, so it has to be replaced at runtime — changing the C# default alone is
    /// overwritten by Unity on every scene load.
    /// </summary>
    public class HeroAttackStaminaBalanceRulesTests
    {
        [Test]
        public void ShouldApplyRecommended_LegacySceneValue_IsReplaced()
        {
            Assert.IsTrue(HeroAttackStaminaBalanceRules.ShouldApplyRecommended(
                HeroAttackStaminaBalanceRules.LegacyAttackStaminaCost));
        }

        [Test]
        public void ShouldApplyRecommended_AlreadyTuned_IsLeftAlone()
        {
            Assert.IsFalse(
                HeroAttackStaminaBalanceRules.ShouldApplyRecommended(
                    HeroAttackStaminaBalanceRules.RecommendedAttackStaminaCost),
                "Re-applying over an already-applied value would hide a later tuning pass.");
            Assert.IsFalse(HeroAttackStaminaBalanceRules.ShouldApplyRecommended(3f));
        }

        [Test]
        public void RecommendedCost_IsCheaperThanLegacy()
        {
            Assert.Less(
                HeroAttackStaminaBalanceRules.RecommendedAttackStaminaCost,
                HeroAttackStaminaBalanceRules.LegacyAttackStaminaCost);
        }

        [Test]
        public void HitsAffordable_FullBar_CoversAWholeTrip()
        {
            // Hero vitals are raised to 125 stamina by HeroVitalsBalanceRules.
            int hits = HeroAttackStaminaBalanceRules.HitsAffordable(
                125f,
                HeroAttackStaminaBalanceRules.RecommendedAttackStaminaCost);

            Assert.AreEqual(125, hits);
            Assert.Greater(
                hits,
                HeroAttackStaminaBalanceRules.HitsAffordable(
                    125f, HeroAttackStaminaBalanceRules.LegacyAttackStaminaCost),
                "The whole point is a longer trip before the bar runs dry.");
        }

        [Test]
        public void HitsAffordable_ZeroCost_DoesNotDivideByZero()
        {
            Assert.AreEqual(0, HeroAttackStaminaBalanceRules.HitsAffordable(125f, 0f));
        }
    }
}
