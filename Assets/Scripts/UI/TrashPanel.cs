using System;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    [DisallowMultipleComponent]
    public class TrashPanel : MonoBehaviour
    {
        public static TrashPanel Instance { get; private set; }

        public bool IsPanelOpen => gameObject.activeInHierarchy;

        private const int OverlayCanvasSortingOrder = short.MaxValue - 16;

        private Canvas rootCanvas;
        private Transform listContent;
        private Button trashButton;
        private Button closeButton;
        private TextMeshProUGUI selectedLabel;
        private TextMeshProUGUI quantityLabel;
        private Button quantityMinusButton;
        private Button quantityPlusButton;
        private GameObject confirmRoot;
        private TextMeshProUGUI confirmText;
        private Button confirmYesButton;
        private Button confirmNoButton;

        private string selectedItemId = string.Empty;
        private int selectedOwnedQuantity;
        private int selectedQuantity;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (UnityEngine.Object.FindFirstObjectByType<TrashPanel>() != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(TrashPanel));
            host.AddComponent<TrashPanel>();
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
            BuildUi();
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Open()
        {
            gameObject.SetActive(true);
            confirmRoot.SetActive(false);
            RefreshList();
            UIManager.Instance?.ShowPrompt("Trash Can opened.");
        }

        public void Close()
        {
            gameObject.SetActive(false);
            UIManager.Instance?.ShowPrompt("Trash Can closed.");
        }

        internal bool DiscardSelection()
        {
            return TryDiscardFromInventory(selectedItemId, selectedQuantity);
        }

        public static bool TryDiscardFromInventory(string itemId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            {
                return false;
            }

            if (TrashPanelHeroBagBridge.UsesHeroBag())
            {
                return TrashPanelHeroBagBridge.TryDiscard(itemId, quantity);
            }

            InventorySystem inv = InventorySystem.Instance;
            if (inv == null)
            {
                inv = FindFirstObjectByType<InventorySystem>(FindObjectsInactive.Include);
            }

            if (inv == null)
            {
                return false;
            }

            return inv.RemoveItem(itemId.Trim(), quantity);
        }

        private void BuildUi()
        {
            rootCanvas = gameObject.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = OverlayCanvasSortingOrder;
            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            gameObject.AddComponent<GraphicRaycaster>();

            GameObject dim = CreateUiObject(gameObject.transform, "Dim");
            StretchRect(dim.GetComponent<RectTransform>());
            Image dimImg = dim.AddComponent<Image>();
            dimImg.color = new Color(0.1f, 0.1f, 0.1f, 0.55f);

            GameObject panel = CreateUiObject(gameObject.transform, "Panel");
            RectTransform prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.5f, 0.5f);
            prt.anchorMax = new Vector2(0.5f, 0.5f);
            prt.pivot = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = new Vector2(860f, 580f);
            Image panelBg = panel.AddComponent<Image>();
            panelBg.color = new Color(0.18f, 0.18f, 0.2f, 0.98f);

            CreateText(panel.transform, "Title", "Trash Can", 34, new Vector2(0f, 246f), new Vector2(780f, 48f), TextAlignmentOptions.Center);
            selectedLabel = CreateText(panel.transform, "Selected", "Selected: none", 22, new Vector2(0f, -200f), new Vector2(780f, 36f), TextAlignmentOptions.MidlineLeft);
            quantityLabel = CreateText(panel.transform, "QuantityLabel", "Qty: -", 20, new Vector2(0f, -238f), new Vector2(220f, 30f), TextAlignmentOptions.Center);
            quantityMinusButton = CreateButton(panel.transform, "QtyMinusButton", "-", new Vector2(-140f, -238f), new Vector2(56f, 32f), DecreaseSelectedQuantity);
            quantityPlusButton = CreateButton(panel.transform, "QtyPlusButton", "+", new Vector2(140f, -238f), new Vector2(56f, 32f), IncreaseSelectedQuantity);

            closeButton = CreateButton(panel.transform, "CloseButton", "Close", new Vector2(300f, -252f), new Vector2(200f, 46f), Close);
            trashButton = CreateButton(panel.transform, "TrashButton", "Trash", new Vector2(-300f, -252f), new Vector2(200f, 46f), ShowConfirmation);
            trashButton.interactable = false;

            GameObject scroll = CreateUiObject(panel.transform, "Scroll");
            RectTransform srt = scroll.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0f, 0f);
            srt.anchorMax = new Vector2(1f, 1f);
            srt.offsetMin = new Vector2(30f, 108f);
            srt.offsetMax = new Vector2(-30f, -80f);
            Image scrollBg = scroll.AddComponent<Image>();
            scrollBg.color = new Color(1f, 1f, 1f, 0.06f);
            ScrollRect sr = scroll.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;

            GameObject viewport = CreateUiObject(scroll.transform, "Viewport");
            StretchRect(viewport.GetComponent<RectTransform>());
            viewport.AddComponent<RectMask2D>();
            Image viewportBg = viewport.AddComponent<Image>();
            viewportBg.color = new Color(1f, 1f, 1f, 0.01f);

            GameObject content = CreateUiObject(viewport.transform, "Content");
            RectTransform crt = content.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0f, 1f);
            crt.anchorMax = new Vector2(1f, 1f);
            crt.pivot = new Vector2(0.5f, 1f);
            crt.sizeDelta = Vector2.zero;              // as wide as the list; it stood out on both sides and was cut off there
            VerticalLayoutGroup v = content.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(8, 8, 8, 8);
            v.spacing = 8f;
            v.childControlHeight = true;
            v.childControlWidth = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            listContent = content.transform;
            sr.viewport = viewport.GetComponent<RectTransform>();
            sr.content = crt;

            BuildConfirmationDialog(panel.transform);
        }

        private void BuildConfirmationDialog(Transform panel)
        {
            confirmRoot = CreateUiObject(panel, "ConfirmDialog");
            RectTransform rt = confirmRoot.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(560f, 240f);
            Image bg = confirmRoot.AddComponent<Image>();
            bg.color = new Color(0.13f, 0.13f, 0.15f, 0.98f);

            confirmText = CreateText(confirmRoot.transform, "ConfirmText", string.Empty, 26, new Vector2(0f, 45f), new Vector2(520f, 110f), TextAlignmentOptions.Center);
            confirmYesButton = CreateButton(confirmRoot.transform, "YesButton", "YES", new Vector2(-120f, -72f), new Vector2(180f, 44f), ConfirmDiscard);
            confirmNoButton = CreateButton(confirmRoot.transform, "NoButton", "NO", new Vector2(120f, -72f), new Vector2(180f, 44f), CancelDiscard);
            confirmRoot.SetActive(false);
        }

        private void RefreshList()
        {
            for (int i = listContent.childCount - 1; i >= 0; i--)
            {
                Destroy(listContent.GetChild(i).gameObject);
            }

            selectedItemId = string.Empty;
            selectedOwnedQuantity = 0;
            selectedQuantity = 0;
            UpdateSelectionUi();

            if (TrashPanelHeroBagBridge.UsesHeroBag())
            {
                TrashPanelHeroBagBridge.TrashBagRow[] rows = TrashPanelHeroBagBridge.CaptureAggregatedRows();
                if (rows == null || rows.Length == 0)
                {
                    CreateText(listContent, "Empty", "No items in hero bag (I).", 20, Vector2.zero, new Vector2(700f, 32f), TextAlignmentOptions.MidlineLeft);
                    return;
                }

                for (int i = 0; i < rows.Length; i++)
                {
                    TrashPanelHeroBagBridge.TrashBagRow row = rows[i];
                    if (string.IsNullOrWhiteSpace(row.ItemId) || row.Quantity <= 0)
                    {
                        continue;
                    }

                    CreateItemRow(row.ItemId, row.Quantity);
                }

                return;
            }

            InventorySystem inv = InventorySystem.Instance;
            if (inv == null)
            {
                CreateText(listContent, "NoInventory", "Inventory unavailable.", 20, Vector2.zero, new Vector2(700f, 32f), TextAlignmentOptions.MidlineLeft);
                return;
            }

            InventoryItemSnapshot[] snapshots = inv.CaptureInventoryForSave();
            if (snapshots == null || snapshots.Length == 0)
            {
                CreateText(listContent, "Empty", "No items in inventory.", 20, Vector2.zero, new Vector2(700f, 32f), TextAlignmentOptions.MidlineLeft);
                return;
            }

            Array.Sort(snapshots, (a, b) => string.Compare(
                ItemDatabase.GetItemDisplayName(a?.itemId),
                ItemDatabase.GetItemDisplayName(b?.itemId),
                StringComparison.OrdinalIgnoreCase));

            for (int i = 0; i < snapshots.Length; i++)
            {
                InventoryItemSnapshot s = snapshots[i];
                if (s == null || string.IsNullOrWhiteSpace(s.itemId) || s.quantity <= 0)
                {
                    continue;
                }

                CreateItemRow(s.itemId.Trim(), s.quantity);
            }
        }

        private void CreateItemRow(string itemId, int quantity)
        {
            GameObject row = CreateUiObject(listContent, "Row_" + itemId);
            Image rowBg = row.AddComponent<Image>();
            rowBg.color = new Color(1f, 1f, 1f, 0.08f);
            Button rowButton = row.AddComponent<Button>();
            rowButton.onClick.AddListener(() =>
            {
                selectedItemId = itemId;
                selectedOwnedQuantity = Mathf.Max(1, quantity);
                selectedQuantity = selectedOwnedQuantity;
                UpdateSelectionUi();
            });
            HorizontalLayoutGroup h = row.AddComponent<HorizontalLayoutGroup>();
            h.childAlignment = TextAnchor.MiddleLeft;
            h.spacing = 10f;
            h.padding = new RectOffset(8, 8, 6, 6);
            h.childControlHeight = true;
            h.childControlWidth = true;
            h.childForceExpandWidth = false;
            LayoutElement rowLe = row.AddComponent<LayoutElement>();
            rowLe.minHeight = 42f;

            Image picture = PixelUi.Icon(row.transform, "Picture", ShopPlaceholderSprites.GetOrCreate(itemId));
            LayoutElement pictureLe = picture.gameObject.AddComponent<LayoutElement>();
            pictureLe.preferredWidth = pictureLe.preferredHeight = 30f;

            GameObject labelGo = CreateUiObject(row.transform, "Label");
            LayoutElement labelLe = labelGo.AddComponent<LayoutElement>();
            labelLe.flexibleWidth = 1f;
            string displayName = ItemDatabase.GetItemDisplayName(itemId);
            CreateText(labelGo.transform, "Text", $"{displayName} x{quantity}", 22, Vector2.zero, new Vector2(560f, 34f), TextAlignmentOptions.MidlineLeft);

            GameObject hintGo = CreateUiObject(row.transform, "Hint");
            LayoutElement hintLe = hintGo.AddComponent<LayoutElement>();
            hintLe.preferredWidth = 120f;
            CreateText(hintGo.transform, "HintText", "Choose", 18, new Vector2(-14f, 0f), new Vector2(110f, 30f), TextAlignmentOptions.Center);
        }

        private void UpdateSelectionUi()
        {
            if (selectedLabel == null || trashButton == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(selectedItemId) || selectedQuantity <= 0)
            {
                selectedLabel.text = "Selected: none";
                quantityLabel.text = "Qty: -";
                trashButton.interactable = false;
                quantityMinusButton.interactable = false;
                quantityPlusButton.interactable = false;
                return;
            }

            selectedOwnedQuantity = Mathf.Max(selectedOwnedQuantity, 1);
            selectedQuantity = Mathf.Clamp(selectedQuantity, 1, selectedOwnedQuantity);
            selectedLabel.text = $"Selected: {ItemDatabase.GetItemDisplayName(selectedItemId)} x{selectedOwnedQuantity}";
            quantityLabel.text = $"Qty: {selectedQuantity}/{selectedOwnedQuantity}";
            trashButton.interactable = true;
            quantityMinusButton.interactable = selectedQuantity > 1;
            quantityPlusButton.interactable = selectedQuantity < selectedOwnedQuantity;
        }

        private void ShowConfirmation()
        {
            if (string.IsNullOrWhiteSpace(selectedItemId) || selectedQuantity <= 0)
            {
                return;
            }

            confirmText.text = $"Discard {ItemDatabase.GetItemDisplayName(selectedItemId)} x{selectedQuantity}?";
            confirmRoot.SetActive(true);
        }

        private void ConfirmDiscard()
        {
            bool ok = DiscardSelection();
            if (ok)
            {
                UIManager.Instance?.ShowPrompt($"Discarded {ItemDatabase.GetItemDisplayName(selectedItemId)} x{selectedQuantity}");
            }
            else
            {
                UIManager.Instance?.ShowPrompt("Discard failed.");
            }

            confirmRoot.SetActive(false);
            RefreshList();
        }

        private void CancelDiscard()
        {
            confirmRoot.SetActive(false);
        }

        private void DecreaseSelectedQuantity()
        {
            if (string.IsNullOrWhiteSpace(selectedItemId))
            {
                return;
            }

            selectedQuantity = Mathf.Max(1, selectedQuantity - 1);
            UpdateSelectionUi();
        }

        private void IncreaseSelectedQuantity()
        {
            if (string.IsNullOrWhiteSpace(selectedItemId))
            {
                return;
            }

            int max = Mathf.Max(1, selectedOwnedQuantity);
            selectedQuantity = Mathf.Min(max, selectedQuantity + 1);
            UpdateSelectionUi();
        }

        private static GameObject CreateUiObject(Transform parent, string name)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        private static void StretchRect(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static TextMeshProUGUI CreateText(Transform parent, string name, string text, float size, Vector2 anchoredPos, Vector2 dims, TextAlignmentOptions align)
        {
            GameObject go = CreateUiObject(parent, name);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = dims;
            rt.anchoredPosition = anchoredPos;
            TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
            t.text = text;
            t.fontSize = size;
            t.alignment = align;
            t.color = Color.white;
            t.raycastTarget = false;
            return t;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 anchoredPos, Vector2 dims, Action onClick)
        {
            GameObject go = CreateUiObject(parent, name);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = dims;
            rt.anchoredPosition = anchoredPos;
            Image bg = go.AddComponent<Image>();
            bg.color = new Color(0.4f, 0.2f, 0.2f, 1f);
            Button btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());

            TextMeshProUGUI labelTmp = CreateText(go.transform, "Label", label, 20, Vector2.zero, dims, TextAlignmentOptions.Center);
            labelTmp.raycastTarget = false;
            return btn;
        }
    }
}
