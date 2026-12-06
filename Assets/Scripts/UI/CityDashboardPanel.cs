using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.House;
using FantasyMerchant.Tools;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// City stats overlay (happiness, pollution, daily P&amp;L, balance, day).
    /// Press <c>C</c> to toggle; <c>ESC</c> or X closes. Self-bootstraps — no scene wiring.
    /// Read-only: <see cref="CityScoreManager"/>, <see cref="LedgerSystem"/>, <see cref="TimeSystem"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CityDashboardPanel : MonoBehaviour
    {
        private const string HostObjectName = "__CityDashboardPanelHost";

        [SerializeField] private KeyCode toggleKey = KeyCode.C;
        [SerializeField] private Vector2 panelSize = new Vector2(520f, 360f);

        private bool panelVisible;
        private Canvas canvas;
        private RectTransform panel;
        private Text happinessText;
        private Text pollutionText;
        private Text pnlText;
        private Text balanceText;
        private Text dayText;
        private Font uiFont;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<CityDashboardPanel>();
        }

        private void Awake()
        {
            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null)
            {
                uiFont = Font.CreateDynamicFontFromOSFont("Arial", 18);
            }

            BuildUi();
            SetPanelVisible(false);
        }

        private void Update()
        {
            if (panelVisible && Input.GetKeyDown(KeyCode.Escape))
            {
                SetPanelVisible(false);
                return;
            }

            if (panelVisible && Input.GetKeyDown(toggleKey) && !EditorPlayShiftHotkeyRules.IsShiftHeld())
            {
                SetPanelVisible(false);
                return;
            }

            if (!Input.GetKeyDown(toggleKey) || EditorPlayShiftHotkeyRules.IsShiftHeld())
            {
                return;
            }

            if (ShouldSuppressToggle())
            {
                return;
            }

            bool next = !panelVisible;
            SetPanelVisible(next);
            if (next)
            {
                RefreshStats();
            }
        }

        private static bool ShouldSuppressToggle()
        {
            if (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys)
            {
                return true;
            }

            DialoguePanel dialogue = DialoguePanel.Instance;
            if (dialogue != null && dialogue.IsOpen)
            {
                return true;
            }

            if (DecorationInventoryPanel.IsAnyVisible())
            {
                return true;
            }

            return HouseDecorationSystem.Instance != null
                && HouseDecorationSystem.Instance.IsDecorationModeActive;
        }

        private void SetPanelVisible(bool visible)
        {
            panelVisible = visible;
            if (canvas != null)
            {
                canvas.gameObject.SetActive(visible);
            }
        }

        private void RefreshStats()
        {
            CityScoreManager scores = CityScoreManager.Instance ??
                Object.FindFirstObjectByType<CityScoreManager>(FindObjectsInactive.Include);

            LedgerSystem ledger = LedgerSystem.Instance ??
                Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);

            // The day the player sees everywhere else is DailyCycleSystem's: sleeping advances it, and
            // the settlement is keyed to it. TimeSystem.CurrentDay only moves on AdvanceHour, so on a
            // save loaded at day 10 this panel read 1 while the HUD beside it read 10. Resolve the two
            // in the same order RuntimeEconomyHudStrip does, so both labels cannot disagree again.
            DailyCycleSystem daily = DailyCycleSystem.Instance ??
                Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);

            TimeSystem time = Object.FindFirstObjectByType<TimeSystem>(FindObjectsInactive.Include);

            int happinessPct = scores != null
                ? Mathf.Clamp(Mathf.RoundToInt(scores.GetLastSentimentScore()), 0, 100)
                : 0;

            int netCarbon = scores != null ? scores.GetLastNetCarbon() : 0;
            int pollutionPct = Mathf.Clamp(netCarbon, 0, 100);

            int balance = ledger != null ? ledger.GetBalance() : 0;
            int todayPnl = 0;
            if (ledger != null)
            {
                LedgerSystem.TodaySummary summary = ledger.GetTodaySummary();

                // §14.2 — this panel showed the same inflated "+4643" the economy dashboard did,
                // because GoldEarned counts the loader's SaveLoadSync entry as money earned today.
                todayPnl = LedgerOperatingIncomeTracker.OperatingIncomeToday - summary.GoldSpent;
            }

            int day = daily != null
                ? daily.TotalDaysElapsed + 1
                : (time != null ? Mathf.Max(1, time.CurrentDay) : 1);

            if (happinessText != null)
            {
                happinessText.text = $"City Happiness: {happinessPct}%";
            }

            if (pollutionText != null)
            {
                pollutionText.text = $"Net Carbon: {netCarbon} (Pollution bar: {pollutionPct}%)";
            }

            if (pnlText != null)
            {
                string sign = todayPnl >= 0 ? "+" : string.Empty;
                pnlText.text = $"Today P&L: {sign}{todayPnl} gold";
            }

            if (balanceText != null)
            {
                balanceText.text = $"Balance: {balance} gold";
            }

            if (dayText != null)
            {
                dayText.text = $"Day: {day}";
            }
        }

        private void BuildUi()
        {
            EnsureEventSystem();

            GameObject canvasHost = new GameObject("CityDashboardPanelUi");
            canvasHost.transform.SetParent(transform, false);
            canvas = canvasHost.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 24;
            canvasHost.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            canvasHost.AddComponent<GraphicRaycaster>();

            GameObject backdrop = new GameObject("Backdrop");
            backdrop.transform.SetParent(canvasHost.transform, false);
            RectTransform backdropRt = backdrop.AddComponent<RectTransform>();
            backdropRt.anchorMin = Vector2.zero;
            backdropRt.anchorMax = Vector2.one;
            backdropRt.offsetMin = Vector2.zero;
            backdropRt.offsetMax = Vector2.zero;
            Image backdropImg = backdrop.AddComponent<Image>();
            backdropImg.color = new Color(0f, 0f, 0f, 0.55f);

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(canvasHost.transform, false);
            panel = panelGo.AddComponent<RectTransform>();
            panel.sizeDelta = panelSize;
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
            panel.anchoredPosition = Vector2.zero;
            Image bg = panelGo.AddComponent<Image>();
            bg.color = new Color(0.07f, 0.10f, 0.14f, 0.98f);

            CreateLabel(panel, "City Dashboard",
                new Vector2(0f, panelSize.y / 2f - 28f), 22, FontStyle.Bold);
            CreateLabel(panel, "(C or ESC to close)",
                new Vector2(0f, panelSize.y / 2f - 52f), 12, FontStyle.Italic);

            CreateCloseButton(panel);

            float topY = panelSize.y / 2f - 88f;
            const float rowStep = 44f;
            happinessText = CreateStatRow(panel, topY);
            pollutionText = CreateStatRow(panel, topY - rowStep);
            pnlText = CreateStatRow(panel, topY - rowStep * 2f);
            balanceText = CreateStatRow(panel, topY - rowStep * 3f);
            dayText = CreateStatRow(panel, topY - rowStep * 4f);
        }

        private Text CreateStatRow(Transform parent, float anchoredY)
        {
            GameObject go = new GameObject("StatRow");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(panelSize.x - 48f, 36f);
            rt.anchoredPosition = new Vector2(0f, anchoredY);
            Text t = go.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = 16;
            t.alignment = TextAnchor.MiddleLeft;
            t.color = new Color(0.92f, 0.94f, 0.98f, 1f);
            t.text = "—";
            return t;
        }

        private Text CreateLabel(Transform parent, string text, Vector2 anchoredPos, int size, FontStyle style)
        {
            GameObject go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(panelSize.x - 60f, 28f);
            rt.anchoredPosition = anchoredPos;
            Text t = go.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.text = text ?? string.Empty;
            return t;
        }

        private void CreateCloseButton(Transform parent)
        {
            GameObject btnGo = new GameObject("CloseButton");
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
            rt.sizeDelta = new Vector2(36f, 36f);
            rt.anchoredPosition = new Vector2(-8f, -8f);
            Image img = btnGo.AddComponent<Image>();
            img.color = new Color(0.60f, 0.12f, 0.18f, 1f);
            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => SetPanelVisible(false));

            GameObject xGo = new GameObject("X");
            xGo.transform.SetParent(btnGo.transform, false);
            RectTransform xRt = xGo.AddComponent<RectTransform>();
            xRt.anchorMin = Vector2.zero;
            xRt.anchorMax = Vector2.one;
            xRt.offsetMin = Vector2.zero;
            xRt.offsetMax = Vector2.zero;
            Text xTxt = xGo.AddComponent<Text>();
            xTxt.font = uiFont;
            xTxt.fontSize = 20;
            xTxt.alignment = TextAnchor.MiddleCenter;
            xTxt.color = Color.white;
            xTxt.text = "X";
        }

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
    }
}
