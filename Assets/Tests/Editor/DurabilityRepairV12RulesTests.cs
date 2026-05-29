using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DurabilityRepairV12RulesTests
    {
        [Test]
        public void SchemaV2_GoldOnly_RepairCostByTier()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
            Assert.IsTrue(DurabilityRepairV12Rules.UsesSchemaV2());
            Assert.IsTrue(DurabilityRepairV12Rules.IsGoldOnlyRepair());
            Assert.AreEqual(50, DurabilityRepairV12Rules.GetRepairGoldCost(0));
            Assert.AreEqual(380, DurabilityRepairV12Rules.GetRepairGoldCost(5));
            Assert.AreEqual(1550, DurabilityRepairV12Rules.GetRepairGoldCost(10));
        }
    }
}
