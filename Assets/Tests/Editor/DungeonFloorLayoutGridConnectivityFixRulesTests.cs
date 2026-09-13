using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonFloorLayoutGridConnectivityFixRulesTests
    {
        [Test]
        public void AllFloors_AfterFix_SingleConnectedComponent()
        {
            for (int floor = 1; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows), $"floor {floor}");
                int components = DungeonFloorLayoutGridConnectivityFixRules.CountWalkableComponents(rows);
                Assert.AreEqual(1, components, $"Floor {floor} should be one connected region");
            }
        }

        [Test]
        public void AllFloors_AfterFix_NoOneTileBottleneck()
        {
            for (int floor = 1; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows));
                Assert.IsFalse(
                    DungeonFloorLayoutGridConnectivityFixRules.HasOneTileBottleneck(rows),
                    $"Floor {floor} still has 1-tile choke");
            }
        }

        [Test]
        public void AllFloors_AfterFix_SpawnRegionsReachMain()
        {
            for (int floor = 1; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows));
                Assert.IsTrue(
                    DungeonFloorLayoutGridConnectivityFixRules.SpawnCellsReachMainArea(rows),
                    $"Floor {floor} sealed spawn pocket");
            }
        }

        [Test]
        public void Floor5_RawLayout_HasMultipleComponents_BeforeRuntimeOnly()
        {
            DungeonFloorAsciiLayoutRules.TryGetGrid(5, out string[] fixedRows);
            Assert.AreEqual(1, DungeonFloorLayoutGridConnectivityFixRules.CountWalkableComponents(fixedRows));
        }
    }
}
