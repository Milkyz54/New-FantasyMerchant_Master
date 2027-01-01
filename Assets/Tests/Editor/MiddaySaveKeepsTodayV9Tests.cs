using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Save &amp; Quit at noon came back with "Income today: 0G" and a night summary without the morning.</summary>
    public sealed class MiddaySaveKeepsTodayV9Tests
    {
        private GameObject host;
        private LedgerSystem ledger;

        [SetUp]
        public void SetUp()
        {
            EquipmentIntegrationTestHost.SetInstanceNull(typeof(LedgerSystem));
            EndSession();
            host = new GameObject("__MiddaySaveTest");
            ledger = host.AddComponent<LedgerSystem>();
            typeof(LedgerSystem).GetProperty("Instance").SetValue(null, ledger);
            ledger.SetStartingGold(5000);
            ledger.Initialize();
            LedgerOperatingIncomeTracker.ResetSessionForTests();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(host);
            EquipmentIntegrationTestHost.SetInstanceNull(typeof(LedgerSystem));
            EndSession();
        }

        [Test]
        public void EveryFigureOfToday_ComesBack()
        {
            ledger.RecordIncome("MarketSell", 300);
            ledger.RecordIncome("LoanDisbursement", 1000);
            ledger.RecordIncome("BuildingSellBack", 750);
            Assert.IsTrue(ledger.TryRecordExpense("SeedPurchase", 40));
            Assert.IsTrue(ledger.TryRecordExpense("NpcBuildingBuy", 1500));
            Assert.IsTrue(ledger.TryRecordExpense("LoanInstallment", 550));
            Assert.AreEqual("300/40/1500/1000/550/750", Today(), "Test setup.");

            GameSaveFile file = SaveAndRelaunch();
            Assert.AreEqual("0/0/0/0/0/0", Today(), "Test setup: the session did not end.");
            EconomyV9SaveBridge.ApplyFromSaveFile(file);

            Assert.AreEqual("300/40/1500/1000/550/750", Today());
        }

        [Test]
        public void TonightsSummary_HasTheMorning_AndNotLastNightsUpkeepTwice()
        {
            // Last night: day 3 is closed, the upkeep is charged after it, and the summary shows both.
            ClosedDayTotals.Capture(3);
            Assert.IsTrue(ledger.TryRecordExpense("UtilityUpkeep", 100));
            ClosedDayTotals.Resolve(3, out _, out int shownLastNight, out _);
            Assert.AreEqual(100, shownLastNight, "Test setup: last night's summary showed the upkeep.");

            ledger.RecordIncome("MarketSell", 300);
            EconomyV9SaveBridge.ApplyFromSaveFile(SaveAndRelaunch());
            ledger.RecordIncome("MarketSell", 50);
            ClosedDayTotals.Capture(4);
            LedgerOperatingIncomeTracker.ResetForNewDay();
            ClosedDayTotals.Resolve(4, out int earned, out int spent, out _);

            Assert.AreEqual(350, earned, "The morning is missing.");
            Assert.AreEqual(0, spent, "Last night's upkeep was counted again.");
        }

        [Test]
        public void TheRowThisDayBecomes_HasTheMorningToo()
        {
            ledger.RecordIncome("MarketSell", 300);
            EconomyV9SaveBridge.ApplyFromSaveFile(SaveAndRelaunch());
            ledger.RecordIncome("MarketSell", 50);

            int dayStart = (int)typeof(EconomyDashboardHistoryDayAdvanceBridge)
                .GetField("dayStartGold", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
            Assert.AreEqual(350, ledger.Gold - dayStart);
        }

        [Test]
        public void TheMonthEndReport_CountsTheDaysBeforeTheGameWasClosed()
        {
            string report = null;
            System.Action<int, string> read = (month, text) => report = text;
            MonthlySummaryTracker.MonthCompleted += read;
            try
            {
                for (int day = 1; day <= 30; day++)
                {
                    // Closed and opened again twice within the month, once of it on the very evening a day was counted.
                    if (day == 9 || day == 21) EconomyV9SaveBridge.ApplyFromSaveFile(SaveAndRelaunch());
                    if (day == 21) Assert.IsFalse(MonthlySummaryTracker.CaptureDay(Earned(20, 5)), "The evening before the save was counted twice.");
                    MonthlySummaryTracker.CaptureDay(Earned(day, day == 4 ? 900 : 10));
                }
            }
            finally
            {
                MonthlySummaryTracker.MonthCompleted -= read;
            }

            StringAssert.Contains("Days recorded: 30", report);
            StringAssert.Contains("Best day: Day 4", report);
            Assert.AreEqual((0, 30), (MonthlySummaryTracker.Totals.DaysRecorded, MonthlySummaryTracker.LastCapturedDayNumber), "The next month does not begin at nothing.");
        }

        [Test]
        public void AnotherGame_AndASaveFromBefore_BeginTheirMonthAtNothing()
        {
            MonthlySummaryTracker.CaptureDay(Earned(7, 300));
            EconomyV9SaveBridge.ApplyFromSaveFile(new GameSaveFile());
            Assert.AreEqual((0, -1), (MonthlySummaryTracker.Totals.DaysRecorded, MonthlySummaryTracker.LastCapturedDayNumber), "A new game has days of the game before it.");

            MonthlySummaryTracker.CaptureDay(Earned(7, 300));
            EconomyV9SaveBridge.ApplyFromSaveFile(JsonUtility.FromJson<GameSaveFile>("{\"saveDataVersion\":1,\"gold\":0}"));
            Assert.AreEqual((0, -1), (MonthlySummaryTracker.Totals.DaysRecorded, MonthlySummaryTracker.LastCapturedDayNumber));
            Assert.IsTrue(MonthlySummaryTracker.CaptureDay(Earned(7, 300)), "The first evening after an older save is not counted.");
        }

        private static MonthlyDayRecord Earned(int day, int gold) => new() { DayNumber = day, GoldEarned = gold };

        [Test]
        public void ASaveFromBefore_StartsTheDayAtZero()
        {
            ledger.RecordIncome("MarketSell", 300);
            EconomyV9SaveBridge.ApplyFromSaveFile(JsonUtility.FromJson<GameSaveFile>("{\"saveDataVersion\":1,\"gold\":0}"));
            Assert.AreEqual("0/0/0/0/0/0", Today());
        }

        private static GameSaveFile SaveAndRelaunch()
        {
            var file = new GameSaveFile();
            EconomyV9SaveBridge.PopulateCaptureFields(file);
            EndSession();
            return JsonUtility.FromJson<GameSaveFile>(JsonUtility.ToJson(file));
        }

        private static string Today()
        {
            return LedgerOperatingIncomeTracker.OperatingIncomeToday
                + "/" + LedgerOperatingIncomeTracker.OperatingExpenseToday
                + "/" + LedgerOperatingIncomeTracker.CapitalExpenseToday
                + "/" + LedgerOperatingIncomeTracker.FinancingIncomeToday
                + "/" + LedgerOperatingIncomeTracker.FinancingExpenseToday
                + "/" + LedgerOperatingIncomeTracker.RefundIncomeToday;
        }

        private static void EndSession()
        {
            LedgerOperatingIncomeTracker.ResetSessionForTests();
            ClosedDayTotals.Clear();
            DailySettlementCoordinator.ResetForTests();
            ActivePlayDayTracker.ResetForNewDay();
            MonthlySummaryTracker.ResetMonth();
        }
    }
}
