using System.Collections;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    public class SleepPanel : MonoBehaviour
    {
        [SerializeField] private DailyCycleSystem dailyCycleSystem;
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] private FatigueSystem fatigueSystem;
        [SerializeField] private SaveSystem saveSystem;
        [SerializeField] private GameObject dailySummaryPanel;
        [SerializeField] private DailySummaryPanel dailySummaryPanelController;
        [SerializeField] private ApeWarningPanel apeWarningPanel;
        [SerializeField] private LedgerSystem ledgerSystem;
        [SerializeField] private InventorySystem inventorySystem;
        [SerializeField] private DungeonSystem dungeonSystem;
        [SerializeField] private Button sleepButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private Text statusText;
        [SerializeField] private string houseDataResourcePath = "Data/HouseData";
        [SerializeField] private string sleepButtonLabel = "Sleep";
        [SerializeField, Min(0.01f)] private float fadeDurationSeconds = 0.2f;
        [SerializeField, Min(0.01f)] private float fadeHoldSeconds = 0.1f;
        [SerializeField] private Color fadeColor = new Color(0f, 0f, 0f, 1f);
        [SerializeField] private Image fadeOverlay;
        [SerializeField, Min(0f)] private float sleepButtonDebounceSeconds = 0.25f;
        [SerializeField] private CanvasGroup panelCanvasGroup;

        private bool openingFromShow;
        private bool isSleeping;
        private float hpRestorePercent = 1f;
        private float staminaRestorePercent = 1f;
        private int dayStartDungeonClears;
        private bool daySnapshotReady;
        private float panelShownAtTime;
        private bool pendingSleepAfterSummary;
        private bool dayAdvancedForPendingSleep;
        private string[] pendingAnimalSummaryLines = System.Array.Empty<string>();

        /// <summary>From pressing Sleep until waking: something is waiting to be closed, or the screen is fading.</summary>
        public bool IsEndingTheDay => isSleeping || IsWaitingToBeClosed;

        // The summary already belongs to tomorrow, but SleepSequenceRoutine restores vitals only after dismissal.
        internal Vector2 PendingRestoration => dayAdvancedForPendingSleep
            ? new Vector2(hpRestorePercent, staminaRestorePercent) : Vector2.zero;

        /// <summary>The day has ended and the player is reading: the summary, or the Ape's warning before it.</summary>
        private bool IsWaitingToBeClosed => pendingSleepAfterSummary
            || (dayAdvancedForPendingSleep && apeWarningPanel != null && apeWarningPanel.gameObject.activeInHierarchy);

        private DailyCycleSystem ResolveOrCreateDailyCycleForSleep()
        {
            // Always prefer the global singleton to avoid stale scene references.
            dailyCycleSystem = DailyCycleSystem.Instance ??
                dailyCycleSystem ??
                UnityEngine.Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);

            if (dailyCycleSystem == null)
            {
                Debug.LogError("[SleepPanel] DailyCycleSystem missing at sleep time; day advance skipped this press.");
            }

            return dailyCycleSystem;
        }

        private void Awake()
        {
            if (GetComponent<SleepPanelSetup>() == null)
            {
                gameObject.AddComponent<SleepPanelSetup>();
            }

            LoadHouseData();
            EnsureDailySummaryPanel();
            EnsureApeWarningPanel();
            ResolveSystemsIfNeeded();
            CaptureDayStartSnapshot(force: true);
            EnsureFadeOverlay();
            EnsurePanelCanvasGroup();
            BindButtons();
            SleepSequence.OnWakeFadeToClearComplete += HandleForcedSleepWake;
            // Main starts inactive, so the first Show can be what invoked Awake.
            if (!openingFromShow)
            {
                gameObject.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            SleepSequence.OnWakeFadeToClearComplete -= HandleForcedSleepWake;
        }

        /// <summary>
        /// A forced sleep ends the day without going through this panel, so its morning baseline was
        /// never renewed and the next night in bed summed up two days.
        /// </summary>
        private void HandleForcedSleepWake()
        {
            CaptureDayStartSnapshot(force: true);
        }

        private void Start()
        {
            BindButtons();
        }

        public void Initialize(
            DailyCycleSystem dailyCycle,
            PlayerStats stats,
            FatigueSystem fatigue,
            SaveSystem save,
            GameObject summaryPanel)
        {
            dailyCycleSystem = dailyCycle;
            playerStats = stats;
            fatigueSystem = fatigue;
            saveSystem = save;
            dailySummaryPanel = summaryPanel;
            EnsureDailySummaryPanel();
            EnsureApeWarningPanel();
            ResolveSystemsIfNeeded();
            CaptureDayStartSnapshot(force: true);
            LoadHouseData();
            BindButtons();
        }

        public void ConfigureUi(Button sleep, Button close, Text status)
        {
            sleepButton = sleep;
            closeButton = close;
            statusText = status;
            BindButtons();
        }

        public void Show()
        {
            if (isSleeping)
            {
                return;
            }

            if (sleepButton != null)
            {
                sleepButton.gameObject.SetActive(true);
                sleepButton.interactable = true;
            }

            SetPanelVisibleState(true);
            EnsureCloseButtonVisible();
            openingFromShow = true;
            gameObject.SetActive(true);
            openingFromShow = false;
            panelShownAtTime = Time.unscaledTime;

            // Prevent Submit/keyboard focus from auto-clicking Sleep immediately.
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }

            SetStatusText(sleepButtonLabel);
        }

        public void Hide()
        {
            if (isSleeping)
            {
                return;
            }

            gameObject.SetActive(false);
        }

        public void OnSleepButtonPressed()
        {
            if (Time.unscaledTime - panelShownAtTime < sleepButtonDebounceSeconds)
            {
                return;
            }

            if (isSleeping)
            {
                return;
            }

            ResolveSystemsIfNeeded();

            // The button is wired twice, in the scene and in BindButtons, so one click lands here twice.
            // Starting over the second time forgot that the day had ended, and the save was then refused.
            if (!dayAdvancedForPendingSleep)
            {
                SleepSaveOrdering.Reset();
                SleepSaveOrderingGuard.ResetSleepCycle();
            }

            EnsureDailySummaryPanel();
            if (dailySummaryPanelController == null)
            {
                StartCoroutine(SleepSequenceRoutine());
                return;
            }

            // The money lender has his say while the day can still be saved, not once it is over.
            if (!dayAdvancedForPendingSleep)
            {
                EnsureApeWarningPanel();
                if (apeWarningPanel != null && (apeWarningPanel.IsAsking
                    || apeWarningPanel.TryShowBeforeSummary(ShowDailySummaryBeforeSleep, ShowDailySummaryBeforeSleep)))
                {
                    return;
                }
            }

            ShowDailySummaryBeforeSleep();
        }

        private IEnumerator SleepSequenceRoutine()
        {
            isSleeping = true;
            pendingSleepAfterSummary = false;
            SetStatusText("Saving...");
            yield return FadeOverlay(0f, 1f, fadeDurationSeconds);
            yield return new WaitForSecondsRealtime(fadeHoldSeconds);
            FantasyMerchant.Utilities.UtilityPlacedBuildingSleepCaptureBridge.CaptureBeforeSleepProcessing();

            if (!dayAdvancedForPendingSleep)
            {
                dailyCycleSystem?.AdvanceDay();
                SleepSaveOrderingGuard.NotifyDayAdvanced();
            }

            GameClockSleepBridge.ApplyWakeClockReset();

            SleepSaveOrdering.Mark(SleepSaveOrdering.PanelMilestoneAfterAdvanceDay);

            dayAdvancedForPendingSleep = false;
            pendingAnimalSummaryLines = System.Array.Empty<string>();

            playerStats?.RestoreHpPercent(hpRestorePercent);
            playerStats?.RestoreStaminaPercent(staminaRestorePercent);
            fatigueSystem?.RestorePercent(staminaRestorePercent);
            SleepMainSaveInvoker.TrySaveAfterSleep(saveSystem);
            SleepSaveOrdering.Mark(SleepSaveOrdering.PanelMilestoneAfterMainSaveGame);
            DungeonItemPickup.ResetDailyCollectedCount();

            yield return FadeOverlay(1f, 0f, fadeDurationSeconds);
            FantasyMerchant.Utilities.UtilityPlacedBuildingSleepRestoreBridge.TryReapplyActiveCityIndoorAfterSleep();
            GameClockSleepBridge.ApplyWakeClockReset();
            gameObject.SetActive(false);
            SleepSaveOrdering.Mark(SleepSaveOrdering.PanelMilestoneAfterPanelClosed);
            isSleeping = false;
            CaptureDayStartSnapshot(force: true);

            if (HouseInteriorRuntimeState.HasPendingWakeWorldPosition && playerStats != null)
            {
                playerStats.transform.position = HouseInteriorRuntimeState.PendingWakeWorldPosition;
                HouseInteriorRuntimeState.ClearPendingWakeWorldPosition();
            }
        }

        private void Update()
        {
            if (IsWaitingToBeClosed)
            {
                GameClockSleepBridge.HoldAtWakeHour();
            }

            if (!pendingSleepAfterSummary || isSleeping || dailySummaryPanelController == null)
            {
                return;
            }

            if (!dailySummaryPanelController.gameObject.activeInHierarchy)
            {
                BeginSleepAfterSummary();
            }
        }

        private IEnumerator FadeOverlay(float from, float to, float duration)
        {
            if (fadeOverlay == null)
            {
                yield break;
            }

            fadeOverlay.gameObject.SetActive(true);
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);
                Color color = fadeOverlay.color;
                color.a = Mathf.Lerp(from, to, t);
                fadeOverlay.color = color;
                yield return null;
            }

            Color final = fadeOverlay.color;
            final.a = to;
            fadeOverlay.color = final;
            if (to <= 0.001f)
            {
                fadeOverlay.gameObject.SetActive(false);
            }
        }

        private void BindButtons()
        {
            if (sleepButton == null)
            {
                Transform sleep = transform.Find("SleepButton");
                if (sleep != null)
                {
                    sleepButton = sleep.GetComponent<Button>();
                }
            }

            if (closeButton == null)
            {
                Transform close = transform.Find("CloseButton");
                if (close != null)
                {
                    closeButton = close.GetComponent<Button>();
                }
            }

            if (closeButton == null)
            {
                closeButton = CreateFallbackCloseButton();
            }

            if (sleepButton != null)
            {
                sleepButton.gameObject.SetActive(true);
                sleepButton.interactable = true;
                sleepButton.onClick.RemoveListener(OnSleepButtonPressed);
                sleepButton.onClick.AddListener(OnSleepButtonPressed);
                Text buttonText = sleepButton.GetComponentInChildren<Text>();
                if (buttonText != null)
                {
                    buttonText.text = sleepButtonLabel;
                }
            }

            if (closeButton != null)
            {
                closeButton.gameObject.SetActive(true);
                closeButton.interactable = true;
                closeButton.onClick.RemoveListener(Hide);
                closeButton.onClick.AddListener(Hide);
                Text closeText = closeButton.GetComponentInChildren<Text>();
                if (closeText != null)
                {
                    closeText.text = "Close";
                }
            }
        }

        private void EnsureCloseButtonVisible()
        {
            // If close reference is missing or accidentally points to SleepButton, create a dedicated one.
            if (closeButton == null ||
                closeButton.gameObject == null ||
                closeButton.gameObject.name.Contains("SleepButton"))
            {
                closeButton = CreateFallbackCloseButton();
            }

            if (closeButton == null)
            {
                return;
            }

            RectTransform rt = closeButton.transform as RectTransform;
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(0f, -50f);
                rt.sizeDelta = new Vector2(180f, 36f);
            }

            Image bg = closeButton.GetComponent<Image>();
            if (bg != null)
            {
                bg.color = new Color(1f, 0f, 0f, 0.85f);
                bg.raycastTarget = true;
            }

            Text closeText = closeButton.GetComponentInChildren<Text>();
            if (closeText != null)
            {
                closeText.text = "Close";
                closeText.color = Color.white;
            }

            closeButton.gameObject.SetActive(true);
            closeButton.interactable = true;
            closeButton.onClick.RemoveListener(Hide);
            closeButton.onClick.AddListener(Hide);
        }

        private Button CreateFallbackCloseButton()
        {
            RectTransform root = transform as RectTransform;
            if (root == null)
            {
                return null;
            }

            GameObject go = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(root, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, -48f);
            rt.sizeDelta = new Vector2(180f, 36f);

            Image bg = go.GetComponent<Image>();
            bg.color = new Color(1f, 0f, 0f, 0.85f);
            bg.raycastTarget = true;

            GameObject textGo = new GameObject("Text", typeof(RectTransform), typeof(Text));
            textGo.transform.SetParent(go.transform, false);
            RectTransform textRt = textGo.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = Vector2.zero;
            textRt.offsetMax = Vector2.zero;

            Text text = textGo.GetComponent<Text>();
            text.text = "Close";
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.fontSize = 20;
            text.raycastTarget = false;
            text.font = Font.CreateDynamicFontFromOSFont("Arial", 20);
            if (text.font == null)
            {
                text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            return go.GetComponent<Button>();
        }

        private void SetStatusText(string value)
        {
            if (statusText != null)
            {
                statusText.text = value;
            }
        }

        private void ShowDailySummaryBeforeSleep()
        {
            int wildMushroomForSummary = WildMushroomDailySummaryTracker.CaptureForDailySummary();
            int winterForestForSummary = WinterForestDailySummaryTracker.CaptureForDailySummary();
            EnsureApeWarningPanel();
            CaptureDayStartSnapshot(force: false);
            SetPanelVisibleState(false);
            DailyCycleSystem cycle = ResolveOrCreateDailyCycleForSleep();
            ResolveSystemsIfNeeded();

            AnimalFarmSystem animalFarm = AnimalFarmSystem.Instance ??
                UnityEngine.Object.FindFirstObjectByType<AnimalFarmSystem>();

            int concludingDayIndex = cycle != null ? cycle.TotalDaysElapsed : 0;
            if (dayAdvancedForPendingSleep && concludingDayIndex > 0)
            {
                concludingDayIndex--;
            }

            int familyTourismBonus = FantasyMerchant.City.Am009FamilyVisitorDailyBridge.TryApplyForConcludingDay(
                concludingDayIndex);

            if (!dayAdvancedForPendingSleep)
            {
                cycle?.AdvanceDay();
                SleepSaveOrderingGuard.NotifyDayAdvanced();
                dayAdvancedForPendingSleep = true;

                // It is the next morning from here on, however long the summary stays open.
                GameClockSleepBridge.ApplyWakeClockReset();
            }

            pendingAnimalSummaryLines = AnimalFarmDailySummaryCollectBridge.Collect(animalFarm);

            int currentDay = cycle != null ? cycle.TotalDaysElapsed : 1;
            int currentClears = dungeonSystem != null ? dungeonSystem.ClearCount : dayStartDungeonClears;

            // The same figures the summary after a forced sleep shows. This used to compare the purse
            // with the morning's, but Main keeps this panel switched off until it is first opened, so on
            // the first night of a session "morning" was bedtime and the day's shopping was missing.
            // Earned and spent are listed apart, the owner's choice on 2026-12-19.
            ClosedDayTotals.Resolve(
                currentDay, out int earned, out int spent, out int farmCropLedgerSnapshot);
            int net = earned - spent;
            // DailySummaryPanel resolves "Items collected" from DailyItemPickupTracker and ignores
            // what is passed here. The seven overlapping estimates that used to be combined into this
            // argument existed only to feed it, so they are gone rather than left running nightly for
            // a value nobody reads. The mushroom and winter figures are still passed separately below,
            // where they have lines of their own.
            const int itemsCollected = 0;
            int dungeonsCleared = Mathf.Max(0, currentClears - dayStartDungeonClears);

            System.Action showSummaryAction = () =>
            {
                DailySummaryAm009FamilyTourismSleepPanelBridge.SetPendingBonus(familyTourismBonus);
                dailySummaryPanelController.ShowSummary(
                    currentDay,
                    earned,
                    spent,
                    net,
                    itemsCollected,
                    dungeonsCleared,
                    pendingAnimalSummaryLines != null && pendingAnimalSummaryLines.Length > 0
                        ? pendingAnimalSummaryLines
                        : null,
                    BeginSleepAfterSummary,
                    farmCropLedgerSnapshot,
                    wildMushroomForSummary,
                    winterForestForSummary);
                BossRaidDailyLootTracker.ResetDay();
                pendingSleepAfterSummary = true;
            };

            showSummaryAction();
        }

        private void BeginSleepAfterSummary()
        {
            if (isSleeping)
            {
                return;
            }

            WildMushroomDailySummaryTracker.ResetDay();
            WinterForestDailySummaryTracker.ResetDay();
            pendingSleepAfterSummary = false;
            gameObject.SetActive(true);
            StartCoroutine(SleepSequenceRoutine());
        }

        private void EnsureApeWarningPanel()
        {
            if (apeWarningPanel != null)
            {
                return;
            }

            ApeWarningPanel[] existingPanels = transform.root.GetComponentsInChildren<ApeWarningPanel>(true);
            if (existingPanels != null && existingPanels.Length > 0)
            {
                apeWarningPanel = existingPanels[0];
                return;
            }

            GameObject panelObject = new GameObject("ApeWarningPanel", typeof(RectTransform), typeof(ApeWarningPanel));
            panelObject.transform.SetParent(transform.root, false);
            apeWarningPanel = panelObject.GetComponent<ApeWarningPanel>();
        }

        private void CaptureDayStartSnapshot(bool force)
        {
            if (!force && daySnapshotReady)
            {
                return;
            }

            // This panel is rebuilt every time a scene loads, and Awake calls in here with
            // force: true, so entering a shop used to throw away the morning's baseline and start
            // the day again at the shop door. SleepDaySummaryBaselineStore is static and keyed by
            // day, so the first capture of the day is the one the summary measures against; the
            // wake-up capture on the next day has a new day index and still replaces it.
            int dayIndex = ResolveCurrentDayIndexForSnapshot();
            if (SleepDaySummaryBaselineStore.HasCaptureForDay(dayIndex))
            {
                dayStartDungeonClears = SleepDaySummaryBaselineStore.DungeonClears;
                daySnapshotReady = true;
                return;
            }

            DailySummaryHeroBagSnapshotBridge.CaptureDayStart();

            // Nothing recorded yet means this is the session's first night, not a morning: the panel has
            // only now been opened. ClearCount starts at zero with the session, so that is the morning's.
            dayStartDungeonClears = SleepDaySummaryBaselineStore.HasAnyCapture && dungeonSystem != null
                ? dungeonSystem.ClearCount
                : 0;
            SleepDaySummaryBaselineStore.Capture(
                dayIndex,
                ledgerSystem != null ? ledgerSystem.GetBalance() : 0,
                dayStartDungeonClears,
                LedgerOperatingIncomeTracker.NonOperatingIncomeTotalGold);
            daySnapshotReady = true;
        }

        private int ResolveCurrentDayIndexForSnapshot()
        {
            DailyCycleSystem cycle = dailyCycleSystem != null
                ? dailyCycleSystem
                : DailyCycleSystem.Instance;
            return cycle != null ? cycle.TotalDaysElapsed : 0;
        }

        private void ResolveSystemsIfNeeded()
        {
            if (dailyCycleSystem == null)
            {
                dailyCycleSystem = DailyCycleSystem.Instance ??
                    UnityEngine.Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            }

            // Main leaves both of these empty, so a night in bed neither healed nor saved.
            if (playerStats == null)
            {
                playerStats = PlayerStats.Instance;
            }

            if (saveSystem == null)
            {
                saveSystem = UnityEngine.Object.FindFirstObjectByType<SaveSystem>(FindObjectsInactive.Include);
            }

            if (ledgerSystem == null)
            {
                ledgerSystem = LedgerSystem.Instance;
                GameObject ledgerGo = GameObject.Find(nameof(LedgerSystem));
                if (ledgerSystem == null && ledgerGo != null)
                {
                    ledgerSystem = ledgerGo.GetComponent<LedgerSystem>();
                }
            }

            if (inventorySystem == null)
            {
                inventorySystem = InventorySystem.Instance;
                GameObject inventoryGo = GameObject.Find(nameof(InventorySystem));
                if (inventorySystem == null && inventoryGo != null)
                {
                    inventorySystem = inventoryGo.GetComponent<InventorySystem>();
                }
            }

            if (dungeonSystem == null)
            {
                GameObject dungeonGo = GameObject.Find(nameof(DungeonSystem));
                if (dungeonGo != null)
                {
                    dungeonSystem = dungeonGo.GetComponent<DungeonSystem>();
                }
            }
        }

        private void EnsureDailySummaryPanel()
        {
            if (dailySummaryPanelController != null)
            {
                dailySummaryPanel = dailySummaryPanelController.gameObject;
                return;
            }

            if (dailySummaryPanel != null)
            {
                dailySummaryPanelController = dailySummaryPanel.GetComponent<DailySummaryPanel>();
                if (dailySummaryPanelController != null)
                {
                    return;
                }
            }

            Transform root = transform.root;
            GameObject panelObject = new GameObject("DailySummaryPanel", typeof(RectTransform), typeof(DailySummaryPanel));
            panelObject.transform.SetParent(root, false);
            dailySummaryPanelController = panelObject.GetComponent<DailySummaryPanel>();
            dailySummaryPanel = panelObject;
        }

        private void LoadHouseData()
        {
            string resourcePath = houseDataResourcePath;
            if (string.IsNullOrWhiteSpace(resourcePath))
            {
                resourcePath = "Data/HouseData";
            }

            TextAsset dataAsset = Resources.Load<TextAsset>(resourcePath);
            if (dataAsset == null)
            {
                Debug.LogWarning("SleepPanel: House data not found at Resources/" + resourcePath);
                return;
            }

            string[] lines = dataAsset.text.Split('\n');
            if (lines.Length < 2)
            {
                return;
            }

            string[] headers = lines[0].Trim().Split(',');
            string[] values = lines[1].Trim().Split(',');
            int hpIndex = FindHeaderIndex(headers, "hp_restore_percent");
            int staminaIndex = FindHeaderIndex(headers, "stamina_restore_percent");

            if (hpIndex >= 0 && hpIndex < values.Length && float.TryParse(values[hpIndex], out float hp))
            {
                hpRestorePercent = Mathf.Clamp01(hp / 100f);
            }

            if (staminaIndex >= 0 && staminaIndex < values.Length && float.TryParse(values[staminaIndex], out float stamina))
            {
                staminaRestorePercent = Mathf.Clamp01(stamina / 100f);
            }
        }

        private static int FindHeaderIndex(string[] headers, string name)
        {
            for (int i = 0; i < headers.Length; i++)
            {
                if (string.Equals(headers[i].Trim(), name, System.StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        private void EnsureFadeOverlay()
        {
            if (fadeOverlay != null)
            {
                return;
            }

            GameObject overlayObject = new GameObject("SleepFadeOverlay");
            overlayObject.transform.SetParent(transform.root, false);
            Canvas canvas = overlayObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue;
            overlayObject.AddComponent<CanvasScaler>();
            overlayObject.AddComponent<GraphicRaycaster>();

            GameObject imageObject = new GameObject("FadeImage");
            imageObject.transform.SetParent(overlayObject.transform, false);
            fadeOverlay = imageObject.AddComponent<Image>();
            RectTransform rect = fadeOverlay.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Color color = fadeColor;
            color.a = 0f;
            fadeOverlay.color = color;
            overlayObject.SetActive(false);
        }

        private void EnsurePanelCanvasGroup()
        {
            if (panelCanvasGroup != null)
            {
                return;
            }

            panelCanvasGroup = GetComponent<CanvasGroup>();
            if (panelCanvasGroup == null)
            {
                panelCanvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }

        private void SetPanelVisibleState(bool visible)
        {
            EnsurePanelCanvasGroup();
            if (panelCanvasGroup == null)
            {
                return;
            }

            panelCanvasGroup.alpha = visible ? 1f : 0f;
            panelCanvasGroup.interactable = visible;
            panelCanvasGroup.blocksRaycasts = visible;
        }
    }
}
