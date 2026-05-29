using FantasyMerchant.Economy;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class MerchantProgressionRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            MerchantProgressionDataCatalog.ClearCacheForTests();
            MerchantProgressionDataCatalog.EnsureLoaded();
        }

        [Test]
        public void GetLevelFromTotalExp_Lv2_At80()
        {
            Assert.AreEqual(1, MerchantProgressionRules.GetLevelFromTotalExp(0));
            Assert.AreEqual(2, MerchantProgressionRules.GetLevelFromTotalExp(80));
            Assert.AreEqual(10, MerchantProgressionRules.GetLevelFromTotalExp(2800));
        }

        [Test]
        public void GetProgress_MidLevel_HasFill()
        {
            var progress = MerchantProgressionRules.GetProgress(100);
            Assert.AreEqual(2, progress.level);
            Assert.IsFalse(progress.isMax);
            Assert.Greater(progress.fill01, 0f);
            Assert.Less(progress.fill01, 1f);
        }
    }
}
