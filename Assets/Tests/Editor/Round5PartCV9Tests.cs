using FantasyMerchant.City;
using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 round 5 Part C — Q18 zero-value sale rejected, Q19 AM009 daily cap, Q20 building sell-back is a refund.</summary>
    public class Round5PartCV9Tests
    {
        // ---------- Q18 ----------

        [Test]
        public void Q18_ZeroQuote_IsRejected_NothingRemoved()
        {
            var ledgerGo = new GameObject("ledger");
            try
            {
                var ledger = ledgerGo.AddComponent<LedgerSystem>();
                ledger.SetStartingGold(0);
                ledger.Initialize();
                int removals = 0;
                bool ok = GuardedSaleRules.TryCommit("Q18", TransactionReplayGuard.Next("Q18", 0), 0, 0,
                    () => { removals++; return true; }, ledger, "NpcShopSell", "Cheap", 1, out int paid, out _);

                Assert.IsFalse(ok);
                Assert.AreEqual(0, removals);
                Assert.AreEqual(0, paid);
                Assert.AreEqual(0, ledger.Gold);
            }
            finally
            {
                Object.DestroyImmediate(ledgerGo);
            }
        }

        [Test]
        public void Q18_RealShopItems_AreNotZeroCapped_AndMessageIsClear()
        {
            ItemDatabase.EnsureLoaded();
            Assert.IsFalse(MarketPriceRules.IsSellBlockedByZeroCap("TomatoSeed"));
            Assert.IsFalse(MarketPriceRules.IsSellBlockedByZeroCap("Tomato"), "not shop-bought → no cap");
            StringAssert.Contains("0 gold", SellResultMessageRules.FormatZeroValue("Cheap Thing"));
        }

        // ---------- Q19 ----------

        [TestCase(500, 1, 36)]   // bonus capped at 180 − 144 = 36 per AM009
        [TestCase(20, 1, 20)]    // below cap → unchanged
        [TestCase(500, 2, 72)]   // two copies → 2 × 36
        [TestCase(500, 0, 0)]
        public void Q19_Am009Bonus_KeepsTotalUnder125Percent(int rawBonus, int copies, int expected)
        {
            Assert.AreEqual(expected, Am009FamilyVisitorSpendingRules.ClampBonusToDailyIncomeCap(rawBonus, copies, 144));
            if (copies > 0)
            {
                Assert.LessOrEqual(copies * 144 + expected, Mathf.FloorToInt(copies * 144 * Am009FamilyVisitorSpendingRules.MaxDailyIncomeRatio));
            }
        }

        [Test]
        public void Q19_DbIncomePerDay_IsUsedForTheCap()
        {
            Assert.AreEqual(144, Am009FamilyVisitorSpendingRules.ResolveAm009IncomePerDay());
            Assert.AreEqual(1.25f, Am009FamilyVisitorSpendingRules.MaxDailyIncomeRatio, 1e-6f);
        }

        // ---------- Q20 ----------

        [Test]
        public void Q20_BuildingSellBack_IsRefund_NotActiveIncome()
        {
            Assert.AreEqual("BuildingSellBack", FantasyMerchant.UI.NpcShopHeroBagSellBridge.ResolveLedgerSource("RS001"));
            Assert.AreEqual("NpcShopHeroBagSell", FantasyMerchant.UI.NpcShopHeroBagSellBridge.ResolveLedgerSource("Tomato"));
            Assert.IsFalse(ActivePlayDayTracker.IsActiveSource("BuildingSellBack"));
            Assert.IsTrue(ActivePlayDayTracker.IsActiveSource("NpcShopHeroBagSell"));
        }
    }
}
