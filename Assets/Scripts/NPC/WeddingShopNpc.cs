using System.Collections.Generic;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.NPC
{
    /// <summary>
    /// In-world Wedding Shop NPC. Bootstraps a visible GameObject in the scene
    /// (small pink square + sprite) at <see cref="worldSpawnPosition"/>. The
    /// player walks up to it and presses <c>E</c> to open a shop panel that
    /// sells four wedding-themed items (Bridal Dress, Groom Suit, Wedding Ring,
    /// Flowers) and accepts sell-backs.
    ///
    /// Same Buy / Sell / X-close / ESC-close mechanics as the previous hotkey
    /// version — only the entry point moved from a global key to NPC proximity.
    /// Purchases deposit into the active hero bag (I) via
    /// <see cref="HeroInventoryNpcShopGrantBridge"/> so items are visible to the
    /// player (§HS6c unified bag); sells pull from the same hero bag.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WeddingShopNpc : MonoBehaviour
    {
        private const string HostObjectName = "WeddingShopNpc_World";

        [System.Serializable]
        private struct ShopEntry
        {
            public string itemId;
            public string displayName;
            public int buyPrice;
            public int sellPrice;
        }

        private static readonly ShopEntry[] Catalog = new ShopEntry[]
        {
            new ShopEntry { itemId = "BridalDress", displayName = "Bridal Wedding Dress", buyPrice = 20000, sellPrice = 10000 },
            new ShopEntry { itemId = "GroomSuit",   displayName = "Groom Wedding Suit",   buyPrice = 20000, sellPrice = 10000 },
            new ShopEntry { itemId = "WeddingRing", displayName = "Wedding Ring",         buyPrice = 50000, sellPrice = 20000 },
            new ShopEntry { itemId = "Flowers",     displayName = "Wedding Flowers",      buyPrice = 10000, sellPrice = 5000  },
        };

        [Header("NPC World Settings")]
        [SerializeField] private Vector3 worldSpawnPosition = new Vector3(5f, 0f, 0f);
        [SerializeField] private Vector2 spriteSize = new Vector2(1f, 1f);
        [SerializeField] private Color npcColor = new Color(1f, 0.45f, 0.75f, 1f); // wedding pink
        [SerializeField] private float interactionRange = 2.5f;
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField] private string npcName = "Wedding Shop";

        [Header("UI Settings")]
        [SerializeField] private Vector2 panelSize = new Vector2(680f, 440f);

        private Transform playerTransform;
        private bool playerNearby;
        private bool panelVisible;

        /// <summary>True while the shop panel is open — used to suppress the world "[E] Open shop" hint.</summary>
        public bool IsShopOpen => panelVisible;

        /// <summary>True while the player stands close enough for the key, so the hint shows exactly where the key works.</summary>
        public bool IsPlayerNearby => playerNearby;

        // UI references
        private Canvas canvas;
        private Text statusText;
        private Text resultText;
        private Text floatingPromptText;
        private Font uiFont;

        // Per-row UI handles so we can refresh "owned" counts and Sell-button enabled state.
        private readonly List<Text> ownedTexts = new List<Text>();
        private readonly List<Button> sellButtons = new List<Button>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (UnityEngine.Object.FindFirstObjectByType<WeddingShopNpc>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<WeddingShopNpc>();
        }

        private void Awake()
        {
            // Move to world spawn position first.
            transform.position = worldSpawnPosition;

            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null)
            {
                uiFont = Font.CreateDynamicFontFromOSFont("Arial", 18);
            }

            BuildWorldVisual();
            BuildUi();
            SetPanelVisible(false);
            TryResolvePlayer();
        }

        private void Update()
        {
            // Lazy player resolve — PlayerStats may be created after AfterSceneLoad.
            if (playerTransform == null)
            {
                TryResolvePlayer();
            }

            bool nearby = false;
            if (playerTransform != null)
            {
                float dist = Vector3.Distance(transform.position, playerTransform.position);
                nearby = dist <= interactionRange;
            }
            if (nearby != playerNearby)
            {
                playerNearby = nearby;
                if (playerNearby)
                {
                    // Like the other shops: the way out answers to E too, and one press must do one thing.
                    InteractionManager.Instance?.RegisterCandidate(this, transform, () => playerNearby, OpenShop, priority: 48);
                }
                else
                {
                    InteractionManager.Instance?.UnregisterCandidate(this);
                }
            }

            UpdateFloatingPrompt();

            if (panelVisible)
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    SetPanelVisible(false);
                }

                // Walking away while open auto-closes — feels natural for shop NPCs.
                if (!playerNearby)
                {
                    SetPanelVisible(false);
                }
            }
        }

        private void OnDisable()
        {
            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private void OpenShop()
        {
            if (panelVisible)
            {
                return;
            }

            SetPanelVisible(true);
            RefreshAll();
        }

        // ===== World visual =====

        private void BuildWorldVisual()
        {
            // SpriteRenderer with a solid-color procedural sprite (no asset dependency).
            SpriteRenderer sr = gameObject.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                sr = gameObject.AddComponent<SpriteRenderer>();
            }
            sr.sprite = CreateSolidSprite(npcColor);
            sr.sortingOrder = 5;
            transform.localScale = new Vector3(spriteSize.x, spriteSize.y, 1f);

            // Floating name label above the NPC.
            // World-space canvas needs ample "canvas units" (treat them like pixels)
            // and a small localScale to map to ~3×0.6 world units that read clearly
            // when zoomed to typical 2D camera distances.
            GameObject labelGo = new GameObject("NameLabel");
            labelGo.transform.SetParent(transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 0.85f, 0f);
            labelGo.transform.localScale = new Vector3(0.01f, 0.01f, 1f);

            Canvas worldCanvas = labelGo.AddComponent<Canvas>();
            worldCanvas.renderMode = RenderMode.WorldSpace;
            worldCanvas.sortingOrder = 10;

            RectTransform canvasRt = labelGo.GetComponent<RectTransform>();
            canvasRt.sizeDelta = new Vector2(400f, 80f);
            canvasRt.pivot = new Vector2(0.5f, 0.5f);

            GameObject promptGo = new GameObject("Prompt");
            promptGo.transform.SetParent(labelGo.transform, false);
            RectTransform promptRt = promptGo.AddComponent<RectTransform>();
            promptRt.anchorMin = Vector2.zero;
            promptRt.anchorMax = Vector2.one;
            promptRt.offsetMin = Vector2.zero;
            promptRt.offsetMax = Vector2.zero;
            promptRt.localScale = Vector3.one;
            floatingPromptText = promptGo.AddComponent<Text>();
            floatingPromptText.font = uiFont;
            floatingPromptText.fontSize = 48;
            floatingPromptText.fontStyle = FontStyle.Bold;
            floatingPromptText.alignment = TextAnchor.MiddleCenter;
            floatingPromptText.color = Color.white;
            floatingPromptText.horizontalOverflow = HorizontalWrapMode.Overflow;
            floatingPromptText.verticalOverflow = VerticalWrapMode.Overflow;
            floatingPromptText.text = npcName;
        }

        private void UpdateFloatingPrompt()
        {
            if (floatingPromptText == null)
            {
                return;
            }

            if (playerNearby)
            {
                floatingPromptText.text = npcName + "  (Press " + interactKey + ")";
                floatingPromptText.color = new Color(1f, 0.95f, 0.6f, 1f);
            }
            else
            {
                floatingPromptText.text = npcName;
                floatingPromptText.color = new Color(0.9f, 0.9f, 0.95f, 1f);
            }
        }

        private static Sprite CreateSolidSprite(Color color)
        {
            // 32×32 solid color texture — cheap, no asset dependency.
            const int size = 32;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color32 c = color;
            Color32[] pixels = new Color32[size * size];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = c;
            }
            tex.SetPixels32(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private void TryResolvePlayer()
        {
            if (PlayerStats.Instance != null)
            {
                playerTransform = PlayerStats.Instance.transform;
                return;
            }

            PlayerStats stats = UnityEngine.Object.FindFirstObjectByType<PlayerStats>();
            if (stats != null)
            {
                playerTransform = stats.transform;
            }
        }

        // ===== Shop logic (identical contract to previous hotkey version) =====

        private void SetPanelVisible(bool v)
        {
            panelVisible = v;
            if (v)
            {
                NpcShopWanderPauseBridge.OnShopOpened(transform);
            }
            else
            {
                NpcShopWanderPauseBridge.OnShopClosed();
            }

            if (canvas != null)
            {
                canvas.gameObject.SetActive(v);
            }
        }

        private void RefreshAll()
        {
            RefreshStatus();
            RefreshRows();
            if (resultText != null)
            {
                resultText.text = string.Empty;
            }
        }

        private void RefreshStatus()
        {
            if (statusText == null)
            {
                return;
            }
            int gold = LedgerSystem.Instance != null ? LedgerSystem.Instance.Gold : 0;
            statusText.text = "Your gold: " + gold + "g";
        }

        private void RefreshRows()
        {
            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            for (int i = 0; i < Catalog.Length && i < ownedTexts.Count; i++)
            {
                int owned = heroInv != null ? heroInv.CountItem(heroId, Catalog[i].itemId) : 0;
                if (ownedTexts[i] != null)
                {
                    ownedTexts[i].text = "owned: " + owned;
                }
                if (i < sellButtons.Count && sellButtons[i] != null)
                {
                    sellButtons[i].interactable = owned > 0;
                }
            }
        }

        private void TryBuy(int index)
        {
            if (index < 0 || index >= Catalog.Length)
            {
                return;
            }
            ShopEntry e = Catalog[index];
            LedgerSystem ledger = LedgerSystem.Instance;
            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (ledger == null || heroInv == null)
            {
                ShowResult("Systems unavailable.");
                return;
            }
            if (ledger.Gold < e.buyPrice)
            {
                ShowResult("Not enough gold for " + e.displayName + " (need " + e.buyPrice + "g, have " + ledger.Gold + "g).");
                return;
            }
            if (!ledger.TryRecordExpense("WeddingShop_Buy_" + e.itemId, e.buyPrice))
            {
                ShowResult("Ledger rejected the expense.");
                return;
            }
            if (!HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(e.itemId, 1))
            {
                // Grant failed (bag full / invalid id) — refund so gold is never lost.
                ledger.RecordIncome("WeddingShop_BuyRefund_" + e.itemId, e.buyPrice);
                ShowResult("Hero bag (I) is full — purchase refunded.");
                return;
            }
            HeroInventorySaveBridge.CaptureAndSave();
            ShowResult("Bought " + e.displayName + " x1 (-" + e.buyPrice + "g).");
            RefreshAll();
            Debug.Log("[WeddingShop] BUY " + e.itemId + " x1 for " + e.buyPrice + "g (hero bag).");
        }

        private void TrySell(int index)
        {
            if (index < 0 || index >= Catalog.Length)
            {
                return;
            }
            ShopEntry e = Catalog[index];
            LedgerSystem ledger = LedgerSystem.Instance;
            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (ledger == null || heroInv == null)
            {
                ShowResult("Systems unavailable.");
                return;
            }
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            if (heroInv.CountItem(heroId, e.itemId) <= 0)
            {
                ShowResult("You don't have any " + e.displayName + " to sell.");
                return;
            }
            if (!heroInv.TryRemoveItem(heroId, e.itemId, 1))
            {
                ShowResult("Could not remove item from inventory.");
                return;
            }
            HeroInventorySaveBridge.CaptureAndSave();
            ledger.RecordIncome("WeddingShop_Sell_" + e.itemId, e.sellPrice);
            ShowResult("Sold " + e.displayName + " x1 (+" + e.sellPrice + "g).");
            RefreshAll();
            Debug.Log("[WeddingShop] SELL " + e.itemId + " x1 for " + e.sellPrice + "g (hero bag).");
        }

        private void ShowResult(string msg)
        {
            if (resultText != null)
            {
                resultText.text = msg ?? string.Empty;
            }
            else if (!string.IsNullOrEmpty(msg))
            {
                Debug.Log("[WeddingShop] " + msg);
            }
        }

        // ===== UI panel build =====

        private void BuildUi()
        {
            EnsureEventSystem();

            GameObject canvasGo = new GameObject("WeddingShopNpcCanvas");
            canvasGo.transform.SetParent(transform, false);
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 32;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject backdrop = new GameObject("Backdrop");
            backdrop.transform.SetParent(canvasGo.transform, false);
            RectTransform backdropRt = backdrop.AddComponent<RectTransform>();
            backdropRt.anchorMin = Vector2.zero;
            backdropRt.anchorMax = Vector2.one;
            backdropRt.offsetMin = Vector2.zero;
            backdropRt.offsetMax = Vector2.zero;
            Image backdropImg = backdrop.AddComponent<Image>();
            backdropImg.color = new Color(0f, 0f, 0f, 0.55f);

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            RectTransform panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.sizeDelta = panelSize;
            panelRt.anchorMin = panelRt.anchorMax = panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.anchoredPosition = Vector2.zero;
            Image bg = panelGo.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.08f, 0.12f, 0.97f);

            CreateLabel(panelGo.transform, npcName,
                new Vector2(0f, panelSize.y / 2f - 28f), 22, FontStyle.Bold, Color.white);
            CreateLabel(panelGo.transform, "(E to open / ESC to close)",
                new Vector2(0f, panelSize.y / 2f - 54f), 12, FontStyle.Italic,
                new Color(0.85f, 0.85f, 0.95f, 1f));

            statusText = CreateLabel(panelGo.transform, "Your gold: ?",
                new Vector2(0f, panelSize.y / 2f - 82f), 14, FontStyle.Normal,
                new Color(1f, 0.85f, 0.4f, 1f));

            CreateCloseButton(panelGo.transform);

            BuildItemList(panelGo.transform);

            resultText = CreateLabel(panelGo.transform, string.Empty,
                new Vector2(0f, -panelSize.y / 2f + 30f), 14, FontStyle.Normal,
                new Color(0.9f, 0.95f, 0.8f, 1f));
        }

        private void BuildItemList(Transform parent)
        {
            ownedTexts.Clear();
            sellButtons.Clear();

            const float topY = 88f;                    // the first row ends below the line with the gold
            const float rowHeight = 52f;
            const float rowSpacing = 6f;

            for (int i = 0; i < Catalog.Length; i++)
            {
                ShopEntry e = Catalog[i];
                float y = topY - i * (rowHeight + rowSpacing);

                GameObject rowGo = new GameObject("Row_" + e.itemId);
                rowGo.transform.SetParent(parent, false);
                RectTransform rowRt = rowGo.AddComponent<RectTransform>();
                rowRt.anchorMin = rowRt.anchorMax = rowRt.pivot = new Vector2(0.5f, 0.5f);
                rowRt.sizeDelta = new Vector2(panelSize.x - 40f, rowHeight);
                rowRt.anchoredPosition = new Vector2(0f, y);
                Image rowBg = rowGo.AddComponent<Image>();
                rowBg.color = new Color(1f, 1f, 1f, 0.06f);

                Text nameTxt = CreateChildText(rowGo.transform, e.displayName, 16, FontStyle.Bold,
                    new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(12f, -28f), new Vector2(-260f, -4f),
                    TextAnchor.MiddleLeft);
                nameTxt.color = Color.white;

                Text ownedTxt = CreateChildText(rowGo.transform, "owned: 0", 12, FontStyle.Italic,
                    new Vector2(0f, 0f), new Vector2(1f, 0f),
                    new Vector2(12f, 4f), new Vector2(-260f, 26f),
                    TextAnchor.MiddleLeft);
                ownedTxt.color = new Color(0.75f, 0.75f, 0.85f, 1f);
                ownedTexts.Add(ownedTxt);

                int captured = i;
                CreateRowButton(rowGo.transform, "Buy " + e.buyPrice + "g",
                    new Vector2(1f, 0.5f), new Vector2(-130f, 0f), new Vector2(120f, 36f),
                    new Color(0.20f, 0.50f, 0.30f, 1f),
                    () => TryBuy(captured),
                    out _);

                CreateRowButton(rowGo.transform, "Sell " + e.sellPrice + "g",
                    new Vector2(1f, 0.5f), new Vector2(-6f, 0f), new Vector2(120f, 36f),
                    new Color(0.45f, 0.30f, 0.55f, 1f),
                    () => TrySell(captured),
                    out Button sellBtn);
                sellButtons.Add(sellBtn);
            }
        }

        private void CreateRowButton(Transform parent, string label,
            Vector2 anchor, Vector2 anchoredPos, Vector2 size, Color color,
            UnityEngine.Events.UnityAction onClick, out Button btn)
        {
            GameObject btnGo = new GameObject("Button");
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(1f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = anchoredPos;
            Image img = btnGo.AddComponent<Image>();
            img.color = color;
            btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            if (onClick != null)
            {
                btn.onClick.AddListener(onClick);
            }

            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(btnGo.transform, false);
            RectTransform lrt = labelGo.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            Text txt = labelGo.AddComponent<Text>();
            txt.font = uiFont;
            txt.fontSize = 14;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white;
            txt.text = label ?? string.Empty;
        }

        private Text CreateLabel(Transform parent, string text, Vector2 anchoredPos, int size, FontStyle style, Color color)
        {
            GameObject go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(panelSize.x - 40f, 28f);
            rt.anchoredPosition = anchoredPos;
            Text t = go.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            t.text = text ?? string.Empty;
            return t;
        }

        private Text CreateChildText(Transform parent, string text, int size, FontStyle style,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, TextAnchor anchor)
        {
            GameObject go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            Text t = go.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = anchor;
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
