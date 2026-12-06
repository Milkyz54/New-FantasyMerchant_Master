using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 §14.2 — "สถิติที่ต้องตัดออก": SaveLoadSync, refunds and LoanDisbursement are not revenue.
    ///
    /// <para>Owner report 2026-12-06, from a day-3 dashboard: "Income today: 5,274G · Daily P&amp;L:
    /// +4,643G · Taxes (est.) 527G" on a save that started with 5,000 gold and had sold 260 gold of
    /// tools. Two faults, both covered here: the 5,000 the loader wrote was counted as revenue, and
    /// the day tally was never cleared, so day 3 was still showing days 1 and 2.</para>
    /// </summary>
    public sealed class EconomyDashboardOperatingIncomeV9Tests
    {
        private GameObject ledgerGo;
        private LedgerSystem ledger;

        [SetUp]
        public void SetUp()
        {
            DailySettlementCoordinator.ResetForTests();
            ActivePlayDayTracker.ResetForNewDay();
            LedgerOperatingIncomeTracker.ResetForNewDay();

            // The settlement clears the day tally through LedgerSystem.Instance, the way the rest of
            // the game reaches the ledger. An earlier test leaving its own ledger in that property
            // is what made this suite's first run report an uncleared expense.
            foreach (LedgerSystem stray in Object.FindObjectsByType<LedgerSystem>(
                         FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(stray.gameObject);
            }

            ledgerGo = new GameObject("Ledger_OperatingIncomeTest");
            ledger = ledgerGo.AddComponent<LedgerSystem>();
            ledger.SetStartingGold(0);
            ledger.Initialize();

            // Awake does not run for a component added in EditMode, so Instance - which Awake sets
            // in a real session and which the settlement reaches the ledger through - stays null.
            SetLedgerInstance(ledger);
        }

        [TearDown]
        public void TearDown()
        {
            if (ledgerGo != null)
            {
                Object.DestroyImmediate(ledgerGo);
            }

            SetLedgerInstance(null);
            DailySettlementCoordinator.ResetForTests();
            ActivePlayDayTracker.ResetForNewDay();
            LedgerOperatingIncomeTracker.ResetForNewDay();
        }

        private static void SetLedgerInstance(LedgerSystem value)
        {
            typeof(LedgerSystem)
                .GetProperty("Instance", BindingFlags.Public | BindingFlags.Static)?
                .GetSetMethod(true)?
                .Invoke(null, new object[] { value });
        }

        private EconomyDashboardMetricsSnapshot Snapshot()
        {
            return EconomyDashboardMetricsSnapshotRules.BuildSnapshot(ledger, null, null, false);
        }

        [Test]
        public void LoadingASave_IsNotRevenue_AndIsNotTaxed()
        {
            // Exactly what the owner saw: the loader syncing the ledger to a 5,000 gold save file.
            ledger.RecordIncome("SaveLoadSync", 5000);

            EconomyDashboardMetricsSnapshot s = Snapshot();

            Assert.AreEqual(0, s.IncomeToday, "Loading a save was reported as money earned today.");
            Assert.AreEqual(0, s.ProductionGold, "The Production tile reads the same figure.");
            Assert.AreEqual(0, s.EstimatedTaxGold, "Tax was estimated on gold the player never earned.");
            Assert.AreEqual(0, s.PnlToday, "Daily P&L became the balance.");
            Assert.AreEqual(5000, s.Balance, "The balance itself must still be the full amount.");
        }

        [Test]
        public void ASale_IsStillRevenue()
        {
            ledger.RecordIncome("NpcShopSell", 260);

            EconomyDashboardMetricsSnapshot s = Snapshot();

            Assert.AreEqual(260, s.IncomeToday);
            Assert.AreEqual(26, s.EstimatedTaxGold, "10% of a real sale is still owed.");
        }

        [TestCase("SaveLoadSync")]
        [TestCase("LoanDisbursement")]
        [TestCase("BuildingSellBack")]
        [TestCase("BuildingSellBackInventory")]
        [TestCase("BuildingRepairRefund")]
        [TestCase("HouseUpgradeRefund")]
        [TestCase("equipment_upgrade_refund")]
        [TestCase("WeddingShop_BuyRefund_WeddingRing")]
        public void TheThreeKindsNamedByPlan142_AreNotRevenue(string source)
        {
            Assert.IsFalse(
                LedgerOperatingIncomeTracker.IsOperatingIncome(source),
                $"\"{source}\" is counted as revenue; §14.2 lists it as a statistic to cut out.");
        }

        [TestCase("MarketSell")]
        [TestCase("NpcShopSell")]
        [TestCase("NpcShopHeroBagSell")]
        [TestCase("DungeonClear")]
        [TestCase("BossDrop")]
        [TestCase("PassiveIncome")]
        [TestCase("BuildingIncome_PR001")]
        [TestCase("Am009FamilyTourism")]
        [TestCase("WeddingShop_Sell_Rose")]
        [TestCase("something_invented_next_year")]
        public void EverythingElse_IsRevenue(string source)
        {
            // Exclusion, not inclusion: §14.2 names what to cut, so a source nobody listed counts.
            // A new way to earn gold must reach the dashboard without anyone updating a list.
            Assert.IsTrue(
                LedgerOperatingIncomeTracker.IsOperatingIncome(source),
                $"\"{source}\" is being dropped from revenue and §14.2 does not list it.");
        }

        [Test]
        public void ARefundOfABuilding_DoesNotLookLikeTradingProfit()
        {
            ledger.RecordIncome("MarketSell", 100);
            ledger.RecordIncome("BuildingSellBack", 100);

            Assert.AreEqual(100, Snapshot().IncomeToday, "Selling a building back was booked as revenue.");
            Assert.AreEqual(200, ledger.GetTodaySummary().GoldEarned, "The ledger itself must keep both.");
        }

        [Test]
        public void TheSettlement_ClearsTheDayTallies()
        {
            Assert.AreSame(
                ledger,
                LedgerSystem.Instance,
                "guard: the settlement clears the ledger it can reach, so this must be that ledger");

            ledger.RecordIncome("MarketSell", 400);
            ledger.TryRecordExpense("NpcShop_Hoe", 95);

            Assert.AreEqual(400, Snapshot().IncomeToday, "guard: the day has figures before settling");

            DailySettlementCoordinator.Settle(1, null, null, null);

            EconomyDashboardMetricsSnapshot s = Snapshot();
            Assert.AreEqual(0, s.IncomeToday, "Income today survived into the next day.");
            Assert.AreEqual(0, s.ExpenseToday, "Expense today survived into the next day.");
            Assert.AreEqual(
                0,
                ledger.GetTodaySummary().GoldEarned,
                "The ledger's own day tally was only ever cleared by the collapse-from-exhaustion "
                + "path, so sleeping in a bed left it running for the whole session.");
        }

        [Test]
        public void Section25_IsUnchangedByTheNewHook()
        {
            // The §14.2 call was added inside ActivePlayDayTracker.NotifyIncome, which is the file
            // that decides a real play day. It must still count only what it counted before.
            ledger.RecordIncome("SaveLoadSync", 5000);
            ledger.RecordIncome("BuildingSellBack", 5000);
            Assert.IsFalse(
                ActivePlayDayTracker.IsActivePlayDay(),
                "10,000 gold of non-active income turned an AFK day into a real play day.");

            ledger.RecordIncome("MarketSell", 150);
            Assert.IsTrue(ActivePlayDayTracker.IsActivePlayDay(), "150 gold of sales is a real play day.");
            Assert.AreEqual(150, ActivePlayDayTracker.ActiveIncomeToday);
        }
    }
}
