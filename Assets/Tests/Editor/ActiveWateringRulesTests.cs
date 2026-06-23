using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>C-2: watering/harvest gates + growth bridge on free-form world tiles.</summary>
    public sealed class ActiveWateringRulesTests
    {
        [Test]
        public void CanWater_SeededOrGrowingOnly()
        {
            Assert.IsFalse(ActiveWateringRules.CanWater(WorldFarmTileState.Untilled));
            Assert.IsFalse(ActiveWateringRules.CanWater(WorldFarmTileState.Tilled));
            Assert.IsTrue(ActiveWateringRules.CanWater(WorldFarmTileState.Seeded));
            Assert.IsTrue(ActiveWateringRules.CanWater(WorldFarmTileState.Growing));
            Assert.IsFalse(ActiveWateringRules.CanWater(WorldFarmTileState.Ready));
        }

        [Test]
        public void CanHarvest_ReadyOnly()
        {
            Assert.IsFalse(ActiveWateringRules.CanHarvest(WorldFarmTileState.Seeded));
            Assert.IsFalse(ActiveWateringRules.CanHarvest(WorldFarmTileState.Growing));
            Assert.IsTrue(ActiveWateringRules.CanHarvest(WorldFarmTileState.Ready));
        }

        [Test]
        public void IsWateringCanEquipped_MatchesFarmToolRules()
        {
            Assert.IsTrue(ActiveWateringRules.IsWateringCanEquipped("WateringCan"));
            Assert.IsTrue(ActiveWateringRules.IsWateringCanEquipped(FarmToolItemDbRules.WateringCanRareId));
            Assert.IsTrue(FarmToolEquipRules.IsEquippableFarmTool(FarmToolEquipRules.WateringCanToolId));
            Assert.IsTrue(FarmToolEquipRules.IsEquippableFarmTool(FarmToolItemDbRules.WateringCanRareId));
        }
    }
}
