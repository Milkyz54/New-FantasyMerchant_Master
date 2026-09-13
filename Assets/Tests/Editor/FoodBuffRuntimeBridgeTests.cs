using FantasyMerchant.Hero;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FoodBuffRuntimeBridgeTests
    {
        [SetUp]
        public void SetUp()
        {
            FoodBuffRuntimeBridge.ClearForTests();
        }

        [Test]
        public void ApplyFoodBuffs_ChickenStirFry_IncreasesAttackMultiplier()
        {
            FoodBuffRuntimeBridge.ApplyFoodBuffs("ChickenStirFry");
            Assert.Greater(FoodBuffRuntimeBridge.GetAttackMultiplier(), 1f);
        }

        [Test]
        public void ApplyFoodBuffs_MilkSoup_ReducesIncomingDamage()
        {
            FoodBuffRuntimeBridge.ApplyFoodBuffs("MilkSoup");
            int reduced = FoodBuffRuntimeBridge.ApplyDefReduction(100);
            Assert.Less(reduced, 100);
        }

        [Test]
        public void TryFormatEffectSummaryEnglish_MilkSoup_ContainsDefAndMin()
        {
            FoodBuffRuntimeBridge.EnsureDataLoaded();
            Assert.IsTrue(FoodBuffRuntimeBridge.TryFormatEffectSummaryEnglish("MilkSoup", out string line));
            Assert.IsTrue(line.Contains("DEF"));
            Assert.IsTrue(line.Contains("min"));
        }
    }
}
