using System.Collections.Generic;
using FantasyMerchant.House;
using FantasyMerchant.NPC;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Social menu UI. Press <c>R</c> to toggle (ESC also closes). Shows one card per NPC
    /// with name, current stage, red-hearts row, and pink-hearts row (only when red hearts
    /// are maxed). Reads relationship state only from <see cref="NPCRelationshipSystem.Instance"/>.
    /// Self-bootstraps a DontDestroyOnLoad host — no scene wiring required.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RelationshipPanel : MonoBehaviour
    {
        private const string HostObjectName = "__RelationshipPanelHost";
        private const int MaxRedHearts = 10;
        private const int MaxPinkHearts = 10;

        // Discovery list (matches Resources/Data/NPCData.json). NPCRelationshipSystem does
        // not expose an enumeration API, so we probe these ids via TryGetNPCData and skip
        // any that aren't present (defensive against partial data).
        private static readonly string[] KnownNpcIds = new[]
        {
            "niko", "puri", "marisa", "marin", "namisa",
            "ayumi", "astra", "rawin", "set", "mawinie"
        };

        [SerializeField] private KeyCode toggleKey = KeyCode.R;
        [SerializeField] private Vector2 panelSize = new Vector2(720f, 560f);

        private bool panelVisible;
        private Canvas canvas;
        private RectTransform panel;
        private RectTransform listContentRt;
        private Text titleText;
        private readonly List<GameObject> cards = new List<GameObject>();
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
            host.AddComponent<RelationshipPanel>();
        }

        private void Awake()
        {
            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null)
            {
                uiFont = Font.CreateDynamicFontFromOSFont("Arial", 18);
            }

            BuildUi();
            SetPanelVisible(false);
        }

        private void Update()
        {
            if (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys)
            {
                return;
            }

            if (panelVisible && Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePanel();
                return;
            }

            if (ShortcutKeys.Down(toggleKey))
            {
                if (DecorationInventoryPanel.IsAnyVisible() ||
                    (HouseDecorationSystem.Instance != null && HouseDecorationSystem.Instance.IsDecorationModeActive))
                {
                    return;
                }

                if (!panelVisible &&
                    !ProgressiveUIGatekeeperPanelOpenBridge.TryOpenOrShowLocked(
                        ProgressiveUIGatekeeperRules.RelationshipPanelKey))
                {
                    return;
                }

                TogglePanel();
            }
        }

        private void TogglePanel()
        {
            SetPanelVisible(!panelVisible);
            if (panelVisible)
            {
                RefreshCards();
            }
        }

        /// <summary>§HS10 — refresh Zincrae row when hearts change while panel is open.</summary>
        internal void RequestRefreshIfVisible()
        {
            if (panelVisible)
            {
                RefreshCards();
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

        private void RefreshCards()
        {
            ClearCards();

            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel == null || listContentRt == null)
            {
                CreateInfoRow("Relationship system unavailable.");
                return;
            }

            int shown = 0;
            for (int i = 0; i < KnownNpcIds.Length; i++)
            {
                string id = KnownNpcIds[i];
                if (!rel.TryGetNPCData(id, out NPCData data) || data == null)
                {
                    continue;
                }

                int red = rel.GetRedHearts(id);
                int pink = rel.GetPinkHearts(id);
                NPCRelationshipStage stage = rel.GetStage(id);
                BuildCard(data, stage, red, pink);
                shown++;
            }

            if (RelationshipPanelZincraeCardBridge.TryAppend(listContentRt, cards, uiFont))
            {
                shown++;
            }

            if (shown == 0)
            {
                CreateInfoRow("No NPC data loaded.");
            }
        }

        // ===== UI build =====

        private void BuildUi()
        {
            EnsureEventSystem();

            GameObject canvasHost = new GameObject("RelationshipPanelUi");
            canvasHost.transform.SetParent(transform, false);
            canvas = canvasHost.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 25;
            canvasHost.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            canvasHost.AddComponent<GraphicRaycaster>();

            GameObject backdrop = new GameObject("Backdrop");
            backdrop.transform.SetParent(canvasHost.transform, false);
            RectTransform backdropRt = backdrop.AddComponent<RectTransform>();
            backdropRt.anchorMin = Vector2.zero;
            backdropRt.anchorMax = Vector2.one;
            backdropRt.offsetMin = Vector2.zero;
            backdropRt.offsetMax = Vector2.zero;
            Image backdropImg = backdrop.AddComponent<Image>();
            backdropImg.color = new Color(0f, 0f, 0f, 0.55f);

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(canvasHost.transform, false);
            panel = panelGo.AddComponent<RectTransform>();
            panel.sizeDelta = panelSize;
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
            panel.anchoredPosition = Vector2.zero;
            Image bg = panelGo.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.08f, 0.12f, 0.97f);

            titleText = CreateLabel(panel, "Relationships",
                new Vector2(0f, panelSize.y / 2f - 24f), 22, FontStyle.Bold);
            CreateLabel(panel, "(R or ESC to close)",
                new Vector2(0f, panelSize.y / 2f - 50f), 12, FontStyle.Italic);

            CreateCloseButton(panel);

            float scrollHeight = panelSize.y - 130f;
            GameObject scrollGo = new GameObject("Scroll");
            scrollGo.transform.SetParent(panel, false);
            RectTransform scrollRt = scrollGo.AddComponent<RectTransform>();
            scrollRt.sizeDelta = new Vector2(panelSize.x - 40f, scrollHeight);
            scrollRt.anchorMin = scrollRt.anchorMax = scrollRt.pivot = new Vector2(0.5f, 0.5f);
            scrollRt.anchoredPosition = new Vector2(0f, -35f);
            Image scrollBg = scrollGo.AddComponent<Image>();
            scrollBg.color = new Color(0f, 0f, 0f, 0.35f);
            ScrollRect scrollRect = scrollGo.AddComponent<ScrollRect>();
            RectTransform viewportRt = RelationshipPanelScrollBridge.CreateViewport(scrollGo.transform);
            scrollRect.viewport = viewportRt;
            RelationshipPanelScrollBridge.Configure(scrollRect);

            GameObject content = new GameObject("Content");
            content.transform.SetParent(viewportRt, false);
            listContentRt = content.AddComponent<RectTransform>();
            listContentRt.anchorMin = new Vector2(0f, 1f);
            listContentRt.anchorMax = new Vector2(1f, 1f);
            listContentRt.pivot = new Vector2(0.5f, 1f);
            listContentRt.anchoredPosition = Vector2.zero;
            listContentRt.sizeDelta = Vector2.zero;
            VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(8, 8, 8, 8);
            vlg.spacing = 6f;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            ContentSizeFitter csf = content.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scrollRect.content = listContentRt;
        }

        private void ClearCards()
        {
            for (int i = 0; i < cards.Count; i++)
            {
                if (cards[i] != null)
                {
                    Destroy(cards[i]);
                }
            }
            cards.Clear();
        }

        private void BuildCard(NPCData data, NPCRelationshipStage stage, int red, int pink)
        {
            if (data == null || listContentRt == null)
            {
                return;
            }

            bool showPink = red >= MaxRedHearts;
            float cardHeight = showPink ? 100f : 76f;

            GameObject cardGo = new GameObject("Card_" + data.id);
            cardGo.transform.SetParent(listContentRt, false);
            LayoutElement le = cardGo.AddComponent<LayoutElement>();
            le.minHeight = cardHeight;
            le.preferredHeight = cardHeight;

            Image cardBg = cardGo.AddComponent<Image>();
            cardBg.color = new Color(1f, 1f, 1f, 0.06f);

            string displayName = string.IsNullOrWhiteSpace(data.nameEn) ? data.id : data.nameEn;
            Text nameTxt = CreateChildText(cardGo.transform, displayName, 18, FontStyle.Bold,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(12f, -30f), new Vector2(-150f, -4f),
                TextAnchor.MiddleLeft);
            nameTxt.color = Color.white;

            Text stageTxt = CreateChildText(cardGo.transform, FormatStage(stage), 14, FontStyle.Italic,
                new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-150f, -30f), new Vector2(-12f, -4f),
                TextAnchor.MiddleRight);
            stageTxt.color = StageColor(stage);
            if (stage == NPCRelationshipStage.Married) ShowBond(cardGo.transform, stageTxt, data);

            BuildHeartRow(cardGo.transform, "Red", red, MaxRedHearts,
                new Color(0.90f, 0.20f, 0.25f, 1f),
                new Color(0.82f, 0.71f, 0.56f, 1f),
                new Vector2(12f, -56f), new Vector2(-12f, -34f));

            if (showPink)
            {
                BuildHeartRow(cardGo.transform, "Pink", pink, MaxPinkHearts,
                    new Color(1f, 0.55f, 0.78f, 1f),
                    new Color(0.82f, 0.71f, 0.56f, 1f),
                    new Vector2(12f, -84f), new Vector2(-12f, -62f));
            }

            cards.Add(cardGo);
        }

        /// <summary>The one the hero married: a wedding ring and "Husband" or "Wife" instead of the stage.</summary>
        private static void ShowBond(Transform card, Text stageText, NPCData data)
        {
            stageText.text = WeddingRules.BondWord(data.gender);
            stageText.fontStyle = FontStyle.Bold;
            Sprite ring = World.WorldArt.Get("i_WeddingRing");
            if (!ring) return;
            var icon = new GameObject("WeddingRing").AddComponent<Image>();
            icon.transform.SetParent(card, false);
            icon.sprite = ring;
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            RectTransform rt = icon.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.one;
            rt.sizeDelta = new Vector2(28f, 28f);
            rt.anchoredPosition = new Vector2(!GameLanguage.Plain ? -LanguageText.Wide(stageText) - 14f : stageText.text.Length > 5 ? -88f : -58f, -3f);
        }

        private void BuildHeartRow(Transform parent, string label, int filled, int max,
            Color filledColor, Color emptyColor, Vector2 offsetMin, Vector2 offsetMax)
        {
            GameObject rowGo = new GameObject("HeartRow_" + label);
            rowGo.transform.SetParent(parent, false);
            RectTransform rowRt = rowGo.AddComponent<RectTransform>();
            rowRt.anchorMin = new Vector2(0f, 1f);
            rowRt.anchorMax = new Vector2(1f, 1f);
            rowRt.offsetMin = offsetMin;
            rowRt.offsetMax = offsetMax;

            HorizontalLayoutGroup hlg = rowGo.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 4f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;
            hlg.padding = new RectOffset(0, 0, 0, 0);

            GameObject lblGo = new GameObject("Label");
            lblGo.transform.SetParent(rowGo.transform, false);
            LayoutElement lblLe = lblGo.AddComponent<LayoutElement>();
            lblLe.preferredWidth = 48f;
            lblLe.minHeight = 18f;
            Text lblTxt = lblGo.AddComponent<Text>();
            lblTxt.font = uiFont;
            lblTxt.fontSize = 12;
            lblTxt.color = filledColor;
            lblTxt.alignment = TextAnchor.MiddleLeft;
            lblTxt.text = label;

            int clampedFilled = Mathf.Clamp(filled, 0, max);
            for (int i = 0; i < max; i++)
            {
                GameObject heartGo = new GameObject("Heart_" + i);
                heartGo.transform.SetParent(rowGo.transform, false);
                LayoutElement heartLe = heartGo.AddComponent<LayoutElement>();
                heartLe.preferredWidth = 18f;
                heartLe.preferredHeight = 18f;
                heartLe.minWidth = 18f;
                heartLe.minHeight = 18f;
                Image img = heartGo.AddComponent<Image>();
                img.color = i < clampedFilled ? filledColor : emptyColor;
            }

            GameObject countGo = new GameObject("Count");
            countGo.transform.SetParent(rowGo.transform, false);
            LayoutElement countLe = countGo.AddComponent<LayoutElement>();
            countLe.preferredWidth = 60f;
            countLe.minHeight = 18f;
            Text countTxt = countGo.AddComponent<Text>();
            countTxt.font = uiFont;
            countTxt.fontSize = 12;
            countTxt.color = Color.white;
            countTxt.alignment = TextAnchor.MiddleLeft;
            countTxt.text = clampedFilled + "/" + max;
        }

        private void CreateInfoRow(string message)
        {
            GameObject go = new GameObject("Info");
            go.transform.SetParent(listContentRt, false);
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minHeight = 32f;
            le.preferredHeight = 32f;
            Text txt = go.AddComponent<Text>();
            txt.font = uiFont;
            txt.fontSize = 14;
            txt.color = new Color(0.85f, 0.85f, 0.90f, 1f);
            txt.alignment = TextAnchor.MiddleCenter;
            txt.text = message ?? string.Empty;
            cards.Add(go);
        }

        private Text CreateLabel(Transform parent, string text, Vector2 anchoredPos, int size, FontStyle style)
        {
            GameObject go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(panelSize.x - 60f, 28f);
            rt.anchoredPosition = anchoredPos;
            Text t = go.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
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

        private static string FormatStage(NPCRelationshipStage s)
        {
            switch (s)
            {
                case NPCRelationshipStage.CloseFriend: return "[Close Friend]";
                case NPCRelationshipStage.Romantic: return "[Romantic]";
                case NPCRelationshipStage.Married: return "[Married]";
                default: return "[Friend]";
            }
        }

        private static Color StageColor(NPCRelationshipStage s)
        {
            switch (s)
            {
                case NPCRelationshipStage.CloseFriend: return new Color(0.80f, 0.90f, 0.30f, 1f);
                case NPCRelationshipStage.Romantic: return new Color(1f, 0.55f, 0.78f, 1f);
                case NPCRelationshipStage.Married: return new Color(1f, 0.85f, 0.40f, 1f);
                default: return new Color(0.85f, 0.85f, 0.90f, 1f);
            }
        }
    }
}
