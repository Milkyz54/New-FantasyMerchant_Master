using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class AnimalAffectionProductionRulesTests
    {
        [Test]
        public void Level2_Bonus10Percent_AddsExtraWhenRollUnderThreshold()
        {
            const int affection = 15;
            Assert.AreEqual(1, AnimalAffectionProductionRules.ResolveCollectQuantity(affection, 10, 99));
            Assert.AreEqual(2, AnimalAffectionProductionRules.ResolveCollectQuantity(affection, 9, 99));
        }

        [Test]
        public void Level3_Bonus20AndDouble5_AppliesBothRolls()
        {
            const int affection = 35;
            Assert.AreEqual(1, AnimalAffectionProductionRules.ResolveCollectQuantity(affection, 20, 5));
            Assert.AreEqual(2, AnimalAffectionProductionRules.ResolveCollectQuantity(affection, 19, 5));
            Assert.AreEqual(2, AnimalAffectionProductionRules.ResolveCollectQuantity(affection, 20, 4));
            Assert.AreEqual(4, AnimalAffectionProductionRules.ResolveCollectQuantity(affection, 19, 4));
        }

        [Test]
        public void Level4_Bonus30AndDouble10_MaxRolls()
        {
            const int affection = 65;
            Assert.AreEqual(4, AnimalAffectionProductionRules.ResolveCollectQuantity(affection, 29, 9));
            Assert.AreEqual(2, AnimalAffectionProductionRules.ResolveCollectQuantity(affection, 29, 10));
        }

        [Test]
        public void Level1_NoBonusOrDouble()
        {
            const int affection = 8;
            Assert.AreEqual(1, AnimalAffectionProductionRules.ResolveCollectQuantity(affection, 0, 0));
            Assert.AreEqual(1, AnimalAffectionProductionRules.ResolveCollectQuantity(affection, 99, 99));
        }

        [Test]
        public void ThresholdPercents_MatchDesignTable()
        {
            Assert.AreEqual(10, AnimalAffectionProductionRules.GetBonusExtraPercent(2));
            Assert.AreEqual(20, AnimalAffectionProductionRules.GetBonusExtraPercent(3));
            Assert.AreEqual(30, AnimalAffectionProductionRules.GetBonusExtraPercent(4));
            Assert.AreEqual(0, AnimalAffectionProductionRules.GetDoubleDropPercent(2));
            Assert.AreEqual(5, AnimalAffectionProductionRules.GetDoubleDropPercent(3));
            Assert.AreEqual(10, AnimalAffectionProductionRules.GetDoubleDropPercent(4));
        }
    }

    public sealed class AnimalAffectionProductionBridgeTests
    {
        [Test]
        public void FormatCollectedSummaryLine_UsesQuantity()
        {
            string line = AnimalAffectionProductionBridge.FormatCollectedSummaryLine("EG001", 3);
            StringAssert.Contains("x3", line);
        }
    }
}
