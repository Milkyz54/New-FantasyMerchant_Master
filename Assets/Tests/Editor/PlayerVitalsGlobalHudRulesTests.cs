using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class PlayerVitalsGlobalHudRulesTests
    {
        [Test]
        public void ShouldShowOverlay_ForestZoneWithoutSceneHud_IsTrue()
        {
            Assert.IsTrue(PlayerVitalsGlobalHudRules.ShouldShowOverlay(isDungeonScene: false, sceneHasPlayerHpHud: false));
        }

        [Test]
        public void ShouldShowOverlay_MainWithSceneHud_IsFalse()
        {
            Assert.IsFalse(PlayerVitalsGlobalHudRules.ShouldShowOverlay(isDungeonScene: false, sceneHasPlayerHpHud: true));
        }

        [Test]
        public void ShouldShowOverlay_Dungeon_IsFalse()
        {
            Assert.IsFalse(PlayerVitalsGlobalHudRules.ShouldShowOverlay(isDungeonScene: true, sceneHasPlayerHpHud: false));
            Assert.IsFalse(PlayerVitalsGlobalHudRules.ShouldShowOverlay(isDungeonScene: true, sceneHasPlayerHpHud: true));
        }
    }
}
