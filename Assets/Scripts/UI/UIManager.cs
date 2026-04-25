using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace FantasyMerchant.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }
        [SerializeField] private List<GameObject> panels = new List<GameObject>();
        [SerializeField] private TextMeshProUGUI globalStatusText;
        private readonly Dictionary<string, GameObject> panelByName = new Dictionary<string, GameObject>();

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
        }

        public void ShowPrompt(string message)
        {
            Debug.Log($"[UI Prompt] {message}");
            ShowGlobalStatus(message);
        }

        public void ShowGlobalStatus(string message)
        {
            if (globalStatusText != null)
            {
                globalStatusText.text = string.IsNullOrWhiteSpace(message) ? string.Empty : message.Trim();
            }
        }

        public void ShowPanel(string panelName)
        {
            if (panelByName.TryGetValue(panelName, out GameObject panel))
            {
                panel.SetActive(true);
            }
        }

        public void HidePanel(string panelName)
        {
            if (panelByName.TryGetValue(panelName, out GameObject panel))
            {
                panel.SetActive(false);
            }
        }

        public void TogglePanel(string panelName)
        {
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
    }
}
