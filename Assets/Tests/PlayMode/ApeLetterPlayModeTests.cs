#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The money lender's letter in the game: when it comes, what its buttons do, and that it gives the game back.</summary>
    public sealed class ApeLetterPlayModeTests
    {
        private const BindingFlags Any = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;
        private CityFinanceSystem finance;
        private LedgerSystem ledger;
        private int gold;
        private bool loans;

        [UnitySetUp]
        public IEnumerator Load()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingSaveBridge.MarkCoachMarkComplete();
            OnboardingTitleScreenModal.Hide();
            float until = Time.realtimeSinceStartup + 8f;
            yield return new WaitForSecondsRealtime(1f);
            while (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys && Time.realtimeSinceStartup < until) yield return null;
            finance = Object.FindFirstObjectByType<CityFinanceSystem>(FindObjectsInactive.Include);
            ledger = Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            Assert.IsNotNull(finance);
            Assert.IsNotNull(ledger);
            gold = ledger.Gold;
            loans = (bool)typeof(CityFinanceSystem).GetField("loansEnabled", Any).GetValue(finance);
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            LoanSharkApeSabotageCountdownBridge.CancelPending();
            DelinquencyLoanAlertPanel.HidePanel();
            finance.ClearLoanForTesting();
            Late(0);
            Purse(gold);
            typeof(CityFinanceSystem).GetField("loansEnabled", Any).SetValue(finance, loans);
            Assert.IsFalse(MenuPause.Held, "the letter kept the game standing still");
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheLetter"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private void Late(int days) => typeof(CityFinanceSystem).GetField("delinquentDays", Any).SetValue(finance, days);

        private void Purse(int amount) => typeof(LedgerSystem).GetProperty("Gold").SetValue(ledger, amount);

        private void Owe(int days, int purse)
        {
            finance.ClearLoanForTesting();
            typeof(CityFinanceSystem).GetField("loansEnabled", Any).SetValue(finance, true);
            Assert.IsTrue(finance.TryTakeLoan(finance.GetAvailablePlanIds()[0]));
            Late(days);
            Purse(purse);
        }

        private static DelinquencyLoanAlertPanel Letter => Object.FindFirstObjectByType<DelinquencyLoanAlertPanel>(FindObjectsInactive.Include);
        private static Transform Sheet => Letter.transform.Find("Letter/Page/Sheet");
        private static string Said => Sheet.Find("Words").GetComponent<Text>().text;
        private static void Settle() => typeof(DelinquencyLoanAlertPanel).GetMethod("Settle", Any).Invoke(Letter, null);
        private static Button Pay => Sheet.Find("PayDebtButton").GetComponent<Button>();
        private static Button Answer => Sheet.Find("DeclinePayButton").GetComponent<Button>();
        private static string On(Button b) => b.GetComponentInChildren<Text>(true).text;

        private static void DayTurned() => typeof(DelinquencyLoanNoticeBridge).GetMethod("HandleDayAdvanced", Any)
            .Invoke(Object.FindFirstObjectByType<DelinquencyLoanNoticeBridge>(), new object[] { 1 });

        private static IEnumerator Until(Func<bool> done, float seconds = 5f)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < end) yield return null;
        }

        [UnityTest]
        public IEnumerator MorningLetter_ComesOnTheFirstLateDay_AndStopsTheGame()
        {
            Owe(1, 0);
            DayTurned();
            yield return Until(() => DelinquencyLoanAlertPanel.IsOpen);
            Assert.IsTrue(DelinquencyLoanAlertPanel.IsOpen);
            Assert.AreEqual(0f, Time.timeScale);
            Assert.IsTrue(MenuPause.Held, "the hours go on behind the letter");
            yield return null;
            Settle();
            CollectionAssert.Contains(new[] { ApeLetterRules.Pick(ApeLetterRules.Morning, 1, 0).Words, ApeLetterRules.Pick(ApeLetterRules.Morning, 1, 1).Words }, Said);
            StringAssert.Contains("1 day late", Sheet.Find("Owed").GetComponent<Text>().text);
            Assert.AreEqual("day-1", Sheet.Find("Days/Day1").GetComponent<Image>().sprite.name);
            Assert.AreEqual("day-0", Sheet.Find("Days/Day2").GetComponent<Image>().sprite.name);
            Assert.AreEqual("smash-0", Sheet.Find("Days/Day4").GetComponent<Image>().sprite.name);

            Answer.onClick.Invoke();
            Assert.IsFalse(DelinquencyLoanAlertPanel.IsOpen);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsFalse(DelinquencyLoanAlertPanel.IsApeOnTheRoad, "he does not come on a day of warning");
        }

        [UnityTest]
        public IEnumerator MorningLetter_WaitsUntilTheSummaryIsClosed()
        {
            Owe(2, 0);
            bool before = DailySummaryPanelVisibilityBridge.IsOpen;
            DailySummaryPanelVisibilityBridge.SetOpen(true);
            DayTurned();
            for (int i = 0; i < 30; i++) yield return null;
            bool early = DelinquencyLoanAlertPanel.IsOpen;
            DailySummaryPanelVisibilityBridge.SetOpen(before);
            Assert.IsFalse(early, "it lay over the summary");
            yield return Until(() => DelinquencyLoanAlertPanel.IsOpen);
            Assert.IsTrue(DelinquencyLoanAlertPanel.IsOpen);
        }

        // Owner 2026-12-26: the stamp TINY REMINDER lay on the words of the letter.
        [UnityTest]
        public IEnumerator TheStamp_NeverLiesOnTheWords()
        {
            LogAssert.ignoreFailingMessages = true;            // without a graphics card the screens below are only sizes
            Owe(1, 9);
            var panel = (DelinquencyLoanAlertPanel)typeof(DelinquencyLoanAlertPanel).GetMethod("EnsureInstance", Any).Invoke(null, null);
            var eye = new GameObject("LetterEye").AddComponent<Camera>();
            eye.cullingMask = 0;
            int seen = 0;
            foreach (var (wide, high) in new[] { (1920, 1080), (1440, 755), (1280, 720), (960, 540), (1200, 400), (1920, 1200), (1500, 480), (2560, 1440) })
            {
                var screen = new RenderTexture(wide, high, 0);
                eye.targetTexture = screen;
                foreach (ApeLetterRules.Letter letter in ApeLetterRules.Letters)
                {
                    if (letter.When == ApeLetterRules.Road || letter.When.Length == 0) continue;
                    typeof(DelinquencyLoanAlertPanel).GetMethod("Present", Any).Invoke(panel, new object[] { letter.When, letter.Days, 226000, null, null });
                    Canvas canvas = panel.transform.Find("Letter").GetComponent<Canvas>();
                    if (canvas.worldCamera != eye)
                    {
                        canvas.renderMode = RenderMode.ScreenSpaceCamera;
                        canvas.worldCamera = eye;
                    }
                    yield return null;
                    yield return null;
                    typeof(DelinquencyLoanAlertPanel).GetField("line", Any).SetValue(panel, ApeLetterRules.Fill(letter.Words, 226000, 9, "Weapon Upgrade Shop"));
                    typeof(DelinquencyLoanAlertPanel).GetMethod("FitWords", Any).Invoke(panel, null);
                    Settle();
                    Canvas.ForceUpdateCanvases();
                    string where = $"{letter.When} {letter.Days} at {wide}x{high}: ";
                    var stamp = Sheet.Find("Stamp").GetComponent<Image>();
                    Assert.IsTrue(stamp.enabled && stamp.sprite, where + "no stamp");
                    Rect on = Seen(stamp.rectTransform);
                    var days = new List<Rect>();
                    if (Sheet.Find("Days").gameObject.activeSelf) foreach (RectTransform day in Sheet.Find("Days")) days.Add(Seen(day));
                    foreach (string written in new[] { "Words", "Owed" })
                    {
                        var text = Sheet.Find(written).GetComponent<Text>();
                        IList<UIVertex> ink = text.cachedTextGenerator.verts;
                        for (int i = 0; i + 3 < ink.Count; i += 4)
                        {
                            Vector2 a = text.transform.TransformPoint(ink[i].position / text.pixelsPerUnit), b = text.transform.TransformPoint(ink[i + 2].position / text.pixelsPerUnit);
                            if ((b - a).sqrMagnitude < 1e-9f) continue;
                            Rect sign = Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
                            Assert.IsFalse(on.Overlaps(sign), $"{where}the stamp {stamp.sprite.name} lies on a letter of {written}");
                            Assert.IsFalse(days.Exists(day => day.Overlaps(sign)), where + "a hammer lies on a letter of " + written);
                        }
                    }
                    foreach (string under in new[] { "PayDebtButton", "DeclinePayButton", "Days/Day4" })
                        if (Sheet.Find(under).gameObject.activeInHierarchy) Assert.IsFalse(on.Overlaps(Seen((RectTransform)Sheet.Find(under))), where + "the stamp lies on " + under);
                    Assert.GreaterOrEqual(stamp.rectTransform.rect.height / panel.transform.Find("Letter/Page").GetComponent<RectTransform>().rect.height, stamp.sprite.rect.height / 238f * .75f, where + "the stamp is too small to read");
                    seen++;
                }
                eye.targetTexture = null;
                screen.Release();
            }
            Assert.AreEqual(8 * 14, seen);
            DelinquencyLoanAlertPanel.HidePanel();
            panel.transform.Find("Letter").GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            Object.Destroy(eye.gameObject);
        }

        private static Rect Seen(RectTransform t)
        {
            var corners = new Vector3[4];
            t.GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }

        private static void Hour(int hour)
        {
            foreach (TimeSystem time in Object.FindObjectsByType<TimeSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None)) time.SetHourSilently(hour);
            foreach (GameClock clock in Object.FindObjectsByType<GameClock>(FindObjectsInactive.Include, FindObjectsSortMode.None)) clock.SetTime(hour, 0, clock.Day, clock.Month, clock.Year);
        }

        /// <summary>Owner, 2026-12-26: at 00:00 the letter lay over the hero who was still on the way to bed. It belongs to 06:00, after the night.</summary>
        [UnityTest]
        public IEnumerator AfterMidnight_HeWaitsUntilSix_BeforeHeWrites()
        {
            Owe(2, 0);
            Hour(0);
            DayTurned();
            for (int i = 0; i < 40; i++) yield return null;
            bool early = DelinquencyLoanAlertPanel.IsOpen;
            Hour(5);
            for (int i = 0; i < 20; i++) yield return null;
            early |= DelinquencyLoanAlertPanel.IsOpen;
            GameClockSleepBridge.ApplyWakeClockReset();
            yield return Until(() => DelinquencyLoanAlertPanel.IsOpen);
            Assert.IsFalse(early, "he wrote before the hero had slept");
            Assert.IsTrue(DelinquencyLoanAlertPanel.IsOpen, "no letter at six");
            Assert.AreEqual(GameClockSleepBridge.WakeHour, Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include).Hour);
        }

        /// <summary>Owner, 2026-12-26: he comes at 06:00 too. The day is still counted when it turns; one building, once, and not at all once he has been paid.</summary>
        [UnityTest]
        public IEnumerator HeBreaksNothingAtMidnight_ButOneBuildingAtSix_UnlessHeIsPaid()
        {
            BuildingSystem lots = Object.FindFirstObjectByType<BuildingSystem>(FindObjectsInactive.Include);
            var city = Object.FindFirstObjectByType<CityBuildingSystem>(FindObjectsInactive.Include);
            PlacedBuildingSnapshot[] had = lots.CapturePlacementsForSave();
            int struck = city.LastApeSabotageDayIndex;
            PlacedBuildingSnapshot Lot(string guid, float x) => new() { instanceGuid = guid, buildingId = "RS001", worldX = x, worldY = -20f, placementSceneName = "Main", placedDay = 1 };
            int Broken() => lots.GetDamagedPlacedGuids().Count;
            try
            {
                lots.RestorePlacementsFromSave(new[] { Lot("ape-six-1", -30f), Lot("ape-six-2", -20f) });
                city.MarkApeSabotageDay(-1);
                Owe(3, 0);
                Hour(0);
                finance.TickDailyFinance();
                Assert.AreEqual(4, finance.DelinquentDays, "the day is counted as before");
                yield return null;
                Assert.Zero(Broken(), "he came at midnight");

                GameClockSleepBridge.ApplyWakeClockReset();
                Assert.AreEqual(1, Broken(), "one building at six");
                GameClockSleepBridge.ApplyWakeClockReset();
                Assert.AreEqual(1, Broken(), "and only once");

                // The next night: paid before six, so he stays away.
                foreach (string guid in lots.GetDamagedPlacedGuids().ToArray()) lots.SetPlacedDamaged(guid, false);
                city.MarkApeSabotageDay(-1);
                Hour(0);
                finance.TickDailyFinance();
                Assert.AreEqual(5, finance.DelinquentDays);
                Purse(500000);
                Assert.IsTrue(finance.TryRepayOutstandingDebt(finance.OutstandingLoanDebt), "the loan cannot be paid");
                GameClockSleepBridge.ApplyWakeClockReset();
                Assert.Zero(Broken(), "he broke something although he had been paid");
            }
            finally
            {
                lots.RestorePlacementsFromSave(had);
                city.MarkApeSabotageDay(struck);
            }
        }

        /// <summary>Owner, 2026-12-26: 9 G in the purse and 9,405 owed on day 5. He lends from day 7 on (Master Plan V9 §24.5) and says so until then.</summary>
        [UnityTest]
        public IEnumerator InTheFirstWeek_HeSendsThePlayerAway_AndLendsOnDaySeven()
        {
            finance.ClearLoanForTesting();
            LoanRepayBorrowCooldownBridge.ResetForTests();
            Purse(9);
            int today = DailyCycleSystem.Instance.TotalDaysElapsed;
            try
            {
                foreach (int day in new[] { 1, 5, 6 })
                {
                    yield return AskOn(day);
                    Assert.IsFalse(LoanSharkApeBorrowOfferPanel.IsShown, "he offered gold on day " + day);
                    StringAssert.Contains("day 7", Told(), "on day " + day);
                    LoanSharkApeBorrowChoiceBridge.ConfirmBorrow("STARTER_LOAN");
                    Assert.IsFalse(finance.HasActiveLoan, "he lent on day " + day);
                    Assert.AreEqual(9, ledger.Gold);
                }

                yield return AskOn(7);
                Assert.IsTrue(LoanSharkApeBorrowOfferPanel.IsShown, "no offer on day 7");
                LoanSharkApeBorrowChoiceBridge.ConfirmBorrow("STARTER_LOAN");
                Assert.IsTrue(finance.HasActiveLoan);
                int debt = finance.OutstandingLoanDebt;
                Assert.AreEqual(debt * 10 / 11 + 9, ledger.Gold, "the loan itself is as large as before");

                Purse(debt);
                Assert.IsTrue(finance.TryRepayOutstandingDebt(debt));
                LoanRepayBorrowCooldownBridge.NotifyFullDebtRepaid();
                yield return AskOn(7);
                StringAssert.Contains("again tomorrow", Told(), "after paying it is another answer");
                yield return AskOn(8);
                Assert.IsTrue(LoanSharkApeBorrowOfferPanel.IsShown, "no second loan on the next day");
            }
            finally
            {
                LoanSharkApeBorrowOfferPanel.HidePanel();
                LoanRepayBorrowCooldownBridge.ResetForTests();
                DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(today);
            }
        }

        private static IEnumerator AskOn(int day)
        {
            LoanSharkApeBorrowOfferPanel.HidePanel();
            DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(day - 1);
            LoanSharkApeInteractFlowGateBridge.ResetForTests();
            LoanSharkApeInteractFlowBridge.HandleApeInteract();
            yield return null;
        }

        private static string Told()
        {
            GameObject answer = GameObject.Find("LoanSharkApeBorrowTomorrowPanel_Runtime");            // finds only what is on the screen
            Assert.IsTrue(answer, "he said nothing");
            foreach (Graphic text in answer.GetComponentsInChildren<Graphic>())
                if (text.GetType().GetProperty("text")?.GetValue(text) is string words) return words;  // TextMeshPro, which the tests do not refer to
            return string.Empty;
        }

        [UnityTest]
        public IEnumerator Paying_ClearsTheLoan_AndHeIsAllSmiles()
        {
            Owe(3, 500000);
            int debt = finance.OutstandingLoanDebt;
            DelinquencyLoanAlertPanel.ShowLoanDelinquencyAlert(3, debt);
            yield return null;
            Assert.AreEqual($"Pay {ApeLetterRules.Number(debt)} G", On(Pay));
            Pay.onClick.Invoke();
            Assert.IsFalse(finance.HasActiveLoan);
            Assert.AreEqual(500000 - debt, ledger.Gold);
            Settle();
            StringAssert.StartsWith("Paid in full!", Said);
            Assert.IsFalse(Pay.gameObject.activeSelf);
            Assert.IsTrue(Letter.transform.Find("Letter/Page/Ape").GetComponent<Image>().sprite.name.StartsWith("ape-laugh"));
            Answer.onClick.Invoke();
            Assert.IsFalse(DelinquencyLoanAlertPanel.IsOpen);
        }

        [UnityTest]
        public IEnumerator PayingWithoutGold_CostsNothing_AndHeCountsForYou()
        {
            Owe(2, 12);
            int debt = finance.OutstandingLoanDebt;
            DelinquencyLoanAlertPanel.ShowLoanDelinquencyAlert(2, debt);
            yield return null;
            Pay.onClick.Invoke();
            Settle();
            StringAssert.Contains("You have 12 G", Said);
            StringAssert.Contains(ApeLetterRules.Number(debt), Said);
            Assert.AreEqual(12, ledger.Gold);
            Assert.IsTrue(finance.HasActiveLoan);
            Assert.IsTrue(DelinquencyLoanAlertPanel.IsOpen);
        }

        [UnityTest]
        public IEnumerator OnTheFourthDay_AnsweringBack_SendsHimOnHisWay_AndTheBoardCounts()
        {
            Owe(4, 0);
            DelinquencyLoanAlertPanel.ShowLoanDelinquencyAlert(4, finance.OutstandingLoanDebt, true);
            yield return null;
            Assert.AreEqual("smash-1", Sheet.Find("Days/Day4").GetComponent<Image>().sprite.name);
            Answer.onClick.Invoke();
            yield return null;
            yield return null;
            Assert.IsFalse(DelinquencyLoanAlertPanel.IsOpen);
            Assert.IsTrue(DelinquencyLoanAlertPanel.IsApeOnTheRoad);
            Assert.AreEqual(1f, Time.timeScale, "the player may still run");
            var ape = (RectTransform)Letter.transform.Find("Board/Road/Ape");
            float start = ape.anchoredPosition.x;
            string first = Letter.transform.Find("Board/Road/Seconds").GetComponent<Text>().text;
            yield return new WaitForSeconds(2.2f);
            Assert.Greater(ape.anchoredPosition.x, start);
            Assert.AreNotEqual(first, Letter.transform.Find("Board/Road/Seconds").GetComponent<Text>().text);
            LoanSharkApeSabotageCountdownBridge.CancelPending();
            Assert.IsFalse(DelinquencyLoanAlertPanel.IsApeOnTheRoad);
        }

        [UnityTest]
        public IEnumerator Bedtime_HeSpeaksBeforeTheDayEnds_AndPayingThenGoesOnToTheSummary()
        {
            Owe(3, 500000);
            var bed = Object.FindFirstObjectByType<SleepPanel>(FindObjectsInactive.Include);
            Assert.IsNotNull(bed);
            int day = DailyCycleSystem.Instance.TotalDaysElapsed;
            var host = new GameObject("Warning", typeof(RectTransform));
            var warning = host.AddComponent<ApeWarningPanel>();
            string went = null;
            Assert.IsTrue(warning.TryShowBeforeSummary(() => went = "paid", () => went = "answered"));
            Assert.IsTrue(warning.IsAsking);
            Assert.IsTrue(DelinquencyLoanAlertPanel.IsOpen);
            Assert.AreEqual(day, DailyCycleSystem.Instance.TotalDaysElapsed, "the day must not be over yet");
            Settle();
            StringAssert.Contains("KNOCK", Said);
            Assert.AreEqual("smash-1", Sheet.Find("Days/Day4").GetComponent<Image>().sprite.name);
            yield return null;
            Pay.onClick.Invoke();
            Assert.IsNull(went, "he says thank you first");
            Assert.IsFalse(finance.HasActiveLoan);
            Answer.onClick.Invoke();
            Assert.AreEqual("paid", went);
            Assert.IsFalse(warning.IsAsking);

            Assert.IsFalse(warning.TryShowBeforeSummary(null, null), "nothing is owed any more");
            Owe(2, 0);
            Assert.IsFalse(warning.TryShowBeforeSummary(null, null), "one more miss is still only a warning");
            Object.Destroy(host);
        }

        [UnityTest]
        public IEnumerator PressingSleep_ShowsTheLetterOnce_AndTheAnswerEndsTheDay()
        {
            Owe(3, 0);
            var bed = Object.FindFirstObjectByType<SleepPanel>(FindObjectsInactive.Include);
            int day = DailyCycleSystem.Instance.TotalDaysElapsed;
            bed.Show();
            yield return new WaitForSecondsRealtime(.6f);
            bed.OnSleepButtonPressed();
            bed.OnSleepButtonPressed();                                                             // the button is wired twice
            Assert.IsTrue(DelinquencyLoanAlertPanel.IsOpen);
            Assert.AreEqual(day, DailyCycleSystem.Instance.TotalDaysElapsed);
            Answer.onClick.Invoke();
            Assert.IsFalse(DelinquencyLoanAlertPanel.IsOpen);
            Assert.AreEqual(day + 1, DailyCycleSystem.Instance.TotalDaysElapsed, "one night, one day");
            Assert.IsTrue(bed.IsEndingTheDay, "the summary follows");
            var summary = Object.FindFirstObjectByType<DailySummaryPanel>(FindObjectsInactive.Include);
            yield return Until(() =>
            {
                if (DailySummaryPanelVisibilityBridge.IsOpen) summary.Hide();                       // page by page, as with its button
                return !bed.IsEndingTheDay;
            }, 12f);
            Assert.IsFalse(bed.IsEndingTheDay);
            yield return Until(() => DelinquencyLoanAlertPanel.IsOpen, 4f);
            Assert.IsTrue(DelinquencyLoanAlertPanel.IsOpen, "the fourth morning: he is on his way");
            Assert.AreEqual(4, finance.DelinquentDays);
        }
    }
}
#endif
