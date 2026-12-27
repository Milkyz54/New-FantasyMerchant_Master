using System.Collections.Generic;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.NPC
{
    /// <summary>Runtime gift picker for Zincrae mushrooms (§HS10) — hero bag (I) only.</summary>
    public static class ZincraeGiftUiBridge
    {
        private const int GiftMenuCanvasOrderOpen = 30650;
        private const int GiftMenuCanvasOrderClosed = 500;

        private static GameObject canvasGo;
        private static RectTransform listContentRt;
        private static Text titleText;
        private static Text resultText;
        private static readonly List<GameObject> rows = new List<GameObject>();
        private static Font cachedFont;
        private static bool menuOpen;

        public static bool IsMenuOpen => menuOpen;

        public static void OpenGiftMenu()
        {
            BuildUiIfNeeded();
            RebuildItemList();
            if (canvasGo != null)
            {
                canvasGo.SetActive(true);
                Canvas canvas = canvasGo.GetComponent<Canvas>();
                if (canvas != null)
                {
                    canvas.sortingOrder = GiftMenuCanvasOrderOpen;
                }
            }

            menuOpen = true;
        }

        public static void CloseGiftMenu()
        {
            if (canvasGo != null)
            {
                canvasGo.SetActive(false);
                Canvas canvas = canvasGo.GetComponent<Canvas>();
                if (canvas != null)
                {
                    canvas.sortingOrder = GiftMenuCanvasOrderClosed;
                }
            }

            menuOpen = false;
            FantasyMerchant.UI.ZincraeBossHeartGachaResultPanel.DismissIfVisible();
        }

        public static void RefreshOpenMenu()
        {
            if (!menuOpen)
            {
                return;
            }

            RebuildItemList();
        }

        public static void TickEscapeClose()
        {
            if (menuOpen && Input.GetKeyDown(KeyCode.Escape))
            {
                CloseGiftMenu();
            }
        }

        private static void BuildUiIfNeeded()
        {
            if (canvasGo != null)
            {
                return;
            }

            canvasGo = new GameObject("ZincraeGiftCanvas");
            Object.DontDestroyOnLoad(canvasGo);
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject panel = new GameObject("Panel");
            panel.transform.SetParent(canvasGo.transform, false);
            RectTransform panelRt = panel.AddComponent<RectTransform>();
            panelRt.anchorMin = new Vector2(0.5f, 0.5f);
            panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.sizeDelta = new Vector2(360f, 450f);
            Image panelImg = panel.AddComponent<Image>();
            panelImg.color = new Color(0.12f, 0.1f, 0.18f, 0.95f);
            panelImg.raycastTarget = false;

            titleText = CreateText(panel.transform, "Zincrae — Offer a mushroom", 18, new Vector2(0f, 186f));
            resultText = CreateText(panel.transform, string.Empty, 14, new Vector2(0f, -134f));
            resultText.rectTransform.sizeDelta = new Vector2(320f, 56f);

            GameObject scrollGo = new GameObject("Scroll");
            scrollGo.transform.SetParent(panel.transform, false);
            RectTransform scrollRt = scrollGo.AddComponent<RectTransform>();
            scrollRt.sizeDelta = new Vector2(320f, 260f);
            scrollRt.anchoredPosition = new Vector2(0f, 30f);
            ScrollRect scroll = scrollGo.AddComponent<ScrollRect>();

            GameObject viewport = new GameObject("Viewport");
            viewport.transform.SetParent(scrollGo.transform, false);
            RectTransform viewportRt = viewport.AddComponent<RectTransform>();
            viewportRt.anchorMin = Vector2.zero;
            viewportRt.anchorMax = Vector2.one;
            viewportRt.offsetMin = Vector2.zero;
            viewportRt.offsetMax = Vector2.zero;
            Image viewportImg = viewport.AddComponent<Image>();
            viewportImg.color = new Color(0f, 0f, 0f, 0.25f);
            viewportImg.raycastTarget = false;
            viewport.AddComponent<Mask>().showMaskGraphic = false;

            GameObject content = new GameObject("Content");
            content.transform.SetParent(viewport.transform, false);
            listContentRt = content.AddComponent<RectTransform>();
            listContentRt.anchorMin = new Vector2(0f, 1f);
            listContentRt.anchorMax = new Vector2(1f, 1f);
            listContentRt.pivot = new Vector2(0.5f, 1f);
            listContentRt.sizeDelta = new Vector2(0f, 0f);
            VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
            layout.childControlHeight = true;
            layout.childForceExpandHeight = false;
            layout.spacing = 4f;
            ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.content = listContentRt;
            scroll.viewport = viewportRt;
            scroll.horizontal = false;
            scroll.vertical = true;

            GameObject closeBtn = CreateButton(panel.transform, "Close (Esc)", new Vector2(0f, -187f), CloseGiftMenu);
            RectTransform closeRt = closeBtn.GetComponent<RectTransform>();
            closeRt.sizeDelta = new Vector2(200f, 40f);
            closeBtn.transform.SetAsLastSibling();

            canvasGo.SetActive(false);
        }

        private static void RebuildItemList()
        {
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i] != null)
                {
                    Object.Destroy(rows[i]);
                }
            }

            rows.Clear();
            if (listContentRt == null)
            {
                return;
            }

            var ids = new List<string>();
            ZincraeGiftMushroomListBridge.CollectMushroomsInHeroBag(ids);
            if (ZincraeFriendshipSystem.Instance != null && ZincraeFriendshipSystem.Instance.CanOfferBossHeart)
            {
                ShowResult("Friendship is full. You can now offer a Boss Heart.");
            }
            else if (ids.Count == 0)
            {
                ShowResult("No mushrooms in hero bag (I). Look in the forest in rainy season or winter.");
            }
            else
            {
                ShowResult(string.Empty);
                ids.Sort(System.StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < ids.Count; i++)
                {
                    string itemId = ids[i];
                    ZincraeFriendshipRules.TryGetHeartsForMushroom(itemId, out int hearts);
                    var friendship = ZincraeFriendshipSystem.Instance;
                    if (hearts > 0 && friendship != null)
                        hearts = Mathf.Min(hearts, ZincraeFriendshipRules.GetMaxHearts() - friendship.CurrentHearts);
                    string label = FantasyMerchant.Economy.ItemDatabase.GetItemDisplayName(itemId) + (hearts > 0 ? " (+" + hearts + " ❤)" : hearts < 0 ? " (rejected)" : "");
                    GameObject row = CreateButton(listContentRt, label, Vector2.zero, () => OnPickGift(itemId));
                    rows.Add(row);
                }
            }

            ZincraeGiftUiBossHeartRowBridge.TryAppendBossHeartRow(listContentRt, rows, GetFont(), RefreshOpenMenu);
        }

        private static void OnPickGift(string itemId)
        {
            ZincraeFriendshipSystem sys = ZincraeFriendshipSystem.Instance;
            if (sys == null)
            {
                ShowResult("Friendship system unavailable.");
                return;
            }

            int before = sys.CurrentHearts;
            if (!sys.TryGiveMushroomGift(itemId, out string message))
            {
                ZincraeDialogController.ShowGiftFailureFeedback(itemId, message);
                ShowResult(message);
                return;
            }

            Sounds.SoundHost.Noise(sys.CurrentHearts < before ? "deny" : "gift");
            if (sys.CurrentHearts < ZincraeFriendshipRules.GetMaxHearts())
                ZincraeDialogController.ShowGiftSuccessFeedback(itemId, sys.CurrentHearts, before);
            RebuildItemList();
            ShowResult(message);
        }

        private static void ShowResult(string message)
        {
            if (resultText != null)
            {
                resultText.text = message ?? string.Empty;
            }
        }

        private static Text CreateText(Transform parent, string text, int fontSize, Vector2 pos)
        {
            GameObject go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(320f, 40f);
            Text t = go.AddComponent<Text>();
            t.font = GetFont();
            t.fontSize = fontSize;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.text = text;
            t.raycastTarget = false;
            return t;
        }

        private static GameObject CreateButton(Transform parent, string label, Vector2 pos, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject("Btn_" + label);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(300f, 36f);
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.35f, 0.28f, 0.55f, 1f);
            Button btn = go.AddComponent<Button>();
            btn.onClick.AddListener(onClick);
            Text labelText = CreateText(go.transform, label, 14, Vector2.zero);
            labelText.raycastTarget = false;
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minHeight = 36f;
            le.preferredHeight = 36f;
            return go;
        }

        private static Font GetFont()
        {
            if (cachedFont == null)
            {
                cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            return cachedFont;
        }
    }
}
