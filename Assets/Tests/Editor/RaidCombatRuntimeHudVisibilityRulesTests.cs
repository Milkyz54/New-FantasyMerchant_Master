using FantasyMerchant.Combat.BossRaid;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class RaidCombatRuntimeHudVisibilityRulesTests
    {
        [Test]
        public void ShouldShowRaidOverlay_FalseWhenCombatNotRequested()
        {
            Assert.IsFalse(RaidCombatRuntimeHudVisibilityRules.ShouldShowRaidOverlay(cityCombatHudRequested: false));
        }

        [Test]
        public void ShouldShowRaidOverlay_TrueWhenCombatRequestedAndNoOtherHud()
        {
            Assert.IsTrue(RaidCombatRuntimeHudVisibilityRules.ShouldShowRaidOverlay(cityCombatHudRequested: true));
        }
    }
}
