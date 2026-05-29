using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class PlayerVitalsHudPresenceRulesTests
    {
        [Test]
        public void HasActiveVitalsHud_FalseInEditModeWithoutSceneObjects()
        {
            Assert.IsFalse(PlayerVitalsHudPresenceRules.HasActiveVitalsHud());
        }
    }
}
