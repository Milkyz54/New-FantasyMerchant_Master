using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonFloorLayoutPassableFloorPaintRulesTests
    {
        [Test]
        public void TrapAndHazard_GetFloorPaint()
        {
            Assert.IsTrue(DungeonFloorLayoutPassableFloorPaintRules.ShouldPaintFloorUnder(DungeonFloorLayoutCell.Trap));
            Assert.IsTrue(DungeonFloorLayoutPassableFloorPaintRules.ShouldPaintFloorUnder(DungeonFloorLayoutCell.Hazard));
        }

        [Test]
        public void WallAndTree_DoNotGetFloorPaint()
        {
            Assert.IsFalse(DungeonFloorLayoutPassableFloorPaintRules.ShouldPaintFloorUnder(DungeonFloorLayoutCell.Wall));
            Assert.IsFalse(DungeonFloorLayoutPassableFloorPaintRules.ShouldPaintFloorUnder(DungeonFloorLayoutCell.Tree));
        }
    }
}
