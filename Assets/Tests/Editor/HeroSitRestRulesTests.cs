using FantasyMerchant.Hero;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class HeroSitRestRulesTests
    {
        [TearDown]
        public void TearDown()
        {
            HeroSwapContextRules.OverrideIsInCombatForTests = null;
            HeroSwapContextRules.OverrideIsInDungeonForTests = null;
        }

        [Test]
        public void TickTimer_FiresEveryInterval()
        {
            float acc = 0f;
            Assert.IsTrue(HeroSitRestRules.TryAdvanceTickTimer(3f, ref acc, out bool tick1));
            Assert.IsFalse(tick1);
            Assert.IsTrue(HeroSitRestRules.TryAdvanceTickTimer(2.5f, ref acc, out bool tick2));
            Assert.IsTrue(tick2);
        }

        [Test]
        public void CanStartSitRest_BlockedInCombat()
        {
            HeroSwapContextRules.OverrideIsInCombatForTests = () => true;
            Assert.IsFalse(HeroSitRestRules.CanStartSitRest());
        }

        [Test]
        public void ShouldInterrupt_WhenHpDrops()
        {
            Assert.IsTrue(HeroSitRestRules.ShouldInterruptFromHpChange(50f, 40f));
            Assert.IsFalse(HeroSitRestRules.ShouldInterruptFromHpChange(50f, 50f));
        }
    }
}
