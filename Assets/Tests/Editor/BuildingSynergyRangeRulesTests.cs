using FantasyMerchant.City;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class BuildingSynergyRangeRulesTests
    {
        [Test]
        public void ManhattanDistance_FiveTiles_IsWithinRange()
        {
            var a = new BuildingSynergyPlacementSnapshot("a", "RS001", 0f, 0f);
            var b = new BuildingSynergyPlacementSnapshot("b", "SV003", 5f, 0f);
            Assert.IsTrue(BuildingSynergyRangeRules.IsWithinSynergyRange(a, b));
            Assert.AreEqual(5, BuildingSynergyRangeRules.ManhattanTileDistance(0f, 0f, 5f, 0f));
        }

        [Test]
        public void ManhattanDistance_SixTiles_IsOutOfRange()
        {
            var a = new BuildingSynergyPlacementSnapshot("a", "RS001", 0f, 0f);
            var b = new BuildingSynergyPlacementSnapshot("b", "SV003", 6f, 0f);
            Assert.IsFalse(BuildingSynergyRangeRules.IsWithinSynergyRange(a, b));
        }
    }
}
