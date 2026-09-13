using FantasyMerchant.Economy;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class MerchantExpRulesTests
    {
        [Test]
        public void GetExpFromSaleGold_CapsAt20()
        {
            Assert.AreEqual(0, MerchantExpRules.GetExpFromSaleGold(0));
            Assert.AreEqual(1, MerchantExpRules.GetExpFromSaleGold(50));
            Assert.AreEqual(20, MerchantExpRules.GetExpFromSaleGold(50_000));
        }

        [Test]
        public void MilestoneStore_FirstBuyOnce()
        {
            MerchantExpMilestoneStore.ClearForTests();
            Assert.IsTrue(MerchantExpMilestoneStore.TryMarkFirstBuy("AM001"));
            Assert.IsFalse(MerchantExpMilestoneStore.TryMarkFirstBuy("AM001"));
            MerchantExpMilestoneStore.ClearForTests();
        }
    }
}
