using FantasyMerchant.Farm;
using FantasyMerchant.Utilities;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FarmUtilityWaterGrowthRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            UtilityBlueprintRegistry.ResetForTests();
            UtilityUbServicesRuntimeBridge.ResetForTests();
        }

        [Test]
        public void IsolatedFarmTests_NeutralMultiplier_WhenWaterNotEngaged()
        {
            Assert.IsFalse(FarmUtilityWaterGrowthRules.ShouldApplyWaterYieldScale());
            Assert.AreEqual(1f, FarmUtilityWaterGrowthRules.ApplyToGrowthMultiplier(1f), 1e-5f);
        }

        [Test]
        public void EngagedWater_AppliesTier0Penalty()
        {
            UtilityBlueprintRegistry.UnlockBlueprint("UT003");
            UtilityUbServicesRuntimeBridge.GetWaterService();
            Assert.AreEqual(0.8f, FarmUtilityWaterGrowthRules.ApplyToGrowthMultiplier(1f), 1e-5f);
        }
    }
}
