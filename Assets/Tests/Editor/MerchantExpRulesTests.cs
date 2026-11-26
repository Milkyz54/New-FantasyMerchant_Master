using FantasyMerchant.Economy;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class MerchantExpRulesTests
    {
        [Test]
        public void GetExpFromSaleGold_CapsAtDaily150()
        {
            // V9 Q10 (owner-approved test change): the 20-per-transaction cap is replaced by a daily cap of 150.
            Assert.AreEqual(0, MerchantExpRules.GetExpFromSaleGold(0));
            Assert.AreEqual(1, MerchantExpRules.GetExpFromSaleGold(50));
            Assert.AreEqual(150, MerchantExpRules.GetExpFromSaleGold(50_000));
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
