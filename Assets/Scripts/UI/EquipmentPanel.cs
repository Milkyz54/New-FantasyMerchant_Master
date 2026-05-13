using System.Collections.Generic;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.House;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Runtime equipment UI. Press Q to toggle. Shows current weapon / armor slots
    /// (click to unequip) and a scrollable list of equippable items from the player's
    /// inventory (click to equip). Self-bootstraps a DontDestroyOnLoad host so no
    /// scene wiring is required.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EquipmentPanel : MonoBehaviour
    {
        private const string HostObjectName = "__EquipmentPanelHost";

        [SerializeField] private KeyCode toggleKey = KeyCode.Q;
        [SerializeField] private Vector2 panelSize = new Vector2(640f, 520f);

        private Canvas canvas;
        private RectTransform panel;
        private RectTransform inventoryScrollContent;
        private Text statusText;
        private Button weaponSlotButton;
        private Text weaponSlotLabel;
        private Button armorSlotButton;
        private Text armorSlotLabel;
        private readonly List<GameObject> inventoryRows = new List<GameObject>();
        private bool panelVisible;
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
            host.AddComponent<EquipmentPanel>();
        }

        private void Awake()
        {
            uiFont = Font.CreateDynamicFontFromOSFont("Arial", 18);
            if (uiFont == null)
            {
                uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            BuildUi();
            SetPanelVisible(false);
        }

        private void OnEnable()
        {
            EquipmentSystem.OnEquipmentChanged += HandleEquipmentChanged;
        }

        private void OnDisable()
        {
            EquipmentSystem.OnEquipmentChanged -= HandleEquipmentChanged;
        }

        private void Update()
        {
            if (Input.GetKeyDown(toggleKey))
            {
                if (DecorationInventoryPanel.IsAnyVisible() ||
                    (HouseDecorationSystem.Instance != null && HouseDecorationSystem.Instance.IsDecorationModeActive))
                {
                    return;
                }

                TogglePanel();
            }
        }

        private void HandleEquipmentChanged()
        {
            if (panelVisible)
            {
                RefreshSlots();
                RebuildInventoryList();
            }
        }

        private void TogglePanel()
        {
            SetPanelVisible(!panelVisible);
            if (panelVisible)
            {
                RefreshSlots();
                RebuildInventoryList();
            }
        }

        private void SetPanelVisible(bool visible)
        {
            panelVisible = visible;
            if (canvas != null)
            {
                canvas.gameObject.SetActive(visible);
            }
        }

        private void BuildUi()
        {
            EnsureEventSystemExists();

            GameObject host = new GameObject("EquipmentPanelUi");
            host.transform.SetParent(transform, false);
            canvas = host.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 20;
            host.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            host.AddComponent<GraphicRaycaster>();

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(host.transform, false);
            panel = panelGo.AddComponent<RectTransform>();
            panel.sizeDelta = panelSize;
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
            panel.anchoredPosition = Vector2.zero;
            var bg = panelGo.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.08f, 0.12f, 0.95f);

            CreateTitle(panel, "Equipment", new Vector2(0f, panelSize.y / 2f - 24f), 22, FontStyle.Bold);
            CreateCloseButton(panel);

            // Slots row (top of panel).
            float slotY = panelSize.y / 2f - 80f;
            weaponSlotButton = CreateSlotButton(panel, new Vector2(-140f, slotY), "Weapon", out weaponSlotLabel);
            weaponSlotButton.onClick.AddListener(() => UnequipSlot(EquipmentSlot.Weapon));

            armorSlotButton = CreateSlotButton(panel, new Vector2(140f, slotY), "Armor", out armorSlotLabel);
            armorSlotButton.onClick.AddListener(() => UnequipSlot(EquipmentSlot.Armor));

            CreateLabel(panel, "Click a slot above to unequip.", new Vector2(0f, slotY - 60f), 14, FontStyle.Italic);

            // Inventory list (lower half).
            CreateLabel(panel, "Equippable Inventory", new Vector2(0f, slotY - 100f), 16, FontStyle.Bold);

            GameObject scrollGo = new GameObject("Scroll");
            scrollGo.transform.SetParent(panel, false);
            var scrollRt = scrollGo.AddComponent<RectTransform>();
            scrollRt.anchorMin = new Vector2(0.5f, 0.5f);
            scrollRt.anchorMax = new Vector2(0.5f, 0.5f);
            scrollRt.pivot = new Vector2(0.5f, 0.5f);
            scrollRt.sizeDelta = new Vector2(panelSize.x - 60f, 250f);
            scrollRt.anchoredPosition = new Vector2(0f, slotY - 250f);
            var scrollBg = scrollGo.AddComponent<Image>();
            scrollBg.color = new Color(0f, 0f, 0f, 0.35f);
            var mask = scrollGo.AddComponent<RectMask2D>();

            GameObject contentGo = new GameObject("Content");
            contentGo.transform.SetParent(scrollGo.transform, false);
            inventoryScrollContent = contentGo.AddComponent<RectTransform>();
            inventoryScrollContent.anchorMin = new Vector2(0f, 1f);
            inventoryScrollContent.anchorMax = new Vector2(1f, 1f);
            inventoryScrollContent.pivot = new Vector2(0.5f, 1f);
            inventoryScrollContent.anchoredPosition = Vector2.zero;
            inventoryScrollContent.sizeDelta = new Vector2(0f, 0f);
            var vlg = contentGo.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(8, 8, 8, 8);
            vlg.spacing = 6f;
            vlg.childForceExpandHeight = false;
            vlg.childForceExpandWidth = true;
            var fitter = contentGo.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            statusText = CreateLabel(panel,
                "Press Q to close.",
                new Vector2(0f, -panelSize.y / 2f + 24f),
                14,
                FontStyle.Italic);
        }

        private void RefreshSlots()
        {
            EquipmentSystem eq = EquipmentSystem.Instance;
            string weapon = eq != null ? eq.EquippedWeaponId : null;
            string armor = eq != null ? eq.EquippedArmorId : null;

            if (weaponSlotLabel != null)
            {
                weaponSlotLabel.text = string.IsNullOrWhiteSpace(weapon)
                    ? "Weapon\n(empty)"
                    : $"Weapon\n{FormatItem(weapon)}";
            }

            if (armorSlotLabel != null)
            {
                armorSlotLabel.text = string.IsNullOrWhiteSpace(armor)
                    ? "Armor\n(empty)"
                    : $"Armor\n{FormatItem(armor)}";
            }
        }

        private void RebuildInventoryList()
        {
            ClearInventoryButtons();

            InventorySystem inv = InventorySystem.Instance;
            EquipmentSystem eq = EquipmentSystem.Instance;
            if (inv == null || eq == null || inventoryScrollContent == null)
            {
                if (statusText != null)
                {
                    statusText.text = "Equipment systems unavailable.";
                }
                return;
            }

            InventoryItemSnapshot[] snapshots = inv.CaptureInventoryForSave();
            int shown = 0;
            for (int i = 0; i < snapshots.Length; i++)
            {
                InventoryItemSnapshot s = snapshots[i];
                if (s == null || string.IsNullOrWhiteSpace(s.itemId) || s.quantity <= 0)
                {
                    continue;
                }

                if (!eq.IsEquippable(s.itemId))
                {
                    continue;
                }

                string itemId = s.itemId;
                eq.TryGetBonuses(itemId, out int atk, out int def);
                string bonusText = BuildBonusText(atk, def);
                string row = $"{FormatItem(itemId)}  ×{s.quantity}  [{bonusText}]";
                CreateInventoryRow(row, () => EquipItem(itemId));
                shown++;
            }

            if (statusText != null)
            {
                statusText.text = shown == 0
                    ? "No equippable items in inventory."
                    : "Press the Equip button on an item to equip it.";
            }
        }

        private void EquipItem(string itemId)
        {
            EquipmentSystem eq = EquipmentSystem.Instance;
            if (eq == null)
            {
                return;
            }

            bool ok = eq.Equip(itemId);
            if (!ok && statusText != null)
            {
                statusText.text = $"Could not equip {FormatItem(itemId)}.";
            }
        }

        private void UnequipSlot(EquipmentSlot slot)
        {
            EquipmentSystem eq = EquipmentSystem.Instance;
            if (eq == null)
            {
                return;
            }

            bool ok = eq.Unequip(slot);
            if (!ok && statusText != null)
            {
                statusText.text = $"{slot} slot is empty.";
            }
        }

        private void ClearInventoryButtons()
        {
            for (int i = 0; i < inventoryRows.Count; i++)
            {
                GameObject go = inventoryRows[i];
                if (go != null)
                {
                    Destroy(go);
                }
            }

            inventoryRows.Clear();
        }

        private void CreateInventoryRow(string text, UnityEngine.Events.UnityAction onClick)
        {
            const float equipButtonWidth = 96f;
            const float equipButtonRightPad = 8f;

            GameObject rowGo = new GameObject("InventoryRow");
            rowGo.transform.SetParent(inventoryScrollContent, false);
            var rt = rowGo.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0f, 38f);
            var img = rowGo.AddComponent<Image>();
            img.color = new Color(0.15f, 0.15f, 0.2f, 0.9f);

            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(rowGo.transform, false);
            var lrt = labelGo.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = new Vector2(10f, 4f);
            lrt.offsetMax = new Vector2(-(equipButtonWidth + equipButtonRightPad + 8f), -4f);
            var label = labelGo.AddComponent<Text>();
            label.font = uiFont;
            label.fontSize = 16;
            label.color = Color.white;
            label.alignment = TextAnchor.MiddleLeft;
            label.text = text;

            GameObject equipBtnGo = new GameObject("EquipButton");
            equipBtnGo.transform.SetParent(rowGo.transform, false);
            var ebrt = equipBtnGo.AddComponent<RectTransform>();
            ebrt.anchorMin = new Vector2(1f, 0.5f);
            ebrt.anchorMax = new Vector2(1f, 0.5f);
            ebrt.pivot = new Vector2(1f, 0.5f);
            ebrt.sizeDelta = new Vector2(equipButtonWidth, 28f);
            ebrt.anchoredPosition = new Vector2(-equipButtonRightPad, 0f);
            var ebImg = equipBtnGo.AddComponent<Image>();
            ebImg.color = new Color(0.25f, 0.55f, 0.3f, 1f);
            var ebBtn = equipBtnGo.AddComponent<Button>();
            ebBtn.targetGraphic = ebImg;
            ColorBlock colors = ebBtn.colors;
            colors.normalColor = new Color(0.25f, 0.55f, 0.3f, 1f);
            colors.highlightedColor = new Color(0.32f, 0.7f, 0.38f, 1f);
            colors.pressedColor = new Color(0.18f, 0.42f, 0.22f, 1f);
            ebBtn.colors = colors;
            ebBtn.onClick.AddListener(onClick);

            GameObject ebLabelGo = new GameObject("Label");
            ebLabelGo.transform.SetParent(equipBtnGo.transform, false);
            var ebLrt = ebLabelGo.AddComponent<RectTransform>();
            ebLrt.anchorMin = Vector2.zero;
            ebLrt.anchorMax = Vector2.one;
            ebLrt.offsetMin = Vector2.zero;
            ebLrt.offsetMax = Vector2.zero;
            var ebLabel = ebLabelGo.AddComponent<Text>();
            ebLabel.font = uiFont;
            ebLabel.fontSize = 14;
            ebLabel.fontStyle = FontStyle.Bold;
            ebLabel.color = Color.white;
            ebLabel.alignment = TextAnchor.MiddleCenter;
            ebLabel.text = "Equip";

            inventoryRows.Add(rowGo);
        }

        private void CreateCloseButton(RectTransform parent)
        {
            GameObject go = new GameObject("CloseButton");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.sizeDelta = new Vector2(36f, 36f);
            rt.anchoredPosition = new Vector2(-8f, -8f);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.55f, 0.12f, 0.12f, 1f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            ColorBlock colors = btn.colors;
            colors.normalColor = new Color(0.55f, 0.12f, 0.12f, 1f);
            colors.highlightedColor = new Color(0.75f, 0.2f, 0.2f, 1f);
            colors.pressedColor = new Color(0.4f, 0.08f, 0.08f, 1f);
            btn.colors = colors;
            btn.onClick.AddListener(() => SetPanelVisible(false));

            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(go.transform, false);
            var lrt = labelGo.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            var label = labelGo.AddComponent<Text>();
            label.font = uiFont;
            label.fontSize = 22;
            label.fontStyle = FontStyle.Bold;
            label.color = Color.white;
            label.alignment = TextAnchor.MiddleCenter;
            label.text = "X";
        }

        private Button CreateSlotButton(RectTransform parent, Vector2 pos, string title, out Text label)
        {
            GameObject go = new GameObject($"{title}Slot");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(220f, 80f);
            rt.anchoredPosition = pos;
            var img = go.AddComponent<Image>();
            img.color = new Color(0.2f, 0.2f, 0.28f, 1f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;

            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(go.transform, false);
            var lrt = labelGo.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = new Vector2(8f, 4f);
            lrt.offsetMax = new Vector2(-8f, -4f);
            label = labelGo.AddComponent<Text>();
            label.font = uiFont;
            label.fontSize = 16;
            label.color = Color.white;
            label.alignment = TextAnchor.MiddleCenter;
            label.text = $"{title}\n(empty)";
            return btn;
        }

        private Text CreateLabel(RectTransform parent, string text, Vector2 pos, int fontSize, FontStyle style)
        {
            GameObject go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(panelSize.x - 40f, 28f);
            rt.anchoredPosition = pos;
            var t = go.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = fontSize;
            t.fontStyle = style;
            t.color = Color.white;
            t.alignment = TextAnchor.MiddleCenter;
            t.text = text;
            return t;
        }

        private void CreateTitle(RectTransform parent, string text, Vector2 pos, int fontSize, FontStyle style)
        {
            CreateLabel(parent, text, pos, fontSize, style);
        }

        private static string FormatItem(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return string.Empty;
            }

            return ItemDatabase.GetItemDisplayName(itemId);
        }

        private static string BuildBonusText(int atk, int def)
        {
            if (atk > 0 && def > 0)
            {
                return $"ATK +{atk}, DEF +{def}";
            }

            if (atk > 0)
            {
                return $"ATK +{atk}";
            }

            if (def > 0)
            {
                return $"DEF +{def}";
            }

            return "no bonus";
        }

        private static void EnsureEventSystemExists()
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
