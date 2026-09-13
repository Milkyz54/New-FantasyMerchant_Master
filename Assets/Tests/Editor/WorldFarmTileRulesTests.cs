using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>FT-3: world farm tile rules (pure logic — tilling state gate + constants).</summary>
    public sealed class WorldFarmTileRulesTests
    {
        [Test]
        public void CanTill_OnlyWhenUntilled()
        {
            Assert.IsTrue(WorldFarmTileRules.CanTill(WorldFarmTileState.Untilled));
            Assert.IsFalse(WorldFarmTileRules.CanTill(WorldFarmTileState.Tilled));
            Assert.IsFalse(WorldFarmTileRules.CanTill(WorldFarmTileState.Seeded));
            Assert.IsFalse(WorldFarmTileRules.CanTill(WorldFarmTileState.Growing));
            Assert.IsFalse(WorldFarmTileRules.CanTill(WorldFarmTileState.Ready));
        }

        [Test]
        public void CanPlant_OnlyWhenTilled()
        {
            Assert.IsFalse(WorldFarmTileRules.CanPlant(WorldFarmTileState.Untilled));
            Assert.IsTrue(WorldFarmTileRules.CanPlant(WorldFarmTileState.Tilled));
            Assert.IsFalse(WorldFarmTileRules.CanPlant(WorldFarmTileState.Seeded));
            Assert.IsFalse(WorldFarmTileRules.CanPlant(WorldFarmTileState.Growing));
            Assert.IsFalse(WorldFarmTileRules.CanPlant(WorldFarmTileState.Ready));
        }

        [Test]
        public void HasCrop_WhenSeededGrowingOrReady()
        {
            Assert.IsFalse(WorldFarmTileRules.HasCrop(WorldFarmTileState.Untilled));
            Assert.IsFalse(WorldFarmTileRules.HasCrop(WorldFarmTileState.Tilled));
            Assert.IsTrue(WorldFarmTileRules.HasCrop(WorldFarmTileState.Seeded));
            Assert.IsTrue(WorldFarmTileRules.HasCrop(WorldFarmTileState.Growing));
            Assert.IsTrue(WorldFarmTileRules.HasCrop(WorldFarmTileState.Ready));
        }

        [Test]
        public void Constants_MatchHoeGatherSpec()
        {
            // Tilling must use the same Hoe tool id as the existing clay gather spec, so the equipped-tool
            // gate stays consistent across both Hoe interactions.
            Assert.AreEqual("Hoe", WorldFarmTileRules.HoeToolId);
            Assert.AreEqual(FarmGatherRules.GetSpec(FarmGatherKind.ClayDeposit).RequiredToolId,
                WorldFarmTileRules.HoeToolId);
            Assert.AreEqual("Clay", WorldFarmTileRules.ClayItemId);
            Assert.Greater(WorldFarmTileRules.TillClayYield, 0);
            Assert.Greater(WorldFarmTileRules.HoeDurabilityCost, 0);
        }
    }
}
