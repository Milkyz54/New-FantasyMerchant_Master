using System.Collections;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using FantasyMerchant.Utilities;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// The day's end when midnight finds the hero still up.
    ///
    /// <para>Measured on the code before this fix, on day 4 after borrowing 10,000 and buying a 1,500
    /// gold building: the summary read "Day 6, +0, -0", the hero woke on day 6 and two installments
    /// were paid. Running out of stamina used to end the day as well; the owner chose plan 22.4 instead
    /// on 2026-12-19, so it no longer does.</para>
    ///
    /// <para>The whole chain is driven for real - clock tick, forced sleep, settlement, summary - and read
    /// back from the month tracker, which records exactly what the summary was given. There is no
    /// SaveSystem in the fixture, so no save file is written; the one PlayerPrefs key a sleep writes
    /// (utility placements) is put back afterwards.</para>
    /// </summary>
    public sealed class CollapseDaySummaryV9Tests
    {
        private const int DayFour = 3; // TotalDaysElapsed while the HUD reads Day 4

        private GameObject root;
        private LedgerSystem ledger;
        private DailyCycleSystem daily;
        private TimeSystem time;
        private CityFinanceSystem finance;
        private GameBootstrapper boot;
        private StaminaDepletionHandler handler;
        private int daysAdvanced;
        private string savedUtilityPlacements;

        [SetUp]
        public void SetUp()
        {
            savedUtilityPlacements = PlayerPrefs.HasKey(UtilityPlacedBuildingSaveBridge.PlayerPrefsKey)
                ? PlayerPrefs.GetString(UtilityPlacedBuildingSaveBridge.PlayerPrefsKey)
                : null;
            SleepEditModeTestIsolationRules.PurgeTransientSleepTestHosts();

            // The sequence takes the first one it finds of each of these, so one left behind by another
            // test would answer instead of this fixture's - and a stray SaveSystem would really save.
            DestroyAll<LedgerSystem>();
            DestroyAll<DungeonSystem>();
            DestroyAll<SaveSystem>();

            ResetStatics();
            SleepSequence.FadeDurationScaleForTests = 0f;

            // The sequence only shows a summary when there is a canvas to put it on.
            root = new GameObject("CollapseDaySummaryTest", typeof(Canvas));
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

            ledger = Child<LedgerSystem>();
            ledger.SetStartingGold(5000);
            ledger.Initialize();
            SetLedgerInstance(ledger);

            daily = Child<DailyCycleSystem>();
            daily.Initialize();
            daily.ApplyLoadedTotalDaysElapsed(DayFour);
            daysAdvanced = 0;
            daily.OnDayAdvanced += _ => daysAdvanced++;

            time = Child<TimeSystem>();
            time.Initialize();
            Child<GameClock>();

            CityBuildingSystem city = Child<CityBuildingSystem>();
            city.Initialize(ledger, null);
            finance = Child<CityFinanceSystem>();
            SetField(finance, "loanPlansCsv", new TextAsset(
                "PlanId,Principal,InterestRate,TermDays,MissPenaltyRate\nTEST,10000,0.10,20,0.10\n"));
            finance.Initialize(ledger, city, daily);
            finance.SetLoansEnabled(true);

            PassiveIncomeSystem passive = Child<PassiveIncomeSystem>();
            passive.Initialize(ledger);

            boot = Child<GameBootstrapper>();
            SetField(boot, "dailyCycle", daily);
            SetField(boot, "time", time);
            SetField(boot, "passiveIncome", passive);
            SetField(boot, "cityFinance", finance);
            Call(boot, "WireDailyIncomeTrigger");

            handler = Child<StaminaDepletionHandler>();
            SetField(handler, "messageDurationSeconds", 0f);
            // Already "home", so the handler does not try to load a scene in edit mode.
            SetField(handler, "mainSceneName", SceneManager.GetActiveScene().name);
            Call(handler, "BindSystems");
        }

        [TearDown]
        public void TearDown()
        {
            SleepSequence.FadeDurationScaleForTests = 1f;
            Object.DestroyImmediate(root);
            SleepEditModeTestIsolationRules.PurgeTransientSleepTestHosts();
            SetLedgerInstance(null);
            ResetStatics();

            // Every sleep snapshots the utility buildings, which brings this into being. Left
            // behind, it closes the night market and raises utility alerts in the tests that follow.
            DestroyAll<UtilitiesManager>();
            if (savedUtilityPlacements == null)
            {
                PlayerPrefs.DeleteKey(UtilityPlacedBuildingSaveBridge.PlayerPrefsKey);
            }
            else
            {
                PlayerPrefs.SetString(UtilityPlacedBuildingSaveBridge.PlayerPrefsKey, savedUtilityPlacements);
            }

            PlayerPrefs.Save();
        }

        [UnityTest]
        public IEnumerator OutOfStamina_DoesNotEndTheDay()
        {
            Call(handler, "HandleStaminaDepleted");
            for (int i = 0; i < 30; i++)
            {
                EditorApplication.QueuePlayerLoopUpdate();
                yield return null;
            }

            Assert.AreEqual(0, daysAdvanced, "Plan 22.4: rest or eat, then carry on.");
            Assert.AreEqual(0, MonthlySummaryTracker.Totals.DaysRecorded);
        }

        [UnityTest]
        public IEnumerator Midnight_EndsOneDay_AndSettlesItOnce()
        {
            BorrowAndBuild();

            HitMidnight();
            yield return WaitForWake();

            Assert.AreEqual(1, daysAdvanced, "The clock closed the day; the sleep must not close another.");
            Assert.AreEqual(5, daily.TotalDaysElapsed + 1, "Day 4 ends, day 5 begins - not day 6.");
            Assert.AreEqual(10450, finance.OutstandingLoanDebt, "One installment for one day.");
            AssertDayFourSummary();
        }

        [UnityTest]
        public IEnumerator Midnight_LeavesAHeroWhoIsAlreadyInBedAlone()
        {
            SleepPanel bed = Child<SleepPanel>();
            SetField(bed, "pendingSleepAfterSummary", true); // the bed has ended the day; its summary is open

            HitMidnight();
            yield return null;

            Assert.IsFalse((bool)Field(handler, "transitioning").GetValue(handler),
                "A second sleep would start on top of the one in progress.");
        }

        [UnityTest]
        public IEnumerator ReadingTheSummaryPastMidnight_DoesNotCostAnotherDay()
        {
            BorrowAndBuild();
            HitMidnight();
            yield return WaitForSummary();

            Call(boot, "AdvanceTimeAndDayCycle"); // an hour goes by with the summary still open
            yield return WaitForWake();

            Assert.AreEqual(1, daysAdvanced, "The day had already ended; the clock ended it again.");
            Assert.AreEqual(10450, finance.OutstandingLoanDebt);
        }

        [UnityTest]
        public IEnumerator TheClockIsAtMorning_AsSoonAsTheDayHasEnded()
        {
            HitMidnight();
            yield return WaitForSummary();

            Assert.AreEqual(6, time.CurrentHour,
                "Left at 00:00 it reaches 02:00 behind the summary, where the other forced sleep is waiting.");
            yield return WaitForWake();
        }

        [UnityTest]
        public IEnumerator EarningsAndCosts_AreBothShown()
        {
            ledger.RecordIncome("MarketSell", 400);
            ledger.RecordIncome("BuildingSellBack", 750);
            ledger.TryRecordExpense("NpcShop_TomatoSeed", 30);
            ledger.RecordTodayItemCollected(6);

            HitMidnight();
            yield return WaitForWake();

            MonthlyTotals shown = MonthlySummaryTracker.Totals;
            Assert.AreEqual(400, shown.GoldEarned, "A refund is not earnings (plan 14.2).");
            Assert.AreEqual(30, shown.GoldSpent);
            Assert.AreEqual(6, shown.FarmCropUnits);
        }

        [UnityTest]
        public IEnumerator Midnight_KeepsTheDaysHarvest()
        {
            ledger.RecordTodayItemCollected(6);
            HitMidnight();
            yield return WaitForWake();

            Assert.AreEqual(6, MonthlySummaryTracker.Totals.FarmCropUnits,
                "The settlement clears the ledger's day before the forced sleep starts.");
        }

        [UnityTest]
        public IEnumerator TheNextDay_IsNotMistakenForARepeat()
        {
            HitMidnight();
            yield return WaitForWake();

            bool captured = MonthlySummaryTracker.CaptureDay(new MonthlyDayRecord { DayNumber = 5, GoldEarned = 100 });

            Assert.IsTrue(captured, "Day 4 was recorded as day 5, so the month report dropped the real day 5.");
            Assert.AreEqual(2, MonthlySummaryTracker.Totals.DaysRecorded);
        }

        [UnityTest]
        public IEnumerator DungeonsCleared_CountsOnlyToday()
        {
            DungeonSystem dungeon = Child<DungeonSystem>();
            SetField(dungeon, "clearCount", 7);
            SleepDaySummaryBaselineStore.Capture(DayFour, 5000, 5, 0);

            HitMidnight();
            yield return WaitForWake();

            Assert.AreEqual(2, MonthlySummaryTracker.Totals.DungeonsCleared, "Seven is the whole session.");
        }

        [UnityTest]
        public IEnumerator DungeonsCleared_SurvivesTheWarpHomeAtMidnight()
        {
            DungeonSystem dungeon = Child<DungeonSystem>();
            SetField(dungeon, "clearCount", 7);
            SleepDaySummaryBaselineStore.Capture(DayFour, 5000, 5, 0);
            HitMidnight();
            // Loading Main after midnight rebuilds SleepPanel, which captures the new day straight away.
            SleepDaySummaryBaselineStore.Capture(DayFour + 1, 5000, 7, 0);
            yield return WaitForWake();

            Assert.AreEqual(2, MonthlySummaryTracker.Totals.DungeonsCleared);
        }

        [UnityTest]
        public IEnumerator TheNightAfterACollapse_InBed_SumsUpOneDay()
        {
            SleepPanel bed = Child<SleepPanel>();
            Call(bed, "Awake");
            ledger.TryRecordExpense("NpcBuildingBuy", 1500);

            HitMidnight();
            yield return WaitForWake();

            Assert.AreEqual(3500, ledger.Gold, "guard");
            Assert.AreEqual(3500, GetInt(bed, "dayStartBalance"),
                "Still measuring from day 4's morning, the next night would report day 4's 1,500 again.");
        }

        // ---------- helpers ----------

        /// <summary>The clock reaches 00:00: the day rolls over and the forced sleep starts.</summary>
        private void HitMidnight()
        {
            time.SetHourSilently(23);
            Call(boot, "AdvanceTimeAndDayCycle");
        }

        private void BorrowAndBuild()
        {
            Assert.IsTrue(finance.TryTakeLoan("TEST"));
            Assert.IsTrue(ledger.TryRecordExpense("NpcBuildingBuy", 1500));
        }

        private static void AssertDayFourSummary()
        {
            MonthlyTotals shown = MonthlySummaryTracker.Totals;
            Assert.AreEqual(1, shown.DaysRecorded, "One night, one summary.");
            Assert.AreEqual(4, MonthlySummaryTracker.LastCapturedDayNumber, "It was day 4 that was played.");
            Assert.AreEqual(0, shown.GoldEarned, "A loan is not earnings (plan 14.2).");
            Assert.AreEqual(2050, shown.GoldSpent, "The building and the installment, the same as in bed.");
        }

        private static IEnumerator WaitForSummary()
        {
            for (int i = 0; i < 4000; i++)
            {
                if (SleepSaveOrdering.Steps.Contains(SleepSaveOrdering.MilestoneAfterAdvanceDay)
                    && MonthlySummaryTracker.LastCapturedDayNumber > 0)
                {
                    yield break;
                }

                EditorApplication.QueuePlayerLoopUpdate();
                yield return null;
            }

            Assert.Fail("The summary never opened: " + string.Join(",", SleepSaveOrdering.Steps));
        }

        private static IEnumerator WaitForWake()
        {
            for (int i = 0; i < 4000; i++)
            {
                if (SleepSaveOrdering.Steps.Contains(SleepSaveOrdering.MilestoneAfterWakeFadeOut))
                {
                    yield break;
                }

                if (SleepSaveOrdering.Steps.Contains(SleepSaveOrdering.MilestoneAfterAdvanceDay))
                {
                    foreach (DailySummaryPanel panel in Object.FindObjectsByType<DailySummaryPanel>(
                                 FindObjectsInactive.Include, FindObjectsSortMode.None))
                    {
                        if (panel.gameObject.activeSelf)
                        {
                            panel.Hide();
                        }
                    }
                }

                EditorApplication.QueuePlayerLoopUpdate();
                yield return null;
            }

            Assert.Fail("The forced sleep never finished: " + string.Join(",", SleepSaveOrdering.Steps));
        }

        private static void ResetStatics()
        {
            DailySettlementCoordinator.ResetForTests();
            LedgerOperatingIncomeTracker.ResetSessionForTests();
            ActivePlayDayTracker.ResetForNewDay();
            ClosedDayTotals.Clear();
            MonthlySummaryTracker.ResetMonth();
            SleepDaySummaryBaselineStore.Clear();
            SleepSaveOrdering.Reset();
            SleepSaveOrderingGuard.ResetSleepCycle();
        }

        private static void DestroyAll<T>() where T : Component
        {
            foreach (T found in Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (found != null)
                {
                    Object.DestroyImmediate(found.gameObject);
                }
            }
        }

        private T Child<T>() where T : Component
        {
            var go = new GameObject(typeof(T).Name);
            go.transform.SetParent(root.transform);
            return go.AddComponent<T>();
        }

        private static void SetLedgerInstance(LedgerSystem value)
        {
            typeof(LedgerSystem)
                .GetProperty("Instance", BindingFlags.Public | BindingFlags.Static)
                .GetSetMethod(true)
                .Invoke(null, new object[] { value });
        }

        private static FieldInfo Field(object target, string name)
        {
            FieldInfo field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, target.GetType().Name + "." + name + " was renamed.");
            return field;
        }

        private static void SetField(object target, string name, object value)
        {
            Field(target, name).SetValue(target, value);
        }

        private static int GetInt(object target, string name)
        {
            return (int)Field(target, name).GetValue(target);
        }

        private static void Call(object target, string name)
        {
            MethodInfo method = target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(method, target.GetType().Name + "." + name + " was renamed.");
            method.Invoke(target, null);
        }
    }
}
