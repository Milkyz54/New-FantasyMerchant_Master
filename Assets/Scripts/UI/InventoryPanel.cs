using System;
using System.Collections.Generic;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Fishing;
using FantasyMerchant.Hero;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Runtime inventory overlay: toggle with <see cref="KeyCode.I"/>, list stacks with optional Place for building items.</summary>
    [DisallowMultipleComponent]
    public class InventoryPanel : MonoBehaviour
    {
        public static InventoryPanel Instance { get; private set; }

        private static readonly Color PastelPanel = new Color(0.94f, 0.97f, 1f, 1f);
        private static readonly Color PastelHeader = new Color(0.86f, 0.92f, 1f, 1f);
        private static readonly Color OutlineBrown = new Color(0.32f, 0.22f, 0.18f, 1f);
        private static readonly Color ActionTeal = new Color(0.45f, 0.82f, 0.78f, 1f);
        private static readonly Color HeaderAccent = new Color(0.85f, 0.91f, 1f, 1f);

        /// <summary>Match <see cref="NpcShopPanel"/> overlay tier.</summary>
        private const int OverlayCanvasSortingOrder = short.MaxValue - 15;

        private Canvas rootCanvas;
        private TextMeshProUGUI headerText;
        private Transform scrollContent;
        private TMP_FontAsset fontAsset;
        private bool panelOpen;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            ResolveFont();
            BuildUi();
            rootCanvas.enabled = false;
            panelOpen = false;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys)
            {
                return;
            }

            if (!ShortcutKeys.Down(KeyCode.I))
            {
                return;
            }

            HeroInventoryPanelOpenBridge.ToggleHeroBagPanel();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (UnityEngine.Object.FindFirstObjectByType<InventoryPanel>() != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(InventoryPanel));
            host.AddComponent<InventoryPanel>();
        }

        public bool IsPanelOpen => panelOpen;

        public void Open()
        {
            SetPanelOpen(true);
        }

        public void Toggle()
        {
            SetPanelOpen(!panelOpen);
        }

        public void Close()
        {
            SetPanelOpen(false);
        }

        private void SetPanelOpen(bool open)
        {
            panelOpen = open;
            rootCanvas.enabled = open;
            if (open)
            {
                RebuildRows();
            }
            else
            {
                ItemDetailPanelOpenBridge.Close();
            }
        }

        private void ResolveFont()
        {
            fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        }

        private static string ResolveDisplayNameEnglish(string itemId)
        {
            ItemDatabase.EnsureLoaded();
            if (ItemDatabase.TryGetItem(itemId, out ItemDbEntry e) && e != null)
            {
                if (!string.IsNullOrWhiteSpace(e.nameEn))
                {
                    return e.nameEn.Trim();
                }

                if (!string.IsNullOrWhiteSpace(e.id))
                {
                    return e.id.Trim();
                }
            }

            BuildingDataCatalog.EnsureLoaded();
            return BuildingDataCatalog.GetBuildingDisplayName(itemId);
        }

        /// <summary>Place when ItemDB marks <c>building</c> or id exists in BuildingDB (purchased building tokens).</summary>
        private static bool IsPlaceEligible(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            ItemDatabase.EnsureLoaded();
            if (ItemDatabase.TryGetItem(itemId, out ItemDbEntry e) && e != null
                && string.Equals(e.category, "building", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            BuildingDataCatalog.EnsureLoaded();
            return BuildingDataCatalog.TryGetBuilding(itemId, out _);
        }

        private void RebuildRows()
        {
            if (scrollContent == null)
            {
                return;
            }

            // Destroy() is deferred to end-of-frame; rebuilding in the same frame stacks old + new rows (overlapping UI).
            while (scrollContent.childCount > 0)
            {
                DestroyImmediate(scrollContent.GetChild(0).gameObject);
            }

            InventorySystem inv = InventorySystem.Instance;
            if (inv == null)
            {
                AddPlaceholderRow("(No inventory system)");
                return;
            }

            InventoryItemSnapshot[] snapshots = inv.CaptureInventoryForSave();
            var rows = new List<(string id, int qty, string sortKey)>(snapshots?.Length ?? 0);
            if (snapshots != null)
            {
                for (int i = 0; i < snapshots.Length; i++)
                {
                    InventoryItemSnapshot s = snapshots[i];
                    if (s == null || string.IsNullOrWhiteSpace(s.itemId) || s.quantity <= 0)
                    {
                        continue;
                    }

                    string id = s.itemId.Trim();
                    rows.Add((id, s.quantity, ResolveDisplayNameEnglish(id)));
                }
            }

            rows.Sort((a, b) => string.Compare(a.sortKey, b.sortKey, StringComparison.OrdinalIgnoreCase));

            if (rows.Count == 0)
            {
                AddPlaceholderRow("No items.");
                return;
            }

            for (int i = 0; i < rows.Count; i++)
            {
                (string id, int qty, _) = rows[i];
                AddItemRow(id, qty);
            }
        }

        private void AddPlaceholderRow(string message)
        {
            GameObject row = CreateChild(scrollContent.gameObject, "Placeholder", true);
            RectTransform rr = row.GetComponent<RectTransform>();
            rr.sizeDelta = new Vector2(0f, 40f);
            TextMeshProUGUI tmp = CreateTmp(row.transform, "Text", message, 26, TextAlignmentOptions.MidlineLeft);
            tmp.raycastTarget = false;
            LayoutElement le = row.AddComponent<LayoutElement>();
            le.minHeight = 40f;
        }

        private void AddItemRow(string itemId, int quantity)
        {
            string nameEn = ResolveDisplayNameEnglish(itemId);
            bool place = IsPlaceEligible(itemId);
            bool scatterFishFood = LakeFishFoodUseRules.IsFishFood(itemId);
            bool recoveryFood = HeroFoodInventoryUseBridge.IsRecoveryFoodItemId(itemId);

            GameObject row = CreateChild(scrollContent.gameObject, "Row_" + itemId, true);
            LayoutElement rowLe = row.AddComponent<LayoutElement>();
            rowLe.minHeight = 50f;
            rowLe.preferredHeight = 50f;

            HorizontalLayoutGroup h = row.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(12, 12, 6, 12);
            h.spacing = 12f;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childForceExpandHeight = true;
            h.childForceExpandWidth = false;
            h.childControlWidth = true;
            h.childControlHeight = true;

            GameObject textWrap = CreateChild(row, "TextWrap", true);
            LayoutElement wrapLe = textWrap.AddComponent<LayoutElement>();
            wrapLe.flexibleWidth = 1f;
            wrapLe.minHeight = 40f;

            GameObject lineGo = CreateChild(textWrap, "LineText", true);
            RectTransform lineRt = lineGo.GetComponent<RectTransform>();
            StretchFull(lineRt);
            TextMeshProUGUI lineTmp = lineGo.AddComponent<TextMeshProUGUI>();
            lineTmp.text = $"{nameEn} x{quantity}";
            lineTmp.fontSize = 24f;
            lineTmp.fontStyle = FontStyles.Bold;
            lineTmp.enableAutoSizing = false;
            lineTmp.enableWordWrapping = false;
            lineTmp.overflowMode = TextOverflowModes.Ellipsis;
            lineTmp.alignment = TextAlignmentOptions.MidlineLeft;
            lineTmp.raycastTarget = false;
            lineTmp.color = new Color(0.22f, 0.2f, 0.24f, 1f);
            if (fontAsset != null)
            {
                lineTmp.font = fontAsset;
                Material mi = new Material(lineTmp.fontSharedMaterial);
                lineTmp.fontSharedMaterial = mi;
                mi.SetFloat(TMPro.ShaderUtilities.ID_OutlineWidth, 0.16f);
                mi.SetColor(TMPro.ShaderUtilities.ID_OutlineColor, OutlineBrown);
            }

            if (recoveryFood)
            {
                string idForFood = itemId;
                HeroFoodInventoryUseBridge.AttachDoubleClickUse(lineGo, idForFood,
                    () =>
                    {
                        SetPanelOpen(false);
                        RebuildRows();
                    });
            }

            if (place || scatterFishFood || recoveryFood)
            {
                GameObject btnCol = CreateChild(row, "Actions", true);
                LayoutElement ble = btnCol.AddComponent<LayoutElement>();
                int actionCount = (place ? 1 : 0) + (scatterFishFood ? 1 : 0) + (recoveryFood ? 1 : 0);
                ble.preferredWidth = actionCount > 1 ? 220f : 120f;
                string idCaptured = itemId;

                if (place)
                {
                    Button placeBtn = CreateButton(btnCol.transform, "Place", "Place", 22, ActionTeal,
                        () => OnPlaceClicked(idCaptured));
                    LayoutElement ple = placeBtn.gameObject.AddComponent<LayoutElement>();
                    ple.preferredWidth = 110f;
                    ple.preferredHeight = 42f;
                }

                if (scatterFishFood)
                {
                    Button useBtn = CreateButton(btnCol.transform, "Use", "Use", 22, ActionTeal,
                        () => OnScatterFishFoodClicked(idCaptured));
                    LayoutElement ule = useBtn.gameObject.AddComponent<LayoutElement>();
                    ule.preferredWidth = 110f;
                    ule.preferredHeight = 42f;
                }

                if (recoveryFood)
                {
                    Button eatBtn = CreateButton(btnCol.transform, "Eat", "Eat", 22, ActionTeal,
                        () => OnEatRecoveryFoodClicked(idCaptured));
                    LayoutElement ele = eatBtn.gameObject.AddComponent<LayoutElement>();
                    ele.preferredWidth = 110f;
                    ele.preferredHeight = 42f;
                }
            }

            ItemDetailPanelClickBindBridge.BindLeftClick(row, itemId, quantity);
        }

        private void OnEatRecoveryFoodClicked(string itemId)
        {
            if (HeroFoodInventoryUseBridge.TryUseFromInventoryButton(itemId, RebuildRows))
            {
                RebuildRows();
            }
        }

        private void OnScatterFishFoodClicked(string itemId)
        {
            if (LakeFishFoodScatterBridge.TryScatterFromInventory(itemId))
            {
                SetPanelOpen(false);
                RebuildRows();
            }
        }

        private void OnPlaceClicked(string buildingId)
        {
            InventorySystem inv = InventorySystem.Instance;
            if (inv == null || inv.GetCount(buildingId) < 1)
            {
                Debug.LogWarning($"[InventoryPanel] OnPlaceClicked skip: inv null or no item \"{buildingId}\".");
                return;
            }

            BuildingPlacementMode.EnsureReady();
            BuildingPlacementMode mode = BuildingPlacementMode.Instance;
            if (mode == null)
            {
                Debug.LogError("[InventoryPanel] OnPlaceClicked: BuildingPlacementMode.Instance still null after EnsureReady.");
                return;
            }

            Debug.Log($"[InventoryPanel] OnPlaceClicked starting placement for \"{buildingId}\".");
            SetPanelOpen(false);
            mode.Begin(buildingId, reopenInventory =>
            {
                if (reopenInventory)
                {
                    SetPanelOpen(true);
                }
            });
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

            GameObject dim = CreateChild(gameObject, "Dim", true);
            RectTransform dimRt = dim.GetComponent<RectTransform>();
            StretchFull(dimRt);
            Image dimImg = dim.AddComponent<Image>();
            dimImg.color = new Color(0.12f, 0.14f, 0.2f, 0.42f);

            GameObject panel = CreateChild(gameObject, "Panel", true);
            RectTransform prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.32f, 0.5f);
            prt.anchorMax = new Vector2(0.32f, 0.5f);
            prt.pivot = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = new Vector2(880f, 620f);
            prt.anchoredPosition = Vector2.zero;
            Image panelBg = panel.AddComponent<Image>();
            panelBg.color = PastelPanel;
            Outline panelOutline = panel.AddComponent<Outline>();
            panelOutline.effectColor = OutlineBrown;
            panelOutline.effectDistance = new Vector2(5f, -5f);

            GameObject header = CreateChild(panel, "Header", true);
            RectTransform hr = header.GetComponent<RectTransform>();
            hr.anchorMin = new Vector2(0f, 1f);
            hr.anchorMax = new Vector2(1f, 1f);
            hr.pivot = new Vector2(0.5f, 1f);
            hr.sizeDelta = new Vector2(0f, 72f);
            hr.anchoredPosition = Vector2.zero;
            Image hBg = header.AddComponent<Image>();
            hBg.color = PastelHeader;
            LayoutElement hLe = header.AddComponent<LayoutElement>();
            hLe.minHeight = 72f;

            headerText = CreateTmp(header.transform, "Title", "Inventory  (I to close)", 28, TextAlignmentOptions.MidlineLeft);
            headerText.lineSpacing = -2f;
            headerText.raycastTarget = false;
            RectTransform htr = headerText.rectTransform;
            htr.anchorMin = new Vector2(0f, 0f);
            htr.anchorMax = new Vector2(0.78f, 1f);
            htr.offsetMin = new Vector2(20f, 6f);
            htr.offsetMax = new Vector2(-6f, -6f);

            Button closeBtn = CreateButton(header.transform, "CloseBtn", "X", 28, HeaderAccent, Close);
            RectTransform crt = closeBtn.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(1f, 0.5f);
            crt.anchorMax = new Vector2(1f, 0.5f);
            crt.pivot = new Vector2(1f, 0.5f);
            crt.sizeDelta = new Vector2(56f, 48f);
            crt.anchoredPosition = new Vector2(-14f, 0f);

            GameObject scrollGo = CreateChild(panel, "Scroll", true);
            RectTransform srt = scrollGo.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0f, 0f);
            srt.anchorMax = new Vector2(1f, 1f);
            srt.offsetMin = new Vector2(20f, 20f);
            srt.offsetMax = new Vector2(-20f, -84f);
            ScrollRect sr = scrollGo.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            Image scrollBg = scrollGo.AddComponent<Image>();
            scrollBg.color = new Color(1f, 1f, 1f, 0.28f);

            GameObject viewport = CreateChild(scrollGo, "Viewport", true);
            RectTransform vrt = viewport.GetComponent<RectTransform>();
            StretchFull(vrt);
            viewport.AddComponent<RectMask2D>();
            Image vimg = viewport.AddComponent<Image>();
            vimg.color = Color.white;
            sr.viewport = vrt;

            GameObject content = CreateChild(viewport, "Content", true);
            RectTransform crt2 = content.GetComponent<RectTransform>();
            crt2.anchorMin = new Vector2(0f, 1f);
            crt2.anchorMax = new Vector2(1f, 1f);
            crt2.pivot = new Vector2(0.5f, 1f);
            crt2.sizeDelta = new Vector2(0f, 0f);
            VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 8f;
            vlg.padding = new RectOffset(8, 8, 8, 8);
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlHeight = true;
            vlg.childControlWidth = true;
            vlg.childForceExpandWidth = true;
            ContentSizeFitter csf = content.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = crt2;
            scrollContent = content.transform;
        }

        private static GameObject CreateChild(GameObject parent, string name, bool hasRect)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            if (hasRect)
            {
                go.AddComponent<RectTransform>();
            }

            return go;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private TextMeshProUGUI CreateTmp(Transform parent, string name, string text, float fontSize, TextAlignmentOptions align)
        {
            GameObject go = CreateChild(parent.gameObject, name, true);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(100f, 36f);
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = align;
            tmp.fontStyle = FontStyles.Bold;
            tmp.enableAutoSizing = false;
            if (fontAsset != null)
            {
                tmp.font = fontAsset;
            }

            tmp.color = new Color(0.22f, 0.2f, 0.24f, 1f);
            Material matInstance = new Material(tmp.fontSharedMaterial);
            tmp.fontSharedMaterial = matInstance;
            matInstance.SetFloat(TMPro.ShaderUtilities.ID_OutlineWidth, 0.18f);
            matInstance.SetColor(TMPro.ShaderUtilities.ID_OutlineColor, OutlineBrown);
            return tmp;
        }

        private Button CreateButton(Transform parent, string name, string label, float fontSize, Color bg, Action onClick)
        {
            GameObject go = CreateChild(parent.gameObject, name, true);
            Image img = go.AddComponent<Image>();
            img.color = bg;
            Outline o = go.AddComponent<Outline>();
            o.effectColor = OutlineBrown;
            o.effectDistance = new Vector2(3f, -3f);
            Button btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            GameObject txtGo = CreateChild(go, "Label", true);
            RectTransform tr = txtGo.GetComponent<RectTransform>();
            StretchFull(tr);
            TextMeshProUGUI tmp = txtGo.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = fontSize;
            tmp.alignment = TextAlignmentOptions.Midline;
            tmp.fontStyle = FontStyles.Bold;
            if (fontAsset != null)
            {
                tmp.font = fontAsset;
            }

            tmp.color = OutlineBrown;
            tmp.raycastTarget = false;
            Material matInstance = new Material(tmp.fontSharedMaterial);
            tmp.fontSharedMaterial = matInstance;
            matInstance.SetFloat(TMPro.ShaderUtilities.ID_OutlineWidth, 0.16f);
            matInstance.SetColor(TMPro.ShaderUtilities.ID_OutlineColor, Color.white);
            return btn;
        }
    }
}
