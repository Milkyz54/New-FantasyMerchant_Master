using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.House
{
    /// <summary>
    /// In-world Robin (Construction) NPC. Player walks nearby and presses <c>E</c> to open
    /// <see cref="DecorationShopPanel"/>. Pattern mirrors <see cref="FantasyMerchant.NPC.WeddingShopNpc"/>.
    /// Post-v1: house size upgrades (gold) are purchased from the same <see cref="DecorationShopPanel"/>
    /// (see <see cref="HouseUpgradeService"/>). This shop does not use <c>DailyCycleSystem</c> or time-of-day gates.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ConstructionShopNpc : MonoBehaviour
    {
        private const string HostObjectName = "ConstructionShopNpc_World";

        [Header("NPC World Settings")]
        [SerializeField] private Vector3 worldSpawnPosition = new Vector3(10f, 0f, 0f);
        [SerializeField] private Vector2 spriteSize = new Vector2(1f, 1.1f);
        [SerializeField] private Color npcColor = new Color(0.95f, 0.55f, 0.2f, 1f);
        [SerializeField] private float interactionRange = 2.6f;
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField] private string npcName = "Robin (Construction)";

        private Transform playerTransform;
        private bool playerNearby;
        private Text floatingPromptText;
        private Font uiFont;
        private DecorationShopPanel shopPanel;

        public bool IsShopOpen => shopPanel != null && shopPanel.IsPanelVisible;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (FantasyMerchant.Map.ShopInteriorRegistry.SuppressGlobalServiceNpcSpawn)
            {
                return;
            }

            if (UnityEngine.Object.FindFirstObjectByType<ConstructionShopNpc>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<ConstructionShopNpc>();
        }

        private void Awake()
        {
            transform.position = worldSpawnPosition;
            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null)
            {
                uiFont = Font.CreateDynamicFontFromOSFont("Arial", 18);
            }

            BuildWorldVisual();
            GameObject panelHost = new GameObject("DecorationShopPanelHost");
            panelHost.transform.SetParent(transform, false);
            shopPanel = panelHost.AddComponent<DecorationShopPanel>();
            TryResolvePlayer();
        }

        private void Update()
        {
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

            playerNearby = nearby;
            UpdateFloatingPrompt();

            if (shopPanel == null)
            {
                return;
            }

            if (shopPanel.IsPanelVisible)
            {
                if (!playerNearby)
                {
                    shopPanel.CloseShop();
                }

                return;
            }

            if (Input.GetKeyDown(interactKey) && playerNearby)
            {
                shopPanel.OpenShop();
            }
        }

        private void BuildWorldVisual()
        {
            SpriteRenderer sr = gameObject.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                sr = gameObject.AddComponent<SpriteRenderer>();
            }

            sr.sprite = CreateSolidSprite(npcColor);
            sr.sortingOrder = 5;
            transform.localScale = new Vector3(spriteSize.x, spriteSize.y, 1f);

            GameObject labelGo = new GameObject("NameLabel");
            labelGo.transform.SetParent(transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            labelGo.transform.localScale = new Vector3(0.01f, 0.01f, 1f);

            Canvas worldCanvas = labelGo.AddComponent<Canvas>();
            worldCanvas.renderMode = RenderMode.WorldSpace;
            worldCanvas.sortingOrder = 10;

            RectTransform canvasRt = labelGo.GetComponent<RectTransform>();
            canvasRt.sizeDelta = new Vector2(420f, 90f);
            canvasRt.pivot = new Vector2(0.5f, 0.5f);

            GameObject promptGo = new GameObject("Prompt");
            promptGo.transform.SetParent(labelGo.transform, false);
            RectTransform promptRt = promptGo.AddComponent<RectTransform>();
            promptRt.anchorMin = Vector2.zero;
            promptRt.anchorMax = Vector2.one;
            promptRt.offsetMin = Vector2.zero;
            promptRt.offsetMax = Vector2.zero;
            floatingPromptText = promptGo.AddComponent<Text>();
            floatingPromptText.font = uiFont;
            floatingPromptText.fontSize = 44;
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
                floatingPromptText.color = new Color(1f, 0.95f, 0.65f, 1f);
            }
            else
            {
                floatingPromptText.text = npcName;
                floatingPromptText.color = new Color(0.92f, 0.92f, 0.96f, 1f);
            }
        }

        private static Sprite CreateSolidSprite(Color color)
        {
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
    }
}
