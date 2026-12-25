using System;
using System.Collections;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Core
{
    public class SleepSequence : MonoBehaviour
    {
        private static SleepSequence _instance;

        /// <summary>From giving out until the hero stands in the new morning.</summary>
        public static bool IsRunning { get; private set; }

        private Image _fadeOverlay;

        /// <summary>EditMode tests: multiply fade durations (default 1). Reset after tests.</summary>
        public static float FadeDurationScaleForTests = 1f;

        public static event Action OnSleepFadeToBlackComplete;
        public static event Action OnWakeFadeToClearComplete;

        /// <param name="dayIndexAtCollapse">
        /// <c>DailyCycleSystem.TotalDaysElapsed</c> when the hero gave out. The clock moves the day on by
        /// itself at midnight, so a sleep that started on the other side of it must not move it again.
        /// Negative when the caller does not know; the sleep then advances the day as it always did.
        /// </param>
        public static void Begin(int dayIndexAtCollapse = -1)
        {
            SleepSaveOrdering.Reset();
            SleepSaveOrderingGuard.ResetSleepCycle();
            if (_instance == null)
            {
                GameObject go = new GameObject("SleepSequence");
                _instance = go.AddComponent<SleepSequence>();
            }

            IsRunning = true;
            _instance.StartCoroutine(_instance.RunSequence(dayIndexAtCollapse));
        }

        private IEnumerator RunSequence(int dayIndexAtCollapse)
        {
            EnsureFadeOverlay();
            yield return Fade(0f, 1f, 1f);
            FantasyMerchant.Utilities.UtilityPlacedBuildingSleepCaptureBridge.CaptureBeforeSleepProcessing();
            OnSleepFadeToBlackComplete?.Invoke();

            DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                UnityEngine.Object.FindFirstObjectByType<DailyCycleSystem>();

            LedgerSystem ledger = ResolveSystem<LedgerSystem>();

            // Plan V9 §2: the day's income and costs are settled once. Reaching midnight advanced the
            // day here and in GameBootstrapper, so day 4 woke as day 6 and paid two loan installments.
            bool clockAlreadyClosedTheDay = cycle != null
                && dayIndexAtCollapse >= 0
                && cycle.TotalDaysElapsed > dayIndexAtCollapse;
            if (!clockAlreadyClosedTheDay)
            {
                cycle?.AdvanceDay();
            }

            // The clock keeps running behind the summary. Put it at morning now rather than on waking,
            // or reading past midnight ends another day and 02:00 starts a second forced sleep.
            GameClockSleepBridge.ApplyWakeClockReset();

            SleepSaveOrderingGuard.NotifyDayAdvanced();
            SleepSaveOrdering.Mark(SleepSaveOrdering.MilestoneAfterAdvanceDay);

            DailySummaryPanel summary = ResolveOrCreateSummaryPanel();
            bool dismissed = false;
            if (summary != null)
            {
                // Main keeps its panel switched off, so nothing has run its Awake yet - and Awake ends by
                // switching itself off. Showing it straight away only triggered that, and the player sat
                // in front of a black screen. Get it over with first.
                summary.gameObject.SetActive(true);

                // After the advance TotalDaysElapsed is the number of the day that just ended, which is
                // also what SleepPanel passes. One more than that made tomorrow's summary look like a
                // repeat of tonight's, and the month report and the pickup count skipped it.
                int concludedDay = cycle != null ? cycle.TotalDaysElapsed : 1;
                ClosedDayTotals.Resolve(
                    concludedDay, out int goldEarned, out int goldSpent, out int harvestedUnits);
                int dungeonsCleared = ResolveDungeonClears(concludedDay - 1);
                int wildMushroomForSummary = WildMushroomDailySummaryTracker.CaptureForDailySummary();
                int winterForestForSummary = WinterForestDailySummaryTracker.CaptureForDailySummary();
                // Resolved by DailySummaryPanel from DailyItemPickupTracker; this argument is
                // ignored. harvestedUnits is passed below as the farm crop figure, which is what the
                // ledger actually records.
                const int itemsCollected = 0;
                summary.ShowSummary(
                    concludedDay,
                    goldEarned,
                    goldSpent,
                    goldEarned - goldSpent,
                    itemsCollected,
                    dungeonsCleared,
                    null,
                    () => { dismissed = true; },
                    harvestedUnits,
                    wildMushroomForSummary,
                    winterForestForSummary);
                BossRaidDailyLootTracker.ResetDay();
            }
            else
            {
                dismissed = true;
            }

            // Closed with its own button, as in bed. Any key used to do, and midnight finds the hero on
            // the move: the next step, or a click, took the summary away before it could be read.
            while (!dismissed)
            {
                GameClockSleepBridge.HoldAtWakeHour();
                yield return null;
            }

            WildMushroomDailySummaryTracker.ResetDay();
            WinterForestDailySummaryTracker.ResetDay();

            PlayerStats stats = PlayerStats.Instance;
            if (stats != null)
            {
                // Plan V9 §24.1, 24:00: "บังคับนอน, เซฟ, คืน HP/stamina".
                stats.RestoreStamina(stats.MaxStamina);
                stats.RestoreHpPercent(1f);
            }

            SaveSystem save = ResolveSystem<SaveSystem>();
            SleepMainSaveInvoker.TrySaveAfterSleep(save);

            ledger?.ResetTodaySummary();
            CaptureMorningBaseline(cycle, ledger);
            SleepSaveOrdering.Mark(SleepSaveOrdering.MilestoneBeforeWakeFadeOut);
            yield return Fade(1f, 0f, 1f);
            IsRunning = false;
            OnWakeFadeToClearComplete?.Invoke();
            SleepSaveOrdering.Mark(SleepSaveOrdering.MilestoneAfterWakeFadeOut);
        }

        /// <summary>
        /// The figures tonight's bed summary measures the new day against. SleepPanel takes its own when it
        /// wakes someone up, but it has not been woken itself until it is first opened, so after a forced
        /// sleep nobody else takes them.
        /// </summary>
        private static void CaptureMorningBaseline(DailyCycleSystem cycle, LedgerSystem ledger)
        {
            if (cycle == null || ledger == null)
            {
                return;
            }

            DungeonSystem dungeon = ResolveSystem<DungeonSystem>();
            SleepDaySummaryBaselineStore.Capture(
                cycle.TotalDaysElapsed,
                ledger.GetBalance(),
                dungeon != null ? dungeon.ClearCount : 0,
                LedgerOperatingIncomeTracker.NonOperatingIncomeTotalGold);
        }

        /// <summary>ClearCount runs for the whole session, so the morning's figure is taken off, as SleepPanel does.</summary>
        private int ResolveDungeonClears(int dayIndex)
        {
            DungeonSystem dungeon = ResolveSystem<DungeonSystem>();
            if (dungeon == null)
            {
                return 0;
            }

            SleepDaySummaryBaselineStore.TryGetDungeonClears(dayIndex, out int clearsAtDayStart);
            return Mathf.Max(0, dungeon.ClearCount - clearsAtDayStart);
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                IsRunning = false;
                _instance = null;
            }
        }

        private static bool IsExcludedSummaryCanvas(Canvas canvas)
        {
            if (canvas == null)
            {
                return true;
            }

            string canvasName = canvas.name ?? string.Empty;
            return canvasName.IndexOf("CoachMark", System.StringComparison.OrdinalIgnoreCase) >= 0
                || canvasName.IndexOf("SleepFade", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool IsOnExcludedSummaryCanvas(Transform panelTransform)
        {
            if (panelTransform == null)
            {
                return true;
            }

            Canvas parentCanvas = panelTransform.GetComponentInParent<Canvas>();
            return IsExcludedSummaryCanvas(parentCanvas);
        }

        private DailySummaryPanel ResolveOrCreateSummaryPanel()
        {
            DailySummaryPanel[] panels = FindObjectsByType<DailySummaryPanel>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < panels.Length; i++)
            {
                DailySummaryPanel panel = panels[i];
                if (panel == null || IsOnExcludedSummaryCanvas(panel.transform))
                {
                    continue;
                }

                return panel;
            }

            Canvas targetCanvas = null;
            Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            for (int i = 0; i < canvases.Length; i++)
            {
                Canvas canvas = canvases[i];
                if (canvas == null || canvas.renderMode == RenderMode.WorldSpace)
                {
                    continue;
                }

                if (IsExcludedSummaryCanvas(canvas))
                {
                    continue;
                }

                targetCanvas = canvas;
                break;
            }

            if (targetCanvas == null)
            {
                return null;
            }

            GameObject panelGo = new GameObject("DailySummaryPanel", typeof(RectTransform), typeof(DailySummaryPanel));
            panelGo.transform.SetParent(targetCanvas.transform, false);
            return panelGo.GetComponent<DailySummaryPanel>();
        }

        private void EnsureFadeOverlay()
        {
            if (_fadeOverlay != null)
            {
                return;
            }

            Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            Canvas target = null;
            for (int i = 0; i < canvases.Length; i++)
            {
                Canvas canvas = canvases[i];
                if (canvas == null || canvas.renderMode == RenderMode.WorldSpace)
                {
                    continue;
                }

                if (IsExcludedSummaryCanvas(canvas))
                {
                    continue;
                }

                target = canvas;
                break;
            }

            if (target == null)
            {
                GameObject canvasGo = new GameObject("SleepFadeCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                target = canvasGo.GetComponent<Canvas>();
                target.renderMode = RenderMode.ScreenSpaceOverlay;
            }

            GameObject fadeGo = new GameObject("SleepFadeOverlay", typeof(RectTransform), typeof(Image));
            fadeGo.transform.SetParent(target.transform, false);
            _fadeOverlay = fadeGo.GetComponent<Image>();
            _fadeOverlay.color = new Color(0f, 0f, 0f, 0f);
            _fadeOverlay.raycastTarget = false;
            RectTransform rect = _fadeOverlay.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private IEnumerator Fade(float from, float to, float duration)
        {
            if (_fadeOverlay == null)
            {
                yield break;
            }

            duration = Mathf.Max(0f, duration * FadeDurationScaleForTests);
            float elapsed = 0f;
            Color c = _fadeOverlay.color;
            if (duration <= 0f)
            {
                c.a = to;
                _fadeOverlay.color = c;
                yield break;
            }

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                c.a = Mathf.Lerp(from, to, t);
                _fadeOverlay.color = c;
                yield return null;
            }

            c.a = to;
            _fadeOverlay.color = c;
        }

        private static T ResolveSystem<T>() where T : Component
        {
            T[] systems = FindObjectsByType<T>(FindObjectsSortMode.None);
            return systems.Length > 0 ? systems[0] : null;
        }
    }
}
