using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class NpcCraftFoodCraftEffectUxBridgeTests
    {
        [SetUp]
        public void SetUp()
        {
            FoodCraftBuffEffectCatalog.ClearForTests();
            ItemDatabase.EnsureLoaded();
        }

        [Test]
        public void BuildEffectSummaryEnglish_FcDef03_UsesBuffData()
        {
            string line = NpcCraftFoodCraftEffectUxBridge.BuildEffectSummaryEnglish("FC-DEF03", "MilkSoup");
            Assert.IsTrue(line.Contains("DEF"));
            Assert.IsTrue(line.Contains("min"));
        }

        [Test]
        public void BuildEffectSummary_LegacyFdHp01_UsesItemDbHp()
        {
            string line = NpcCraftFoodCraftEffectUxBridge.BuildEffectSummary("FD-HP01", "GrilledFish");
            Assert.IsTrue(line.Contains("HP"));
        }
    }
}
