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
        private Image _fadeOverlay;

        /// <summary>EditMode tests: multiply fade durations (default 1). Reset after tests.</summary>
        public static float FadeDurationScaleForTests = 1f;

        public static event Action OnSleepFadeToBlackComplete;
        public static event Action OnWakeFadeToClearComplete;

        public static void Begin()
        {
            SleepSaveOrdering.Reset();
            SleepSaveOrderingGuard.ResetSleepCycle();
            if (_instance == null)
            {
                GameObject go = new GameObject("SleepSequence");
                _instance = go.AddComponent<SleepSequence>();
            }

            _instance.StartCoroutine(_instance.RunSequence());
        }

        private IEnumerator RunSequence()
        {
            EnsureFadeOverlay();
            yield return Fade(0f, 1f, 1f);
            FantasyMerchant.Utilities.UtilityPlacedBuildingSleepCaptureBridge.CaptureBeforeSleepProcessing();
            OnSleepFadeToBlackComplete?.Invoke();

            DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                UnityEngine.Object.FindFirstObjectByType<DailyCycleSystem>();

            LedgerSystem ledger = ResolveSystem<LedgerSystem>();
            LedgerSystem.TodaySummary today = ledger != null ? ledger.GetTodaySummary() : default;
            cycle?.AdvanceDay();
            SleepSaveOrderingGuard.NotifyDayAdvanced();
            SleepSaveOrdering.Mark(SleepSaveOrdering.MilestoneAfterAdvanceDay);

            DailySummaryPanel summary = ResolveOrCreateSummaryPanel();
            bool dismissed = false;
            if (summary != null)
            {
                int dungeonsCleared = ResolveDungeonClears();
                int wildMushroomForSummary = WildMushroomDailySummaryTracker.CaptureForDailySummary();
                int winterForestForSummary = WinterForestDailySummaryTracker.CaptureForDailySummary();
                // Resolved by DailySummaryPanel from DailyItemPickupTracker; this argument is
                // ignored. today.ItemsCollected is still passed below as the farm crop figure, which
                // is what the ledger actually records.
                const int itemsCollected = 0;
                summary.ShowSummary(
                    cycle != null ? cycle.TotalDaysElapsed + 1 : 1,
                    today.GoldEarned,
                    today.GoldSpent,
                    today.GoldEarned - today.GoldSpent,
                    itemsCollected,
                    dungeonsCleared,
                    null,
                    () => { dismissed = true; },
                    today.ItemsCollected,
                    wildMushroomForSummary,
                    winterForestForSummary);
                BossRaidDailyLootTracker.ResetDay();
            }
            else
            {
                dismissed = true;
            }

            while (!dismissed)
            {
                if (Input.anyKeyDown && summary != null)
                {
                    summary.Hide();
                }
                yield return null;
            }

            WildMushroomDailySummaryTracker.ResetDay();
            WinterForestDailySummaryTracker.ResetDay();

            PlayerStats stats = PlayerStats.Instance;
            if (stats != null)
            {
                stats.RestoreStamina(stats.MaxStamina);
            }

            SaveSystem save = ResolveSystem<SaveSystem>();
            SleepMainSaveInvoker.TrySaveAfterSleep(save);

            ledger?.ResetTodaySummary();
            SleepSaveOrdering.Mark(SleepSaveOrdering.MilestoneBeforeWakeFadeOut);
            yield return Fade(1f, 0f, 1f);
            OnWakeFadeToClearComplete?.Invoke();
            SleepSaveOrdering.Mark(SleepSaveOrdering.MilestoneAfterWakeFadeOut);
        }

        private int ResolveDungeonClears()
        {
            DungeonSystem dungeon = ResolveSystem<DungeonSystem>();
            return dungeon != null ? dungeon.ClearCount : 0;
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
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
