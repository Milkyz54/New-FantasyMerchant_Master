using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }
        [SerializeField] private List<GameObject> panels = new List<GameObject>();
        [SerializeField] private TextMeshProUGUI globalStatusText;
        [SerializeField] private Button clearStatusButton;
        [SerializeField] private int maxStatusHistory = 3;
        private readonly Dictionary<string, GameObject> panelByName = new Dictionary<string, GameObject>();
        private readonly List<string> statusHistory = new List<string>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            RebuildPanelMap();
            BindRuntimeUiEvents();
        }

        public void ShowPrompt(string message)
        {
            Debug.Log($"[UI Prompt] {message}");
            ShowGlobalStatus(message);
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

        public void ShowCelebration(string title, string details)
        {
            string safeTitle = string.IsNullOrWhiteSpace(title) ? "Celebration" : title.Trim();
            string safeDetails = string.IsNullOrWhiteSpace(details) ? string.Empty : details.Trim();
            ShowGlobalStatus(string.IsNullOrEmpty(safeDetails)
                ? $"[WOW] {safeTitle}"
                : $"[WOW] {safeTitle} - {safeDetails}");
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
            if (clearStatusButton == null)
            {
                return;
            }

            clearStatusButton.onClick.RemoveListener(ClearGlobalStatusHistory);
            clearStatusButton.onClick.AddListener(ClearGlobalStatusHistory);
        }

        private void UpdateGlobalStatusText()
        {
            if (globalStatusText != null)
            {
                globalStatusText.text = statusHistory.Count == 0 ? string.Empty : string.Join("\n", statusHistory);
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
    }
}
