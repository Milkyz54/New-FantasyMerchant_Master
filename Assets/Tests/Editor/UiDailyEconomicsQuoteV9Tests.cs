using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 round 6 A1/A5 — building ROI numbers, sell-list price = sale quote, loan page numbers.</summary>
    public class UiDailyEconomicsQuoteV9Tests
    {
        [SetUp]
        public void SetUp()
        {
            MarketDemandState.ResetForTests();
        }

        [TearDown]
        public void TearDown()
        {
            MarketDemandState.ResetForTests();
        }

        [Test]
        public void Roi_UsesDailyFields_PaybackCeil()
        {
            var def = new BuildingEntryJson { id = "T", npcBuyPrice = 1000, incomePerDay = 81, opexPerDay = 10, incomePerHour = 999, opexGold = 999 };

            Assert.AreEqual(71, BuildingDailyEconomicsDisplayRules.ResolveNetPerDay(def));
            Assert.AreEqual(15, BuildingDailyEconomicsDisplayRules.ResolvePaybackDays(def), "ceil(1000/71)=15");
            string line = BuildingDailyEconomicsDisplayRules.FormatLine(def);
            StringAssert.Contains("Income/day 81 G", line);
            StringAssert.Contains("Opex/day 10 G", line);
            StringAssert.Contains("Payback 15 days", line);
            StringAssert.DoesNotContain("999", line, "legacy hourly fields are not shown");
        }

        [Test]
        public void Roi_NoPayback_WhenNetNotPositive_AndEmptyWhenNoDailyNumbers()
        {
            var loss = new BuildingEntryJson { npcBuyPrice = 500, incomePerDay = 0, opexPerDay = 20 };
            Assert.AreEqual(BuildingDailyEconomicsDisplayRules.NoPayback, BuildingDailyEconomicsDisplayRules.ResolvePaybackDays(loss));
            StringAssert.Contains("no payback", BuildingDailyEconomicsDisplayRules.FormatLine(loss));

            Assert.AreEqual(string.Empty, BuildingDailyEconomicsDisplayRules.FormatLine(new BuildingEntryJson { npcBuyPrice = 10000 }));
            Assert.AreEqual(string.Empty, BuildingDailyEconomicsDisplayRules.FormatLine(null));
        }

        [Test]
        public void Roi_RealBuildingDb_MatchesSettlementFields()
        {
            BuildingDataCatalog.EnsureLoaded();
            Assert.IsTrue(BuildingDataCatalog.TryGetBuilding("AM007", out BuildingEntryJson am007));
            Assert.AreEqual(am007.incomePerDay - am007.opexPerDay, BuildingDailyEconomicsDisplayRules.ResolveNetPerDay(am007));
            StringAssert.Contains($"Income/day {am007.incomePerDay:N0} G", BuildingDailyEconomicsDisplayRules.FormatLine(am007));
        }

        [Test]
        public void SellListPrice_EqualsSaleQuote_NpcShopChannel()
        {
            const string id = "FlowerFeed";
            int basePrice = NpcShopHeroBagSellBridge.GetDisplaySellUnitPrice(id);
            Assume.That(basePrice, Is.GreaterThan(0));

            long expected = MarketPriceRules.QuoteTotal(basePrice, 1, MarketDemandState.GetQ(id), 1.0, 1.0, 1.0,
                MarketChannelRules.Multiplier(MarketSellChannel.NpcShop),
                MarketPriceRules.ResolveShopBuyBackCap(id));

            Assert.AreEqual(expected, NpcShopHeroBagSellBridge.QuoteSellOne(id, basePrice));
            Assert.AreEqual(expected, NpcShopHeroBagSellBridge.GetQuotedSellUnitPrice(id));
        }

        [Test]
        public void SellListPrice_FollowsDemand_AfterSales()
        {
            const string id = "FlowerFeed";
            int before = NpcShopHeroBagSellBridge.GetQuotedSellUnitPrice(id);
            MarketDemandState.AddSold(id, 50);
            int after = NpcShopHeroBagSellBridge.GetQuotedSellUnitPrice(id);
            Assert.LessOrEqual(after, before, "list price uses the same per-piece Q as the sale");
        }

        [Test]
        public void SellListPrice_Building_IsFixedSellBack()
        {
            BuildingDataCatalog.EnsureLoaded();
            Assert.IsTrue(BuildingDataCatalog.TryGetBuilding("AM007", out BuildingEntryJson def));
            Assert.AreEqual(System.Math.Max(0, def.sellBackPrice), NpcShopHeroBagSellBridge.GetQuotedSellUnitPrice("AM007"));
        }

        [Test]
        public void Loan_Numbers_MirrorCityFinanceFormula()
        {
            // STARTER_LOAN: 10,000 @ 10 % over 7 days, miss 10 %.
            int total = LoanInfoDisplayRules.ResolveTotalRepay(10000, 0.10f);
            Assert.AreEqual(11000, total);
            int installment = LoanInfoDisplayRules.ResolveInstallment(total, 7);
            Assert.AreEqual(1572, installment, "ceil(11000/7)");
            Assert.AreEqual(158, LoanInfoDisplayRules.ResolveMissPenalty(installment, 0.10f));
            Assert.AreEqual(3, LoanInfoDisplayRules.ResolveCoverageDays(5000, installment));
            Assert.AreEqual(0, LoanInfoDisplayRules.ResolveCoverageDays(5000, 0));

            string offer = LoanInfoDisplayRules.FormatOffer(10000, 0.10f, 7, 0.10f);
            StringAssert.Contains("Total repay 11,000 G", offer);
            StringAssert.Contains("1,572 G/day for 7 days", offer);
            StringAssert.Contains($"Overdue > {LoanDelinquencyActionRules.SabotageThresholdDays} days", offer);

            string active = LoanInfoDisplayRules.FormatActive(9428, 1572, 2, 5000);
            StringAssert.Contains("covers 3 day(s)", active);
            StringAssert.Contains("overdue 2 day(s)", active);
        }

        [Test]
        public void CityDefense_NotWiredNote_IsShown()
        {
            Assert.IsFalse(string.IsNullOrWhiteSpace(HeroManagementPanel.CityDefenseNotWiredNote));
        }
    }
}
