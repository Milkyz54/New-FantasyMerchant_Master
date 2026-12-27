using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Economy;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Runtime-only: attaches <see cref="WeaponCraftingInteraction"/> to "CraftingStation" whenever Main loads (station may be recreated).
    /// </summary>
    internal sealed class WeaponCraftingStationBinder : MonoBehaviour
    {
        private const int MaxAttachPolls = 80;

        private int _attachPolls;

        private void Awake()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryAttach();
            InvokeRepeating(nameof(PollAttach), 0.05f, 0.12f);
        }

        private void OnDestroy()
        {
            CancelInvoke(nameof(PollAttach));
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void Start()
        {
            TryAttach();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryAttach();
        }

        private void PollAttach()
        {
            if (_attachPolls >= MaxAttachPolls)
            {
                CancelInvoke(nameof(PollAttach));
                return;
            }

            _attachPolls++;
            TryAttach();
            GameObject station = GameObject.Find("CraftingStation");
            if (station != null && station.GetComponent<WeaponCraftingInteraction>() != null)
            {
                CancelInvoke(nameof(PollAttach));
            }
        }

        internal static void TryAttach()
        {
            GameObject station = GameObject.Find("CraftingStation");
            if (station == null)
            {
                return;
            }

            if (station.GetComponent<WeaponCraftingInteraction>() == null)
            {
                station.AddComponent<WeaponCraftingInteraction>();
            }
        }
    }

    /// <summary>
    /// Weapon recipes from FoodCraftRecipes.json (ids starting with W). Press H near the crafting station while in City.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class WeaponCraftingInteraction : MonoBehaviour
    {
        private const string CraftingStationName = "CraftingStation";
        private const string BinderObjectName = "__WeaponCraftingStationBinder";

        [SerializeField] private KeyCode interactKey = KeyCode.H;
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private ZoneType requiredZone = ZoneType.City;
        [SerializeField] private Vector2 panelSize = new Vector2(640f, 520f);

        private bool playerNearby;
        private MapZoneManager zoneManager;
        private Canvas canvas;
        private RectTransform panel;
        private RectTransform recipeScrollContent;
        private Text statusText;
        private readonly List<Button> recipeButtons = new List<Button>();
        private readonly List<Text> recipeLabels = new List<Text>();
        private bool panelVisible;
        private Font uiFont;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBinder()
        {
            if (GameObject.Find(BinderObjectName) != null)
            {
                WeaponCraftingStationBinder.TryAttach();
                return;
            }

            GameObject station = GameObject.Find(CraftingStationName);
            if (station != null && station.GetComponent<WeaponCraftingInteraction>() == null)
            {
                station.AddComponent<WeaponCraftingInteraction>();
            }

            GameObject binder = new GameObject(BinderObjectName);
            UnityEngine.Object.DontDestroyOnLoad(binder);
            if (binder.GetComponent<WeaponCraftingStationBinder>() == null)
            {
                binder.AddComponent<WeaponCraftingStationBinder>();
            }
        }

        private void Awake()
        {
            zoneManager = MapZoneManager.Instance;
            uiFont = Font.CreateDynamicFontFromOSFont("Arial", 18);
            if (uiFont == null)
            {
                uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            BuildUi();
            SetPanelVisible(false);
        }

        private void Update()
        {
            bool near = playerNearby || IsPlayerOverlappingStationCollider();
            if (!near || !ShortcutKeys.Down(interactKey))
            {
                return;
            }

            zoneManager ??= MapZoneManager.Instance;
            if (zoneManager != null && zoneManager.CurrentZone != requiredZone)
            {
                return;
            }

            FoodCraftRecipeSystem recipes = FoodCraftRecipeSystem.Instance;
            InventorySystem inv = InventorySystem.Instance;
            if (recipes == null || inv == null)
            {
                return;
            }

            TogglePanel();
        }

        private bool IsPlayerOverlappingStationCollider()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col == null)
            {
                return false;
            }

            Bounds b = col.bounds;
            Vector2 center = new Vector2(b.center.x, b.center.y);
            Vector2 size = new Vector2(b.size.x, b.size.y);
            Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D h = hits[i];
                if (h != null && h != col && h.CompareTag(playerTag))
                {
                    return true;
                }
            }

            return false;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other != null && other.CompareTag(playerTag))
            {
                playerNearby = true;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other != null && other.CompareTag(playerTag))
            {
                playerNearby = false;
            }
        }

        private void LeaveBench() => SetPanelVisible(false);

        private void TogglePanel()
        {
            SetPanelVisible(!panelVisible);
            if (panelVisible)
            {
                RebuildRecipeList();
                WindowReach.Keep(this, () => panelVisible, LeaveBench);
            }
        }

        private void BuildUi()
        {
            EnsureEventSystemExists();

            GameObject host = new GameObject("WeaponCraftingUi");
            host.transform.SetParent(transform, false);
            canvas = host.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 19;
            host.AddComponent<GraphicRaycaster>();

            RectTransform root = canvas.GetComponent<RectTransform>();
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.sizeDelta = Vector2.zero;

            panel = EnsureRect(root, "WeaponCraftPanel");
            Center(panel, Vector2.zero, panelSize);
            Image panelBg = EnsureImage(panel, new Color(0.06f, 0.08f, 0.1f, 0.94f));
            panelBg.raycastTarget = false;

            float halfH = panelSize.y * 0.5f;
            float innerW = panelSize.x - 36f;

            EnsureText(panel, "Header", "Weapon Crafting", new Vector2(0f, halfH - 26f), new Vector2(innerW, 40f), 24, FontStyle.Bold);

            float footerBlock = 92f;
            float scrollH = panelSize.y - 56f - footerBlock - 12f;
            RectTransform scrollRoot = EnsureRect(panel, "RecipeScroll");
            Center(scrollRoot, new Vector2(0f, (footerBlock - 56f) * 0.5f + 6f), new Vector2(innerW, scrollH));

            Image scrollBg = EnsureImage(scrollRoot, new Color(0f, 0f, 0f, 0.25f));
            scrollBg.raycastTarget = false;

            RectTransform viewport = EnsureRect(scrollRoot, "Viewport");
            StretchToParent(viewport);
            Image vpMaskGraphic = EnsureImage(viewport, new Color(0f, 0f, 0f, 0.02f));
            Mask vpMask = viewport.gameObject.AddComponent<Mask>();
            vpMask.showMaskGraphic = false;

            recipeScrollContent = EnsureRect(viewport, "Content");
            recipeScrollContent.anchorMin = new Vector2(0f, 1f);
            recipeScrollContent.anchorMax = new Vector2(1f, 1f);
            recipeScrollContent.pivot = new Vector2(0.5f, 1f);
            recipeScrollContent.anchoredPosition = Vector2.zero;
            recipeScrollContent.sizeDelta = new Vector2(0f, 0f);

            VerticalLayoutGroup contentVlg = recipeScrollContent.gameObject.AddComponent<VerticalLayoutGroup>();
            contentVlg.spacing = 8f;
            contentVlg.padding = new RectOffset(6, 10, 4, 8);
            contentVlg.childAlignment = TextAnchor.UpperCenter;
            contentVlg.childControlWidth = true;
            contentVlg.childForceExpandWidth = true;
            contentVlg.childControlHeight = true;
            contentVlg.childForceExpandHeight = false;

            ContentSizeFitter contentFitter = recipeScrollContent.gameObject.AddComponent<ContentSizeFitter>();
            contentFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            contentFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect scrollRect = scrollRoot.gameObject.AddComponent<ScrollRect>();
            scrollRect.viewport = viewport;
            scrollRect.content = recipeScrollContent;
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            scrollRect.scrollSensitivity = 24f;

            statusText = EnsureText(panel, "Status", string.Empty, new Vector2(0f, -halfH + 58f), new Vector2(innerW, 28f), 14, FontStyle.Normal);
            statusText.color = new Color(0.85f, 0.88f, 0.92f, 1f);
            statusText.raycastTarget = false;

            Button closeButton = EnsureButton(panel, "CloseButton", "Close", new Vector2(0f, -halfH + 22f), new Vector2(220f, 40f), new Color(0.72f, 0.22f, 0.22f, 0.95f));
            closeButton.onClick.AddListener(() => SetPanelVisible(false));

            DisableRaycastOnNonButtonImages(panel);
        }

        private void RebuildRecipeList()
        {
            FoodCraftRecipeSystem recipeSystem = FoodCraftRecipeSystem.Instance;
            if (recipeSystem == null || panel == null || recipeScrollContent == null)
            {
                return;
            }

            for (int i = recipeScrollContent.childCount - 1; i >= 0; i--)
            {
                Transform ch = recipeScrollContent.GetChild(i);
                if (ch != null && ch.name.StartsWith("WeaponRecipeRow_", StringComparison.Ordinal))
                {
                    Destroy(ch.gameObject);
                }
            }

            recipeButtons.Clear();
            recipeLabels.Clear();

            List<string> ids = recipeSystem.GetRecipeIds()
                .Where(IsWeaponRecipeId)
                .OrderBy(s => s, StringComparer.OrdinalIgnoreCase)
                .ToList();

            InventorySystem inv = InventorySystem.Instance;
            for (int i = 0; i < ids.Count; i++)
            {
                string recipeId = ids[i];
                if (!recipeSystem.TryGetRecipe(recipeId, out FoodCraftRecipeJson r) || r == null)
                {
                    continue;
                }

                bool can = inv != null && recipeSystem.CanCraft(recipeId, inv);
                Button craftBtn = CreateRecipeRow(recipeScrollContent, recipeId, r, can);
                recipeButtons.Add(craftBtn);
                recipeLabels.Add(null);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(recipeScrollContent);

            if (ids.Count == 0)
            {
                statusText.text = "No weapon recipes loaded.";
            }
            else
            {
                statusText.text = $"Press {interactKey} to toggle · {ids.Count} recipes";
            }
        }

        private Button CreateRecipeRow(RectTransform parent, string recipeId, FoodCraftRecipeJson r, bool canCraft)
        {
            GameObject rowGo = new GameObject("WeaponRecipeRow_" + recipeId, typeof(RectTransform));
            rowGo.transform.SetParent(parent, false);

            LayoutElement rowLayout = rowGo.AddComponent<LayoutElement>();
            rowLayout.preferredHeight = 76f;
            rowLayout.minHeight = 76f;

            Color rowBgColor = canCraft
                ? new Color(0.1f, 0.38f, 0.16f, 0.88f)
                : new Color(0.28f, 0.29f, 0.31f, 0.88f);
            Image rowBg = rowGo.AddComponent<Image>();
            rowBg.color = rowBgColor;
            rowBg.raycastTarget = false;

            HorizontalLayoutGroup rowH = rowGo.AddComponent<HorizontalLayoutGroup>();
            rowH.padding = new RectOffset(12, 12, 8, 8);
            rowH.spacing = 14f;
            rowH.childAlignment = TextAnchor.MiddleCenter;
            rowH.childControlWidth = true;
            rowH.childForceExpandWidth = true;
            rowH.childControlHeight = true;
            rowH.childForceExpandHeight = true;

            GameObject textCol = new GameObject("TextColumn", typeof(RectTransform));
            textCol.transform.SetParent(rowGo.transform, false);
            LayoutElement textColLe = textCol.AddComponent<LayoutElement>();
            textColLe.flexibleWidth = 1f;
            textColLe.minWidth = 120f;

            VerticalLayoutGroup textV = textCol.AddComponent<VerticalLayoutGroup>();
            textV.spacing = 4f;
            textV.childAlignment = TextAnchor.UpperLeft;
            textV.childControlWidth = true;
            textV.childForceExpandWidth = true;
            textV.childControlHeight = true;
            textV.childForceExpandHeight = false;

            GameObject titleGo = new GameObject("Title", typeof(RectTransform));
            titleGo.transform.SetParent(textCol.transform, false);
            LayoutElement titleLe = titleGo.AddComponent<LayoutElement>();
            titleLe.preferredHeight = 24f;
            titleLe.minHeight = 22f;
            Text titleText = titleGo.AddComponent<Text>();
            titleText.font = uiFont;
            titleText.fontSize = 17;
            titleText.fontStyle = FontStyle.Bold;
            titleText.color = Color.white;
            titleText.alignment = TextAnchor.MiddleLeft;
            titleText.horizontalOverflow = HorizontalWrapMode.Wrap;
            titleText.verticalOverflow = VerticalWrapMode.Truncate;
            titleText.text = BuildRecipeTitle(r);

            GameObject ingGo = new GameObject("Ingredients", typeof(RectTransform));
            ingGo.transform.SetParent(textCol.transform, false);
            LayoutElement ingLe = ingGo.AddComponent<LayoutElement>();
            ingLe.preferredHeight = 38f;
            ingLe.flexibleHeight = 1f;
            Text ingText = ingGo.AddComponent<Text>();
            ingText.font = uiFont;
            ingText.fontSize = 13;
            ingText.fontStyle = FontStyle.Normal;
            ingText.color = new Color(0.78f, 0.82f, 0.86f, 1f);
            ingText.alignment = TextAnchor.UpperLeft;
            ingText.horizontalOverflow = HorizontalWrapMode.Wrap;
            ingText.verticalOverflow = VerticalWrapMode.Truncate;
            ingText.text = BuildIngredientsLine(r);

            GameObject btnGo = new GameObject("CraftButton", typeof(RectTransform));
            btnGo.transform.SetParent(rowGo.transform, false);
            LayoutElement btnLe = btnGo.AddComponent<LayoutElement>();
            btnLe.preferredWidth = 92f;
            btnLe.preferredHeight = 36f;
            btnLe.minWidth = 88f;
            btnLe.minHeight = 34f;

            Color btnColor = canCraft
                ? new Color(0.18f, 0.62f, 0.26f, 0.98f)
                : new Color(0.4f, 0.41f, 0.44f, 0.85f);
            Image btnImg = btnGo.AddComponent<Image>();
            btnImg.color = btnColor;
            btnImg.raycastTarget = true;

            Button craftButton = btnGo.AddComponent<Button>();
            craftButton.interactable = canCraft;
            craftButton.onClick.RemoveAllListeners();
            string captureId = recipeId;
            craftButton.onClick.AddListener(() => OnCraftRowPressed(captureId));

            GameObject btnLabelGo = new GameObject("Text", typeof(RectTransform));
            btnLabelGo.transform.SetParent(btnGo.transform, false);
            StretchToParent(btnLabelGo.GetComponent<RectTransform>());
            Text btnLabel = btnLabelGo.AddComponent<Text>();
            btnLabel.font = uiFont;
            btnLabel.fontSize = 15;
            btnLabel.fontStyle = FontStyle.Bold;
            btnLabel.alignment = TextAnchor.MiddleCenter;
            btnLabel.color = Color.white;
            btnLabel.text = "Craft";
            btnLabel.raycastTarget = false;

            return craftButton;
        }

        private static string BuildRecipeTitle(FoodCraftRecipeJson r)
        {
            string outName = ItemDatabase.GetItemDisplayName(r.outputItemId);
            int qty = Mathf.Max(1, r.outputQty);
            return $"{outName} ×{qty}";
        }

        private static string BuildIngredientsLine(FoodCraftRecipeJson r)
        {
            if (r.inputs == null || r.inputs.Length == 0)
            {
                return string.Empty;
            }

            var parts = new List<string>(r.inputs.Length);
            for (int i = 0; i < r.inputs.Length; i++)
            {
                FoodCraftInputJson row = r.inputs[i];
                if (row == null || string.IsNullOrWhiteSpace(row.itemId))
                {
                    continue;
                }

                parts.Add($"{ItemDatabase.GetItemDisplayName(row.itemId)} ×{Mathf.Max(1, row.qty)}");
            }

            return string.Join("  ·  ", parts);
        }

        private static bool IsWeaponRecipeId(string recipeId)
        {
            if (string.IsNullOrWhiteSpace(recipeId))
            {
                return false;
            }

            string t = recipeId.Trim();
            return t.StartsWith("W", StringComparison.OrdinalIgnoreCase);
        }

        private void OnCraftRowPressed(string recipeId)
        {
            FoodCraftRecipeSystem recipeSystem = FoodCraftRecipeSystem.Instance;
            InventorySystem inv = InventorySystem.Instance;
            if (recipeSystem == null || inv == null)
            {
                return;
            }

            if (recipeSystem.TryCraft(recipeId, inv))
            {
                if (recipeSystem.TryGetRecipe(recipeId, out FoodCraftRecipeJson r) && r != null)
                {
                    statusText.text = $"Crafted {ItemDatabase.GetItemDisplayName(r.outputItemId)} x{Mathf.Max(1, r.outputQty)}";
                }
                else
                {
                    statusText.text = "Crafted.";
                }
            }
            else
            {
                statusText.text = "Cannot craft (missing ingredients?).";
            }

            RebuildRecipeList();
        }

        private void SetPanelVisible(bool visible)
        {
            panelVisible = visible;
            if (panel != null)
            {
                panel.gameObject.SetActive(visible);
            }
        }

        private static void EnsureEventSystemExists()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            GameObject existing = GameObject.Find("EventSystem");
            if (existing == null)
            {
                existing = new GameObject("EventSystem");
            }

            if (existing.GetComponent<EventSystem>() == null)
            {
                existing.AddComponent<EventSystem>();
            }

            if (existing.GetComponent<StandaloneInputModule>() == null)
            {
                existing.AddComponent<StandaloneInputModule>();
            }
        }

        private static void DisableRaycastOnNonButtonImages(RectTransform root)
        {
            Image[] images = root.GetComponentsInChildren<Image>(true);
            for (int i = 0; i < images.Length; i++)
            {
                Image image = images[i];
                if (image == null)
                {
                    continue;
                }

                image.raycastTarget = image.GetComponent<Button>() != null;
            }
        }

        private RectTransform EnsureRect(RectTransform parent, string name)
        {
            Transform existing = parent.Find(name);
            if (existing != null)
            {
                return existing as RectTransform;
            }

            GameObject child = new GameObject(name, typeof(RectTransform));
            child.transform.SetParent(parent, false);
            return child.GetComponent<RectTransform>();
        }

        private Image EnsureImage(RectTransform target, Color color)
        {
            Image image = target.GetComponent<Image>();
            if (image == null)
            {
                image = target.gameObject.AddComponent<Image>();
            }

            image.color = color;
            return image;
        }

        private Button EnsureButton(RectTransform parent, string name, string label, Vector2 anchoredPosition, Vector2 size, Color bgColor)
        {
            RectTransform rect = EnsureRect(parent, name);
            Center(rect, anchoredPosition, size);
            Image image = EnsureImage(rect, bgColor);
            image.raycastTarget = true;

            Button button = rect.GetComponent<Button>();
            if (button == null)
            {
                button = rect.gameObject.AddComponent<Button>();
            }

            button.onClick.RemoveAllListeners();
            EnsureText(rect, "Text", label, Vector2.zero, Vector2.zero, 15, FontStyle.Bold);
            return button;
        }

        private Text EnsureText(RectTransform parent, string name, string value, Vector2 anchoredPosition, Vector2 size, int fontSizePx, FontStyle style)
        {
            RectTransform rect = EnsureRect(parent, name);
            if (size == Vector2.zero)
            {
                Stretch(rect);
            }
            else
            {
                Center(rect, anchoredPosition, size);
            }

            Text text = rect.GetComponent<Text>();
            if (text == null)
            {
                text = rect.gameObject.AddComponent<Text>();
            }

            text.font = uiFont;
            text.fontSize = Mathf.Max(12, fontSizePx);
            text.fontStyle = style;
            text.alignment = TextAnchor.MiddleCenter;
            text.text = value;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
        }

        private static void StretchToParent(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
        }

        private static void Center(RectTransform rect, Vector2 anchoredPosition, Vector2 size)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
        }
    }
}
