using System.Reflection;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Plan V9 §14.1 row 2 — "Operating revenue − Operating expense (E05) แยก CapEx/Financing/Refund".
    /// §14.2 covered the income half; these pin the expense half.
    ///
    /// <para>The plan has no table for expenses, so the categories are the owner's decision of
    /// 2026-12-19: everything permanent is capital, loan payments are financing, the rest is
    /// operating. Owner also kept "Day N Conclusion" on the full amount spent, so nothing here
    /// touches that screen.</para>
    /// </summary>
    public sealed class EconomyDashboardOperatingExpenseV9Tests
    {
        private GameObject ledgerGo;
        private GameObject panelGo;
        private LedgerSystem ledger;

        [SetUp]
        public void SetUp()
        {
            LedgerOperatingIncomeTracker.ResetSessionForTests();
            ActivePlayDayTracker.ResetForNewDay();
            EconomyDashboardHistoryRules.Clear();

            ledgerGo = new GameObject("Ledger_OperatingExpenseTest");
            ledger = ledgerGo.AddComponent<LedgerSystem>();
            ledger.SetStartingGold(5000);
            ledger.Initialize();

            // Awake does not run for a component added in EditMode, so Instance has to be set here.
            SetLedgerInstance(ledger);
        }

        [TearDown]
        public void TearDown()
        {
            if (panelGo != null)
            {
                Object.DestroyImmediate(panelGo);
            }

            Object.DestroyImmediate(ledgerGo);
            SetLedgerInstance(null);
            LedgerOperatingIncomeTracker.ResetSessionForTests();
            ActivePlayDayTracker.ResetForNewDay();
            EconomyDashboardHistoryRules.Clear();
        }

        // ---------- every expense name the game passes today ----------

        [TestCase("NpcBuildingBuy", LedgerExpenseCategory.Capital)]
        [TestCase("BuildingUpgrade", LedgerExpenseCategory.Capital)]
        [TestCase("HouseUpgrade", LedgerExpenseCategory.Capital)]
        [TestCase("equipment_upgrade", LedgerExpenseCategory.Capital)]
        [TestCase("UtilityBlueprint_UT001", LedgerExpenseCategory.Capital)]
        [TestCase("UtilityUpgrade_UT001", LedgerExpenseCategory.Capital)]
        [TestCase("RobinConstruction_Buy_bed_01", LedgerExpenseCategory.Capital)]
        [TestCase("RobinFarmDeco_Buy_fence_01", LedgerExpenseCategory.Capital)]
        [TestCase("LoanInstallment", LedgerExpenseCategory.Financing)]
        [TestCase("LoanManualRepay", LedgerExpenseCategory.Financing)]
        [TestCase("SaveLoadSync", LedgerExpenseCategory.Technical)]
        [TestCase("BuildingOpex_EC003", LedgerExpenseCategory.Operating)]
        [TestCase("DailyMaintenance", LedgerExpenseCategory.Operating)]
        [TestCase("MaintenanceDebtPaydown", LedgerExpenseCategory.Operating)]
        [TestCase("UtilityMaintenance", LedgerExpenseCategory.Operating)]
        [TestCase("BuildingRepair", LedgerExpenseCategory.Operating)]
        [TestCase("CityRepair", LedgerExpenseCategory.Operating)]
        [TestCase("equipment_repair", LedgerExpenseCategory.Operating)]
        [TestCase("NpcShop_TomatoSeed", LedgerExpenseCategory.Operating)]
        [TestCase("WeddingShop_Buy_Rose", LedgerExpenseCategory.Operating)]
        [TestCase("DeathPenalty", LedgerExpenseCategory.Operating)]
        [TestCase("something_invented_next_year", LedgerExpenseCategory.Operating)]
        [TestCase("", LedgerExpenseCategory.Operating)]
        public void EachExpense_LandsInTheCategoryTheOwnerChose(string source, LedgerExpenseCategory expected)
        {
            Assert.AreEqual(expected, LedgerExpenseCategoryRules.Classify(source));
        }

        // ---------- the economy dashboard ----------

        [Test]
        public void BuyingABuilding_IsNotACostOfTheDay()
        {
            Assert.IsTrue(ledger.TryRecordExpense("NpcBuildingBuy", 1500));
            Assert.IsTrue(ledger.TryRecordExpense("BuildingOpex_EC003", 50));

            EconomyDashboardMetricsSnapshot s = Snapshot();

            Assert.AreEqual(50, s.ExpenseToday);
            Assert.AreEqual(-50, s.PnlToday);
            Assert.AreEqual(1500, s.CapitalExpenseToday, "It has to be shown apart, not lost.");
            Assert.AreEqual(3450, s.Balance, "The gold still left.");
            Assert.AreEqual(1550, s.ConsumptionGold, "The Consumption tile keeps showing everything spent.");
        }

        [Test]
        public void ALoan_IsFinancingInBothDirections()
        {
            ledger.RecordIncome("LoanDisbursement", 10000);
            Assert.IsTrue(ledger.TryRecordExpense("LoanInstallment", 550));

            EconomyDashboardMetricsSnapshot s = Snapshot();

            Assert.AreEqual(0, s.PnlToday, "Neither borrowing nor repaying is trading.");
            Assert.AreEqual(10000, s.FinancingIncomeToday);
            Assert.AreEqual(550, s.FinancingExpenseToday);
        }

        [Test]
        public void SellingABuildingBack_IsARefund_AndTheDayBreaksEven()
        {
            Assert.IsTrue(ledger.TryRecordExpense("NpcBuildingBuy", 1500));
            ledger.RecordIncome("BuildingSellBack", 750);

            EconomyDashboardMetricsSnapshot s = Snapshot();

            Assert.AreEqual(0, s.PnlToday);
            Assert.AreEqual(1500, s.CapitalExpenseToday);
            Assert.AreEqual(750, s.RefundIncomeToday);
        }

        [Test]
        public void TheLoader_IsInNoCategoryInEitherDirection()
        {
            // §3.2 files SaveLoadSync as Technical. A save with less gold than the ledger books it as
            // an expense, which is the direction §14.2's fix could not see.
            Assert.IsTrue(ledger.TryRecordExpense("SaveLoadSync", 4000));
            ledger.RecordIncome("SaveLoadSync", 2000);

            EconomyDashboardMetricsSnapshot s = Snapshot();

            Assert.AreEqual(0, s.ExpenseToday);
            Assert.AreEqual(0, s.PnlToday);
            Assert.AreEqual(0, s.CapitalExpenseToday);
            Assert.AreEqual(0, s.FinancingIncomeToday);
            Assert.AreEqual(0, s.FinancingExpenseToday);
            Assert.AreEqual(0, s.RefundIncomeToday);
        }

        [Test]
        public void ARefusedPayment_IsNotCounted()
        {
            Assert.IsFalse(ledger.TryRecordExpense("NpcBuildingBuy", 999999), "guard: not affordable");

            Assert.AreEqual(0, Snapshot().CapitalExpenseToday, "No gold left, so nothing was bought.");
        }

        [Test]
        public void TheLedgersOwnFigures_AreUntouched()
        {
            Assert.IsTrue(ledger.TryRecordExpense("NpcBuildingBuy", 1500));
            Assert.IsTrue(ledger.TryRecordExpense("LoanInstallment", 550));

            Assert.AreEqual(2050, ledger.GetTodaySummary().GoldSpent);
            Assert.AreEqual(2950, ledger.GetBalance());
        }

        [Test]
        public void TheNightlyReset_ClearsEveryCategory()
        {
            ledger.RecordIncome("LoanDisbursement", 1000);
            ledger.RecordIncome("BuildingSellBack", 100);
            ledger.TryRecordExpense("NpcBuildingBuy", 100);
            ledger.TryRecordExpense("LoanInstallment", 100);
            ledger.TryRecordExpense("DailyMaintenance", 100);

            LedgerOperatingIncomeTracker.ResetForNewDay();

            EconomyDashboardMetricsSnapshot s = Snapshot();
            Assert.AreEqual(0, s.ExpenseToday);
            Assert.AreEqual(0, s.CapitalExpenseToday);
            Assert.AreEqual(0, s.FinancingIncomeToday);
            Assert.AreEqual(0, s.FinancingExpenseToday);
            Assert.AreEqual(0, s.RefundIncomeToday);
            Assert.AreEqual(200, LedgerOperatingIncomeTracker.NonOperatingExpenseTotalGold,
                "The session total is read as a difference, so clearing it would corrupt the history.");
        }

        // ---------- the other three places that print the day's P&L ----------

        [Test]
        public void TheNightsHistoryPoint_MatchesTheLiveFigure()
        {
            EconomyDashboardHistoryDayAdvanceBridge.ResetDayStartGold();
            ledger.RecordIncome("MarketSell", 400);
            ledger.RecordIncome("LoanDisbursement", 10000);
            ledger.TryRecordExpense("NpcBuildingBuy", 1500);
            ledger.TryRecordExpense("LoanInstallment", 550);
            ledger.TryRecordExpense("BuildingOpex_EC003", 50);
            int live = Snapshot().PnlToday;

            AdvanceDay();

            Assert.AreEqual(350, live);
            Assert.AreEqual(live, ReadHistoryDay(0),
                "§14.1 row 2 asks for one figure, as a preview during the day and at its end.");
        }

        [Test]
        public void YesterdaysPurchase_DoesNotLeakIntoTonight()
        {
            EconomyDashboardHistoryDayAdvanceBridge.ResetDayStartGold();
            ledger.TryRecordExpense("NpcBuildingBuy", 1500);
            AdvanceDay();

            ledger.TryRecordExpense("DailyMaintenance", 30);
            AdvanceDay();

            Assert.AreEqual(0, ReadHistoryDay(0));
            Assert.AreEqual(-30, ReadHistoryDay(1));
        }

        [Test]
        public void TheSparkline_PlotsTheOperatingFigure_AndSkipsADayWithNone()
        {
            var buffer = new int[EconomyDashboardHistoryRules.MaxDays];

            ledger.TryRecordExpense("NpcBuildingBuy", 1500);
            Assert.AreEqual(0, EconomyDashboardHistoryDisplayRules.BuildDisplayPnlSeries(buffer, ledger),
                "Only a building was bought; there is no operating result to plot.");

            ledger.TryRecordExpense("DailyMaintenance", 30);
            Assert.AreEqual(1, EconomyDashboardHistoryDisplayRules.BuildDisplayPnlSeries(buffer, ledger));
            Assert.AreEqual(-30, buffer[0]);
        }

        [Test]
        public void TheCityDashboard_ShowsTheSameFigure()
        {
            ledger.TryRecordExpense("NpcBuildingBuy", 1500);
            ledger.TryRecordExpense("BuildingOpex_EC003", 50);

            // Inactive so the hotkey Update loop never runs.
            panelGo = new GameObject("__CityDashboardPanel_ExpenseTest");
            panelGo.SetActive(false);
            CityDashboardPanel panel = panelGo.AddComponent<CityDashboardPanel>();
            InvokePrivate(panel, "BuildUi");
            InvokePrivate(panel, "RefreshStats");

            FieldInfo field = typeof(CityDashboardPanel).GetField(
                "pnlText", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.AreEqual("Today P&L: -50 gold", ((Text)field.GetValue(panel)).text);
        }

        // ---------- helpers ----------

        private EconomyDashboardMetricsSnapshot Snapshot()
        {
            return EconomyDashboardMetricsSnapshotRules.BuildSnapshot(ledger, null, null, false);
        }

        private static void InvokePrivate(object target, string method)
        {
            target.GetType()
                .GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(target, null);
        }

        private static void AdvanceDay()
        {
            typeof(EconomyDashboardHistoryDayAdvanceBridge)
                .GetMethod("HandleDayAdvanced", BindingFlags.NonPublic | BindingFlags.Static)
                .Invoke(null, new object[] { 0 });
            LedgerOperatingIncomeTracker.ResetForNewDay();
        }

        private static int ReadHistoryDay(int index)
        {
            int[] values = new int[EconomyDashboardHistoryRules.MaxDays];
            EconomyDashboardHistoryRules.CopyPnlValues(values, out int written);
            Assert.Greater(written, index, "No history point was recorded.");
            return values[index];
        }

        private static void SetLedgerInstance(LedgerSystem value)
        {
            typeof(LedgerSystem)
                .GetProperty("Instance", BindingFlags.Public | BindingFlags.Static)?
                .GetSetMethod(true)?
                .Invoke(null, new object[] { value });
        }
    }
}
