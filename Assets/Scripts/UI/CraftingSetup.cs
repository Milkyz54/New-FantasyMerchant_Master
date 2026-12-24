using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    [DisallowMultipleComponent]
    public class CraftingSetup : MonoBehaviour
    {
        public static CraftingSetup Instance { get; private set; }

        [SerializeField] private Vector2 panelSize = new Vector2(560f, 420f);
        [SerializeField] private Color panelBackgroundColor = new Color(0f, 0f, 0f, 0.8f);
        [SerializeField] private Color craftEnabledColor = new Color(0f, 1f, 0f, 0.78f);
        [SerializeField] private Color craftDisabledColor = new Color(0.4f, 0.4f, 0.4f, 0.78f);
        [SerializeField] private Color closeButtonColor = new Color(1f, 0f, 0f, 0.78f);
        [SerializeField] private Color textColor = Color.white;
        [SerializeField] private Color buttonTextColor = Color.white;
        [SerializeField] private int fontSize = 20;
        [SerializeField] private int buttonFontSize = 16;
        [SerializeField] private Vector3 stationPosition = new Vector3(-3f, -3f, 0f);
        [SerializeField] private Vector2 stationSize = new Vector2(1.6f, 1.6f);
        [SerializeField] private Color stationColor = new Color(1f, 0.5f, 0f, 1f);

        private Canvas canvas;
        private RectTransform panel;
        private Text headerText;
        private Text statusText;
        private Button closeButton;
        private CraftingSystem craftingSystem;
        private readonly List<Button> recipeButtons = new List<Button>();
        private readonly List<Text> recipeLabels = new List<Text>();
        private bool panelVisible;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntimeSetup()
        {
            if (GameObject.Find(nameof(CraftingSetup)) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(CraftingSetup));
            host.AddComponent<CraftingSetup>();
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

            SceneManager.sceneLoaded += HandleMainSceneLoaded;

            EnsureEventSystemExists();
            EnsureCraftingSystem();
            BuildUi();
            EnsureCraftingStationInMain();
            SetPanelVisible(false);
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= HandleMainSceneLoaded;
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void HandleMainSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            EnsureCraftingStationInMain();
        }

        public void ToggleCraftPanel()
        {
            SetPanelVisible(!panelVisible);
            if (panelVisible)
            {
                RebuildRecipeRowsIfNeeded();
                RefreshRecipeButtons();
            }
        }

        public void KeepNear(Component bench)
        {
            WindowReach.Keep(bench, () => this && panelVisible, LeaveBench);
        }

        private void LeaveBench() => SetPanelVisible(false);

        private void BuildUi()
        {
            Font arial = Font.CreateDynamicFontFromOSFont("Arial", fontSize);
            if (arial == null)
            {
                arial = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 20;
            gameObject.AddComponent<GraphicRaycaster>();

            RectTransform root = canvas.GetComponent<RectTransform>();
            panel = EnsureRect(root, "CraftPanel");
            Center(panel, Vector2.zero, panelSize);
            Image panelBg = EnsureImage(panel, panelBackgroundColor);
            panelBg.raycastTarget = false;

            headerText = EnsureText(panel, "Header", "Crafting / Processing", new Vector2(0f, panelSize.y * 0.5f - 28f), new Vector2(panelSize.x - 30f, 34f), arial, fontSize, textColor);

            RectTransform listRoot = EnsureRect(panel, "RecipeList");
            Center(listRoot, new Vector2(0f, 20f), new Vector2(panelSize.x - 30f, panelSize.y - 130f));
            EnsureImage(listRoot, new Color(0f, 0f, 0f, 0f)).raycastTarget = false;

            CreateRecipeRows(listRoot, arial);

            closeButton = EnsureButton(panel, "CloseButton", "Close", new Vector2(0f, -panelSize.y * 0.5f + 28f), new Vector2(220f, 40f), closeButtonColor, arial);
            if (closeButton != null)
            {
                closeButton.onClick.RemoveAllListeners();
                closeButton.onClick.AddListener(() => SetPanelVisible(false));
                closeButton.interactable = true;
            }

            statusText = EnsureText(panel, "Status", string.Empty, new Vector2(0f, -panelSize.y * 0.5f + 66f), new Vector2(panelSize.x - 40f, 28f), arial, buttonFontSize, textColor);
            statusText.raycastTarget = false;

            DisableRaycastOnNonButtonImages(panel);
        }

        private void CreateRecipeRows(RectTransform listRoot, Font font)
        {
            recipeButtons.Clear();
            recipeLabels.Clear();

            IReadOnlyList<CraftingSystem.CraftRecipe> recipes = craftingSystem != null ? craftingSystem.GetRecipes() : null;
            if (recipes == null)
            {
                Debug.Log("Recipe list is empty. Check CSV load.");
                return;
            }
            Debug.Log("Recipe count: " + recipes.Count);
            if (recipes.Count == 0)
            {
                Debug.Log("Recipe list is empty. Check CSV load.");
                return;
            }

            float rowHeight = 52f;
            float startY = ((recipes.Count - 1) * rowHeight) * 0.5f;
            float rowWidth = panelSize.x - 50f;
            for (int i = 0; i < recipes.Count; i++)
            {
                CraftingSystem.CraftRecipe recipe = recipes[i];
                Vector2 pos = new Vector2(0f, startY - i * rowHeight);
                Button recipeButton = EnsureButton(listRoot, "RecipeButton_" + recipe.recipeId, string.Empty, pos, new Vector2(rowWidth, 44f), craftDisabledColor, font);
                if (recipeButton == null)
                {
                    continue;
                }

                int capture = i;
                recipeButton.onClick.RemoveAllListeners();
                recipeButton.onClick.AddListener(() => OnCraftPressed(capture));
                recipeButton.interactable = true;
                recipeButton.gameObject.SetActive(true);
                Text label = recipeButton.GetComponentInChildren<Text>();
                if (label != null)
                {
                    label.color = buttonTextColor;
                    label.fontStyle = FontStyle.Bold;
                }

                recipeButtons.Add(recipeButton);
                recipeLabels.Add(label);
            }
        }

        private void OnCraftPressed(int index)
        {
            IReadOnlyList<CraftingSystem.CraftRecipe> recipes = craftingSystem != null ? craftingSystem.GetRecipes() : null;
            if (recipes == null || index < 0 || index >= recipes.Count)
            {
                return;
            }

            CraftingSystem.CraftRecipe recipe = recipes[index];
            bool crafted = craftingSystem.ExecuteCraft(recipe.recipeId);
            statusText.text = crafted
                ? $"Crafted {ItemDatabase.GetItemDisplayName(recipe.outputItem)} x{recipe.outputQty}"
                : $"Missing {ItemDatabase.GetItemDisplayName(recipe.inputItem)} x{recipe.inputQty}";
            RefreshRecipeButtons();
        }

        private void RefreshRecipeButtons()
        {
            EnsureCraftingSystem();
            IReadOnlyList<CraftingSystem.CraftRecipe> recipes = craftingSystem != null ? craftingSystem.GetRecipes() : null;
            if (recipes == null)
            {
                Debug.Log("Recipe list is empty. Check CSV load.");
                return;
            }
            Debug.Log("Recipe count: " + recipes.Count);
            if (recipes.Count == 0)
            {
                Debug.Log("Recipe list is empty. Check CSV load.");
                return;
            }

            for (int i = 0; i < recipes.Count && i < recipeButtons.Count; i++)
            {
                CraftingSystem.CraftRecipe recipe = recipes[i];
                bool canCraft = craftingSystem.CheckCanCraft(recipe.recipeId);
                Button button = recipeButtons[i];
                if (button == null)
                {
                    continue;
                }

                button.interactable = canCraft;
                button.gameObject.SetActive(true);
                Image bg = button.GetComponent<Image>();
                if (bg != null)
                {
                    bg.color = canCraft ? craftEnabledColor : craftDisabledColor;
                    bg.raycastTarget = true;
                }

                Text label = i < recipeLabels.Count ? recipeLabels[i] : null;
                if (label != null)
                {
                    label.text =
                        $"{recipe.recipeId}: {ItemDatabase.GetItemDisplayName(recipe.inputItem)} x{recipe.inputQty} -> {ItemDatabase.GetItemDisplayName(recipe.outputItem)} x{recipe.outputQty}";
                    label.color = buttonTextColor;
                    label.fontStyle = FontStyle.Bold;
                }
            }
        }

        private void RebuildRecipeRowsIfNeeded()
        {
            if (panel == null)
            {
                return;
            }

            RectTransform listRoot = panel.Find("RecipeList") as RectTransform;
            if (listRoot == null)
            {
                return;
            }

            EnsureCraftingSystem();
            IReadOnlyList<CraftingSystem.CraftRecipe> recipes = craftingSystem != null ? craftingSystem.GetRecipes() : null;
            if (recipes == null)
            {
                return;
            }

            if (recipeButtons.Count == recipes.Count && recipes.Count > 0)
            {
                return;
            }

            for (int i = listRoot.childCount - 1; i >= 0; i--)
            {
                Transform child = listRoot.GetChild(i);
                if (child != null && child.name.StartsWith("RecipeButton_"))
                {
                    Destroy(child.gameObject);
                }
            }

            recipeButtons.Clear();
            recipeLabels.Clear();

            Font arial = Font.CreateDynamicFontFromOSFont("Arial", fontSize);
            if (arial == null)
            {
                arial = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            CreateRecipeRows(listRoot, arial);
        }

        private void EnsureCraftingStationInMain()
        {
            Scene main = SceneManager.GetSceneByName(CityNavContext.MainSceneName);
            if (!main.IsValid() || !main.isLoaded)
            {
                return;
            }

            GameObject[] roots = main.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                GameObject r = roots[i];
                if (r != null && string.Equals(r.name, "CraftingStation", System.StringComparison.Ordinal))
                {
                    return;
                }
            }

            GameObject station = new GameObject("CraftingStation");
            SceneManager.MoveGameObjectToScene(station, main);
            station.transform.position = stationPosition;

            SpriteRenderer renderer = station.AddComponent<SpriteRenderer>();
            renderer.color = stationColor;
            renderer.sortingOrder = 9;
            renderer.sprite = GenerateSquareSprite();

            BoxCollider2D collider = station.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = stationSize;

            ZoneTrigger zoneTrigger = station.AddComponent<ZoneTrigger>();
            zoneTrigger.Configure(ZoneType.City, MapZoneManager.Instance);

            CraftingStationInteraction interaction = station.AddComponent<CraftingStationInteraction>();
            interaction.enabled = true;
        }

        private static Sprite GenerateSquareSprite()
        {
            Texture2D tex = Texture2D.whiteTexture;
            Rect rect = new Rect(0f, 0f, tex.width, tex.height);
            return Sprite.Create(tex, rect, new Vector2(0.5f, 0.5f), 100f);
        }

        private void SetPanelVisible(bool visible)
        {
            panelVisible = visible;
            if (panel != null)
            {
                panel.gameObject.SetActive(visible);
            }
        }

        private void EnsureCraftingSystem()
        {
            craftingSystem = CraftingSystem.Instance;
            if (craftingSystem != null)
            {
                return;
            }

            GameObject go = GameObject.Find(nameof(CraftingSystem));
            if (go != null)
            {
                craftingSystem = go.GetComponent<CraftingSystem>();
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

        private static RectTransform EnsureRect(RectTransform parent, string name)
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

        private static Image EnsureImage(RectTransform target, Color color)
        {
            Image image = target.GetComponent<Image>();
            if (image == null)
            {
                image = target.gameObject.AddComponent<Image>();
            }

            image.color = color;
            return image;
        }

        private Button EnsureButton(RectTransform parent, string name, string label, Vector2 anchoredPosition, Vector2 size, Color bgColor, Font font)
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

            button.interactable = true;
            EnsureText(rect, "Text", label, Vector2.zero, Vector2.zero, font, buttonFontSize, buttonTextColor);
            return button;
        }

        private Text EnsureText(RectTransform parent, string name, string value, Vector2 anchoredPosition, Vector2 size, Font font, int sizePx, Color color)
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

            text.font = font;
            text.fontSize = Mathf.Max(12, sizePx);
            text.alignment = TextAnchor.MiddleCenter;
            text.text = value;
            text.color = color;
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
