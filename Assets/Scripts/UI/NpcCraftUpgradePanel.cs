using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Inventory;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Wardrobe equipment upgrade UI at the crafting station (§HS9). Press U near station in City.</summary>
    public sealed class NpcCraftUpgradePanel : MonoBehaviour
    {
        private const string PanelObjectName = "__NpcCraftUpgradePanel";

        [SerializeField] private Vector2 panelSize = new Vector2(620f, 500f);

        private Canvas canvas;
        private RectTransform panelRoot;
        private RectTransform listContent;
        private Text statusText;
        private Font uiFont;
        private bool visible;

        public static NpcCraftUpgradePanel Instance { get; private set; }

        public static NpcCraftUpgradePanel EnsureInstance()
        {
            if (Instance != null)
            {
                return Instance;
            }

            GameObject existing = GameObject.Find(PanelObjectName);
            if (existing != null)
            {
                Instance = existing.GetComponent<NpcCraftUpgradePanel>();
                if (Instance != null)
                {
                    return Instance;
                }
            }

            GameObject go = new GameObject(PanelObjectName);
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<NpcCraftUpgradePanel>();
            return Instance;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            uiFont = Font.CreateDynamicFontFromOSFont("Arial", 18);
            if (uiFont == null)
            {
                uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            BuildUi();
            SetVisible(false);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Toggle()
        {
            SetVisible(!visible);
            if (visible)
            {
                RebuildList();
            }
        }

        public bool IsVisible => visible;

        public void SetVisible(bool show)
        {
            visible = show;
            if (panelRoot != null)
            {
                panelRoot.gameObject.SetActive(show);
            }
        }

        private void BuildUi()
        {
            if (EventSystem.current == null)
            {
                GameObject es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }

            GameObject host = new GameObject("NpcCraftUpgradeCanvas");
            host.transform.SetParent(transform, false);
            canvas = host.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 18;
            host.AddComponent<GraphicRaycaster>();

            panelRoot = CreateRect(host.transform, "UpgradePanel");
            panelRoot.anchorMin = panelRoot.anchorMax = new Vector2(0.5f, 0.5f);
            panelRoot.sizeDelta = panelSize;
            panelRoot.anchoredPosition = Vector2.zero;
            Image bg = panelRoot.gameObject.AddComponent<Image>();
            bg.color = new Color(0.07f, 0.09f, 0.12f, 0.95f);

            CreateText(panelRoot, "Header", "Equipment Upgrade", new Vector2(0f, panelSize.y * 0.5f - 28f), new Vector2(panelSize.x - 32f, 36f), 22, FontStyle.Bold);

            RectTransform scroll = CreateRect(panelRoot, "Scroll");
            scroll.anchorMin = scroll.anchorMax = new Vector2(0.5f, 0.5f);
            scroll.sizeDelta = new Vector2(panelSize.x - 40f, panelSize.y - 150f);
            scroll.anchoredPosition = new Vector2(0f, 10f);
            Image scrollBg = scroll.gameObject.AddComponent<Image>();
            scrollBg.color = new Color(0f, 0f, 0f, 0.2f);

            RectTransform viewport = CreateRect(scroll, "Viewport");
            Stretch(viewport);
            viewport.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            viewport.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.01f);

            listContent = CreateRect(viewport, "Content");
            listContent.anchorMin = new Vector2(0f, 1f);
            listContent.anchorMax = new Vector2(1f, 1f);
            listContent.pivot = new Vector2(0.5f, 1f);
            listContent.anchoredPosition = Vector2.zero;
            listContent.sizeDelta = new Vector2(0f, 0f);
            VerticalLayoutGroup vlg = listContent.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 6f;
            vlg.padding = new RectOffset(6, 6, 6, 6);
            vlg.childControlWidth = true;
            vlg.childForceExpandWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandHeight = false;
            ContentSizeFitter fitter = listContent.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = scroll.gameObject.AddComponent<ScrollRect>();
            sr.viewport = viewport;
            sr.content = listContent;
            sr.horizontal = false;
            sr.vertical = true;

            statusText = CreateText(panelRoot, "Status", string.Empty, new Vector2(0f, -panelSize.y * 0.5f + 72f), new Vector2(panelSize.x - 32f, 28f), 14, FontStyle.Normal);
            statusText.color = new Color(0.82f, 0.86f, 0.9f, 1f);

            Button close = CreateButton(panelRoot, "Close", "Close (U)", new Vector2(0f, -panelSize.y * 0.5f + 28f), new Vector2(200f, 38f), new Color(0.7f, 0.22f, 0.22f, 0.95f));
            close.onClick.AddListener(() => SetVisible(false));
        }

        private void RebuildList()
        {
            if (listContent == null)
            {
                return;
            }

            for (int i = listContent.childCount - 1; i >= 0; i--)
            {
                Destroy(listContent.GetChild(i).gameObject);
            }

            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            EquipmentUpgradeSystem upgrade = EquipmentUpgradeSystem.Instance;
            if (wardrobe == null || upgrade == null)
            {
                if (statusText != null)
                {
                    statusText.text = "Wardrobe or upgrade system unavailable.";
                }

                return;
            }

            var rows = new List<(string itemId, int qty)>();
            var slots = wardrobe.GetSlotsReadOnly();
            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i].IsEmpty)
                {
                    continue;
                }

                string id = slots[i].itemId;
                if (!WardrobeRules.CanAccept(id))
                {
                    continue;
                }

                bool merged = false;
                for (int r = 0; r < rows.Count; r++)
                {
                    if (string.Equals(rows[r].itemId, id, StringComparison.OrdinalIgnoreCase))
                    {
                        rows[r] = (id, rows[r].qty + slots[i].quantity);
                        merged = true;
                        break;
                    }
                }

                if (!merged)
                {
                    rows.Add((id, slots[i].quantity));
                }
            }

            rows.Sort((a, b) => string.Compare(a.itemId, b.itemId, StringComparison.OrdinalIgnoreCase));

            if (rows.Count == 0)
            {
                if (statusText != null)
                {
                    statusText.text = "No equipment in wardrobe. Deposit weapons/armor at home first.";
                }

                return;
            }

            if (statusText != null)
            {
                statusText.text = "Select an item to upgrade (+0 → +5).";
            }

            for (int i = 0; i < rows.Count; i++)
            {
                string itemId = rows[i].itemId;
                int tier = upgrade.GetTier(itemId);
                CreateRow(itemId, tier, rows[i].qty);
            }
        }

        private void CreateRow(string itemId, int tier, int qty)
        {
            RectTransform row = CreateRect(listContent, "Row_" + itemId);
            row.sizeDelta = new Vector2(0f, 72f);
            Image rowBg = row.gameObject.AddComponent<Image>();
            rowBg.color = new Color(0.12f, 0.14f, 0.18f, 0.9f);

            string title = EquipmentUpgradeUiRules.FormatItemLine(itemId, tier) + "  x" + qty;
            CreateText(row, "Title", title, new Vector2(0f, 14f), new Vector2(360f, 28f), 16, FontStyle.Bold);

            string stats = EquipmentUpgradeUiRules.FormatStatPreview(itemId, tier);
            if (EquipmentUpgradeRules.CanUpgrade(tier))
            {
                string next = EquipmentUpgradeUiRules.FormatStatPreview(itemId, tier + 1);
                stats += "  →  " + next;
            }

            CreateText(row, "Stats", stats, new Vector2(0f, -10f), new Vector2(360f, 24f), 13, FontStyle.Normal);

            string btnLabel = EquipmentUpgradeUiRules.FormatUpgradeButtonLabel(tier);
            bool canUpgrade = EquipmentUpgradeRules.CanUpgrade(tier);
            int cost = EquipmentUpgradeRules.GetUpgradeCostGold(itemId, tier);
            int balance = LedgerSystem.Instance != null ? LedgerSystem.Instance.Gold : 0;
            bool canAffordGold = cost <= 0 || balance >= cost;
            bool canUpgradeUi = canUpgrade && canAffordGold;
            Button btn = CreateButton(row, "UpgradeBtn", btnLabel, new Vector2(200f, 0f), new Vector2(180f, 36f), canUpgradeUi
                ? new Color(0.2f, 0.55f, 0.32f, 0.95f)
                : new Color(0.35f, 0.35f, 0.38f, 0.85f));
            btn.interactable = canUpgradeUi;
            if (canUpgrade && !canAffordGold)
            {
                Text warn = CreateText(row, "Warn", ErrorInlineFeedbackRules.FormatBuyBlockedInsufficientGold(cost, balance),
                    new Vector2(200f, -28f), new Vector2(180f, 22f), 12, FontStyle.Normal);
                warn.color = new Color(0.95f, 0.45f, 0.45f, 1f);
            }

            string capturedId = itemId;
            btn.onClick.AddListener(() => OnUpgradeClicked(capturedId, cost, balance));
        }

        private void OnUpgradeClicked(string itemId, int cost, int balance)
        {
            EquipmentUpgradeSystem upgrade = EquipmentUpgradeSystem.Instance;
            if (upgrade == null)
            {
                return;
            }

            if (cost > 0 && balance < cost)
            {
                ErrorToastBridge.ShowInsufficientGold(cost, balance);
                return;
            }

            if (upgrade.TryUpgrade(itemId, out string message))
            {
                if (statusText != null)
                {
                    statusText.text = message;
                }

                RebuildList();
                return;
            }

            if (!string.IsNullOrWhiteSpace(message)
                && message.IndexOf("gold", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                ErrorToastBridge.ShowInsufficientGold(cost, balance);
            }

            if (statusText != null)
            {
                statusText.text = message;
            }
        }

        private RectTransform CreateRect(Transform parent, string name)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private Text CreateText(RectTransform parent, string name, string text, Vector2 pos, Vector2 size, int fontSize, FontStyle style)
        {
            RectTransform rt = CreateRect(parent, name);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            Text t = rt.gameObject.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = fontSize;
            t.fontStyle = style;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.text = text;
            t.raycastTarget = false;
            return t;
        }

        private Button CreateButton(RectTransform parent, string name, string label, Vector2 pos, Vector2 size, Color color)
        {
            RectTransform rt = CreateRect(parent, name);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            Image img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            Button btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            Text t = CreateText(rt, "Label", label, Vector2.zero, size, 14, FontStyle.Bold);
            t.raycastTarget = false;
            return btn;
        }
    }
}
