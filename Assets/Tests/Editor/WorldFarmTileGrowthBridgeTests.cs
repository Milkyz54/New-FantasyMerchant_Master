using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>C-2: pure growth tick logic for <see cref="WorldFarmTile"/>.</summary>
    public sealed class WorldFarmTileGrowthBridgeTests
    {
        [Test]
        public void ApplyManualWater_SeededBecomesGrowing()
        {
            WorldFarmTileGrowthData data = WorldFarmTileGrowthData.ResetForNewCrop(2, "Grass");
            Assert.AreEqual(WorldFarmTileState.Seeded, data.state);

            WorldFarmTileGrowthBridge.ApplyManualWater(ref data);

            Assert.AreEqual(WorldFarmTileState.Growing, data.state);
            Assert.IsTrue(data.wateredForGrowthToday);
            Assert.AreEqual(0, data.elapsedGrowthDays);
        }

        [Test]
        public void AdvanceDay_AfterWateringOneDayCrop_BecomesReady()
        {
            WorldFarmTileGrowthData data = WorldFarmTileGrowthData.ResetForNewCrop(1, "Grass");
            WorldFarmTileGrowthBridge.ApplyManualWater(ref data);

            WorldFarmTileGrowthBridge.AdvanceDay(ref data, 1, null);

            Assert.AreEqual(WorldFarmTileState.Ready, data.state);
            Assert.GreaterOrEqual(data.elapsedGrowthDays, 1);
        }

        [Test]
        public void AdvanceDay_WithoutWatering_DoesNotFinishSameDay()
        {
            WorldFarmTileGrowthData data = WorldFarmTileGrowthData.ResetForNewCrop(2, "Grass");
            data.state = WorldFarmTileState.Growing;

            WorldFarmTileGrowthBridge.AdvanceDay(ref data, 1, null);

            Assert.AreEqual(WorldFarmTileState.Growing, data.state);
            Assert.Less(data.elapsedGrowthDays, 2);
        }
    }
}
