using FantasyMerchant.Map;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonGateSceneRulesTests
    {
        [Test]
        public void IsDungeonEntryAllowed_OnlyForest()
        {
            Assert.IsTrue(DungeonGateSceneRules.IsDungeonEntryAllowedInScene("ForestZone"));
            Assert.IsFalse(DungeonGateSceneRules.IsDungeonEntryAllowedInScene("CityIndoor"));
            Assert.IsFalse(DungeonGateSceneRules.IsDungeonEntryAllowedInScene("Main"));
            Assert.IsFalse(DungeonGateSceneRules.IsDungeonEntryAllowedInScene("ShopInterior_Seed"));
        }
    }
}
