using System.Collections.Generic;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }
        [SerializeField] private List<GameObject> panels = new List<GameObject>();
        [Header("Phase Panels")]
        [SerializeField] private GameObject tutorialOverlay;
        [SerializeField] private GameObject heroPanel;
        [SerializeField] private GameObject buildingPanel;
        [SerializeField] private GameObject raidAlert;
        [SerializeField] private GameObject economyDashboard;
        [SerializeField] private GameObject gameHud;
        [SerializeField] private GameObject farmUi;
        [SerializeField] private TextMeshProUGUI globalStatusText;
        [SerializeField] private Button clearStatusButton;
        [SerializeField] private int maxStatusHistory = 3;
        private readonly Dictionary<string, GameObject> panelByName = new Dictionary<string, GameObject>();
        private readonly List<string> statusHistory = new List<string>();
        [SerializeField] private MarketSystem marketSystem;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            HideStatusOverlayUi();

            RebuildPanelMap();
            BindRuntimeUiEvents();
            OnPhaseChanged(GamePhaseManager.Current);
        }

        private void OnEnable()
        {
            GamePhaseManager.OnPhaseChanged += OnPhaseChanged;
        }

        private void OnDisable()
        {
            GamePhaseManager.OnPhaseChanged -= OnPhaseChanged;
        }

        public void ShowPrompt(string message)
        {
            Debug.Log($"[UI Prompt] {message}");
            ShowGlobalStatus(message);
        }

        public bool TrySellInventoryItem(string itemId, int amount, int unitPrice)
        {
            if (FantasyMerchant.Economy.MarketPriceRules.IsSellBlockedByZeroCap(itemId))
            {
                ShowGlobalStatus(FantasyMerchant.Economy.SellResultMessageRules.FormatZeroValue(ItemDatabase.GetItemDisplayName(itemId))); // V9 Q18
                return false;
            }

            // V9 K3: one transaction id per command (double-click reuses it → no second sale), EXP only for a new commit.
            int goldPaid = 0;
            bool wasRetry = false;
            bool ok = marketSystem != null && marketSystem.SellItem(
                itemId,
                amount,
                unitPrice,
                FantasyMerchant.Economy.SellCommandIdCache.GetOrCreate(MarketSystem.ReplayOwner, itemId + "|" + amount + "|" + unitPrice),
                out goldPaid,
                out wasRetry);
            if (ok && !wasRetry)
            {
                FantasyMerchant.Economy.MerchantExpSaleBridge.OnSaleGoldEarned(goldPaid);
            }

            string label = ItemDatabase.GetItemDisplayName(itemId);
            ShowGlobalStatus(ok
                ? FantasyMerchant.Economy.SellResultMessageRules.FormatSold(label, amount, goldPaid)
                : FantasyMerchant.Economy.SellResultMessageRules.FormatFailed(label, amount));
            return ok;
        }

        public void BindMarketSystem(MarketSystem market)
        {
            marketSystem = market;
        }

        public void UnlockPanel(string panelName)
        {
            SetPanelActive(panelName, true);
        }

        public void LockPanel(string panelName)
        {
            SetPanelActive(panelName, false);
        }

        public void ShowGlobalStatus(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                statusHistory.Clear();
                UpdateGlobalStatusText();
                return;
            }

            string sanitized = message.Trim();
            statusHistory.Add(sanitized);
            int maxEntries = Mathf.Max(1, maxStatusHistory);
            if (statusHistory.Count > maxEntries)
            {
                statusHistory.RemoveRange(0, statusHistory.Count - maxEntries);
            }

            UpdateGlobalStatusText();
        }

        public void ShowErrorModal(ErrorModalData data)
        {
            ErrorModalController.Show(data);
        }

        public void ShowErrorToast(string message)
        {
            ErrorToastBridge.Show(message);
        }

        public void ShowInsufficientGoldToast(int requiredGold, int currentGold)
        {
            ErrorToastBridge.ShowInsufficientGold(requiredGold, currentGold);
        }

        public void ShowBagFullToast()
        {
            ErrorToastBridge.ShowBagFull();
        }

        public void ShowStaminaDepletedToast()
        {
            ErrorToastBridge.ShowStaminaDepleted();
        }

        public void ShowCelebration(string title, string details)
        {
            string safeTitle = string.IsNullOrWhiteSpace(title) ? "Celebration" : title.Trim();
            string safeDetails = string.IsNullOrWhiteSpace(details) ? string.Empty : details.Trim();
            ShowGlobalStatus(string.IsNullOrEmpty(safeDetails)
                ? $"[WOW] {safeTitle}"
                : $"[WOW] {safeTitle} - {safeDetails}");
        }

        public void ShowAnnouncement(string message)
        {
            ShowCelebration("Announcement", message);
        }

        public void ClearGlobalStatusHistory()
        {
            statusHistory.Clear();
            UpdateGlobalStatusText();
        }

        public void ShowPanel(string panelName)
        {
            SetPanelActive(panelName, true);
        }

        public void HidePanel(string panelName)
        {
            SetPanelActive(panelName, false);
        }

        public void TogglePanel(string panelName)
        {
            if (!panelByName.ContainsKey(panelName))
            {
                RebuildPanelMap();
            }

            if (panelByName.TryGetValue(panelName, out GameObject panel))
            {
                panel.SetActive(!panel.activeSelf);
            }
        }

        /// <summary>PF-6 / §P2-B — day/progress → <see cref="ProgressiveUIGatekeeper"/>; phase stays on <see cref="GamePhaseManager"/>.</summary>
        public void RegisterGate(string panelKey, UiGateCondition condition)
        {
            ProgressiveUIGatekeeperRegisterBridge.EnsureDefaultsRegistered();
            ProgressiveUIGatekeeper.Register(panelKey, condition);
        }

        private void RebuildPanelMap()
        {
            panelByName.Clear();
            foreach (GameObject panel in panels)
            {
                if (panel != null && !panelByName.ContainsKey(panel.name))
                {
                    panelByName.Add(panel.name, panel);
                }
            }
        }

        private void BindRuntimeUiEvents()
        {
            if (clearStatusButton != null)
            {
                clearStatusButton.onClick.RemoveListener(ClearGlobalStatusHistory);
                clearStatusButton.onClick.AddListener(ClearGlobalStatusHistory);
            }

            HideStatusOverlayUi();
        }

        private void UpdateGlobalStatusText()
        {
            // Keep history for logs/debug, but hide runtime overlay text by user request.
            if (globalStatusText != null)
            {
                globalStatusText.raycastTarget = false;
                globalStatusText.text = string.Empty;
                globalStatusText.gameObject.SetActive(false);
            }

            if (clearStatusButton != null)
            {
                clearStatusButton.gameObject.SetActive(false);
            }
        }


        private void HideStatusOverlayUi()
        {
            if (globalStatusText != null)
            {
                globalStatusText.raycastTarget = false;
                globalStatusText.text = string.Empty;
                globalStatusText.gameObject.SetActive(false);
            }

            if (clearStatusButton != null)
            {
                clearStatusButton.gameObject.SetActive(false);
            }
        }

        private void SetPanelActive(string panelName, bool active)
        {
            if (!panelByName.ContainsKey(panelName))
            {
                RebuildPanelMap();
            }

            if (panelByName.TryGetValue(panelName, out GameObject panel))
            {
                panel.SetActive(active);
            }
        }

        private void OnPhaseChanged(GamePhase p)
        {
            if (tutorialOverlay != null) tutorialOverlay.SetActive(p == GamePhase.Phase1);
            if (heroPanel != null) heroPanel.SetActive(p >= GamePhase.Phase2);
            if (buildingPanel != null) buildingPanel.SetActive(p >= GamePhase.Phase2);
            if (raidAlert != null) raidAlert.SetActive(p >= GamePhase.Phase3);
            if (economyDashboard != null) economyDashboard.SetActive(p >= GamePhase.Phase3);
            if (gameHud != null) gameHud.SetActive(true);
            if (farmUi != null) farmUi.SetActive(true);
        }
    }
}
