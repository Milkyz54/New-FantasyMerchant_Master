using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 §14.2 — the same rule as <see cref="EconomyDashboardOperatingIncomeV9Tests"/>, in the two
    /// places that take a day-start baseline instead of reading the ledger's day tally.
    ///
    /// <para>Owner playtest 2026-12-06. The 7-day history read "Day -1: +5000G" on a save that had
    /// simply been loaded with 5,000 gold in it, and "Day 2 Conclusion" read "Gold earned: +0 /
    /// Gold spent: -0" on a day a 1,500 gold building was bought and sold back for 750. Different
    /// files, one shape of fault: a baseline captured at the wrong moment — one before the save
    /// file had been applied, one again on every scene load.</para>
    /// </summary>
    public sealed class DaySummaryBaselineSnapshotV9Tests
    {
        private GameObject ledgerGo;
        private LedgerSystem ledger;

        [SetUp]
        public void SetUp()
        {
            LedgerOperatingIncomeTracker.ResetSessionForTests();
            ActivePlayDayTracker.ResetForNewDay();
            EconomyDashboardHistoryRules.Clear();
            SleepDaySummaryBaselineStore.Clear();

            foreach (LedgerSystem stray in Object.FindObjectsByType<LedgerSystem>(
                         FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(stray.gameObject);
            }

            ledgerGo = new GameObject("Ledger_BaselineSnapshotTest");
            ledger = ledgerGo.AddComponent<LedgerSystem>();

            // Awake does not run on a component added in EditMode, so Instance stays null unless it
            // is set here; the bridge resolves the ledger through it.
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
            LedgerOperatingIncomeTracker.ResetSessionForTests();
            ActivePlayDayTracker.ResetForNewDay();
            EconomyDashboardHistoryRules.Clear();
            SleepDaySummaryBaselineStore.Clear();
        }

        // ---------- the signal both fixes read ----------

        [Test]
        public void TheLoadersGold_IsCountedSeparatelyFromEverythingElse()
        {
            StartLedgerAt(0);

            ledger.RecordIncome("MarketSell", 300);
            Assert.AreEqual(0, LedgerOperatingIncomeTracker.SaveSyncTotalGold,
                "A sale is not the loader writing the saved balance.");

            ledger.RecordIncome("SaveLoadSync", 5000);
            Assert.AreEqual(5000, LedgerOperatingIncomeTracker.SaveSyncTotalGold);

            ledger.RecordIncome("SaveLoadSync", 120);
            Assert.AreEqual(5120, LedgerOperatingIncomeTracker.SaveSyncTotalGold,
                "A second load in the same session adds to the total; it does not replace it.");
        }

        [Test]
        public void TheLoadersTotal_SurvivesTheNightlyReset()
        {
            StartLedgerAt(0);
            ledger.RecordIncome("SaveLoadSync", 5000);

            LedgerOperatingIncomeTracker.ResetForNewDay();

            Assert.AreEqual(0, LedgerOperatingIncomeTracker.OperatingIncomeToday,
                "The day tally still clears.");
            Assert.AreEqual(5000, LedgerOperatingIncomeTracker.SaveSyncTotalGold,
                "The session total must not clear, or a baseline taken yesterday would read it as "
                + "money that arrived today.");
        }

        // ---------- the dashboard's 7-day history ----------

        [Test]
        public void LoadingASave_IsNotLockedIntoTheHistoryAsADaysProfit()
        {
            // The ledger holds the gold it had before the save file was read, which is what the
            // bridge's AfterSceneLoad bootstrap sees.
            StartLedgerAt(0);
            EconomyDashboardHistoryDayAdvanceBridge.ResetDayStartGold();

            ledger.RecordIncome("SaveLoadSync", 5000);
            AdvanceDay();

            Assert.AreEqual(0, ReadHistoryDay(0),
                "Loading a 5,000 gold save and sleeping once recorded +5000G as that day's profit.");
        }

        [Test]
        public void ARealTradingDay_IsStillRecorded()
        {
            StartLedgerAt(5000);
            EconomyDashboardHistoryDayAdvanceBridge.ResetDayStartGold();

            ledger.RecordIncome("MarketSell", 300);
            ledger.TryRecordExpense("BuildingOpex", 100);
            AdvanceDay();

            Assert.AreEqual(200, ReadHistoryDay(0));
        }

        [Test]
        public void ALoadInTheMiddleOfTheDay_DoesNotInflateThatNightsPoint()
        {
            StartLedgerAt(5000);
            EconomyDashboardHistoryDayAdvanceBridge.ResetDayStartGold();

            ledger.RecordIncome("MarketSell", 300);
            ledger.RecordIncome("SaveLoadSync", 2000);
            AdvanceDay();

            Assert.AreEqual(300, ReadHistoryDay(0),
                "Only the 300 was traded; the 2,000 arrived with a save file.");
        }

        [Test]
        public void TheDayAfterALoad_StartsFromTheLoadedBalance()
        {
            StartLedgerAt(0);
            EconomyDashboardHistoryDayAdvanceBridge.ResetDayStartGold();
            ledger.RecordIncome("SaveLoadSync", 5000);
            AdvanceDay();

            ledger.RecordIncome("MarketSell", 400);
            AdvanceDay();

            Assert.AreEqual(0, ReadHistoryDay(0), "Day one: the load only.");
            Assert.AreEqual(400, ReadHistoryDay(1),
                "Day two must measure against the loaded 5,000, not against zero.");
        }

        // ---------- the baseline "Day N Conclusion" measures against ----------

        [Test]
        public void TheFirstCaptureOfADay_IsTheOneThatCounts()
        {
            SleepDaySummaryBaselineStore.Capture(2, 5000, 1, 0);

            Assert.IsTrue(SleepDaySummaryBaselineStore.HasCaptureForDay(2),
                "Walking into a shop rebuilds SleepPanel; its Awake must find this and not start "
                + "the day again at the shop door.");
            Assert.AreEqual(5000, SleepDaySummaryBaselineStore.Balance);
            Assert.AreEqual(1, SleepDaySummaryBaselineStore.DungeonClears);
        }

        [Test]
        public void ANewDay_TakesANewBaseline()
        {
            SleepDaySummaryBaselineStore.Capture(2, 5000, 1, 0);

            Assert.IsFalse(SleepDaySummaryBaselineStore.HasCaptureForDay(3),
                "Waking up on day 3 must not be answered with day 2's baseline.");

            SleepDaySummaryBaselineStore.Capture(3, 4250, 1, 5000);
            Assert.AreEqual(4250, SleepDaySummaryBaselineStore.Balance);
            Assert.AreEqual(5000, SleepDaySummaryBaselineStore.SaveSyncTotalAtCapture);
            Assert.IsFalse(SleepDaySummaryBaselineStore.HasCaptureForDay(2));
        }

        [Test]
        public void DayZero_IsATellableDayAndNotAnEmptyStore()
        {
            Assert.IsFalse(SleepDaySummaryBaselineStore.HasCaptureForDay(0),
                "Nothing captured yet.");

            SleepDaySummaryBaselineStore.Capture(0, 5000, 0, 0);
            Assert.IsTrue(SleepDaySummaryBaselineStore.HasCaptureForDay(0),
                "Day 0 is the first day of a new game, not the store's 'empty' value.");
        }

        // ---------- helpers ----------

        private void StartLedgerAt(int gold)
        {
            ledger.SetStartingGold(gold);
            ledger.Initialize();
        }

        private static void AdvanceDay()
        {
            typeof(EconomyDashboardHistoryDayAdvanceBridge)
                .GetMethod("HandleDayAdvanced", BindingFlags.NonPublic | BindingFlags.Static)
                .Invoke(null, new object[] { 0 });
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
